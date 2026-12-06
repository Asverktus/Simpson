using System;
using System.Globalization;
using System.Text.RegularExpressions;
using NCalc;

namespace Simpson
{
  public static class FunctionParser
  {
    private static readonly (string Name, string CorrectName)[] FunctionNames =
    {
            ("ceiling", "Ceiling"),
            ("truncate", "Truncate"),
            ("log10", "Log10"),
            ("asin", "Asin"),
            ("acos", "Acos"),
            ("atan", "Atan"),
            ("sqrt", "Sqrt"),
            ("round", "Round"),
            ("floor", "Floor"),
            ("sin", "Sin"),
            ("cos", "Cos"),
            ("tan", "Tan"),
            ("abs", "Abs"),
            ("log", "Log"),
            ("exp", "Exp"),
            ("pow", "Pow"),
            ("max", "Max"),
            ("min", "Min"),
            ("sign", "Sign")
        };

    // Создаёт функцию с заранее подготовленным выражением.
    public static Func<double, double> CreateFunction(string functionText)
    {
      if (string.IsNullOrWhiteSpace(functionText))
        throw new ArgumentException("Функция не может быть пустой.");

      try
      {
        string expressionText = PrepareExpression(functionText);

        // Создаём выражение только один раз.
        var expression = new Expression(expressionText);

        expression.Parameters["pi"] = Math.PI;
        expression.Parameters["e"] = Math.E;

        return x =>
        {
          if (double.IsNaN(x) || double.IsInfinity(x))
            throw new ArgumentException(
                "Аргумент x должен быть конечным числом.");

          try
          {
            expression.Parameters["x"] = x;

            object result = expression.Evaluate();

            double value = Convert.ToDouble(
                result,
                CultureInfo.InvariantCulture);

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
              throw new ArithmeticException(
                  "Функция вернула недопустимое числовое значение.");
            }

            return value;
          }
          catch (Exception ex)
          {
            throw new ArgumentException(
                "Не удалось вычислить функцию. Проверьте запись формулы " +
                "и допустимость значения x.",
                ex);
          }
        };
      }
      catch (Exception ex)
      {
        throw new ArgumentException(
            "Не удалось подготовить формулу. Проверьте её запись.",
            ex);
      }
    }

    // Совместимость с существующими вызовами Evaluate.
    public static double Evaluate(string functionText, double x)
    {
      return CreateFunction(functionText)(x);
    }

    private static string PrepareExpression(string functionText)
    {
      string result = functionText.Trim();

      // Десятичная запятая: 2,5 -> 2.5.
      result = Regex.Replace(result, @"(?<=\d),(?=\d)", ".");

      // Степень: x^2 -> x**2.
      result = result.Replace("^", "**");

      // Приведение названий функций к регистру NCalc.
      foreach (var function in FunctionNames)
      {
        string pattern =
            @"\b" + Regex.Escape(function.Name) + @"\s*(?=\()";

        result = Regex.Replace(
            result,
            pattern,
            function.CorrectName,
            RegexOptions.IgnoreCase);
      }

      result = Regex.Replace(
          result, @"\bx\b", "[x]", RegexOptions.IgnoreCase);

      result = Regex.Replace(
          result, @"\bpi\b", "[pi]", RegexOptions.IgnoreCase);

      result = Regex.Replace(
          result, @"\be\b", "[e]", RegexOptions.IgnoreCase);

      return result;
    }
  }
}