using System;
using System.IO;
using System.Threading.Tasks;

namespace MatrixLibrary
{
    public class Matrix<T> where T : struct
    {
        private T[,] data;
        public int Rows { get; private set; }
        public int Columns { get; private set; }

        public Matrix(int rows, int columns)
        {
            if (rows <= 0 || columns <= 0)
                throw new ArgumentException("Размеры матрицы должны быть положительными числами");

            Rows = rows;
            Columns = columns;
            data = new T[rows, columns];
        }

        // Индексатор
        public T this[int row, int column]
        {
            get
            {
                ValidateIndex(row, column);
                return data[row, column];
            }
            set
            {
                ValidateIndex(row, column);
                data[row, column] = value;
            }
        }

        private void ValidateIndex(int row, int column)
        {
            if (row < 0 || row >= Rows || column < 0 || column >= Columns)
                throw new IndexOutOfRangeException("Индекс выходит за границы матрицы");
        }

        // Генерация матрицы с использованием делегата
        public static Matrix<T> Generate(int rows, int columns, Func<int, int, T> generator)
        {
            var matrix = new Matrix<T>(rows, columns);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = generator(i, j);
                }
            }
            return matrix;
        }

        // Сложение матриц
        public static Matrix<T> operator +(Matrix<T> a, Matrix<T> b)
        {
            if (a.Rows != b.Rows || a.Columns != b.Columns)
                throw new InvalidOperationException("Матрицы должны иметь одинаковые размеры для сложения");

            return Add(a, b, false);
        }

        // Умножение матриц
        public static Matrix<T> operator *(Matrix<T> a, Matrix<T> b)
        {
            if (a.Columns != b.Rows)
                throw new InvalidOperationException("Количество столбцов первой матрицы должно равняться количеству строк второй матрицы");

            return Multiply(a, b, false);
        }

        // Параллельное сложение
        public static Matrix<T> AddParallel(Matrix<T> a, Matrix<T> b)
        {
            if (a.Rows != b.Rows || a.Columns != b.Columns)
                throw new InvalidOperationException("Матрицы должны иметь одинаковые размеры для сложения");

            return Add(a, b, true);
        }

        // Параллельное умножение
        public static Matrix<T> MultiplyParallel(Matrix<T> a, Matrix<T> b)
        {
            if (a.Columns != b.Rows)
                throw new InvalidOperationException("Количество столбцов первой матрицы должно равняться количеству строк второй матрицы");

            return Multiply(a, b, true);
        }

        private static Matrix<T> Add(Matrix<T> a, Matrix<T> b, bool parallel)
        {
            var result = new Matrix<T>(a.Rows, a.Columns);

            if (parallel)
            {
                Parallel.For(0, a.Rows, i =>
                {
                    for (int j = 0; j < a.Columns; j++)
                    {
                        result[i, j] = AddValues(a[i, j], b[i, j]);
                    }
                });
            }
            else
            {
                for (int i = 0; i < a.Rows; i++)
                {
                    for (int j = 0; j < a.Columns; j++)
                    {
                        result[i, j] = AddValues(a[i, j], b[i, j]);
                    }
                }
            }

            return result;
        }

        private static Matrix<T> Multiply(Matrix<T> a, Matrix<T> b, bool parallel)
        {
            var result = new Matrix<T>(a.Rows, b.Columns);

            if (parallel)
            {
                Parallel.For(0, a.Rows, i =>
                {
                    for (int j = 0; j < b.Columns; j++)
                    {
                        T sum = default(T);
                        for (int k = 0; k < a.Columns; k++)
                        {
                            sum = AddValues(sum, MultiplyValues(a[i, k], b[k, j]));
                        }
                        result[i, j] = sum;
                    }
                });
            }
            else
            {
                for (int i = 0; i < a.Rows; i++)
                {
                    for (int j = 0; j < b.Columns; j++)
                    {
                        T sum = default(T);
                        for (int k = 0; k < a.Columns; k++)
                        {
                            sum = AddValues(sum, MultiplyValues(a[i, k], b[k, j]));
                        }
                        result[i, j] = sum;
                    }
                }
            }

            return result;
        }

        private static T AddValues(T a, T b)
        {
            return (T)((dynamic)a + (dynamic)b);
        }

        private static T MultiplyValues(T a, T b)
        {
            return (T)((dynamic)a * (dynamic)b);
        }

        // Сохранение в CSV
        public void SaveToCsv(string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            {
                for (int i = 0; i < Rows; i++)
                {
                    var row = new string[Columns];
                    for (int j = 0; j < Columns; j++)
                    {
                        row[j] = data[i, j].ToString();
                    }
                    writer.WriteLine(string.Join(",", row));
                }
            }
        }

        public override string ToString()
        {
            var lines = new string[Rows];
            for (int i = 0; i < Rows; i++)
            {
                var row = new string[Columns];
                for (int j = 0; j < Columns; j++)
                {
                    row[j] = data[i, j].ToString();
                }
                lines[i] = string.Join("\t", row);
            }
            return string.Join(Environment.NewLine, lines);
        }
    }
}
