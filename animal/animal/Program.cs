using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace animal
{
    class Program
    {
        static void Main(string[] args)
        {
           ianimal1 dog = new Dog();
           ianimal1 cat = new Cat();
            ianimal1 bird = new Bird();
            ianimal1 fish = new Fish();

            dog.MakeSound();
            dog.Eat();
            dog.Walk();
            dog.Sleep();

            Console.WriteLine();

            cat.MakeSound();
            cat.Eat();
            cat.Walk();
            cat.Sleep();

            Console.WriteLine();

            bird.MakeSound();
            bird.Eat();
            bird.Walk();
            bird.Sleep();

            Console.WriteLine();

            fish.MakeSound();
            fish.Eat();
            fish.Walk();
            fish.Sleep();

            Console.WriteLine("پایان برنامه");
            Console.ReadKey();
        }
    }
}
        