using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    internal class Program
    {
        static List<Animal> animals = new List<Animal>();
        static void Main(string[] args)
        {
            string choice;

            Console.WriteLine("══Velkommen til Programmering Menuen═══");
            do
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("\t");
                Console.WriteLine("\t╔══════════════════════════════════════════════════════╗");
                Console.WriteLine("\t║       1:    Oprette nye dyr                          ║");
                Console.WriteLine("\t║       2:    Se liste af dyr                          ║");
                Console.WriteLine("\t║       3:    Se specifik information om et dyr        ║");
                Console.WriteLine("\t║       4:    Sletter dyr                              ║");
                Console.WriteLine("\t║       0:    Exit                                     ║");
                Console.WriteLine("\t╚══════════════════════════════════════════════════════╝");
                Console.Write("Indtask din valg:  ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Optionoprette();
                        break;

                    case "2":
                        Optionseliste(true);

                        break;
                    case "3":
                        Optionseinformation();
                        break;
                    case "4":
                        Optionsletter();
                        break;

                    case "0":
                        Console.WriteLine("Programmet afsluttes");
                        break;
                    default:
                        Console.WriteLine("Forkert valg!");
                        break;

                }
            } while (choice != "0");
        }


        public static void Optionoprette()
        {

            {
                Console.Clear();

                Console.WriteLine("Du har valgt Oprette nye dyr");

                Console.WriteLine("1: Hund");
                Console.WriteLine("2: Kat");
                Console.WriteLine("3: Fugl");
                Console.WriteLine("4: Skildpadde");

                string valg = Console.ReadLine();

                Console.Write("Navn: ");
                string navn = Console.ReadLine();

                Console.Write("Alder: ");
                int alder = int.Parse(Console.ReadLine());

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Køn: ");
                string køn = Console.ReadLine();

                Console.Write("Lyd: ");
                string lyd = Console.ReadLine();

                Animal animal = null;

                switch (valg)
                {
                    case "1":
                        Console.Write("Race: ");
                        string race = Console.ReadLine();
                        animal = new Hund(navn, alder, weight, køn, lyd, race);
                        break;

                    case "2":
                        Console.Write("Indekat (true/false): ");
                        bool inde = bool.Parse(Console.ReadLine());
                        animal = new Kat(navn, alder, weight, køn, lyd, inde);
                        break;

                    case "3":
                        Console.Write("Kan flyve (true/false): ");
                        bool flying = bool.Parse(Console.ReadLine());
                        animal = new Fugle(navn, alder, weight, køn, lyd, flying);
                        break;

                    case "4":
                        Console.Write("Skjoldtype: ");
                        string skjold = Console.ReadLine();
                        animal = new Skildpadde(navn, alder, weight, køn, lyd, skjold);
                        break;
                }

                if (animal != null)
                {
                    animals.Add(animal);
                    Console.WriteLine("Dyret oprettet!");
                }

                Console.ReadLine();
            }
        }
        public static void Optionseliste(bool showTitle)
        {
            Console.Clear();
            if (showTitle)
            {
                Console.WriteLine("Du har valgt se liste af dyr");

            }
            if (animals.Count == 0)
            {
                Console.WriteLine("Ingen dyr har oprettet.");
            }
            else
            {
                for (int i = 0; i < animals.Count; i++)
                {
                    Console.WriteLine(i + ": " + animals[i].Navn);

                }
            }
             Console.ReadLine();
        }
            


                public static void Optionseinformation()
                {

                    Console.WriteLine("Du har valgt se specifik information om et dyr");
                    if (animals.Count == 0)
                    {
                        Console.WriteLine("Ingen dyr oprettet!");
                        Console.ReadLine();
                        return;
                    }
                    for (int i = 0; i < animals.Count; i++)
                    {
                        Console.WriteLine(i + ": " + animals[i].Navn);
                    }

                    Console.Write("Vælg index: ");
                    int index;
                    if (int.TryParse(Console.ReadLine(), out index))
                    {
                        if (index >= 0 && index < animals.Count)
                        {
                            Animal a = animals[index];
                            Console.WriteLine("Navn: " + a.Navn);
                            Console.WriteLine("Alder: " + a.Alder);
                            Console.WriteLine("Weight: " + a.Weight);
                            Console.WriteLine("Køn: " + a.Køn);
                            Console.WriteLine("Lyd: " + a.Lyd);
                            Console.WriteLine();
                        }
                        else
                        {
                            Console.WriteLine("Index findes ikke!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ugyldigt tal!");
                    }
                    Console.ReadLine();
                }



        public static void Optionsletter()
        {
            Optionseliste(false);
            Console.WriteLine("Du har valgt sletter dyr  ");
            Console.Write("Vælg index: ");
            int index = Convert.ToInt32(Console.ReadLine());

            if (index >= 0 && index < animals.Count)
            {
                animals.RemoveAt(index);
                Console.WriteLine("Dyret er slettet!");
            }
            else
            {
                Console.WriteLine("Forkert valg!");
            }

            Console.ReadLine();

        }

    }
}

