using Cp5Micro.Domain;
using Cp5Micro.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class RelatorioController : ControllerBase
{
    private readonly IRelatorioService _relatorioService;

    public RelatorioController(IRelatorioService relatorioService)
    {
        _relatorioService = relatorioService;
    }

 
    [HttpGet("valor-total")]
    public async Task<IActionResult> ValorTotalEstoque()
    {
        var valorTotal = await _relatorioService.CalcularValorTotalEstoqueAsync();
        return Ok(new { ValorTotalEstoque = valorTotal });
    }

    [HttpGet("estoque-baixo")]
    public async Task<IActionResult> ProdutosAbaixoEstoqueMinimo()
    {
        var produtos = await _relatorioService.ListarProdutosAbaixoMinimoAsync();
        return Ok(produtos);
    }


    [HttpGet("produtos-7-dias")]
    public async Task<IActionResult> ProdutosVencendoEm7Dias()
    {
        var hoje = DateTime.Now;
        var todosProdutos = await _relatorioService.ListarTodosProdutosAsync(); 
        var limite = hoje.AddDays(7);

        var produtosVencendo = todosProdutos
            .Where(p => p.Categoriap == Categoria.Perecivel)
            .Where(p => p.DataCriacao.AddDays(7) <= limite && p.DataCriacao.AddDays(7) > hoje)
            .ToList();

        return Ok(produtosVencendo);
    }
}
