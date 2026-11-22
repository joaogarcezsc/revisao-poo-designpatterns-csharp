using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoPOO
{
    public class Cliente
    {
        public string Nome { get; set; }

        public ContaBancaria Conta { get; set; }

        public void ConsultarSaldo()
        {
            Console.WriteLine($"Saldo: {Conta.Saldo}");
        }

        public void Transferir(decimal valor, Cliente destino, TransferenciaContexto contexto)
        {
            contexto.ExecutarTransferencia(valor, this, destino);
        }
    }
}
