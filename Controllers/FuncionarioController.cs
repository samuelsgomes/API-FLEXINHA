using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Secund_atvd.models;

namespace Secund_atvd.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FuncionarioController : ControllerBase
    {
        private static List<Funcionario> funcionarios = new();

        [HttpGet("Listar-funcionarios")]
        public IActionResult GetFuncionarios()
        {
            return Ok(funcionarios);
        }

        [HttpPost("cadrastrar-funcionario")]
        public IActionResult CadrastrarFuncionario(Funcionario funcionario)
        {
            funcionarios.Add(funcionario);
            return Ok("Funcionario Cadrastrado!");
        }
    }
}