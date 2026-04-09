namespace ContaCorrente.ConsoleApp;

using System.Security.Cryptography;

class TelaPrincipal
{
    public string? ApresentarOpcoesMenu(ContaCorrente contaAcessada)
    {
        //Console.Clear();
        Console.WriteLine("---------------------------------");
        Console.WriteLine($"Conta Corrente #{contaAcessada.numeroIdentificacao} de {contaAcessada.titular}");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("1 - Saque");
        Console.WriteLine("2 - Depósito");
        Console.WriteLine("3 - Transferencia");
        Console.WriteLine("4 - Consulta de Saldo");
        Console.WriteLine("S - Sair");
        string? opcaoMenu = Console.ReadLine()?.ToUpper();

        return opcaoMenu;
    }

    public void ApresentarOpcaoSaque(ContaCorrente contaAcessada)
    {
        Console.WriteLine("--------------------------------------");
        Console.Write("Digite o valor que deseja sacar (R$): ");
        decimal valorSaque = Convert.ToDecimal(Console.ReadLine());
        bool conseguiuSacar = contaAcessada.Sacar(valorSaque);

        if (!conseguiuSacar)
        {
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("O valor do limite de débito ja foi ultrapassado!");
            Console.WriteLine("Digite ENTER para continuar...");
            Console.Write(">");
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("O valor foi sacado com sucesso!");
            Console.WriteLine("Digite ENTER para continuar...");
            Console.Write(">");
            Console.ReadLine();
        }
    }
    public void ApresentarOperacaoDeposito(ContaCorrente contaAcessada)
    {
        Console.WriteLine("--------------------------------------");
        Console.Write("Digite o valor que deseja depositar (R$): ");
        decimal valorDeposito = Convert.ToDecimal(Console.ReadLine());

        contaAcessada.Depositar(valorDeposito);

        Console.WriteLine("--------------------------------------");
        Console.WriteLine("O valor foi depositado com sucesso!");
        Console.WriteLine("Digite ENTER para continuar...");
        Console.Write(">");
        Console.ReadLine();
    }
    public void ApresentarOpcaoTransferencia(ContaCorrente contaAcessada, ContaCorrente contaDestino)
    {
        Console.WriteLine("--------------------------------------");
        Console.Write("Digite o valor que deseja transferir(R$): ");
        decimal valorTransferencia = Convert.ToDecimal(Console.ReadLine());

        bool conseguiuTransferir = contaAcessada.TransferirPara(contaDestino, valorTransferencia);

        if (!conseguiuTransferir)
        {
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Não foi possível transferir o valor de R$ {valorTransferencia}");
        }
        else
        {
            Console.WriteLine($"O valor de {valorTransferencia} foi transferido com sucesso!");
        }

        Console.WriteLine("Digite ENTER para continuar...");
        Console.Write(">");
        Console.ReadLine();
    }
    public void ApresentarOpcaoObterSaldo(ContaCorrente contaAcessada)
    {
        decimal saldo = contaAcessada.ObterSaldo();

        Console.WriteLine("--------------------------------------");
        Console.WriteLine("O valor do saldo da conta é de (R$): " + saldo);
        Console.WriteLine("Digite ENTER para continuar...");
        Console.Write(">");
        Console.ReadLine();
    }
}
class Program
{
    static void Main(string[] args)
    {
        // Conta Corrente 1
        ContaCorrente contaUm = new ContaCorrente();
        contaUm.numeroIdentificacao = 1;
        contaUm.titular = "Alexandre";
        contaUm.saldo = 1200;

        // Conta Corrente2
        ContaCorrente contaDois = new ContaCorrente();
        contaDois.numeroIdentificacao = 2;
        contaDois.titular = "Max";
        contaDois.saldo = 12000;

        TelaPrincipal tela = new TelaPrincipal();
        ContaCorrente contaAcessada = contaUm;

        while (true)
        {
            string? opcaoMenu = tela.ApresentarOpcoesMenu(contaAcessada);

            if (opcaoMenu == "S") return;
            if (opcaoMenu == "1")
                tela.ApresentarOpcaoSaque(contaAcessada);
            else if (opcaoMenu == "2")
                tela.ApresentarOperacaoDeposito(contaAcessada);
            else if (opcaoMenu == "3")
                tela.ApresentarOpcaoTransferencia(contaAcessada, contaDestino: contaDois);
            else if (opcaoMenu == "4")
                tela.ApresentarOpcaoObterSaldo(contaAcessada);
        }
    }
}