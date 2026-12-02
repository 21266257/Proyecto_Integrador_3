using MesaAyuda.Models;
using MesaAyuda.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.Services
{
    public class ServicioMesaAyuda : IServicioMesaAyuda
    {
        private readonly ITicketRepositorio _repositorio;

        public ServicioMesaAyuda(ITicketRepositorio repositorio)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        }

        public bool RegistrarTicket(TicketSoporte ticket)
        {
            if (ticket == null || string.IsNullOrWhiteSpace(ticket.Folio) || string.IsNullOrWhiteSpace(ticket.Titulo))
                return false;

            return _repositorio.Agregar(ticket);
        }

        public TicketSoporte ConsultarTicket(string folio)
        {
            if (string.IsNullOrWhiteSpace(folio))
                return null;

            return _repositorio.BuscarPorFolio(folio.Trim());
        }

        public IReadOnlyList<TicketSoporte> ListarPorPrioridad()
        {
            return _repositorio.ObtenerOrdenadosPorPrioridad();
        }
    }
}
