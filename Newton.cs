using System;
using System.Globalization;

class Program
{
    // Диагональ треугольника разностей: d[k] = f[x0,...,xk]
    // Пересчёт справа налево: на каждой ступени используются ещё не переделанные числа,
    // поэтому столбик y превращается в диагональ прямо в массиве, без отдельной таблицы.
    static double[] Diagonal(double[] xs, double[] ys)
    {
        int n = xs.Length;
        double[] d = (double[])ys.Clone();
        for (int k = 0; k < n - 1; k++)
            for (int i = n - 1; i > k; i--)              // ступень за ступенью
                d[i] = (d[i] - d[i - 1]) / (xs[i] - xs[i - k - 1]);
        return d;                                        // d[k] = f[x0,...,xk]
    }

    // Сборка P(x) по форме Ньютона: слагаемое d[k] умножается на растущее произведение (x-x0)...(x-xk-1)
    static double Newton(double[] xs, double[] d, double x)
    {
        double p = 0, w = 1;
        for (int k = 0; k < d.Length; k++)
        {
            p += d[k] * w;                               // слагаемое с d[k]
            w *= (x - xs[k]);                            // произведение растёт
        }
        return p;
    }

    // Достройка диагонали новой точкой. Старые разности НЕ пересчитываются:
    // новая разность — это добавка (yNew - P(xNew)) / ((xNew-x0)...(xNew-x(n-1))),
    // где P — многочлен по СТАРЫМ узлам. Форма Ньютона устроена так, что добавление
    // точки меняет только последний коэффициент — весь старый треугольник остаётся
    // в силе. Именно поэтому таблица, растущая точка за точкой, не пересчитывается
    // заново: каждый новый замер добавляет ровно одну разность, O(n) вместо O(n^2).
    static double[] AddPoint(double[] xs, double[] d, double xNew, double yNew)
    {                                                    // пришла новая точка
        double p = 0, w = 1;                             // старый P(xNew) и произведение
        for (int k = 0; k < d.Length; k++)
        {
            p += d[k] * w;
            w *= (xNew - xs[k]);                         // по всем старым узлам
        }
        double[] nd = new double[d.Length + 1];
        Array.Copy(d, nd, d.Length);
        nd[d.Length] = (yNew - p) / w;                   // новая разность — добавка
        return nd;
    }

    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        // Задание 1: первый прогон, таблица лекции
        Console.WriteLine("=== Задание 1. Первый прогон (1;2),(3;6),(5;4) ===");
        double[] xs1 = { 1, 3, 5 };
        double[] ys1 = { 2, 6, 4 };
        double[] d1 = Diagonal(xs1, ys1);
        Console.WriteLine("диагональ: " + string.Join("; ", d1));
        Console.WriteLine("P(2)=" + Newton(xs1, d1, 2).ToString("F4"));
        Console.WriteLine("P(4)=" + Newton(xs1, d1, 4).ToString("F4"));
        Console.WriteLine("P(6)=" + Newton(xs1, d1, 6).ToString("F4"));

        // Задание 2: проверка узлов
        Console.WriteLine("=== Задание 2. Разности в узлах ===");
        for (int i = 0; i < xs1.Length; i++)
            Console.Write((Newton(xs1, d1, xs1[i]) - ys1[i]).ToString("F4") + (i < xs1.Length - 1 ? "; " : ""));
        Console.WriteLine();

        // Задание 3: наращивание точкой (6;3) — массив узлов тоже растёт
        Console.WriteLine("=== Задание 3. Наращивание (6;3) ===");
        double[] nd3 = AddPoint(xs1, d1, 6, 3);
        Console.WriteLine("новая диагональ: " + string.Join("; ", nd3));
        double[] xs3 = new double[xs1.Length + 1];
        Array.Copy(xs1, xs3, xs1.Length);
        xs3[xs1.Length] = 6;
        Console.Write("P4 в узлах 1,3,5: ");
        Console.Write(Newton(xs3, nd3, 1).ToString("F4") + "; ");
        Console.Write(Newton(xs3, nd3, 3).ToString("F4") + "; ");
        Console.WriteLine(Newton(xs3, nd3, 5).ToString("F4"));
        Console.Write("P4(2), P4(4), P4(6): ");
        Console.Write(Newton(xs3, nd3, 2).ToString("F4") + "; ");
        Console.Write(Newton(xs3, nd3, 4).ToString("F4") + "; ");
        Console.WriteLine(Newton(xs3, nd3, 6).ToString("F4"));

