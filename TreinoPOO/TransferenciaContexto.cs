namespace TreinoPOO
{
    public class TransferenciaContexto
    {
        private ITransferencia estrategia;

        public TransferenciaContexto(ITransferencia estrategiaRecebida)
        {
            estrategia = estrategiaRecebida;
        }

        public bool ExecutarTransferencia(decimal valor, Cliente origem, Cliente destino)
        {
            return estrategia.Transferir(valor, origem, destino);
        }
    }
}

