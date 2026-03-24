using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo
{
    internal class Apartamento : Imovel
    {
        public int Andar { get; set; }
        public decimal ValorCondominio { get; set; }
        public bool PossuiElevador { get; set; }
    }
}
