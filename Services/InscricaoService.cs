using ApiEvento.Models;

namespace ApiEvento.Services
{
    public class InscricaoService
    {
        private static List<Inscricao> inscricoes = new List<Inscricao>();

        public void Adicionar(Inscricao i)
        {
            if (i.Participante == null || string.IsNullOrEmpty(i.Participante.Email))
            {
                throw new Exception("Email inválido");
            }

            inscricoes.Add(i);
        }

        public List<Inscricao> BuscarPorEmail(string email)
        {
            return inscricoes
                .Where(x => x.Participante.Email == email)
                .ToList();
        }
    }
}