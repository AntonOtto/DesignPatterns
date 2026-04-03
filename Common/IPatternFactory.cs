using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Common
{
    public interface IPatternFactory
    {
        string PatternName { get; }
        IDesignPatternExample Create(ImplementationType type);
    }
}
