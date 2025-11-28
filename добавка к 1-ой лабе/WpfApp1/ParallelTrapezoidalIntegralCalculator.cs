using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class ParallelTrapezoidalIntegralCalculator : IIntegralCalculator
    {
        private Func<double, double> _function;

        public ParallelTrapezoidalIntegralCalculator(Func<double, double> function)
        {
            _function = function;
        }

        public double Calculate(double a, double b, int n)
        {
            double h = (b - a) / n;
            double sum = (_function(a) + _function(b)) / 2.0;
            object lockObject = new object();
            Parallel.For(1, n, i =>
            {
                double x = a + i * h;
                double value = _function(x);
                lock (lockObject)
                {
                    sum += value;
                }
            });
            return sum * h;
        }
    }
}
