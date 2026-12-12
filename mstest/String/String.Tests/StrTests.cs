using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace String.Tests
{
    [TestClass]
    public class StringTests
    {
        [TestMethod]
        public void Check_Score_5()
        {
            //arrange
            string password = "Password7!";
            int excited = 5;
            //act
            Str str = new Str();
            int result = str.Check(password);
            //assert
            Assert.AreEqual(excited, result);
        }
        [TestMethod]
        public void Check_Score_4()
        {
            //arrange
            string password = "QWertY159";
            int expected = 4;
            //act
            Str str = new Str();
            int result = str.Check(password);
            //assert
            Assert.AreEqual(expected, result);
        }
        [TestMethod]
        public void Check_Score_3()
        {
            //arrange
            string password = "SunnyClouds";
            int expected = 3;
            //act
            Str str = new Str();
            int result = str.Check(password);
            //assert
            Assert.AreEqual(expected, result);
        }
        [TestMethod]
        public void Check_Score_2()
        {
            //arrange
            string password = "helloworld";
            int expected = 2;
            //act
            Str str = new Str();
            int result = str.Check(password);
            //assert
            Assert.AreEqual(expected, result);
        }
        [TestMethod]
        public void Check_Score_1()
        {
            //arrange
            string password = "sky";
            int expected = 1;
            //act
            Str str = new Str();
            int result = str.Check(password);
            //assert
            Assert.AreEqual(expected, result);
        }
        [TestMethod]
        public void Check_Score_0()
        {
            //arrange
            string password = "    "; // два пробела и знак табуляции
            int expected = 0;
            //act
            Str str = new Str();
            int result = str.Check(password);
            //assert
            Assert.AreEqual(expected, result);
        }
    }
}
