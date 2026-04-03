using DesignPatterns.Common;
using DesignPatterns.Creational.AbstractFactory.RealWorld;
using DesignPatterns.Creational.AbstractFactory.Structural;
using DesignPatterns.Creational.Factory.Structural;
using DesignPatterns.Creational.FactoryMethod.RealWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Creational.FactoryMethod
{
    class FactoryMethodPatternFactory : IPatternFactory
    {
        public string PatternName => "FactoryMethod";

        public IDesignPatternExample Create(ImplementationType type)
        {
            return type switch
            {
                ImplementationType.Structural => new FactoryMethodStructuralExample(),
                ImplementationType.RealWorld => new FactoryMethodRealWorldExample(),
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
        }
    }
}
