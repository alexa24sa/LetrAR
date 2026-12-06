using System.Collections.Generic;
using System.Linq;

namespace LetrAR.Core
{
    /// <summary>Datos de una cartilla: sílaba impresa, palabra ejemplo y color del modelo.</summary>
    public class Cartilla
    {
        public string Silaba;
        public string Palabra;
        public string Figura;
        public float R, G, B;

        /// <summary>Frase que se dice al detectar la cartilla. Ejemplo: "ma, de mano".</summary>
        public string Frase => $"{Silaba.ToLowerInvariant()}... de {Palabra}";
    }

    /// <summary>Catálogo fijo de cartillas, palabras combinables e insignias.</summary>
    public static class Catalogo
    {
        public static readonly IReadOnlyList<Cartilla> Cartillas = new List<Cartilla>
        {
            C("A", "abeja", "abeja", 0.95f, 0.75f, 0.10f),
            C("E", "elote", "elote", 0.98f, 0.85f, 0.30f),
            C("I", "iglesia", "iglesia", 0.80f, 0.80f, 0.85f),
            C("O", "oso", "oso", 0.45f, 0.30f, 0.20f),
            C("U", "uva", "uva", 0.50f, 0.20f, 0.60f),
            C("MA", "mano", "mano", 0.95f, 0.75f, 0.60f),
            C("ME", "mesa", "mesa", 0.60f, 0.40f, 0.20f),
            C("MI", "miel", "miel", 0.95f, 0.65f, 0.05f),
            C("PA", "pato", "pato", 1.00f, 0.90f, 0.20f),
            C("PE", "pera", "pera", 0.60f, 0.80f, 0.20f),
            C("SA", "sapo", "sapo", 0.20f, 0.65f, 0.25f),
            C("SO", "sol", "sol", 1.00f, 0.80f, 0.00f),
            C("LA", "lata", "lata", 0.70f, 0.70f, 0.75f),
            C("LU", "luna", "luna", 0.90f, 0.90f, 0.80f),
            C("TA", "taza", "taza", 0.20f, 0.45f, 0.85f),
        };

        /// <summary>Palabras que se pueden formar juntando cartillas (clave en mayúsculas sin acento → forma escrita correcta).</summary>
        public static readonly IReadOnlyDictionary<string, string> Palabras = new Dictionary<string, string>
        {
            { "MAMA", "mamá" }, { "PAPA", "papá" }, { "MASA", "masa" }, { "SALA", "sala" },
            { "PALA", "pala" }, { "MALA", "mala" }, { "TAPA", "tapa" }, { "PATA", "pata" },
            { "LATA", "lata" }, { "MATA", "mata" }, { "MESA", "mesa" }, { "PESO", "peso" },
            { "SOPA", "sopa" }, { "LUPA", "lupa" }, { "MAPA", "mapa" }, { "PASA", "pasa" },
            { "SOLA", "sola" }, { "OSO", "oso" }, { "ASA", "asa" },
        };

        /// <summary>Grupos de sílabas que otorgan una insignia al completarse.</summary>
        public static readonly IReadOnlyDictionary<string, string[]> Insignias = new Dictionary<string, string[]>
        {
            { "vocales", new[] { "A", "E", "I", "O", "U" } },
            { "eme", new[] { "MA", "ME", "MI" } },
            { "pe", new[] { "PA", "PE" } },
            { "ese", new[] { "SA", "SO" } },
            { "ele_te", new[] { "LA", "LU", "TA" } },
        };

        /// <summary>Busca una cartilla por su sílaba. Entrada: sílaba. Salida: cartilla o null.</summary>
        public static Cartilla Buscar(string silaba) =>
            Cartillas.FirstOrDefault(c => c.Silaba == silaba?.ToUpperInvariant());

        /// <summary>
        /// Une sílabas ordenadas de izquierda a derecha y dice si forman una palabra conocida.
        /// Entrada: sílabas en orden. Salida: palabra escrita (p. ej. "mamá") o null.
        /// </summary>
        public static string Combinar(IEnumerable<string> silabasEnOrden)
        {
            string clave = string.Concat(silabasEnOrden).ToUpperInvariant();
            return Palabras.TryGetValue(clave, out var palabra) ? palabra : null;
        }

        static Cartilla C(string s, string p, string f, float r, float g, float b) =>
            new Cartilla { Silaba = s, Palabra = p, Figura = f, R = r, G = g, B = b };
    }
}
