using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using LetrAR.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Vuforia;
using Object = UnityEngine.Object;

namespace LetrAR.Editor
{
    /// <summary>
    /// Toma las capturas de pantalla de la guía de uso (Docs/capturas). Abre la escena, entra a Play con la
    /// ventana Game en vertical (540 × 960) y recorre las pantallas de la app. Como en la computadora no hay
    /// cámara de teléfono, la "vista de la cámara" se simula con objetos 3D: una mesa con cartillas y un
    /// letrero. El contenido que dibuja la app (figuras, sílabas, botones, juego) es el real.
    /// </summary>
    [InitializeOnLoad]
    public static class CapturasGuia
    {
        const string Clave = "LetrAR_TomandoCapturas";
        const string RutaEscena = "Assets/LetrAR/Scenes/LetrAR.unity";

        static CapturasGuia()
        {
            EditorApplication.playModeStateChanged += CambioDeModo;
        }

        /// <summary>Inicia la toma de capturas. Con el argumento -salirAlTerminar cierra Unity al acabar.</summary>
        [MenuItem("LetrAR/Tomar capturas para la guía")]
        public static void Tomar()
        {
            EditorSceneManager.OpenScene(RutaEscena, OpenSceneMode.Single);
            EditorApplication.delayCall += () =>
            {
                PrepararVentanaGame();
                SessionState.SetBool(Clave, true);
                EditorApplication.isPlaying = true;
            };
        }

        static void PrepararVentanaGame()
        {
            var tipo = Type.GetType("UnityEditor.GameView,UnityEditor");
            var ventana = EditorWindow.GetWindow(tipo);
            var indice = tipo.GetProperty("selectedSizeIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            try { indice?.SetValue(ventana, 0); } catch (Exception e) { Debug.LogWarning("[Capturas] " + e.Message); }
            ventana.position = new Rect(60, 40, 432, 768 + 21);
        }

        static void CambioDeModo(PlayModeStateChange estado)
        {
            if (!SessionState.GetBool(Clave, false)) return;
            if (estado == PlayModeStateChange.EnteredPlayMode)
                new GameObject("Capturador").AddComponent<Capturador>();
            else if (estado == PlayModeStateChange.EnteredEditMode)
            {
                SessionState.EraseBool(Clave);
                if (Environment.GetCommandLineArgs().Contains("-salirAlTerminar")) EditorApplication.Exit(0);
            }
        }
    }

    /// <summary>Recorre las pantallas en Play y guarda una imagen de cada una.</summary>
    public class Capturador : MonoBehaviour
    {
        const string Carpeta = "Docs/capturas";
        const BindingFlags Privado = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        Camera cam;
        GameObject mesa, letrero;
        string rutaProgreso, progresoOriginal;

        // Sin esto el editor pausa el juego cuando su ventana no está al frente.
        void Awake() => Application.runInBackground = true;

