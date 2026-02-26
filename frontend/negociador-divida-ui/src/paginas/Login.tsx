import { useState } from "react";
import { login } from "../servicos/servicoAuth";

export default function Login({ onLogin }: { onLogin: () => void }) {
  const [cpf, setCpf] = useState("");
  const [senha, setSenha] = useState("");
  const [erro, setErro] = useState("");

  const entrar = async () => {
    try 
    {
      await login(cpf, senha);
      onLogin();
    } 
    catch 
    {
      setErro("CPF ou senha inválidos");
    }
  };

  return (
    <div>
      <h2>Login</h2>

      <input
        placeholder="CPF"
        value={cpf}
        onChange={(e) => setCpf(e.target.value)}
      />

      <input
        type="password"
        placeholder="Senha"
        value={senha}
        onChange={(e) => setSenha(e.target.value)}
      />

      <button onClick={entrar}>Entrar</button>

      {erro && <p style={{ color: "red" }}>{erro}</p>}
    </div>
  );
}