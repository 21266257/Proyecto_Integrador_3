using MesaAyuda.DataStructures;
using MesaAyuda.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.Repositories
{
    public class TicketRepositorioPropio : ITicketRepositorio
    {
        private readonly AlmacenTicketsPropio _almacen;

        public TicketRepositorioPropio(int capacidadInicial = 16)
        {
            _almacen = new AlmacenTicketsPropio(capacidadInicial);
        }

        public int Cantidad => _almacen.Cantidad;

        public bool Agregar(TicketSoporte ticket)
        {
            return _almacen.Agregar(ticket);
        }

        public TicketSoporte BuscarPorFolio(string folio)
        {
            return _almacen.BuscarPorFolio(folio);
        }

        public IReadOnlyList<TicketSoporte> ObtenerOrdenadosPorPrioridad()
        {
            return _almacen.ObtenerOrdenadosPorPrioridad();
        }
    }
}
