using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Creational.Factory.Structural
{
    class ConcreteCreatorA : AbstractCreator
    {
        public override AbstractProduct FactoryMethod()
        {
            return new ConcreteProductA();
        }
    }

    class ConcreteCreatorB : AbstractCreator
    {
        public override AbstractProduct FactoryMethod()
        {
            return new ConcreteProductB();
        }
    }
}
