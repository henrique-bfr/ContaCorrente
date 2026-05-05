
using ContaCorrente.ConsoleApp.Entidades;

Conta contaHenrique = new Conta();
contaHenrique.id = 1;
contaHenrique.titular = "Henrique";
contaHenrique.saldo = 1000;
contaHenrique.limiteDebito = 800;

Conta contaThuani = new Conta();
contaThuani.id = 2;
contaThuani.titular = "Thuani";
contaThuani.saldo = 5000;
contaThuani.limiteDebito = 4000;

while (true)
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine($"Conta Corrente");
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine("1 - Saque");
    Console.WriteLine("2 - Depósito");
    Console.WriteLine("3 - Transferencia");
    Console.WriteLine("4 - Consulta de Saldo");
    Console.WriteLine("S - Sair");
    Console.WriteLine("---------------------------------------------");
    Console.Write("> ");
    string? opcaoMenu = Console.ReadLine();

    if (opcaoMenu?.ToUpper() == "S")
        break;

    if (opcaoMenu == "1")
    {
        Console.WriteLine("Digite o valor do saque: R$");
        decimal valorSaque = Convert.ToDecimal(Console.ReadLine());

        contaHenrique.Sacar(valorSaque);
    }
    else if (opcaoMenu == "2")
    {
        Console.WriteLine("Digite o valor do depósito: R$");
        decimal valorDeposito = Convert.ToDecimal(Console.ReadLine());

        contaHenrique.Depositar(valorDeposito);
    }
    else if (opcaoMenu == "3")
    {
        Console.WriteLine("Digite o valor que deseja tranferir: R$");
        decimal valorTransferencia = Convert.ToDecimal(Console.ReadLine());

        contaHenrique.Transferir(valorTransferencia, contaThuani);
    }
    else if (opcaoMenu == "4")
    {
        contaHenrique.VisualizarSaldo();
    }
}