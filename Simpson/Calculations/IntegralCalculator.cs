using System;
using Simpson;

namespace Simpson
{
  public static class IntegralCalculator
  {
    private const int MaxSubintervals = 65536;

    // Метод средних прямоугольников.
    public static IntegralResult RectangleMethod(
        Func<double, double> function,
        double a,
        double b,
        double epsilon)
    {
      return Calculate(
          function, a, b, epsilon,
          CompositeRectangle,
          2,
          1
      );
    }

    // Метод трапеций.
    public static IntegralResult TrapezoidMethod(
        Func<double, double> function,
        double a,
        double b,
        double epsilon)
    {
      return Calculate(
          function, a, b, epsilon,
          CompositeTrapezoid,
          2,
          1
      );
    }

    // Метод парабол (Симпсона).
    public static IntegralResult SimpsonMethod(
        Func<double, double> function,
        double a,
        double b,
        double epsilon)
    {
      return Calculate(
          function, a, b, epsilon,
          CompositeSimpson,
          4,
          2
      );
    }

    // Общий алгоритм автоматического подбора разбиений.
    private static IntegralResult Calculate(
        Func<double, double> function,
        double a,
        double b,
        double epsilon,
        Func<Func<double, double>, double, double, int, double> method,
        int order,
        int initialN)
    {
      if (function == null)
        throw new ArgumentNullException(nameof(function));

      if (double.IsNaN(a) || double.IsInfinity(a) ||
          double.IsNaN(b) || double.IsInfinity(b))
        throw new ArgumentException(
            "Границы интегрирования должны быть конечными числами."
        );

      if (double.IsNaN(epsilon) ||
          double.IsInfinity(epsilon) ||
          epsilon <= 0)
        throw new ArgumentException(
            "Точность должна быть положительным числом."
        );

      if (a == b)
      {
        return new IntegralResult
        {
          Value = 0,
          Subintervals = initialN,
          EstimatedError = 0
        };
      }

      var result = new IntegralResult();

      int n = initialN;
      double previousValue = method(function, a, b, n);

      result.History.Add(new CalculationStep
      {
        Iteration = 1,
        Subintervals = n,
        Value = previousValue,
        EstimatedError = null
      });

      for (int iteration = 2; iteration <= 30; iteration++)
      {
        if (n > MaxSubintervals / 2)
          throw new InvalidOperationException(
              "Не удалось достичь заданной точности. " +
              "Превышено максимальное количество разбиений."
          );

        n *= 2;

        double currentValue = method(function, a, b, n);

        double error = Math.Abs(
            currentValue - previousValue
        ) / (Math.Pow(2, order) - 1);

        result.History.Add(new CalculationStep
        {
          Iteration = iteration,
          Subintervals = n,
          Value = currentValue,
          EstimatedError = error
        });

        if (error <= epsilon)
        {
          result.Value = currentValue;
          result.Subintervals = n;
          result.EstimatedError = error;

          return result;
        }

        previousValue = currentValue;
      }

      throw new InvalidOperationException(
          "Не удалось достичь заданной точности " +
          "за допустимое количество итераций."
      );
    }

    // Составная формула средних прямоугольников.
    private static double CompositeRectangle(
        Func<double, double> function,
        double a,
        double b,
        int n)
    {
      double h = (b - a) / n;
      double sum = 0;

      for (int i = 0; i < n; i++)
      {
        double x = a + (i + 0.5) * h;
        sum += function(x);
      }

      return sum * h;
    }

    // Составная формула трапеций.
    private static double CompositeTrapezoid(
        Func<double, double> function,
        double a,
        double b,
        int n)
    {
      double h = (b - a) / n;

      double sum =
          (function(a) + function(b)) / 2.0;

      for (int i = 1; i < n; i++)
      {
        double x = a + i * h;
        sum += function(x);
      }

      return sum * h;
    }

    // Составная формула Симпсона.
    private static double CompositeSimpson(
        Func<double, double> function,
        double a,
        double b,
        int n)
    {
      double h = (b - a) / n;

      double sum = function(a) + function(b);

      for (int i = 1; i < n; i++)
      {
        double x = a + i * h;

        if (i % 2 == 0)
          sum += 2 * function(x);
        else
          sum += 4 * function(x);
      }

      return sum * h / 3.0;
    }
  }
}