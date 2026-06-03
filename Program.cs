Console.WriteLine("=== CALCULADORA BÁSICA ===");

Console.Write("Ingrese el primer número: ");
double num1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Ingrese el segundo número: ");
double num2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("\nSeleccione una operación:");
Console.WriteLine("1. Suma");
Console.WriteLine("2. Resta");
Console.WriteLine("3. Multiplicación");
Console.WriteLine("4. División");

string opcion = Console.ReadLine();

switch (opcion)
{
    case "1":
        Console.WriteLine($"Resultado: {num1 + num2}");
        break;

    case "2":
        Console.WriteLine($"Resultado: {num1 - num2}");
        break;

    case "3":
        Console.WriteLine($"Resultado: {num1 * num2}");
        break;

    case "4":
        if (num2 != 0)
            Console.WriteLine($"Resultado: {num1 / num2}");
        else
            Console.WriteLine("No se puede dividir entre cero.");
        break;

    default:
        Console.WriteLine("Opción no válida.");
        break;
}