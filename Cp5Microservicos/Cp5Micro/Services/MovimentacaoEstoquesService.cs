using Cp5Micro.Domain;
using Cp5Micro.Repository;

namespace Cp5Micro.Services
{
    public class MovimentacaoEstoquesService : IMovimentacaoEstoquesService
    {
        private readonly IMovimentacaoEstoquesRepository _movRepo;
        private readonly IProdutoRepository _prodRepo;

        public MovimentacaoEstoquesService(IMovimentacaoEstoquesRepository movRepo, IProdutoRepository prodRepo)
        {
            _movRepo = movRepo;
            _prodRepo = prodRepo;
        }

        public async Task RegistrarMovimentacaoAsync(MovimentacaoEstoque movimentacao)
        {
            if (movimentacao.Quantidade <= 0)
                throw new Exception("A quantidade deve ser maior que zero.");

            var produto = await _prodRepo.GetSkuAsync(movimentacao.ProdutoSKU);
            if (produto == null)
                throw new Exception("Produto não encontrado.");

        

            if (movimentacao.Tipo == TipoMovimentacao.ENTRADA)
                produto.Qtd += movimentacao.Quantidade;
            else if (movimentacao.Tipo == TipoMovimentacao.SAIDA)
            {
                if (produto.Qtd < movimentacao.Quantidade)
                    throw new Exception("Estoque insuficiente para realizar a saída.");
                produto.Qtd -= movimentacao.Quantidade;
            }

            movimentacao.DataMovimentacao = DateTime.Now;
            await _movRepo.InsertAsync(movimentacao);  

            await _prodRepo.UpdateQtdAsync(movimentacao.ProdutoSKU, produto.Qtd);
        }

        public async Task<IEnumerable<MovimentacaoEstoque>> ListarMovimentacoesAsync()
        {
            return await _movRepo.ListAsync();  
        }
    }
}
