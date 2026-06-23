using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AeroCheck
{
    public class Aeronave
    {
        private int _horasVuelo;

        public int HorasVuelo
        {
            get { return _horasVuelo; }
            set
            {
                if (value < 0)
                {
                    _horasVuelo = 0;
                }
                else
                {
                    _horasVuelo = value;
                }
            }
        }

        public Aeronave(int horasVuelo)
        {
            HorasVuelo = horasVuelo;
        }

        public virtual string GenerarReporteMantenimiento()
        {
            return $"Horas de vuelo registradas: {HorasVuelo}.";
        }
    }
}