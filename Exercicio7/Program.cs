// Sequência de Fibonacci

bool repetir = true;

do
{
    Console.Write("Digite a quantidade de termos para a sequência: ");
    int qtdTermos = int.Parse(Console.ReadLine());

    if (qtdTermos > 0 )
    {
        ulong auxiliar1 = 0, auxiliar2 = 1, numeroAtual = 0;
        for (int i = 0;i < qtdTermos;i++)
        {
            Console.WriteLine($"Posição {i + 1}: {numeroAtual}");
            auxiliar1 = auxiliar2;
            auxiliar2 = numeroAtual;
            numeroAtual = auxiliar1 + auxiliar2;
        }
        repetir = false;
    }
    else
        Console.WriteLine("Número inserido é inválido! Tente novamente!");

} while (repetir);

