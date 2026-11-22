using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoPOO
{
    public class PagamentoCartao : IPagamento
    {
        public void Pagar(decimal valor)
        {
            Console.WriteLine($"Pagamento de R${valor} realizado via cartão.");
        }
    }
}