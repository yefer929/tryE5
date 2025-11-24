using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tryE5
{
    class Program
    {
        static void Main(string[] args)
        {
            string frase;
            int contador = 0;
            Console.WriteLine("Ingrese una frase: ");
            frase = Console.ReadLine();
            contador++;
            Console.WriteLine("La frase ingresada es: " + frase);
            Console.WriteLine("La cantidad de frases ingresadas es: " + contador);
            Console.ReadKey();

        }
    }
}
