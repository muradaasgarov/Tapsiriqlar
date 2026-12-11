namespace Tapsiriqlar_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
            {
                Console.Write("Ad ve soyadınızı daxil edin: ");
                string adSoyad = Console.ReadLine();

                Console.WriteLine("Boyuk herflerle: " + adSoyad.ToUpper());
                Console.WriteLine("Kiçik herflerle: " + adSoyad.ToLower());

                string temiz = adSoyad.Trim();
                Console.WriteLine("Trim-den sonra: [" + temiz + "]");
                Console.WriteLine("Simvol sayı: " + temiz.Length);
            }
            
        }
    }
}
