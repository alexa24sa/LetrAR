using System;
using System.Collections.Generic;
using System.Linq;

namespace LetrAR.Core
{
    /// <summary>
    /// Decide qué palabras del OCR vale la pena mostrar y leer. El OCR lee todo lo que ve, hasta letras
    /// chiquitas de una esquina o manchas que parecen letras ("wwwe", "lalala"). Aquí se quitan:
    /// - Texto mucho más chico que el más grande de la foto (lo que no es el letrero al que se apunta).
    ///   Lo grande se queda aunque esté en una esquina, como el número de ruta de un camión.
    /// - Palabras que no existen en español y además parecen basura (letras repetidas, sin vocales,
    ///   una sílaba repetida, o el OCR no está seguro).
    /// Los números (rutas, precios, horarios) se conservan.
    /// </summary>
    public static class Filtro
    {
        /// <summary>Una palabra como la entrega el OCR: texto, caja en pixeles y confianza (0 a 1; 0 = no se sabe).</summary>
        public struct Detectada
        {
            public string Texto;
            public int X, Y, W, H;
            public float Confianza;
            /// <summary>Posición en la lista original, para regresar a los datos de quien llamó.</summary>
            public int Indice;
        }

        /// <summary>Palabra que sí se muestra: la detección original y su texto ya corregido.</summary>
        public struct Elegida
        {
            public Detectada Origen;
            public string Texto;
        }

        /// <summary>Lo que mida menos que esta fracción del texto más grande se considera "de fondo".</summary>
        public const float TamanoMinimo = 0.35f;
        /// <summary>Confianza mínima para aceptar una palabra que no está en la lista del español.</summary>
        public const float ConfianzaDesconocida = 0.8f;

        /// <summary>
        /// Corrige y filtra las palabras. Conserva el orden de entrada.
        /// Siempre quedan al menos las palabras con sentido de letra más grande.
        /// </summary>
        public static List<Elegida> Aplicar(IList<Detectada> palabras, Corrector corrector)
        {
            var candidatas = new List<(Elegida e, float tam)>();
            foreach (var d in palabras ?? Array.Empty<Detectada>())
                foreach (var w in corrector.Corregir(d.Texto))
                    if (TieneSentido(w, d.Confianza, corrector))
                        candidatas.Add((new Elegida { Origen = d, Texto = w }, Tamano(d)));
            if (candidatas.Count == 0) return new List<Elegida>();

            float mayor = candidatas.Max(c => c.tam);
            return candidatas.Where(c => c.tam >= mayor * TamanoMinimo).Select(c => c.e).ToList();
        }

        /// <summary>
        /// Alto de la letra. Si la foto se tomó de lado el texto queda vertical y el alto de la letra es
        /// el ancho de la caja, así que se usa el lado corto (en palabras de 2 o más letras).
        /// </summary>
        public static float Tamano(Detectada d)
        {
            int letras = (d.Texto ?? "").Count(char.IsLetterOrDigit);
            return letras >= 2 ? Math.Min(d.W, d.H) : d.H;
        }

        /// <summary>¿Es una palabra real, un número o un nombre creíble (y no ruido del OCR)?</summary>
        public static bool TieneSentido(string w, float confianza, Corrector corrector)
        {
            w = (w ?? "").ToLowerInvariant();
            int letras = w.Count(char.IsLetter), digitos = w.Count(char.IsDigit);
            if (letras + digitos == 0) return false;
            if (digitos >= letras) return true;                       // 5, 25, $35, 7:30, R-12
            string limpia = new string(w.Where(char.IsLetter).ToArray());
            if (limpia.Length == 1) return corrector.Conoce(limpia) && "yaoeu".Contains(limpia);
            if (corrector.Conoce(limpia)) return true;

            // No está en la lista: puede ser un nombre o una marca (OXXO, Bimbo). Se acepta solo si se ve bien.
            if (confianza > 0 && confianza < ConfianzaDesconocida) return false;
            if (limpia.Length < 3) return false;
            int vocales = limpia.Count(c => "aeiouáéíóúü".IndexOf(c) >= 0);
            if (vocales == 0 || vocales * 5 < limpia.Length) return false;   // menos de 1 vocal por cada 5 letras
            for (int i = 2; i < limpia.Length; i++)
                if (limpia[i] == limpia[i - 1] && limpia[i] == limpia[i - 2]) return false;   // "wwwe"
            if (SilabaRepetida(limpia)) return false;                         // "lalala", "jajaja"
            return true;
        }

        /// <summary>"lalala", "nanana": la misma sílaba de 1 a 3 letras repetida al menos 3 veces.</summary>
        static bool SilabaRepetida(string w)
        {
            for (int n = 1; n <= 3; n++)
            {
                if (w.Length < n * 3 || w.Length % n != 0) continue;
                string s = w.Substring(0, n);
                bool igual = true;
                for (int i = n; i < w.Length && igual; i += n) igual = w.Substring(i, n) == s;
                if (igual) return true;
            }
            return false;
        }
    }
}
