using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoPOO
{
    public class ContaBancaria
    {
        private decimal saldo;

        public decimal Saldo
        {
            get { return saldo; }
        }

        public void Depositar(decimal valor)
        {
            if (valor > 0)
            {
                saldo += valor;
            }
        }

        public bool Sacar(decimal valor)
        {
            if( valor > 0 && valor <= saldo)
            {
                saldo -= valor;
                return true;
            }
            else if(valor <= 0)
            {
                Console.WriteLine("Por favor insira um valor válido !");
                return false;
            }
            else
            {
                Console.WriteLine("Saldo Insuficiente !");
                return false;
            }
        }
    }
}
