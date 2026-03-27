using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Zoo
{
    internal class Animal
    {
        public string Navn { get; set; }
        public int Alder { get; set; }
        public double Weight { get; set; }
        public string Køn { get; set; }
        public string Lyd { get; set; }


        public Animal(string navn, int alder, double weight, string køn, string lyd)
        {
            Navn = navn;
            Alder = alder;
            Weight = weight;
            Køn = køn;
            Lyd = lyd;
        }
        public virtual void VisInfo()
        {
            Console.WriteLine($"Navn: {Navn}");
            Console.WriteLine($"Alder: {Alder}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Køn: {Køn}");
            Console.WriteLine($"Lyd: {Lyd}");
        }
    }
}

    

    