        IEnumerator Start()
        {
            Directory.CreateDirectory(Carpeta);
            cam = Camera.main;
            if (VuforiaBehaviour.Instance != null) VuforiaBehaviour.Instance.enabled = false;
            var app = AppLetrAR.Instancia;

            // Respaldo del progreso del editor: se restaura al final.
            rutaProgreso = Path.Combine(Application.persistentDataPath, "progreso.txt");
            progresoOriginal = File.Exists(rutaProgreso) ? File.ReadAllText(rutaProgreso) : null;

            yield return new WaitForSeconds(1f);
            Debug.Log($"[Capturas] Tamaño de pantalla: {Screen.width} x {Screen.height}");

            // 1. Inicio, con la cámara viendo una mesa con cartillas.
            CrearMesa();
            PonerCamaraMesa();
            ColocarCartilla("MA", new Vector3(-0.07f, 0, 0.05f), false, -12);
            ColocarCartilla("SA", new Vector3(0.06f, 0, 0.02f), false, 8);
            ColocarCartilla("PA", new Vector3(0.0f, 0, 0.15f), false, 3);
            yield return Foto("01_inicio");

            // 2. Cartillas: una tarjeta.
            LimpiarMesa();
            app.Ir(Pantalla.Cartillas);
            ColocarCartilla("MA", new Vector3(0, 0, 0.05f), true, 0);
            yield return new WaitForSeconds(0.6f);
            yield return Foto("02_cartilla");

            // 3. Cartillas: dos tarjetas forman una palabra (igual que GestorCartillas).
            LimpiarMesa();
            var ma = ColocarCartilla("MA", new Vector3(-0.05f, 0, 0.05f), true, 0);
            var sa = ColocarCartilla("SA", new Vector3(0.05f, 0, 0.05f), true, 0);
            var etiqueta = ContenidoCartilla.CrearTexto(Silabificador.DividirConGuiones("MASA"), mesa.transform, 0.02f, Color.white);
            etiqueta.transform.position = (ma.position + sa.position) / 2f + Vector3.up * 0.09f * 1.3f;
            etiqueta.transform.rotation = Quaternion.LookRotation(etiqueta.transform.position - cam.transform.position, cam.transform.up);
            yield return new WaitForSeconds(0.6f);
            yield return Foto("03_palabra");

            // 4. Lee tu mundo: letrero de una farmacia.
            Object.Destroy(mesa);
            typeof(AppLetrAR).GetProperty("SinAR").SetValue(app, false);
            app.Ir(Pantalla.Mundo);
            CrearLetrero();
            yield return new WaitForSeconds(0.5f);
            yield return Foto("04_mundo_apuntar");
            var lee = FindAnyObjectByType<LeeTuMundo>();
            lee.Capturar();
            yield return new WaitForSeconds(1.2f);
            yield return Foto("05_mundo_silabas");
            string silabaReto = (string)typeof(LeeTuMundo).GetField("silabaReto", Privado).GetValue(lee);
            string palabraReto = (string)typeof(LeeTuMundo).GetField("palabraReto", Privado).GetValue(lee);
            var botonReto = lee.transform.Find("Palabra_" + palabraReto)?.Find(silabaReto)?.GetComponent<Button>();
            botonReto?.onClick.Invoke();
            yield return new WaitForSeconds(0.3f);
            yield return Foto("06_mundo_reto");

            // 5. Juego: escucha y toca.
            Object.Destroy(letrero);
            PonerCamaraFondo();
            app.Ir(Pantalla.Juego);
            yield return new WaitForSeconds(3f);
            yield return Foto("07_juego");
            var juego = FindAnyObjectByType<JuegoSilabas>();
            string correcta = (string)typeof(JuegoSilabas).GetField("correcta", Privado).GetValue(juego);
            juego.GetComponentsInChildren<Button>().First(b => b.name.StartsWith("Opcion") && b.GetComponentInChildren<Text>().text == correcta).onClick.Invoke();
            yield return new WaitForSeconds(0.3f);
            yield return Foto("08_juego_bien");

            // 6. Juego: arma la palabra (cada tercera ronda). Se coloca la primera sílaba.
            juego.CancelInvoke();
            typeof(JuegoSilabas).GetField("ronda", Privado).SetValue(juego, 2);
            typeof(JuegoSilabas).GetMethod("NuevaRonda", Privado).Invoke(juego, null);
            yield return new WaitForSeconds(0.5f);
            yield return Foto("09_armar_palabra");
            var armar = juego.GetComponent<ArmarPalabra>();
            var objetivo = (System.Collections.Generic.List<string>)typeof(ArmarPalabra).GetField("objetivo", Privado).GetValue(armar);
            var ficha = armar.GetComponentsInChildren<FichaArrastrable>().First(f => f.Silaba == objetivo[0]);
            var espacio = (RectTransform)armar.transform.Find("Espacio0");
            ((RectTransform)ficha.transform).anchoredPosition = espacio.anchoredPosition;
            armar.Soltar(ficha);
            yield return new WaitForSeconds(0.3f);
            yield return Foto("10_armar_palabra_avance");

            // 7. Progreso.
            juego.CancelInvoke();
            foreach (var s in new[] { "MA", "SA", "PA", "ME", "LU", "TA" }) app.Progreso.RegistrarSilaba(s);
            app.Progreso.RegistrarPalabra("MASA");
            app.Ir(Pantalla.Progreso);
            yield return new WaitForSeconds(0.5f);
            yield return Foto("11_progreso");

            if (progresoOriginal != null) File.WriteAllText(rutaProgreso, progresoOriginal);
            else if (File.Exists(rutaProgreso)) File.Delete(rutaProgreso);
            Debug.Log("[Capturas] Listo: " + Path.GetFullPath(Carpeta));
            EditorApplication.isPlaying = false;
        }

        IEnumerator Foto(string nombre)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot($"{Carpeta}/{nombre}.png", 2);
            yield return null;
            yield return null;
            yield return new WaitForSeconds(0.2f);
        }

        // ---------- Escenario simulado ----------

