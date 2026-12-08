using LetrAR.Core;
using UnityEngine;

namespace LetrAR
{
    /// <summary>
    /// Contenido 3D que aparece sobre una cartilla: el modelo de la palabra ejemplo (Resources/Modelos/&lt;figura&gt;,
    /// modelos low poly de Poly Pizza importados con glTFast) o, si no hay modelo, una figura hecha con
    /// primitivas; la sílaba flotando y una animación suave.
    /// </summary>
    public class ContenidoCartilla : MonoBehaviour
    {
        Transform figura, texto;
        float fase, ancho;

        /// <summary>
        /// Crea el contenido sobre un target.
        /// Entradas: transform del target, datos de la cartilla y ancho impreso en metros.
        /// Salida: componente creado (hijo del target).
        /// </summary>
        public static ContenidoCartilla Crear(Transform padre, Cartilla c, float ancho, Texture2D tarjeta = null)
        {
            var raiz = new GameObject($"Contenido_{c.Silaba}");
            raiz.transform.SetParent(padre, false);
            var comp = raiz.AddComponent<ContenidoCartilla>();
            comp.fase = Random.value * 6f;
            comp.ancho = ancho;
            if (tarjeta != null) TarjetaFija(raiz.transform, tarjeta, ancho);

            var prefab = Resources.Load<GameObject>($"Modelos/{c.Figura}");
            GameObject fig;
            if (prefab != null)
            {
                fig = Normalizar(Instantiate(prefab), ancho * 0.75f, Giro(c.Figura));
                fig.transform.SetParent(raiz.transform, false);
                fig.transform.localPosition = new Vector3(0, ancho * 0.4f, 0);
            }
            else
            {
                fig = FiguraBasica(c, ancho);
                fig.transform.SetParent(raiz.transform, false);
                fig.transform.localPosition = new Vector3(0, ancho * 0.45f, 0);
            }
            comp.figura = fig.transform;

            var texto = CrearTexto(c.Silaba, raiz.transform, ancho * 0.2f, new Color(1f, 1f, 1f));
            texto.transform.localPosition = new Vector3(0, ancho * 0.4f, -ancho * 0.5f);
            texto.gameObject.AddComponent<MirarCamara>();
            comp.texto = texto.transform;
            return comp;
        }

        /// <summary>
        /// Pone encima de la tarjeta real una copia en 3D (una placa con grosor y la imagen arriba) que no se mueve;
        /// el modelo flota sobre ella. Así se ve que la tarjeta "salió" del papel.
        /// Entradas: padre (sobre el target), imagen de la tarjeta y ancho impreso en metros.
        /// </summary>
        static void TarjetaFija(Transform padre, Texture2D imagen, float ancho)
        {
            float alto = ancho * imagen.height / imagen.width, grosor = ancho * 0.05f;
            var placa = Primitiva(PrimitiveType.Cube, padre, new Color(0.93f, 0.93f, 0.95f),
                new Vector3(0, grosor * 0.5f, 0), new Vector3(ancho, grosor, alto));
            placa.name = "Tarjeta3D";
            var cara = Primitiva(PrimitiveType.Quad, placa.transform, Color.white,
                new Vector3(0, 0.501f, 0), Vector3.one, Quaternion.Euler(90, 0, 0));
            cara.name = "Imagen";
            cara.GetComponent<Renderer>().material.mainTexture = imagen;
        }

        /// <summary>Muestra u oculta la figura y su sílaba. Se usa al formar una palabra que tiene modelo propio.</summary>
        public void MostrarFigura(bool ver)
        {
            if (figura != null && figura.gameObject.activeSelf != ver) figura.gameObject.SetActive(ver);
            if (texto != null && texto.gameObject.activeSelf != ver) texto.gameObject.SetActive(ver);
        }

        /// <summary>
        /// Crea un texto 3D legible desde cualquier ángulo.
        /// Entradas: contenido, padre (puede ser null), alto aproximado en metros y color.
        /// Salida: TextMesh creado.
        /// </summary>
        public static TextMesh CrearTexto(string contenido, Transform padre, float alto, Color color)
        {
            var go = new GameObject("Texto");
            if (padre != null) go.transform.SetParent(padre, false);
            var tm = go.AddComponent<TextMesh>();
            tm.text = contenido;
            tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tm.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
            tm.fontSize = 120;
            tm.characterSize = alto / 12f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.fontStyle = FontStyle.Bold;
            tm.color = color;
            var sombra = Object.Instantiate(go, go.transform);
            Quitar(sombra.GetComponent<MirarCamara>());
            var tmS = sombra.GetComponent<TextMesh>();
            tmS.color = Color.black;
            sombra.transform.localPosition = new Vector3(0.6f, -0.6f, 0.3f);
            sombra.transform.localScale = Vector3.one;
            return tm;
        }

