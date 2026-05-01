int opcion, num1, num2, resultado;

do
{
    Console.WriteLine("===== MENÚ CALCULADORA =====");
    Console.WriteLine("1. Suma");
    Console.WriteLine("2. Resta");
    Console.WriteLine("3. Multiplicación");
    Console.WriteLine("4. División");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opción (1-5): ");
    opcion = int.Parse(Console.ReadLine());

    switch (opcion)
    {
        case 1:
            Console.Write("Ingrese el primer número: ");
            num1 = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            num2 = int.Parse(Console.ReadLine());
            resultado = num1 + num2;
            Console.WriteLine("Resultado de la suma: " + resultado);
            break;

        case 2:
            Console.Write("Ingrese el primer número: ");
            num1 = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            num2 = int.Parse(Console.ReadLine());
            resultado = num1 - num2;
            Console.WriteLine("Resultado de la resta: " + resultado);
            break;

        case 3:
            Console.Write("Ingrese el primer número: ");
            num1 = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            num2 = int.Parse(Console.ReadLine());
            resultado = num1 * num2;
            Console.WriteLine("Resultado de la multiplicación: " + resultado);
            break;

        case 4:
            Console.Write("Ingrese el primer número: ");
            num1 = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            num2 = int.Parse(Console.ReadLine());
            if (num2 != 0)
            {
                double division = (double)num1 / num2;
                Console.WriteLine("Resultado de la división: " + division);
            }
            else
            {
                Console.WriteLine("Error: No se puede dividir entre cero.");
            }
            break;

        case 5:
            Console.WriteLine("Gracias por usar la calculadora. ¡Hasta luego!");
            break;

        default:
            Console.WriteLine("Error: opción inválida. Intente nuevamente.");
            break;
    }
} while (opcion != 5);