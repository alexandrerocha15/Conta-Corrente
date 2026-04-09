## Conta Corrente

![](.docs/ContaCorrente.gif)

O projeto Conta Corrente é uma aplicação de console desenvolvida em C# que simula operações bancárias básicas.
O sistema permite gerenciar uma conta, realizando operações como saque, depósito e consulta de saldo, com validações de regras financeiras.


## ⚙️ Funcionalidades

- **Cadastro de conta**: Permite definir número da conta, titular, saldo inicial e limite de débito.
- **Depósito**: Adiciona valores ao saldo da conta.
- **Saque com validação**: Permite sacar valores respeitando o limite de débito.
- **Consulta de saldo**: Exibe o saldo atual da conta.
- **Controle de limite**: Impede operações que ultrapassem o limite permitido.
- **Interface em console**: Navegação simples através de menus interativos.

## 🧩 Regras de Negócio

- O saldo pode ficar negativo até o limite de débito definido.
- Não é permitido sacar valores que ultrapassem esse limite.
- Os valores informados devem ser válidos (não negativos e numéricos).
- As operações refletem imediatamente no saldo da conta.

## ▶️ Como utilizar o programa

1. Clone o repositório ou baixe o código em `.zip`.
2. Abra o terminal e navegue até a pasta raiz do projeto.
3. Execute o comando abaixo para restaurar as dependências:

    ```
    dotnet restore
    ```

4. Depois, execute o projeto com:

    ```
    dotnet run --project ContaCorrente.ConsoleApp
    ```

5. Após iniciar o programa:
   - Escolha a operação desejada no menu
   - Informe os dados solicitados
   - Acompanhe o resultado diretamente no console


## 📌 Requisitos

- .NET SDK 10.0
