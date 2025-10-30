using Cp5Micro.Domain;
using Dapper;
using MySqlConnector;

namespace Cp5Micro.Repository
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly IConfiguration _config;
        public ProdutoRepository(IConfiguration config) => _config = config;


        private MySqlConnection Conexao() => new(_config.GetConnectionString("DefaultConnection"));


        public async Task<IEnumerable<Produto>> ListAsync()
        {
            using var connection = Conexao();
            return await connection.QueryAsync<Produto>("SELECT * FROM Produtos");
        }

        public async Task<Produto?> GetSkuAsync(string sku)
        {
            using var connection = Conexao();
            return await connection.QueryFirstOrDefaultAsync<Produto>(
                "SELECT * FROM Produtos WHERE sku = @sku", new { sku });
        }

        public async Task InsertAsync(Produto produto)
        {
            using var connection = Conexao();
            var sql = @"INSERT INTO Produtos 
                            (nome, categoria, preco, qtd, dataCriacao)
                            VALUES (@Nome, @Categoriap, @Preco, @Qtd, @DataCriacao)";
            await connection.ExecuteAsync(sql, produto);
        }

        public async Task UpdateQtdAsync(string sku, int qtd)
        {
            using var connection = Conexao();
            await connection.ExecuteAsync(
                "UPDATE Produtos SET qtd = @qtd WHERE sku = @sku",
                new { qtd, sku });
        }
    }
}
