using System;

namespace ContaCorrente.ConsoleApp.Entidades;

public static class Conta
{
    public static int id = 1;
    public static decimal saldo = 1200;
    public static decimal limiteDebito = 800;

    public static void Sacar()
    {
        decimal limiteSaque = saldo + limiteDebito;

        if (valorSaque > limiteSaque)
        {
            Console.WriteLine("Não foi possivel fazer o saque. O limite foi ultrapassado");
            Console.ReadLine();
            return;
        }

        saldo -= valorSaque;
        Console.WriteLine($"Saque no valor de {valorSaque} foi realizado com sucesso.");
        Console.ReadLine();

    }

    public static void Depositar(valorDeposito)
    {
        saldo += valorDeposito;

        Console.WriteLine($"O depósito de {valorDeposito} foi realizado com sucesso.");
        Console.ReadLine();
    }

    public static void VisualizarSaldo()
    {
        Console.WriteLine($"O saldo da conta é de R${saldo}.");
        Console.ReadLine();
    }

}
