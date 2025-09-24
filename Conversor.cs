using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clasesecu
{
    public class Conversor
    {
        public string infija; // ahora la guardamos aquí
        public ListaSimple salida;
        public Conversor(string expresion)
        {
            infija = expresion;
            salida = new ListaSimple();
        }

        public int Orden(char op)
        {
            if (op == '+' || op == '-') return 1;
            if (op == '*' || op == '/') return 2;
            return 0;
        }

        public void ConvertirInfijaAPostfija()
        {
            
            Pila operadores = new Pila();

            int i = 0;
            while (i < infija.Length)
            {
                char c = infija[i];

                Console.WriteLine("\nLeyendo: " + c);

                if ((c >= 'a' && c <= 'z')  || (c >= '0' && c <= '9'))
                {
                    // es operando (letra o número)
                    salida.InsertarAlFinal(c);
                }
                else if (c == '(') // paréntesis izquierdo
                {
                    operadores.Apilar(c);
                }
                else if (c == ')') // paréntesis derecho
                {
                    while (operadores.Vacio() == false && operadores.MirarCima() != '(')
                    {
                        salida.InsertarAlFinal(operadores.Desapilar());
                    }
                    operadores.Desapilar(); // quitar '('
                }
                else // operador
                {
                    while (operadores.Vacio() == false && Orden(operadores.MirarCima()) >= Orden(c))
                    {
                        salida.InsertarAlFinal(operadores.Desapilar());
                    }
                    operadores.Apilar(c);
                }

                // Mostrar estado actual
                Console.Write("Lista de salida: ");
                salida.Imprimir();
                Console.WriteLine();
                Console.Write("Pila de operadores: ");
                operadores.Imprimir();
                Console.WriteLine();

                i = i + 1;
            }

            // Vaciar pila
            while (operadores.Vacio() == false)
            {
                salida.InsertarAlFinal(operadores.Desapilar());
            }

            Console.WriteLine("\n--- Expresión final en Postfija ---");
            salida.Imprimir();
            Console.WriteLine();
        }
    }
}
