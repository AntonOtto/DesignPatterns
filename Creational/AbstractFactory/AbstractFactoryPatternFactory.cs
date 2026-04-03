using DesignPatterns.Common;
using DesignPatterns.Creational.AbstractFactory.RealWorld;
using DesignPatterns.Creational.AbstractFactory.Structural;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Creational.AbstractFactory
{
    public class AbstractFactoryPatternFactory : IPatternFactory
    {
        public string PatternName => "AbstractFactory";

        public IDesignPatternExample Create(ImplementationType type)
        {
            return type switch
            {
                ImplementationType.Structural => new AbstractFactoryStructuralExample(),
                ImplementationType.RealWorld => new AbstractFactoryRealWorldExample(),
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
        }
    }
}
