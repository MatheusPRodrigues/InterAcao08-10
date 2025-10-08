// Somatório de números positivos

double numero, soma = 0;
bool repetir = true;

do
{
    Console.Write("Digite um número: ");
    numero = double.Parse(Console.ReadLine());

    if (numero >= 0)
        soma += numero;
    else
        repetir = false;
}
while (repetir);

Console.WriteLine($"Soma dos números informados: {soma}");
