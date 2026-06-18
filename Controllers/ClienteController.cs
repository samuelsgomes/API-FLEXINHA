using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Secund_atvd.models;

namespace Secund_atvd.Controllers
{
    public class ClienteController : ControllerBase
    {
        private static List<Cliente> clientes = new List<Cliente>
        {
            new Cliente {Id = 1, Nome = "Thiago Flexa"},
            new Cliente {Id = 2, Nome = "Matheus Mello"},
            new Cliente {Id = 3, Nome = "Eduardo"},
            new Cliente {Id = 4, Nome = "Luiz Gustavo"},
            new Cliente {Id = 5, Nome = "Arthur Trisch"},
            new Cliente {Id = 6, Nome = "Ester"},
            new Cliente {Id = 7, Nome = "Joana"},
            new Cliente {Id = 8, Nome = "Isabela Sgarabotto"},
            new Cliente {Id = 9, Nome = "Lucas"},
            new Cliente {Id = 10, Nome = "Bryan Orlandin"}
        };

        [HttpGet("lista-clientes")]
        public IActionResult Get()
        {
            return Ok(clientes);
        }

        [HttpPost]
        public IActionResult CadastrarCliente(Cliente cliente)
        {
            clientes.Add(cliente);
            return Ok(cliente);
        }
    }
}