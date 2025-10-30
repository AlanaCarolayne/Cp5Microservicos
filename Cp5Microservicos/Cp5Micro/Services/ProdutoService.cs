using Cp5Micro.Domain;
using Cp5Micro.Repository;

namespace Cp5Micro.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repo;

        public ProdutoService(IProdutoRepository repo)
        {
            _repo = repo;
        }

        public async Task AddProdutoAsync(Produto produto)
        {
            if (string.IsNullOrWhiteSpace(produto.Nome))
                throw new Exception("O nome do produto é obrigatório.");

            if (produto.Preco <= 0)
                throw new Exception("O preço deve ser maior que zero.");

            if (produto.Qtd < 0)
                throw new Exception("A quantidade não pode ser negativa.");

           
            if (produto.Categoriap == Categoria.Perecivel && produto.Qtd == 0)
                throw new Exception("Produtos perecíveis devem ter quantidade maior que zero.");

            produto.DataCriacao = DateTime.Now;

            await _repo.InsertAsync(produto);
        }

         public async Task<IEnumerable<Produto>> ProdutosEstoqueBaixoAsync()
        {
            var produtos = await _repo.ListAsync();

            int estoqueMinimo = 10; 
            return produtos.Where(p => p.Qtd < estoqueMinimo);
        }
    }
}
