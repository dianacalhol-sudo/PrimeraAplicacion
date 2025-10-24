using FirstTestProyect.Repositorio;
using FirstTestProyect.Services;
using System;

namespace FirstTestProyect
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("salario Bruto Anual");
            var salarioBrutoAnual = Console.ReadLine();
            if (!decimal.TryParse(salarioBrutoAnual, out decimal salarioBrutoAnualDecimal))
            {
                Console.WriteLine("No es un valor válido, Pulsa enter para salir");
                Console.ReadLine();
                return;
            }
            var taxService = new TaxService(new RangeRepositorio());
            Console.WriteLine($"vas a pargar: {taxService.GetImpuesto(decimal.Parse(salarioBrutoAnual))}");
            Console.ReadLine();
        }
    }
}
