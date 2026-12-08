using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LetrAR
{
    /// <summary>Cómo se ve cada medalla: nombre para la persona y letras que van dentro del círculo.</summary>
    public static class Medallas
    {
        static readonly Dictionary<string, (string nombre, string simbolo)> datos = new Dictionary<string, (string, string)>
        {
            { "vocales", ("Vocales", "AEI\nOU") }, { "eme", ("Letra M", "M") }, { "pe", ("Letra P", "P") },
            { "ese", ("Letra S", "S") }, { "ele", ("Letra L", "L") }, { "te", ("Letra T", "T") },
            { "ene", ("Letra N", "N") }, { "de", ("Letra D", "D") }, { "erre", ("Letra R", "R") },
            { "ce", ("Letra C", "C") }, { "be", ("Letra B", "B") }, { "efe", ("Letra F", "F") },
            { "ge", ("Letra G", "G") }, { "jota", ("Letra J", "J") }, { "ve", ("Letra V", "V") },
            { "hache", ("Letra H", "H") }, { "ce_hache", ("CH", "CH") }, { "trabadas", ("Trabadas", "TR") },
        };

        /// <summary>Nombre de la medalla. Entrada: clave del catálogo (p. ej. "eme"). Salida: "Letra M".</summary>
        public static string Nombre(string clave) => datos.TryGetValue(clave, out var d) ? d.nombre : clave;

        /// <summary>Letras dentro de la medalla. Entrada: clave. Salida: p. ej. "M".</summary>
        public static string Simbolo(string clave) => datos.TryGetValue(clave, out var d) ? d.simbolo : "?";
    }

    /// <summary>
    /// Sonidos cortos hechos por código (sin archivos de audio): una fanfarria de logro y un "ding" para
    /// palabras nuevas. Son notas con forma de campana sumadas en un AudioClip.
    /// </summary>
    public static class Sonidos
    {
        static AudioSource fuente;
        static AudioClip logro, ding;

        /// <summary>Fanfarria de "¡Desbloqueaste un logro!": do-mi-sol-do subiendo y un acorde final.</summary>
        public static void Logro() => Tocar(logro != null ? logro : (logro = Crear("Logro",
            (523.25f, 0.00f, 0.25f), (659.25f, 0.11f, 0.25f), (783.99f, 0.22f, 0.25f),
            (1046.5f, 0.33f, 0.9f), (1318.5f, 0.33f, 0.9f), (1567.98f, 0.33f, 0.9f))));

        /// <summary>"Ding" corto de dos notas para una palabra nueva.</summary>
        public static void Ding() => Tocar(ding != null ? ding : (ding = Crear("Ding",
            (880f, 0.00f, 0.35f), (1318.5f, 0.09f, 0.6f))));

        static void Tocar(AudioClip clip)
        {
            if (fuente == null)
            {
                var go = new GameObject("Sonidos");
                Object.DontDestroyOnLoad(go);
                fuente = go.AddComponent<AudioSource>();
                fuente.playOnAwake = false;
            }
            fuente.PlayOneShot(clip, 0.8f);
        }

        /// <summary>
        /// Arma un clip con notas tipo campana (seno + un armónico, ataque rápido y caída exponencial).
        /// Entradas: nombre y notas (frecuencia en Hz, inicio en s, duración en s). Salida: clip mono a 44.1 kHz.
        /// </summary>
        static AudioClip Crear(string nombre, params (float hz, float inicio, float dur)[] notas)
        {
            const int frecuencia = 44100;
            float total = 0;
            foreach (var n in notas) total = Mathf.Max(total, n.inicio + n.dur);
            var datos = new float[Mathf.CeilToInt(total * frecuencia) + 1];
            foreach (var n in notas)
            {
                int ini = (int)(n.inicio * frecuencia), largo = (int)(n.dur * frecuencia);
                for (int i = 0; i < largo && ini + i < datos.Length; i++)
                {
                    float t = i / (float)frecuencia;
                    float env = Mathf.Min(1f, t / 0.008f) * Mathf.Exp(-t * 5f / n.dur);
                    float w = 2f * Mathf.PI * n.hz * t;
                    datos[ini + i] += env * (Mathf.Sin(w) * 0.7f + Mathf.Sin(2 * w) * 0.2f + Mathf.Sin(3 * w) * 0.1f) * 0.3f;
                }
            }
            var clip = AudioClip.Create(nombre, datos.Length, 1, frecuencia, false);
            clip.SetData(datos, 0);
            return clip;
        }
    }

    /// <summary>
    /// Aviso que baja desde arriba cuando se gana una medalla: "¡Nuevo logro!" con la medalla y su nombre.
    /// Suena la fanfarria, se queda unos segundos y se va. Si llegan varias, salen una tras otra.
    /// </summary>
    public class AvisoLogro : MonoBehaviour
    {
        static AvisoLogro instancia;
        readonly Queue<string> cola = new Queue<string>();
        RectTransform tarjeta;
        Text titulo, nombre, simbolo;
        Image medalla;
        bool mostrando;

        /// <summary>Muestra el aviso de una medalla nueva. Entrada: clave de la medalla (p. ej. "eme").</summary>
        public static void Mostrar(string clave)
        {
            if (instancia == null)
            {
                var go = EstiloUI.Lienzo("AvisoLogro", 40);
                DontDestroyOnLoad(go);
                go.GetComponent<GraphicRaycaster>().enabled = false;
                instancia = go.AddComponent<AvisoLogro>();
                instancia.Armar();
            }
            instancia.cola.Enqueue(clave);
            if (!instancia.mostrando) instancia.StartCoroutine(instancia.Siguiente());
        }

        void Armar()
        {
            tarjeta = EstiloUI.Caja("Tarjeta", transform, new Vector2(0.5f, 1f), new Vector2(0, 300), new Vector2(940, 250), Color.white).rectTransform;
            tarjeta.pivot = new Vector2(0.5f, 1f);
            var franja = EstiloUI.Caja("Franja", tarjeta, new Vector2(0f, 0.5f), new Vector2(18, 0), new Vector2(36, 250), new Color(1f, 0.72f, 0.10f));
            franja.rectTransform.pivot = new Vector2(0f, 0.5f);
            medalla = EstiloUI.Caja("Medalla", tarjeta, new Vector2(0f, 0.5f), new Vector2(170, 0), new Vector2(180, 180), EstiloUI.Colores[0]);
            simbolo = EstiloUI.Texto(medalla.transform, "", 80, Color.white, true);
            EstiloUI.Llenar(simbolo.rectTransform);
            titulo = EstiloUI.Texto(tarjeta, "¡Nuevo logro!", 70, new Color(0.85f, 0.55f, 0.05f), true, TextAnchor.MiddleLeft);
            titulo.rectTransform.anchorMin = titulo.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            titulo.rectTransform.pivot = new Vector2(0f, 0.5f);
            titulo.rectTransform.anchoredPosition = new Vector2(300, 40);
            nombre = EstiloUI.Texto(tarjeta, "", 56, EstiloUI.TextoOscuro, false, TextAnchor.MiddleLeft);
            nombre.rectTransform.anchorMin = nombre.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            nombre.rectTransform.pivot = new Vector2(0f, 0.5f);
            nombre.rectTransform.anchoredPosition = new Vector2(300, -45);
        }

        IEnumerator Siguiente()
        {
            mostrando = true;
            while (cola.Count > 0)
            {
                string clave = cola.Dequeue();
                int i = new List<string>(LetrAR.Core.Catalogo.Insignias.Keys).IndexOf(clave);
                medalla.color = EstiloUI.Colores[Mathf.Max(0, i) % EstiloUI.Colores.Length];
                simbolo.text = Medallas.Simbolo(clave);
                simbolo.fontSize = simbolo.text.Length > 2 ? 48 : 80;
                nombre.text = "Medalla: " + Medallas.Nombre(clave);
                Sonidos.Logro();
                yield return Mover(300, -70, 0.35f);
                float fin = Time.unscaledTime + 3f;
                while (Time.unscaledTime < fin)
                {
                    medalla.transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 6f) * 0.05f);
                    yield return null;
                }
                yield return Mover(-70, 300, 0.3f);
            }
            mostrando = false;
        }

        IEnumerator Mover(float desde, float hasta, float dur)
        {
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / dur)
            {
                float k = 1f - Mathf.Pow(1f - t, 3f);
                tarjeta.anchoredPosition = new Vector2(0, Mathf.Lerp(desde, hasta, k));
                yield return null;
            }
            tarjeta.anchoredPosition = new Vector2(0, hasta);
        }
    }
}
