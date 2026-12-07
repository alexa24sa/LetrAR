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

    /// <summary>
    /// Catálogo fijo: 98 cartillas (más las segundas MA y PA = 100 impresas), palabras combinables e insignias.
    /// Cada cartilla tiene un modelo 3D de Poly Pizza en Resources/Modelos/&lt;figura&gt;.glb (créditos en Docs/CREDITOS_MODELOS.md).
    /// </summary>
    public static class Catalogo
    {
        public static readonly IReadOnlyList<Cartilla> Cartillas = new List<Cartilla>
        {
            C("A", "abeja", "abeja", 0.90f, 0.58f, 0.36f),
            C("E", "elote", "elote", 0.37f, 0.90f, 0.36f),
            C("I", "iglesia", "iglesia", 0.90f, 0.70f, 0.36f),
            C("O", "oso", "oso", 0.36f, 0.90f, 0.45f),
            C("U", "uva", "uva", 0.88f, 0.36f, 0.90f),
            C("MA", "mano", "mano", 0.36f, 0.90f, 0.44f),
            C("ME", "mesa", "mesa", 0.36f, 0.83f, 0.90f),
            C("MI", "miel", "miel", 0.36f, 0.52f, 0.90f),
            C("MO", "moto", "moto", 0.90f, 0.36f, 0.41f),
            C("MU", "muñeco de nieve", "muneco", 0.90f, 0.75f, 0.36f),
            C("PA", "pato", "pato", 0.90f, 0.84f, 0.36f),
            C("PE", "pera", "pera", 0.90f, 0.36f, 0.86f),
            C("PI", "piña", "pina", 0.77f, 0.36f, 0.90f),
            C("PO", "pollo", "pollo", 0.36f, 0.83f, 0.90f),
            C("PU", "puerta", "puerta", 0.36f, 0.90f, 0.46f),
            C("SA", "sapo", "sapo", 0.90f, 0.88f, 0.36f),
            C("SE", "serpiente", "serpiente", 0.90f, 0.36f, 0.42f),
            C("SI", "silla", "silla", 0.36f, 0.82f, 0.90f),
            C("SO", "sol", "sol", 0.90f, 0.59f, 0.36f),
            C("SU", "submarino", "submarino", 0.90f, 0.36f, 0.74f),
            C("LA", "lata", "lata", 0.77f, 0.36f, 0.90f),
            C("LE", "león", "leon", 0.36f, 0.90f, 0.45f),
            C("LI", "limón", "limon", 0.90f, 0.38f, 0.36f),
            C("LO", "loro", "loro", 0.51f, 0.36f, 0.90f),
            C("LU", "luna", "luna", 0.56f, 0.36f, 0.90f),
            C("TA", "taza", "taza", 0.38f, 0.36f, 0.90f),
            C("TE", "teléfono", "telefono", 0.90f, 0.78f, 0.36f),
            C("TI", "tigre", "tigre", 0.90f, 0.74f, 0.36f),
            C("TO", "tomate", "tomate", 0.90f, 0.40f, 0.36f),
            C("TU", "tucán", "tucan", 0.90f, 0.36f, 0.50f),
            C("NA", "naranja", "naranja", 0.90f, 0.48f, 0.36f),
            C("NI", "nido", "nido", 0.90f, 0.36f, 0.71f),
            C("NO", "nopal", "nopal", 0.36f, 0.90f, 0.68f),
            C("NU", "nube", "nube", 0.36f, 0.85f, 0.90f),
            C("DA", "dado", "dado", 0.36f, 0.90f, 0.89f),
            C("DE", "delfín", "delfin", 0.36f, 0.42f, 0.90f),
            C("DI", "dinosaurio", "dinosaurio", 0.90f, 0.60f, 0.36f),
            C("DO", "dona", "dona", 0.36f, 0.74f, 0.90f),
            C("DU", "durazno", "durazno", 0.55f, 0.36f, 0.90f),
            C("RA", "rana", "rana", 0.36f, 0.69f, 0.90f),
            C("RE", "reloj", "reloj", 0.36f, 0.90f, 0.68f),
            C("RI", "rinoceronte", "rinoceronte", 0.36f, 0.76f, 0.90f),
            C("RO", "robot", "robot", 0.36f, 0.80f, 0.90f),
            C("RU", "rueda", "rueda", 0.43f, 0.90f, 0.36f),
            C("CA", "casa", "casa", 0.90f, 0.77f, 0.36f),
            C("CO", "conejo", "conejo", 0.81f, 0.90f, 0.36f),
            C("CU", "cuchara", "cuchara", 0.36f, 0.90f, 0.40f),
            C("CE", "cebolla", "cebolla", 0.80f, 0.36f, 0.90f),
            C("CI", "ciruela", "ciruela", 0.90f, 0.36f, 0.69f),
            C("QUE", "queso", "queso", 0.36f, 0.90f, 0.79f),
            C("TRI", "trigo", "trigo", 0.90f, 0.36f, 0.74f),
            C("BA", "barco", "barco", 0.36f, 0.90f, 0.81f),
            C("BE", "berenjena", "berenjena", 0.36f, 0.53f, 0.90f),
            C("BI", "bicicleta", "bicicleta", 0.36f, 0.90f, 0.70f),
            C("BO", "bota", "bota", 0.64f, 0.36f, 0.90f),
            C("BU", "buzón", "buzon", 0.78f, 0.90f, 0.36f),
            C("FA", "faro", "faro", 0.70f, 0.36f, 0.90f),
            C("FO", "foca", "foca", 0.90f, 0.87f, 0.36f),
            C("FU", "fuente", "fuente", 0.90f, 0.36f, 0.50f),
            C("GA", "gato", "gato", 0.36f, 0.90f, 0.71f),
            C("GO", "gorila", "gorila", 0.90f, 0.36f, 0.55f),
            C("GU", "guitarra", "guitarra", 0.38f, 0.90f, 0.36f),
            C("PRE", "premio", "premio", 0.90f, 0.63f, 0.36f),
            C("GI", "girasol", "girasol", 0.55f, 0.36f, 0.90f),
            C("JA", "jarra", "jarra", 0.36f, 0.90f, 0.84f),
            C("JE", "jeringa", "jeringa", 0.90f, 0.76f, 0.36f),
            C("JI", "jirafa", "jirafa", 0.65f, 0.90f, 0.36f),
            C("JO", "joya", "joya", 0.36f, 0.90f, 0.53f),
            C("JU", "juguete", "juguete", 0.36f, 0.67f, 0.90f),
            C("VA", "vaca", "vaca", 0.36f, 0.69f, 0.90f),
            C("VE", "vela", "vela", 0.36f, 0.90f, 0.57f),
            C("VI", "violín", "violin", 0.57f, 0.36f, 0.90f),
            C("VO", "volcán", "volcan", 0.90f, 0.36f, 0.47f),
            C("LLA", "llave", "llave", 0.36f, 0.64f, 0.90f),
            C("CHA", "chapulín", "chapulin", 0.90f, 0.36f, 0.64f),
            C("CHI", "chile", "chile", 0.90f, 0.36f, 0.40f),
            C("CHO", "chocolate", "chocolate", 0.67f, 0.36f, 0.90f),
            C("YU", "yunque", "yunque", 0.36f, 0.90f, 0.78f),
            C("YA", "yate", "yate", 0.90f, 0.36f, 0.79f),
            C("ZA", "zapato", "zapato", 0.90f, 0.86f, 0.36f),
            C("ZO", "zorro", "zorro", 0.74f, 0.90f, 0.36f),
            C("HA", "hacha", "hacha", 0.36f, 0.90f, 0.54f),
            C("HE", "helado", "helado", 0.90f, 0.36f, 0.41f),
            C("HI", "hipopótamo", "hipopotamo", 0.90f, 0.71f, 0.36f),
            C("HO", "hongo", "hongo", 0.90f, 0.51f, 0.36f),
            C("HU", "huevo", "huevo", 0.57f, 0.90f, 0.36f),
            C("KI", "kiwi", "kiwi", 0.90f, 0.36f, 0.79f),
            C("KO", "koala", "koala", 0.36f, 0.43f, 0.90f),
            C("XI", "xilófono", "xilofono", 0.90f, 0.36f, 0.49f),
            C("PLA", "plátano", "platano", 0.90f, 0.69f, 0.36f),
            C("FRE", "fresa", "fresa", 0.90f, 0.70f, 0.36f),
            C("TRE", "tren", "tren", 0.36f, 0.90f, 0.42f),
            C("GLO", "globo", "globo", 0.36f, 0.69f, 0.90f),
            C("FLO", "flor", "flor", 0.88f, 0.36f, 0.90f),
            C("BRO", "brócoli", "brocoli", 0.55f, 0.36f, 0.90f),
            C("PLU", "pluma", "pluma", 0.36f, 0.50f, 0.90f),
            C("TRO", "trompeta", "trompeta", 0.90f, 0.36f, 0.80f),
            C("DRA", "dragón", "dragon", 0.36f, 0.82f, 0.90f)
        };

        /// <summary>Palabras que se pueden formar juntando cartillas (clave en mayúsculas sin acento → forma escrita correcta).</summary>
        public static readonly IReadOnlyDictionary<string, string> Palabras = new Dictionary<string, string>
        {
            { "MAMA", "mamá" }, { "PAPA", "papá" }, { "MASA", "masa" }, { "SALA", "sala" }, { "PALA", "pala" }, { "MALA", "mala" },
            { "TAPA", "tapa" }, { "PATA", "pata" }, { "LATA", "lata" }, { "MATA", "mata" }, { "MESA", "mesa" }, { "PESO", "peso" },
            { "SOPA", "sopa" }, { "LUPA", "lupa" }, { "MAPA", "mapa" }, { "PASA", "pasa" }, { "SOLA", "sola" }, { "OSO", "oso" },
            { "ASA", "asa" }, { "CASA", "casa" }, { "CAMA", "cama" }, { "GATO", "gato" }, { "PATO", "pato" }, { "LUNA", "luna" },
            { "MONO", "mono" }, { "MOTO", "moto" }, { "MANO", "mano" }, { "RANA", "rana" }, { "ROPA", "ropa" }, { "VACA", "vaca" },
            { "BOTA", "bota" }, { "FOCA", "foca" }, { "BOCA", "boca" }, { "VASO", "vaso" }, { "BESO", "beso" }, { "LOBO", "lobo" },
            { "TORO", "toro" }, { "CUNA", "cuna" }, { "NUBE", "nube" }, { "PELOTA", "pelota" }, { "PALOMA", "paloma" }, { "ZAPATO", "zapato" },
            { "TOMATE", "tomate" }, { "CAMINO", "camino" }, { "MALETA", "maleta" }, { "PALETA", "paleta" }, { "DADO", "dado" }, { "DEDO", "dedo" },
            { "SAPO", "sapo" }, { "PERA", "pera" }, { "LORO", "loro" }, { "FARO", "faro" }, { "FOTO", "foto" }, { "JUGO", "jugo" },
            { "HADA", "hada" }, { "HILO", "hilo" }, { "HUEVO", "huevo" }, { "CUBO", "cubo" }, { "PUMA", "puma" }, { "TINA", "tina" },
            { "SOFA", "sofá" }, { "CIELO", "cielo" },
        };

        /// <summary>Grupos de sílabas que otorgan una insignia al completarse.</summary>
        public static readonly IReadOnlyDictionary<string, string[]> Insignias = new Dictionary<string, string[]>
        {
            { "vocales", new[] { "A", "E", "I", "O", "U" } },
            { "eme", new[] { "MA", "ME", "MI", "MO", "MU" } },
            { "pe", new[] { "PA", "PE", "PI", "PO", "PU" } },
            { "ese", new[] { "SA", "SE", "SI", "SO", "SU" } },
            { "ele", new[] { "LA", "LE", "LI", "LO", "LU" } },
            { "te", new[] { "TA", "TE", "TI", "TO", "TU" } },
            { "ene", new[] { "NA", "NI", "NO", "NU" } },
            { "de", new[] { "DA", "DE", "DI", "DO", "DU" } },
            { "erre", new[] { "RA", "RE", "RI", "RO", "RU" } },
            { "ce", new[] { "CA", "CO", "CU", "CE", "CI", "QUE" } },
            { "be", new[] { "BA", "BE", "BI", "BO", "BU" } },
            { "efe", new[] { "FA", "FO", "FU" } },
            { "ge", new[] { "GA", "GO", "GU", "GI" } },
            { "jota", new[] { "JA", "JE", "JI", "JO", "JU" } },
            { "ve", new[] { "VA", "VE", "VI", "VO" } },
            { "hache", new[] { "HA", "HE", "HI", "HO", "HU" } },
            { "ce_hache", new[] { "CHA", "CHI", "CHO" } },
            { "trabadas", new[] { "PLA", "FRE", "TRE", "GLO", "FLO", "BRO", "PLU", "TRO", "DRA", "TRI", "PRE" } }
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
