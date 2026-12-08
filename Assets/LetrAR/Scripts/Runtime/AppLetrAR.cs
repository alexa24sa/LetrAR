using System.IO;
using LetrAR.Core;
using UnityEngine;
using UnityEngine.UI;
using Vuforia;

namespace LetrAR
{
    /// <summary>Pantallas de la app.</summary>
    public enum Pantalla { Inicio, Cartillas, Mundo, Juego, Progreso, Lector }

    /// <summary>
    /// Controla la navegación entre pantallas, el progreso guardado y los mensajes de voz de cada pantalla.
    /// </summary>
    public class AppLetrAR : MonoBehaviour
    {
        public static AppLetrAR Instancia { get; private set; }
        public Progreso Progreso { get; private set; }
        public Pantalla Actual { get; private set; }

        [SerializeField] GameObject panelInicio, panelCartillas, panelMundo, panelJuego, panelProgreso, panelLector;
        [SerializeField] Text textoProgreso;

        /// <summary>
        /// Explicación completa de la app: qué es, para qué sirve cada botón y cómo volver a escucharla.
        /// Se dice al abrir la app y cada vez que se toca la bocina en la pantalla de inicio.
        /// Cada botón se describe por su dibujo y su lugar, porque la persona puede no saber leer.
        /// </summary>
        static readonly string[] Explicacion =
        {
            "Hola. Bienvenido a LetrAR.",
            "Esta aplicación te ayuda a aprender a leer y a escribir, con la cámara de tu teléfono y con mi voz. No necesitas saber leer para usarla: yo te digo todo.",
            "En esta pantalla hay cuatro botones grandes.",
            "Arriba a la izquierda, el botón de las tarjetas: sirve para aprender sílabas. Apunta la cámara a una tarjeta y te digo cómo suena. Si pones dos tarjetas juntas, formas una palabra.",
            "Arriba a la derecha, el botón de la cámara: sirve para aprender a leer lo que hay a tu alrededor, como letreros y etiquetas. Te leo cada palabra y te la separo en sílabas.",
            "Abajo a la izquierda, el botón de la estrella: es un juego. Escuchas una sílaba y tocas la correcta.",
            "Abajo a la derecha, el letrero morado que habla: sirve para la calle. Apuntas a un letrero, a un camión o a una etiqueta, y te digo lo que dice, con todo y números.",
            "Hasta abajo, a la izquierda, el trofeo: ahí te digo cuántas sílabas y palabras has aprendido.",
            "En cada pantalla, la flecha de arriba te regresa aquí.",
            "Si quieres que te explique otra vez para qué sirve cada botón, toca la bocina."
        };

        /// <summary>Dice toda la explicación de la app (interrumpe lo que se esté diciendo).</summary>
        public void Explicar()
        {
            for (int i = 0; i < Explicacion.Length; i++) Voz.Instancia.Decir(Explicacion[i], i > 0);
        }

        void Awake()
        {
            Instancia = this;
            Progreso = new Progreso(Path.Combine(Application.persistentDataPath, "progreso.txt"));
            Application.targetFrameRate = 30;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            // Inicio y logros se arreglan por código (la escena solo trae los botones).
            panelInicio.AddComponent<DecoradoInicio>();
            panelProgreso.AddComponent<PantallaLogros>();
            VuforiaApplication.Instance.OnVuforiaInitialized += error =>
            {
                SinAR = error != VuforiaInitError.NONE;
                if (SinAR) Debug.LogWarning("[LetrAR] Vuforia no inició (" + error + "): modo sin AR.");
            };
        }

        /// <summary>True si Vuforia no pudo iniciar; "Lee tu mundo" usa entonces la cámara normal.</summary>
        public bool SinAR { get; private set; }

        void Start()
        {
            Ir(Pantalla.Inicio);
            Explicar();
        }

        /// <summary>Cambia de pantalla. Entrada: pantalla destino (como entero, para los botones de la UI).</summary>
        public void IrA(int pantalla) => Ir((Pantalla)pantalla);

        /// <summary>Cambia de pantalla y anuncia por voz qué hacer en ella.</summary>
        public void Ir(Pantalla p)
        {
            Actual = p;
            panelInicio.SetActive(p == Pantalla.Inicio);
            panelCartillas.SetActive(p == Pantalla.Cartillas);
            panelMundo.SetActive(p == Pantalla.Mundo);
            panelJuego.SetActive(p == Pantalla.Juego);
            panelProgreso.SetActive(p == Pantalla.Progreso);
            if (panelLector != null) panelLector.SetActive(p == Pantalla.Lector);
            switch (p)
            {
                case Pantalla.Inicio:
                    if (Time.timeSinceLevelLoad > 1f) Voz.Instancia.Decir("Estás en el inicio. Si quieres saber qué hace cada botón, toca la bocina.");
                    break;
                case Pantalla.Cartillas: Voz.Instancia.Decir("Apunta la cámara a una tarjeta. Pon dos tarjetas juntas para formar una palabra."); break;
                case Pantalla.Mundo: Voz.Instancia.Decir("Apunta la cámara a un letrero o a una etiqueta, y toca el botón rojo."); break;
                case Pantalla.Juego: Voz.Instancia.Decir("Escucha y toca la sílaba correcta."); break;
                case Pantalla.Progreso: AnunciarProgreso(); break;
                case Pantalla.Lector: Voz.Instancia.Decir("Apunta la cámara a un letrero, a un camión o a una etiqueta, y toca el botón rojo. Yo te digo lo que dice."); break;
            }
        }

        /// <summary>
        /// Bocina: en el inicio repite la explicación completa de la app;
        /// en las demás pantallas repite lo último que se dijo (instrucción, sílaba o palabra).
        /// </summary>
        public void RepetirVoz()
        {
            if (Actual == Pantalla.Inicio) Explicar();
            else Voz.Instancia.Repetir();
        }

        /// <summary>
        /// Registra una sílaba aprendida y anuncia las medallas nuevas (aviso con sonido de logro y voz).
        /// Entrada: sílaba. Salida: ninguna.
        /// </summary>
        public void Aprender(string silaba)
        {
            foreach (var medalla in Progreso.RegistrarSilaba(silaba))
            {
                AvisoLogro.Mostrar(medalla);
                Voz.Instancia.Decir($"¡Desbloqueaste un nuevo logro! Ganaste la medalla: {Medallas.Nombre(medalla)}.", true);
            }
        }

        void AnunciarProgreso()
        {
            int s = Progreso.Silabas.Count, w = Progreso.Palabras.Count, m = Progreso.Insignias.Count;
            if (textoProgreso != null) textoProgreso.text = string.Join("  ", Progreso.Silabas);
            Voz.Instancia.Decir($"Has aprendido {s} sílabas y {w} palabras. Tienes {m} medallas.");
        }
    }
}
