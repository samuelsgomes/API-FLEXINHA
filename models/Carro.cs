using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Secund_atvd.models
{
    public class Carro
    {
        public int Id { get; set; }

        public string Nome { get; set; } = "";

        public string Modelo { get; set; } = "";

        public int Ano { get; set; }
    }
}