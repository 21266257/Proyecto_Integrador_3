using MesaAyuda.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.DataStructures
{
    public readonly struct IndiceFolio : IComparable<IndiceFolio>
    {
        public string Folio { get; }
        public TicketSoporte Ticket { get; }

        public IndiceFolio(string folio, TicketSoporte ticket)
        {
            Folio = folio;
            Ticket = ticket;
        }

        public int CompareTo(IndiceFolio other)
        {
            return string.Compare(Folio, other.Folio, StringComparison.OrdinalIgnoreCase);
        }
    }
}
