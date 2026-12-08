using System;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simpson
{
  public partial class Form1 : Form
  {
    private TextBox textBoxFunction;
    private TextBox textBoxA;
    private TextBox textBoxB;
    private TextBox textBoxEpsilon;

    private CheckBox checkBoxRectangles;
    private CheckBox checkBoxTrapezoids;
    private CheckBox checkBoxSimpson;

    private Label labelRectanglesResult;
    private Label labelRectanglesN;
    private Label labelTrapezoidsResult;
    private Label labelTrapezoidsN;
    private Label labelSimpsonResult;
    private Label labelSimpsonN;

    private Panel panelGraph;
    private DataGridView dataGridViewHistory;

    private ComboBox comboBoxGraphMethod;
    private Button buttonCalculate;
    private Button buttonGenerate;
    private Button buttonClear;

    private Func<double, double> currentFunction;
    private double currentA;
    private double currentB;
    private bool isCalculating;

    private IntegralResult rectangleResult;
    private IntegralResult trapezoidResult;
    private IntegralResult simpsonResult;

    private static readonly Random random = new Random();

    public Form1()
    {
      InitializeComponent();

      BuildInterface();

      Text = "Метод Симпсона — численное интегрирование";
      StartPosition = FormStartPosition.CenterScreen;
      MinimumSize = new Size(850, 650);
      Size = new Size(1200, 850);
    }

    // Весь интерфейс создаётся здесь.
    // Form1.Designer.cs остаётся стандартным файлом Visual Studio.
    private void BuildInterface()
    {
      var root = new TableLayoutPanel
      {
        Dock = DockStyle.Fill,
        ColumnCount = 1,
        RowCount = 4,
        Padding = new Padding(10, 35, 10, 58)
      };

      root.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
      root.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
      root.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
      root.RowStyles.Add(new RowStyle(SizeType.Percent, 42));

      Controls.Add(root);

      // Ввод исходных данных.
      var inputGroup = new GroupBox
      {
        Text = "Исходные данные",
        Dock = DockStyle.Fill,
        Padding = new Padding(10)
      };

      var inputFlow = new FlowLayoutPanel
      {
        Dock = DockStyle.Fill,
        WrapContents = true,
        AutoScroll = true
      };

      textBoxFunction = CreateInput("sin(x) + x^2", 220);
      textBoxA = CreateInput("0", 100);
      textBoxB = CreateInput("3.14", 100);
      textBoxEpsilon = CreateInput("0.001", 100);

      inputFlow.Controls.Add(CreateInputGroup("Функция f(x)", textBoxFunction));
      inputFlow.Controls.Add(CreateInputGroup("Левая граница a", textBoxA));
      inputFlow.Controls.Add(CreateInputGroup("Правая граница b", textBoxB));
      inputFlow.Controls.Add(CreateInputGroup("Точность ε", textBoxEpsilon));

      inputGroup.Controls.Add(inputFlow);
      root.Controls.Add(inputGroup, 0, 0);

      // Выбор методов.
      var methodsGroup = new GroupBox
      {
        Text = "Методы интегрирования",
        Dock = DockStyle.Fill
      };

      var methodsFlow = new FlowLayoutPanel
      {
        Dock = DockStyle.Fill,
        Padding = new Padding(10),
        WrapContents = false
      };

      checkBoxRectangles = new CheckBox
      {
        Text = "Метод прямоугольников",
        Checked = true,
        AutoSize = true,
        Margin = new Padding(10)
      };

      checkBoxTrapezoids = new CheckBox
      {
        Text = "Метод трапеций",
        Checked = true,
        AutoSize = true,
        Margin = new Padding(10)
      };

      checkBoxSimpson = new CheckBox
      {
        Text = "Метод Симпсона",
        Checked = true,
        AutoSize = true,
        Margin = new Padding(10)
      };

      methodsFlow.Controls.Add(checkBoxRectangles);
      methodsFlow.Controls.Add(checkBoxTrapezoids);
      methodsFlow.Controls.Add(checkBoxSimpson);

      methodsGroup.Controls.Add(methodsFlow);
      root.Controls.Add(methodsGroup, 0, 1);

      // Центральная область: график и результаты.
      var center = new TableLayoutPanel
      {
        Dock = DockStyle.Fill,
        ColumnCount = 2,
        RowCount = 1
      };

      center.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
      center.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

      var graphGroup = new GroupBox
      {
        Text = "График функции",
        Dock = DockStyle.Fill,
        Padding = new Padding(8)
      };

      var graphLayout = new TableLayoutPanel
      {
        Dock = DockStyle.Fill,
        ColumnCount = 1,
        RowCount = 2
      };

      graphLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
      graphLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

      comboBoxGraphMethod = new ComboBox
      {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 220,
        Margin = new Padding(5)
      };

      comboBoxGraphMethod.Items.AddRange(new object[]
{
    "Метод прямоугольников",
    "Метод трапеций",
    "Метод Симпсона"
});

      comboBoxGraphMethod.SelectedIndex = 0;
      comboBoxGraphMethod.SelectedIndexChanged +=
          (_, _) => panelGraph.Invalidate();

      panelGraph = new Panel
      {
        Dock = DockStyle.Fill,
        BackColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle
      };

      panelGraph.Paint += PanelGraph_Paint;

      graphLayout.Controls.Add(comboBoxGraphMethod, 0, 0);
      graphLayout.Controls.Add(panelGraph, 0, 1);
      graphGroup.Controls.Add(graphLayout);

      var resultsGroup = new GroupBox
      {
        Text = "Результаты вычислений",
        Dock = DockStyle.Fill,
        Padding = new Padding(10)
      };

      var resultsFlow = new FlowLayoutPanel
      {
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        AutoScroll = true,
        Padding = new Padding(5)
      };

      labelRectanglesResult = CreateResultLabel();
      labelRectanglesN = CreateResultLabel();
      labelTrapezoidsResult = CreateResultLabel();
      labelTrapezoidsN = CreateResultLabel();
      labelSimpsonResult = CreateResultLabel();
      labelSimpsonN = CreateResultLabel();

      resultsFlow.Controls.Add(CreateResultGroup(
          "Метод прямоугольников",
          labelRectanglesResult,
          labelRectanglesN));

      resultsFlow.Controls.Add(CreateResultGroup(
          "Метод трапеций",
          labelTrapezoidsResult,
          labelTrapezoidsN));

      resultsFlow.Controls.Add(CreateResultGroup(
          "Метод Симпсона",
          labelSimpsonResult,
          labelSimpsonN));

      resultsGroup.Controls.Add(resultsFlow);

      center.Controls.Add(graphGroup, 0, 0);
      center.Controls.Add(resultsGroup, 1, 0);
      root.Controls.Add(center, 0, 2);

      // История вычислений.
      var historyGroup = new GroupBox
      {
        Text = "История вычислений",
        Dock = DockStyle.Fill,
        Padding = new Padding(8)
      };

      dataGridViewHistory = new DataGridView
      {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect
      };

      dataGridViewHistory.Columns.Add("method", "Метод");
      dataGridViewHistory.Columns.Add("result", "Значение интеграла");
      dataGridViewHistory.Columns.Add("n", "Разбиения");
      dataGridViewHistory.Columns.Add("epsilon", "Точность");

      historyGroup.Controls.Add(dataGridViewHistory);
      root.Controls.Add(historyGroup, 0, 3);

      // Кнопки и меню.
      var menu = new MenuStrip();

      var fileMenu = new ToolStripMenuItem("Файл");
      var exitItem = new ToolStripMenuItem("Выход");
      exitItem.Click += (_, _) => Close();
      fileMenu.DropDownItems.Add(exitItem);

      var helpMenu = new ToolStripMenuItem("Справка");
      var aboutItem = new ToolStripMenuItem("О программе");
      aboutItem.Click += (_, _) =>
          MessageBox.Show(
              "Программа для численного вычисления определённых интегралов.",
              "О программе",
              MessageBoxButtons.OK,
              MessageBoxIcon.Information);

      helpMenu.DropDownItems.Add(aboutItem);
      menu.Items.AddRange(new ToolStripItem[] { fileMenu, helpMenu });

      MainMenuStrip = menu;
      Controls.Add(menu);
      menu.BringToFront();

      var buttons = new FlowLayoutPanel
      {
        Dock = DockStyle.Bottom,
        Height = 48,
        FlowDirection = FlowDirection.RightToLeft,
        Padding = new Padding(5)
      };

      buttonCalculate = new Button
      {
        Text = "Рассчитать",
        Width = 130,
        Height = 32
      };

      buttonGenerate = new Button
      {
        Text = "Случайные данные",
        Width = 150,
        Height = 32
      };

      buttonClear = new Button
      {
        Text = "Очистить",
        Width = 100,
        Height = 32
      };

      buttonCalculate.Click += async (_, _) => await CalculateAsync();
      buttonGenerate.Click += (_, _) => GenerateData();
      buttonClear.Click += (_, _) => ClearData();

      buttons.Controls.Add(buttonCalculate);
      buttons.Controls.Add(buttonGenerate);
      buttons.Controls.Add(buttonClear);

      Controls.Add(buttons);
      buttons.BringToFront();

      ResetResults();
    }

    private static TextBox CreateInput(string value, int width)
    {
      return new TextBox
      {
        Text = value,
        Width = width,
        Font = new Font("Segoe UI", 10)
      };
    }

    private static Control CreateInputGroup(string caption, TextBox input)
    {
      var panel = new Panel
      {
        Width = input.Width + 12,
        Height = 65,
        Margin = new Padding(5)
      };

      var label = new Label
      {
        Text = caption,
        Dock = DockStyle.Top,
        Height = 25
      };

      input.Location = new Point(0, 27);

      panel.Controls.Add(input);
      panel.Controls.Add(label);

      return panel;
    }

    private static Label CreateResultLabel()
    {
      return new Label
      {
        Text = "—",
        AutoSize = true,
        Font = new Font("Segoe UI", 9)
      };
    }

    private static Control CreateResultGroup(
        string title,
        Label result,
        Label n)
    {
      var group = new GroupBox
      {
        Text = title,
        Width = 330,
        Height = 85,
        Margin = new Padding(3)
      };

      result.Location = new Point(10, 25);
      n.Location = new Point(10, 50);

      group.Controls.Add(result);
      group.Controls.Add(n);

      return group;
    }

    private async Task CalculateAsync()
    {
      if (isCalculating)
        return;

      if (!TryReadInput(
          out Func<double, double> function,
          out double a,
          out double b,
          out double epsilon))
        return;

      dataGridViewHistory.Rows.Clear();

      bool calculateRectangles = checkBoxRectangles.Checked;
      bool calculateTrapezoids = checkBoxTrapezoids.Checked;
      bool calculateSimpson = checkBoxSimpson.Checked;

      if (!calculateRectangles &&
          !calculateTrapezoids &&
          !calculateSimpson)
      {
        MessageBox.Show("Выбери хотя бы один метод.");
        return;
      }

      isCalculating = true;
      buttonCalculate.Enabled = false;

      currentFunction = function;
      currentA = a;
      currentB = b;

      rectangleResult = null;
      trapezoidResult = null;
      simpsonResult = null;

      ResetResults();
      panelGraph.Invalidate();

      try
      {
        IntegralResult newRectangleResult = null;
        IntegralResult newTrapezoidResult = null;
        IntegralResult newSimpsonResult = null;

        await Task.Run(() =>
        {
          if (calculateRectangles)
          {
            newRectangleResult =
                IntegralCalculator.RectangleMethod(
                    function, a, b, epsilon);
          }

          if (calculateTrapezoids)
          {
            newTrapezoidResult =
                IntegralCalculator.TrapezoidMethod(
                    function, a, b, epsilon);
          }

          if (calculateSimpson)
          {
            newSimpsonResult =
                IntegralCalculator.SimpsonMethod(
                    function, a, b, epsilon);
          }
        });

        rectangleResult = newRectangleResult;
        trapezoidResult = newTrapezoidResult;
        simpsonResult = newSimpsonResult;

        if (rectangleResult != null)
        {
          labelRectanglesResult.Text =
              $"Интеграл: {rectangleResult.Value:G12}";

          labelRectanglesN.Text =
              $"Количество разбиений: {rectangleResult.Subintervals}";

          dataGridViewHistory.Rows.Add(
              "Прямоугольников",
              rectangleResult.Value,
              rectangleResult.Subintervals,
              epsilon);
        }

        if (trapezoidResult != null)
        {
          labelTrapezoidsResult.Text =
              $"Интеграл: {trapezoidResult.Value:G12}";

          labelTrapezoidsN.Text =
              $"Количество разбиений: {trapezoidResult.Subintervals}";

          dataGridViewHistory.Rows.Add(
              "Трапеций",
              trapezoidResult.Value,
              trapezoidResult.Subintervals,
              epsilon);
        }

        if (simpsonResult != null)
        {
          labelSimpsonResult.Text =
              $"Интеграл: {simpsonResult.Value:G12}";

          labelSimpsonN.Text =
              $"Количество разбиений: {simpsonResult.Subintervals}";

          dataGridViewHistory.Rows.Add(
              "Симпсона",
              simpsonResult.Value,
              simpsonResult.Subintervals,
              epsilon);
        }

        panelGraph.Invalidate();
      }
      catch (Exception ex)
      {
        MessageBox.Show(
            ex.Message,
            "Ошибка вычисления",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
      }
      finally
      {
        isCalculating = false;
        buttonCalculate.Enabled = true;
      }
    }

    private bool TryReadInput(
        out Func<double, double> function,
        out double a,
        out double b,
        out double epsilon)
    {
      function = null;
      a = b = epsilon = 0;

      if (!TryParseNumber(textBoxA.Text, out a) ||
          !TryParseNumber(textBoxB.Text, out b) ||
          !TryParseNumber(textBoxEpsilon.Text, out epsilon))
      {
        MessageBox.Show("Проверь числовые значения границ и точности.");
        return false;
      }

      if (a >= b)
      {
        MessageBox.Show("Левая граница должна быть меньше правой.");
        return false;
      }

      if (epsilon <= 0)
      {
        MessageBox.Show("Точность должна быть положительной.");
        return false;
      }

      try
      {
        function = FunctionParser.CreateFunction(textBoxFunction.Text);
        return true;
      }
      catch (Exception ex)
      {
        MessageBox.Show("Ошибка в функции: " + ex.Message);
        return false;
      }
    }

    private static bool TryParseNumber(string value, out double result)
    {
      value = value.Trim().Replace(',', '.');

      return double.TryParse(
          value,
          NumberStyles.Float,
          CultureInfo.InvariantCulture,
          out result);
    }

    private void PanelGraph_Paint(object sender, PaintEventArgs e)
    {
      if (currentFunction == null || currentA >= currentB)
        return;

      Graphics g = e.Graphics;
      g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

      Rectangle plot = new Rectangle(
          55,
          15,
          Math.Max(50, panelGraph.ClientSize.Width - 75),
          Math.Max(50, panelGraph.ClientSize.Height - 55));

      const int samples = 500;

      double yMin = 0;
      double yMax = 0;

      // Определяем диапазон значений функции.
      for (int i = 0; i <= samples; i++)
      {
        double x = currentA + (currentB - currentA) * i / samples;

        try
        {
          double y = currentFunction(x);

          if (double.IsNaN(y) || double.IsInfinity(y))
            continue;

          yMin = Math.Min(yMin, y);
          yMax = Math.Max(yMax, y);
        }
        catch
        {
          // Пропускаем точки, в которых функция не определена.
        }
      }

      if (Math.Abs(yMax - yMin) < 0.000001)
      {
        yMin -= 1;
        yMax += 1;
      }

      double padding = (yMax - yMin) * 0.12;
      yMin -= padding;
      yMax += padding;

      DrawGrid(g, plot, yMin, yMax);

      // Рисуем только выбранный метод.
      switch (comboBoxGraphMethod.SelectedIndex)
      {
        case 0:
          DrawRectangles(g, plot, yMin, yMax, rectangleResult);
          break;

        case 1:
          DrawTrapezoids(g, plot, yMin, yMax, trapezoidResult);
          break;

        case 2:
          DrawSimpson(g, plot, yMin, yMax, simpsonResult);
          break;
      }

      // Поверх приближения рисуем исходную функцию.
      using (Pen functionPen = new Pen(Color.DarkBlue, 2))
      {
        PointF? previous = null;

        for (int i = 0; i <= samples; i++)
        {
          double x = currentA + (currentB - currentA) * i / samples;

          try
          {
            double y = currentFunction(x);

            if (double.IsNaN(y) || double.IsInfinity(y))
            {
              previous = null;
              continue;
            }

            PointF point = new PointF(
                MapX(x, plot),
                MapY(y, plot, yMin, yMax));

            if (previous.HasValue)
              g.DrawLine(functionPen, previous.Value, point);

            previous = point;
          }
          catch
          {
            previous = null;
          }
        }
      }

      DrawAxisLabels(g, plot, yMin, yMax);
    }

    private static float MapX(double x, Rectangle plot)
    {
      return plot.Left +
          (float)((x) / 1.0) * 0;
    }

    private float ConvertX(double x, Rectangle plot)
    {
      return plot.Left +
          (float)((x - currentA) / (currentB - currentA) * plot.Width);
    }

    private static float MapY(
        double y,
        Rectangle plot,
        double yMin,
        double yMax)
    {
      return plot.Bottom -
          (float)((y - yMin) / (yMax - yMin) * plot.Height);
    }

    private void DrawGrid(
        Graphics g,
        Rectangle plot,
        double yMin,
        double yMax)
    {
      using (Pen gridPen = new Pen(Color.FromArgb(225, 225, 225)))
      using (Pen axisPen = new Pen(Color.Gray, 1.5f))
      using (Font font = new Font("Segoe UI", 8))
      using (Brush brush = new SolidBrush(Color.DimGray))
      {
        for (int i = 0; i <= 5; i++)
        {
          float x = plot.Left + plot.Width * i / 5f;
          float y = plot.Top + plot.Height * i / 5f;

          g.DrawLine(gridPen, x, plot.Top, x, plot.Bottom);
          g.DrawLine(gridPen, plot.Left, y, plot.Right, y);

          double xValue = currentA +
              (currentB - currentA) * i / 5.0;

          double yValue = yMax -
              (yMax - yMin) * i / 5.0;

          g.DrawString(xValue.ToString("G3"), font, brush,
              x - 15, plot.Bottom + 5);

          g.DrawString(yValue.ToString("G3"), font, brush,
              2, y - 8);
        }

        float zeroY = MapY(0, plot, yMin, yMax);

        if (zeroY >= plot.Top && zeroY <= plot.Bottom)
          g.DrawLine(axisPen, plot.Left, zeroY, plot.Right, zeroY);

        if (currentA <= 0 && currentB >= 0)
        {
          float zeroX = ConvertX(0, plot);
          g.DrawLine(axisPen, zeroX, plot.Top, zeroX, plot.Bottom);
        }
      }
    }

    private void DrawAxisLabels(
        Graphics g,
        Rectangle plot,
        double yMin,
        double yMax)
    {
      using (Font font = new Font("Segoe UI", 9, FontStyle.Bold))
      using (Brush brush = new SolidBrush(Color.Black))
      {
        g.DrawString("X", font, brush, plot.Right - 5, plot.Bottom + 23);
        g.DrawString("Y", font, brush, 25, plot.Top - 5);
      }
    }

    private void DrawRectangles(
        Graphics g,
        Rectangle plot,
        double yMin,
        double yMax,
        IntegralResult result)
    {
      if (result == null || result.Subintervals <= 0)
        return;

      int n = Math.Min(result.Subintervals, 200);
      double h = (currentB - currentA) / n;

      using (Brush fill = new SolidBrush(Color.FromArgb(65, 40, 150, 220)))
      using (Pen outline = new Pen(Color.SteelBlue, 1))
      {
        for (int i = 0; i < n; i++)
        {
          double x0 = currentA + i * h;
          double x1 = x0 + h;
          double xm = (x0 + x1) / 2;

          try
          {
            double y = currentFunction(xm);

            PointF[] points =
            {
                    new PointF(ConvertX(x0, plot), MapY(0, plot, yMin, yMax)),
                    new PointF(ConvertX(x0, plot), MapY(y, plot, yMin, yMax)),
                    new PointF(ConvertX(x1, plot), MapY(y, plot, yMin, yMax)),
                    new PointF(ConvertX(x1, plot), MapY(0, plot, yMin, yMax))
                };

            g.FillPolygon(fill, points);
            g.DrawPolygon(outline, points);
          }
          catch
          {
            // Пропускаем недопустимые участки.
          }
        }
      }
    }

    private void DrawTrapezoids(
        Graphics g,
        Rectangle plot,
        double yMin,
        double yMax,
        IntegralResult result)
    {
      if (result == null || result.Subintervals <= 0)
        return;

      int n = Math.Min(result.Subintervals, 200);
      double h = (currentB - currentA) / n;

      using (Brush fill = new SolidBrush(Color.FromArgb(65, 50, 180, 100)))
      using (Pen outline = new Pen(Color.SeaGreen, 1))
      {
        for (int i = 0; i < n; i++)
        {
          double x0 = currentA + i * h;
          double x1 = x0 + h;

          try
          {
            double y0 = currentFunction(x0);
            double y1 = currentFunction(x1);

            PointF[] points =
            {
                    new PointF(ConvertX(x0, plot), MapY(0, plot, yMin, yMax)),
                    new PointF(ConvertX(x0, plot), MapY(y0, plot, yMin, yMax)),
                    new PointF(ConvertX(x1, plot), MapY(y1, plot, yMin, yMax)),
                    new PointF(ConvertX(x1, plot), MapY(0, plot, yMin, yMax))
                };

            g.FillPolygon(fill, points);
            g.DrawPolygon(outline, points);
          }
          catch
          {
            // Пропускаем недопустимые участки.
          }
        }
      }
    }

    private void DrawSimpson(
        Graphics g,
        Rectangle plot,
        double yMin,
        double yMax,
        IntegralResult result)
    {
      if (result == null || result.Subintervals < 2)
        return;

      int n = Math.Min(result.Subintervals, 200);

      if (n % 2 != 0)
        n--;

      double h = (currentB - currentA) / n;

      using (Brush fill = new SolidBrush(Color.FromArgb(65, 180, 100, 210)))
      using (Pen outline = new Pen(Color.MediumPurple, 1.5f))
      {
        for (int i = 0; i < n; i += 2)
        {
          double x0 = currentA + i * h;
          double x2 = x0 + 2 * h;

          try
          {
            double y0 = currentFunction(x0);
            double y1 = currentFunction(x0 + h);
            double y2 = currentFunction(x2);

            var points = new System.Collections.Generic.List<PointF>
                {
                    new PointF(ConvertX(x0, plot), MapY(0, plot, yMin, yMax))
                };

            // Строим параболу через три точки Симпсона.
            for (int j = 0; j <= 20; j++)
            {
              double t = 2.0 * j / 20.0;

              double y =
                  y0 * (t - 1) * (t - 2) / 2.0
                  - y1 * t * (t - 2)
                  + y2 * t * (t - 1) / 2.0;

              double x = x0 + t * h;

              points.Add(new PointF(
                  ConvertX(x, plot),
                  MapY(y, plot, yMin, yMax)));
            }

            points.Add(new PointF(
                ConvertX(x2, plot),
                MapY(0, plot, yMin, yMax)));

            PointF[] polygon = points.ToArray();

            g.FillPolygon(fill, polygon);
            g.DrawPolygon(outline, polygon);
          }
          catch
          {
            // Пропускаем недопустимые участки.
          }
        }
      }
    }

    private void GenerateData()
    {
      var functions = new (string Formula, double A, double B)[]
      {
        ("sin(x)", -6, 6),
        ("cos(x)", -6, 6),
        ("x^2 - 2*x + 1", -4, 4),
        ("x^3 - x", -2, 2),
        ("sqrt(x + 5)", -4, 5),
        ("log(x + 6)", -5, 5),
        ("abs(x)", -5, 5),
        ("exp(0.2*x)", -5, 5),
        ("1/(x^2 + 1)", -5, 5),
        ("sin(x) + x/2", -6, 6)
      };

      var selected = functions[random.Next(functions.Length)];

      textBoxFunction.Text = selected.Formula;

      double a = selected.A + random.NextDouble() * 2;
      double b = selected.B - random.NextDouble() * 2;

      textBoxA.Text = a.ToString("F2", CultureInfo.InvariantCulture);
      textBoxB.Text = b.ToString("F2", CultureInfo.InvariantCulture);

      string[] epsilons =
      {
        "0.01",
        "0.001",
        "0.0001"
    };

      textBoxEpsilon.Text = epsilons[random.Next(epsilons.Length)];

      currentFunction = null;
      rectangleResult = null;
      trapezoidResult = null;
      simpsonResult = null;

      ResetResults();
      panelGraph.Invalidate();
    }

    private void ClearData()
    {
      textBoxFunction.Clear();
      textBoxA.Clear();
      textBoxB.Clear();
      textBoxEpsilon.Clear();

      currentFunction = null;
      currentA = 0;
      currentB = 0;

      rectangleResult = null;
      trapezoidResult = null;
      simpsonResult = null;

      // Полностью очищаем историю вычислений.
      dataGridViewHistory.Rows.Clear();

      // Сбрасываем результаты и график.
      ResetResults();
      panelGraph.Invalidate();
    }

    private void ResetResults()
    {
      labelRectanglesResult.Text = "Интеграл: —";
      labelRectanglesN.Text = "Количество разбиений: —";

      labelTrapezoidsResult.Text = "Интеграл: —";
      labelTrapezoidsN.Text = "Количество разбиений: —";

      labelSimpsonResult.Text = "Интеграл: —";
      labelSimpsonN.Text = "Количество разбиений: —";
    }
  }
}