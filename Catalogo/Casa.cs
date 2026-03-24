using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo
{
    public class Casa : Imovel
    {
        public int Id { get; set; }
        public string? Endereco { get; set; }
        public bool TemQuintal { get; set; }
        public double tamanhoTerreno { get; set; }
    }
}
