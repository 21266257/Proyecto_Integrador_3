using MesaAyuda.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MesaAyuda.DataStructures
{
    public class AlmacenTicketsPropio
    {
        private TicketSoporte[] _arregloBase;
        private IndiceFolio[] _indiceFolios;
        private readonly ListaOrdenadaPrioridad _listaPrioridad;
        private int _cantidad;

        public int Cantidad => _cantidad;

        public AlmacenTicketsPropio(int capacidadInicial = 16)
        {
            int capacidad = capacidadInicial > 0 ? capacidadInicial : 16;
            _arregloBase = new TicketSoporte[capacidad];
            _indiceFolios = new IndiceFolio[capacidad];
            _listaPrioridad = new ListaOrdenadaPrioridad();
            _cantidad = 0;
        }

        public bool Agregar(TicketSoporte ticket)
        {
            if (ticket == null || string.IsNullOrWhiteSpace(ticket.Folio))
                return false;

            if (BuscarPorFolio(ticket.Folio) != null)
                return false;

            if (_cantidad == _arregloBase.Length)
                AsegurarCapacidad();

            _arregloBase[_cantidad] = ticket;
            _indiceFolios[_cantidad] = new IndiceFolio(ticket.Folio, ticket);
            _cantidad++;

            Array.Sort(_indiceFolios, 0, _cantidad);
            _listaPrioridad.InsertarOrdenado(ticket);

            return true;
        }

        public TicketSoporte BuscarPorFolio(string folio)
        {
            if (string.IsNullOrWhiteSpace(folio) || _cantidad == 0)
                return null;

            int izquierda = 0;
            int derecha = _cantidad - 1;

            while (izquierda <= derecha)
            {
                int medio = izquierda + ((derecha - izquierda) / 2);
                int comparacion = string.Compare(_indiceFolios[medio].Folio, folio, StringComparison.OrdinalIgnoreCase);

                if (comparacion == 0)
                    return _indiceFolios[medio].Ticket;

                if (comparacion < 0)
                    izquierda = medio + 1;
                else
                    derecha = medio - 1;
            }

            return null;
        }

        public IReadOnlyList<TicketSoporte> ObtenerOrdenadosPorPrioridad()
        {
            return _listaPrioridad.ObtenerElementos();
        }

        private void AsegurarCapacidad()
        {
            int nuevaCapacidad = _arregloBase.Length * 2;
            Array.Resize(ref _arregloBase, nuevaCapacidad);
            Array.Resize(ref _indiceFolios, nuevaCapacidad);
        }
        private void InsertarIndiceOrdenado(IndiceFolio nuevoIndice)
        {
            int i = _cantidad - 1;
            while (i >= 0 && _indiceFolios[i].CompareTo(nuevoIndice) > 0)
            {
                _indiceFolios[i + 1] = _indiceFolios[i];
                i--;
            }
            _indiceFolios[i + 1] = nuevoIndice;
        }
    }
}
