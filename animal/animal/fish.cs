using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace animal
{

    class Fish : ianimal1
    {
        public void Walk()
        {
            Console.WriteLine(" ماهی راه نمی‌رود، شنا می‌کند.");
        }

        public void Eat()
        {
            Console.WriteLine(" ماهی غذای مخصوص خود را می‌خورد.");
        }

        public void Sleep()
        {
            Console.WriteLine(" ماهی در آب استراحت می‌کند.");
        }

        public void MakeSound()
        {
            Console.WriteLine(" ماهی می‌گوید: بلوب بلوب!.");
        }
    }
}
    
