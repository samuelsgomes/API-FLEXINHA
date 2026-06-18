using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Secund_atvd.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProdutoController : ControllerBase
    {
        List<Produto> produtos = new List<Produto>
        {
            new Produto{Id = 2 , Nome ="Pastel Senai", Preco = 2},
            new Produto{Id = 1 , Nome ="Celular ", Preco = 3000},
            new Produto{Id = 3 , Nome ="Macaxeira ", Preco = 10},
            new Produto{Id = 3 , Nome ="Garrafa", Preco = 100},
            new Produto{Id = 3 , Nome ="Corpo humano", Preco = 0}
        };

        [HttpGet("lista-de-produtos")]
        public IActionResult Get()
        {
            return Ok(produtos);
        }
        
        [HttpGet("produtos-acima-de-100-reais")]
        public IActionResult ProdutosAcimaDe100()
        {
            var produtosFiltrados = produtos
                .Where(p => p.Preco > 100)
                .ToList();
            
            if (!produtosFiltrados.Any())
            {
                return NotFound("Nenhum produto acima de 100 foi encontrado, digite outro");
            }
            return Ok(produtosFiltrados);
        }
    }
}