using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Secund_atvd.models;

namespace Secund_atvd.Controllers
{
    public class CarroController : ControllerBase
    {
        [ApiController]
        [Route("controller")]
        public class CarrosController : ControllerBase
        {
            private static List<Carro> carros = new();

            [HttpGet("Listar-Carros")]

            public IActionResult GetCarros()
            {
                return Ok(carros);
            }

            [HttpPost("Cadastrar-Carro")]

            public IActionResult CadastrarCarro(Carro carro)
            {
                carros.Add(carro);
                return Ok("Carro cadastrado");
            }

            [HttpPut("{id}/Atualizar-Carro")]
            public IActionResult AtualizarCarro(int id, Carro atualizarCarro)
            {
                var carro = carros.FirstOrDefault(c => c.Id == id);

                if (carro == null)
                {
                    return NotFound("Carro Não encontrado!");
                }

                carro.Nome = atualizarCarro.Nome;
                carro.Modelo = atualizarCarro.Modelo;
                carro.Ano = atualizarCarro.Ano;

                return Ok("Carro editado!");

            }

            [HttpDelete("{id}/Deletar-carro")]
            public IActionResult DeletarCarro(int id, Carro deletarCarro)
            {
                var carro = carros.FirstOrDefault(c => c.Id == id);
                if (carro == null)
                {
                    return NotFound("Carro Não encontrado!");
                }

                carros.Remove(carro);

                return NotFound("Carro deletado!");
            }
        }
    }
}