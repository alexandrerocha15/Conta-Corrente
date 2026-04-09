using System.Linq.Expressions;

namespace ContaCorrente.ConsoleApp;

class ContaCorrente
{
    public int numeroIdentificacao;
    public string titular;
    public decimal saldo;
    public decimal limiteDebito;

    public bool Sacar(decimal valorSaque)
    {
        if (valorSaque > saldo + limiteDebito) return false;
        
        saldo -= valorSaque;
        return true;
    }
    public void Depositar(decimal valorDeposito)
    {
        saldo += valorDeposito;
    }
    public bool TransferirPara(ContaCorrente contaDestino, decimal valorTransferencia)
    {
        
        bool conseguiuSacar = this.Sacar(valorTransferencia); // Sacar da conta 1 (this - quem chamou)
        
        if (!conseguiuSacar) return false;
        
        contaDestino.Depositar(valorTransferencia); // Depositar na conta 2 (conta destino)
        return true;
    }
    public decimal ObterSaldo()
    {
        return saldo;
    }
}