namespace ContaCorrente.ConsoleApp;
using System.Security.Cryptography;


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

         tela = new TelaPrincipal();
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
                tela.ApresentarOperacaoObterSaldo(contaAcessada);
        }
    }
}