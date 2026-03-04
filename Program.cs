namespace ConsoleApp5
{
   

        


    internal class Program
    {
        static void Main(string[] args)
        {
            Auto skoda, passat;
            skoda = new Auto("AB-CD-123", "Skoda SuperB", 5.23, 16000);
            passat = new Auto("XYZ-789", "VW Passat", 6.97, 25600);
            Console.WriteLine(skoda);
            Console.WriteLine(passat);

            for (int i = 0; i < 300; i++)
            {
                if (skoda.KellSzervizelni())
                {
                    skoda.SzervizElvegzese();
                    Console.WriteLine("Szervizelve");
                }
                skoda.Menj(450);
                Console.WriteLine($"{i+1}.{skoda}");
            }

        }
    }
}
