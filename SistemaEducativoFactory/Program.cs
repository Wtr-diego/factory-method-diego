using System;

namespace SistemaEducativoFactory
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SISTEMA EDUCATIVO - DIEGO MARTINEZ");
            Console.WriteLine("Ingrese modalidad (Online, Presencial, Hibrido):");

            string opcion = Console.ReadLine() ?? "";

            IEducacion sistema = EducacionFactory.CrearSistema(opcion);

            if (sistema != null)
            {
                sistema.MostrarDetalles();
            }
            else
            {
                Console.WriteLine("Opción no válida.");
            }
        }
    }
}