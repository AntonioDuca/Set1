double a, b, c, delta, x1, x2;

Console.Write("a = ");
a = double.Parse(Console.ReadLine());

Console.Write("b = ");
b = double.Parse(Console.ReadLine());

Console.Write("c = ");
c = double.Parse(Console.ReadLine());

if (a == 0)
{
    if (b == 0)
    {
        if (c == 0)
            Console.WriteLine("Infinitate de solutii.");
        else
            Console.WriteLine("Nu exista solutii.");
    }
    else
    {
        x1 = -c / b;
        Console.WriteLine("Ecuatie de gradul 1.");
        Console.WriteLine("x = " + x1);
    }
}
else
{
    delta = b * b - 4 * a * c;

    if (delta < 0)
    {
        Console.WriteLine("Nu exista solutii reale.");
    }
    else if (delta == 0)
    {
        x1 = -b / (2 * a);
        Console.WriteLine("O singura solutie: " + x1);
    }
    else
    {
        x1 = (-b - Math.Sqrt(delta)) / (2 * a);
        x2 = (-b + Math.Sqrt(delta)) / (2 * a);

        Console.WriteLine("x1 = " + x1);
        Console.WriteLine("x2 = " + x2);
    }
}