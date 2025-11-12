using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace animal
{
    class Cat : ianimal1
    {
        public void Walk()
        {
            Console.WriteLine(" گربه به آرامی راه می‌رود.");
        }

        public void Eat()
        {
            Console.WriteLine("گربه ماهی می‌خورد.");
        }

        public void Sleep()
        {
            Console.WriteLine(" گربه روی مبل خوابیده است.");
        }

        public void MakeSound()
        {
            Console.WriteLine(" گربه می‌گوید: میو میو!");
        }
    }
}
   