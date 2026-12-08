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
        public bool AtenderSiguienteTicket(out TicketSoporte ticketAtendido)
        {
            ticketAtendido = null;

            IReadOnlyList<TicketSoporte> ordenados = ListarPorPrioridad();
            if (ordenados == null || ordenados.Count == 0)
                return false;

            // Toma el primer ticket disponible (mayor prioridad/urgencia según el orden de la lista)
            TicketSoporte siguiente = ordenados.FirstOrDefault(t => t != null && t.Estado == EstadoTicket.Abierto);
            if (siguiente == null)
                return false;

            siguiente.CambiarEstado(EstadoTicket.EnProgreso);
            ticketAtendido = siguiente;
            return true;
        }
    }
}
