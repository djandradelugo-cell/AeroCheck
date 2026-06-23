using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeroCheck
{
    public class Helicoptero : Aeronave
    {
        public int CiclosRotor { get; set; }

        public Helicoptero(int horasVuelo, int ciclosRotor)
            : base(horasVuelo)
        {
            CiclosRotor = ciclosRotor;
        }

        public override string GenerarReporteMantenimiento()
        {
            int desgaste = HorasVuelo * CiclosRotor;

            if (desgaste > 50000)
            {
                return $"Helicóptero: índice de desgaste {desgaste}. Alerta: Reemplazo de palas requerido.";
            }

            return $"Helicóptero: índice de desgaste {desgaste}. Mantenimiento dentro de los parámetros normales.";
        }
    }
}