using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clasesecu
{
    public class Nodo
    {
        public char dato;
        public Nodo siguiente;

        public Nodo(char d)
        {
            dato = d;
            siguiente = null;
        }
    }
}
