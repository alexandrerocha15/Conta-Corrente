namespace ContaCorrente.ConsoleApp;

using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        // Conta Corrente
        int numeroIdentificacao = RandomNumberGenerator.GetInt32(1, 101);
        string titular = "Alexandre";
        decimal saldo = 1000;
        decimal limiteDebito = 1200;

        while (true)
        {
            // Console.Clear();
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Conta Corrente de " + titular);
            Console.WriteLine("---------------------------------");
            Console.WriteLine("1 - Saque");
            Console.WriteLine("2 - Depósito");
            Console.WriteLine("3 - Consulta de Saldo");
            Console.WriteLine("S - Sair");
            string? opcaoMenu = Console.ReadLine()?.ToUpper();

            if (opcaoMenu == "S") return;

            if (opcaoMenu == "1")
            {
                Console.Write("Digite o valor que deseja sacar (R$): ");
                decimal valorSaque = Convert.ToDecimal(Console.ReadLine());

                if (saldo <= -limiteDebito)
                {
                    Console.WriteLine("O valor do limite de débito ja foi ultrapassado!");
                    Console.ReadLine();
                    return;
                }
                else
                {
                    saldo -= valorSaque;

                    Console.WriteLine("O valor foi sacado com sucesso!");
                    Console.ReadLine();
                }


            }
            else if (opcaoMenu == "2")
            {
                Console.Write("Digite o valor que deseja depositar (R$): ");
                decimal valorDeposito = Convert.ToDecimal(Console.ReadLine());

                saldo += valorDeposito;
            }
            else if (opcaoMenu == "3")
            {
                Console.Write("O valor do saldo da conta é de (R$):" + saldo);
                Console.ReadLine();

            }
        }



    }
}