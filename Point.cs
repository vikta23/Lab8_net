public class Point
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Y_cikl { get; set; }
    public double Y_rek { get; set; }

    public Point(double x, double y, double y_cikl, double y_rek)
    {
        X = x;
        Y = y;
        Y_cikl = y_cikl;
        Y_rek = y_rek;
    }
}