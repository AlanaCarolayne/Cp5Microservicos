using Cp5Micro.Domain;

namespace Cp5Micro.Services
{
    public interface IMovimentacaoEstoquesService
    {
        Task RegistrarMovimentacaoAsync(MovimentacaoEstoque movimentacao);
        Task<IEnumerable<MovimentacaoEstoque>> ListarMovimentacoesAsync();
    }
}
