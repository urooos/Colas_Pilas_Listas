using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colas_Pilas_Listas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================");
            Console.WriteLine("Pila Enlazada");
            Console.WriteLine("============================");
            // Prueba PilaEnlazada
            PilaLista<int> pila = new PilaLista<int>();
            pila.Push(10);
            pila.Push(20);
            pila.Push(30);
            Console.WriteLine(pila);        // [10, 20, 30] (cima)
            Console.WriteLine("Cima: " + pila.Peek());
            pila.Pop();
            Console.WriteLine(pila);

            Console.WriteLine("\n\n============================");
            Console.WriteLine("Cola Enlazada");
            Console.WriteLine("============================");
            // Prueba ColaEnlazada
            ColaLista<int> cola = new ColaLista<int>();
            cola.Enqueue(10);
            cola.Enqueue(20);
            cola.Enqueue(30);
            Console.WriteLine(cola);        // [10, 20, 30] (frente -> final)
            Console.WriteLine("Frente: " + cola.Peek());
            cola.Dequeue();
            Console.WriteLine(cola);
        }
    }
}
