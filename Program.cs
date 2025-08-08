using System;
using System.Threading;

bool continuarExecutando = true;
while (continuarExecutando)
{
    MostrarMenu();


    Console.Write("\nEscolha uma opção: ");
    string opcaoEscolhida = Console.ReadLine()!;

    if (int.TryParse(opcaoEscolhida, out int numeroEscolhido))
    {
        switch (numeroEscolhido)
        {
            case 1:
                ExecutarOperacao("SOMA", '+');
                break;
            case 2:
                ExecutarOperacao("SUBTRAÇÃO", '-');
                break;
            case 3:
                ExecutarOperacao("MULTIPLICAÇÃO", '*');
                break;
            case 4:
                ExecutarOperacao("DIVISÃO", '/');
                break;
            case 5:
                continuarExecutando = false;
                Console.WriteLine("Saindo da calculadora...\nAté breve!");
                break;
            default:
                Console.WriteLine("Opção inválida! Tente novamente.");
                Thread.Sleep(1500);
                break;
        }
    }
    else
    {
        Console.WriteLine("Entrada inválida! Por favor, digite um número.");
        Thread.Sleep(1500);
    }
}


void MostrarMenu()
{
    Console.Clear();
    Console.WriteLine("==================");
    Console.WriteLine("   CALCULADORA");
    Console.WriteLine("==================");
    Console.WriteLine("\n1. Somar");
    Console.WriteLine("2. Subtrair");
    Console.WriteLine("3. Multiplicar");
    Console.WriteLine("4. Dividir");
    Console.WriteLine("5. Sair");
}

void ExecutarOperacao(string titulo, char operador)
{
    Console.Clear();
    Console.WriteLine($"--- {titulo} ---");

    Console.Write("Informe o primeiro valor: ");

    if (!int.TryParse(Console.ReadLine(), out int valorA))
    {
        Console.WriteLine("Valor inválido. Retornando ao menu.");
        Thread.Sleep(2000);
        return;
    }

    Console.Write("Informe o segundo valor: ");
    if (!int.TryParse(Console.ReadLine(), out int valorB))
    {
        Console.WriteLine("Valor inválido. Retornando ao menu.");
        Thread.Sleep(2000);
        return;
    }

    double resultado = 0; 
    
    switch (operador)
    {
        case '+':
            resultado = valorA + valorB;
            break;
        case '-':
            resultado = valorA - valorB;
            break;
        case '*':
            resultado = valorA * valorB;
            break;
        case '/':
            if (valorB == 0)
            {
                Console.WriteLine("\nErro: Não é possível dividir por zero!");
                Thread.Sleep(2500);
                return;
            }
            resultado = (double)valorA / valorB;
            break;
    }

    Console.WriteLine($"\nO resultado de {valorA} {operador} {valorB} é: {resultado}");
    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
    Console.ReadKey();
}