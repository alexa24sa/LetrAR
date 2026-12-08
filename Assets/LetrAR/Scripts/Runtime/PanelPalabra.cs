using System.Collections.Generic;
using System.Linq;
using LetrAR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LetrAR
{
    /// <summary>
    /// Panel blanco abajo de la pantalla en el módulo de tarjetas: a la izquierda la figura, en medio la palabra
    /// partida en sílabas de colores y una frase ("o... de oso"), y a la derecha una bocina para volver a oírla.
    /// Se crea por código con su propio Canvas para no depender de la escena.
    /// </summary>
    public class PanelPalabra : MonoBehaviour
    {
        static readonly Color[] Colores =
        {
            new Color(0.10f, 0.45f, 0.85f), new Color(0.85f, 0.20f, 0.22f), new Color(0.15f, 0.65f, 0.30f),
            new Color(0.95f, 0.55f, 0.10f), new Color(0.55f, 0.25f, 0.80f),
        };
        static readonly Color Apagado = new Color(0.80f, 0.82f, 0.86f);

        RectTransform caja, fila, marco;
        RawImage figura;
        Text frase;
        Sprite redondo;
        Font fuente;
        string clave, decir;

        /// <summary>Crea el panel (oculto). Salida: componente.</summary>
        public static PanelPalabra Crear()
        {
            var go = new GameObject("PanelPalabra", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            var esc = go.GetComponent<CanvasScaler>();
            esc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            esc.referenceResolution = new Vector2(1080, 1920);
            esc.matchWidthOrHeight = 0.5f;
            var p = go.AddComponent<PanelPalabra>();
            p.Armar();
            p.Ocultar();
            return p;
        }

        void Armar()
        {
            fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            redondo = SpriteRedondo();

            caja = Rect("Caja", transform, new Vector2(0.5f, 0f), new Vector2(0, 60), new Vector2(1020, 330));
            caja.pivot = new Vector2(0.5f, 0f);
            var fondo = caja.gameObject.AddComponent<Image>();
            fondo.sprite = redondo; fondo.type = Image.Type.Sliced; fondo.color = new Color(1, 1, 1, 0.96f);

            marco = Rect("Marco", caja, new Vector2(0f, 0.5f), new Vector2(160, 0), new Vector2(270, 270));
            var fondoFigura = marco.gameObject.AddComponent<Image>();
            fondoFigura.sprite = redondo; fondoFigura.type = Image.Type.Sliced; fondoFigura.color = new Color(0.86f, 0.92f, 1f);
            fondoFigura.raycastTarget = false;
            figura = Rect("Figura", marco, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(250, 250)).gameObject.AddComponent<RawImage>();
            figura.raycastTarget = false;

            fila = Rect("Silabas", caja, new Vector2(0.5f, 0.5f), new Vector2(20, 45), new Vector2(560, 160));
            var h = fila.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 14; h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = h.childForceExpandHeight = false;

            var rtFrase = Rect("Frase", caja, new Vector2(0.5f, 0.5f), new Vector2(20, -95), new Vector2(560, 80));
            frase = rtFrase.gameObject.AddComponent<Text>();
            frase.font = fuente; frase.fontSize = 54; frase.alignment = TextAnchor.MiddleCenter;
            frase.color = new Color(0.25f, 0.27f, 0.32f); frase.raycastTarget = false;
            frase.horizontalOverflow = HorizontalWrapMode.Overflow;

            var rtBoton = Rect("Bocina", caja, new Vector2(1f, 0.5f), new Vector2(-105, 0), new Vector2(150, 150));
            var img = rtBoton.gameObject.AddComponent<Image>();
            img.sprite = redondo; img.type = Image.Type.Sliced; img.color = new Color(1f, 0.72f, 0.10f);
            var boton = rtBoton.gameObject.AddComponent<Button>();
            boton.onClick.AddListener(() => { if (!string.IsNullOrEmpty(decir)) Voz.Instancia.Decir(decir); });
            var icono = Rect("Icono", rtBoton, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100, 100)).gameObject.AddComponent<RawImage>();
            icono.texture = Resources.Load<Texture2D>("Iconos/voz");
            icono.raycastTarget = false;
        }

        /// <summary>
        /// Muestra una sola tarjeta: la palabra ejemplo con su primera sílaba de color y la frase "ma... de mano".
        /// Entrada: cartilla vista.
        /// </summary>
        public void MostrarCartilla(Cartilla c)
        {
            if (c == null) return;
            string k = "c:" + c.Silaba;
            if (k == clave && caja.gameObject.activeSelf) return;
            clave = k;
            decir = c.Frase;
            var silabas = SilabasDe(c.Palabra);
            // La sílaba de la tarjeta va de color; el resto de la palabra en gris para que se note de dónde sale.
            int tomadas = 0, encendidas = 0;
            string sil = c.Silaba.ToUpperInvariant();
            for (int i = 0; i < silabas.Count && tomadas < sil.Length; i++)
            {
                tomadas += SinAcentos(silabas[i]).Length;
                encendidas++;
            }
            Pintar(silabas, encendidas);
            frase.text = $"{c.Silaba} de {c.Palabra}";
            PonerFigura(c.Figura);
            caja.gameObject.SetActive(true);
        }

        /// <summary>
        /// Muestra una palabra formada con varias tarjetas, cada sílaba de un color.
        /// Entradas: palabra escrita (p. ej. "mano") y sílabas de las tarjetas en orden.
        /// </summary>
        public void MostrarPalabra(string palabra, IList<string> silabas)
        {
            string k = "p:" + palabra;
            if (k == clave && caja.gameObject.activeSelf) return;
            clave = k;
            decir = palabra;
            Pintar(silabas.Select(s => s.ToUpperInvariant()).ToList(), silabas.Count);
            frase.text = $"¡Formaste {palabra}!";
            var c = Catalogo.Cartillas.FirstOrDefault(x => SinAcentos(x.Palabra.ToUpperInvariant()) == SinAcentos(palabra.ToUpperInvariant()));
            PonerFigura(c?.Figura);
            caja.gameObject.SetActive(true);
        }

        /// <summary>Esconde el panel.</summary>
        public void Ocultar()
        {
            clave = null;
            if (caja != null) caja.gameObject.SetActive(false);
        }

        void PonerFigura(string nombre)
        {
            var tex = nombre == null ? null : Resources.Load<Texture2D>("Miniaturas/" + nombre);
            figura.texture = tex;
            marco.gameObject.SetActive(tex != null);
            // Sin figura, las sílabas y la frase se recorren a la izquierda para quedar centradas.
            float x = tex != null ? 20 : -90;
            fila.anchoredPosition = new Vector2(x, fila.anchoredPosition.y);
            frase.rectTransform.anchoredPosition = new Vector2(x, frase.rectTransform.anchoredPosition.y);
        }

        void Pintar(IList<string> silabas, int encendidas)
        {
            foreach (Transform t in fila) Destroy(t.gameObject);
            int total = silabas.Sum(s => s.Length);
            int letra = total > 8 ? 70 : 96;
            for (int i = 0; i < silabas.Count; i++)
            {
                var chip = new GameObject("Silaba_" + silabas[i], typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                chip.transform.SetParent(fila, false);
                var img = chip.GetComponent<Image>();
                img.sprite = redondo; img.type = Image.Type.Sliced; img.raycastTarget = false;
                img.color = i < encendidas ? Colores[i % Colores.Length] : Apagado;
                var le = chip.GetComponent<LayoutElement>();
                le.preferredHeight = letra * 1.5f;
                le.preferredWidth = Mathf.Max(letra * 1.5f, silabas[i].Length * letra * 0.72f + 50);
                var t = Rect("Texto", chip.transform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero;
                var tx = t.gameObject.AddComponent<Text>();
                tx.font = fuente; tx.text = silabas[i]; tx.fontSize = letra; tx.fontStyle = FontStyle.Bold;
                tx.alignment = TextAnchor.MiddleCenter; tx.color = i < encendidas ? Color.white : new Color(0.45f, 0.47f, 0.52f);
                tx.raycastTarget = false;
                tx.horizontalOverflow = HorizontalWrapMode.Overflow;
            }
        }

        /// <summary>Sílabas de la primera palabra (para "muñeco de nieve" solo se parte "muñeco"), en mayúsculas.</summary>
        static List<string> SilabasDe(string palabra)
        {
            string primera = (palabra ?? "").Split(' ')[0];
            var s = Silabificador.Dividir(primera);
            if (s == null || s.Count == 0) s = new List<string> { primera };
            return s.Select(x => x.ToUpperInvariant()).ToList();
        }

        static string SinAcentos(string s) => s
            .Replace('Á', 'A').Replace('É', 'E').Replace('Í', 'I').Replace('Ó', 'O').Replace('Ú', 'U').Replace('Ü', 'U').Replace('Ñ', 'N');

        static RectTransform Rect(string nombre, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam)
        {
            var go = new GameObject(nombre, typeof(RectTransform));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = ancla;
            rt.anchoredPosition = pos;
            rt.sizeDelta = tam;
            return rt;
        }

        /// <summary>Sprite de rectángulo con esquinas redondas, con bordes para estirarse sin deformarse.</summary>
        static Sprite SpriteRedondo()
        {
            const int n = 96, r = 40;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, r, n - r), cy = Mathf.Clamp(y + 0.5f, r, n - r);
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                byte a = (byte)(Mathf.Clamp01(r - d + 0.5f) * 255);
                px[y * n + x] = new Color32(255, 255, 255, a);
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
        }
    }
}
