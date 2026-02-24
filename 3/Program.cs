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
        for (int i = 10; i <= 1; i--)
        {
            Console.WriteLine(i);
        }
        break;
}
