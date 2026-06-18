using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Secund_atvd.Controllers
{
    [ApiController]
    [Route("controller")]
    public class JogoController : ControllerBase
    {
        private static List<Jogo> jogos = new();

        [HttpGet("Listar-Jogos")]

        public IActionResult GetJogos()
        {
            return Ok(jogos);
        }

        [HttpPost("Cadastrar-Jogo")]

        public IActionResult CadastrarJogo(Jogo jogo)
        {
            jogos.Add(jogo);
            return Ok("Jogo cadastrado");
        }

        [HttpPut("{id}/Atualizar-Jogo")]
        public IActionResult AtualizarJogo(int id, Jogo atualizarJogo)
        {
            var Jogo = jogos.FirstOrDefault(c => c.Id == id);

            if (Jogo == null)
            {
                return NotFound("Jogo Não encontrado!");
            }

            Jogo.Nome = atualizarJogo.Nome;
            Jogo.AnoLancamento = atualizarJogo.AnoLancamento;

            return Ok("Jogo editado!");

        }

        [HttpDelete("{id}/Deletar-Jogo")]
        public IActionResult DeletarJogo(int id, Jogo deletarJogo)
        {
            var Jogo = jogos.FirstOrDefault(c => c.Id == id);
            if (Jogo == null)
            {
                return NotFound("Jogo Não encontrado!");
            }

            jogos.Remove(Jogo);

            return NotFound("Jogo deletado!");
        }
    }
}