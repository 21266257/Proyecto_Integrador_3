using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.Models
{
    public abstract class TicketSoporte
    {
        public string Folio { get; protected set; }
        public string Titulo { get; protected set; }
        public string Descripcion { get; protected set; }
        public PrioridadTicket Prioridad { get; protected set; }
        public EstadoTicket Estado { get; protected set; }
        public DateTime FechaCreacion { get; protected set; }

        public abstract TipoTicket Tipo { get; }

        protected TicketSoporte(string folio, string titulo, string descripcion, PrioridadTicket prioridad)
        {
            Folio = folio;
            Titulo = titulo;
            Descripcion = descripcion;
            Prioridad = prioridad;
            Estado = EstadoTicket.Abierto;
            FechaCreacion = DateTime.Now;
        }

        public virtual void CambiarEstado(EstadoTicket nuevoEstado)
        {
            Estado = nuevoEstado;
        }

        public abstract int CalcularNivelUrgencia();
    }

    public sealed class TicketCritico : TicketSoporte
    {
        public override TipoTicket Tipo => TipoTicket.Critico;
        public string AreaAfectada { get; }

        public TicketCritico(string folio, string titulo, string descripcion, string areaAfectada)
            : base(folio, titulo, descripcion, PrioridadTicket.Critica)
        {
            AreaAfectada = areaAfectada;
        }

        public override int CalcularNivelUrgencia() => 100;
    }

    public sealed class TicketRequerimiento : TicketSoporte
    {
        public override TipoTicket Tipo => TipoTicket.Requerimiento;
        public string ModuloSolicitado { get; }

        public TicketRequerimiento(string folio, string titulo, string descripcion, PrioridadTicket prioridad, string moduloSolicitado)
            : base(folio, titulo, descripcion, prioridad)
        {
            ModuloSolicitado = moduloSolicitado;
        }

        public override int CalcularNivelUrgencia() => (int)Prioridad * 15;
    }

    public sealed class TicketMantenimiento : TicketSoporte
    {
        public override TipoTicket Tipo => TipoTicket.Mantenimiento;
        public DateTime VentanaProgramada { get; }

        public TicketMantenimiento(string folio, string titulo, string descripcion, PrioridadTicket prioridad, DateTime ventanaProgramada)
            : base(folio, titulo, descripcion, prioridad)
        {
            VentanaProgramada = ventanaProgramada;
        }

        public override int CalcularNivelUrgencia() => (int)Prioridad * 10;
    }
}
