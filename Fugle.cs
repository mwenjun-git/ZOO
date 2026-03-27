using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    internal class Fugle : Animal

    {
      public bool Flyve { get;set;}
      public Fugle (string navn,int alder, double weight, string køn, string lyd, bool flyve )
            :base(navn, alder, weight, køn, lyd)
        {
            Flyve= flyve;
        }
        public override void VisInfo()
        {
            Console.WriteLine($"Flyve;{Flyve}");
       
        }     
      }
    }

