using Cp5Micro.Domain;

namespace Cp5Micro.Repository
{
    public class RelatorioRepository : IRelatorioRepository
    {
        private readonly IProdutoRepository _produtoRepo;

        public RelatorioRepository(IProdutoRepository produtoRepo)
        {
            _produtoRepo = produtoRepo;
        }

     
        public async Task<IEnumerable<Produto>> ListarTodosProdutosAsync()
        {
            return await _produtoRepo.ListAsync();
        }
    }
}