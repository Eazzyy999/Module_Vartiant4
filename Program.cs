using System;

namespace Module
{
    class Hyperplane
    {
        protected double a0, a1, a2, a3, a4;

        public void SetCoefficients(double a0, double a1, double a2, double a3, double a4)
        {
            this.a0 = a0;
            this.a1 = a1;
            this.a2 = a2;
            this.a3 = a3;
            this.a4 = a4;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Рівняння гіперплощини: {a4}*x4 + {a3}*x3 + {a2}*x2 + {a1}*x1 + {a0} = 0");
        }

        public bool ContainsPoint(double x1, double x2, double x3, double x4)
        {
            double result = a4 * x4 + a3 * x3 + a2 * x2 + a1 * x1 + a0;
            return Math.Abs(result) < 1e-6;
        }
    }

    class Line : Hyperplane
    {
        public void SetCoefficients(double a0, double a1, double a2)
        {
            base.SetCoefficients(a0, a1, a2, 0, 0);
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Рівняння прямої: {a1}*x + {a2}*y + {a0} = 0");
        }

        public bool ContainsPoint(double x, double y)
        {
            return base.ContainsPoint(x, y, 0, 0);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Hyperplane hp = new Hyperplane();
            hp.SetCoefficients(4, -3, 2, 1, 3);  
            hp.PrintInfo();

            Console.WriteLine("Введіть координати 4-вимірного простору x1, x2, x3, x4:");
            double x1 = double.Parse(Console.ReadLine());
            double x2 = double.Parse(Console.ReadLine());
            double x3 = double.Parse(Console.ReadLine());
            double x4 = double.Parse(Console.ReadLine());

            Console.WriteLine($"Точка: ({x1}, {x2}, {x3}, {x4})");

            if (hp.ContainsPoint(x1, x2, x3, x4))
                Console.WriteLine("Задана точка належить гіперплощині.");
            else
                Console.WriteLine("Точка НЕ належить гіперплощині.");

            Line line = new Line();
            line.SetCoefficients(-5, 2, 3);   
            line.PrintInfo();

            Console.WriteLine("Введіть координати x, y:");
            double x = double.Parse(Console.ReadLine());
            double y = double.Parse(Console.ReadLine());

            if (line.ContainsPoint(x, y))
                Console.WriteLine("Точка належить прямій.");
            else
                Console.WriteLine("Точка НЕ належить прямій.");

        }
    }
}