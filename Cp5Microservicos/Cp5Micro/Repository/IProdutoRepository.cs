using Cp5Micro.Domain;

namespace Cp5Micro.Repository
{
    public interface IProdutoRepository
    {
        Task<IEnumerable<Produto>> ListAsync();
        Task<Produto?> GetSkuAsync(string sku);
        Task InsertAsync(Produto produto);
        Task UpdateQtdAsync(string sku, int qtd);
    }
}
