using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prac
{
    public class nodo
    {
        public int Id;
        public string nombre;
        public nodo sig = null; // Apunta al contenedor que está debajo
    }
}
