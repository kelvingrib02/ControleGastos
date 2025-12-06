namespace ControleGastos.Business.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        public bool Ativo { get; set; }
        public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
        public ICollection<Fatura> Faturas { get; set; } = new List<Fatura>();
        public ICollection<Receita> Receitas { get; set; } = new List<Receita>();
    }
}
