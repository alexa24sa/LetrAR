using UnityEngine;
using UnityEngine.UI;

namespace LetrAR
{
    /// <summary>
    /// Completa la pantalla de inicio sin tocar la escena: pone el nombre de la app arriba, el nombre de cada
    /// modo debajo de su ícono y un pequeño rebote al tocar los botones. Los nombres ayudan a quien acompaña
    /// a la persona; la voz sigue explicando todo para quien no sabe leer.
    /// </summary>
    public class DecoradoInicio : MonoBehaviour
    {
        static readonly (string boton, string nombre)[] Grandes =
        {
            ("Boton_cartillas", "Tarjetas"), ("Boton_mundo", "Lee tu mundo"),
            ("Boton_juego", "Juego"), ("Boton_lector", "Lector"),
        };

        void Start()
        {
            var titulo = EstiloUI.Texto(transform, "<color=#FFFFFF>Letr</color><color=#FFB81A>AR</color>", 170, Color.white, true);
            titulo.supportRichText = true;
            titulo.rectTransform.anchorMin = titulo.rectTransform.anchorMax = new Vector2(0.5f, 0.905f);
            var sub = EstiloUI.Texto(transform, "Aprende a leer con tu cámara", 52, new Color(1f, 1f, 1f, 0.85f));
            sub.rectTransform.anchorMin = sub.rectTransform.anchorMax = new Vector2(0.5f, 0.855f);

            foreach (var (nombreBoton, nombre) in Grandes)
            {
                var b = transform.Find(nombreBoton) as RectTransform;
                if (b == null) continue;
                b.gameObject.AddComponent<Rebote>();
                var t = EstiloUI.Texto(transform, nombre, 56, Color.white, true);
                t.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(3, -3);
                t.rectTransform.anchorMin = t.rectTransform.anchorMax = b.anchorMin;
                t.rectTransform.anchoredPosition = b.anchoredPosition - new Vector2(0, b.sizeDelta.y * 0.5f + 45);
            }
            foreach (var nombreBoton in new[] { "Boton_progreso", "Boton_voz" })
                if (transform.Find(nombreBoton) is RectTransform b) b.gameObject.AddComponent<Rebote>();
        }
    }
}
