namespace Tapsiriqlar_4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            {
                Console.Write("Cümle daxil edin: ");
                string cumle = Console.ReadLine();
                Console.Write("Axtarılan soz: ");
                string soz = Console.ReadLine();

                if (cumle.Contains(soz))
                {
                    Console.WriteLine("Soz cumlede var.");
                    Console.WriteLine("Başladığı indeks: " + cumle.IndexOf(soz));

                    Console.Write("Yerine yazılacaq soz: ");
                    string yeni = Console.ReadLine();
                    Console.WriteLine("Yeni cumle: " + cumle.Replace(soz, yeni));
                }
                else
                {
                    Console.WriteLine("Soz cumlede yoxdur.");
                }
            }
      
        }
    }
}
