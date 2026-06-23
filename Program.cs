namespace AeroCheck
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Aeronave> aeronaves = new List<Aeronave>();

            aeronaves.Add(new AvionComercial(8500, 180));
            aeronaves.Add(new AvionComercial(12500, 250));

            aeronaves.Add(new Helicoptero(300, 120));
            aeronaves.Add(new Helicoptero(600, 100));

            Console.WriteLine("Sistema AeroCheck");
            Console.WriteLine("");

            foreach (Aeronave aeronave in aeronaves)
            {
                Console.WriteLine(aeronave.GenerarReporteMantenimiento());
            }

            Console.WriteLine("");
            Console.WriteLine("Fin del diagnóstico");

            Console.ReadKey();
        }
    }
}