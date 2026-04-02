namespace ApiEvento.Models
{
    public class Evento
    {
        public string Nome { get; set; }
        public List<Atividade> Atividades { get; set; } = new List<Atividade>();
    }
}