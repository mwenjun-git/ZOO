using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{

        internal class Hund : Animal
        {
            public string Race { get; set; }

            public Hund(string navn, int alder, double weight, string køn, string lyd, string race)
                : base(navn, alder, weight, køn, lyd)
            {
                Race = race;
            }

            public override void VisInfo()
            {
                base.VisInfo();
                Console.WriteLine($"Race: {Race}");
            }
        }
    }
       