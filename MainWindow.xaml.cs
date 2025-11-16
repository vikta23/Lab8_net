using System;
using System.Windows;
using LiveCharts;
using LiveCharts.Wpf;
using CosSeriesLib;

namespace CosSeriesWpf
{
    public partial class MainWindow : Window
    {
        Tabul tab = new Tabul();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Compute_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double xn = double.Parse(StartText.Text);
                double xk = double.Parse(EndText.Text);
                double h = double.Parse(StepText.Text);

                tab.GetList(xn, xk, h);

                GridData.ItemsSource = null;
                GridData.ItemsSource = tab.points;

                Chart.Series.Clear();

                var cyc = new ChartValues<double>();
                var rec = new ChartValues<double>();
                var xs = new string[tab.points.Count];

                int i = 0;
                foreach (var p in tab.points)
                {
                    cyc.Add(p.Y_cikl);
                    rec.Add(p.Y_rek);
                    xs[i] = p.X.ToString("0.00");
                    i++;
                }

                Chart.AxisX.Clear();
                Chart.AxisX.Add(new Axis { Labels = xs, Title = "x" });

                Chart.AxisY.Clear();
                Chart.AxisY.Add(new Axis { Title = "cos(x)" });

                Chart.Series.Add(new LineSeries { Title = "Цикл", Values = cyc });
                Chart.Series.Add(new LineSeries { Title = "Рекурсія", Values = rec });
            }
            catch
            {
                MessageBox.Show("Перевірте введення!");
            }
        }
    }
}