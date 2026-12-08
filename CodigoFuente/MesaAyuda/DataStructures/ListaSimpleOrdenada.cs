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
        public T? Buscar(Func<T, bool> predicado)
        {
            if (predicado == null || _cabeza == null)
                return default;

            NodoLista<T>? actual = _cabeza;
            while (actual != null)
            {
                if (actual.Valor != null && predicado(actual.Valor))
                    return actual.Valor;

                actual = actual.Siguiente;
            }

            return default;
        }
        public bool Eliminar(Func<T, bool> predicado)
        {
            if (predicado == null || _cabeza == null)
                return false;

            // Eliminar en cabeza
            if (_cabeza.Valor != null && predicado(_cabeza.Valor))
            {
                _cabeza = _cabeza.Siguiente;
                Cantidad--;
                return true;
            }

            NodoLista<T>? anterior = _cabeza;
            NodoLista<T>? actual = _cabeza.Siguiente;

            // Eliminar en intermedio o al final
            while (actual != null)
            {
                if (actual.Valor != null && predicado(actual.Valor))
                {
                    anterior!.Siguiente = actual.Siguiente;
                    Cantidad--;
                    return true;
                }

                anterior = actual;
                actual = actual.Siguiente;
            }

            return false;
        }
    }
}
