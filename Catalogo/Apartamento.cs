using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo
{
    public class Apartamento : Imovel
    {
        public int Id { get; set; }
        public string? Endereco { get; set; }
        public int Andar { get; set; }
        public decimal ValorCondominio { get; set; }
        public bool PossuiElevador { get; set; }
    }
}
