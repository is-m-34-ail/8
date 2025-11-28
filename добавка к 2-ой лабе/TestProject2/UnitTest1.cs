using System;
using System.IO;
using NUnit.Framework;
using MatrixLibrary;

namespace MatrixLibrary.Tests
{
    [TestFixture]
    public class MatrixTests
    {
        // Тест 1: Создание матрицы и проверка размеров
        [Test]
        public void CreateMatrix_ValidSize_ShouldSetCorrectDimensions()
        {
            
            var matrix = new Matrix<int>(3, 4);

            
            Assert.That(matrix.Rows, Is.EqualTo(3));
            Assert.That(matrix.Columns, Is.EqualTo(4));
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
            
            var matrix = new Matrix<int>(2, 2);

            
            matrix[0, 0] = 5;
            matrix[1, 1] = 10;

            
            Assert.That(matrix[0, 0], Is.EqualTo(5));
            Assert.That(matrix[1, 1], Is.EqualTo(10));
            Assert.That(matrix[0, 1], Is.EqualTo(0)); // Значение по умолчанию
        }

        // Тест 4: Генерация матрицы с использованием делегата
        [Test]
        public void Generate_WithDelegate_ShouldCreateCorrectMatrix()
        {
            
            Func<int, int, int> generator = (i, j) => i * 10 + j;

            
            var matrix = Matrix<int>.Generate(2, 3, generator);

            
            Assert.That(matrix[0, 0], Is.EqualTo(0));
            Assert.That(matrix[0, 1], Is.EqualTo(1));
            Assert.That(matrix[0, 2], Is.EqualTo(2));
            Assert.That(matrix[1, 0], Is.EqualTo(10));
            Assert.That(matrix[1, 1], Is.EqualTo(11));
            Assert.That(matrix[1, 2], Is.EqualTo(12));
        }

        // Тест 5: Сложение матриц (последовательно)
        [Test]
        public void AddMatrices_Sequential_ShouldReturnCorrectResult()
        {
            
            var matrixA = new Matrix<int>(2, 2);
            var matrixB = new Matrix<int>(2, 2);

            matrixA[0, 0] = 1; matrixA[0, 1] = 2;
            matrixA[1, 0] = 3; matrixA[1, 1] = 4;

            matrixB[0, 0] = 5; matrixB[0, 1] = 6;
            matrixB[1, 0] = 7; matrixB[1, 1] = 8;

            
            var result = matrixA + matrixB;

            
            Assert.That(result[0, 0], Is.EqualTo(6));
            Assert.That(result[0, 1], Is.EqualTo(8));
            Assert.That(result[1, 0], Is.EqualTo(10));
            Assert.That(result[1, 1], Is.EqualTo(12));
        }

        // Тест 6: Умножение матриц (последовательно)
        [Test]
        public void MultiplyMatrices_Sequential_ShouldReturnCorrectResult()
        {
            
            var matrixA = new Matrix<int>(2, 3);
            var matrixB = new Matrix<int>(3, 2);

            matrixA[0, 0] = 1; matrixA[0, 1] = 2; matrixA[0, 2] = 3;
            matrixA[1, 0] = 4; matrixA[1, 1] = 5; matrixA[1, 2] = 6;

            matrixB[0, 0] = 7; matrixB[0, 1] = 8;
            matrixB[1, 0] = 9; matrixB[1, 1] = 10;
            matrixB[2, 0] = 11; matrixB[2, 1] = 12;

            
            var result = matrixA * matrixB;

            
            Assert.That(result[0, 0], Is.EqualTo(58));   
            Assert.That(result[0, 1], Is.EqualTo(64));   
            Assert.That(result[1, 0], Is.EqualTo(139));  
            Assert.That(result[1, 1], Is.EqualTo(154));  
        }

        // Тест 7: Параллельное сложение матриц
        [Test]
        public void AddMatrices_Parallel_ShouldReturnSameResultAsSequential()
        {
            
            var matrixA = Matrix<double>.Generate(10, 10, (i, j) => i + j);
            var matrixB = Matrix<double>.Generate(10, 10, (i, j) => i * j);

            
            var sequentialResult = matrixA + matrixB;
            var parallelResult = Matrix<double>.AddParallel(matrixA, matrixB);

            
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    Assert.That(parallelResult[i, j], Is.EqualTo(sequentialResult[i, j]));
                }
            }
        }

        // Тест 8: Параллельное умножение матриц
        [Test]
        public void MultiplyMatrices_Parallel_ShouldReturnSameResultAsSequential()
        {
           
            var matrixA = Matrix<double>.Generate(5, 4, (i, j) => i + j);
            var matrixB = Matrix<double>.Generate(4, 3, (i, j) => i * j);

            
            var sequentialResult = matrixA * matrixB;
            var parallelResult = Matrix<double>.MultiplyParallel(matrixA, matrixB);

            
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Assert.That(parallelResult[i, j], Is.EqualTo(sequentialResult[i, j]));
                }
            }
        }

        // Тест 9: Сложение матриц разных размеров должно бросать исключение
        [Test]
        public void AddMatrices_DifferentSizes_ShouldThrowException()
        {
            
            var matrixA = new Matrix<int>(2, 3);
            var matrixB = new Matrix<int>(3, 2);

            
            Assert.Throws<InvalidOperationException>(() =>
            {
                var result = matrixA + matrixB;
            });
        }

        // Тест 10: Умножение несовместимых матриц должно бросать исключение
        [Test]
        public void MultiplyMatrices_IncompatibleSizes_ShouldThrowException()
        {
            
            var matrixA = new Matrix<int>(2, 3);
            var matrixB = new Matrix<int>(4, 2);

            
            Assert.Throws<InvalidOperationException>(() =>
            {
                var result = matrixA * matrixB;
            });
        }
    }
}