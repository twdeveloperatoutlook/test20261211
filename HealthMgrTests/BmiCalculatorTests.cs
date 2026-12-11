using Microsoft.VisualStudio.TestTools.UnitTesting;
using HealthMgr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthMgr.Tests
{
    [TestClass()]
    public class BmiCalculatorTests
    {
        [TestMethod()]
        public void CalculateTest()
        {
            HealthMgr.BmiCalculator bmi = new HealthMgr.BmiCalculator();
            bmi.Height = 170;
            bmi.Weight = 70;

            var result = bmi.Calculate();

            Assert.AreEqual("24.22", result.ToString("00.00"));
        }

        [DataTestMethod]
        [DataRow(18.49f, "過輕")]
        [DataRow(18.5f, "正常")]
        [DataRow(23.99f, "正常")]
        [DataRow(24f, "過重")]
        [DataRow(26.99f, "過重")]
        [DataRow(27f, "肥胖")]
        public void GetHealthAdviceTest(float bmi, string category)
        {
            StringAssert.Contains(BmiCalculator.GetHealthAdvice(bmi), category);
        }

        [DataTestMethod]
        [DataRow(0f)]
        [DataRow(-1f)]
        [DataRow(float.NaN)]
        [DataRow(float.PositiveInfinity)]
        public void GetHealthAdviceRejectsInvalidBmi(float bmi)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => BmiCalculator.GetHealthAdvice(bmi));
        }
    }
}