using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    internal class Kat : Animal
    {
        public bool IndeKat { get; set; }

        public Kat(string navn, int alder, double weight, string køn, string lyd, bool indeKat)
            : base(navn, alder, weight, køn, lyd)
        {
            IndeKat = indeKat;
        }

        public override void VisInfo()
        {
            base.VisInfo();
            Console.WriteLine($"Indekat: {IndeKat}");
        }
    }
}


