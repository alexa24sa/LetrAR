using System.IO;
using System.Linq;
using LetrAR.Core;
using NUnit.Framework;

namespace LetrAR.Pruebas
{
    /// <summary>Qué palabras del OCR se muestran: lo que se apunta, sin ruido ni letras chiquitas del fondo.</summary>
    public class FiltroPruebas
    {
        static Corrector corrector;

        [OneTimeSetUp]
        public void Cargar() =>
            corrector = new Corrector(File.ReadAllText("Assets/LetrAR/Resources/Lexico/palabras_es.txt"));

        static Filtro.Detectada D(string t, int alto, float c = 0.95f, int x = 100, int y = 100) =>
            new Filtro.Detectada { Texto = t, X = x, Y = y, W = alto * t.Length, H = alto, Confianza = c };

        static string Textos(params Filtro.Detectada[] d) =>
            string.Join(" ", Filtro.Aplicar(d, corrector).Select(e => e.Texto));

        [Test]
        public void QuitaRuidoQueNoFormaPalabras()
        {
            Assert.AreEqual("farmacia", Textos(D("FARMACIA", 120), D("wwwe", 110), D("lalala", 110), D("xkqz", 110)));
        }

        [Test]
        public void QuitaTextoChiquitoDelFondo()
        {
            Assert.AreEqual("farmacia abierta", Textos(D("FARMACIA", 120), D("ABIERTA", 90), D("www.ejemplo.com", 15), D("aviso", 20)));
        }

        [Test]
        public void ConservaElNumeroDeRutaGrandeAunqueEsteEnLaEsquina()
        {
            Assert.AreEqual("ruta 57 centro", Textos(D("RUTA", 80, x: 10, y: 10), D("57", 160, x: 10, y: 10), D("CENTRO", 100, x: 400, y: 300)));
        }

        [Test]
        public void ConservaNombresQueSeVenBienYQuitaLosDudosos()
        {
            Assert.AreEqual("oxxo", Textos(D("OXXO", 100)));
            Assert.AreEqual("", Textos(D("Brtzl", 100)));
            Assert.AreEqual("", Textos(D("Mepol", 100, c: 0.4f)));
        }

        [Test]
        public void ConservaPreciosYHorarios()
        {
            Assert.AreEqual("$35 7:30", Textos(D("$35", 100), D("7:30", 100)));
        }

        [Test]
        public void TextoDeLadoUsaElLadoCortoComoAltoDeLetra()
        {
            var vertical = new Filtro.Detectada { Texto = "FARMACIA", X = 0, Y = 0, W = 120, H = 960, Confianza = 0.9f };
            var chico = new Filtro.Detectada { Texto = "aviso", X = 0, Y = 0, W = 20, H = 100, Confianza = 0.9f };
            Assert.AreEqual("farmacia", string.Join(" ", Filtro.Aplicar(new[] { vertical, chico }, corrector).Select(e => e.Texto)));
        }
    }
}
