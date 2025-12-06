using ControleGastos.Business.Enums;

namespace ControleGastos.Business.Models
{
    public class Transacao
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public FormaPagamento FormaPagamento { get; set; }
        public int CategoriaId { get; set; }
        public DateTime Data { get; set; }
        public Guid UserId { get; set; }
        
        // Propriedades de navegação
        public Categoria? Categoria { get; set; }
        public User? User { get; set; }
    }
}
