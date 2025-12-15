using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colas_Pilas_Listas
{
    internal class PilaLista<T>
    {
        private LinkedList<T> lista = new LinkedList<T>();

        /// <summary>
        /// Agrega un elemento a la cima de la pila.
        /// </summary>
        public void Push(T elemento)
        {
            lista.AddFirst(elemento);  // Agrega al inicio (cima de la pila)
        }

        /// <summary>
        /// Elimina y devuelve el elemento de la cima.
        /// </summary>
        public T Pop()
        {
            if (IsEmpty())
                throw new InvalidOperationException("La pila está vacía.");

            T elemento = lista.First.Value;
            lista.RemoveFirst();
            return elemento;
        }

        /// <summary>
        /// Devuelve el elemento de la cima sin eliminarlo.
        /// </summary>
        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("La pila está vacía.");

            return lista.First.Value;
        }

        /// <summary>
        /// Indica si la pila está vacía.
        /// </summary>
        public bool IsEmpty()
        {
            return lista.Count == 0;
        }

        /// <summary>
        /// Representación en string de la pila (fondo -> cima).
        /// </summary>
        public override string ToString()
        {
            if (IsEmpty())
                return "PilaEnlazada: Vacio";

            var sb = new System.Text.StringBuilder();
            sb.Append("PilaEnlazada: ");

            var nodo = lista.Last;  // Empezamos desde el fondo
            while (nodo != null)
            {
                sb.Append(nodo.Value);
                nodo = nodo.Previous;
                if (nodo != null)
                    sb.Append(", ");
            }
            return sb.ToString();
        }
    }
}
