using System;
using System.Collections.Generic;
using System.Linq;
using LetrAR.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LetrAR
{
    /// <summary>
    /// Módulo 3, reto "arma la palabra": la voz dice una palabra y la persona arrastra las sílabas
    /// (revueltas) a los espacios en el orden correcto.
    /// </summary>
    public class ArmarPalabra : MonoBehaviour
    {
        /// <summary>Se llama al terminar la palabra correctamente.</summary>
        public event Action AlTerminar;

        readonly List<RectTransform> espacios = new List<RectTransform>();
        readonly List<GameObject> creados = new List<GameObject>();
        List<string> objetivo;
        string palabra;
        string[] colocadas;

        /// <summary>Inicia una ronda con una palabra al azar del catálogo.</summary>
        public void Iniciar()
        {
            Limpiar();
            var lista = Catalogo.Palabras.ToList();
            var elegida = lista[UnityEngine.Random.Range(0, lista.Count)];
            palabra = elegida.Value;
            objetivo = Silabificador.Dividir(elegida.Key);
            colocadas = new string[objetivo.Count];

            float ancho = 300f, sep = 30f;
            float inicioX = -(objetivo.Count * ancho + (objetivo.Count - 1) * sep) / 2f + ancho / 2f;
            for (int i = 0; i < objetivo.Count; i++)
            {
                var e = Caja($"Espacio{i}", new Color(1, 1, 1, 0.25f), new Vector2(inicioX + i * (ancho + sep), 350), new Vector2(ancho, 260), "");
                e.GetComponent<Image>().raycastTarget = false;
                espacios.Add(e);
            }
            var revueltas = objetivo.Select((s, i) => (s, i)).OrderBy(_ => UnityEngine.Random.value).ToList();
            if (revueltas.Select(r => r.i).SequenceEqual(Enumerable.Range(0, objetivo.Count))) revueltas.Reverse();
            for (int i = 0; i < revueltas.Count; i++)
            {
                var ficha = Caja($"Ficha_{revueltas[i].s}", Color.white, new Vector2(inicioX + i * (ancho + sep), -250), new Vector2(ancho, 260), revueltas[i].s);
                var arrastre = ficha.gameObject.AddComponent<FichaArrastrable>();
                arrastre.Silaba = revueltas[i].s;
                arrastre.Duenio = this;
            }
            Voz.Instancia.Decir($"Arma la palabra: {palabra}. Arrastra las sílabas hacia arriba.");
        }

        /// <summary>
        /// Coloca una ficha en el espacio más cercano si está encima de uno.
        /// Entradas: ficha soltada. Salida: true si quedó en un espacio.
        /// </summary>
        public bool Soltar(FichaArrastrable ficha)
        {
            var rt = (RectTransform)ficha.transform;
            for (int i = 0; i < espacios.Count; i++)
            {
                if (Vector2.Distance(rt.anchoredPosition, espacios[i].anchoredPosition) > 160f || colocadas[i] != null) continue;
                rt.anchoredPosition = espacios[i].anchoredPosition;
                colocadas[i] = ficha.Silaba;
                ficha.Espacio = i;
                Voz.Instancia.Decir(ficha.Silaba.ToLowerInvariant());
                Revisar();
                return true;
            }
            return false;
        }

        /// <summary>Libera el espacio que ocupaba una ficha al volver a tomarla.</summary>
        public void Liberar(FichaArrastrable ficha)
        {
            if (ficha.Espacio >= 0) colocadas[ficha.Espacio] = null;
            ficha.Espacio = -1;
        }

        void Revisar()
        {
            if (colocadas.Any(c => c == null)) return;
            if (colocadas.SequenceEqual(objetivo))
            {
                Voz.Instancia.Decir($"¡Muy bien! {string.Join("... ", objetivo.Select(s => s.ToLowerInvariant()))}... {palabra}.");
                if (AppLetrAR.Instancia.Progreso.RegistrarPalabra(palabra)) Sonidos.Ding();
                foreach (var s in objetivo) AppLetrAR.Instancia.Aprender(s);
                AlTerminar?.Invoke();
            }
            else
            {
                Voz.Instancia.Decir($"Dice {string.Concat(colocadas).ToLowerInvariant()}. Intenta otra vez: {palabra}.");
            }
        }

        /// <summary>Quita las fichas y espacios de la ronda.</summary>
        public void Limpiar()
        {
            foreach (var go in creados) Destroy(go);
            creados.Clear();
            espacios.Clear();
        }

        RectTransform Caja(string nombre, Color color, Vector2 pos, Vector2 tam, string texto)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            creados.Add(go);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = tam;
            go.GetComponent<Image>().color = color;
            if (texto != "")
            {
                var t = new GameObject("Texto", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
                t.transform.SetParent(go.transform, false);
                var trt = t.rectTransform;
                trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = trt.offsetMax = Vector2.zero;
                t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                t.text = texto; t.fontSize = 170; t.fontStyle = FontStyle.Bold;
                t.alignment = TextAnchor.MiddleCenter; t.color = Color.black; t.raycastTarget = false;
            }
            return rt;
        }
    }

    /// <summary>Ficha de sílaba que se arrastra con el dedo.</summary>
    public class FichaArrastrable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        public string Silaba;
        public ArmarPalabra Duenio;
        public int Espacio = -1;
        Vector2 origen;
        RectTransform rt;
        Canvas canvas;

        void Awake()
        {
            rt = (RectTransform)transform;
            canvas = GetComponentInParent<Canvas>();
            origen = rt.anchoredPosition;
        }

        public void OnBeginDrag(PointerEventData e)
        {
            Duenio.Liberar(this);
            transform.SetAsLastSibling();
        }

        public void OnDrag(PointerEventData e) => rt.anchoredPosition += e.delta / canvas.scaleFactor;

        public void OnEndDrag(PointerEventData e)
        {
            if (!Duenio.Soltar(this)) rt.anchoredPosition = origen;
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (!e.dragging) Voz.Instancia.Decir(Silaba.ToLowerInvariant());
        }
    }
}
