// Números pares de 1 a N

Console.Write("Digite um número inteiro: ");
int numero = int.Parse(Console.ReadLine());

for (int i = 1;i <= numero; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine($"{i} é par");
    }
}