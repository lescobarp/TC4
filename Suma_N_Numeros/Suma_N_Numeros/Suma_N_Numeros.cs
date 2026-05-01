Console.Write("¿Cuántos números desea sumar? ");
int N = int.Parse(Console.ReadLine());
if (N > 0)
{
    Console.Write("Ingrese un número: ");
    int numero = int.Parse(Console.ReadLine());

    int suma = numero;
    int mayor = numero;
    int menor = numero;
    int contador = 1;

    while (contador < N)
    {
      Console.Write("Ingrese un número: ");
      numero = int.Parse(Console.ReadLine());
      suma += numero;
      if (numero > mayor)
        {mayor = numero;}
      if (numero < menor)
        {menor = numero;}
      contador++;
    }
    double promedio = suma / N;

    Console.WriteLine("Cantidad de números: " + N);
    Console.WriteLine("Suma total: " + suma);
    Console.WriteLine("Promedio: " + promedio);
    Console.WriteLine("El número mayor es: " + mayor);
    Console.WriteLine("El número menor es: " + menor);
}
else
{
    Console.WriteLine("La cantidad de números es inválida.");
}

