using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeroCheck
{
    public class AvionComercial : Aeronave
    {
        public int PasajerosMaximos { get; set; }

        public AvionComercial(int horasVuelo, int pasajerosMaximos)
            : base(horasVuelo)
        {
            PasajerosMaximos = pasajerosMaximos;
        }

        public override string GenerarReporteMantenimiento()
        {
            string reporte =
                $"Avión comercial para {PasajerosMaximos} pasajeros. " +
                $"Horas de vuelo: {HorasVuelo}.";

            if (HorasVuelo > 10000)
            {
                reporte += " Revisión de Turbinas Tipo A obligatoria.";
            }

            return reporte;
        }
    }
}