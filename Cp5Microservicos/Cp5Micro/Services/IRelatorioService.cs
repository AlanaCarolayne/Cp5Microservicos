using Cp5Micro.Domain;

namespace Cp5Micro.Services
{
    public interface IRelatorioService
    {
        Task<decimal> CalcularValorTotalEstoqueAsync();
        Task<IEnumerable<Produto>> ListarProdutosVencendoEm7DiasAsync(IEnumerable<Produto> produtos);
        Task<IEnumerable<Produto>> ListarProdutosAbaixoMinimoAsync();
        Task<IEnumerable<Produto>> ListarTodosProdutosAsync();

    }
}
