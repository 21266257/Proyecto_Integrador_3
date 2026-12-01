using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.Models
{
    public enum PrioridadTicket
    {
        Baja = 1,
        Media = 2,
        Alta = 3,
        Critica = 4
    }

    public enum EstadoTicket
    {
        Abierto = 1,
        EnProgreso = 2,
        Resuelto = 3,
        Cerrado = 4
    }

    public enum TipoTicket
    {
        Critico = 1,
        Requerimiento = 2,
        Mantenimiento = 3
    }
}
