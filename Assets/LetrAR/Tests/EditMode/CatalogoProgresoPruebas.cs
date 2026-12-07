using System.IO;
using LetrAR.Core;
using NUnit.Framework;

namespace LetrAR.Pruebas
{
    public class CatalogoProgresoPruebas
    {
        [Test]
        public void HayNoventaYOchoCartillasConModelo()
        {
            Assert.AreEqual(98, Catalogo.Cartillas.Count);
            foreach (var c in Catalogo.Cartillas)
                Assert.IsTrue(File.Exists($"Assets/LetrAR/Resources/Modelos/{c.Figura}.glb"), c.Figura);
            Assert.AreEqual(100, Directory.GetFiles("Assets/LetrAR/Resources/Cartillas", "*.png").Length);
        }

        [Test]
        public void TodaPalabraSeFormaConCartillasExistentes()
        {
            foreach (var clave in Catalogo.Palabras.Keys)
                Assert.IsTrue(SePuedeFormar(clave, 0), clave);
        }

        static bool SePuedeFormar(string resto, int i)
        {
            if (i == resto.Length) return true;
            foreach (var c in Catalogo.Cartillas)
                if (string.CompareOrdinal(resto, i, c.Silaba, 0, c.Silaba.Length) == 0 && SePuedeFormar(resto, i + c.Silaba.Length))
                    return true;
            return false;
        }

        [Test]
        public void CombinaEnOrden()
        {
            Assert.AreEqual("masa", Catalogo.Combinar(new[] { "MA", "SA" }));
            Assert.AreEqual("mamá", Catalogo.Combinar(new[] { "MA", "MA" }));
            Assert.IsNull(Catalogo.Combinar(new[] { "SA", "MA" }));
        }

        [Test]
        public void InsigniaDeVocalesAlCompletarlas()
        {
            var p = new Progreso();
            foreach (var v in new[] { "A", "E", "I", "O" }) Assert.IsEmpty(p.RegistrarSilaba(v));
            CollectionAssert.AreEqual(new[] { "vocales" }, p.RegistrarSilaba("U"));
            Assert.IsEmpty(p.RegistrarSilaba("U"));
        }

        [Test]
        public void GuardaYCarga()
        {
            string ruta = Path.Combine(Path.GetTempPath(), "letrar_prueba.txt");
            if (File.Exists(ruta)) File.Delete(ruta);
            var p = new Progreso(ruta);
            p.RegistrarSilaba("MA");
            p.RegistrarPalabra("masa");
            var q = new Progreso(ruta);
            Assert.IsTrue(q.Silabas.Contains("MA"));
            Assert.IsTrue(q.Palabras.Contains("masa"));
            File.Delete(ruta);
        }
    }
}
