using MatrixLibrary;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Xml.XPath;

namespace MatrixCalculator
{
    public partial class MainWindow : Window
    {
        private dynamic matrixA;
        private dynamic matrixB;
        private dynamic matrixC;
        private ObservableCollection<MatrixCell> matrixACells;
        private ObservableCollection<MatrixCell> matrixBCells;
        private ObservableCollection<MatrixCell> matrixCCells;
        private int matrixSize;

        public MainWindow()
        {
            InitializeComponent();
            matrixACells = new ObservableCollection<MatrixCell>();
            matrixBCells = new ObservableCollection<MatrixCell>();
            matrixCCells = new ObservableCollection<MatrixCell>();

            matrixAControl.ItemsSource = matrixACells;
            matrixBControl.ItemsSource = matrixBCells;
            matrixCControl.ItemsSource = matrixCCells;
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtSize.Text, out matrixSize) || matrixSize <= 0)
            {
                MessageBox.Show("Введите корректный размер матрицы (положительное число)");
                return;
            }

            GenerateRandomMatrices(matrixSize);
        }

        private void GenerateRandomMatrices(int size)
        {
            Random rand = new Random();
            string dataType = ((ComboBoxItem)cmbDataType.SelectedItem).Content.ToString();

            // Генерация матриц с использованием делегата
            if (dataType == "int")
            {
                matrixA = Matrix<int>.Generate(size, size, (i, j) => rand.Next(1, 100));
                matrixB = Matrix<int>.Generate(size, size, (i, j) => rand.Next(1, 100));
            }
            else if (dataType == "float")
            {
                matrixA = Matrix<float>.Generate(size, size, (i, j) => (float)(rand.NextDouble() * 100));
                matrixB = Matrix<float>.Generate(size, size, (i, j) => (float)(rand.NextDouble() * 100));
            }
            else // double
            {
                matrixA = Matrix<double>.Generate(size, size, (i, j) => Math.Round(rand.NextDouble() * 100, 2));
                matrixB = Matrix<double>.Generate(size, size, (i, j) => Math.Round(rand.NextDouble() * 100, 2));
            }

            UpdateMatrixControls();
        }

        private void UpdateMatrixControls()
        {
            if (matrixA == null || matrixB == null) return;

            // Обновляем ItemsPanelTemplate для правильного отображения сетки
            UpdateItemsPanel(matrixAControl, matrixA.Rows, matrixA.Columns);
            UpdateItemsPanel(matrixBControl, matrixB.Rows, matrixB.Columns);
            UpdateItemsPanel(matrixCControl, matrixA.Rows, matrixB.Columns);

            // Заполняем ячейки матрицы A
            matrixACells.Clear();
            for (int i = 0; i < matrixA.Rows; i++)
            {
                for (int j = 0; j < matrixA.Columns; j++)
                {
                    matrixACells.Add(new MatrixCell
                    {
                        Value = matrixA[i, j].ToString(),
                        Row = i,
                        Column = j
                    });
                }
            }

            // Заполняем ячейки матрицы B
            matrixBCells.Clear();
            for (int i = 0; i < matrixB.Rows; i++)
            {
                for (int j = 0; j < matrixB.Columns; j++)
                {
                    matrixBCells.Add(new MatrixCell
                    {
                        Value = matrixB[i, j].ToString(),
                        Row = i,
                        Column = j
                    });
                }
            }

            // Очищаем матрицу результата
            matrixCCells.Clear();
            for (int i = 0; i < matrixA.Rows; i++)
            {
                for (int j = 0; j < matrixB.Columns; j++)
                {
                    matrixCCells.Add(new MatrixCell
                    {
                        Value = "",
                        Row = i,
                        Column = j
                    });
                }
            }

            lblTime.Text = "Время выполнения: ";
        }

        private void UpdateItemsPanel(ItemsControl control, int rows, int columns)
        {
            var uniformGrid = new UniformGrid();
            uniformGrid.Columns = columns;
            control.ItemsPanel = new ItemsPanelTemplate();
            control.ItemsPanel.VisualTree = new FrameworkElementFactory(typeof(UniformGrid));
            control.ItemsPanel.VisualTree.SetValue(UniformGrid.ColumnsProperty, columns);
        }

        private void UpdateMatricesFromUI()
        {
            if (matrixA == null || matrixB == null) return;

            string dataType = ((ComboBoxItem)cmbDataType.SelectedItem).Content.ToString();

            // Обновляем матрицу A из UI
            foreach (var cell in matrixACells)
            {
                try
                {
                    if (dataType == "int" && int.TryParse(cell.Value, out int intValue))
                        matrixA[cell.Row, cell.Column] = intValue;
                    else if (dataType == "float" && float.TryParse(cell.Value, out float floatValue))
                        matrixA[cell.Row, cell.Column] = floatValue;
                    else if (dataType == "double" && double.TryParse(cell.Value, out double doubleValue))
                        matrixA[cell.Row, cell.Column] = doubleValue;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка в данных матрицы A: {ex.Message}");
                    return;
                }
            }

            // Обновляем матрицу B из UI
            foreach (var cell in matrixBCells)
            {
                try
                {
                    if (dataType == "int" && int.TryParse(cell.Value, out int intValue))
                        matrixB[cell.Row, cell.Column] = intValue;
                    else if (dataType == "float" && float.TryParse(cell.Value, out float floatValue))
                        matrixB[cell.Row, cell.Column] = floatValue;
                    else if (dataType == "double" && double.TryParse(cell.Value, out double doubleValue))
                        matrixB[cell.Row, cell.Column] = doubleValue;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка в данных матрицы B: {ex.Message}");
                    return;
                }
            }
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            if (matrixA == null || matrixB == null)
            {
                MessageBox.Show("Сначала сгенерируйте матрицы");
                return;
            }

            try
            {
                // Обновляем матрицы из UI
                UpdateMatricesFromUI();

                var stopwatch = Stopwatch.StartNew();

                // Выполняем выбранную операцию
                string operation = ((ComboBoxItem)cmbOperation.SelectedItem).Content.ToString();
                string calculationType = ((ComboBoxItem)cmbCalculationType.SelectedItem).Content.ToString();

                if (operation == "Сложение")
                {
                    if (calculationType == "Параллельно")
                        matrixC = CallGenericMethod("AddParallel", matrixA, matrixB);
                    else
                        matrixC = matrixA + matrixB;
                }
                else // Умножение
                {
                    if (calculationType == "Параллельно")
                        matrixC = CallGenericMethod("MultiplyParallel", matrixA, matrixB);
                    else
                        matrixC = matrixA * matrixB;
                }

                stopwatch.Stop();

                // Обновляем результат
                UpdateResultMatrix();

                // Показываем время выполнения
                lblTime.Text = $"Время выполнения: {stopwatch.ElapsedMilliseconds} мс";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при вычислении: {ex.Message}");
            }
        }

        private dynamic CallGenericMethod(string methodName, dynamic a, dynamic b)
        {
            var method = typeof(Matrix<>).MakeGenericType(a.GetType().GetGenericArguments()[0])
                         .GetMethod(methodName);
            return method.Invoke(null, new object[] { a, b });
        }

        private void UpdateResultMatrix()
        {
            if (matrixC == null) return;

            // Обновляем ItemsPanel для результата
            UpdateItemsPanel(matrixCControl, matrixC.Rows, matrixC.Columns);

            // Заполняем ячейки результата
            matrixCCells.Clear();
            for (int i = 0; i < matrixC.Rows; i++)
            {
                for (int j = 0; j < matrixC.Columns; j++)
                {
                    matrixCCells.Add(new MatrixCell
                    {
                        Value = matrixC[i, j].ToString(),
                        Row = i,
                        Column = j
                    });
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (matrixC == null)
            {
                MessageBox.Show("Сначала выполните расчет");
                return;
            }

            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FilterIndex = 1,
                RestoreDirectory = true,
                FileName = "matrix_result.csv"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    matrixC.SaveToCsv(saveDialog.FileName);
                    MessageBox.Show($"Матрица успешно сохранена в файл: {saveDialog.FileName}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
                }
            }
        }
    }
}
