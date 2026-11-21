using TreinoPOO;

Cliente joao = new Cliente();

joao.Nome = "João";
joao.CPF = "12345678900";

joao.Conta = new ContaBancaria();

joao.Conta.Depositar(1000);
joao.Conta.Sacar(250);

Console.WriteLine($"Cliente: {joao.Nome}");
Console.WriteLine($"Saldo: {joao.Conta.Saldo}");
