namespace Tapsiriqlar_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] ededler = new int[10];
            for (int i = 0; i < ededler.Length; i++)
            {
                Console.WriteLine($"{i + 1}-ci Ededi daxil edin: ");
                ededler[i] = Convert.ToInt32(Console.ReadLine());
            }

            int say = 0;
            Console.Write("Cut ededler: ");

            foreach (int e in ededler)
            {
                if (e % 2 == 0)
                {
                    Console.Write(e + " ");
                    say++;
                }
            }

            Console.WriteLine();
            Console.WriteLine(" Cut ededlerin sayi: " + say);

            Console.Write("Tek ededler: ");
            foreach (int e in ededler)
            {
                if (e % 2 != 0)
                {
                    Console.Write(e + " ");
                    say++;
                }
            }
        }
    }
}
