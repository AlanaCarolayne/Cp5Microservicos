using Cp5Micro.Domain;

namespace Cp5Micro.Services
{
    public interface IProdutoService
    {
        Task<IEnumerable<Produto>> ProdutosEstoqueBaixoAsync();
        Task AddProdutoAsync(Produto produto);
    }
}
