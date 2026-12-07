using System;
using System.Collections.Generic;

namespace LetrAR.Core
{
    /// <summary>
    /// Acomoda las palabras reconocidas en renglones ordenados dentro de una zona de la pantalla.
    /// No usa la posición del texto en la foto: si la foto se tomó con el teléfono de lado o el
    /// texto venía girado, las cajas del OCR quedan altas y angostas, y dibujarlas encima de la foto
    /// las hacía enormes, encimadas y fuera de la pantalla. Aquí cada palabra es un grupo de cajas
    /// (sus sílabas) que nunca se parte; los grupos fluyen en renglones centrados y, si no caben,
    /// se reduce el tamaño hasta un mínimo y después se dejan fuera los últimos grupos.
    /// </summary>
    public static class Acomodo
    {
        public const float AltoMaximo = 140f, AltoMinimo = 60f;
        public const float EspacioCajas = 6f, EspacioPalabras = 30f, EspacioRenglones = 24f;

        /// <summary>Caja colocada: grupo y caja dentro del grupo, esquina inferior izquierda (x, y) y tamaño.</summary>
        public struct Caja
        {
            public int Grupo, Indice;
            public float X, Y, Ancho, Alto;
        }

        /// <summary>Ancho de una caja con el texto dado y el alto dado.</summary>
        public static float AnchoCaja(string texto, float alto) => alto * (0.45f * Math.Max(1, texto.Length) + 0.6f);

        /// <summary>
        /// Calcula dónde va cada caja.
        /// Entradas: grupos (cada uno, los textos de sus cajas), ancho y alto de la zona;
        /// "imprescindible" es un grupo que no se puede dejar fuera (o -1).
        /// Salida: cajas en coordenadas de la zona (origen abajo a la izquierda). Los grupos que no
        /// caben ni al tamaño mínimo no aparecen.
        /// </summary>
        public static List<Caja> Calcular(IList<string[]> grupos, float anchoZona, float altoZona, int imprescindible = -1)
        {
            var incluidos = new List<int>();
            for (int g = 0; g < grupos.Count; g++) if (grupos[g] != null && grupos[g].Length > 0) incluidos.Add(g);

            while (incluidos.Count > 0)
            {
                for (float alto = AltoMaximo; alto >= AltoMinimo - 0.01f; alto *= 0.9f)
                {
                    var r = Intentar(grupos, incluidos, anchoZona, altoZona, alto);
                    if (r != null) return r;
                }
                // No cabe ni al tamaño mínimo: se quita el último grupo (nunca el imprescindible).
                int quitar = incluidos.Count - 1;
                if (incluidos[quitar] == imprescindible && quitar > 0) quitar--;
                incluidos.RemoveAt(quitar);
            }
            return new List<Caja>();
        }

        static List<Caja> Intentar(IList<string[]> grupos, List<int> incluidos, float anchoZona, float altoZona, float alto)
        {
            // Reparte los grupos en renglones (un grupo nunca se parte).
            var renglones = new List<List<int>>();
            var anchos = new List<float>();
            float anchoActual = 0;
            foreach (int g in incluidos)
            {
                float a = AnchoGrupo(grupos[g], alto);
                if (a > anchoZona) return null; // ni sola en un renglón cabe: hay que achicar
                if (renglones.Count == 0 || anchoActual + EspacioPalabras + a > anchoZona)
                {
                    renglones.Add(new List<int>());
                    anchos.Add(0);
                    anchoActual = a;
                }
                else anchoActual += EspacioPalabras + a;
                renglones[renglones.Count - 1].Add(g);
                anchos[anchos.Count - 1] = anchoActual;
            }

            float altoTotal = renglones.Count * alto + (renglones.Count - 1) * EspacioRenglones;
            if (altoTotal > altoZona) return null;

            // Centra todo en la zona; el primer renglón va arriba.
            var cajas = new List<Caja>();
            float y = (altoZona + altoTotal) / 2f - alto;
            for (int r = 0; r < renglones.Count; r++)
            {
                float x = (anchoZona - anchos[r]) / 2f;
                foreach (int g in renglones[r])
                {
                    for (int i = 0; i < grupos[g].Length; i++)
                    {
                        float a = AnchoCaja(grupos[g][i], alto);
                        cajas.Add(new Caja { Grupo = g, Indice = i, X = x, Y = y, Ancho = a, Alto = alto });
                        x += a + EspacioCajas;
                    }
                    x += EspacioPalabras - EspacioCajas;
                }
                y -= alto + EspacioRenglones;
            }
            return cajas;
        }

        static float AnchoGrupo(string[] cajas, float alto)
        {
            float a = 0;
            foreach (var c in cajas) a += AnchoCaja(c, alto);
            return a + EspacioCajas * (cajas.Length - 1);
        }
    }
}