        static Material Mat(Color c, Texture t = null)
        {
            var m = new Material(Shader.Find(t != null ? "Unlit/Texture" : "Standard"));
            if (t != null) m.mainTexture = t; else { m.color = c; m.SetFloat("_Glossiness", 0.15f); }
            return m;
        }

        void CrearMesa()
        {
            mesa = new GameObject("MesaSimulada");
            var tabla = GameObject.CreatePrimitive(PrimitiveType.Plane);
            tabla.transform.SetParent(mesa.transform, false);
            tabla.transform.localScale = Vector3.one * 0.2f;
            tabla.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.55f, 0.38f, 0.24f));
        }

        void LimpiarMesa()
        {
            foreach (Transform t in mesa.transform) if (t.name.StartsWith("Cartilla_")) Destroy(t.gameObject);
        }

        void PonerCamaraMesa()
        {
            cam.transform.SetPositionAndRotation(new Vector3(0, 0.32f, -0.13f), Quaternion.Euler(62, 0, 0));
            cam.fieldOfView = 60;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.2f, 0.2f, 0.22f);
        }

        void PonerCamaraFondo()
        {
            cam.transform.SetPositionAndRotation(new Vector3(0, 1.5f, -1f), Quaternion.identity);
            cam.backgroundColor = new Color(0.35f, 0.4f, 0.45f);
        }

        /// <summary>Pone la tarjeta impresa sobre la mesa y, si se pide, el contenido 3D que dibuja la app.</summary>
        Transform ColocarCartilla(string silaba, Vector3 pos, bool conContenido, float giro)
        {
            var objetivo = new GameObject("Cartilla_" + silaba).transform;
            objetivo.SetParent(mesa.transform, false);
            objetivo.SetPositionAndRotation(pos + Vector3.up * 0.001f, Quaternion.Euler(0, giro, 0));
            var hoja = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(hoja.GetComponent<Collider>());
            hoja.transform.SetParent(objetivo, false);
            hoja.transform.localRotation = Quaternion.Euler(90, 0, 0);
            hoja.transform.localScale = new Vector3(0.09f, 0.12f, 1);
            hoja.GetComponent<Renderer>().sharedMaterial = Mat(Color.white, Resources.Load<Texture2D>("Cartillas/" + silaba));
            if (conContenido) ContenidoCartilla.Crear(objetivo, Catalogo.Buscar(silaba), 0.09f);
            return objetivo;
        }

        /// <summary>Letrero colocado donde el OCR simulado del editor reporta las palabras FARMACIA y abierto.</summary>
        void CrearLetrero()
        {
            PonerCamaraFondo();
            float d = 2f;
            int w = Screen.width, h = Screen.height;
            Vector3 P(float x, float yDesdeArriba) => cam.ScreenToWorldPoint(new Vector3(x, h - yDesdeArriba, d));

            letrero = new GameObject("LetreroSimulado");
            var pared = GameObject.CreatePrimitive(PrimitiveType.Quad);
            pared.transform.SetParent(letrero.transform, false);
            pared.transform.position = new Vector3(0, 1.5f, 1.05f);
            pared.transform.localScale = new Vector3(6, 6, 1);
            pared.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.86f, 0.84f, 0.78f));

            var arriba = P(w / 2f, h / 3f - h / 14f);
            var abajo = P(w / 2f, h / 2f + h / 16f + h / 14f);
            var placa = GameObject.CreatePrimitive(PrimitiveType.Quad);
            placa.transform.SetParent(letrero.transform, false);
            placa.transform.position = (arriba + abajo) / 2f + Vector3.forward * 0.02f;
            float anchoMundo = Vector3.Distance(P(0, 0), P(w, 0));
            placa.transform.localScale = new Vector3(anchoMundo * 0.86f, arriba.y - abajo.y, 1);
            placa.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.05f, 0.5f, 0.3f));

            var t1 = ContenidoCartilla.CrearTexto("FARMACIA", letrero.transform, (h / 12f) / h * 2.3f * 0.8f, Color.white);
            t1.transform.position = P(w / 2f, h / 3f + h / 24f);
            var t2 = ContenidoCartilla.CrearTexto("abierto", letrero.transform, (h / 16f) / h * 2.3f * 0.8f, new Color(1f, 0.95f, 0.6f));
            t2.transform.position = P(w / 2f, h / 2f + h / 32f);
            foreach (var t in new[] { t1, t2 })
            {
                t.transform.rotation = Quaternion.identity;
                foreach (Transform sombra in t.transform) Destroy(sombra.gameObject);
            }
        }
    }
}
