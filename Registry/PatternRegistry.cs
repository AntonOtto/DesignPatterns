using DesignPatterns.Common;
using DesignPatterns.Creational.AbstractFactory;
using DesignPatterns.Creational.FactoryMethod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Registry
{
    public static class PatternRegistry
    {
        public static Dictionary<PatternCategory, Dictionary<int, IPatternFactory>> Patterns = new()
        {
            {
                PatternCategory.Structural,
                new Dictionary<int, IPatternFactory>
                {

                }
            },
            {
                PatternCategory.Behavioral,
                new Dictionary<int, IPatternFactory>
                {

                }
            },
            {
                PatternCategory.Creational,
                new Dictionary<int, IPatternFactory>
                {
                    {1, new AbstractFactoryPatternFactory() },
                    {2, new FactoryMethodPatternFactory() },
                }
            }
        };
    }
}
