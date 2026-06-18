using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Secund_atvd.models;

namespace Secund_atvd.Controllers
{
    public class FilmesController : ControllerBase
    {

        private static List<Filme> filmes = new List<Filme>
        {
            new Filme {Id = 1 , Nome = "Para Sempre Seu", Genero = "Romance"}
        };


        [HttpGet("listar-filmes")]
        public IActionResult GetMostrarFilmes()
        {
            return Ok(filmes);
        }

        [HttpPost]

        public IActionResult AdicionarFilme(Filme filme)
        {
            filmes.Add(filme);

            return NotFound("Filme Adicionado");
        }

        [HttpPut("{id}/editar")]
        public IActionResult EditarFilme(int id, Filme editarFilme)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);

            if (filme == null)
            {
                return NotFound("Filme não encontrado!");
            }

            filme.Nome = editarFilme.Nome;
            filme.Genero = editarFilme.Genero;

            return Ok(filme);
        }

        [HttpDelete("{id}/Deletar-Filme")]

        public IActionResult DeletarFilme(int id, Filme deletarFilme)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);

            if (filme == null)
            {
                return NotFound("Filme não encontrado!");
            }

            filmes.Remove(filme);

            return Ok("Filme Deletado");
        }

    }
}