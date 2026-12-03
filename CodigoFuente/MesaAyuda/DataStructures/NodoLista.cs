using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.DataStructures
{
    public class NodoLista<T>
    {
        public T Valor { get; set; }
        public int Prioridad { get; set; }
        public NodoLista<T>? Siguiente { get; set; }

        public NodoLista(T valor, int prioridad)
        {
            Valor = valor;
            Prioridad = prioridad;
            Siguiente = null;
        }
    }
}