using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace Collection.Tests
{
    [TestClass]
    public class CollectionTests
    {
        static List<double> check_dis_pos;
        static List<double> check_dis_neg;
        static List<double> check_dis_null;
        static List<float> check_proc;

        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
        {
            // положительный дискриминант
            check_dis_pos = new List<double>();
            check_dis_pos.Add(-1);
            check_dis_pos.Add(2.5);
            // отрицательный дискриминант
            check_dis_neg = null;
            // нулевой дискриминант
            check_dis_null = new List<double>();
            check_dis_null.Add(-2);
            // вычисление процента
            check_proc = new List<float>();
            check_proc.Add(9); // число
        }

        [TestMethod]
        public void Discriminant_a2bminus3cminus5_2dot5andminus1returned()
        {
            int a = 2, b = -3, c = -5;
            Wardrobe wardrobe = new Wardrobe();
            List<double> expected = check_dis_pos;
            List<double> actual = wardrobe.Discriminant(a, b, c);
            CollectionAssert.AreEquivalent(expected, actual);
            //CollectionAssert.AreEqual(expected, actual); - проверка ожидаемого и актуального на равенство в связи с его расположением
            //CollectionAssert.IsSubsetOf(expected, actual); - проверка, что элементы коллекции actual входят в коллекцию expected
            //CollectionAssert.IsNotSubsetOf(expected, actual); - проверка, что элементы коллекции actual НЕ входят в коллекцию expected
            //CollectionAssert.AllItemsAreUnique(actual); - проверка коллекции (actual) на уникальность элемента
        }
        [TestMethod]
        public void Discriminant_a1b4c4_minus2returned()
        {
            int a = 1, b = 4, c = 4;
            Wardrobe wardrobe = new Wardrobe(); 
            List<double> expected = check_dis_null;
            List<double> actual = wardrobe.Discriminant(a, b, c);
            CollectionAssert.AreEqual(expected, actual);
        }
        [TestMethod]
        public void Discriminant_a1b4c15_0returned()
        {
            int a = 1, b = 4, c = 15;
            Wardrobe wardrobe = new Wardrobe();
            List<double> expected = check_dis_neg;
            List<double> actual = wardrobe.Discriminant(a, b, c);
            CollectionAssert.AreEqual(expected, actual);
            Assert.IsNotNull(actual, $"Корней нет в уравнении {a}Х²+{b}x+{c}=0 из-за отрицательного дискриминанта");
        }
        [TestMethod]
        public void Procent_50dot3from18dot5procents_9dot25returned()
        {
            Wardrobe wardrobe = new Wardrobe();
            List<float> expected_list = check_proc;
            List<float> actual_list = wardrobe.ProcentOfNumber(50.3f, 18.5f);
            float expected = expected_list[0], actual = actual_list[0], delta = 0.35f;
            Assert.AreEqual(expected, actual, delta);
            CollectionAssert.AreEqual(expected_list, actual_list);
        }
    }
}
