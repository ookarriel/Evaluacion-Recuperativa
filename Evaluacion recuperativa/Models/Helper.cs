using System;
using System.Collections.Generic;
using System.IO;

namespace Evaluacion_recuperativa.Models
{
    public class Helper
    {
        private readonly string rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "datos.txt");

        public void GuardarDatos(string datosRegistro)
        {
            using (StreamWriter sw = new StreamWriter(rutaArchivo, true))
            {
                sw.WriteLine(datosRegistro);
            }
        }

        public List<string> Leer()
        {
            List<string> registros = new List<string>();

            if (File.Exists(rutaArchivo))
            {
                registros.AddRange(File.ReadAllLines(rutaArchivo));
            }
            return registros;
        }
    }
}
