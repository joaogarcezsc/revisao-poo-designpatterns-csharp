namespace TreinoPOO
{
    public class TransferenciaPix : ITransferencia
    {
        public bool Transferir(decimal valor, Cliente origem, Cliente destino)
        {
            if (origem.Conta.Sacar(valor))
            {
                destino.Conta.Depositar(valor);
                Console.WriteLine($"{origem.Nome} transferiu R${valor} para {destino.Nome} via pix. Saldo atual de {origem.Nome}: {origem.Conta.Saldo}");
                return true;
            }
            else
            {
                Console.WriteLine("Transferência Cancelada !");
                return false;
            }
        }
    }
}