        // Задание 4: второй прогон, старая таблица
        Console.WriteLine("=== Задание 4. Второй прогон (1;3.5),(2;4.6),(4;6.7) ===");
        double[] xs4 = { 1, 2, 4 };
        double[] ys4 = { 3.5, 4.6, 6.7 };
        double[] d4 = Diagonal(xs4, ys4);
        Console.WriteLine("диагональ: " + string.Join("; ", d4));
        Console.WriteLine("P(3)=" + Newton(xs4, d4, 3).ToString("F4"));

        // Эксперимент 1: четвёртая точка (6;9.8)
        Console.WriteLine("=== Эксперимент 1. Четвёртая точка (6;9.8) ===");
        double[] xsE1 = { 1, 2, 4 };
        double[] ysE1 = { 3.5, 4.6, 6.7 };
        double[] dE1 = Diagonal(xsE1, ysE1);
        double[] ndE1 = AddPoint(xsE1, dE1, 6, 9.8);
        Console.WriteLine("4-я разность: " + ndE1[3].ToString("F4"));
        double[] xsE1g = { 1, 2, 4, 6 };
        double[] pts = { 1.5, 3, 3.5, 5 };
        Console.Write("P3: ");
        foreach (double x in pts) Console.Write(Newton(xsE1, dE1, x).ToString("F4") + "; ");
        Console.WriteLine();
        Console.Write("P4: ");
        foreach (double x in pts) Console.Write(Newton(xsE1g, ndE1, x).ToString("F4") + "; ");
        Console.WriteLine();
        Console.WriteLine("P4(6)=" + Newton(xsE1g, ndE1, 6).ToString("F4"));

        // Эксперимент 2: порядок узлов
        Console.WriteLine("=== Эксперимент 2. Порядок узлов {4,1,2} ===");
        double[] xsE2 = { 4, 1, 2 };
        double[] ysE2 = { 6.7, 3.5, 4.6 };
        double[] dE2 = Diagonal(xsE2, ysE2);
        Console.WriteLine("диагональ: " + string.Join("; ", dE2));
        Console.WriteLine("P(3)=" + Newton(xsE2, dE2, 3).ToString("F4"));

        // Эксперимент 3: охота, f(x)=1/(1+x^2), [-5;5]
        Console.WriteLine("=== Эксперимент 3. Охота: f(x)=1/(1+x^2) ===");
        int[] ns = { 5, 7, 9, 11, 13, 15, 17, 19, 21 };
        double a = -5, b = 5;
        double bestN = 0, bestErr = -1, bestX = 0;
        foreach (int n in ns)
        {
            double[] xsH = new double[n];
            double[] ysH = new double[n];
            for (int i = 0; i < n; i++)
            {
                xsH[i] = a + i * (b - a) / (n - 1);
                ysH[i] = 1.0 / (1.0 + xsH[i] * xsH[i]);
            }
            double[] dH = Diagonal(xsH, ysH);
            double maxErr = 0, maxX = 0;
            for (double x = a; x <= b; x += 0.05)
            {
                double fx = 1.0 / (1.0 + x * x);
                double err = Math.Abs(Newton(xsH, dH, x) - fx);
                if (err > maxErr) { maxErr = err; maxX = x; }
            }
            Console.WriteLine("n=" + n + " maxErr=" + maxErr.ToString("F4") + " at x=" + maxX.ToString("F4"));
            if (maxErr > bestErr) { bestErr = maxErr; bestN = n; bestX = maxX; }
        }
        Console.WriteLine("Рекорд доски: n=" + bestN + " maxErr=" + bestErr.ToString("F4") + " at x=" + bestX.ToString("F4"));
    }
}
