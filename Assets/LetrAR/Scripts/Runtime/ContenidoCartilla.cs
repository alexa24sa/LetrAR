using LetrAR.Core;
using UnityEngine;

namespace LetrAR
{
    /// <summary>
    /// Contenido 3D que aparece sobre una cartilla: la figura de la palabra ejemplo (o un modelo de
    /// Resources/Modelos/&lt;figura&gt; si existe), la sílaba flotando y una animación suave.
    /// </summary>
    public class ContenidoCartilla : MonoBehaviour
    {
        Transform figura;
        float fase;

        /// <summary>
        /// Crea el contenido sobre un target.
        /// Entradas: transform del target, datos de la cartilla y ancho impreso en metros.
        /// Salida: componente creado (hijo del target).
        /// </summary>
        public static ContenidoCartilla Crear(Transform padre, Cartilla c, float ancho)
        {
            var raiz = new GameObject($"Contenido_{c.Silaba}");
            raiz.transform.SetParent(padre, false);
            var comp = raiz.AddComponent<ContenidoCartilla>();
            comp.fase = Random.value * 6f;

            var prefab = Resources.Load<GameObject>($"Modelos/{c.Figura}");
            GameObject fig;
            if (prefab != null)
            {
                fig = Instantiate(prefab, raiz.transform);
                fig.transform.localScale = Vector3.one * ancho * 0.6f;
            }
            else
            {
                fig = FiguraBasica(c, ancho);
                fig.transform.SetParent(raiz.transform, false);
            }
            fig.transform.localPosition = new Vector3(0, ancho * 0.45f, 0);
            comp.figura = fig.transform;

            var texto = CrearTexto(c.Silaba, raiz.transform, ancho * 0.25f, new Color(1f, 1f, 1f));
            texto.transform.localPosition = new Vector3(0, ancho * 1.05f, 0);
            texto.gameObject.AddComponent<MirarCamara>();
            return comp;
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
            Object.Destroy(sombra.GetComponent<MirarCamara>());
            var tmS = sombra.GetComponent<TextMesh>();
            tmS.color = Color.black;
            sombra.transform.localPosition = new Vector3(0.6f, -0.6f, 0.3f);
            sombra.transform.localScale = Vector3.one;
            return tm;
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
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(padre, false);
            go.transform.localPosition = pos;
            go.transform.localScale = escala;
            if (rot.HasValue) go.transform.localRotation = rot.Value;
            var r = go.GetComponent<Renderer>();
            r.material.color = color;
            return go;
        }

        void Update()
        {
            if (figura == null) return;
            fase += Time.deltaTime;
            figura.localRotation = Quaternion.Euler(0, fase * 40f, 0);
            var p = figura.localPosition;
            figura.localPosition = new Vector3(p.x, p.y + Mathf.Sin(fase * 2f) * 0.00008f, p.z);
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
