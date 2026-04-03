using System;
using System.Windows;

namespace Lineyrav
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(InputA.Text, out double a) ||
                !double.TryParse(InputB.Text, out double b) ||
                !double.TryParse(InputC.Text, out double c))
            {
                MessageBox.Show("Пожалуйста, введите корректные числа.");
                return;
            }

            string resultText;
            if (LinearBtn.IsChecked == true)
                resultText = SolveLinear(a, b, 0);
            else
                resultText = SolveQuadratic(a, b, c);

            MessageBox.Show(resultText, "Результат");
        }

        /// <summary>
        /// Решает линейное уравнение вида ax + b = c.
        /// </summary>
        /// <param name="a">Коэффициент при x (множитель).</param>
        /// <param name="b">Свободный член в левой части уравнения.</param>
        /// <param name="c">Значение в правой части уравнения (результат суммы).</param>
        /// <returns>Строка с результатом: значение x, сообщение об отсутствии решений или о бесконечном их количестве.</returns>


        public static string SolveLinear(double a, double b, double c)
        {
            if (a == 0)
                return (b == c) ? "X — любое число" : "Решений нет";

            double x = (c - b) / a;
            return $"x = {x}";
        }

        /// <summary>
        /// Решает квадратное уравнение вида ax² + bx + c = 0.
        /// </summary>
        /// <param name="a">Коэффициент при x² (старший коэффициент).</param>
        /// <param name="b">Коэффициент при x (второй коэффициент).</param>
        /// <param name="c">Свободный член.</param>
        /// <returns>Строка с дискриминантом и корнями (x1, x2), либо уведомление об их отсутствии или вырождении уравнения.</returns>


        public static string SolveQuadratic(double a, double b, double c)
        {
            if (a == 0)
            {
                if (b != 0) return $"Это не квадратное! x = {-c / b}";
                return (c == 0) ? "X — любое число" : "Решений нет";
            }

            double D = Math.Pow(b, 2) - 4 * a * c;

            if (D > 0)
            {
                double x1 = (-b + Math.Sqrt(D)) / (2 * a);
                double x2 = (-b - Math.Sqrt(D)) / (2 * a);
                return $"D = {D}; x1 = {x1}; x2 = {x2}";
            }
            else if (D == 0)
            {
                return $"D = 0; x = {-b / (2 * a)}";
            }
            else
            {
                return $"D = {D}. Корней нет среди действительных чисел.";
            }
        }
    }
}
