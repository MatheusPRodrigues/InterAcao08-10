// Tabuada com verificação de entrada

bool repetir = true;
while (repetir)
{
    Console.Write("Digite um número entre 1 e 10: ");
    int numero = int.Parse(Console.ReadLine());

    if (numero > 0 && numero < 11)
    {
        Console.WriteLine($"Tabuada do {numero}");
        for (int i = 0; i <= 10; i++)
        {
            Console.WriteLine($"{numero} x {i} = {numero * i}");
        }
        repetir = false;
    }
    else
    {
        Console.WriteLine("Valor inserido é inválido! Tente novamente!");
    }
}