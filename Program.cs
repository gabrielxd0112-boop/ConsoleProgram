using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clasesecu;

namespace ConsoleProgram
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese expresión infija (ejemplo: a+b*(c-d) ):");
            string infija = Console.ReadLine();

            ListaSimple postfija = new ListaSimple();
            Conversor conv = new Conversor(infija);

            conv.ConvertirInfijaAPostfija();
            postfija.Imprimir();

            Console.ReadKey();

        }
    }
}
