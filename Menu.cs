using sistema_bancario.Models;

ContaCorrente contaCorrente = new ContaCorrente("Luccas", 1000);
ContaPoupanca contaPoupanca = new ContaPoupanca("Luccas", 1000);
bool menu = true;
DateTime dataAtual = DateTime.Now;
int dif = 0;


while (menu)
{
    Console.WriteLine("C - Conta Corrente\nP - Conta Poupança\nS - Sair");
    string op = Console.ReadLine()!.ToUpper();
    Console.WriteLine("");

    switch (op)
    {
        case "C":
            contaCorrente.Informacoes();
            Console.WriteLine("Conta Corrente\nS - Saque\nD - Depósito\n");
            string opC = Console.ReadLine()!.ToUpper();

            switch (opC)
            {
                case "S":
                    Console.Write("Valor a ser Sacado: R$ ");
                    decimal valorSaque = decimal.Parse(Console.ReadLine()!);
                    contaCorrente.Sacar(valorSaque);
                    Console.WriteLine("");
                    break;

                case "D":
                    Console.Write("Valor a ser Depositado: R$ ");
                    decimal valorDeposito = decimal.Parse(Console.ReadLine()!);
                    contaCorrente.Depositar(valorDeposito);
                    Console.WriteLine("");
                    break;

                default:
                    Console.WriteLine("Opção inválida");
                    Console.WriteLine("");
                    break;
            }

            break;

        case "P":
            contaPoupanca.Informacoes();
            Console.WriteLine("Conta Poupança\nS - Saque\nD - Depósito");
            string opP = Console.ReadLine()!.ToUpper()!;

            switch (opP)
            {
                case "S":
                    Console.Write("Valor a ser Sacado: R$ ");
                    decimal valorSaque = decimal.Parse(Console.ReadLine()!);
                    contaPoupanca.Sacar(valorSaque);
                    Console.WriteLine("");
                    break;

                case "D":
                    Console.Write("Valor a ser Depositado: R$ ");
                    decimal valorDeposito = decimal.Parse(Console.ReadLine()!);
                    contaPoupanca.Depositar(valorDeposito);
                    Console.WriteLine("");
                    break;

                default:
                    Console.WriteLine("Opção inválida");
                    Console.WriteLine("");
                    break;
            }

            break;

        case "S":
            menu = false;
            break;

        default:
            Console.WriteLine("Opção inválida");
            Console.WriteLine("");
            break;
    }

    dif = (DateTime.Now - dataAtual).Seconds;
    dataAtual = DateTime.Now;

    contaPoupanca.Depositar(contaPoupanca.Saldo * dif * (decimal)0.001);
}