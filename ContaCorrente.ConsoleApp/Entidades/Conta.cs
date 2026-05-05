using System;

namespace ContaCorrente.ConsoleApp.Entidades;

public class Conta
{
    public int id;

    public string titular;
    public decimal saldo;
    public decimal limiteDebito;

    public void Sacar(decimal valorSaque)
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

    public void Depositar(decimal valorDeposito)
    {
        saldo += valorDeposito;

        Console.WriteLine($"O depósito de {valorDeposito} foi realizado com sucesso.");
        Console.ReadLine();
    }

    public void Transferir(decimal valorTransferencia, Conta contaDestino)
    {
        decimal limiteSaque = saldo + limiteDebito;

        if (valorTransferencia > limiteSaque)
        {
            Console.WriteLine("Não foi possivel fazer a transferencia. O limite foi ultrapassado");
            Console.ReadLine();
            return;
        }

        this.Sacar(valorTransferencia);
        contaDestino.Depositar(valorTransferencia);

    }

    public void VisualizarSaldo()
    {
        Console.WriteLine($"O saldo da conta é de R${saldo}.");
        Console.ReadLine();
    }

}
