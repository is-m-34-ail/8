using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class ParallelSimpsonIntegralCalculator : IIntegralCalculator
    {
        private Func<double, double> _function;

        public ParallelSimpsonIntegralCalculator(Func<double, double> function)
        {
            _function = function;
        }

        public double Calculate(double a, double b, int n)
        {
            if (n % 2 != 0) n++;
            double h = (b - a) / n;

            double sumEven = 0.0, sumOdd = 0.0;


            Parallel.For(1, n, i =>
            {
                double x = a + i * h;
                double value = _function(x);

                if (i % 2 == 0)
                    sumEven += value;  
                else
                    sumOdd += value;  
            });

            double sum = _function(a) + _function(b) + 2 * sumEven + 4 * sumOdd;
            return sum * h / 3.0;
        }
    }
}
