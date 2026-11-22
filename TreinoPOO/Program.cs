using TreinoPOO;

Cliente joao = new Cliente();
Cliente carlos = new Cliente();

joao.Conta = new ContaBancaria();
carlos.Conta = new ContaBancaria();

joao.Nome = "João";
carlos.Nome = "Carlos";

joao.Conta.Depositar(100);
carlos.Conta.Depositar(100);

TransferenciaContexto contextoPix = new TransferenciaContexto(new TransferenciaPix());

joao.Transferir(50, carlos, contextoPix);

Console.ReadKey();