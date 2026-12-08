using System.Collections.Generic;
using UnityEngine;

namespace LetrAR
{
    /// <summary>
    /// Habla en español de México con el motor TextToSpeech de Android (funciona sin internet
    /// si el teléfono tiene instalada la voz). En el editor solo escribe en la consola.
    /// </summary>
    public class Voz : MonoBehaviour
    {
        public static Voz Instancia { get; private set; }

        string ultimaFrase = "";
        readonly Queue<string> pendientes = new Queue<string>();
        bool lista;

#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaObject tts;

        class Escucha : AndroidJavaProxy
        {
            readonly Voz voz;
            public Escucha(Voz v) : base("android.speech.tts.TextToSpeech$OnInitListener") { voz = v; }
            void onInit(int estado) { voz.alIniciar = estado == 0; }
        }

        volatile bool alIniciar;
#endif

        void Awake()
        {
            if (Instancia != null) { Destroy(gameObject); return; }
            Instancia = this;
            DontDestroyOnLoad(gameObject);
#if UNITY_ANDROID && !UNITY_EDITOR
            var actividad = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
            tts = new AndroidJavaObject("android.speech.tts.TextToSpeech", actividad, new Escucha(this));
#else
            lista = true;
#endif
        }

        void Update()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!lista && alIniciar)
            {
                var locale = new AndroidJavaObject("java.util.Locale", "es", "MX");
                tts.Call<int>("setLanguage", locale);
                tts.Call<int>("setSpeechRate", 0.85f);
                lista = true;
            }
#endif
            if (lista)
                while (pendientes.Count > 0) Decir(pendientes.Dequeue(), true);
        }

        /// <summary>
        /// Dice una frase en voz alta.
        /// Entrada: texto y si se agrega a la cola (true) o interrumpe lo que se está diciendo (false).
        /// Salida: ninguna.
        /// </summary>
        public void Decir(string texto, bool enCola = false)
        {
            if (string.IsNullOrEmpty(texto)) return;
            ultimaFrase = texto;
            if (!lista) { pendientes.Enqueue(texto); return; }
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var parametros = new AndroidJavaObject("android.os.Bundle"))
                tts.Call<int>("speak", texto, enCola ? 1 : 0, parametros, "letrar");
#else
            Debug.Log($"[Voz] {texto}");
#endif
        }

        float revisado = -1f;
        bool hablando;

        /// <summary>
        /// True mientras la voz está diciendo algo (o tiene frases en cola). Se consulta a Android cuando mucho
        /// cuatro veces por segundo. En el editor siempre es false.
        /// </summary>
        public bool Hablando
        {
            get
            {
                if (pendientes.Count > 0) return true;
#if UNITY_ANDROID && !UNITY_EDITOR
                if (Time.unscaledTime - revisado > 0.25f)
                {
                    revisado = Time.unscaledTime;
                    try { hablando = lista && tts.Call<bool>("isSpeaking"); } catch { hablando = false; }
                }
#endif
                return hablando;
            }
        }

        /// <summary>Repite la última frase dicha.</summary>
        public void Repetir() => Decir(ultimaFrase);

        void OnDestroy()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Instancia == this && tts != null) { tts.Call("shutdown"); tts.Dispose(); }
#endif
        }
    }
}
