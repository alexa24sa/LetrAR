using System.IO;
using System.Linq;
using LetrAR.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LetrAR.Editor
{
    /// <summary>
    /// Foto de revisión de todas las cartillas con su modelo 3D encima (Docs/capturas/modelos_N.png).
    /// Se toma en el editor sin entrar a Play ni iniciar Vuforia: cada cartilla es un plano con su imagen
    /// y encima se crea el mismo contenido que en la app (ContenidoCartilla).
    /// </summary>
    public static class VistaModelos
    {
        const int Columnas = 7, Filas = 5, Celda = 300;

        [MenuItem("LetrAR/Foto de todas las cartillas con su modelo")]
        public static void Tomar()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.6f);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional;
            sol.transform.rotation = Quaternion.Euler(50, -30, 0);
            sol.intensity = 1.1f;

            var cam = new GameObject("Camara").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.85f, 0.88f, 0.92f);
            cam.fieldOfView = 40;
            cam.nearClipPlane = 0.01f;
            var rt = new RenderTexture(Celda, Celda, 24) { antiAliasing = 4 };
            cam.targetTexture = rt;

            var cartillas = Catalogo.Cartillas.ToList();
            int porHoja = Columnas * Filas;
            Directory.CreateDirectory("Docs/capturas");
            for (int hoja = 0; hoja * porHoja < cartillas.Count; hoja++)
            {
                var salida = new Texture2D(Columnas * Celda, Filas * Celda, TextureFormat.RGB24, false);
                for (int k = 0; k < porHoja; k++)
                {
                    int i = hoja * porHoja + k;
                    var pixeles = Enumerable.Repeat(Color.white, Celda * Celda).ToArray();
                    if (i < cartillas.Count)
                    {
                        var raiz = Cartilla(cartillas[i]);
                        cam.transform.position = new Vector3(0, 0.13f, -0.17f);
                        cam.transform.LookAt(new Vector3(0, 0.035f, 0));
                        cam.Render();
                        RenderTexture.active = rt;
                        var tmp = new Texture2D(Celda, Celda, TextureFormat.RGB24, false);
                        tmp.ReadPixels(new Rect(0, 0, Celda, Celda), 0, 0);
                        RenderTexture.active = null;
                        pixeles = tmp.GetPixels();
                        Object.DestroyImmediate(tmp);
                        Object.DestroyImmediate(raiz);
                    }
                    salida.SetPixels((k % Columnas) * Celda, (Filas - 1 - k / Columnas) * Celda, Celda, Celda, pixeles);
                }
                File.WriteAllBytes($"Docs/capturas/modelos_{hoja + 1}.png", salida.EncodeToPNG());
                Object.DestroyImmediate(salida);
            }
            Debug.Log("[VistaModelos] Listo");
        }

        /// <summary>
        /// Saca una miniatura con fondo transparente de cada figura, vista de frente (igual que en la app,
        /// donde la figura mira al celular). Se usan en el panel de abajo del módulo de tarjetas.
        /// Salida: Assets/LetrAR/Resources/Miniaturas/&lt;figura&gt;.png (256 × 256).
        /// </summary>
        [MenuItem("LetrAR/Miniaturas de las figuras")]
        public static void Miniaturas()
        {
            const int tam = 256;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.6f, 0.6f, 0.65f);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional;
            sol.transform.rotation = Quaternion.Euler(30, 200, 0);
            sol.intensity = 1.1f;

            var cam = new GameObject("Camara").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.fieldOfView = 30;
            cam.nearClipPlane = 0.01f;
            var rt = new RenderTexture(tam, tam, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            cam.targetTexture = rt;
            // La figura tiene su frente hacia +Z; la cámara la ve desde +Z.
            cam.transform.position = new Vector3(0, 0.055f, 0.2f);
            cam.transform.LookAt(new Vector3(0, 0.036f, 0));

            const string carpeta = "Assets/LetrAR/Resources/Miniaturas";
            Directory.CreateDirectory(carpeta);
            foreach (var figura in Catalogo.Cartillas.Select(c => c.Figura).Distinct())
            {
                var c = Catalogo.Cartillas.First(x => x.Figura == figura);
                var raiz = new GameObject("Raiz");
                var contenido = ContenidoCartilla.Crear(raiz.transform, c, 0.09f);
                foreach (var t in contenido.GetComponentsInChildren<TextMesh>(true)) t.gameObject.SetActive(false);
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, tam, tam), 0, 0);
                RenderTexture.active = null;
                File.WriteAllBytes($"{carpeta}/{figura}.png", tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                Object.DestroyImmediate(raiz);
            }
            AssetDatabase.Refresh();
            Debug.Log("[VistaModelos] Miniaturas listas");
        }

        /// <summary>
        /// Foto de revisión del panel de abajo del módulo de tarjetas: una tarjeta sola (O de oso) y una palabra
        /// formada con dos (MA + NO). Salida: Docs/capturas/panel_palabra.png.
        /// </summary>
        [MenuItem("LetrAR/Foto del panel de la palabra")]
        public static void FotoPanel()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            const int w = 540, h = 960;
            var cam = new GameObject("Camara").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.30f, 0.32f, 0.35f);
            var rt = new RenderTexture(w, h, 24) { antiAliasing = 4 };
            cam.targetTexture = rt;
            var salida = new Texture2D(w * 2, h, TextureFormat.RGB24, false);
            for (int i = 0; i < 2; i++)
            {
                var panel = PanelPalabra.Crear();
                var canvas = panel.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                canvas.planeDistance = 1;
                if (i == 0) panel.MostrarCartilla(Catalogo.Buscar("O"));
                else panel.MostrarPalabra("mano", new[] { "MA", "NO" });
                Canvas.ForceUpdateCanvases();
                foreach (var l in panel.GetComponentsInChildren<UnityEngine.UI.LayoutGroup>()) UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)l.transform);
                cam.Render();
                RenderTexture.active = rt;
                salida.ReadPixels(new Rect(0, 0, w, h), i * w, 0);
                RenderTexture.active = null;
                Object.DestroyImmediate(panel.gameObject);
            }
            Directory.CreateDirectory("Docs/capturas");
            File.WriteAllBytes("Docs/capturas/panel_palabra.png", salida.EncodeToPNG());
            Debug.Log("[VistaModelos] Panel listo");
        }

        static GameObject Cartilla(LetrAR.Core.Cartilla c)
        {
            var raiz = new GameObject("Cartilla_" + c.Silaba);
            var plano = GameObject.CreatePrimitive(PrimitiveType.Quad);
            plano.transform.SetParent(raiz.transform, false);
            plano.transform.localRotation = Quaternion.Euler(90, 0, 0);
            plano.transform.localScale = new Vector3(0.09f, 0.12f, 1);
            var mat = new Material(Shader.Find("Unlit/Texture")) { mainTexture = Resources.Load<Texture2D>("Cartillas/" + c.Silaba) };
            plano.GetComponent<MeshRenderer>().sharedMaterial = mat;
            ContenidoCartilla.Crear(raiz.transform, c, 0.09f);
            return raiz;
        }
    }
}
