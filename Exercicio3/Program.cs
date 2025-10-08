// Contagem regressiva

bool repetir = true;

do
{
    Console.Write("Digite um número inteiro positivo: ");
    int numero = int.Parse(Console.ReadLine());

    if (numero > 0)
    {
        for  (int i = numero; i > -1 ; i--)
        {
            Console.WriteLine(i);
        }
        repetir = false;
    }
    else
        Console.WriteLine("Número inválido! Por favor, tente novamente!");
 
}
while (repetir);