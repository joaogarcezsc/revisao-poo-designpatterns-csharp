using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoPOO
{
    public interface ITransferencia
    {
        bool Transferir(decimal valor, Cliente origem, Cliente destino);
    }
}