        /// <summary>
        /// Cada modelo viene de un autor distinto, con su propia escala y origen. Lo mete en un contenedor
        /// que lo deja centrado en su origen y con su lado más grande del tamaño indicado.
        /// También detiene sus animaciones (algunos animales traen varias y la primera no siempre es la buena).
        /// Entradas: instancia del modelo y tamaño en metros. Salida: contenedor.
        /// </summary>
        /// <summary>Destruye un objeto en Play o en el editor (las fotos de revisión se toman sin entrar a Play).</summary>
        static void Quitar(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o); else DestroyImmediate(o);
        }

        /// <summary>
        /// Giro extra para las figuras que de frente no se reconocen: animales y vehículos se ven mejor de lado,
        /// y las cosas que vienen acostadas (rueda, cuchara, dona) se levantan hacia el celular.
        /// Entrada: nombre de la figura. Salida: rotación a aplicar al modelo.
        /// </summary>
        static Quaternion Giro(string figura)
        {
            switch (figura)
            {
                case "bicicleta": case "barco": case "delfin": case "moto": case "tren": case "trompeta":
                case "vaca": case "rinoceronte": case "hipopotamo": case "oso": case "koala": case "tigre":
                case "gato": case "conejo": case "submarino":
                    return Quaternion.Euler(0, 90, 0);
                case "rueda": case "cuchara": case "llave":
                    return Quaternion.Euler(90, 0, 0);
                case "chocolate": case "dona": case "serpiente":
                    return Quaternion.Euler(60, 0, 0);
                case "nido": case "xilofono":
                    return Quaternion.Euler(40, 0, 0);
                default:
                    return Quaternion.identity;
            }
        }

        static GameObject Normalizar(GameObject modelo, float tam, Quaternion giro)
        {
            foreach (var a in modelo.GetComponentsInChildren<Animation>()) { a.playAutomatically = false; a.Stop(); }
            foreach (var a in modelo.GetComponentsInChildren<Animator>()) a.enabled = false;
            foreach (var col in modelo.GetComponentsInChildren<Collider>()) Quitar(col);
            modelo.transform.SetPositionAndRotation(Vector3.zero, giro);
            var renders = modelo.GetComponentsInChildren<Renderer>();
            var b = renders.Length > 0 ? renders[0].bounds : new Bounds(Vector3.zero, Vector3.one);
            foreach (var r in renders) b.Encapsulate(r.bounds);
            var contenedor = new GameObject("Modelo");
            modelo.transform.SetParent(contenedor.transform, false);
            modelo.transform.localPosition = -b.center;
            float mayor = Mathf.Max(b.size.x, b.size.y, b.size.z);
            contenedor.transform.localScale = Vector3.one * (mayor > 0.0001f ? tam / mayor : 1f);
            return contenedor;
        }

