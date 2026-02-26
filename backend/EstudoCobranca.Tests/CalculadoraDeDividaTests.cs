using EstudoCobranca.Dominio.Modelos;
using EstudoCobranca.Dominio.Servicos;

namespace EstudoCobranca.Tests;

public class CalculadoraDeDividaTests
{
    private readonly CalculadoraDeDivida _calc = new();

    [Fact]
    public void DeveCalcularEncargosQuandoAtrasado()
    {
        var divida = new Divida
        {
            DataVencimento = DateTime.Today.AddDays(-10),
            ValorOriginal = 1000
        };

        var result = _calc.Calcular(divida);

        Assert.True(result.Multa > 0);
        Assert.True(result.Juros > 0);
    }
}
