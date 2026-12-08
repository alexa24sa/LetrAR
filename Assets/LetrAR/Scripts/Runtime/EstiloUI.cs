using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LetrAR
{
    /// <summary>
    /// Piezas de interfaz que comparten las pantallas hechas por código (panel de la palabra, inicio, logros):
    /// colores, esquinas redondas, textos y un Canvas propio. Así todas se ven igual.
    /// </summary>
    public static class EstiloUI
    {
        /// <summary>Colores de la app (los mismos de las sílabas del panel).</summary>
        public static readonly Color[] Colores =
        {
            new Color(0.10f, 0.45f, 0.85f), new Color(0.85f, 0.20f, 0.22f), new Color(0.15f, 0.65f, 0.30f),
            new Color(0.95f, 0.55f, 0.10f), new Color(0.55f, 0.25f, 0.80f),
        };
        public static readonly Color TextoOscuro = new Color(0.20f, 0.22f, 0.27f);
        public static readonly Color Gris = new Color(0.80f, 0.82f, 0.86f);

        static Sprite redondo;
        static Font fuente;

        /// <summary>Fuente de la app.</summary>
        public static Font Fuente => fuente != null ? fuente : (fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));

        /// <summary>Rectángulo con esquinas redondas que se estira sin deformarse (9-slice). Se genera una vez.</summary>
        public static Sprite Redondo
        {
            get
            {
                if (redondo != null) return redondo;
                const int n = 96, r = 40;
                var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                var px = new Color32[n * n];
                for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, r, n - r), cy = Mathf.Clamp(y + 0.5f, r, n - r);
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(r - d + 0.5f) * 255));
                }
                tex.SetPixels32(px);
                tex.Apply();
                redondo = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
                return redondo;
            }
        }

        static Sprite circulo;

        /// <summary>Círculo lleno con borde suave (para medallas y puntos del carrusel).</summary>
        public static Sprite Circulo
        {
            get
            {
                if (circulo != null) return circulo;
                const int n = 128;
                var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                var px = new Color32[n * n];
                for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(n / 2f - d) * 255));
                }
                tex.SetPixels32(px);
                tex.Apply();
                circulo = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100);
                return circulo;
            }
        }

        /// <summary>
        /// Canvas propio a pantalla completa (referencia 1080 × 1920, igual que la escena).
        /// Entradas: nombre y orden de dibujo (más alto = encima). Salida: el GameObject del Canvas.
        /// </summary>
        public static GameObject Lienzo(string nombre, int orden)
        {
            var go = new GameObject(nombre, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = orden;
            var esc = go.GetComponent<CanvasScaler>();
            esc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            esc.referenceResolution = new Vector2(1080, 1920);
            esc.matchWidthOrHeight = 0.5f;
            return go;
        }

        /// <summary>RectTransform hijo anclado en un punto. Entradas: nombre, padre, ancla, posición y tamaño.</summary>
        public static RectTransform Rect(string nombre, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam)
        {
            var go = new GameObject(nombre, typeof(RectTransform));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = ancla;
            rt.anchoredPosition = pos;
            rt.sizeDelta = tam;
            return rt;
        }

        /// <summary>Hace que un RectTransform ocupe todo su padre.</summary>
        public static RectTransform Llenar(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        /// <summary>Caja redonda de un color. Salida: la imagen.</summary>
        public static Image Caja(string nombre, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam, Color color)
        {
            var img = Rect(nombre, padre, ancla, pos, tam).gameObject.AddComponent<Image>();
            img.sprite = Redondo; img.type = Image.Type.Sliced; img.color = color;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>Texto. Entradas: padre, contenido, tamaño de letra, color, negritas y alineación.</summary>
        public static Text Texto(Transform padre, string contenido, int tam, Color color, bool negritas = false, TextAnchor alinear = TextAnchor.MiddleCenter)
        {
            var t = new GameObject("Texto", typeof(RectTransform)).AddComponent<Text>();
            t.transform.SetParent(padre, false);
            t.font = Fuente; t.text = contenido; t.fontSize = tam; t.color = color;
            t.fontStyle = negritas ? FontStyle.Bold : FontStyle.Normal;
            t.alignment = alinear; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        /// <summary>Color más oscuro (para sombras y bordes).</summary>
        public static Color Oscurecer(Color c, float f = 0.75f) => new Color(c.r * f, c.g * f, c.b * f, c.a);
    }

    /// <summary>Al tocar un botón se encoge un poco y regresa con un rebote: se siente que sí se presionó.</summary>
    public class Rebote : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        float objetivo = 1f, escala = 1f, velocidad;

        public void OnPointerDown(PointerEventData e) => objetivo = 0.9f;
        public void OnPointerUp(PointerEventData e) => objetivo = 1f;

        void Update()
        {
            // Resorte simple: llega al objetivo y se pasa un poquito.
            velocidad += (objetivo - escala) * 300f * Time.unscaledDeltaTime;
            velocidad *= Mathf.Exp(-14f * Time.unscaledDeltaTime);
            escala += velocidad * Time.unscaledDeltaTime;
            transform.localScale = Vector3.one * escala;
        }
    }
}
