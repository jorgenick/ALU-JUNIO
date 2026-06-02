using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClasesBase
{
   public class Alumno
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }

        public Alumno(string nombre , string apellido)
        {
            this.Nombre = nombre;
            this.Apellido = apellido;
        }

    }
}
