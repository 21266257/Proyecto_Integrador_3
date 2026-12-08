using MesaAyuda.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.Services
{
    public interface IServicioMesaAyuda
    {
        bool RegistrarTicket(TicketSoporte ticket);
        TicketSoporte ConsultarTicket(string folio);
        IReadOnlyList<TicketSoporte> ListarPorPrioridad();
        bool AtenderSiguienteTicket(out TicketSoporte ticketAtendido);
    }
}
