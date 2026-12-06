using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LetrAR.Core;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

namespace LetrAR
{
    /// <summary>
    /// Módulo 2 "Lee tu mundo": captura lo que ve la cámara, reconoce el texto sin internet (ML Kit),
    /// lo lee en voz alta, dibuja cada palabra dividida en sílabas de colores encima de la foto y
    /// propone un reto ("toca la sílaba MA"). Si Vuforia no puede iniciar, usa la cámara normal (modo sin AR).
    ///
    /// Con soloLeer activado es el "Modo lector" (para la calle): lee en voz alta TODO el texto en orden
    /// de lectura, incluidos los números (rutas de camión, precios), sin sílabas ni retos.
    /// </summary>
    public class LeeTuMundo : MonoBehaviour
    {
        [Serializable] class PalabraOcr { public string t; public int x, y, w, h; }
        [Serializable] class RespuestaOcr { public PalabraOcr[] palabras; }

        [SerializeField] bool soloLeer;

        /// <summary>
        /// Texto de prueba que usa el editor en lugar del OCR (en el teléfono se usa ML Kit).
        /// Cada línea: texto, y desde arriba, alto, x inicial y x final, como fracción de la pantalla.
        /// </summary>
        public static (string texto, float y, float alto, float x0, float x1)[] LineasDePrueba(bool modoLector) => modoLector
            ? new[] { ("RUTA 57", 1f / 3f, 1f / 12f, 1f / 6f, 5f / 6f), ("INDIOS VERDES", 1f / 2f, 1f / 16f, 0.1f, 0.9f) }
            : new[] { ("FARMACIA", 1f / 3f, 1f / 12f, 1f / 6f, 5f / 6f), ("abierto", 1f / 2f, 1f / 16f, 0.25f, 0.75f) };

        static readonly Color[] Colores =
        {
            new Color(0.85f, 0.15f, 0.2f), new Color(0.1f, 0.4f, 0.85f),
            new Color(0f, 0.55f, 0.3f), new Color(0.95f, 0.6f, 0f)
        };

        RectTransform panel;
        RawImage foto;
        Image resultado;
        Canvas canvas;
        readonly List<GameObject> superpuestos = new List<GameObject>();
        Texture2D captura;
        WebCamTexture camaraRespaldo;
        RawImage fondoRespaldo;
        bool ocupado;
        string silabaReto, palabraReto;
        string respuestaPendiente, errorPendiente;

#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaObject ocr;

        class Receptor : AndroidJavaProxy
        {
            readonly LeeTuMundo dueno;
            public Receptor(LeeTuMundo d) : base("mx.ipn.escom.letrar.ocr.ResultadoOcr") { dueno = d; }
            void alReconocer(string json) { dueno.respuestaPendiente = json; }
            void alFallar(string mensaje) { dueno.errorPendiente = mensaje ?? "error"; }
        }
#endif

        void Awake()
        {
            panel = (RectTransform)transform;
            canvas = GetComponentInParent<Canvas>();
            foto = CrearImagenCompleta<RawImage>("Foto");
            foto.gameObject.SetActive(false);
            var r = new GameObject("Resultado", typeof(RectTransform), typeof(Image));
            r.transform.SetParent(transform, false);
            ((RectTransform)r.transform).sizeDelta = new Vector2(400, 400);
            resultado = r.GetComponent<Image>();
            resultado.raycastTarget = false;
            r.SetActive(false);
            var boton = transform.Find("BotonCapturar")?.GetComponent<Button>();
            if (boton != null) boton.onClick.AddListener(Capturar);
#if UNITY_ANDROID && !UNITY_EDITOR
            try { ocr = new AndroidJavaObject("mx.ipn.escom.letrar.ocr.OcrLetrAR"); }
            catch (Exception e) { Debug.LogError("[LetrAR] OCR no disponible: " + e.Message); }
#endif
        }

        void IniciarCamaraRespaldo()
        {
            if (camaraRespaldo != null || WebCamTexture.devices.Length == 0) return;
            var trasera = WebCamTexture.devices.FirstOrDefault(d => !d.isFrontFacing);
            camaraRespaldo = new WebCamTexture(string.IsNullOrEmpty(trasera.name) ? WebCamTexture.devices[0].name : trasera.name, 1280, 720);
            fondoRespaldo = CrearImagenCompleta<RawImage>("CamaraRespaldo");
            fondoRespaldo.texture = camaraRespaldo;
            fondoRespaldo.transform.SetAsFirstSibling();
        }

        void OnEnable()
        {
            LimpiarFoto();
            if (AppLetrAR.Instancia != null && AppLetrAR.Instancia.SinAR) IniciarCamaraRespaldo();
            if (camaraRespaldo != null) camaraRespaldo.Play();
        }

        void OnDisable()
        {
            LimpiarFoto();
            if (camaraRespaldo != null) camaraRespaldo.Stop();
            CancelInvoke();
        }

