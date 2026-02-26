using EstudoCobranca.Dominio.Modelos;

namespace EstudoCobranca.Dominio.Servicos;

public class CalculadoraDeDivida
{
    public DetalheDivida Calcular(Divida divida)
    {
        var diasAtraso = Math.Max(0, (DateTime.Today - divida.DataVencimento).Days);

        var multa = diasAtraso > 0 ? divida.ValorOriginal * 0.02m : 0;
        var juros = divida.ValorOriginal * 0.001m * diasAtraso;

        return new DetalheDivida
        {
            DiasAtraso = diasAtraso,
            Multa = multa,
            Juros = juros,
            ValorAtualizado = divida.ValorOriginal + multa + juros
        };
    }
}