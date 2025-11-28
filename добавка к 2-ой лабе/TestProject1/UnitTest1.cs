using Xunit;
using MatrixLibrary;

namespace MatrixLibrary.Tests
{
    public class MatrixTests
    {
        // Тест 1: Создание матрицы и проверка размеров
        [Test]
        public void CreateMatrix_ValidSize_ShouldSetCorrectDimensions()
        {
            // Arrange & Act
            var matrix = new Matrix<int>(3, 4);

            // Assert
            Assert.Equal(3, matrix.Rows);
            Assert.Equal(4, matrix.Columns);
        }

        // Тест 2: Создание матрицы с невалидным размером
        [Test]
        public void CreateMatrix_InvalidSize_ShouldThrowException()
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() => new Matrix<double>(-1, 5));
            Assert.Throws<ArgumentException>(() => new Matrix<double>(2, 0));
        }

        // Тест 3: Доступ к элементам через индексатор
        [Test]
        public void Indexer_GetSetElements_ShouldWorkCorrectly()
        {
            // Arrange
            var matrix = new Matrix<int>(2, 2);

            // Act
            matrix[0, 0] = 5;
            matrix[1, 1] = 10;

            // Assert
            Assert.Equal(5, matrix[0, 0]);
            Assert.Equal(10, matrix[1, 1]);
            Assert.Equal(0, matrix[0, 1]); // Значение по умолчанию
        }

        // Тест 4: Генерация матрицы с использованием делегата
        [Test]
        public void Generate_WithDelegate_ShouldCreateCorrectMatrix()
        {
            // Arrange
            Func<int, int, int> generator = (i, j) => i * 10 + j;

            // Act
            var matrix = Matrix<int>.Generate(2, 3, generator);

            // Assert
            Assert.Equal(0, matrix[0, 0]);
            Assert.Equal(1, matrix[0, 1]);
            Assert.Equal(2, matrix[0, 2]);
            Assert.Equal(10, matrix[1, 0]);
            Assert.Equal(11, matrix[1, 1]);
            Assert.Equal(12, matrix[1, 2]);
        }

        // Тест 5: Сложение матриц (последовательно)
        [Test]
        public void AddMatrices_Sequential_ShouldReturnCorrectResult()
        {
            // Arrange
            var matrixA = new Matrix<int>(2, 2);
            var matrixB = new Matrix<int>(2, 2);

            matrixA[0, 0] = 1; matrixA[0, 1] = 2;
            matrixA[1, 0] = 3; matrixA[1, 1] = 4;

            matrixB[0, 0] = 5; matrixB[0, 1] = 6;
            matrixB[1, 0] = 7; matrixB[1, 1] = 8;

            // Act
            var result = matrixA + matrixB;

            // Assert
            Assert.Equal(6, result[0, 0]);
            Assert.Equal(8, result[0, 1]);
            Assert.Equal(10, result[1, 0]);
            Assert.Equal(12, result[1, 1]);
        }

        // Тест 6: Умножение матриц (последовательно)
        [Test]
        public void MultiplyMatrices_Sequential_ShouldReturnCorrectResult()
        {
            // Arrange
            var matrixA = new Matrix<int>(2, 3);
            var matrixB = new Matrix<int>(3, 2);

            matrixA[0, 0] = 1; matrixA[0, 1] = 2; matrixA[0, 2] = 3;
            matrixA[1, 0] = 4; matrixA[1, 1] = 5; matrixA[1, 2] = 6;

            matrixB[0, 0] = 7; matrixB[0, 1] = 8;
            matrixB[1, 0] = 9; matrixB[1, 1] = 10;
            matrixB[2, 0] = 11; matrixB[2, 1] = 12;

            // Act
            var result = matrixA * matrixB;

            // Assert
            Assert.Equal(58, result[0, 0]);  // 1*7 + 2*9 + 3*11 = 7 + 18 + 33 = 58
            Assert.Equal(64, result[0, 1]);  // 1*8 + 2*10 + 3*12 = 8 + 20 + 36 = 64
            Assert.Equal(139, result[1, 0]); // 4*7 + 5*9 + 6*11 = 28 + 45 + 66 = 139
            Assert.Equal(154, result[1, 1]); // 4*8 + 5*10 + 6*12 = 32 + 50 + 72 = 154
        }

        // Тест 7: Параллельное сложение матриц
        [Test]
        public void AddMatrices_Parallel_ShouldReturnSameResultAsSequential()
        {
            // Arrange
            var matrixA = Matrix<double>.Generate(100, 100, (i, j) => i + j);
            var matrixB = Matrix<double>.Generate(100, 100, (i, j) => i * j);

            // Act
            var sequentialResult = matrixA + matrixB;
            var parallelResult = Matrix<double>.AddParallel(matrixA, matrixB);

            // Assert
            for (int i = 0; i < 100; i++)
            {
                for (int j = 0; j < 100; j++)
                {
                    Assert.Equal(sequentialResult[i, j], parallelResult[i, j]);
                }
            }
        }

        // Тест 8: Параллельное умножение матриц
        [Test]
        public void MultiplyMatrices_Parallel_ShouldReturnSameResultAsSequential()
        {
            // Arrange
            var matrixA = Matrix<double>.Generate(50, 40, (i, j) => i + j);
            var matrixB = Matrix<double>.Generate(40, 30, (i, j) => i * j);

            // Act
            var sequentialResult = matrixA * matrixB;
            var parallelResult = Matrix<double>.MultiplyParallel(matrixA, matrixB);

            // Assert
            for (int i = 0; i < 50; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    Assert.Equal(sequentialResult[i, j], parallelResult[i, j]);
                }
            }
        }

        // Тест 9: Сложение матриц разных размеров должно бросать исключение
        [Test]
        public void AddMatrices_DifferentSizes_ShouldThrowException()
        {
            // Arrange
            var matrixA = new Matrix<int>(2, 3);
            var matrixB = new Matrix<int>(3, 2);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => matrixA + matrixB);
        }

        // Тест 10: Умножение несовместимых матриц должно бросать исключение
        [Test]
        public void MultiplyMatrices_IncompatibleSizes_ShouldThrowException()
        {
            // Arrange
            var matrixA = new Matrix<int>(2, 3);
            var matrixB = new Matrix<int>(4, 2); // Столбцов A (3) != строкам B (4)

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => matrixA * matrixB);
        }

        // Тест 11: Сохранение матрицы в CSV
        [Test]
        public void SaveToCsv_ShouldCreateValidFile()
        {
            // Arrange
            var matrix = new Matrix<int>(2, 2);
            matrix[0, 0] = 1; matrix[0, 1] = 2;
            matrix[1, 0] = 3; matrix[1, 1] = 4;

            string filePath = "test_matrix.csv";

            try
            {
                // Act
                matrix.SaveToCsv(filePath);

                // Assert
                Assert.True(File.Exists(filePath));

                var lines = File.ReadAllLines(filePath);
                Assert.Equal(2, lines.Length);
                Assert.Equal("1,2", lines[0]);
                Assert.Equal("3,4", lines[1]);
            }
            finally
            {
                // Cleanup
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }
        }

        // Тест 12: Работа с разными типами данных (int, double, float)
        [Test]
        public void Matrix_WithDifferentDataTypes_ShouldWorkCorrectly()
        {
            // Arrange & Act
            var intMatrix = new Matrix<int>(2, 2);
            var doubleMatrix = new Matrix<double>(2, 2);
            var floatMatrix = new Matrix<float>(2, 2);

            intMatrix[0, 0] = 5;
            doubleMatrix[0, 0] = 3.14;
            floatMatrix[0, 0] = 2.5f;

            // Assert
            Assert.Equal(5, intMatrix[0, 0]);
            Assert.Equal(3.14, doubleMatrix[0, 0]);
            Assert.Equal(2.5f, floatMatrix[0, 0]);
        }
    }
}
