using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.DataStructures
{
    public class ListaSimpleOrdenada<T>
    {
        private NodoLista<T>? _cabeza;

        public int Cantidad { get; private set; }

        public ListaSimpleOrdenada()
        {
            _cabeza = null;
            Cantidad = 0;
        }

        public void InsertarOrdenado(T elemento, int prioridad)
        {
            var nuevoNodo = new NodoLista<T>(elemento, prioridad);

            // Lista vacía
            if (_cabeza == null)
            {
                _cabeza = nuevoNodo;
                Cantidad++;
                return;
            }

            // Cabeza
            if (prioridad > _cabeza.Prioridad)
            {
                nuevoNodo.Siguiente = _cabeza;
                _cabeza = nuevoNodo;
                Cantidad++;
                return;
            }

            NodoLista<T> actual = _cabeza;
            while (actual.Siguiente != null && actual.Siguiente.Prioridad >= prioridad)
            {
                actual = actual.Siguiente;
            }

            // Final
            if (actual.Siguiente == null)
            {
                actual.Siguiente = nuevoNodo;
                Cantidad++;
                return;
            }

            // Intermedio
            nuevoNodo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevoNodo;
            Cantidad++;
        }

        public IReadOnlyList<T> ObtenerElementos()
        {
            var elementos = new List<T>(Cantidad);
            NodoLista<T>? actual = _cabeza;

            while (actual != null)
            {
                elementos.Add(actual.Valor);
                actual = actual.Siguiente;
            }

            return elementos;
        }
    }
}
