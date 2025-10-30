using Cp5Micro.Domain;
using Cp5Micro.Repository;

namespace Cp5Micro.Services
{
    public class RelatorioService : IRelatorioService
    {
        private readonly IRelatorioRepository _relRepo;

        public RelatorioService(IRelatorioRepository relRepo)
        {
            _relRepo = relRepo;
        }

        public async Task<decimal> CalcularValorTotalEstoqueAsync()
        {
            var produtos = await _relRepo.ListarTodosProdutosAsync();
            return produtos.Sum(p => (decimal)p.Preco * p.Qtd);
        }

        public async Task<IEnumerable<Produto>> ListarProdutosVencendoEm7DiasAsync(IEnumerable<Produto> produtos)
        {
            if (produtos == null)
                return new List<Produto>();

            DateTime hoje = DateTime.Now;
            DateTime limite = hoje.AddDays(7);

            return produtos
                .Where(p => p.Categoriap == Categoria.Perecivel)
                .Where(p => p.DataCriacao.AddDays(7) <= limite && p.DataCriacao.AddDays(7) > hoje)
                .ToList();
        }

        public async Task<IEnumerable<Produto>> ListarProdutosAbaixoMinimoAsync()
        {
            var produtos = await _relRepo.ListarTodosProdutosAsync();
            int estoqueMinimo = 10;
            return produtos.Where(p => p.Qtd < estoqueMinimo);
        }

        public async Task<IEnumerable<Produto>> ListarTodosProdutosAsync()
        {
            return await _relRepo.ListarTodosProdutosAsync();
        }

    }
}