        void Update()
        {
            if (fondoRespaldo != null && camaraRespaldo != null && camaraRespaldo.isPlaying)
                fondoRespaldo.rectTransform.localEulerAngles = new Vector3(0, 0, -camaraRespaldo.videoRotationAngle);
            if (respuestaPendiente != null) { var j = respuestaPendiente; respuestaPendiente = null; MostrarResultado(j); }
            if (errorPendiente != null)
            {
                Debug.LogWarning("[LetrAR] OCR: " + errorPendiente);
                errorPendiente = null;
                SinTexto();
            }
        }

        /// <summary>Toma la foto de lo que se ve y la manda a reconocer. Lo llama el botón rojo.</summary>
        public void Capturar()
        {
            if (ocupado) return;
            StartCoroutine(CapturarRutina());
        }

        IEnumerator CapturarRutina()
        {
            ocupado = true;
            LimpiarFoto();
            canvas.enabled = false;
            yield return new WaitForEndOfFrame();
            captura = ScreenCapture.CaptureScreenshotAsTexture();
            canvas.enabled = true;
            foto.texture = captura;
            foto.gameObject.SetActive(true);
            foto.transform.SetSiblingIndex(fondoRespaldo != null ? 1 : 0);
            Voz.Instancia.Decir("Déjame ver.");
#if UNITY_ANDROID && !UNITY_EDITOR
            if (ocr == null) { SinTexto(); yield break; }
            ocr.Call("reconocer", captura.EncodeToJPG(90), new Receptor(this));
#else
            respuestaPendiente = JsonDePrueba();
#endif
        }

        /// <summary>
        /// Palabras del texto de prueba con su caja (x, y desde arriba, ancho, alto) como fracción de la
        /// pantalla: reparte cada línea entre sus palabras según su largo.
        /// </summary>
        public static List<(string texto, float x, float y, float ancho, float alto)> PalabrasDePrueba(bool modoLector)
        {
            var lista = new List<(string, float, float, float, float)>();
            foreach (var (texto, y, alto, x0, x1) in LineasDePrueba(modoLector))
            {
                var palabras = texto.Split(' ');
                float total = palabras.Sum(p => p.Length + 1) - 1, x = x0;
                foreach (var p in palabras)
                {
                    float ancho = (x1 - x0) * p.Length / total;
                    lista.Add((p, x, y, ancho, alto));
                    x += ancho + (x1 - x0) / total;
                }
            }
            return lista;
        }

        string JsonDePrueba()
        {
            int w = Screen.width, h = Screen.height;
            var lista = PalabrasDePrueba(soloLeer).Select(p => new PalabraOcr
                { t = p.texto, x = (int)(p.x * w), y = (int)(p.y * h), w = (int)(p.ancho * w), h = (int)(p.alto * h) });
            return JsonUtility.ToJson(new RespuestaOcr { palabras = lista.ToArray() });
        }

        void MostrarResultado(string json)
        {
            ocupado = false;
            var resp = JsonUtility.FromJson<RespuestaOcr>(json);
            if (soloLeer) { LeerTodo(resp); return; }
            var palabras = (resp?.palabras ?? Array.Empty<PalabraOcr>())
                .Select(p => new { p, limpia = SoloLetras(p.t) })
                .Where(p => p.limpia.Length >= 2)
                .ToList();
            if (palabras.Count == 0) { SinTexto(); return; }

            foreach (var item in palabras) DibujarPalabra(item.p, item.limpia);

            Voz.Instancia.Decir("Aquí dice: " + string.Join(", ", palabras.Select(p => p.limpia.ToLowerInvariant())));
            var elegida = palabras.Select(p => p.limpia).OrderByDescending(p => Silabificador.Dividir(p).Count).First();
            var silabas = Silabificador.Dividir(elegida);
            Voz.Instancia.Decir($"{elegida.ToLowerInvariant()}. Se divide así: {string.Join("... ", silabas.Select(s => s.ToLowerInvariant()))}.", true);
            AppLetrAR.Instancia.Progreso.RegistrarPalabra(elegida);
            if (silabas.Count >= 2)
            {
                palabraReto = elegida;
                silabaReto = silabas[UnityEngine.Random.Range(0, silabas.Count)].ToUpperInvariant();
                Voz.Instancia.Decir($"Ahora toca la sílaba: {silabaReto.ToLowerInvariant()}", true);
            }
        }

        void DibujarPalabra(PalabraOcr p, string limpia)
        {
            var fila = CrearFila(p, limpia);
            var silabas = Silabificador.Dividir(limpia);
            for (int i = 0; i < silabas.Count; i++)
            {
                string s = silabas[i].ToUpperInvariant();
                CrearCaja(fila, s, Colores[i % Colores.Length], Color.white).onClick.AddListener(() => TocarSilaba(s, limpia));
            }
        }

