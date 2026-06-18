using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Secund_atvd.Controllers
{
    public class LivroController : ControllerBase
    {
        [ApiController]
        [Route("[controller]")]
        public class Livros : ControllerBase
        {
            private static List<LivroController> livros = new();

            [HttpGet("lista-livros")]
            public IActionResult GetLivros()
            {
                return Ok(livros);
            }

            [HttpPost("cadastrar-livro")]
            public IActionResult CadastrarLivro(LivroController livro)
            {
                livros.Add(livro);
                return Ok("Livro cadastrado com sucesso!");
            }
        }
    }
}