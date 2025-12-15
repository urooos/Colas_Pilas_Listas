using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colas_Pilas_Listas
{
    internal class ColaLista<T>
    {
        private LinkedList<T> lista = new LinkedList<T>();

        /// <summary>
        /// Agrega un elemento al final de la cola.
        /// </summary>
        public void Enqueue(T elemento)
        {
            lista.AddLast(elemento);   // Agrega al final
        }

        /// <summary>
        /// Elimina y devuelve el elemento del frente.
        /// </summary>
        public T Dequeue()
        {
            if (IsEmpty())
                throw new InvalidOperationException("La cola está vacía.");

            T elemento = lista.First.Value;
            lista.RemoveFirst();
            return elemento;
        }

        /// <summary>
        /// Devuelve el elemento del frente sin eliminarlo.
        /// </summary>
        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("La cola está vacía.");

            return lista.First.Value;
        }

        /// <summary>
        /// Indica si la cola está vacía.
        /// </summary>
        public bool IsEmpty()
        {
            return lista.Count == 0;
        }

        /// <summary>
        /// Representación en string de la cola (frente -> final).
        /// </summary>
        public override string ToString()
        {
            if (IsEmpty())
                return "ColaEnlazada: Vacio";

            var sb = new System.Text.StringBuilder();
            sb.Append("ColaEnlazada: ");

            var nodo = lista.First;
            while (nodo != null)
            {
                sb.Append(nodo.Value);
                nodo = nodo.Next;
                if (nodo != null)
                    sb.Append(", ");
            }

            return sb.ToString();
        }
    }
}
