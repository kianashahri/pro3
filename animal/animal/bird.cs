using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace animal
{
 
    class Bird : ianimal1
    {
        public void Walk()
        {
            Console.WriteLine(" پرنده روی شاخه می‌پرد.");
        }

        public void Eat()
        {
            Console.WriteLine(" پرنده دانه می‌خورد.");
        }

        public void Sleep()
        {
            Console.WriteLine(" پرنده در لانه می‌خوابد.");
        }

        public void MakeSound()
        {
            Console.WriteLine("پرنده می‌گوید: جیک جیک!");
        }
    }
}
    
