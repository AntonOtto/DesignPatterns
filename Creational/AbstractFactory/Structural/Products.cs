using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Creational.AbstractFactory.Structural
{
    class ProductA1 : AbstractProductA { }

    class ProductA2 : AbstractProductA { }


    class ProductB1 : AbstractProductB
    {
        public override void Interact(AbstractProductA productA)
        {
            Console.WriteLine($"{this.GetType().Name} interacts with {productA.GetType().Name}");
        }
    }

    class ProductB2 : AbstractProductB
    {
        public override void Interact(AbstractProductA productA)
        {
            Console.WriteLine($"{this.GetType().Name} interacts with {productA.GetType().Name}");
        }
    }
}

