namespace ConsoleApp4;


public class Program
{
    static void Main(string[] args)
    {

        string yol = "user.txt";

        Console.WriteLine("1.Qeydiyyat");
        Console.WriteLine("2.Login");
        Console.WriteLine("secim edin");
        int secim = Convert.ToInt32(Console.ReadLine());

        if (secim == 1)
        {
            Console.WriteLine("username");
            string user = Console.ReadLine();
            Console.WriteLine("password");
            string pass = Console.ReadLine();
            string setir = $"{user} {pass} \n";
            File.AppendAllText(yol, setir);
        }
        else if (secim == 2)
        {
            if (!File.Exists(yol))
            {
                Console.WriteLine("hecbir melumat tapilmadi");
                return;
            }
            Console.WriteLine("username :");
            string user = Console.ReadLine();
            Console.WriteLine("password");
            string pass = Console.ReadLine();
            string[] lines = File.ReadAllLines(yol);
            bool tapildi = false;
            foreach (var line in lines)
            {
                string[] parts = line.Split(' ');
                if (parts[0] == user && parts[1] == pass)
                {
                    tapildi = true;
                    break;
                }
            }
            if (tapildi)
            {
                Console.WriteLine("Login ugurludur");
            }
            else
            {
                Console.WriteLine("yalnis username ve ya password");

            }
        }
    }

}
/*using System;
using System.IO;

class Program
{
    static void Main()
    {
        string yol = "log.txt";

        string metn = DateTime.Now.ToString() + " - Program işə düşdü.\n";

        File.AppendAllText(yol, metn);

        Console.WriteLine("Tarix log faylına yazıldı.");
    }
}
*/
/*using System;
using System.IO;

class Program
{
    static void Main()
    {
        string yol = "students.txt";

        while (true)
        {
            Console.WriteLine("1. Tələbə əlavə et");
            Console.WriteLine("2. Tələbələri göstər");
            Console.WriteLine("3. Çıxış");
            Console.Write("Seçim: ");

            int secim = int.Parse(Console.ReadLine());
            Console.Clear();

            if (secim == 1)
            {
                Console.Write("Ad: ");
                string ad = Console.ReadLine();

                Console.Write("Soyad: ");
                string soyad = Console.ReadLine();

                string line = $"{ad} {soyad}\n";

                File.AppendAllText(yol, line);

                Console.WriteLine("Tələbə əlavə olundu!\n");
            }
            else if (secim == 2)
            {
                if (File.Exists(yol))
                {
                    Console.WriteLine("------ Tələbələr ------");
                    Console.WriteLine(File.ReadAllText(yol));
                }
                else
                {
                    Console.WriteLine("Hələ heç bir tələbə yoxdur!");
                }
                Console.WriteLine();
            }
            else if (secim == 3)
            {
                break;
            }
        }
    }
}*/


