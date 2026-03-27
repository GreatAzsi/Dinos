using System.Net.Cache;

namespace Dinos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Dino> dinok = FileManager.Readfile("dino.csv");
            Console.WriteLine(dinok.Count());
            Console.WriteLine("   ");
            Dino oldest = dinok[0];
            foreach (Dino dino in dinok)
            {
                if (dino.age > oldest.age)
                {
                    oldest = dino;
                }
            }
            Console.WriteLine(oldest);
            oldest.AgeUp(1);
            Console.WriteLine(1);
            Console.WriteLine("   ");

            List<string> list = new List<string>();
            foreach (Dino dino in dinok)
            {
                list.Add(dino.name);
            }
            list.Sort();
            foreach (string item in list) { Console.WriteLine(item); }
            Console.WriteLine("   ");

            var sortage = dinok.OrderBy(dino => dino.age).ToList();
            foreach (Dino dino in dinok)
            {
                Console.WriteLine(dino);
            }


            Console.WriteLine("   ");
            Dino heaviest = dinok[0];
            foreach (Dino dino in dinok)
            {
                if (dino.weight > heaviest.weight)
                {
                    heaviest = dino;
                }
            }
            Console.WriteLine(heaviest);

            Console.WriteLine("   ");
            List<Dino> Tname = new List<Dino>();
            foreach (Dino dino in dinok)
            {
                if (dino.type[0] == 'T')
                {
                    Tname.Add(dino);
                }
            }
            foreach (Dino dino in Tname)
            {
                Console.WriteLine($"{dino.name}, {dino.type}");
            }
            Console.WriteLine(2);
            Console.WriteLine("   ");


            Console.WriteLine("Add a new Dino");
            Dino newdino = new Dino("Majer", "Poop Brown", 10000000, 1, "bad", false);
            Console.WriteLine(newdino);
            Console.WriteLine("       ");
            Console.WriteLine("Give the average weight of the dinos");
            double totalweight = 0;
            foreach (Dino dino in dinok)
            {
                totalweight += dino.weight;
            }
            double averageweight = totalweight / dinok.Count();
            Console.WriteLine(averageweight);
            Console.WriteLine("       ");
            Console.WriteLine("Show the adopted dinos");
            List<Dino> adopted = new List<Dino>();
            foreach (Dino dino in dinok)
            {
                if (dino.adopted)
                {
                    adopted.Add(dino);
                }
            }
            foreach (Dino dino in adopted)
            {
                Console.WriteLine(dino);
            }

            Console.WriteLine("       ");
            Console.WriteLine("Show the dinos that are not a darker shade");
            List<Dino> notdark = new List<Dino>();
            foreach (Dino dino in dinok)
            {
                if (dino.color != "black" && dino.color != "brown")
                {
                    notdark.Add(dino);
                }
            }
            foreach (Dino dino in notdark)
            {
                Console.WriteLine(dino);
            }
            Console.WriteLine("   ");
            Console.WriteLine("show only the colors of the dinos");
            List<string> colors = new List<string>();
            foreach (Dino dino in dinok)
            {
                if (!colors.Contains(dino.color))
                {
                    colors.Add(dino.color);
                }
            }
            foreach (string color in colors)
            {
                Console.WriteLine(color);
            }
            Console.WriteLine("   ");
            Console.WriteLine("show the types of the dinos");
            List<string> types = new List<string>();
            foreach (Dino dino in dinok)
            {
                if (!types.Contains(dino.type))
                {
                    types.Add(dino.type);
                }
            }
            foreach (string type in types)
            {
                Console.WriteLine(type);
            }
        }
    }
}
