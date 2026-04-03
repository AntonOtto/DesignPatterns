using DesignPatterns.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Creational.Factory.Structural
{
    class FactoryMethodStructuralExample : IDesignPatternExample
    {
        public void Execute()
        {
            AbstractCreator[] creators = new AbstractCreator[2];

            creators[0] = new ConcreteCreatorA();
            creators[1] = new ConcreteCreatorB();

            foreach (AbstractCreator creator in creators)
            {
                var product = creator.FactoryMethod();
                Console.WriteLine($"Created {product.GetType().Name}");
            }
        }
    }
}
