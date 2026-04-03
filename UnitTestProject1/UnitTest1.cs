using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lineyrav;

namespace LineyravTests
{
    [TestClass]
    public class SolverTests
    {
        #region Тесты линейных уравнений (SolveLinear)

        [TestMethod]
        public void Linear_StandardCase()
        {
            // 2x + 4 = 0 => x = -2
            Assert.AreEqual("x = -2", MainWindow.SolveLinear(2, 4, 0));
        }

        [TestMethod]
        public void Linear_AIsZero_NoSolution()
        {
            // 0x + 5 = 0 => Решений нет
            Assert.AreEqual("Решений нет", MainWindow.SolveLinear(0, 5, 0));
        }

        [TestMethod]
        public void Linear_AAndBAreZero_InfiniteSolutions()
        {
            // 0x + 0 = 0 => Любое число
            Assert.AreEqual("X — любое число", MainWindow.SolveLinear(0, 0, 0));
        }

        [TestMethod]
        public void Linear_WithCValue()
        {
            // 2x + 4 = 10 => 2x = 6 => x = 3
            Assert.AreEqual("x = 3", MainWindow.SolveLinear(2, 4, 10));
        }

        [TestMethod]
        public void Linear_FractionalNumbers()
        {
            // 0.5x + 1 = 0 => x = -2
            Assert.AreEqual("x = -2", MainWindow.SolveLinear(0.5, 1, 0));
        }

        #endregion

        #region Тесты квадратных уравнений (SolveQuadratic)

        [TestMethod]
        public void Quadratic_TwoRoots_PositiveD()
        {
            // x^2 - 5x + 6 = 0 => D=1, x1=3, x2=2
            string result = MainWindow.SolveQuadratic(1, -5, 6);
            Assert.IsTrue(result.Contains("x1 = 3") && result.Contains("x2 = 2"), $"Получено: {result}");
        }

        [TestMethod]
        public void Quadratic_OneRoot_ZeroD()
        {
            // x^2 - 4x + 4 = 0 => D=0, x=2
            Assert.AreEqual("D = 0; x = 2", MainWindow.SolveQuadratic(1, -4, 4));
        }

        [TestMethod]
        public void Quadratic_NoRoots_NegativeD()
        {
            // x^2 + 0x + 10 = 0 => D = -40
            string result = MainWindow.SolveQuadratic(1, 0, 10);
            Assert.IsTrue(result.Contains("Корней нет"), $"Получено: {result}");
        }

        [TestMethod]
        public void Quadratic_AIsZero_BecomesLinear()
        {
            // 0x^2 + 2x + 4 = 0 => x = -2
            Assert.AreEqual("Это не квадратное! x = -2", MainWindow.SolveQuadratic(0, 2, 4));
        }

        [TestMethod]
        public void Quadratic_AAndBAreZero_AnyX()
        {
            // 0x^2 + 0x + 0 = 0
            Assert.AreEqual("X — любое число", MainWindow.SolveQuadratic(0, 0, 0));
        }

        [TestMethod]
        public void Quadratic_AAndBAreZero_NoSolution()
        {
            // 0x^2 + 0x + 5 = 0
            Assert.AreEqual("Решений нет", MainWindow.SolveQuadratic(0, 0, 5));
        }

        [TestMethod]
        public void Quadratic_NegativeA_TwoRoots()
        {
            // -1x^2 + 5x - 4 = 0 => D=9, x1=1, x2=4
            string result = MainWindow.SolveQuadratic(-1, 5, -4);
            Assert.IsTrue(result.Contains("x1 = 1") && result.Contains("x2 = 4"));
        }

        #endregion

        #region Тесты на экстремальные значения

        [TestMethod]
        public void Test_LargeNumbers()
        {
            // Проверка, что double справляется с большими числами
            string result = MainWindow.SolveLinear(1000000, 2000000, 0);
            Assert.AreEqual("x = -2", result);
        }

        #endregion
    }
}
