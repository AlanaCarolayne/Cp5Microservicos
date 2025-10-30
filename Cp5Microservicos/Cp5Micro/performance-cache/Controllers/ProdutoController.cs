using Cp5Micro.Domain;
using Cp5Micro.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : ControllerBase
{
    private readonly IProdutoService _produtoService;

    public ProdutoController(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTodos()
    {
        var produtos = await _produtoService.ProdutosEstoqueBaixoAsync();
        return Ok(produtos);
    }

    [HttpPost]
    public async Task<IActionResult> AddProduto([FromBody] Produto produto)
    {
        await _produtoService.AddProdutoAsync(produto);
        return Ok(produto);
    }
}
