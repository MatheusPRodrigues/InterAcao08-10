Random geradorAleatorio = new Random();
int numeroAleatorio = geradorAleatorio.Next(1, 51);
int numero;

do
{
    Console.Write("Tente advinhar o número aleátorio: ");
    numero = int.Parse(Console.ReadLine());

    if (numero > numeroAleatorio)
        Console.WriteLine("Número informado é maior que o número aleatório");
    else if (numero < numeroAleatorio)
        Console.WriteLine("Número informado é menor que o número aleatório");
}
while (numero != numeroAleatorio);

Console.Clear();    
Console.WriteLine($"Parabéns você acertou! Número sorteado é: {numero}");