using System;
using System.ComponentModel;

[DisplayName("Cos(x) Calculator")]
[Description("Компонент для обчислення суми ряду cos(x).")]
[DefaultProperty("X")]
public class CosX : Component
{
    double x;
    double sqr;
    double min = 0.001;

    public CosX(double xx)
    {
        X = xx;
    }

    public CosX()
    {
        X = 0;
    }

    [Description("Вхідне значення 'x' для розрахунку cos(x).")]
    [Category("Parameters")]
    [DefaultValue(0.0)]
    public double X
    {
        get => x;
        set
        {
            x = value;
            sqr = x * x;
        }
    }

    public double CosX_cycle()
    {
        double sum = 1, current = 1;
        int n = 2;
        int mul = -1;
        do
        {
            current = current * sqr / (n - 1) / n;
            sum += mul * current;
            mul = -mul;
            n += 2;
        }
        while (Math.Abs(current) > min);
        return sum;
    }

    public void CosX_rec(double current, double mul, double n, ref double sum)
    {
        current = current * sqr / (n - 1) / n;
        sum += mul * current;
        mul = -mul;
        n += 2;
        if (Math.Abs(current) > min)
            CosX_rec(current, mul, n, ref sum);
    }
}