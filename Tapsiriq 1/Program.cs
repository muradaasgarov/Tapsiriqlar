void ArrayCemi()
{
    int[] ededler = new int[5];

    for (int i = 0; i < ededler.Length; i++)
    {
        Console.WriteLine($"{i + 1}-ci ededi daxil edin: ");
        ededler[i] = Convert.ToInt32(Console.ReadLine());
    }

    int cem = 0;
    int max = ededler[0];

    Console.WriteLine("Elementler: ");
    foreach (int eded in ededler)
    {
        Console.Write(eded + " ");
        cem += eded;

        if (eded > max)
        {
            max = eded;
        }
    }

    Console.WriteLine();
    Console.WriteLine("Elementlerin cemi: " + cem);
    Console.WriteLine("En boyuk element: " + max);
}

ArrayCemi();
