import { useEffect, useState } from "react";
import api from "../servicos/api";

interface Divida {
  contractNumber: string;
  dueDate: string;
  originalAmount: number;
  interest: number;
  penalty: number;
  daysLate: number;
  updatedAmount: number;
}

export default function Dividas() {
  const [dividas, setDividas] = useState<Divida[]>([]);

  useEffect(() => {
    async function carregar() {
      const response = await api.get("/dividas");
      setDividas(response.data);
    }

    carregar();
  }, []);

  return (
    <div>
      <h2>Minhas Dívidas</h2>

      {dividas.map((d) => (
        <div key={d.contractNumber} style={{ border: "1px solid #ccc", margin: 10, padding: 10 }}>
          <strong>Contrato:</strong> {d.contractNumber} <br />
          <strong>Vencimento:</strong> {new Date(d.dueDate).toLocaleDateString()} <br />
          <strong>Valor Original:</strong> R$ {d.originalAmount} <br />
          <strong>Juros:</strong> R$ {d.interest} <br />
          <strong>Multa:</strong> R$ {d.penalty} <br />
          <strong>Dias em atraso:</strong> {d.daysLate} <br />
          <strong>Total:</strong> R$ {d.updatedAmount}
        </div>
      ))}
    </div>
  );
}