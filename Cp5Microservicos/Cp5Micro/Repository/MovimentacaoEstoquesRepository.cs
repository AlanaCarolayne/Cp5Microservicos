using System.Data;
using Dapper;
using MySqlConnector;
using Cp5Micro.Domain;

namespace Cp5Micro.Repository
{
    public class MovimentacaoEstoquesRepository : IMovimentacaoEstoquesRepository
    {
        private readonly IConfiguration _config;
        public MovimentacaoEstoquesRepository(IConfiguration config) => _config = config;

        private IDbConnection Conexao() => new MySqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<IEnumerable<MovimentacaoEstoque>> ListAsync()
        {
            using var connection = Conexao();
            return await connection.QueryAsync<MovimentacaoEstoque>("SELECT * FROM MovimentacaoEstoque");
        }

        public async Task InsertAsync(MovimentacaoEstoque movimentacao)
        {
            using var connection = Conexao();
            var sql = @"INSERT INTO MovimentacaoEstoque
                        (Tipo, Quantidade, DataMovimentacao, Lote, DataValidade, ProdutoSKU)
                        VALUES (@Tipo, @Quantidade, @DataMovimentacao, @Lote, @DataValidade, @ProdutoSKU)";
            await connection.ExecuteAsync(sql, movimentacao);
        }
    }
}
