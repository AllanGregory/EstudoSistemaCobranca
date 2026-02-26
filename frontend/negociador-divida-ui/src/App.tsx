import { useState } from "react";
import Login from "./paginas/Login";
import Dividas from "./paginas/Dividas";

function App() {
  const [logado, setLogado] = useState(!!localStorage.getItem("token"));

  if (!logado) {
    return <Login onLogin={() => setLogado(true)} />;
  }

  return <Dividas />;
}

export default App;