        /// <summary>
        /// Modo lector: lee en voz alta todo el texto en orden de lectura (renglón por renglón, de izquierda
        /// a derecha), con números. Cada palabra queda marcada en amarillo; al tocarla se vuelve a decir.
        /// </summary>
        void LeerTodo(RespuestaOcr resp)
        {
            var palabras = (resp?.palabras ?? Array.Empty<PalabraOcr>())
                .Select(p => new { p, limpia = LetrasYNumeros(p.t) })
                .Where(x => x.limpia.Length > 0)
                .ToList();
            if (palabras.Count == 0) { SinTexto(); return; }

            // Mismo renglón si su centro cae en la misma franja (del alto típico de una palabra).
            float altoTipico = Mathf.Max(1f, palabras.Select(x => (float)x.p.h).OrderBy(a => a).ElementAt(palabras.Count / 2));
            var ordenadas = palabras
                .OrderBy(x => Mathf.Round((x.p.y + x.p.h / 2f) / altoTipico))
                .ThenBy(x => x.p.x)
                .ToList();

            foreach (var x in ordenadas)
            {
                string palabra = x.limpia;
                var fila = CrearFila(x.p, palabra);
                CrearCaja(fila, palabra.ToUpperInvariant(), new Color(1f, 0.85f, 0.1f), Color.black)
                    .onClick.AddListener(() => Voz.Instancia.Decir(palabra.ToLowerInvariant()));
            }
            Voz.Instancia.Decir("Aquí dice: " + string.Join(" ", ordenadas.Select(x => x.limpia.ToLowerInvariant())));
        }

        /// <summary>Fila colocada encima de la palabra en la foto. Entradas: caja del OCR y texto limpio.</summary>
        RectTransform CrearFila(PalabraOcr p, string limpia)
        {
            float escala = canvas.scaleFactor;
            var esquina = new Vector2(p.x, Screen.height - p.y - p.h);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(panel, esquina, null, out var local);
            float alto = Mathf.Max(p.h / escala, 70f);
            float ancho = Mathf.Max(p.w / escala, alto * limpia.Length * 0.55f);

            var fila = new GameObject("Palabra_" + limpia, typeof(RectTransform), typeof(HorizontalLayoutGroup));
            fila.transform.SetParent(transform, false);
            var rt = (RectTransform)fila.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0, 0);
            rt.anchoredPosition = local;
            rt.sizeDelta = new Vector2(ancho, alto);
            var layout = fila.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 6;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;
            superpuestos.Add(fila.gameObject);
            return rt;
        }

        static Button CrearCaja(Transform fila, string texto, Color fondo, Color letra)
        {
            var go = new GameObject(texto, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(fila, false);
            go.GetComponent<Image>().color = fondo;
            var t = new GameObject("Texto", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            t.transform.SetParent(go.transform, false);
            var trt = t.rectTransform;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = trt.offsetMax = Vector2.zero;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.text = texto; t.color = letra; t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter; t.resizeTextForBestFit = true; t.resizeTextMaxSize = 200; t.resizeTextMinSize = 20;
            return go.GetComponent<Button>();
        }

        void TocarSilaba(string silaba, string palabra)
        {
            if (silabaReto == null) { Voz.Instancia.Decir(silaba.ToLowerInvariant()); return; }
            bool bien = silaba == silabaReto && palabra == palabraReto;
            resultado.sprite = Resources.Load<Sprite>(bien ? "Iconos/bien" : "Iconos/otra_vez");
            resultado.gameObject.SetActive(true);
            resultado.transform.SetAsLastSibling();
            Invoke(nameof(OcultarResultado), 1.2f);
            if (bien)
            {
                Voz.Instancia.Decir("¡Muy bien! " + silaba.ToLowerInvariant());
                AppLetrAR.Instancia.Aprender(silaba);
                silabaReto = null;
            }
            else
            {
                Voz.Instancia.Decir($"Esa es {silaba.ToLowerInvariant()}. Busca: {silabaReto.ToLowerInvariant()}");
            }
        }

        void OcultarResultado() => resultado.gameObject.SetActive(false);

        void SinTexto()
        {
            ocupado = false;
            resultado.sprite = Resources.Load<Sprite>("Iconos/otra_vez");
            resultado.gameObject.SetActive(true);
            Invoke(nameof(OcultarResultado), 1.5f);
            Voz.Instancia.Decir("No encontré letras. Acércate un poco y vuelve a tocar el botón rojo.");
        }

        void LimpiarFoto()
        {
            foreach (var go in superpuestos) Destroy(go);
            superpuestos.Clear();
            silabaReto = null;
            if (foto != null) foto.gameObject.SetActive(false);
            if (captura != null) { Destroy(captura); captura = null; }
        }

        static string SoloLetras(string s)
        {
            var sb = new StringBuilder();
            foreach (char c in s ?? "") if (char.IsLetter(c)) sb.Append(c);
            return sb.ToString();
        }

        /// <summary>Quita signos de puntuación pero conserva letras y números (y el $ de los precios).</summary>
        static string LetrasYNumeros(string s)
        {
            var sb = new StringBuilder();
            foreach (char c in s ?? "") if (char.IsLetterOrDigit(c) || c == '$') sb.Append(c);
            return sb.ToString();
        }

        T CrearImagenCompleta<T>(string nombre) where T : Graphic
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(T));
            go.transform.SetParent(transform, false);
            go.transform.SetAsFirstSibling();
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            var g = go.GetComponent<T>();
            g.raycastTarget = false;
            return g;
        }
    }
}
