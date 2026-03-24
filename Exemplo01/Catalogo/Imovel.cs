namespace Catalogo
{
    public abstract class Imovel
    {
        public int idImovel { get; set; }
        public string? nome { get; set; }
        public string? descricao{ get; set; }
        public int quartos { get; set; }
        public int banheuris { get; set; }

        public tipoNegocio Negocio { get; set; }
        public decimal precoVenda { get; set; }
        public decimal precoAluguel { get; set; }
    }
}
