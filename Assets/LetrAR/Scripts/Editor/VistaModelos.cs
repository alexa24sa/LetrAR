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
