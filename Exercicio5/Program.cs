// Menu interativo (Switch + Loop)

double numero1, numero2;
bool repetir = true;

while (repetir)
{
    Console.WriteLine("1 - Soma");
    Console.WriteLine("2 - Subtração");
    Console.WriteLine("3 - Multiplicação");
    Console.WriteLine("4 - Sair");
    Console.Write("=> ");
    string opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            Console.Write("Digite um número: ");
            numero1 = double.Parse(Console.ReadLine());
            
            Console.Write("Digite outro número: ");
            numero2 = double.Parse(Console.ReadLine());

            Console.WriteLine($"{numero1} + {numero2} = {numero1 + numero2}");
            break;
        case "2":
            Console.Write("Digite um número: ");
            numero1 = double.Parse(Console.ReadLine());

            Console.Write("Digite outro número: ");
            numero2 = double.Parse(Console.ReadLine());

            Console.WriteLine($"{numero1} - {numero2} = {numero1 - numero2}");
            break;
        case "3":
            Console.Write("Digite um número: ");
            numero1 = double.Parse(Console.ReadLine());

            Console.Write("Digite outro número: ");
            numero2 = double.Parse(Console.ReadLine());

            Console.WriteLine($"{numero1} x {numero2} = {numero1 * numero2}");
            break;
        case "4":
            Console.WriteLine("Programa finalizado!");
            repetir = false;
            break;
        default:
            Console.WriteLine("Opção inválida! Tente novamente!");
            break;
    }
    Console.WriteLine("Pressioner ENTER para continuar");
    Console.ReadLine();
    Console.Clear();
}