using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clasesecu
{
    public class ListaSimple
    {
        public Nodo primero;

        public ListaSimple()
        {
            primero = null;
        }

        public void InsertarAlFinal(char d)
        {
            Nodo nuevo = new Nodo(d);
            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                Nodo temp = primero;
                while (temp.siguiente != null)
                {
                    temp = temp.siguiente;
                }
                temp.siguiente = nuevo;
            }
        }

        public void Imprimir()
        {
            Nodo temp = primero;
            while (temp != null)
            {
                Console.Write(temp.dato);
                temp = temp.siguiente;
            }
            Console.WriteLine();
        }
    }
}
