namespace Tapsiriqlar_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int CalculateSquare(int number)
            {
                return number * number;
            }

            Console.Write("Eded daxil edin: ");
            int eded = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Kvadratı: " + CalculateSquare(eded));
        }
    }
}
