using MesaAyuda.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.DataStructures
{
    public class NodoTicket
    {
        public TicketSoporte Ticket { get; set; }
        public NodoTicket Siguiente { get; set; }

        public NodoTicket(TicketSoporte ticket, NodoTicket siguiente = null)
        {
            Ticket = ticket;
            Siguiente = siguiente;
        }
    }
}
