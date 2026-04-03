using DesignPatterns.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Creational.AbstractFactory.Structural
{
    public class AbstractFactoryStructuralExample : IDesignPatternExample
    {
        public void Execute()
        {
            var factory1 = new ConcreteFactory1();
            var client1 = new Client(factory1);
            client1.Run();

            var factory2 = new ConcreteFactory2();
            var client2 = new Client(factory2);
            client2.Run();
        }
    }
}
