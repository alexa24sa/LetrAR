using System.Collections.Generic;
using System.Linq;
using LetrAR.Core;
using NUnit.Framework;

namespace LetrAR.Pruebas
{
    public class AcomodoPruebas
    {
        const float Ancho = 990f, Alto = 1270f; // zona de "Lee tu mundo" en un teléfono vertical

        static List<string[]> Grupos(params string[] palabras) =>
            palabras.Select(p => Silabificador.Dividir(p).Select(s => s.ToUpperInvariant()).ToArray()).ToList();

        [Test]
        public void TodoQuedaDentroDeLaZonaYSinEncimarse()
        {
            var grupos = Grupos("CHOCOLATE", "DE", "LECHE", "GALLETAS", "SABOR", "ORIGINAL", "CONTENIDO", "NETO", "GRAMOS");
            var cajas = Acomodo.Calcular(grupos, Ancho, Alto);
            Assert.IsNotEmpty(cajas);
            foreach (var c in cajas)
            {
                Assert.GreaterOrEqual(c.X, -0.01f);
                Assert.GreaterOrEqual(c.Y, -0.01f);
                Assert.LessOrEqual(c.X + c.Ancho, Ancho + 0.01f);
                Assert.LessOrEqual(c.Y + c.Alto, Alto + 0.01f);
                Assert.GreaterOrEqual(c.Alto, Acomodo.AltoMinimo - 0.01f);
            }
            for (int i = 0; i < cajas.Count; i++)
                for (int j = i + 1; j < cajas.Count; j++)
                {
                    var a = cajas[i]; var b = cajas[j];
                    bool encimadas = a.X < b.X + b.Ancho && b.X < a.X + a.Ancho && a.Y < b.Y + b.Alto && b.Y < a.Y + a.Alto;
                    Assert.IsFalse(encimadas, $"Se enciman {grupos[a.Grupo][a.Indice]} y {grupos[b.Grupo][b.Indice]}");
                }
        }

        [Test]
        public void UnaPalabraNuncaSeParteEnDosRenglones()
        {
            var cajas = Acomodo.Calcular(Grupos("MARIPOSA", "CAMIONETA", "TELEVISION", "REFRIGERADOR"), Ancho, Alto);
            foreach (var g in cajas.GroupBy(c => c.Grupo))
                Assert.AreEqual(1, g.Select(c => c.Y).Distinct().Count());
        }

        [Test]
        public void ConMuchasPalabrasSiempreSaleLaDelReto()
        {
            var palabras = Enumerable.Range(0, 80).Select(i => "PALABRA").ToList();
            palabras.Add("MARIPOSA");
            var cajas = Acomodo.Calcular(Grupos(palabras.ToArray()), Ancho, Alto, palabras.Count - 1);
            Assert.IsTrue(cajas.Any(c => c.Grupo == palabras.Count - 1));
            Assert.AreEqual(4, cajas.Count(c => c.Grupo == palabras.Count - 1)); // MA-RI-PO-SA completa
        }

        [Test]
        public void PocasPalabrasSalenGrandes()
        {
            var cajas = Acomodo.Calcular(Grupos("DE"), Ancho, Alto);
            Assert.AreEqual(1, cajas.Count);
            Assert.AreEqual(Acomodo.AltoMaximo, cajas[0].Alto, 0.01f);
        }
    }
}