        static GameObject FiguraBasica(Cartilla c, float ancho)
        {
            var color = new Color(c.R, c.G, c.B);
            var raiz = new GameObject($"Figura_{c.Figura}");
            var cuerpo = Primitiva(PrimitiveType.Sphere, raiz.transform, color, Vector3.zero, Vector3.one * ancho * 0.45f);
            switch (c.Figura)
            {
                case "abeja":
                    cuerpo.transform.localScale = new Vector3(0.5f, 0.32f, 0.32f) * ancho;
                    for (int i = -1; i <= 1; i++) Primitiva(PrimitiveType.Cylinder, cuerpo.transform, Color.black, new Vector3(i * 0.28f, 0, 0), new Vector3(0.08f, 0.52f, 1.02f), Quaternion.Euler(0, 0, 90));
                    Primitiva(PrimitiveType.Sphere, cuerpo.transform, new Color(1, 1, 1, 0.8f), new Vector3(0, 0.55f, 0.25f), new Vector3(0.45f, 0.1f, 0.6f));
                    Primitiva(PrimitiveType.Sphere, cuerpo.transform, new Color(1, 1, 1, 0.8f), new Vector3(0, 0.55f, -0.25f), new Vector3(0.45f, 0.1f, 0.6f));
                    break;
                case "sol":
                    for (int i = 0; i < 8; i++)
                    {
                        var rot = Quaternion.Euler(0, 0, i * 45f);
                        Primitiva(PrimitiveType.Cube, cuerpo.transform, color, rot * new Vector3(0.75f, 0, 0), new Vector3(0.35f, 0.08f, 0.08f), rot);
                    }
                    break;
                case "luna":
                    Primitiva(PrimitiveType.Sphere, cuerpo.transform, new Color(0.1f, 0.1f, 0.2f), new Vector3(0.3f, 0.1f, -0.1f), Vector3.one * 0.9f);
                    break;
                case "mesa":
                    cuerpo.SetActive(false);
                    Primitiva(PrimitiveType.Cube, raiz.transform, color, new Vector3(0, ancho * 0.1f, 0), new Vector3(0.6f, 0.05f, 0.4f) * ancho);
                    foreach (var p in new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(-1, 1), new Vector2(1, 1) })
                        Primitiva(PrimitiveType.Cube, raiz.transform, color, new Vector3(p.x * 0.26f, -0.1f, p.y * 0.16f) * ancho, new Vector3(0.05f, 0.4f, 0.05f) * ancho);
                    break;
                case "taza":
                    cuerpo.SetActive(false);
                    Primitiva(PrimitiveType.Cylinder, raiz.transform, color, Vector3.zero, new Vector3(0.35f, 0.2f, 0.35f) * ancho);
                    Primitiva(PrimitiveType.Cylinder, raiz.transform, color, new Vector3(0.22f, 0, 0) * ancho, new Vector3(0.18f, 0.03f, 0.18f) * ancho, Quaternion.Euler(90, 0, 0));
                    break;
                case "pato":
                case "sapo":
                case "oso":
                    Primitiva(PrimitiveType.Sphere, cuerpo.transform, color, new Vector3(0.35f, 0.5f, 0), Vector3.one * 0.6f);
                    if (c.Figura == "pato") Primitiva(PrimitiveType.Cube, cuerpo.transform, new Color(1f, 0.5f, 0f), new Vector3(0.75f, 0.45f, 0), new Vector3(0.3f, 0.08f, 0.2f));
                    Primitiva(PrimitiveType.Sphere, cuerpo.transform, Color.black, new Vector3(0.55f, 0.65f, 0.18f), Vector3.one * 0.1f);
                    Primitiva(PrimitiveType.Sphere, cuerpo.transform, Color.black, new Vector3(0.55f, 0.65f, -0.18f), Vector3.one * 0.1f);
                    break;
                case "pera":
                case "uva":
                case "elote":
                    cuerpo.transform.localScale = new Vector3(0.35f, 0.5f, 0.35f) * ancho;
                    Primitiva(PrimitiveType.Cylinder, cuerpo.transform, new Color(0.35f, 0.2f, 0.05f), new Vector3(0, 0.6f, 0), new Vector3(0.08f, 0.15f, 0.08f));
                    break;
            }
            return raiz;
        }

        static GameObject Primitiva(PrimitiveType t, Transform padre, Color color, Vector3 pos, Vector3 escala, Quaternion? rot = null)
        {
            var go = GameObject.CreatePrimitive(t);
            Quitar(go.GetComponent<Collider>());
            go.transform.SetParent(padre, false);
            go.transform.localPosition = pos;
            go.transform.localScale = escala;
            if (rot.HasValue) go.transform.localRotation = rot.Value;
            var r = go.GetComponent<Renderer>();
            r.material.color = color;
            return go;
        }

        /// <summary>
        /// Gira la figura para que se vea parada y de frente al celular (no acostada sobre la tarjeta),
        /// con un balanceo suave; el texto de la sílaba queda debajo de la figura en la pantalla.
        /// </summary>
        void LateUpdate()
        {
            var cam = Camera.main;
            if (figura == null || cam == null) return;
            fase += Time.deltaTime;
            var frente = Quaternion.LookRotation(-cam.transform.forward, cam.transform.up);
            figura.rotation = frente * Quaternion.Euler(0, Mathf.Sin(fase * 1.3f) * 25f, 0);
            var centro = transform.position + transform.up * (ancho * 0.4f + Mathf.Sin(fase * 2f) * ancho * 0.03f);
            figura.position = centro;
            if (texto != null) texto.position = centro - cam.transform.up * (ancho * 0.5f) - cam.transform.forward * (ancho * 0.1f);
        }
    }

    /// <summary>Gira el objeto para que siempre mire a la cámara.</summary>
    public class MirarCamara : MonoBehaviour
    {
        void LateUpdate()
        {
            var cam = Camera.main;
            if (cam != null) transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position, cam.transform.up);
        }
    }
}
