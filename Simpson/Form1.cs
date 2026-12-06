using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simpson
{
  public partial class Form1 : Form
  {
    private const int MaxPrecisionDigits = 7;

    private DataGridView dataGridViewHistory;
    private FlowLayoutPanel graphMethodPanel;

    private IntegralResult rectangleResult;
    private IntegralResult trapezoidResult;
    private IntegralResult simpsonResult;

    private string selectedGraphMethod;

    private bool isCalculating;
    private bool isAdjustingEpsilon;

    private static readonly Random random = new Random();

    public Form1()
    {
      InitializeComponent();

      InitializeHistoryTable();
      InitializeGraphMethodSelector();

      textBoxFunction.TextChanged += Input_TextChanged;
      textBoxA.TextChanged += Input_TextChanged;
      textBoxB.TextChanged += Input_TextChanged;

      textBoxEpsilon.TextChanged += Epsilon_TextChanged;

      checkBoxRectangles.CheckedChanged += MethodCheckBox_CheckedChanged;
      checkBoxTrapezoids.CheckedChanged += MethodCheckBox_CheckedChanged;
      checkBoxSimpson.CheckedChanged += MethodCheckBox_CheckedChanged;

      panelGraph.Paint += PanelGraph_Paint;

      рассчитатьToolStripMenuItem.Click += CalculateToolStripMenuItem_Click;
      сгенерироватьДанныеToolStripMenuItem.Click += GenerateDataToolStripMenuItem_Click;
      очиститьToolStripMenuItem.Click += ClearToolStripMenuItem_Click;
      выходToolStripMenuItem.Click += ExitToolStripMenuItem_Click;
      оПрограммеToolStripMenuItem.Click += AboutToolStripMenuItem_Click;

      panelGraph.Invalidate();
    }

    // Создание таблицы истории.
    private void InitializeHistoryTable()
    {
      dataGridViewHistory = new DataGridView();

      dataGridViewHistory.Dock = DockStyle.Fill;
      dataGridViewHistory.ReadOnly = true;
      dataGridViewHistory.AllowUserToAddRows = false;
      dataGridViewHistory.AllowUserToDeleteRows = false;
      dataGridViewHistory.AutoSizeColumnsMode =
          DataGridViewAutoSizeColumnsMode.Fill;

      dataGridViewHistory.RowHeadersVisible = false;
      dataGridViewHistory.SelectionMode =
          DataGridViewSelectionMode.FullRowSelect;

      dataGridViewHistory.Columns.Add("columnMethod", "Метод");
      dataGridViewHistory.Columns.Add("columnIteration", "Итерация");
      dataGridViewHistory.Columns.Add("columnN", "Количество разбиений");
      dataGridViewHistory.Columns.Add("columnResult", "Значение интеграла");
      dataGridViewHistory.Columns.Add("columnError", "Погрешность");

      groupBoxHistory.Controls.Add(dataGridViewHistory);
    }

    // Создание панели переключения графиков.
    private void InitializeGraphMethodSelector()
    {
      graphMethodPanel = new FlowLayoutPanel();

      graphMethodPanel.Location = new Point(10, 25);
      graphMethodPanel.Size = new Size(
          groupBoxGraph.ClientSize.Width - 20,
          30);

      graphMethodPanel.Anchor =
          AnchorStyles.Top |
          AnchorStyles.Left |
          AnchorStyles.Right;

      graphMethodPanel.FlowDirection = FlowDirection.LeftToRight;
      graphMethodPanel.WrapContents = false;
      graphMethodPanel.AutoScroll = true;
      graphMethodPanel.BackColor = Color.Transparent;

      groupBoxGraph.Controls.Add(graphMethodPanel);

      panelGraph.Location = new Point(10, 60);

      panelGraph.Size = new Size(
          groupBoxGraph.ClientSize.Width - 20,
          groupBoxGraph.ClientSize.Height - 70);

      panelGraph.Anchor =
          AnchorStyles.Top |
          AnchorStyles.Bottom |
          AnchorStyles.Left |
          AnchorStyles.Right;

      panelGraph.BringToFront();
    }

    // Создание кнопок доступных методов.
    private void RefreshGraphMethodButtons()
    {
      while (graphMethodPanel.Controls.Count > 0)
      {
        Control control = graphMethodPanel.Controls[0];

        graphMethodPanel.Controls.RemoveAt(0);
        control.Dispose();
      }

      var availableMethods = new List<string>();

      if (checkBoxRectangles.Checked && rectangleResult != null)
        availableMethods.Add("Прямоугольники");

      if (checkBoxTrapezoids.Checked && trapezoidResult != null)
        availableMethods.Add("Трапеции");

      if (checkBoxSimpson.Checked && simpsonResult != null)
        availableMethods.Add("Симпсона");

      if (availableMethods.Count == 0)
      {
        selectedGraphMethod = null;
        panelGraph.Invalidate();
        return;
      }

      if (!availableMethods.Contains(selectedGraphMethod))
        selectedGraphMethod = availableMethods[0];

      foreach (string method in availableMethods)
      {
        Button button = new Button();

        button.Text = method;
        button.Tag = method;
        button.AutoSize = true;
        button.Height = 27;
        button.Margin = new Padding(0, 0, 6, 0);
        button.FlatStyle = FlatStyle.Standard;

        button.Click += GraphMethodButton_Click;

        graphMethodPanel.Controls.Add(button);
      }

      UpdateGraphMethodButtonStyles();
      panelGraph.Invalidate();
    }

    // Обновление внешнего вида активной кнопки.
    private void UpdateGraphMethodButtonStyles()
    {
      foreach (Control control in graphMethodPanel.Controls)
      {
        if (control is Button button)
        {
          bool isSelected =
              button.Tag.ToString() == selectedGraphMethod;

          button.BackColor = isSelected
              ? Color.LightSteelBlue
              : SystemColors.Control;

          button.Font = new Font(
              button.Font,
              isSelected ? FontStyle.Bold : FontStyle.Regular);
        }
      }
    }

    // Переключение отображаемого метода.
    private void GraphMethodButton_Click(object sender, EventArgs e)
    {
      if (!(sender is Button button))
        return;

      selectedGraphMethod = button.Tag.ToString();

      UpdateGraphMethodButtonStyles();
      panelGraph.Invalidate();
    }

    // Изменение выбранных методов после расчёта.
    private void MethodCheckBox_CheckedChanged(
        object sender,
        EventArgs e)
    {
      if (!isCalculating)
        RefreshGraphMethodButtons();
    }

    // Ограничение количества знаков после точки или запятой.
    // Работает как при вводе, так и при вставке текста.
    private void Epsilon_TextChanged(object sender, EventArgs e)
    {
      if (isAdjustingEpsilon)
        return;

      string text = textBoxEpsilon.Text;

      int separatorIndex = text.IndexOfAny(new[] { '.', ',' });

      if (separatorIndex >= 0)
      {
        int decimalDigits = text.Length - separatorIndex - 1;

        if (decimalDigits > MaxPrecisionDigits)
        {
          int cursorPosition = textBoxEpsilon.SelectionStart;

          string correctedText = text.Substring(
              0,
              separatorIndex + MaxPrecisionDigits + 1);

          isAdjustingEpsilon = true;

          textBoxEpsilon.Text = correctedText;

          textBoxEpsilon.SelectionStart =
              Math.Min(cursorPosition, correctedText.Length);

          isAdjustingEpsilon = false;
        }
      }

      if (!isCalculating)
        ClearCalculationState();
    }

    // Очистка всех предыдущих результатов.
    private void ClearCalculationState()
    {
      rectangleResult = null;
      trapezoidResult = null;
      simpsonResult = null;

      selectedGraphMethod = null;

      ResetResults();

      if (dataGridViewHistory != null)
        dataGridViewHistory.Rows.Clear();

      RefreshGraphMethodButtons();

      panelGraph.Invalidate();
    }

    // Сброс результатов при изменении исходных данных.
    private void Input_TextChanged(object sender, EventArgs e)
    {
      if (!isCalculating)
        ClearCalculationState();
    }

    // Отрисовка графика.
    private void PanelGraph_Paint(object sender, PaintEventArgs e)
    {
      string functionText = textBoxFunction.Text.Trim();

      if (string.IsNullOrWhiteSpace(functionText) ||
          string.IsNullOrWhiteSpace(textBoxA.Text) ||
          string.IsNullOrWhiteSpace(textBoxB.Text))
      {
        DrawMessage(
            e.Graphics,
            "Введите функцию и границы интегрирования.");

        return;
      }

      if (!TryParseNumber(textBoxA.Text, out double a) ||
          !TryParseNumber(textBoxB.Text, out double b))
      {
        DrawMessage(
            e.Graphics,
            "Проверьте правильность границ интегрирования.");

        return;
      }

      if (!double.IsFinite(a) ||
          !double.IsFinite(b) ||
          a == b)
      {
        DrawMessage(
            e.Graphics,
            "Границы должны быть конечными и различными.");

        return;
      }

      if (selectedGraphMethod == null)
      {
        DrawMessage(
            e.Graphics,
            "Нажмите «Рассчитать», чтобы построить график.");

        return;
      }

      try
      {
        Func<double, double> function =
            FunctionParser.CreateFunction(functionText);

        int n = 0;

        if (selectedGraphMethod == "Прямоугольники" &&
            rectangleResult != null)
        {
          n = rectangleResult.Subintervals;
        }
        else if (selectedGraphMethod == "Трапеции" &&
                 trapezoidResult != null)
        {
          n = trapezoidResult.Subintervals;
        }
        else if (selectedGraphMethod == "Симпсона" &&
                 simpsonResult != null)
        {
          n = simpsonResult.Subintervals;
        }

        GraphRenderer.Draw(
            e.Graphics,
            panelGraph.ClientRectangle,
            function,
            a,
            b,
            selectedGraphMethod,
            n);
      }
      catch (Exception ex)
      {
        DrawMessage(
            e.Graphics,
            "Ошибка построения графика: " + ex.Message);
      }
    }

    // Асинхронный обработчик меню «Рассчитать».
    private async void CalculateToolStripMenuItem_Click(
        object sender,
        EventArgs e)
    {
      if (isCalculating)
        return;

      isCalculating = true;

      ClearCalculationState();
      SetCalculationControlsEnabled(false);

      try
      {
        string functionText = textBoxFunction.Text.Trim();

        if (string.IsNullOrWhiteSpace(functionText))
          throw new ArgumentException("Введите функцию.");

        if (!TryParseNumber(textBoxA.Text, out double a))
          throw new ArgumentException(
              "Введите корректную левую границу.");

        if (!TryParseNumber(textBoxB.Text, out double b))
          throw new ArgumentException(
              "Введите корректную правую границу.");

        if (!double.IsFinite(a) || !double.IsFinite(b))
          throw new ArgumentException(
              "Границы должны быть конечными числами.");

        if (a == b)
          throw new ArgumentException(
              "Границы интегрирования не должны совпадать.");

        if (!TryParseNumber(textBoxEpsilon.Text, out double epsilon) ||
            !double.IsFinite(epsilon) ||
            epsilon <= 0)
        {
          throw new ArgumentException(
              "Введите корректную положительную точность.");
        }

        bool useRectangles = checkBoxRectangles.Checked;
        bool useTrapezoids = checkBoxTrapezoids.Checked;
        bool useSimpson = checkBoxSimpson.Checked;

        if (!useRectangles && !useTrapezoids && !useSimpson)
        {
          throw new ArgumentException(
              "Выберите хотя бы один метод интегрирования.");
        }

        var results = await Task.Run(() =>
        {
          Func<double, double> function =
              FunctionParser.CreateFunction(functionText);

          function(a);
          function(b);
          function(a + (b - a) / 2.0);

          IntegralResult rectangles = null;
          IntegralResult trapezoids = null;
          IntegralResult simpson = null;

          if (useRectangles)
          {
            rectangles =
                IntegralCalculator.RectangleMethod(
                    function, a, b, epsilon);
          }

          if (useTrapezoids)
          {
            trapezoids =
                IntegralCalculator.TrapezoidMethod(
                    function, a, b, epsilon);
          }

          if (useSimpson)
          {
            simpson =
                IntegralCalculator.SimpsonMethod(
                    function, a, b, epsilon);
          }

          return (
              rectangles,
              trapezoids,
              simpson
          );
        });

        rectangleResult = results.rectangles;
        trapezoidResult = results.trapezoids;
        simpsonResult = results.simpson;

        if (rectangleResult != null)
        {
          ShowResult(
              "Прямоугольники",
              rectangleResult,
              labelRectanglesResult,
              labelRectanglesN);
        }

        if (trapezoidResult != null)
        {
          ShowResult(
              "Трапеции",
              trapezoidResult,
              labelTrapezoidsResult,
              labelTrapezoidsN);
        }

        if (simpsonResult != null)
        {
          ShowResult(
              "Симпсона",
              simpsonResult,
              labelSimpsonResult,
              labelSimpsonN);
        }

        RefreshGraphMethodButtons();
        panelGraph.Invalidate();

        MessageBox.Show(
            "Вычисления успешно завершены.",
            "Результат",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
      }
      catch (Exception ex)
      {
        ClearCalculationState();

        MessageBox.Show(
            ex.Message,
            "Ошибка вычисления",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
      }
      finally
      {
        isCalculating = false;
        SetCalculationControlsEnabled(true);
      }
    }

    // Блокировка элементов на время вычислений.
    private void SetCalculationControlsEnabled(bool enabled)
    {
      textBoxFunction.Enabled = enabled;
      textBoxA.Enabled = enabled;
      textBoxB.Enabled = enabled;
      textBoxEpsilon.Enabled = enabled;

      checkBoxRectangles.Enabled = enabled;
      checkBoxTrapezoids.Enabled = enabled;
      checkBoxSimpson.Enabled = enabled;

      рассчитатьToolStripMenuItem.Enabled = enabled;
      сгенерироватьДанныеToolStripMenuItem.Enabled = enabled;
      очиститьToolStripMenuItem.Enabled = enabled;
      выходToolStripMenuItem.Enabled = enabled;
    }

    // Генератор случайных данных.
    private void GenerateDataToolStripMenuItem_Click(
        object sender,
        EventArgs e)
    {
      string[] functions =
      {
                "Sin(x)",
                "Cos(x)",
                "Sin(x) + Cos(x)",
                "Sin(2*x) + x",
                "Cos(x) + x^2",
                "3*Sin(x) - 2*Cos(x)",
                "x^2 + 3*x - 5",
                "x^3 - 2*x + 1",
                "2*x^2 + 3*x - 4",
                "Sin(x) + x^2",
                "Cos(2*x) - x",
                "Sin(x)*Cos(x)"
            };

      string function =
          functions[random.Next(functions.Length)];

      int a = random.Next(-5, 1);
      int b = random.Next(1, 7);

      string[] precisions =
      {
                "0.01",
                "0.001",
                "0.0001"
            };

      string epsilon =
          precisions[random.Next(precisions.Length)];

      textBoxFunction.Text = function;
      textBoxA.Text = a.ToString();
      textBoxB.Text = b.ToString();
      textBoxEpsilon.Text = epsilon;
    }

    // Очистка входных данных и результатов.
    private void ClearToolStripMenuItem_Click(
        object sender,
        EventArgs e)
    {
      textBoxFunction.Clear();
      textBoxA.Clear();
      textBoxB.Clear();
      textBoxEpsilon.Clear();

      ClearCalculationState();
    }

    // Выход из приложения.
    private void ExitToolStripMenuItem_Click(
        object sender,
        EventArgs e)
    {
      Close();
    }

    // Информация о программе.
    private void AboutToolStripMenuItem_Click(
        object sender,
        EventArgs e)
    {
      MessageBox.Show(
          "Программа для вычисления определённого интеграла.\n\n" +
          "Доступные методы:\n" +
          "• Метод средних прямоугольников\n" +
          "• Метод трапеций\n" +
          "• Метод Симпсона\n\n" +
          "Для подбора количества разбиений используется " +
          "оценка погрешности по правилу Рунге.",
          "О программе",
          MessageBoxButtons.OK,
          MessageBoxIcon.Information);
    }

    // Вывод результата и заполнение истории.
    private void ShowResult(
        string methodName,
        IntegralResult result,
        Label resultLabel,
        Label nLabel)
    {
      resultLabel.Text =
          methodName + ": " +
          result.Value.ToString(
              "G12",
              CultureInfo.InvariantCulture);

      nLabel.Text =
          "Количество разбиений: " + result.Subintervals;

      foreach (CalculationStep step in result.History)
      {
        int rowIndex = dataGridViewHistory.Rows.Add();

        DataGridViewRow row =
            dataGridViewHistory.Rows[rowIndex];

        row.Cells["columnMethod"].Value = methodName;
        row.Cells["columnIteration"].Value = step.Iteration;
        row.Cells["columnN"].Value = step.Subintervals;

        row.Cells["columnResult"].Value =
            step.Value.ToString(
                "G12",
                CultureInfo.InvariantCulture);

        row.Cells["columnError"].Value =
            step.EstimatedError.HasValue
                ? step.EstimatedError.Value.ToString(
                    "G6",
                    CultureInfo.InvariantCulture)
                : "—";
      }
    }

    // Сброс подписей с результатами.
    private void ResetResults()
    {
      labelRectanglesResult.Text = "Прямоугольники: —";
      labelRectanglesN.Text = "Количество разбиений: —";

      labelTrapezoidsResult.Text = "Трапеции: —";
      labelTrapezoidsN.Text = "Количество разбиений: —";

      labelSimpsonResult.Text = "Симпсона: —";
      labelSimpsonN.Text = "Количество разбиений: —";
    }

    // Преобразование числа с поддержкой точки и запятой.
    private bool TryParseNumber(string text, out double value)
    {
      return double.TryParse(
          text.Trim().Replace(',', '.'),
          NumberStyles.Float,
          CultureInfo.InvariantCulture,
          out value);
    }

    // Сообщение внутри области графика.
    private void DrawMessage(Graphics graphics, string message)
    {
      graphics.Clear(Color.White);

      using (Font font = new Font("Arial", 10))
      using (Brush brush = new SolidBrush(Color.Gray))
      {
        SizeF size = graphics.MeasureString(message, font);

        float x = (panelGraph.Width - size.Width) / 2;
        float y = (panelGraph.Height - size.Height) / 2;

        graphics.DrawString(message, font, brush, x, y);
      }
    }
  }
}