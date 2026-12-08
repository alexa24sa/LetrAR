using System.Collections.Generic;
using System.Linq;
using LetrAR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LetrAR
{
    /// <summary>
    /// Pantalla de logros (el trofeo del inicio). Se arma por código encima del panel de progreso:
    /// tres tarjetas con los números (sílabas, palabras, medallas), las 18 medallas (las ganadas a color y
    /// las que faltan en gris con su avance, p. ej. 3/5) y las sílabas y palabras que ya se aprendieron.
    /// Se vuelve a llenar cada vez que se abre la pantalla.
    /// </summary>
    public class PantallaLogros : MonoBehaviour
    {
        Text numSilabas, numPalabras, numMedallas, tituloMedallas;
        RectTransform rejillaMedallas, rejillaSilabas, contenido;
        Text listaPalabras;
        bool armada;

        void OnEnable()
        {
            if (!armada) Armar();
            Llenar();
        }

        void Armar()
        {
            armada = true;
            // El texto simple de antes (solo la lista de sílabas) se esconde: esta pantalla lo reemplaza.
            foreach (var t in GetComponentsInChildren<Text>(true)) if (t.name == "Silabas") t.gameObject.SetActive(false);

            var raiz = EstiloUI.Llenar(EstiloUI.Rect("Logros", transform, Vector2.zero, Vector2.zero, Vector2.zero));
            raiz.SetSiblingIndex(0);

            // Encabezado: trofeo + "Mis logros".
            var icono = EstiloUI.Rect("Trofeo", raiz, new Vector2(0.5f, 0.84f), new Vector2(-230, 0), new Vector2(150, 150)).gameObject.AddComponent<RawImage>();
            icono.texture = Resources.Load<Texture2D>("Iconos/progreso");
            icono.raycastTarget = false;
            var titulo = EstiloUI.Texto(raiz, "Mis logros", 96, Color.white, true, TextAnchor.MiddleLeft);
            titulo.rectTransform.anchorMin = titulo.rectTransform.anchorMax = new Vector2(0.5f, 0.84f);
            titulo.rectTransform.pivot = new Vector2(0f, 0.5f);
            titulo.rectTransform.anchoredPosition = new Vector2(-140, 0);

            // Tres tarjetas con números.
            numSilabas = Tarjeta(raiz, -340, "sílabas", EstiloUI.Colores[0]);
            numPalabras = Tarjeta(raiz, 0, "palabras", EstiloUI.Colores[1]);
            numMedallas = Tarjeta(raiz, 340, "medallas", new Color(0.95f, 0.65f, 0.05f));

            // Caja blanca grande con scroll: medallas, sílabas y palabras.
            var caja = EstiloUI.Caja("Caja", raiz, new Vector2(0.5f, 0f), new Vector2(0, 50), new Vector2(1000, 1180), new Color(1, 1, 1, 0.97f));
            caja.rectTransform.pivot = new Vector2(0.5f, 0f);
            caja.raycastTarget = true;
            var vista = EstiloUI.Llenar(EstiloUI.Rect("Vista", caja.transform, Vector2.zero, Vector2.zero, Vector2.zero));
            vista.offsetMin = new Vector2(30, 30); vista.offsetMax = new Vector2(-30, -30);
            vista.gameObject.AddComponent<RectMask2D>();
            contenido = EstiloUI.Rect("Contenido", vista, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(940, 0));
            contenido.anchorMin = new Vector2(0f, 1f); contenido.anchorMax = new Vector2(1f, 1f);
            contenido.pivot = new Vector2(0.5f, 1f);
            contenido.sizeDelta = Vector2.zero;
            var v = contenido.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 24; v.childAlignment = TextAnchor.UpperCenter;
            v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandHeight = false;
            contenido.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = caja.gameObject.AddComponent<ScrollRect>();
            scroll.content = contenido; scroll.viewport = vista; scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Elastic;

            tituloMedallas = Encabezado("Medallas");
            rejillaMedallas = Rejilla("Medallas", new Vector2(150, 215), 6, 6);
            Encabezado("Sílabas que ya conoces");
            rejillaSilabas = Rejilla("Silabas", new Vector2(124, 84), 7, 10);
            Encabezado("Palabras que formaste");
            listaPalabras = EstiloUI.Texto(contenido, "", 50, EstiloUI.TextoOscuro);
            listaPalabras.horizontalOverflow = HorizontalWrapMode.Wrap;
            listaPalabras.gameObject.AddComponent<LayoutElement>().minHeight = 90;
        }

        Text Tarjeta(Transform padre, float x, string etiqueta, Color color)
        {
            var c = EstiloUI.Caja("Tarjeta_" + etiqueta, padre, new Vector2(0.5f, 0.74f), new Vector2(x, 0), new Vector2(300, 230), Color.white);
            EstiloUI.Caja("Franja", c.transform, new Vector2(0.5f, 1f), new Vector2(0, -12), new Vector2(300, 24), color);
            var n = EstiloUI.Texto(c.transform, "0", 110, color, true);
            n.rectTransform.anchoredPosition = new Vector2(0, 22);
            var e = EstiloUI.Texto(c.transform, etiqueta, 46, EstiloUI.TextoOscuro);
            e.rectTransform.anchoredPosition = new Vector2(0, -70);
            return n;
        }

        Text Encabezado(string texto)
        {
            var t = EstiloUI.Texto(contenido, texto, 56, EstiloUI.TextoOscuro, true, TextAnchor.MiddleLeft);
            t.gameObject.AddComponent<LayoutElement>().minHeight = 80;
            return t;
        }

        RectTransform Rejilla(string nombre, Vector2 celda, int columnas, float espacio)
        {
            var rt = EstiloUI.Rect(nombre, contenido, Vector2.zero, Vector2.zero, Vector2.zero);
            var g = rt.gameObject.AddComponent<GridLayoutGroup>();
            g.cellSize = celda; g.spacing = new Vector2(espacio, espacio);
            g.constraint = GridLayoutGroup.Constraint.FixedColumnCount; g.constraintCount = columnas;
            g.childAlignment = TextAnchor.UpperCenter;
            return rt;
        }

        /// <summary>Vuelve a dibujar todo con el progreso actual.</summary>
        void Llenar()
        {
            var app = AppLetrAR.Instancia;
            if (app == null) return;
            var p = app.Progreso;
            numSilabas.text = p.Silabas.Count.ToString();
            numPalabras.text = p.Palabras.Count.ToString();
            numMedallas.text = p.Insignias.Count.ToString();
            tituloMedallas.text = $"Medallas   {p.Insignias.Count} de {Catalogo.Insignias.Count}";

            Vaciar(rejillaMedallas);
            int i = 0;
            foreach (var ins in Catalogo.Insignias)
            {
                bool ganada = p.Insignias.Contains(ins.Key);
                int tengo = ins.Value.Count(p.Silabas.Contains);
                var celda = EstiloUI.Rect("Medalla_" + ins.Key, rejillaMedallas, Vector2.zero, Vector2.zero, Vector2.zero);
                var color = EstiloUI.Colores[i++ % EstiloUI.Colores.Length];
                var aro = Circulo(celda, new Vector2(0, 40), 146, ganada ? new Color(1f, 0.78f, 0.15f) : EstiloUI.Gris);
                var fondo = Circulo(celda, new Vector2(0, 40), 124, ganada ? color : new Color(0.92f, 0.93f, 0.95f));
                var sim = EstiloUI.Texto(fondo.transform, Medallas.Simbolo(ins.Key), Medallas.Simbolo(ins.Key).Length > 2 ? 34 : 64, ganada ? Color.white : new Color(0.65f, 0.67f, 0.72f), true);
                EstiloUI.Llenar(sim.rectTransform);
                var nombre = EstiloUI.Texto(celda, ganada ? Medallas.Nombre(ins.Key) : $"{tengo}/{ins.Value.Length}", 30, ganada ? EstiloUI.TextoOscuro : new Color(0.55f, 0.57f, 0.62f), ganada);
                nombre.rectTransform.anchoredPosition = new Vector2(0, -78);
            }

            Vaciar(rejillaSilabas);
            int k = 0;
            foreach (var s in Catalogo.Cartillas.Select(c => c.Silaba).Where(p.Silabas.Contains))
            {
                var chip = EstiloUI.Caja("Silaba_" + s, rejillaSilabas, Vector2.zero, Vector2.zero, Vector2.zero, EstiloUI.Colores[k++ % EstiloUI.Colores.Length]);
                var t = EstiloUI.Texto(chip.transform, s, s.Length > 2 ? 40 : 50, Color.white, true);
                EstiloUI.Llenar(t.rectTransform);
            }
            if (k == 0)
            {
                var vacio = EstiloUI.Texto(rejillaSilabas, "Todavía ninguna", 40, new Color(0.55f, 0.57f, 0.62f));
                vacio.name = "Vacio";
            }

            listaPalabras.text = p.Palabras.Count == 0 ? "Todavía ninguna. Junta dos tarjetas." : string.Join("   ", p.Palabras.OrderBy(w => w).Select(w => w.ToUpperInvariant()));
            listaPalabras.color = p.Palabras.Count == 0 ? new Color(0.55f, 0.57f, 0.62f) : EstiloUI.TextoOscuro;
            LayoutRebuilder.ForceRebuildLayoutImmediate(contenido);
            contenido.anchoredPosition = Vector2.zero;
        }

        static Image Circulo(Transform padre, Vector2 pos, float tam, Color color)
        {
            var img = EstiloUI.Rect("Circulo", padre, new Vector2(0.5f, 0.5f), pos, new Vector2(tam, tam)).gameObject.AddComponent<Image>();
            img.sprite = EstiloUI.Circulo; img.color = color; img.raycastTarget = false;
            return img;
        }

        static void Vaciar(Transform t)
        {
            foreach (var h in t.Cast<Transform>().ToList())
            {
                h.gameObject.SetActive(false);
                if (Application.isPlaying) Destroy(h.gameObject); else DestroyImmediate(h.gameObject);
            }
        }
    }
}
