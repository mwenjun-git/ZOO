using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    internal class Skildpadde : Animal
    {
        public string SkjoldType { get; set; }

        public Skildpadde(string navn, int alder, double weight, string køn, string lyd, string skjoldType)
            : base(navn, alder, weight, køn, lyd)
        {
            SkjoldType = skjoldType;
        }

        public override void VisInfo()
        {
            base.VisInfo();
            Console.WriteLine($"Skjoldtype: {SkjoldType}");
        }
    }
}