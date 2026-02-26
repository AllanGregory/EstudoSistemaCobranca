namespace EstudoCobranca.Dominio.Modelos;

public class DetalheDivida
{
    public int DiasAtraso { get; set; }
    public decimal Multa { get; set; }
    public decimal Juros { get; set; }
    public decimal ValorAtualizado { get; set; }
}