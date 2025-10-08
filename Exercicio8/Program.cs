Random geradorAleatorio = new Random();
int numeroAleatorio = geradorAleatorio.Next(1, 50);
int numero;

do
{
    Console.Write("Digite um número inteiro: ");
    numero = int.Parse(Console.ReadLine());

    if (numero > numeroAleatorio)
        Console.WriteLine("Número informado é maior que o número aleatório");
    else
        Console.WriteLine("Número informado é menor que o número aleatório");
}
while (numero != numeroAleatorio);

Console.Clear();    
Console.WriteLine($"Parabéns você acertou! Número secreto {numero}");