using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LetrAR.Core
{
    /// <summary>Colección local de sílabas y palabras aprendidas, con insignias. Se guarda en un archivo de texto.</summary>
    public class Progreso
    {
        public readonly HashSet<string> Silabas = new HashSet<string>();
        public readonly HashSet<string> Palabras = new HashSet<string>();
        public readonly HashSet<string> Insignias = new HashSet<string>();
        readonly string ruta;

        /// <summary>Crea el progreso. Entrada: ruta del archivo (null = solo en memoria).</summary>
        public Progreso(string ruta = null)
        {
            this.ruta = ruta;
            Cargar();
        }

        /// <summary>
        /// Registra una sílaba aprendida.
        /// Entrada: sílaba. Salida: insignias nuevas obtenidas con este registro (vacío si ninguna).
        /// </summary>
        public List<string> RegistrarSilaba(string silaba)
        {
            if (string.IsNullOrEmpty(silaba) || !Silabas.Add(silaba.ToUpperInvariant())) return new List<string>();
            var nuevas = Catalogo.Insignias
                .Where(i => !Insignias.Contains(i.Key) && i.Value.All(Silabas.Contains))
                .Select(i => i.Key).ToList();
            foreach (var n in nuevas) Insignias.Add(n);
            Guardar();
            return nuevas;
        }

        /// <summary>Registra una palabra formada. Entrada: palabra. Salida: true si es nueva.</summary>
        public bool RegistrarPalabra(string palabra)
        {
            if (string.IsNullOrEmpty(palabra) || !Palabras.Add(palabra.ToLowerInvariant())) return false;
            Guardar();
            return true;
        }

        void Cargar()
        {
            if (ruta == null || !File.Exists(ruta)) return;
            foreach (var linea in File.ReadAllLines(ruta))
            {
                var partes = linea.Split(new[] { ':' }, 2);
                if (partes.Length != 2) continue;
                var valores = partes[1].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                var destino = partes[0] == "silabas" ? Silabas : partes[0] == "palabras" ? Palabras : partes[0] == "insignias" ? Insignias : null;
                if (destino == null) continue;
                foreach (var v in valores) destino.Add(v);
            }
        }

        void Guardar()
        {
            if (ruta == null) return;
            File.WriteAllLines(ruta, new[]
            {
                "silabas:" + string.Join(",", Silabas),
                "palabras:" + string.Join(",", Palabras),
                "insignias:" + string.Join(",", Insignias),
            });
        }
    }
}
