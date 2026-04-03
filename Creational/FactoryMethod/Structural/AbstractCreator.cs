using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Creational.Factory.Structural
{
    abstract class AbstractCreator
    {
        public abstract AbstractProduct FactoryMethod();
    }
}
