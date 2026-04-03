using DesignPatterns.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Creational.AbstractFactory.RealWorld
{
    public class AbstractFactoryRealWorldExample : IDesignPatternExample
    {
        public void Execute()
        {
            var _africaFactory = new AfricaFactory();
            var _africa = new AnimalWorld(_africaFactory);
            _africa.RunFoodChain();

            var _americaFactory = new AmericaFactory();
            var _america = new AnimalWorld(_americaFactory);
            _america.RunFoodChain();
        }
    }
}
