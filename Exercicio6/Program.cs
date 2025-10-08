// Contar números pares e ímpares

int qtdNumerosPares = 0;
int qtdNumerosImpares = 0;

for (int i = 0; i < 10;i++)
{
    Console.Write($"Digite o {i + 1}º número: ");
    int numero = int.Parse(Console.ReadLine());

    if (numero % 2 == 0)
        qtdNumerosPares++;
    else
        qtdNumerosImpares++;
}

Console.WriteLine($"Total de números pares: {qtdNumerosPares}");
Console.WriteLine($"Total de números ímpares: {qtdNumerosImpares}");