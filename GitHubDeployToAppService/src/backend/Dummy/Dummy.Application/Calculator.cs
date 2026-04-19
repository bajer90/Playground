using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dummy.Application
{
    internal class Calculator : ICalculator
    {
        public int Add(int x, int y) => x + y;
    }
}
