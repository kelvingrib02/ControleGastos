using ControleGastos.Business.Models;
using ControleGastos.Infra.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.WebApps.Controllers
{
    public class TransacaoController : Controller
    {
        private readonly AppDbContext _context;

        public TransacaoController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult RegistrarGasto([FromBody] Transacao? tr)
        {
            if (tr == null || !ModelState.IsValid)
            {
                return BadRequest(new { mensagem = "Dados inválidos" });
            }

            try
            {
                var transacao = new Transacao
                {
                    Descricao = tr.Descricao,
                    Valor = tr.Valor,
                    Tipo = tr.Tipo,
                    FormaPagamento = tr.FormaPagamento,
                    CategoriaId = tr.CategoriaId,
                    Data = DateTime.Now,
                    UserId = tr.UserId
                };

                _context.Transacao.Add(transacao);
                _context.SaveChanges();

                return Ok(new { mensagem = "Transação registrada com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao registrar transação", erro = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult RegistrarReceita([FromBody] Receita? tr)
        {
            if (tr == null || !ModelState.IsValid)
            {
                return BadRequest(new { mensagem = "Dados inválidos" });
            }

            try
            {
                var receita = new Receita
                {
                    Descricao = tr.Descricao,
                    Valor = tr.Valor,
                    Tipo = tr.Tipo,
                    OrigemReceita = tr.OrigemReceita,
                    CategoriaId = tr.CategoriaId,
                    Data = DateTime.Now,
                    UserId = tr.UserId
                };

                _context.Receita.Add(receita);
                _context.SaveChanges();

                return Ok(new { mensagem = "Receita registrada com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao registrar receita", erro = ex.Message });
            }
        }
    }
}
