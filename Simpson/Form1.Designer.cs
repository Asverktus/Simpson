namespace Simpson
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      menuStrip1 = new MenuStrip();
      файлToolStripMenuItem = new ToolStripMenuItem();
      выходToolStripMenuItem = new ToolStripMenuItem();
      действияToolStripMenuItem = new ToolStripMenuItem();
      рассчитатьToolStripMenuItem = new ToolStripMenuItem();
      сгенерироватьДанныеToolStripMenuItem = new ToolStripMenuItem();
      очиститьToolStripMenuItem = new ToolStripMenuItem();
      справкаToolStripMenuItem = new ToolStripMenuItem();
      оПрограммеToolStripMenuItem = new ToolStripMenuItem();
      groupBoxInput = new GroupBox();
      textBoxB = new TextBox();
      textBoxEpsilon = new TextBox();
      textBoxA = new TextBox();
      textBoxFunction = new TextBox();
      labelB = new Label();
      labelEpsilon = new Label();
      labelA = new Label();
      labelFunction = new Label();
      groupBoxMethods = new GroupBox();
      checkBoxRectangles = new CheckBox();
      checkBoxTrapezoids = new CheckBox();
      checkBoxSimpson = new CheckBox();
      groupBoxGraph = new GroupBox();
      panelGraph = new Panel();
      groupBoxResults = new GroupBox();
      labelSimpsonN = new Label();
      labelSimpsonResult = new Label();
      labelTrapezoidsN = new Label();
      labelTrapezoidsResult = new Label();
      labelRectanglesN = new Label();
      labelRectanglesResult = new Label();
      groupBoxHistory = new GroupBox();
      menuStrip1.SuspendLayout();
      groupBoxInput.SuspendLayout();
      groupBoxMethods.SuspendLayout();
      groupBoxGraph.SuspendLayout();
      groupBoxResults.SuspendLayout();
      SuspendLayout();
      // 
      // menuStrip1
      // 
      menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, действияToolStripMenuItem, справкаToolStripMenuItem });
      menuStrip1.Location = new Point(0, 0);
      menuStrip1.Name = "menuStrip1";
      menuStrip1.Size = new Size(1084, 24);
      menuStrip1.TabIndex = 0;
      menuStrip1.Text = "menuStrip1";
      // 
      // файлToolStripMenuItem
      // 
      файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { выходToolStripMenuItem });
      файлToolStripMenuItem.Name = "файлToolStripMenuItem";
      файлToolStripMenuItem.Size = new Size(48, 20);
      файлToolStripMenuItem.Text = "Файл";
      // 
      // выходToolStripMenuItem
      // 
      выходToolStripMenuItem.Name = "выходToolStripMenuItem";
      выходToolStripMenuItem.Size = new Size(109, 22);
      выходToolStripMenuItem.Text = "Выход";
      // 
      // действияToolStripMenuItem
      // 
      действияToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { рассчитатьToolStripMenuItem, сгенерироватьДанныеToolStripMenuItem, очиститьToolStripMenuItem });
      действияToolStripMenuItem.Name = "действияToolStripMenuItem";
      действияToolStripMenuItem.Size = new Size(70, 20);
      действияToolStripMenuItem.Text = "Действия";
      // 
      // рассчитатьToolStripMenuItem
      // 
      рассчитатьToolStripMenuItem.Name = "рассчитатьToolStripMenuItem";
      рассчитатьToolStripMenuItem.Size = new Size(201, 22);
      рассчитатьToolStripMenuItem.Text = "Рассчитать";
      // 
      // сгенерироватьДанныеToolStripMenuItem
      // 
      сгенерироватьДанныеToolStripMenuItem.Name = "сгенерироватьДанныеToolStripMenuItem";
      сгенерироватьДанныеToolStripMenuItem.Size = new Size(201, 22);
      сгенерироватьДанныеToolStripMenuItem.Text = "Сгенерировать данные";
      // 
      // очиститьToolStripMenuItem
      // 
      очиститьToolStripMenuItem.Name = "очиститьToolStripMenuItem";
      очиститьToolStripMenuItem.Size = new Size(201, 22);
      очиститьToolStripMenuItem.Text = "Очистить";
      // 
      // справкаToolStripMenuItem
      // 
      справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оПрограммеToolStripMenuItem });
      справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
      справкаToolStripMenuItem.Size = new Size(65, 20);
      справкаToolStripMenuItem.Text = "Справка";
      // 
      // оПрограммеToolStripMenuItem
      // 
      оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
      оПрограммеToolStripMenuItem.Size = new Size(149, 22);
      оПрограммеToolStripMenuItem.Text = "О программе";
      // 
      // groupBoxInput
      // 
      groupBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      groupBoxInput.Controls.Add(textBoxB);
      groupBoxInput.Controls.Add(textBoxEpsilon);
      groupBoxInput.Controls.Add(textBoxA);
      groupBoxInput.Controls.Add(textBoxFunction);
      groupBoxInput.Controls.Add(labelB);
      groupBoxInput.Controls.Add(labelEpsilon);
      groupBoxInput.Controls.Add(labelA);
      groupBoxInput.Controls.Add(labelFunction);
      groupBoxInput.Location = new Point(20, 45);
      groupBoxInput.Name = "groupBoxInput";
      groupBoxInput.Size = new Size(1040, 150);
      groupBoxInput.TabIndex = 1;
      groupBoxInput.TabStop = false;
      groupBoxInput.Text = "Входные данные";
      // 
      // textBoxB
      // 
      textBoxB.Location = new Point(198, 101);
      textBoxB.Name = "textBoxB";
      textBoxB.Size = new Size(100, 23);
      textBoxB.TabIndex = 7;
      // 
      // textBoxEpsilon
      // 
      textBoxEpsilon.Location = new Point(198, 48);
      textBoxEpsilon.Name = "textBoxEpsilon";
      textBoxEpsilon.Size = new Size(100, 23);
      textBoxEpsilon.TabIndex = 6;
      // 
      // textBoxA
      // 
      textBoxA.Location = new Point(32, 101);
      textBoxA.Name = "textBoxA";
      textBoxA.Size = new Size(100, 23);
      textBoxA.TabIndex = 5;
      // 
      // textBoxFunction
      // 
      textBoxFunction.Location = new Point(32, 48);
      textBoxFunction.Name = "textBoxFunction";
      textBoxFunction.Size = new Size(100, 23);
      textBoxFunction.TabIndex = 4;
      // 
      // labelB
      // 
      labelB.AutoSize = true;
      labelB.Location = new Point(198, 83);
      labelB.Name = "labelB";
      labelB.Size = new Size(116, 15);
      labelB.TabIndex = 3;
      labelB.Text = "Правая граница (b):";
      // 
      // labelEpsilon
      // 
      labelEpsilon.AutoSize = true;
      labelEpsilon.Location = new Point(198, 30);
      labelEpsilon.Name = "labelEpsilon";
      labelEpsilon.Size = new Size(77, 15);
      labelEpsilon.TabIndex = 2;
      labelEpsilon.Text = "Точность (ε):";
      // 
      // labelA
      // 
      labelA.AutoSize = true;
      labelA.Location = new Point(32, 83);
      labelA.Name = "labelA";
      labelA.Size = new Size(107, 15);
      labelA.TabIndex = 1;
      labelA.Text = "Левая граница (a):";
      // 
      // labelFunction
      // 
      labelFunction.AutoSize = true;
      labelFunction.Location = new Point(32, 30);
      labelFunction.Name = "labelFunction";
      labelFunction.Size = new Size(79, 15);
      labelFunction.TabIndex = 0;
      labelFunction.Text = "Функция f(x):";
      // 
      // groupBoxMethods
      // 
      groupBoxMethods.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      groupBoxMethods.Controls.Add(checkBoxRectangles);
      groupBoxMethods.Controls.Add(checkBoxTrapezoids);
      groupBoxMethods.Controls.Add(checkBoxSimpson);
      groupBoxMethods.Location = new Point(20, 205);
      groupBoxMethods.Name = "groupBoxMethods";
      groupBoxMethods.Size = new Size(1040, 100);
      groupBoxMethods.TabIndex = 8;
      groupBoxMethods.TabStop = false;
      groupBoxMethods.Text = "Методы интегрирования";
      // 
      // checkBoxRectangles
      // 
      checkBoxRectangles.AutoSize = true;
      checkBoxRectangles.Checked = true;
      checkBoxRectangles.CheckState = CheckState.Checked;
      checkBoxRectangles.Location = new Point(6, 22);
      checkBoxRectangles.Name = "checkBoxRectangles";
      checkBoxRectangles.Size = new Size(164, 19);
      checkBoxRectangles.TabIndex = 9;
      checkBoxRectangles.Text = "Метод прямоугольников";
      checkBoxRectangles.UseVisualStyleBackColor = true;
      // 
      // checkBoxTrapezoids
      // 
      checkBoxTrapezoids.AutoSize = true;
      checkBoxTrapezoids.Checked = true;
      checkBoxTrapezoids.CheckState = CheckState.Checked;
      checkBoxTrapezoids.Location = new Point(198, 22);
      checkBoxTrapezoids.Name = "checkBoxTrapezoids";
      checkBoxTrapezoids.Size = new Size(116, 19);
      checkBoxTrapezoids.TabIndex = 10;
      checkBoxTrapezoids.Text = "Метод трапеций";
      checkBoxTrapezoids.UseVisualStyleBackColor = true;
      // 
      // checkBoxSimpson
      // 
      checkBoxSimpson.AutoSize = true;
      checkBoxSimpson.Checked = true;
      checkBoxSimpson.CheckState = CheckState.Checked;
      checkBoxSimpson.Location = new Point(346, 22);
      checkBoxSimpson.Name = "checkBoxSimpson";
      checkBoxSimpson.Size = new Size(179, 19);
      checkBoxSimpson.TabIndex = 11;
      checkBoxSimpson.Text = "Метод парабол (Симпсона)";
      checkBoxSimpson.UseVisualStyleBackColor = true;
      // 
      // groupBoxGraph
      // 
      groupBoxGraph.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      groupBoxGraph.Controls.Add(panelGraph);
      groupBoxGraph.Location = new Point(20, 320);
      groupBoxGraph.Name = "groupBoxGraph";
      groupBoxGraph.Size = new Size(650, 310);
      groupBoxGraph.TabIndex = 9;
      groupBoxGraph.TabStop = false;
      groupBoxGraph.Text = "График функции";
      // 
      // panelGraph
      // 
      panelGraph.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      panelGraph.BorderStyle = BorderStyle.FixedSingle;
      panelGraph.Location = new Point(10, 25);
      panelGraph.Name = "panelGraph";
      panelGraph.Size = new Size(625, 270);
      panelGraph.TabIndex = 0;
      // 
      // groupBoxResults
      // 
      groupBoxResults.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      groupBoxResults.Controls.Add(labelSimpsonN);
      groupBoxResults.Controls.Add(labelSimpsonResult);
      groupBoxResults.Controls.Add(labelTrapezoidsN);
      groupBoxResults.Controls.Add(labelTrapezoidsResult);
      groupBoxResults.Controls.Add(labelRectanglesN);
      groupBoxResults.Controls.Add(labelRectanglesResult);
      groupBoxResults.Location = new Point(690, 320);
      groupBoxResults.Name = "groupBoxResults";
      groupBoxResults.Size = new Size(370, 310);
      groupBoxResults.TabIndex = 0;
      groupBoxResults.TabStop = false;
      groupBoxResults.Text = "Результаты вычислений";
      // 
      // labelSimpsonN
      // 
      labelSimpsonN.AutoSize = true;
      labelSimpsonN.Location = new Point(6, 204);
      labelSimpsonN.Name = "labelSimpsonN";
      labelSimpsonN.Size = new Size(145, 15);
      labelSimpsonN.TabIndex = 5;
      labelSimpsonN.Text = "Количество разбиений: -";
      // 
      // labelSimpsonResult
      // 
      labelSimpsonResult.AutoSize = true;
      labelSimpsonResult.Location = new Point(6, 174);
      labelSimpsonResult.Name = "labelSimpsonResult";
      labelSimpsonResult.Size = new Size(75, 15);
      labelSimpsonResult.TabIndex = 4;
      labelSimpsonResult.Text = "Симпсона: -";
      // 
      // labelTrapezoidsN
      // 
      labelTrapezoidsN.AutoSize = true;
      labelTrapezoidsN.Location = new Point(6, 134);
      labelTrapezoidsN.Name = "labelTrapezoidsN";
      labelTrapezoidsN.Size = new Size(145, 15);
      labelTrapezoidsN.TabIndex = 3;
      labelTrapezoidsN.Text = "Количество разбиений: -";
      // 
      // labelTrapezoidsResult
      // 
      labelTrapezoidsResult.AutoSize = true;
      labelTrapezoidsResult.Location = new Point(6, 104);
      labelTrapezoidsResult.Name = "labelTrapezoidsResult";
      labelTrapezoidsResult.Size = new Size(71, 15);
      labelTrapezoidsResult.TabIndex = 2;
      labelTrapezoidsResult.Text = "Трапеции: -";
      // 
      // labelRectanglesN
      // 
      labelRectanglesN.AutoSize = true;
      labelRectanglesN.Location = new Point(6, 64);
      labelRectanglesN.Name = "labelRectanglesN";
      labelRectanglesN.Size = new Size(145, 15);
      labelRectanglesN.TabIndex = 1;
      labelRectanglesN.Text = "Количество разбиений: -";
      // 
      // labelRectanglesResult
      // 
      labelRectanglesResult.AutoSize = true;
      labelRectanglesResult.Location = new Point(6, 34);
      labelRectanglesResult.Name = "labelRectanglesResult";
      labelRectanglesResult.Size = new Size(114, 15);
      labelRectanglesResult.TabIndex = 0;
      labelRectanglesResult.Text = "Прямоугольники: -";
      // 
      // groupBoxHistory
      // 
      groupBoxHistory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      groupBoxHistory.Location = new Point(20, 640);
      groupBoxHistory.Name = "groupBoxHistory";
      groupBoxHistory.Size = new Size(1040, 222);
      groupBoxHistory.TabIndex = 10;
      groupBoxHistory.TabStop = false;
      groupBoxHistory.Text = "История подбора разбиений";
      // 
      // Form1
      // 
      AutoScaleDimensions = new SizeF(7F, 15F);
      AutoScaleMode = AutoScaleMode.Font;
      ClientSize = new Size(1084, 882);
      Controls.Add(groupBoxHistory);
      Controls.Add(groupBoxResults);
      Controls.Add(groupBoxGraph);
      Controls.Add(groupBoxMethods);
      Controls.Add(groupBoxInput);
      Controls.Add(menuStrip1);
      MainMenuStrip = menuStrip1;
      MinimumSize = new Size(900, 650);
      Name = "Form1";
      StartPosition = FormStartPosition.CenterScreen;
      Text = "Вычисление определённого интеграла";
      menuStrip1.ResumeLayout(false);
      menuStrip1.PerformLayout();
      groupBoxInput.ResumeLayout(false);
      groupBoxInput.PerformLayout();
      groupBoxMethods.ResumeLayout(false);
      groupBoxMethods.PerformLayout();
      groupBoxGraph.ResumeLayout(false);
      groupBoxResults.ResumeLayout(false);
      groupBoxResults.PerformLayout();
      ResumeLayout(false);
      PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip1;
    private ToolStripMenuItem файлToolStripMenuItem;
    private ToolStripMenuItem выходToolStripMenuItem;
    private ToolStripMenuItem действияToolStripMenuItem;
    private ToolStripMenuItem рассчитатьToolStripMenuItem;
    private ToolStripMenuItem сгенерироватьДанныеToolStripMenuItem;
    private ToolStripMenuItem очиститьToolStripMenuItem;
    private ToolStripMenuItem справкаToolStripMenuItem;
    private ToolStripMenuItem оПрограммеToolStripMenuItem;
    private GroupBox groupBoxInput;
    private TextBox textBoxB;
    private TextBox textBoxEpsilon;
    private TextBox textBoxA;
    private TextBox textBoxFunction;
    private Label labelB;
    private Label labelEpsilon;
    private Label labelA;
    private Label labelFunction;
    private GroupBox groupBoxMethods;
    private CheckBox checkBoxRectangles;
    private CheckBox checkBoxTrapezoids;
    private CheckBox checkBoxSimpson;
    private GroupBox groupBoxGraph;
    private Panel panelGraph;
    private GroupBox groupBoxResults;
    private Label labelSimpsonN;
    private Label labelSimpsonResult;
    private Label labelTrapezoidsN;
    private Label labelTrapezoidsResult;
    private Label labelRectanglesN;
    private Label labelRectanglesResult;
    private GroupBox groupBoxHistory;
  }
}
