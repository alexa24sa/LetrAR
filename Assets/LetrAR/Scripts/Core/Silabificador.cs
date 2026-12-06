using System;
using System.Collections.Generic;
using System.Text;

namespace LetrAR.Core
{
    /// <summary>
    /// Divide palabras del español en sílabas ortográficas.
    /// Reglas: una consonante entre vocales va con la vocal siguiente; los grupos
    /// inseparables (pr, pl, br, bl, fr, fl, tr, tl, dr, cr, cl, gr, gl, kr, kl) no se separan;
    /// los dígrafos ch, ll, rr, qu, gu (ante e/i) cuentan como una consonante;
    /// dos vocales fuertes (a, e, o) o una débil acentuada (í, ú) forman hiato.
    /// </summary>
    public static class Silabificador
    {
        enum Tipo { Vocal, Consonante }

        struct Unidad
        {
            public int Inicio;
            public int Largo;
            public Tipo Tipo;
            public string Texto;
        }

        static readonly HashSet<string> GruposInseparables = new HashSet<string>
        {
            "pr", "pl", "br", "bl", "fr", "fl", "tr", "tl", "dr", "cr", "cl", "gr", "gl", "kr", "kl"
        };

        /// <summary>
        /// Divide una palabra en sílabas.
        /// Entrada: palabra (letras del español; respeta mayúsculas y acentos).
        /// Salida: lista de sílabas en orden; lista vacía si la palabra está vacía.
        /// Ejemplo: "farmacia" → ["far", "ma", "cia"].
        /// </summary>
        public static List<string> Dividir(string palabra)
        {
            var resultado = new List<string>();
            if (string.IsNullOrWhiteSpace(palabra)) return resultado;
            palabra = palabra.Trim();

            var unidades = Tokenizar(palabra);
            var nucleos = new List<(int desde, int hasta)>();
            for (int i = 0; i < unidades.Count; i++)
            {
                if (unidades[i].Tipo != Tipo.Vocal) continue;
                if (nucleos.Count > 0 && nucleos[nucleos.Count - 1].hasta == i - 1
                    && !EsHiato(unidades[i - 1].Texto, unidades[i].Texto)
                    && !TriptongoLleno(unidades, nucleos[nucleos.Count - 1]))
                {
                    var n = nucleos[nucleos.Count - 1];
                    nucleos[nucleos.Count - 1] = (n.desde, i);
                }
                else
                {
                    nucleos.Add((i, i));
                }
            }

            if (nucleos.Count == 0)
            {
                resultado.Add(palabra);
                return resultado;
            }

            var cortes = new List<int>();
            for (int k = 0; k < nucleos.Count - 1; k++)
            {
                int ini = nucleos[k].hasta + 1;
                int fin = nucleos[k + 1].desde;
                int n = fin - ini;
                int corte;
                if (n <= 1) corte = ini;
                else if (n == 2) corte = Inseparable(unidades[ini], unidades[ini + 1]) ? ini : ini + 1;
                else if (n == 3) corte = Inseparable(unidades[ini + 1], unidades[ini + 2]) ? ini + 1 : ini + 2;
                else corte = fin - 2 + (Inseparable(unidades[fin - 2], unidades[fin - 1]) ? 0 : 1);
                cortes.Add(corte);
            }

            int desdeUnidad = 0;
            foreach (int corte in cortes)
            {
                resultado.Add(Texto(palabra, unidades, desdeUnidad, corte - 1));
                desdeUnidad = corte;
            }
            resultado.Add(Texto(palabra, unidades, desdeUnidad, unidades.Count - 1));
            return resultado;
        }

        /// <summary>
        /// Une las sílabas con un separador.
        /// Entrada: palabra y separador. Salida: texto, p. ej. "FAR-MA-CIA".
        /// </summary>
        public static string DividirConGuiones(string palabra, string separador = "-")
        {
            return string.Join(separador, Dividir(palabra));
        }

        static string Texto(string palabra, List<Unidad> u, int a, int b)
        {
            int inicio = u[a].Inicio;
            int fin = u[b].Inicio + u[b].Largo;
            return palabra.Substring(inicio, fin - inicio);
        }

        static List<Unidad> Tokenizar(string palabra)
        {
            string p = palabra.ToLowerInvariant();
            var lista = new List<Unidad>();
            int i = 0;
            while (i < p.Length)
            {
                char c = p[i];
                char sig = i + 1 < p.Length ? p[i + 1] : '\0';
                char sig2 = i + 2 < p.Length ? p[i + 2] : '\0';

                if ((c == 'c' && sig == 'h') || (c == 'l' && sig == 'l') || (c == 'r' && sig == 'r'))
                {
                    lista.Add(Nueva(p, i, 2, Tipo.Consonante));
                    i += 2;
                }
                else if ((c == 'q' || c == 'g') && sig == 'u' && EsVocalEI(sig2))
                {
                    lista.Add(Nueva(p, i, 2, Tipo.Consonante));
                    i += 2;
                }
                else if (c == 'y')
                {
                    bool final = i == p.Length - 1;
                    bool antesDeConsonante = !final && !EsVocal(sig) && sig != 'y';
                    bool despuesDeVocal = i > 0 && EsVocal(p[i - 1]);
                    var tipo = (final && despuesDeVocal) || (antesDeConsonante && i > 0) || p.Length == 1
                        ? Tipo.Vocal : Tipo.Consonante;
                    lista.Add(Nueva(p, i, 1, tipo));
                    i++;
                }
                else if (char.IsLetter(c))
                {
                    lista.Add(Nueva(p, i, 1, EsVocal(c) ? Tipo.Vocal : Tipo.Consonante));
                    i++;
                }
                else
                {
                    lista.Add(Nueva(p, i, 1, Tipo.Consonante));
                    i++;
                }
            }
            return lista;
        }

        static Unidad Nueva(string p, int i, int largo, Tipo t)
        {
            return new Unidad { Inicio = i, Largo = largo, Tipo = t, Texto = p.Substring(i, largo) };
        }

        static bool EsVocal(char c) => "aeiouáéíóúüy".IndexOf(c) >= 0 && c != 'y';
        static bool EsVocalEI(char c) => "eiéí".IndexOf(c) >= 0;
        static bool EsFuerte(string v) => v == "a" || v == "e" || v == "o" || v == "á" || v == "é" || v == "ó" || v == "í" || v == "ú";
        static bool EsDebilAcentuada(string v) => v == "í" || v == "ú";

        static bool EsHiato(string a, string b)
        {
            if (EsDebilAcentuada(a) || EsDebilAcentuada(b)) return true;
            if (a == b) return true;
            return EsFuerte(a) && EsFuerte(b);
        }

        static bool TriptongoLleno(List<Unidad> u, (int desde, int hasta) nucleo) => nucleo.hasta - nucleo.desde + 1 >= 3;

        static bool Inseparable(Unidad a, Unidad b)
        {
            if (a.Largo != 1 || b.Largo != 1) return false;
            return GruposInseparables.Contains(a.Texto + b.Texto);
        }
    }
}
