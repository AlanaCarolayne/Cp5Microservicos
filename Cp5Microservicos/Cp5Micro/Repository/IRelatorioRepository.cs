using Cp5Micro.Domain;

namespace Cp5Micro.Repository
{
    public interface IRelatorioRepository
    {
        Task<IEnumerable<Produto>> ListarTodosProdutosAsync();
    }
}
