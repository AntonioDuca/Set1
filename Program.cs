double a, b, x;

Console.Write("a = ");
a = double.Parse(Console.ReadLine());

Console.Write("b = ");
b = double.Parse(Console.ReadLine());

if (a != 0)
{
    x = -b / a;
    Console.WriteLine("x = " + x);
}
else
{
    if (b == 0)
        Console.WriteLine("Ecuatia are o infinitate de solutii.");
    else
        Console.WriteLine("Ecuatia nu are solutii.");
}