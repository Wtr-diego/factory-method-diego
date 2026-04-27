namespace SistemaEducativoFactory
{
    public class EducacionFactory
    {
        public static IEducacion CrearSistema(string tipo)
        {
            if (string.IsNullOrEmpty(tipo)) return null;

            return tipo.ToLower() switch
            {
                "online" => new EducacionOnline(),
                "presencial" => new EducacionPresencial(),
                "hibrido" => new EducacionHibrido(),
                _ => null
            };
        }
    }
}