using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Calculator.Tests
{
    [TestClass]
    public class CalcTests
    {
        [TestMethod]
        public void Sqrt_100_10returned()
        {
            int a = 100, expected = 10;
            Calc calc = new Calc();
            int actual = calc.Sqrt(a);
            // Assert.AreEqual(expected, acutal);
            // Assert.IsNull(a, "Не пустое");
            // Assert.Fail();
            // Assert.Inconclusive();
            // StringAssert.Contains("Никита чем-то занят", " занят");
            StringAssert.EndsWith("Никита чем-то занят", "Никита чем-тозанят");
        }
    }
}
