using LetrAR.Core;
using NUnit.Framework;

namespace LetrAR.Pruebas
{
    public class SilabificadorPruebas
    {
        [TestCase("farmacia", "far-ma-cia")]
        [TestCase("FARMACIA", "FAR-MA-CIA")]
        [TestCase("masa", "ma-sa")]
        [TestCase("mamá", "ma-má")]
        [TestCase("sopa", "so-pa")]
        [TestCase("lupa", "lu-pa")]
        [TestCase("ruta", "ru-ta")]
        [TestCase("abeja", "a-be-ja")]
        [TestCase("perro", "pe-rro")]
        [TestCase("calle", "ca-lle")]
        [TestCase("coche", "co-che")]
        [TestCase("queso", "que-so")]
        [TestCase("guitarra", "gui-ta-rra")]
        [TestCase("pingüino", "pin-güi-no")]
        [TestCase("libro", "li-bro")]
        [TestCase("hablar", "ha-blar")]
        [TestCase("otro", "o-tro")]
        [TestCase("atlas", "a-tlas")]
        [TestCase("carta", "car-ta")]
        [TestCase("instante", "ins-tan-te")]
        [TestCase("obstruir", "obs-truir")]
        [TestCase("hombre", "hom-bre")]
        [TestCase("tienda", "tien-da")]
        [TestCase("agua", "a-gua")]
        [TestCase("poeta", "po-e-ta")]
        [TestCase("día", "dí-a")]
        [TestCase("país", "pa-ís")]
        [TestCase("leer", "le-er")]
        [TestCase("buey", "buey")]
        [TestCase("rey", "rey")]
        [TestCase("ayuda", "a-yu-da")]
        [TestCase("medicina", "me-di-ci-na")]
        [TestCase("tableta", "ta-ble-ta")]
        [TestCase("paracetamol", "pa-ra-ce-ta-mol")]
        [TestCase("xochimilco", "xo-chi-mil-co")]
        [TestCase("y", "y")]
        public void DivideCorrectamente(string palabra, string esperado)
        {
            Assert.AreEqual(esperado, Silabificador.DividirConGuiones(palabra));
        }

        [Test]
        public void PalabraVaciaDevuelveListaVacia()
        {
            Assert.IsEmpty(Silabificador.Dividir(""));
            Assert.IsEmpty(Silabificador.Dividir(null));
        }
    }
}
