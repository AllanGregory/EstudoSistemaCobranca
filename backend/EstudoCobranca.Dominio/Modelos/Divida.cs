namespace EstudoCobranca.Dominio.Modelos;

public class Divida
{
    public string NumeroContrato { get; set; } = "";
    public decimal ValorOriginal { get; set; }
    public DateTime DataVencimento { get; set; }
}