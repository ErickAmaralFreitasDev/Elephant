 
namespace Elephants
{

    internal class Elephant
    {
        public required string Name { get; set; }
        public int EarSize { get; set; }

        public void WhoAmI()
        {
            Console.WriteLine("Calling " + Name + ".WhoAmI()" + Environment.NewLine + "My name is " + Name);
            Console.WriteLine("My ear size is " + EarSize + " inches.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Elephant elephant = new Elephant()
            {
                Name = "Lloyd",
                EarSize = 40
            };

            Elephant elephant1 = new Elephant()
            {
                Name = "Lucinda",
                EarSize = 33
            };

            bool continuar = true;
            Console.Write("Press 1 for Lloyd, 2 for Lucinda and 3 to swap ... and 0 to exit" + Environment.NewLine);

            while (continuar)
            {
                int choice = Convert.ToInt32(Console.ReadLine());
                Console.Write("You pressed " + choice + Environment.NewLine);
                if (choice == 0)
                {
                    continuar = false;
                    Console.WriteLine("Exiting... !");
                    break;
                }
                else if (choice == 1)
                    elephant.WhoAmI();
                else if (choice == 2)
                    elephant1.WhoAmI();
                else if (choice == 3)
                {
                    Elephant holder;
                    holder = elephant;
                    elephant = elephant1;
                    elephant1 = holder;
                    Console.WriteLine("After the swap:");
                }
                else

                    elephant.WhoAmI();
            }


        }
    }
}
