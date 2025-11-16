using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CosSeriesTests
{
    [TestClass]
    public class CosTests
    {
        const double EPS = 0.01;

        [TestMethod]
        public void Cycle_Positive()
        {
            var c = new CosX(1);
            Assert.AreEqual(Math.Cos(1), c.CosX_cycle(), EPS);
        }

        [TestMethod]
        public void Cycle_Negative()
        {
            var c = new CosX(-2);
            Assert.AreEqual(Math.Cos(-2), c.CosX_cycle(), EPS);
        }

        [TestMethod]
        public void Cycle_Zero()
        {
            var c = new CosX(0);
            Assert.AreEqual(1, c.CosX_cycle(), EPS);
        }

        [TestMethod]
        public void Rec_Positive()
        {
            var c = new CosX(1);
            double s = 1;
            c.CosX_rec(1, -1, 2, ref s);
            Assert.AreEqual(Math.Cos(1), s, EPS);
        }

        [TestMethod]
        public void Rec_Negative()
        {
            var s = 1.0;
            var c = new CosX(-1);
            c.CosX_rec(1, -1, 2, ref s);
            Assert.AreEqual(Math.Cos(-1), s, EPS);
        }

        [TestMethod]
        public void Rec_Zero()
        {
            var s = 1.0;
            var c = new CosX(0);
            c.CosX_rec(1, -1, 2, ref s);
            Assert.AreEqual(1, s, EPS);
        }
    }
}