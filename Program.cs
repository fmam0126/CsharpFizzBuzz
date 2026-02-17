for (int i = 1; i <= 100; i++)
{
    int fizz = i % 3;
    int buzz = i % 5;
    Console.Write(i);
    if (fizz == 0 || buzz == 0)
    {
        Console.Write(" - ");
    }
    if (fizz == 0)
    {
        Console.Write("Fizz");
    }
    if (buzz == 0)
    {
        Console.Write("Buzz");
    }
    Console.Write("\n");
}