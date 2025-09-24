using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clasesecu
{
    public class Pila
    {
        public Nodo cima;

        public Pila()
        {
           cima = null;
        }

        public void Apilar(char d)
        {
            Nodo nuevo = new Nodo(d);
            nuevo.siguiente = cima;
           cima = nuevo;
        }

        public char Desapilar()
        {
            if (cima == null) return '\0';
            char dato = cima.dato;
            cima = cima.siguiente;
            return dato;
        }

        public char MirarCima()
        { 
            if (cima == null) return '\0';
            return cima.dato;
        }

        public bool Vacio()
        {
            if (cima == null) return true;
            else return false;
        }
        public void Imprimir()
        {
            Nodo temp = cima;
            while (temp != null)
            {
                Console.Write(temp.dato);
                temp = temp.siguiente;
            }
            Console.WriteLine();
        }
    }
}
