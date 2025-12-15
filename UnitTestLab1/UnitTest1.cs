using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using AnalaizerClassLibrary;

//m = SYMBOL_UNARY_MINUS
//p = SYMBOL_UNARY_PLUS

namespace UnitTestLab1
{

    [TestClass]
    public class AnalaizerClassTest
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DataSource("System.Data.SqlClient",
        "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TestLab1;Integrated Security=True;Connect Timeout=30;Encrypt=False;",
        "Test_Values",
        DataAccessMethod.Sequential)]
        public void DBReplaceUnaryPlusMinus()
        {
            string input = TestContext.DataRow["input"].ToString();
            string expected = TestContext.DataRow["expected"].ToString();
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input).ToString();
            Assert.AreEqual(expected, actual);
        }


        [TestMethod]
        public void UnaryMinusReplaced()
        {
            //Arrange
            string input = "-5+3";
            string expected = "m5+3";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void UnaryPlusReplaced()
        {
            //Arrange
            string input = "+7-2";
            string expected = "p7-2";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void UnaryMinusInsideBracketsReplaced()
        {
            //Arrange
            string input = "2*(-3)";
            string expected = "2*(m3)";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void UnaryPlusInsideBracketsReplaced()
        {
            //Arrange
            string input = "2*(+4)";
            string expected = "2*(p4)";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void MultipleUnaryOperatorsReplaced()
        {
            //Arrange
            string input = "-5 + (-3) + (+2)";
            string expected = "m5+(m3)+(p2)";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void BinaryOperatorsNotReplaced()
        {
            //Arrange
            string input = "5-3+2";
            string expected = "5-3+2"; // no unary operators
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void UnaryMinusAfterOperatorReplaced()
        {
            //Arrange
            string input = "2*-3";
            string expected = "2*m3";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void UnaryPlusAfterOperatorReplaced()
        {
            //Arrange
            string input = "2*+3";
            string expected = "2*p3";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void UnaryMinusAfterSpaceReplaced()
        {
            //Arrange
            string input = "2 * - 3";
            string expected = "2*m3";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void UnaryPlusAfterSpaceReplaced()
        {
            //Arrange
            string input = "2 * + 3";
            string expected = "2*p3";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void DoubleUnaryMinusReplaced()
        {
            //Arrange
            string input = "--3";
            string expected = "-m3";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void DoubleUnaryPlusReplaced()
        {
            //Arrange
            string input = "++3";
            string expected = "+p3";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void DoubleBracketsUnaryMinusReplaced()
        {
            //Arrange
            string input = "2+(-(-4))";
            string expected = "2+(m(m4))";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void MixedUnaryBinary()
        {
            //Arrange
            string input = "-(2+3)-(-4)";
            string expected = "m(2+3)-(m4)";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ManyBrackets()
        {
            //Arrange
            string input = "((((-1))))";
            string expected = "((((m1))))";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void EmptyString()
        {
            //Arrange
            string input = "";
            string expected = "";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void NestedUnaryMix()
        {
            //Arrange
            string input = "-(+(-(+5)))";
            string expected = "m(p(m(p5)))";
            //Actual
            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(input);
            //Assert
            Assert.AreEqual(expected, actual);
        }
    }
}
