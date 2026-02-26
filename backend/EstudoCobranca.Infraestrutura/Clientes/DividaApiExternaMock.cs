using EstudoCobranca.Dominio.Modelos;

namespace EstudoCobranca.Infraestrutura.Clientes;

public class DividaApiExternaMock
{
    public async Task<List<Divida>> ObterDividasAsync(string cpf)
    {
        // simula tempo de resposta de API externa
        await Task.Delay(500);

        return new List<Divida>
        {
            new Divida
            {
                NumeroContrato = "CTR-1001",
                DataVencimento = DateTime.Today.AddDays(-15),
                ValorOriginal = 1200m
            },
            new Divida
            {
                NumeroContrato = "CTR-1002",
                DataVencimento = DateTime.Today.AddDays(-5),
                ValorOriginal = 450m
            }
        };
    }
}