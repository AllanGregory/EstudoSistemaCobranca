namespace EstudoCobranca.API.Models;

public class LoginRequest
{
    public string Cpf { get; set; } = "";
    public string Senha { get; set; } = "";
}