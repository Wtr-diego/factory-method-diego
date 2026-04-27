using System;

namespace SistemaEducativoFactory
{
    public class EducacionOnline : IEducacion
    {
        public void MostrarDetalles() => Console.WriteLine("Modalidad Online: Accediendo a plataforma virtual.");
    }

    public class EducacionPresencial : IEducacion
    {
        public void MostrarDetalles() => Console.WriteLine("Modalidad Presencial: Aula asignada en el edificio A.");
    }

    public class EducacionHibrido : IEducacion
    {
        public void MostrarDetalles() => Console.WriteLine("Modalidad Híbrida: Combinando aula física y Zoom.");
    }
}