using MesaAyuda.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.DataStructures
{
    public class ListaOrdenadaPrioridad
    {
        private NodoTicket _cabeza;
        public int Cantidad { get; private set; }

        public void InsertarOrdenado(TicketSoporte ticket)
        {
            if (ticket == null) return;

            var nuevoNodo = new NodoTicket(ticket);
            int urgenciaNueva = ticket.CalcularNivelUrgencia();

            if (_cabeza == null || urgenciaNueva > _cabeza.Ticket.CalcularNivelUrgencia())
            {
                nuevoNodo.Siguiente = _cabeza;
                _cabeza = nuevoNodo;
                Cantidad++;
                return;
            }

            NodoTicket actual = _cabeza;
            while (actual.Siguiente != null && actual.Siguiente.Ticket.CalcularNivelUrgencia() >= urgenciaNueva)
            {
                actual = actual.Siguiente;
            }

            nuevoNodo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevoNodo;
            Cantidad++;
        }

        public List<TicketSoporte> ObtenerElementos()
        {
            var resultado = new List<TicketSoporte>(Cantidad);
            NodoTicket actual = _cabeza;

            while (actual != null)
            {
                resultado.Add(actual.Ticket);
                actual = actual.Siguiente;
            }

            return resultado;
        }
    }
}
