using System.Collections.Generic;
using System.Linq;
using LetrAR.Core;
using UnityEngine;
using Vuforia;

namespace LetrAR
{
    /// <summary>
    /// Módulo 1. Crea un Image Target de Vuforia por cada imagen en Resources/Cartillas (sin base de datos
    /// del portal), muestra el contenido 3D, dice la sílaba y detecta palabras formadas con varias tarjetas
    /// ordenadas de izquierda a derecha.
    /// </summary>
    public class GestorCartillas : MonoBehaviour
    {
        [SerializeField] float anchoImpresoMetros = 0.09f;
        [SerializeField] float esperaRepetirSegundos = 4f;
        // Cuánto se sigue mostrando una cartilla después de dejar de verla de frente. Vuforia la sigue
        // "recordando" (EXTENDED_TRACKED) aunque ya no esté, y eso dejaba figuras encimadas al cambiar de tarjeta.
        [SerializeField] float graciaSegundos = 0.4f;

        class Estado
        {
            public ObserverBehaviour Target;
            public string Silaba;
            public bool Visible;
            public float UltimaVez = -100f;
            public float UltimoVisto = -100f;
            public float Aparecio = -100f;
            public ContenidoCartilla Contenido;
        }

        readonly List<Estado> estados = new List<Estado>();
        PanelPalabra panel;
        string ultimaPalabra;
        string palabraEnPanel;
        List<string> silabasEnPanel;
        float proximaRevision;
        float ocultarPanel;

        void Start()
        {
            VuforiaApplication.Instance.OnVuforiaStarted += CrearTargets;
            if (VuforiaApplication.Instance.IsRunning) CrearTargets();
            panel = PanelPalabra.Crear();
        }

        void OnDestroy()
        {
            if (VuforiaApplication.Instance != null) VuforiaApplication.Instance.OnVuforiaStarted -= CrearTargets;
        }

        void CrearTargets()
        {
            if (estados.Count > 0) return;
            foreach (var imagen in Resources.LoadAll<Texture2D>("Cartillas"))
            {
                string silaba = imagen.name.Split('_')[0];
                var cartilla = Catalogo.Buscar(silaba);
                if (cartilla == null) continue;
                var target = VuforiaBehaviour.Instance.ObserverFactory.CreateImageTarget(imagen, anchoImpresoMetros, imagen.name);
                var estado = new Estado { Target = target, Silaba = silaba };
                estado.Contenido = ContenidoCartilla.Crear(target.transform, cartilla, anchoImpresoMetros);
                estado.Contenido.gameObject.SetActive(false);
                target.OnTargetStatusChanged += (_, s) => CambioDeEstado(estado, s);
                estados.Add(estado);
            }
            Debug.Log($"[LetrAR] Cartillas registradas: {estados.Count}");
        }

        void CambioDeEstado(Estado e, TargetStatus s)
        {
            // Solo cuenta como vista si Vuforia la ve de verdad (TRACKED), no si la "recuerda" (EXTENDED_TRACKED).
            if (s.Status != Status.TRACKED) return;
            bool enModulo = AppLetrAR.Instancia != null && AppLetrAR.Instancia.Actual == Pantalla.Cartillas;
            if (!e.Visible && enModulo && Time.time - e.UltimaVez > esperaRepetirSegundos)
            {
                e.UltimaVez = Time.time;
                var c = Catalogo.Buscar(e.Silaba);
                Voz.Instancia.Decir(c.Frase, true);
                AppLetrAR.Instancia.Aprender(e.Silaba);
            }
            if (!e.Visible) e.Aparecio = Time.time;
            e.UltimoVisto = Time.time;
            e.Visible = true;
        }

        void Update()
        {
            bool enModulo = AppLetrAR.Instancia != null && AppLetrAR.Instancia.Actual == Pantalla.Cartillas;
            if (!enModulo)
            {
                foreach (var e in estados) e.Contenido.gameObject.SetActive(false);
                panel.Ocultar();
                ultimaPalabra = palabraEnPanel = null;
                return;
            }
            foreach (var e in estados)
            {
                if (e.Target.TargetStatus.Status == Status.TRACKED) e.UltimoVisto = Time.time;
                bool antes = e.Visible;
                e.Visible = Time.time - e.UltimoVisto <= graciaSegundos;
                if (e.Visible && !antes) e.Aparecio = Time.time;
                if (e.Contenido.gameObject.activeSelf != e.Visible) e.Contenido.gameObject.SetActive(e.Visible);
            }
            if (Time.time >= proximaRevision)
            {
                proximaRevision = Time.time + 0.3f;
                RevisarCombinacion();
            }
            ActualizarPanel();
        }

        /// <summary>
        /// Panel de abajo: si las tarjetas forman palabra, la palabra; si no, la última tarjeta que apareció
        /// ("o de oso"). Se queda un momento después de quitar la tarjeta para que no parpadee.
        /// </summary>
        void ActualizarPanel()
        {
            if (palabraEnPanel != null)
            {
                panel.MostrarPalabra(palabraEnPanel, silabasEnPanel);
                ocultarPanel = Time.time + 1.5f;
                return;
            }
            var ultima = estados.Where(e => e.Visible).OrderByDescending(e => e.Aparecio).FirstOrDefault();
            if (ultima != null)
            {
                panel.MostrarCartilla(Catalogo.Buscar(ultima.Silaba));
                ocultarPanel = Time.time + 1.5f;
            }
            else if (Time.time > ocultarPanel)
            {
                panel.Ocultar();
            }
        }

        void RevisarCombinacion()
        {
            var cam = Camera.main;
            var vistas = estados.Where(e => e.Visible).ToList();
            if (vistas.Count < 2 || cam == null)
            {
                ultimaPalabra = palabraEnPanel = null;
                return;
            }
            var ordenadas = vistas.OrderBy(e => cam.WorldToViewportPoint(e.Target.transform.position).x).ToList();
            string palabra = Catalogo.Combinar(ordenadas.Select(e => e.Silaba));
            if (palabra == null)
            {
                ultimaPalabra = palabraEnPanel = null;
                return;
            }

            palabraEnPanel = palabra;
            silabasEnPanel = ordenadas.Select(e => e.Silaba).ToList();

            if (palabra == ultimaPalabra) return;
            ultimaPalabra = palabra;
            string deletreo = string.Join("... ", ordenadas.Select(e => e.Silaba.ToLowerInvariant()));
            Voz.Instancia.Decir($"{deletreo}... {palabra}");
            if (AppLetrAR.Instancia.Progreso.RegistrarPalabra(palabra))
                Voz.Instancia.Decir("¡Formaste una palabra nueva!", true);
        }
    }
}
