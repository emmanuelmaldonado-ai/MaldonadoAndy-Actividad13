// Ejercicios con for


Console.WriteLine("ingrese el numero de ejercicio (1-25)");
int ejercicio = int.Parse(Console.ReadLine());

switch (ejercicio)
{
    case 1:
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(i);
        }
        break;
    case 2:
        for (int i = 1; i <= 20; i++)
        {
            Console.Write(i + " ");
        }
        break;
    case 3:
        for (int i = 10; i >= 1; i--)
        {
            Console.WriteLine(i);
        }
        break;
    case 4:
        for (int i = 2; i <= 20; i += 2)
        {
            Console.WriteLine(i);
        }
        break;
    case 5:
        for (int i = 1; i <= 20; i += 2)
        {
            Console.WriteLine(i);
        }
        break;
    case 6:
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Hola");
        }
        break;
    case 7:
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{i} {i * i}");
        }
        break;
    case 8:
        for (int i = 5; i <= 50; i += 5)
        {
            Console.WriteLine(i);
        }
        break;
    case 9:
        int x = 0;
        for (int i = 1; i <= 10; i++)
        {
            x = x + i;
        }
        Console.WriteLine($"Total: {x}");
        break;
    case 10:
        int y = 0;
        for (int i = 1; i <= 100; i++)
        {
            y = y + i;
        }
        Console.WriteLine($"Total: {y}");
        break;
    case 11:
        Console.WriteLine("Ingrese un número");
        int n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{n} * i = {n * i}");
        }
        break;
    case 12:
        Console.WriteLine("Ingrese un número:");
        int nu = int.Parse(Console.ReadLine());
        for (int i =1; i <= nu; i++)
        {
            Console.WriteLine(i);
        }
        break;
    case 13:
        Console.WriteLine("Ingrese un número:");
        int num = int.Parse(Console.ReadLine());
        for(int i= num; i >= 1; i--)
        {
            Console.WriteLine(i);
        }
        break;
    case 14:
        double nume = 0;
        for(int i = 1; i <= 3; i++)
        {
            Console.WriteLine("Ingrese un número");
            nume += double.Parse(Console.ReadLine());
        }
        Console.WriteLine($"Suma total: {nume}");
        break;
    case 15:
        double suma =0;
        double notas = 5;
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Ingrese un número");
            suma += double.Parse(Console.ReadLine());
        }
        double promedio = (suma / notas);
        Console.WriteLine($"Promedio total: {promedio} ");
        break;
    case 16:
        int mayor = 0;
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Ingrese un número");
            int rnumero = int.Parse(Console.ReadLine());
            if (rnumero > 10)
            {
                mayor++;
            }
        }
        Console.WriteLine($"Números mayores a 10: {mayor}");
        break;
    case 17:
        int pares = 0;
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Ingrese un número");
            int rnumero = int.Parse(Console.ReadLine());
            if (rnumero % 2 == 0)
            {
                pares ++;
            }
        }
        Console.WriteLine($"Números pares: {pares}");
        break;
    case 18:
        int nmayor = 0;
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Ingrese un número");
            int rnumero = int.Parse(Console.ReadLine());
            if (i == 1 || rnumero > nmayor)
            {
                nmayor = rnumero;
            }
        }
        Console.WriteLine($"Números mayor: {nmayor}");
        break;
    case 19:
        int menor = 0;
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Ingrese un número");
            int rnumero = int.Parse(Console.ReadLine());
            if (i == 1 || rnumero < menor)
            {
                menor = rnumero;
            }
        }
        Console.WriteLine($"Números menor: {menor}");
        break;
    case 20:
        int positivo = 0;
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine("Ingrese un número");
            int rnumero = int.Parse(Console.ReadLine());
            if (rnumero >= 0)
            {
                positivo++;
            }
        }
        Console.WriteLine($"Números positivos: {positivo}");
        break;
    case 21:
        int negativos = 0;
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine("Ingrese un número");
            int rnumero = int.Parse(Console.ReadLine());
            if (rnumero < 0)
            {
                negativos++;
            }
        }
        Console.WriteLine($"Números positivos: {negativos}");
        break;
    case 22:
        int total = 0;
        for (int i = 1; i <= 4; i++)
        {
            Console.WriteLine("Número de venta");
            int venta = int.Parse(Console.ReadLine());
            {
                total += venta;
            }
        }
        Console.WriteLine($"Total: {total}");
        break;
    case 23:
        double sumas = 0;
        double cantidad = 6;
        for (int i = 1; i <= 6; i++)
        {
            Console.WriteLine("Ingrese la nota correspondiente");
            sumas += double.Parse(Console.ReadLine());
        }
        double promedios = (sumas / cantidad);
        Console.WriteLine($"Promedio total: {promedios} ");
        break;
    case 24:
        double sumas2 = 0;
        double canti = 6;
        for (int i = 1; i <= 6; i++)
        {
            Console.WriteLine("Ingrese la nota correspondiente");
            sumas2 += double.Parse(Console.ReadLine());
        }
        double promedios2 = (sumas2 / canti);
        if (promedios2 >= 61)
        {
            Console.WriteLine("Aprobado");
        }
        else
        {
            Console.WriteLine("Reprobado");
        }
        Console.WriteLine($"Promedio total: {promedios2} ");
        break;
    case 25:
        Console.Write("Ingresa un número:");
        int n1 = int.Parse(Console.ReadLine());

        for (int fila = 1; fila <= n1; fila++)
        {
            for (int col = 1; col <= fila; col++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        break; 
}

