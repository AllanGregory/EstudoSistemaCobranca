import axios from "axios";

const API = "http://localhost:5145/api";

export async function login(cpf: string, senha: string) {
  const response = await axios.post(`${API}/auth/login`, {
    cpf,
    senha,
  });

  localStorage.setItem("token", response.data.token);
}