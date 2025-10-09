// -- Corrigido --

Console.Write("Digite um número inteiro para calcular o fatorial: ");
int numero = int.Parse(Console.ReadLine());

long resultado = 1;
for (int i = numero; i > 0; i--)
{
    resultado *= i;
}

Console.WriteLine($"{numero}! = {resultado}");