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

            var nuevoIndice = new IndiceFolio(ticket.Folio.Trim(), ticket);
            _arregloBase[_cantidad] = ticket;
            InsertarIndiceOrdenado(nuevoIndice);
            _cantidad++;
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
        public bool EliminarPorFolio(string folio)
        {
            if (string.IsNullOrWhiteSpace(folio) || _cantidad == 0)
                return false;

            string folioLimpio = folio.Trim();

            // 1. Buscar índice en _indiceFolios con búsqueda binaria
            int izquierda = 0;
            int derecha = _cantidad - 1;
            int indiceEncontrado = -1;
            TicketSoporte? ticketAEliminar = null;

            while (izquierda <= derecha)
            {
                int medio = izquierda + ((derecha - izquierda) / 2);
                int cmp = string.Compare(_indiceFolios[medio].Folio, folioLimpio, StringComparison.OrdinalIgnoreCase);

                if (cmp == 0)
                {
                    indiceEncontrado = medio;
                    ticketAEliminar = _indiceFolios[medio].Ticket;
                    break;
                }

                if (cmp < 0)
                    izquierda = medio + 1;
                else
                    derecha = medio - 1;
            }
            
            if (indiceEncontrado == -1 || ticketAEliminar == null)
                return false;

            // 2. Desplazar elementos en _indiceFolios para no dejar huecos
            for (int i = indiceEncontrado; i < _cantidad - 1; i++)
            {
                _indiceFolios[i] = _indiceFolios[i + 1];
            }
            _indiceFolios[_cantidad - 1] = default!;

            // 3. Quitar del _arregloBase y compactar
            int posBase = Array.IndexOf(_arregloBase, ticketAEliminar, 0, _cantidad);
            if (posBase >= 0)
            {
                for (int i = posBase; i < _cantidad - 1; i++)
                {
                    _arregloBase[i] = _arregloBase[i + 1];
                }
                _arregloBase[_cantidad - 1] = default!;
            }

            _cantidad--;

            // 4. Sincronizar con _listaPrioridad si tiene método de eliminación
            // Si ListaOrdenadaPrioridad tiene Eliminar(t => string.Equals(t.Folio, folioLimpio, StringComparison.OrdinalIgnoreCase)), llámalo aquí.

            return true;
        }
    }
}
