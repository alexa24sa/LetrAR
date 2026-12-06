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

        static readonly string[] Bienvenida =
        {
            "Hola. Bienvenido a LetrAR.",
            "Toca las tarjetas para ver las cartillas. Toca la cámara para aprender a leer lo que te rodea. Toca la estrella para jugar. Toca el letrero que habla y te leo los letreros de la calle."
        };

        void Awake()
        {
            Instancia = this;
            Progreso = new Progreso(Path.Combine(Application.persistentDataPath, "progreso.txt"));
            Application.targetFrameRate = 30;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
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
            foreach (var f in Bienvenida) Voz.Instancia.Decir(f, true);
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
                case Pantalla.Cartillas: Voz.Instancia.Decir("Apunta la cámara a una tarjeta. Pon dos tarjetas juntas para formar una palabra."); break;
                case Pantalla.Mundo: Voz.Instancia.Decir("Apunta la cámara a un letrero o a una etiqueta, y toca el botón rojo."); break;
                case Pantalla.Juego: Voz.Instancia.Decir("Escucha y toca la sílaba correcta."); break;
                case Pantalla.Progreso: AnunciarProgreso(); break;
                case Pantalla.Lector: Voz.Instancia.Decir("Apunta la cámara a un letrero, a un camión o a una etiqueta, y toca el botón rojo. Yo te digo lo que dice."); break;
            }
        }

        /// <summary>Repite por voz la última instrucción.</summary>
        public void RepetirVoz() => Voz.Instancia.Repetir();

        /// <summary>
        /// Registra una sílaba aprendida y anuncia las insignias nuevas.
        /// Entrada: sílaba. Salida: ninguna.
        /// </summary>
        public void Aprender(string silaba)
        {
            foreach (var _ in Progreso.RegistrarSilaba(silaba))
                Voz.Instancia.Decir("¡Muy bien! Ganaste una medalla.", true);
        }

        void AnunciarProgreso()
        {
            int s = Progreso.Silabas.Count, w = Progreso.Palabras.Count, m = Progreso.Insignias.Count;
            if (textoProgreso != null) textoProgreso.text = string.Join("  ", Progreso.Silabas);
            Voz.Instancia.Decir($"Has aprendido {s} sílabas y {w} palabras. Tienes {m} medallas.");
        }
    }
}
