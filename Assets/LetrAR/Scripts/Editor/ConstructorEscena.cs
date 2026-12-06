using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Vuforia;
using Image = UnityEngine.UI.Image;

namespace LetrAR.Editor
{
    /// <summary>
    /// Construye la escena principal de LetrAR desde código (cámara de Vuforia, sistema, interfaz de íconos)
    /// y configura el proyecto para Android. Se ejecuta desde el menú LetrAR o en modo batch.
    /// </summary>
    public static class ConstructorEscena
    {
        const string RutaEscena = "Assets/LetrAR/Scenes/LetrAR.unity";
        static readonly Color Fondo = new Color(0f, 0f, 0f, 0.55f);

        /// <summary>Crea la escena, la guarda y la deja como única escena del build.</summary>
        [MenuItem("LetrAR/Construir escena")]
        public static void Construir()
        {
            AssetDatabase.Refresh();
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camara = new GameObject("ARCamera") { tag = "MainCamera" };
            var cam = camara.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.nearClipPlane = 0.02f;
            cam.farClipPlane = 50f;
            camara.AddComponent<AudioListener>();
            camara.AddComponent<VuforiaBehaviour>();

            var luz = new GameObject("Luz").AddComponent<Light>();
            luz.type = LightType.Directional;
            luz.transform.rotation = Quaternion.Euler(50, -30, 0);

            var sistema = new GameObject("Sistema");
            sistema.AddComponent<Voz>();
            var app = sistema.AddComponent<AppLetrAR>();
            sistema.AddComponent<GestorCartillas>();

            var canvasGo = new GameObject("Interfaz", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var escalador = canvasGo.GetComponent<CanvasScaler>();
            escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escalador.referenceResolution = new Vector2(1080, 1920);
            escalador.matchWidthOrHeight = 0.5f;

            var eventos = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            eventos.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            eventos.AddComponent<StandaloneInputModule>();
#endif

            var raiz = canvasGo.transform;
            var inicio = Panel(raiz, "PanelInicio", true);
            var cartillas = Panel(raiz, "PanelCartillas", false);
            var mundo = Panel(raiz, "PanelMundo", false);
            var juego = Panel(raiz, "PanelJuego", true);
            var progreso = Panel(raiz, "PanelProgreso", true);
            var lector = Panel(raiz, "PanelLector", false);

            // Inicio: cuatro botones grandes en cuadrícula de 2 × 2.
            var grande = new Vector2(440, 440);
            Boton(inicio, "cartillas", new Vector2(0.28f, 0.70f), grande, b => UnityEventTools.AddIntPersistentListener(b.onClick, app.IrA, (int)Pantalla.Cartillas));
            Boton(inicio, "mundo", new Vector2(0.72f, 0.70f), grande, b => UnityEventTools.AddIntPersistentListener(b.onClick, app.IrA, (int)Pantalla.Mundo));
            Boton(inicio, "juego", new Vector2(0.28f, 0.40f), grande, b => UnityEventTools.AddIntPersistentListener(b.onClick, app.IrA, (int)Pantalla.Juego));
            Boton(inicio, "lector", new Vector2(0.72f, 0.40f), grande, b => UnityEventTools.AddIntPersistentListener(b.onClick, app.IrA, (int)Pantalla.Lector));
            Boton(inicio, "progreso", new Vector2(0.2f, 0.07f), new Vector2(220, 220), b => UnityEventTools.AddIntPersistentListener(b.onClick, app.IrA, (int)Pantalla.Progreso));
            Boton(inicio, "voz", new Vector2(0.8f, 0.07f), new Vector2(220, 220), b => UnityEventTools.AddPersistentListener(b.onClick, app.RepetirVoz));

            foreach (var p in new[] { cartillas, mundo, juego, progreso, lector })
            {
                Boton(p, "regresar", new Vector2(0.13f, 0.93f), new Vector2(200, 200), b => UnityEventTools.AddIntPersistentListener(b.onClick, app.IrA, (int)Pantalla.Inicio));
                Boton(p, "voz", new Vector2(0.87f, 0.93f), new Vector2(200, 200), b => UnityEventTools.AddPersistentListener(b.onClick, app.RepetirVoz));
            }
            Boton(mundo, "capturar", new Vector2(0.5f, 0.1f), new Vector2(260, 260), null).name = "BotonCapturar";
            Boton(lector, "capturar", new Vector2(0.5f, 0.1f), new Vector2(260, 260), null).name = "BotonCapturar";
            juego.gameObject.AddComponent<JuegoSilabas>();
            mundo.gameObject.AddComponent<LeeTuMundo>();
            var lee = new SerializedObject(lector.gameObject.AddComponent<LeeTuMundo>());
            lee.FindProperty("soloLeer").boolValue = true;
            lee.ApplyModifiedPropertiesWithoutUndo();

            var textoProg = new GameObject("Silabas", typeof(Text)).GetComponent<Text>();
            textoProg.transform.SetParent(progreso, false);
            textoProg.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textoProg.fontSize = 110;
            textoProg.fontStyle = FontStyle.Bold;
            textoProg.alignment = TextAnchor.MiddleCenter;
            textoProg.color = Color.white;
            var rt = textoProg.rectTransform;
            rt.anchorMin = new Vector2(0.05f, 0.15f);
            rt.anchorMax = new Vector2(0.95f, 0.8f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            var so = new SerializedObject(app);
            so.FindProperty("panelInicio").objectReferenceValue = inicio.gameObject;
            so.FindProperty("panelCartillas").objectReferenceValue = cartillas.gameObject;
            so.FindProperty("panelMundo").objectReferenceValue = mundo.gameObject;
            so.FindProperty("panelJuego").objectReferenceValue = juego.gameObject;
            so.FindProperty("panelProgreso").objectReferenceValue = progreso.gameObject;
            so.FindProperty("panelLector").objectReferenceValue = lector.gameObject;
            so.FindProperty("textoProgreso").objectReferenceValue = textoProg;
            so.ApplyModifiedPropertiesWithoutUndo();

            Directory.CreateDirectory(Path.GetDirectoryName(RutaEscena));
            EditorSceneManager.SaveScene(escena, RutaEscena);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(RutaEscena, true) };
            ConfigurarProyecto();
            AssetDatabase.SaveAssets();
            Debug.Log("[LetrAR] Escena construida: " + RutaEscena);
        }

        /// <summary>Abre la escena principal en el editor (se usa al abrir el proyecto desde la línea de comandos).</summary>
        [MenuItem("LetrAR/Abrir escena principal")]
        public static void AbrirEscena()
        {
            EditorSceneManager.OpenScene(RutaEscena, OpenSceneMode.Single);
        }

        /// <summary>Ajustes de jugador para Android (Vuforia requiere IL2CPP y ARM64).</summary>
        [MenuItem("LetrAR/Configurar proyecto Android")]
        public static void ConfigurarProyecto()
        {
            PlayerSettings.companyName = "ESCOM";
            PlayerSettings.productName = "LetrAR";
            var android = NamedBuildTarget.Android;
            PlayerSettings.SetApplicationIdentifier(android, "mx.ipn.escom.letrar");
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            var icono = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/LetrAR/Resources/Iconos/cartillas.png");
            if (icono != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icono }, IconKind.Any);
        }

        static RectTransform Panel(Transform padre, string nombre, bool conFondo)
        {
            var go = new GameObject(nombre, typeof(RectTransform));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            if (conFondo) go.AddComponent<Image>().color = Fondo;
            return rt;
        }

        static GameObject Boton(Transform padre, string icono, Vector2 ancla, Vector2 tam, System.Action<Button> accion)
        {
            var go = new GameObject("Boton_" + icono, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = ancla;
            rt.sizeDelta = tam;
            var img = go.GetComponent<Image>();
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/LetrAR/Resources/Iconos/{icono}.png");
            img.preserveAspect = true;
            var b = go.GetComponent<Button>();
            var colores = b.colors;
            colores.pressedColor = new Color(0.7f, 0.7f, 0.7f);
            b.colors = colores;
            accion?.Invoke(b);
            return go;
        }
    }
}
