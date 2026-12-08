using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LetrAR.Core
{
    /// <summary>
    /// Corrige los errores típicos del OCR comparando contra una lista de palabras del español con su
    /// frecuencia de uso (Resources/Lexico/palabras_es.txt):
    /// - Letras que se confunden por su forma: I/L/1, O/0, S/5, B/8 (GRACLAS → GRACIAS).
    /// - Ñ y acentos que el OCR pierde (SENOR → SEÑOR), solo si la forma con Ñ o acento es mucho más común.
    /// - Dos palabras pegadas (YLE → Y LE).
    /// Si la palabra no se parece a nada conocido (un nombre, una marca), se deja como está.
    /// </summary>
    public class Corrector
    {
        /// <summary>Cuántas veces más común debe ser otra forma para reemplazar una palabra que sí existe.</summary>
        const double VentajaExacta = 50;
        /// <summary>Frecuencia mínima para aceptar una corrección o una parte de una palabra pegada.</summary>
        const long MinimoCorreccion = 50, MinimoParte = 5000;

        static readonly Dictionary<char, string> Confusiones = new Dictionary<char, string>
        {
            { 'i', "l" }, { 'l', "i" }, { '1', "il" }, { '|', "il" }, { '!', "il" },
            { '0', "o" }, { '5', "s" }, { '8', "b" }, { '2', "z" }, { '6', "g" },
        };
        static readonly HashSet<string> PalabrasDeUnaLetra = new HashSet<string> { "y", "a", "o", "e", "u" };

        readonly Dictionary<string, long> frecuencia = new Dictionary<string, long>();
        readonly Dictionary<string, List<string>> porClave = new Dictionary<string, List<string>>();

        public int Cantidad => frecuencia.Count;

        /// <summary>Carga el texto de la lista: una palabra por renglón, en minúsculas, seguida de su frecuencia.</summary>
        public Corrector(string lista)
        {
            foreach (var renglon in (lista ?? "").Split('\n'))
            {
                var partes = renglon.Trim().Split(' ');
                if (partes.Length < 2 || !long.TryParse(partes[1], out long f)) continue;
                string w = partes[0];
                if (frecuencia.ContainsKey(w)) continue;
                frecuencia[w] = f;
                string k = Clave(w);
                if (!porClave.TryGetValue(k, out var l)) porClave[k] = l = new List<string>();
                l.Add(w);
            }
        }

        /// <summary>Quita acentos y cambia ñ por n: "señor" y "senor" tienen la misma clave.</summary>
        public static string Clave(string w)
        {
            var sb = new StringBuilder();
            foreach (char c in w.ToLowerInvariant().Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        long Frecuencia(string w) => frecuencia.TryGetValue(w, out long f) ? f : 0;

        /// <summary>¿La palabra (en cualquier mayúscula/minúscula) está en la lista del español?</summary>
        public bool Conoce(string w) => Frecuencia((w ?? "").ToLowerInvariant()) > 0;

        /// <summary>
        /// Corrige una palabra del OCR. Regresa una o dos palabras en minúsculas (dos si venían pegadas).
        /// Si el texto tiene más números que letras (precios, horarios) se regresa sin cambios.
        /// </summary>
        public List<string> Corregir(string palabra)
        {
            string bruto = (palabra ?? "").ToLowerInvariant();
            int letras = bruto.Count(char.IsLetter), digitos = bruto.Count(char.IsDigit);
            if (letras == 0 || digitos > letras || frecuencia.Count == 0) return new List<string> { bruto };

            // w: lo que pudo ser letra (incluye 1, 0, |…); limpia: solo las letras.
            string w = new string(bruto.Where(c => char.IsLetter(c) || Confusiones.ContainsKey(c)).ToArray());
            string limpia = new string(bruto.Where(char.IsLetter).ToArray());
            long exacta = Frecuencia(limpia);
            string mejor = null; long mejorF = 0;
            foreach (var candidato in Variantes(w).Concat(Variantes(limpia)))
                foreach (var forma in Formas(candidato))
                {
                    long f = Frecuencia(forma);
                    if (f > mejorF && forma != limpia) { mejor = forma; mejorF = f; }
                }

            if (exacta > 0)
                return new List<string> { mejorF > exacta * VentajaExacta ? mejor : limpia };
            if (mejor != null && mejorF >= MinimoCorreccion) return new List<string> { mejor };

            return Separar(limpia) ?? new List<string> { limpia };
        }

        /// <summary>La palabra tal cual y con una o dos letras confundibles cambiadas.</summary>
        static IEnumerable<string> Variantes(string w)
        {
            yield return w;
            var una = new List<string>();
            for (int i = 0; i < w.Length; i++)
                if (Confusiones.TryGetValue(w[i], out var por))
                    foreach (char c in por) una.Add(w.Substring(0, i) + c + w.Substring(i + 1));
            foreach (var v in una) yield return v;
            if (w.Length < 4) yield break;
            foreach (var v in una)
                for (int i = 0; i < v.Length; i++)
                    if (v[i] == w[i] && Confusiones.TryGetValue(v[i], out var por))
                        foreach (char c in por) yield return v.Substring(0, i) + c + v.Substring(i + 1);
        }

        /// <summary>La palabra y las que solo cambian en acentos o ñ ("senor" → "señor").</summary>
        IEnumerable<string> Formas(string w)
        {
            yield return w;
            if (porClave.TryGetValue(Clave(w), out var l))
                foreach (var f in l) yield return f;
        }

        /// <summary>Busca dos palabras comunes pegadas ("yle" → "y", "le").</summary>
        List<string> Separar(string w)
        {
            if (!w.All(char.IsLetter) || w.Length < 3) return null;
            List<string> mejor = null; long mejorF = 0;
            for (int i = 1; i < w.Length; i++)
            {
                string a = Mejor(w.Substring(0, i)), b = Mejor(w.Substring(i));
                if (a == null || b == null) continue;
                if (a.Length == 1 && !PalabrasDeUnaLetra.Contains(a)) continue;
                if (b.Length == 1 && !PalabrasDeUnaLetra.Contains(b)) continue;
                long f = Math.Min(Frecuencia(a), Frecuencia(b));
                if (f >= MinimoParte && f > mejorF) { mejor = new List<string> { a, b }; mejorF = f; }
            }
            return mejor;
        }

        /// <summary>La forma más común con esa clave (con acentos y ñ), o null si no existe.</summary>
        string Mejor(string w) =>
            porClave.TryGetValue(Clave(w), out var l) ? l.OrderByDescending(Frecuencia).First() : null;
    }
}
