using System.Collections.Generic;
using System.Linq;
using LetrAR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LetrAR
{
    /// <summary>
    /// Módulo 3, reto "escucha y toca": la voz dice una sílaba y la persona toca la correcta entre tres.
    /// Prefiere sílabas ya coleccionadas para reforzarlas. Se dibuja dentro del panel donde vive.
    /// </summary>
    public class JuegoSilabas : MonoBehaviour
    {
        readonly List<Button> opciones = new List<Button>();
        Image resultado;
        string correcta;
        int aciertosSeguidos, ronda;
        ArmarPalabra armar;

        void Awake()
        {
            armar = gameObject.AddComponent<ArmarPalabra>();
            armar.AlTerminar += () => Invoke(nameof(NuevaRonda), 3.5f);
            var fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            for (int i = 0; i < 3; i++)
            {
                var go = new GameObject($"Opcion{i}", typeof(RectTransform), typeof(Image), typeof(Button));
                go.transform.SetParent(transform, false);
                var rt = (RectTransform)go.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.68f - i * 0.22f);
                rt.sizeDelta = new Vector2(700, 340);
                go.GetComponent<Image>().color = Color.white;
                var t = new GameObject("Texto", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
                t.transform.SetParent(go.transform, false);
                var trt = t.rectTransform;
                trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = trt.offsetMax = Vector2.zero;
                t.font = fuente; t.fontSize = 220; t.fontStyle = FontStyle.Bold;
                t.alignment = TextAnchor.MiddleCenter; t.color = Color.black;
                var b = go.GetComponent<Button>();
                b.onClick.AddListener(() => Elegir(t.text));
                opciones.Add(b);
            }
            var r = new GameObject("Resultado", typeof(RectTransform), typeof(Image));
            r.transform.SetParent(transform, false);
            var rrt = (RectTransform)r.transform;
            rrt.anchorMin = rrt.anchorMax = new Vector2(0.5f, 0.5f);
            rrt.sizeDelta = new Vector2(600, 600);
            resultado = r.GetComponent<Image>();
            resultado.raycastTarget = false;
            r.SetActive(false);
        }

        void OnEnable()
        {
            aciertosSeguidos = 0;
            Invoke(nameof(NuevaRonda), 2.5f);
        }

        void OnDisable()
        {
            CancelInvoke();
            if (armar != null) armar.Limpiar();
        }

        void NuevaRonda()
        {
            resultado.gameObject.SetActive(false);
            armar.Limpiar();
            ronda++;
            bool tocaArmar = ronda % 3 == 0;
            foreach (var o in opciones) o.gameObject.SetActive(!tocaArmar);
            if (tocaArmar)
            {
                armar.Iniciar();
                return;
            }
            var todas = Catalogo.Cartillas.Select(c => c.Silaba).ToList();
            var conocidas = AppLetrAR.Instancia.Progreso.Silabas.Where(todas.Contains).ToList();
            var fuente = conocidas.Count >= 3 && Random.value < 0.7f ? conocidas : todas;
            correcta = fuente[Random.Range(0, fuente.Count)];
            var distractores = todas.Where(s => s != correcta).OrderBy(_ => Random.value).Take(2);
            var opcionesRonda = distractores.Append(correcta).OrderBy(_ => Random.value).ToList();
            for (int i = 0; i < opciones.Count; i++)
            {
                opciones[i].GetComponentInChildren<Text>().text = opcionesRonda[i];
                opciones[i].interactable = true;
            }
            DecirReto();
        }

        /// <summary>Vuelve a decir la sílaba que hay que tocar.</summary>
        public void DecirReto() => Voz.Instancia.Decir($"Toca: {correcta.ToLowerInvariant()}");

        void Elegir(string silaba)
        {
            bool bien = silaba == correcta;
            resultado.sprite = Resources.Load<Sprite>(bien ? "Iconos/bien" : "Iconos/otra_vez");
            resultado.gameObject.SetActive(true);
            if (bien)
            {
                foreach (var o in opciones) o.interactable = false;
                aciertosSeguidos++;
                Voz.Instancia.Decir(aciertosSeguidos % 3 == 0 ? "¡Excelente! Llevas tres seguidas." : "¡Muy bien!");
                AppLetrAR.Instancia.Aprender(correcta);
                Invoke(nameof(NuevaRonda), 2f);
            }
            else
            {
                aciertosSeguidos = 0;
                Voz.Instancia.Decir($"Esa es {silaba.ToLowerInvariant()}. Intenta otra vez.");
                Invoke(nameof(DecirReto), 2.2f);
                Invoke(nameof(OcultarResultado), 1.2f);
            }
        }

        void OcultarResultado() => resultado.gameObject.SetActive(false);
    }
}
