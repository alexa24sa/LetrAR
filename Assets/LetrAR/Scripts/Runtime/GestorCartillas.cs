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
        int indiceCarrusel;
        float cambioCarrusel;
        List<Estado> ordenPalabra;
        readonly Dictionary<string, ContenidoCartilla> modelosPalabra = new Dictionary<string, ContenidoCartilla>();
        ContenidoCartilla modeloActivo;

        // Cada cuánto cambia la tarjeta del panel cuando hay varias a la vista y la voz ya terminó.
        [SerializeField] float segundosCarrusel = 3f;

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
                estado.Contenido = ContenidoCartilla.Crear(target.transform, cartilla, anchoImpresoMetros, imagen);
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
                MostrarModeloPalabra(null);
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
            ActualizarModeloPalabra();
        }

        /// <summary>
        /// Con una palabra formada, su modelo 3D (si existe, p. ej. Modelos/mano) aparece en medio de las tarjetas
        /// y se esconden las figuras de cada tarjeta para que no se amontonen; quedan sus sílabas.
        /// </summary>
        void ActualizarModeloPalabra()
        {
            var modelo = palabraEnPanel != null ? ModeloDe(palabraEnPanel) : null;
            MostrarModeloPalabra(modelo);
            foreach (var e in estados) e.Contenido.MostrarFigura(modelo == null);
            if (modelo == null || ordenPalabra == null || ordenPalabra.Count == 0) return;
            var centro = ordenPalabra.Aggregate(Vector3.zero, (acc, e) => acc + e.Target.transform.position) / ordenPalabra.Count;
            modelo.transform.SetPositionAndRotation(centro, ordenPalabra[0].Target.transform.rotation);
        }

        void MostrarModeloPalabra(ContenidoCartilla modelo)
        {
            if (modeloActivo == modelo) return;
            if (modeloActivo != null) modeloActivo.gameObject.SetActive(false);
            modeloActivo = modelo;
            if (modeloActivo != null) modeloActivo.gameObject.SetActive(true);
        }

        /// <summary>
        /// Busca (y crea la primera vez) el modelo de una palabra formada. Entrada: palabra ("mamá").
        /// Salida: contenido 3D, o null si no hay modelo con ese nombre.
        /// </summary>
        ContenidoCartilla ModeloDe(string palabra)
        {
            string nombre = PanelPalabra.SinAcentos(palabra.ToUpperInvariant()).ToLowerInvariant();
            if (modelosPalabra.TryGetValue(nombre, out var hecho)) return hecho;
            ContenidoCartilla nuevo = null;
            if (Resources.Load<GameObject>("Modelos/" + nombre) != null)
            {
                var c = new Cartilla { Silaba = palabra.ToUpperInvariant(), Palabra = palabra, Figura = nombre };
                nuevo = ContenidoCartilla.Crear(transform, c, anchoImpresoMetros * 1.5f);
                nuevo.gameObject.SetActive(false);
            }
            modelosPalabra[nombre] = nuevo;
            return nuevo;
        }

        /// <summary>
        /// Panel de abajo:
        /// - si las tarjetas forman palabra, la palabra;
        /// - si hay una tarjeta, o la voz todavía está diciendo las tarjetas, la última que apareció ("o de oso");
        /// - si hay varias y la voz ya terminó de decirlas, carrusel: cada 3 s pasa a la siguiente tarjeta,
        ///   de izquierda a derecha, con puntitos que dicen cuál va.
        /// Se queda un momento después de quitar las tarjetas para que no parpadee.
        /// </summary>
        void ActualizarPanel()
        {
            if (palabraEnPanel != null)
            {
                panel.MostrarPalabra(palabraEnPanel, silabasEnPanel);
                ocultarPanel = Time.time + 1.5f;
                return;
            }
            var visibles = estados.Where(e => e.Visible).ToList();
            if (visibles.Count == 0)
            {
                if (Time.time > ocultarPanel) panel.Ocultar();
                return;
            }
            ocultarPanel = Time.time + 1.5f;
            var cam = Camera.main;
            var orden = cam != null ? visibles.OrderBy(e => cam.WorldToViewportPoint(e.Target.transform.position).x).ToList() : visibles;
            var ultima = visibles.OrderByDescending(e => e.Aparecio).First();
            bool carrusel = orden.Count >= 2 && !Voz.Instancia.Hablando && Time.time - ultima.Aparecio > 1.5f;
            if (!carrusel)
            {
                indiceCarrusel = orden.IndexOf(ultima);
                cambioCarrusel = Time.time + segundosCarrusel;
                panel.MostrarCartilla(Catalogo.Buscar(ultima.Silaba));
                return;
            }
            if (Time.time >= cambioCarrusel)
            {
                indiceCarrusel++;
                cambioCarrusel = Time.time + segundosCarrusel;
            }
            indiceCarrusel = ((indiceCarrusel % orden.Count) + orden.Count) % orden.Count;
            panel.MostrarCartilla(Catalogo.Buscar(orden[indiceCarrusel].Silaba), indiceCarrusel, orden.Count);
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
            ordenPalabra = ordenadas;

            if (palabra == ultimaPalabra) return;
            ultimaPalabra = palabra;
            string deletreo = string.Join("... ", ordenadas.Select(e => e.Silaba.ToLowerInvariant()));
            Voz.Instancia.Decir($"{deletreo}... {palabra}");
            if (AppLetrAR.Instancia.Progreso.RegistrarPalabra(palabra))
            {
                Sonidos.Ding();
                Voz.Instancia.Decir("¡Formaste una palabra nueva!", true);
            }
        }
    }
}
