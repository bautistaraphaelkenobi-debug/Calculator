using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApplication
{

    public delegate T Formula<T>(T a, T b);
    internal class CalculatorClass
    {
        public Formula<double> info;

        public double GetSum(double x, double y) => x + y;
        public double GetDifference(double x, double y) => x - y;
        public double GetProduct(double x, double y) => x * y;
        public double GetQuotient(double x, double y) => y == 0 ? double.NaN : x / y;

        private Formula<double> calculate;

        public event Formula<double> CalculateEvent
        {
            add { calculate += value; Console.WriteLine("Added the Delegate"); }
            remove { calculate -= value; Console.WriteLine("Removed the Delegate"); }
        }

    }
}
