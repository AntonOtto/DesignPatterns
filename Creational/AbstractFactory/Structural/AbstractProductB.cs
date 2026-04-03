using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Creational.AbstractFactory.Structural
{
    abstract class AbstractProductB
    {
        public abstract void Interact(AbstractProductA productA);
    }
}
