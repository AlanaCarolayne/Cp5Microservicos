using Cp5Micro.Domain;
using Cp5Micro.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class MovimentacaoController : ControllerBase
{
    private readonly IMovimentacaoEstoquesService _movService;

    public MovimentacaoController(IMovimentacaoEstoquesService movService)
    {
        _movService = movService;
    }

   
    [HttpGet]
    public async Task<IActionResult> GetTodasMovimentacoes()
    {
        var movimentacoes = await _movService.ListarMovimentacoesAsync();
        return Ok(movimentacoes);
    }

  
    [HttpPost]
    public async Task<IActionResult> RegistrarMovimentacao([FromBody] MovimentacaoEstoque movimentacao)
    {
        try
        {
            await _movService.RegistrarMovimentacaoAsync(movimentacao);
            return Ok(movimentacao);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
