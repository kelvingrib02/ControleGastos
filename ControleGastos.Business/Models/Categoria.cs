namespace ControleGastos.Business.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
        public ICollection<Receita> Receitas { get; set; } = new List<Receita>();
    }
}
