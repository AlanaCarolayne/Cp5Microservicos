namespace Cp5Micro.Domain
{

    public enum Categoria
    {
        Perecivel,
        NaoPerecivel,
    }
    public class Produto
    {
        
        public string codigoSKU { get; set; }
        public string Nome { get; set; }
        public Categoria Categoriap { get; set; }
        public int Preco{ get; set; }
        public int Qtd { get; set; }
        public DateTime DataCriacao { get; set; }
        
    }
}
