using System;
using System.Collections.Generic;
using System.Windows;

namespace Lab12
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnRun_Click(object sender, RoutedEventArgs e)
        {
            txtOutput.Text = Lab12Demo.RunDemo();
        }
    }

    public class Lab12Demo
    {
        public static string RunDemo()
        {
            string output = "";
            try
            {
                IGraphicObject[] shapes = new IGraphicObject[6];

                shapes[0] = new MyPoint(3, 4);
                shapes[1] = new MyColoredLine(0, 0, 10, 10, "Red");

                MyPolyLine poly = new MyPolyLine(1, 1, 5, 5);
                poly.PointsList.Add(new MyPoint(7, 2));
                shapes[2] = poly;

                for (int i = 0; i < 3; i++)
                {
                    shapes[i + 3] = (IGraphicObject)((ICloneable)shapes[i]).Clone();
                }

                ((MyPoint)shapes[3]).X = -5;
                ((MyColoredLine)shapes[4]).Color = "Blue";

                output += "--- МАСИВ ДО СОРТУВАННЯ ---\n";
                foreach (var shape in shapes)
                {
                    output += shape.GetInfo() + "\n";
                }

                Array.Sort(shapes);

                output += "\n--- МАСИВ ПІСЛЯ СОРТУВАННЯ (за збільшенням метрики) ---\n";
                foreach (var shape in shapes)
                {
                    output += shape.GetInfo() + "\n";
                }
            }
            catch (Exception ex)
            {
                output += $"\n[ПОМИЛКА ВИКОНАННЯ]: {ex.Message}";
            }

            return output;
        }
    }

    public interface IGraphicObject
    {
        string GetInfo();
        double GetSortMetric();
    }

    public class MyPoint : IGraphicObject, ICloneable, IComparable
    {
        public double X { get; set; }
        public double Y { get; set; }

        public MyPoint(double x = 0, double y = 0)
        {
            X = x;
            Y = y;
        }

        public virtual string GetInfo()
        {
            return $"Point: ({X}, {Y}) [Метрика: {GetSortMetric()}]";
        }

        public virtual double GetSortMetric()
        {
            return X + Y;
        }

        public virtual object Clone()
        {
            return this.MemberwiseClone();
        }

        public virtual int CompareTo(object obj)
        {
            if (obj == null) return 1;

            if (obj is IGraphicObject other)
            {
                return this.GetSortMetric().CompareTo(other.GetSortMetric());
            }
            throw new ArgumentException("Об'єкт не підтримує інтерфейс IGraphicObject");
        }
    }

    public class MyColoredPoint : MyPoint
    {
        public string Color { get; set; }

        public MyColoredPoint(double x = 0, double y = 0, string color = "Black") : base(x, y)
        {
            Color = color;
        }

        public override string GetInfo()
        {
            return $"ColoredPoint: ({X}, {Y}), Color: {Color} [Метрика: {GetSortMetric()}]";
        }
    }

    public class MyLine : MyPoint
    {
        public double X2 { get; set; }
        public double Y2 { get; set; }

        public MyLine(double x1 = 0, double y1 = 0, double x2 = 0, double y2 = 0) : base(x1, y1)
        {
            X2 = x2;
            Y2 = y2;
        }

        public override string GetInfo()
        {
            return $"Line: ({X}, {Y}) -> ({X2}, {Y2}) [Метрика: {GetSortMetric()}]";
        }

        public override double GetSortMetric()
        {
            return base.GetSortMetric() + X2 + Y2;
        }
    }

    public class MyColoredLine : MyLine
    {
        public string Color { get; set; }

        public MyColoredLine(double x1 = 0, double y1 = 0, double x2 = 0, double y2 = 0, string color = "Black") : base(x1, y1, x2, y2)
        {
            Color = color;
        }

        public override string GetInfo()
        {
            return $"ColoredLine: ({X}, {Y}) -> ({X2}, {Y2}), Color: {Color} [Метрика: {GetSortMetric()}]";
        }
    }

    public class MyPolyLine : MyLine
    {
        public List<MyPoint> PointsList { get; set; }

        public MyPolyLine(double x1 = 0, double y1 = 0, double x2 = 0, double y2 = 0) : base(x1, y1, x2, y2)
        {
            PointsList = new List<MyPoint>();
        }

        public override string GetInfo()
        {
            string res = $"PolyLine: ({X}, {Y}) -> ({X2}, {Y2})";
            foreach (var pt in PointsList) res += $" -> ({pt.X}, {pt.Y})";
            return res + $" [Метрика: {GetSortMetric()}]";
        }

        public override double GetSortMetric()
        {
            double metric = base.GetSortMetric();
            foreach (var pt in PointsList) metric += pt.GetSortMetric();
            return metric;
        }

        public override object Clone()
        {
            MyPolyLine clone = (MyPolyLine)this.MemberwiseClone();
            clone.PointsList = new List<MyPoint>();
            foreach (var pt in this.PointsList)
            {
                clone.PointsList.Add((MyPoint)pt.Clone());
            }
            return clone;
        }
    }
}