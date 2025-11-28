using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private Func<double, double> _integralFunction;

        public MainWindow()
        {
            InitializeComponent();
            _integralFunction = x => x * x;
        }

    
            //    double result = 0;
            //    for (int j = 0; j< 100; j++)
            //    {
            //        result += Math.Sin(x + j) * Math.Cos(x - j);
            //    }
            //    return result;
            //};
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(TextBoxA.Text, out double a) &&
                double.TryParse(TextBoxB.Text, out double b) &&
                int.TryParse(TextBoxN.Text, out int n) && n > 0)
            {
                Button clickedButton = (Button)sender;
                IIntegralCalculator calculator = CreateCalculator(clickedButton);

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                double result = calculator.Calculate(a, b, n);
                stopwatch.Stop();

                long time = stopwatch.ElapsedMilliseconds;
                DisplayResults(result, time, n, calculator);
            }
            else
            {
                MessageBox.Show("Введите корректные значения a, b и n.");
            }
        }

        private IIntegralCalculator CreateCalculator(Button clickedButton)
        {
            if (clickedButton.Name == "SequentialTrapezoidButton")
                return new TrapezoidalIntegralCalculator(_integralFunction);
            else if (clickedButton.Name == "SequentialSimpsonButton")
                return new SimpsonIntegralCalculator(_integralFunction);
            else if (clickedButton.Name == "ParallelTrapezoidButton")
                return new ParallelTrapezoidalIntegralCalculator(_integralFunction);
            else if (clickedButton.Name == "ParallelSimpsonButton")
                return new ParallelSimpsonIntegralCalculator(_integralFunction);
            else
                return new TrapezoidalIntegralCalculator(_integralFunction); 
        }

        private void DisplayResults(double result, long time, int n, IIntegralCalculator calculator)
        {
            double a = double.Parse(TextBoxA.Text);
            double b = double.Parse(TextBoxB.Text);
            double exactValue = CalculateExactIntegral(a, b);
            double error = Math.Abs(result - exactValue);
            string methodType;
            if (calculator is TrapezoidalIntegralCalculator)
                methodType = "Метод трапеций (последовательный)";
            else if (calculator is SimpsonIntegralCalculator)
                methodType = "Метод Симпсона (последовательный)";
            else if (calculator is ParallelTrapezoidalIntegralCalculator)
                methodType = "Метод трапеций (параллельный)";
            else if (calculator is ParallelSimpsonIntegralCalculator)
                methodType = "Метод Симпсона (параллельный)";
            else
                methodType = "Неизвестный метод";

            ResultText.Text = $@"Функция: f(x) = x²
{methodType}
Результат: {result:F8}
Точное значение: {exactValue:F8}
Абсолютная погрешность: {error:E2}
Время вычисления: {time} мс
Количество отрезков: {n:n0}";
        }

        private double CalculateExactIntegral(double a, double b)
        {
            return (Math.Pow(b, 3) - Math.Pow(a, 3)) / 3.0;
        }
    }
}