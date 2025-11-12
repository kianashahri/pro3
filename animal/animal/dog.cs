using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace animal
{
        class Dog : ianimal1
        {
            public void Walk()
            {
                Console.WriteLine(" سگ در حال دویدن است.");
            }

            public void Eat()
            {
                Console.WriteLine(" سگ استخوان می‌خورد.");
            }

            public void Sleep()
            {
                Console.WriteLine(" سگ در حال خوابیدن است.");
            }

            public void MakeSound()
            {
                Console.WriteLine(" سگ می‌گوید: واق واق!");
            }
        }
    }

