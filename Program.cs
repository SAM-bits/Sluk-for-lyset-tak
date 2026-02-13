using System.ComponentModel.Design;

namespace Sluk_for_lyset_tak
{
    internal class Program
    {
        static void Main(string[] args)
        {



            Console.WriteLine("Shhh.. her er mørkt. tast 'tænd' eller 'sluk");
            string input = Console.ReadLine();
            bool onoff = true;


            while (onoff)
            {

                if (input == "tænd")
                {
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    Console.Clear();
                    Console.WriteLine("Lyset er tændt, sluk for at spare strøm? ");
                    input = Console.ReadLine();
                    onoff = true;
                    Console.Beep();
                }
                else if (input == "sluk" || input == "tænd")
                {
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.Clear();
                    Console.WriteLine("Lyset er slukket , tænd ?");
                    input = Console.ReadLine();
                    onoff = true;
                    Console.Beep();
                }
                else
                {

                    Console.WriteLine("ugyldig tast prøv igen");
                    input = Console.ReadLine();

                }





            }

























        }
    }
}
