using System;
using System.Collections.Generic;
namespace CosSeriesLib
{
    public class Tabul
    {
        public List<Point> points = new List<Point>();

        public void add(Point p) => points.Add(p);

        public void GetList(double xn, double xk, double h)
        {
            points.Clear();
            try
            {
                double x = xn;
                while (x <= xk)
                {
                    double exact = Math.Cos(x);

                    var cos = new CosX(x);
                    double cyc = cos.CosX_cycle();

                    double rec = 1;
                    cos.CosX_rec(1, -1, 2, ref rec);

                    add(new Point(x, exact, cyc, rec));

                    x += h;
                }
            }
            catch { }
        }
    }
}