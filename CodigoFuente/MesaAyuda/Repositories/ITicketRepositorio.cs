using MesaAyuda.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.Repositories
{
    public interface ITicketRepositorio
    {
        bool Agregar(TicketSoporte ticket);
        TicketSoporte BuscarPorFolio(string folio);
        IReadOnlyList<TicketSoporte> ObtenerOrdenadosPorPrioridad();
        int Cantidad { get; }
    }
}
