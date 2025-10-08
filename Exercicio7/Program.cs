// Sequência de Fibonacci

bool repetir = true;

do
{
    Console.Write("Digite um número inteiro maior que zero: ");
    int numero = int.Parse(Console.ReadLine());

    if (numero > 0 )
    {
        int n1 = 1, n2 = 1, n3 = 0;
        Console.Write($"{n1} ");
        Console.Write($"{n2} ");
        n3 = n1 + n2;
        for (int i = 0;i < numero-2;i++)
        {
            Console.Write($"{n3} ");
            n1 = n2;
            n2 = n3;
            n3 = n1 + n2;
        }
        repetir = false;
    }
    else
        Console.WriteLine("Número inserido é inválido! Tente novamente!");

} while (repetir);
