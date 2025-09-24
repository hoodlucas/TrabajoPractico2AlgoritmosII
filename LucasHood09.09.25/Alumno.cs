using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LucasHood09._09._25
{
    internal class Alumno
    {
        public int Id_Alumno {  get; set; }
        public string Apellido { get; set; } = string.Empty;
        public string? Nombre { get; set; }
        public int DNI { get; set; }

        public bool Activo { get; set; }
    }
}
