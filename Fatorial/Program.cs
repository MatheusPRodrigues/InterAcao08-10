Console.Write("Digite um número inteiro para calcular o fatorial: ");
int numero = int.Parse(Console.ReadLine());

int resultado = numero;
for (int i = numero - 1; i > 0; i--)
{
    resultado *= i;
}

Console.WriteLine($"{numero}! = {resultado}");