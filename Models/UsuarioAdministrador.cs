namespace ApiEvento.Models
{
    public class UsuarioAdministrador : Participante
    {
        public void GerarCertificado() 
        {
            Console.WriteLine("Certificado gerado!");
        }
    }
}