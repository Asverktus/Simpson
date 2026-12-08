using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Simpson
{
  public static class GraphRenderer
  {
    private const int VisualElements = 12;

    public static void Draw(
        Graphics graphics,
        Rectangle area,
        Func<double, double> function,
        double a,
        double b,
        string methodName = null,
        int subintervals = 0)
    {
      if (graphics == null || function == null ||
          area.Width <= 0 || area.Height <= 0 ||
          double.IsNaN(a) || double.IsNaN(b) ||
          double.IsInfinity(a) || double.IsInfinity(b) ||
          a == b)
      {
        return;
      }

      GraphicsState state = graphics.Save();

      try
      {
        graphics.SetClip(area);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle plot = new Rectangle(
            area.Left + 45,
            area.Top + 15,
            area.Width - 60,
            area.Height - 45
        );

        if (plot.Width <= 0 || plot.Height <= 0)
          return;

        // Определяем диапазон значений функции.
        double minY = 0;
        double maxY = 0;

        const int samples = 500;

        for (int i = 0; i <= samples; i++)
        {
          double x = a + (b - a) * i / samples;

          if (TryEvaluate(function, x, out double y))
          {
            minY = Math.Min(minY, y);
            maxY = Math.Max(maxY, y);
          }
        }

        if (Math.Abs(maxY - minY) < 0.000001)
        {
          minY -= 1;
          maxY += 1;
        }

        double padding = (maxY - minY) * 0.15;
        minY -= padding;
        maxY += padding;

        float MapX(double x)
        {
          return plot.Left +
              (float)((x - a) / (b - a) * plot.Width);
        }

        float MapY(double y)
        {
          return plot.Bottom -
              (float)((y - minY) / (maxY - minY) * plot.Height);
        }

        float zeroY = MapY(0);

        DrawGrid(graphics, plot, minY, maxY);

        // Сначала отображаем выбранный метод.
        if (subintervals > 0)
        {
          switch (methodName)
          {
            case "Прямоугольники":
              DrawRectangles(
                  graphics, function, a, b,
                  subintervals, MapX, MapY, zeroY
              );
              break;

            case "Трапеции":
              DrawTrapezoids(
                  graphics, function, a, b,
                  subintervals, MapX, MapY, zeroY
              );
              break;

            case "Симпсона":
              DrawSimpson(
                  graphics, function, a, b,
                  subintervals, MapX, MapY, zeroY
              );
              break;
          }
        }

        // Исходная функция всегда рисуется последней,
        // поэтому остаётся поверх фигур метода.
        DrawFunction(
            graphics, function, a, b,
            samples, MapX, MapY
        );

        DrawAxes(graphics, plot, zeroY, a, b, minY, maxY);
      }
      finally
      {
        graphics.Restore(state);
      }
    }

    private static void DrawRectangles(
        Graphics graphics,
        Func<double, double> function,
        double a,
        double b,
        int n,
        Func<double, float> mapX,
        Func<double, float> mapY,
        float zeroY)
    {
      int visibleN = Math.Min(n, VisualElements);

      double h = (b - a) / visibleN;

      using (Brush fill = new SolidBrush(
          Color.FromArgb(65, 40, 150, 85)))
      using (Pen border = new Pen(
          Color.FromArgb(210, 25, 115, 65), 1.5f))
      {
        for (int i = 0; i < visibleN; i++)
        {
          double x1 = a + i * h;
          double x2 = a + (i + 1) * h;
          double middle = (x1 + x2) / 2.0;

          if (!TryEvaluate(function, middle, out double y))
            continue;

          float left = mapX(x1);
          float right = mapX(x2);
          float top = mapY(y);

          RectangleF rectangle = new RectangleF(
              left,
              Math.Min(top, zeroY),
              Math.Max(1, right - left),
              Math.Max(1, Math.Abs(zeroY - top))
          );

          graphics.FillRectangle(fill, rectangle);
          graphics.DrawRectangle(
              border,
              rectangle.X,
              rectangle.Y,
              rectangle.Width,
              rectangle.Height
          );
        }
      }
    }

    private static void DrawTrapezoids(
        Graphics graphics,
        Func<double, double> function,
        double a,
        double b,
        int n,
        Func<double, float> mapX,
        Func<double, float> mapY,
        float zeroY)
    {
      int visibleN = Math.Min(n, VisualElements);

      double h = (b - a) / visibleN;

      using (Brush fill = new SolidBrush(
          Color.FromArgb(65, 235, 155, 45)))
      using (Pen topPen = new Pen(
          Color.FromArgb(230, 190, 105, 15), 2f))
      using (Pen sidePen = new Pen(
          Color.FromArgb(150, 190, 105, 15), 1f))
      {
        for (int i = 0; i < visibleN; i++)
        {
          double x1 = a + i * h;
          double x2 = a + (i + 1) * h;

          if (!TryEvaluate(function, x1, out double y1) ||
              !TryEvaluate(function, x2, out double y2))
          {
            continue;
          }

          PointF p1 = new PointF(mapX(x1), mapY(y1));
          PointF p2 = new PointF(mapX(x2), mapY(y2));
          PointF p3 = new PointF(mapX(x2), zeroY);
          PointF p4 = new PointF(mapX(x1), zeroY);

          PointF[] polygon = { p1, p2, p3, p4 };

          graphics.FillPolygon(fill, polygon);

          // Верхняя наклонная сторона трапеции.
          graphics.DrawLine(topPen, p1, p2);

          // Боковые стороны.
          graphics.DrawLine(sidePen, p1, p4);
          graphics.DrawLine(sidePen, p2, p3);
        }
      }
    }

    private static void DrawSimpson(
        Graphics graphics,
        Func<double, double> function,
        double a,
        double b,
        int n,
        Func<double, float> mapX,
        Func<double, float> mapY,
        float zeroY)
    {
      // Для Симпсона требуется чётное число подынтервалов.
      int visibleN = Math.Min(n, VisualElements);
      visibleN -= visibleN % 2;

      if (visibleN < 2)
        return;

      int pairs = visibleN / 2;
      double h = (b - a) / visibleN;

      using (Brush fill = new SolidBrush(
          Color.FromArgb(65, 245, 165, 35)))
      using (Pen curvePen = new Pen(
          Color.FromArgb(240, 190, 95, 10), 2.5f))
      using (Pen verticalPen = new Pen(
          Color.FromArgb(145, 190, 105, 15), 1f))
      using (Brush pointBrush = new SolidBrush(
          Color.FromArgb(220, 150, 65, 5)))
      {
        for (int i = 0; i < pairs; i++)
        {
          double x0 = a + i * 2 * h;
          double xm = x0 + h;
          double x2 = x0 + 2 * h;

          if (!TryEvaluate(function, x0, out double y0) ||
              !TryEvaluate(function, xm, out double ym) ||
              !TryEvaluate(function, x2, out double y2))
          {
            continue;
          }

          List<PointF> curve = new List<PointF>();

          const int curveSamples = 24;

          for (int j = 0; j <= curveSamples; j++)
          {
            double t = -1.0 + 2.0 * j / curveSamples;

            // Квадратичная интерполяция Лагранжа.
            double y =
                y0 * t * (t - 1.0) / 2.0 +
                ym * (1.0 - t * t) +
                y2 * t * (t + 1.0) / 2.0;

            double x = xm + t * h;

            curve.Add(new PointF(
                mapX(x),
                mapY(y)
            ));
          }

          // Заливаем область под параболой.
          List<PointF> polygon = new List<PointF>(curve);

          polygon.Add(new PointF(mapX(x2), zeroY));
          polygon.Add(new PointF(mapX(x0), zeroY));

          graphics.FillPolygon(fill, polygon.ToArray());

          // Рисуем параболическую дугу поверх заливки.
          graphics.DrawLines(curvePen, curve.ToArray());

          // Границы пары подынтервалов.
          graphics.DrawLine(
              verticalPen,
              mapX(x0), mapY(y0),
              mapX(x0), zeroY
          );

          graphics.DrawLine(
              verticalPen,
              mapX(x2), mapY(y2),
              mapX(x2), zeroY
          );

          // Три точки, через которые проходит парабола.
          DrawPoint(graphics, pointBrush, mapX(x0), mapY(y0));
          DrawPoint(graphics, pointBrush, mapX(xm), mapY(ym));
          DrawPoint(graphics, pointBrush, mapX(x2), mapY(y2));
        }
      }
    }

    private static void DrawPoint(
        Graphics graphics,
        Brush brush,
        float x,
        float y)
    {
      graphics.FillEllipse(
          brush,
          x - 3,
          y - 3,
          6,
          6
      );
    }

    private static void DrawFunction(
        Graphics graphics,
        Func<double, double> function,
        double a,
        double b,
        int samples,
        Func<double, float> mapX,
        Func<double, float> mapY)
    {
      using (Pen pen = new Pen(
          Color.FromArgb(30, 90, 210), 2.5f))
      {
        List<PointF> segment = new List<PointF>();

        for (int i = 0; i <= samples; i++)
        {
          double x = a + (b - a) * i / samples;

          if (TryEvaluate(function, x, out double y))
          {
            segment.Add(new PointF(mapX(x), mapY(y)));
          }
          else
          {
            if (segment.Count >= 2)
              graphics.DrawLines(pen, segment.ToArray());

            segment.Clear();
          }
        }

        if (segment.Count >= 2)
          graphics.DrawLines(pen, segment.ToArray());
      }
    }

    private static void DrawGrid(
        Graphics graphics,
        Rectangle plot,
        double minY,
        double maxY)
    {
      using (Pen pen = new Pen(Color.FromArgb(225, 225, 225), 1))
      {
        for (int i = 0; i <= 5; i++)
        {
          float y = plot.Top + plot.Height * i / 5f;

          graphics.DrawLine(
              pen,
              plot.Left,
              y,
              plot.Right,
              y
          );
        }

        for (int i = 0; i <= 10; i++)
        {
          float x = plot.Left + plot.Width * i / 10f;

          graphics.DrawLine(
              pen,
              x,
              plot.Top,
              x,
              plot.Bottom
          );
        }
      }
    }

    private static void DrawAxes(
        Graphics graphics,
        Rectangle plot,
        float zeroY,
        double a,
        double b,
        double minY,
        double maxY)
    {
      using (Pen pen = new Pen(Color.Gray, 1.2f))
      using (Font font = new Font("Segoe UI", 8))
      using (Brush brush = new SolidBrush(Color.DimGray))
      {
        graphics.DrawLine(
            pen,
            plot.Left,
            zeroY,
            plot.Right,
            zeroY
        );

        graphics.DrawLine(
            pen,
            plot.Left,
            plot.Top,
            plot.Left,
            plot.Bottom
        );

        graphics.DrawString(
            a.ToString("0.##"),
            font,
            brush,
            plot.Left - 8,
            plot.Bottom + 5
        );

        graphics.DrawString(
            b.ToString("0.##"),
            font,
            brush,
            plot.Right - 10,
            plot.Bottom + 5
        );

        graphics.DrawString(
            maxY.ToString("0.##"),
            font,
            brush,
            2,
            plot.Top
        );

        graphics.DrawString(
            minY.ToString("0.##"),
            font,
            brush,
            2,
            plot.Bottom - 12
        );
      }
    }

    private static bool TryEvaluate(
        Func<double, double> function,
        double x,
        out double y)
    {
      y = 0;

      try
      {
        y = function(x);

        return !double.IsNaN(y) &&
               !double.IsInfinity(y);
      }
      catch
      {
        return false;
      }
    }
  }
}