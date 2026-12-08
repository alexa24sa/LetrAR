using System.IO;
using LetrAR.Core;
using NUnit.Framework;

namespace LetrAR.Pruebas
{
    /// <summary>Errores reales del OCR en una prueba con el teléfono (letrero "Cuando doy gracias…").</summary>
    public class CorrectorPruebas
    {
        static Corrector corrector;

        [OneTimeSetUp]
        public void Cargar() =>
            corrector = new Corrector(File.ReadAllText("Assets/LetrAR/Resources/Lexico/palabras_es.txt"));

        static string C(string w) => string.Join(" ", corrector.Corregir(w));

        [Test]
        public void CambiaLPorIEnPalabrasQueNoExisten()
        {
            Assert.AreEqual("gracias", C("GRACLAS"));
            Assert.AreEqual("gracias", C("GRAC1AS"));
        }

        [Test]
        public void RecuperaLaEnie()
        {
            Assert.AreEqual("señor", C("SENOR"));
            Assert.AreEqual("año", C("ANO"));
            Assert.AreEqual("niño", C("NINO"));
        }

        [Test]
        public void SeparaPalabrasPegadas()
        {
            Assert.AreEqual("y le", C("YLE"));
        }

        [Test]
        public void NoCambiaPalabrasQueYaExisten()
        {
            foreach (var w in new[] { "cuando", "doy", "dios", "por", "las", "bendiciones", "vida", "siempre",
                                      "pienso", "en", "ti", "pido", "al", "que", "te", "bendiga", "con", "la",
                                      "misma", "felicidad", "tu", "me", "has", "dado", "papa", "lima", "mil", "sola" })
                Assert.AreEqual(w, C(w.ToUpperInvariant()), w);
        }

        [Test]
        public void RespetaNombresNumerosYQuitaSignos()
        {
            Assert.AreEqual("oxxo", C("OXXO"));
            Assert.AreEqual("$25", C("$25"));
            Assert.AreEqual("hola", C("¡HOLA!"));
        }
    }
}
