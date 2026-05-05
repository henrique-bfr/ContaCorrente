int id = 1;
decimal saldo = 1200;
decimal limiteDebito = 800;

while (true)
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine($"Conta Corrente");
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine("1 - Saque");
    Console.WriteLine("2 - Depósito");
    Console.WriteLine("3 - Consulta de Saldo");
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

        decimal limiteSaque = saldo + limiteDebito;

        if (valorSaque > limiteSaque)
        {
            Console.WriteLine("Não foi possivel fazer o saque. O limite foi ultrapassado");
            continue;
        }

        saldo -= valorSaque;
        Console.WriteLine($"Saque no valor de {valorSaque} foi realizado com sucesso.");
        Console.ReadLine();

    }
    else if (opcaoMenu == "2")
    {
        Console.WriteLine("Digite o valor do depósito: R$");
        decimal valorDeposito = Convert.ToDecimal(Console.ReadLine());

        saldo += valorDeposito;

        Console.WriteLine($"O depósito de {valorDeposito} foi realizado com sucesso.");
        Console.ReadLine();
    }
    else if (opcaoMenu == "3")
    {
        Console.WriteLine($"O saldo da conta é de R${saldo}.");
        Console.ReadLine();
    }
}