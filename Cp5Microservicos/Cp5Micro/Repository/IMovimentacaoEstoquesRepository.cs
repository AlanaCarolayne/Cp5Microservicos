using Cp5Micro.Domain;

namespace Cp5Micro.Repository
{
    public interface IMovimentacaoEstoquesRepository
    {
        Task<IEnumerable<MovimentacaoEstoque>> ListAsync();
        Task InsertAsync(MovimentacaoEstoque movimentacao);
    }
}
