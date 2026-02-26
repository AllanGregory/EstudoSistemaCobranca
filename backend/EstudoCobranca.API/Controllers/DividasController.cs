using EstudoCobranca.Dominio.Servicos;
using EstudoCobranca.Infraestrutura.Clientes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EstudoCobranca.API.Controllers;

[Authorize]
[ApiController]
[Route("api/dividas")]
public class DividasController : ControllerBase
{
    private readonly DividaApiExternaMock _apiExterna;
    private readonly CalculadoraDeDivida _calculadora;

    public DividasController()
    {
        _apiExterna = new DividaApiExternaMock();
        _calculadora = new CalculadoraDeDivida();
    }

    [HttpGet]
    public async Task<IActionResult> ObterDividas()
    {
        // pega o CPF do usuário logado no token
        var cpf = User.FindFirst(ClaimTypes.Name)?.Value;

        if (cpf == null)
            return Unauthorized();

        // busca dívidas na API externa
        var dividas = await _apiExterna.ObterDividasAsync(cpf);

        // aplica cálculos financeiros
        var resultado = dividas.Select(d =>
        {
            var detalhe = _calculadora.Calcular(d);

            return new
            {
                d.NumeroContrato,
                d.DataVencimento,
                d.ValorOriginal,
                detalhe.Juros,
                detalhe.Multa,
                detalhe.DiasAtraso,
                detalhe.ValorAtualizado
            };
        });

        return Ok(resultado);
    }
}