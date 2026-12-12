using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace Stub.Tests
{
    [TestClass]
    public class FileManagerTests
    {
        [TestMethod]
        public void FindAmountFiles_FromSizeToSize_AreAssert()
        {
            FileManager fm = new FileManager();
            List<Interval> list = fm.FindAmountFiles(1024, 5120);
            int actual = list.Count, expected = 3;
            Assert.AreEqual(expected, actual);
        }
    }
}