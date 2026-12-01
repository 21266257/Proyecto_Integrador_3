using MesaAyuda.Models;
using MesaAyuda.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.Adapters
{
    public class AdaptadorListaNet : ITicketRepositorio
    {
        private readonly List<TicketSoporte> _tickets = new List<TicketSoporte>();
        private readonly Dictionary<string, TicketSoporte> _indicePorFolio =
            new Dictionary<string, TicketSoporte>(StringComparer.OrdinalIgnoreCase);

        public int Cantidad => _tickets.Count;

        public bool Agregar(TicketSoporte ticket)
        {
            if (ticket == null || string.IsNullOrWhiteSpace(ticket.Folio))
                return false;

            if (_indicePorFolio.ContainsKey(ticket.Folio))
                return false;

            _tickets.Add(ticket);
            _indicePorFolio[ticket.Folio] = ticket;
            return true;
        }

        public TicketSoporte BuscarPorFolio(string folio)
        {
            if (string.IsNullOrWhiteSpace(folio))
                return null;

            return _indicePorFolio.TryGetValue(folio, out TicketSoporte ticket) ? ticket : null;
        }

        public IReadOnlyList<TicketSoporte> ObtenerOrdenadosPorPrioridad()
        {
            return _tickets
                .OrderByDescending(t => t.CalcularNivelUrgencia())
                .ThenByDescending(t => t.Prioridad)
                .ToList()
                .AsReadOnly();
        }
    }
}
