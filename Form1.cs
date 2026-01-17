using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace DichotomySolver
{
    public partial class Form1 : Form
    {
        private MenuStrip menuStrip;
        private ToolStripMenuItem calculateMenuItem;
        private ToolStripMenuItem clearMenuItem;
        private ToolStripMenuItem exitMenuItem;

        private TextBox txtA;
        private TextBox txtB;
        private TextBox txtEpsilon;
        private TextBox txtFunction;
        private TextBox txtResult;

        private Label lblA;
        private Label lblB;
        private Label lblEpsilon;
        private Label lblFunction;
        private Label lblResult;
        private Label lblTitle;

        private PictureBox graphPictureBox;
        private Panel inputPanel;
        private Panel resultPanel;
        private Button btnCalculate;

        // Современные цвета
        private Color primaryColor = Color.FromArgb(30, 30, 45); // Темно-синий
        private Color secondaryColor = Color.FromArgb(70, 130, 180); // Steel Blue
        private Color accentColor = Color.FromArgb(255, 87, 34); // Оранжево-красный
        private Color backgroundColor = Color.FromArgb(245, 247, 250); // Светло-серый
        private Color panelColor = Color.White;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "🔍 Метод дихотомии - Поиск экстремума";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = backgroundColor;
            this.Font = new Font("Segoe UI", 9);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Заголовок
            lblTitle = new Label();
            lblTitle.Text = "Метод дихотомии (половинного деления)";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = primaryColor;
            lblTitle.Size = new Size(800, 40);
            lblTitle.Location = new Point(100, 15);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // Подзаголовок
            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Поиск минимума функции на заданном интервале";
            lblSubtitle.Font = new Font("Segoe UI", 10);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Size = new Size(800, 25);
            lblSubtitle.Location = new Point(100, 50);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblSubtitle);

            // Меню с современным стилем
            menuStrip = new MenuStrip();
            menuStrip.BackColor = primaryColor;
            menuStrip.ForeColor = Color.White;
            menuStrip.Font = new Font("Segoe UI", 10);
            menuStrip.Renderer = new ToolStripProfessionalRenderer(new MenuColorTable());

            calculateMenuItem = new ToolStripMenuItem("▶ Рассчитать");
            calculateMenuItem.Click += CalculateMenuItem_Click;

            clearMenuItem = new ToolStripMenuItem("🗑 Очистить");
            clearMenuItem.Click += ClearMenuItem_Click;

            exitMenuItem = new ToolStripMenuItem("✖ Выход");
            exitMenuItem.Click += (s, e) => Application.Exit();

            menuStrip.Items.AddRange(new ToolStripItem[] {
                calculateMenuItem,
                clearMenuItem,
                exitMenuItem
            });

            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;

            // Основная панель ввода
            inputPanel = new Panel();
            inputPanel.Location = new Point(20, 90);
            inputPanel.Size = new Size(320, 350);
            inputPanel.BackColor = panelColor;
            inputPanel.BorderStyle = BorderStyle.None;
            inputPanel.Padding = new Padding(15);

            // Стилизованная рамка для панели
            GroupBox inputGroupBox = new GroupBox();
            inputGroupBox.Text = " 📋 Параметры расчета";
            inputGroupBox.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            inputGroupBox.ForeColor = primaryColor;
            inputGroupBox.Location = new Point(0, 0);
            inputGroupBox.Size = new Size(320, 350);
            inputGroupBox.Padding = new Padding(10);
            inputPanel.Controls.Add(inputGroupBox);

            int yPos = 40;

            // Поле функции с иконкой
            Panel functionPanel = new Panel();
            functionPanel.Location = new Point(20, yPos);
            functionPanel.Size = new Size(280, 80);
            functionPanel.BackColor = Color.FromArgb(248, 249, 250);
            functionPanel.BorderStyle = BorderStyle.FixedSingle;

            Label funcIcon = new Label();
            funcIcon.Text = "f(x) =";
            funcIcon.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            funcIcon.ForeColor = secondaryColor;
            funcIcon.Location = new Point(10, 10);
            funcIcon.Size = new Size(50, 25);
            functionPanel.Controls.Add(funcIcon);

            txtFunction = new TextBox();
            txtFunction.Location = new Point(70, 10);
            txtFunction.Size = new Size(200, 30);
            txtFunction.Font = new Font("Consolas", 10);
            txtFunction.BorderStyle = BorderStyle.FixedSingle;
            txtFunction.Text = "x^2 - 4*x + 4";
            txtFunction.ForeColor = Color.DarkSlateGray;
            functionPanel.Controls.Add(txtFunction);

            Label funcHint = new Label();
            funcHint.Text = "Примеры: x^2, sin(x), exp(x), log(x)";
            funcHint.Font = new Font("Segoe UI", 8);
            funcHint.ForeColor = Color.Gray;
            funcHint.Location = new Point(10, 45);
            funcHint.Size = new Size(260, 15);
            functionPanel.Controls.Add(funcHint);

            inputGroupBox.Controls.Add(functionPanel);
            yPos += 90;

            // Интервал в одной строке
            Panel intervalPanel = new Panel();
            intervalPanel.Location = new Point(20, yPos);
            intervalPanel.Size = new Size(280, 35);

            lblA = new Label();
            lblA.Text = "Интервал [a, b]:";
            lblA.Location = new Point(0, 5);
            lblA.Size = new Size(100, 25);
            lblA.Font = new Font("Segoe UI", 9);
            intervalPanel.Controls.Add(lblA);

            txtA = new TextBox();
            txtA.Location = new Point(110, 5);
            txtA.Size = new Size(60, 25);
            txtA.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            txtA.Text = "0";
            txtA.TextAlign = HorizontalAlignment.Center;
            txtA.BorderStyle = BorderStyle.FixedSingle;
            intervalPanel.Controls.Add(txtA);

            Label toLabel = new Label();
            toLabel.Text = "до";
            toLabel.Location = new Point(175, 5);
            toLabel.Size = new Size(30, 25);
            toLabel.Font = new Font("Segoe UI", 9);
            toLabel.TextAlign = ContentAlignment.MiddleCenter;
            intervalPanel.Controls.Add(toLabel);

            txtB = new TextBox();
            txtB.Location = new Point(210, 5);
            txtB.Size = new Size(60, 25);
            txtB.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            txtB.Text = "5";
            txtB.TextAlign = HorizontalAlignment.Center;
            txtB.BorderStyle = BorderStyle.FixedSingle;
            intervalPanel.Controls.Add(txtB);

            inputGroupBox.Controls.Add(intervalPanel);
            yPos += 45;

            // Точность
            Panel epsilonPanel = new Panel();
            epsilonPanel.Location = new Point(20, yPos);
            epsilonPanel.Size = new Size(280, 35);

            lblEpsilon = new Label();
            lblEpsilon.Text = "Точность ε:";
            lblEpsilon.Location = new Point(0, 5);
            lblEpsilon.Size = new Size(80, 25);
            lblEpsilon.Font = new Font("Segoe UI", 9);
            epsilonPanel.Controls.Add(lblEpsilon);

            txtEpsilon = new TextBox();
            txtEpsilon.Location = new Point(110, 5);
            txtEpsilon.Size = new Size(160, 25);
            txtEpsilon.Font = new Font("Segoe UI", 9);
            txtEpsilon.Text = "0.001";
            txtEpsilon.BorderStyle = BorderStyle.FixedSingle;
            epsilonPanel.Controls.Add(txtEpsilon);

            inputGroupBox.Controls.Add(epsilonPanel);
            yPos += 50;

            // Стилизованная кнопка расчета
            btnCalculate = new Button();
            btnCalculate.Text = "🔍 НАЙТИ МИНИМУМ";
            btnCalculate.Location = new Point(40, yPos);
            btnCalculate.Size = new Size(240, 45);
            btnCalculate.BackColor = accentColor;
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.Cursor = Cursors.Hand;
            btnCalculate.Click += CalculateMenuItem_Click;

            // Эффекты при наведении
            btnCalculate.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 110, 60);
            btnCalculate.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 70, 24);

            inputGroupBox.Controls.Add(btnCalculate);

            // Панель результатов с улучшенным дизайном
            resultPanel = new Panel();
            resultPanel.Location = new Point(20, 450);
            resultPanel.Size = new Size(320, 180);
            resultPanel.BackColor = panelColor;

            GroupBox resultGroupBox = new GroupBox();
            resultGroupBox.Text = " 📊 Результаты";
            resultGroupBox.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            resultGroupBox.ForeColor = primaryColor;
            resultGroupBox.Location = new Point(0, 0);
            resultGroupBox.Size = new Size(320, 180);
            resultGroupBox.Padding = new Padding(10);
            resultPanel.Controls.Add(resultGroupBox);

            txtResult = new TextBox();
            txtResult.Location = new Point(15, 30);
            txtResult.Size = new Size(290, 140);
            txtResult.Multiline = true;
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.ReadOnly = true;
            txtResult.Font = new Font("Consolas", 9);
            txtResult.BackColor = Color.FromArgb(250, 250, 250);
            txtResult.BorderStyle = BorderStyle.FixedSingle;
            txtResult.Text = "Введите функцию и параметры,\nзатем нажмите 'Найти минимум'";
            txtResult.TextAlign = HorizontalAlignment.Center;
            resultGroupBox.Controls.Add(txtResult);

            // Область графика с улучшенным оформлением
            graphPictureBox = new PictureBox();
            graphPictureBox.Location = new Point(360, 90);
            graphPictureBox.Size = new Size(610, 540);
            graphPictureBox.BackColor = Color.White;
            graphPictureBox.BorderStyle = BorderStyle.FixedSingle;

            // Панель заголовка графика
            Panel graphHeaderPanel = new Panel();
            graphHeaderPanel.BackColor = primaryColor;
            graphHeaderPanel.Location = new Point(0, 0);
            graphHeaderPanel.Size = new Size(610, 40);
            graphHeaderPanel.Padding = new Padding(10);

            Label graphHeader = new Label();
            graphHeader.Text = "📈 График функции";
            graphHeader.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            graphHeader.ForeColor = Color.White;
            graphHeader.Location = new Point(10, 5);
            graphHeader.Size = new Size(200, 30);
            graphHeaderPanel.Controls.Add(graphHeader);

            graphPictureBox.Controls.Add(graphHeaderPanel);

            // Статусная строка
            StatusStrip statusStrip = new StatusStrip();
            statusStrip.BackColor = primaryColor;
            statusStrip.ForeColor = Color.White;
            statusStrip.Font = new Font("Segoe UI", 9);

            ToolStripStatusLabel statusLabel = new ToolStripStatusLabel("✅ Готов к работе");
            statusLabel.ForeColor = Color.LightGreen;

            ToolStripStatusLabel infoLabel = new ToolStripStatusLabel("Метод дихотомии - эффективный метод поиска минимума");
            infoLabel.ForeColor = Color.LightGray;
            infoLabel.Spring = true;

            ToolStripStatusLabel authorLabel = new ToolStripStatusLabel($"© {DateTime.Now.Year} Dichotomy Solver");
            authorLabel.ForeColor = Color.LightGray;

            statusStrip.Items.AddRange(new ToolStripItem[] {
                statusLabel,
                infoLabel,
                authorLabel
            });

            // Добавление элементов на форму
            this.Controls.Add(inputPanel);
            this.Controls.Add(resultPanel);
            this.Controls.Add(graphPictureBox);
            this.Controls.Add(statusStrip);

            // Начальное сообщение на графике
            using (Graphics g = graphPictureBox.CreateGraphics())
            {
                DrawInitialMessage(g);
            }
        }

        // Класс для кастомизации меню
        private class MenuColorTable : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => Color.FromArgb(30, 30, 45);
            public override Color MenuStripGradientEnd => Color.FromArgb(30, 30, 45);
            public override Color MenuItemSelected => Color.FromArgb(50, 50, 70);
            public override Color MenuItemBorder => Color.FromArgb(70, 130, 180);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(70, 130, 180);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(50, 100, 150);
        }

        // Метод дихотомии (без изменений)
        private double DichotomyMethod(Func<double, double> f, double a, double b, double epsilon)
        {
            double delta = epsilon / 2;

            while (Math.Abs(b - a) > epsilon)
            {
                double x1 = (a + b - delta) / 2;
                double x2 = (a + b + delta) / 2;

                double f1 = f(x1);
                double f2 = f(x2);

                if (f1 < f2)
                {
                    b = x2;
                }
                else
                {
                    a = x1;
                }
            }

            return (a + b) / 2;
        }

        // Конвертация степеней (без изменений)
        private string ConvertPowerToMultiplication(string expression)
        {
            string result = expression;

            string pattern = @"([a-zA-Z0-9\.\(\)]+)\^(\d+)";

            MatchCollection matches = Regex.Matches(result, pattern);

            List<Match> matchList = new List<Match>();
            foreach (Match match in matches)
            {
                matchList.Add(match);
            }

            for (int i = matchList.Count - 1; i >= 0; i--)
            {
                Match match = matchList[i];
                string baseExpr = match.Groups[1].Value;
                int exponent = int.Parse(match.Groups[2].Value);

                string multiplication = "";
                for (int j = 0; j < exponent; j++)
                {
                    if (j > 0) multiplication += "*";
                    multiplication += baseExpr;
                }

                if (exponent == 1)
                {
                    multiplication = baseExpr;
                }
                else if (exponent == 0)
                {
                    multiplication = "1";
                }

                result = result.Remove(match.Index, match.Length);
                result = result.Insert(match.Index, multiplication);
            }

            return result;
        }

        // Подготовка выражения (без изменений)
        private string PrepareExpression(string expression, double xValue)
        {
            string result = expression;

            result = result.Replace(" ", "");

            result = ConvertPowerToMultiplication(result);

            result = result.Replace("x", xValue.ToString(System.Globalization.CultureInfo.InvariantCulture));

            result = Regex.Replace(result, @"(\d),(\d)", "$1.$2");

            return result;
        }

        // Парсинг функции (без изменений)
        private Func<double, double> ParseFunction(string functionString)
        {
            return x =>
            {
                try
                {
                    string expression = PrepareExpression(functionString, x);

                    object result = new DataTable().Compute(expression, null);

                    if (result is double)
                        return (double)result;
                    else if (result is decimal)
                        return (double)(decimal)result;
                    else if (result is int)
                        return (double)(int)result;
                    else
                        return Convert.ToDouble(result);
                }
                catch
                {
                    throw new ArgumentException("Некорректное выражение функции");
                }
            };
        }

        // Начальное сообщение на графике
        private void DrawInitialMessage(Graphics g)
        {
            g.Clear(Color.White);

            // Фон с узором
            using (Brush patternBrush = new SolidBrush(Color.FromArgb(248, 249, 250)))
            {
                g.FillRectangle(patternBrush, 0, 40, graphPictureBox.Width, graphPictureBox.Height - 40);
            }

            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;

            // Заголовок
            using (Font titleFont = new Font("Segoe UI", 18, FontStyle.Bold))
            {
                g.DrawString("График функции", titleFont,
                    new SolidBrush(primaryColor),
                    graphPictureBox.Width / 2, graphPictureBox.Height / 2 - 60,
                    format);
            }

            // Инструкция
            using (Font instructionFont = new Font("Segoe UI", 11))
            {
                g.DrawString("Введите функцию и параметры слева,\nзатем нажмите 'Найти минимум'",
                    instructionFont,
                    new SolidBrush(Color.Gray),
                    graphPictureBox.Width / 2, graphPictureBox.Height / 2,
                    format);
            }

            // Пример функции
            using (Font exampleFont = new Font("Consolas", 10))
            {
                g.DrawString("Пример: f(x) = x^2 - 4*x + 4",
                    exampleFont,
                    new SolidBrush(secondaryColor),
                    graphPictureBox.Width / 2, graphPictureBox.Height / 2 + 60,
                    format);
            }
        }

        // Отрисовка графика с улучшениями
        private void DrawGraph(Func<double, double> f, double a, double b, double minX)
        {
            Bitmap bitmap = new Bitmap(graphPictureBox.Width, graphPictureBox.Height);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Фон
                using (Brush bgBrush = new SolidBrush(Color.FromArgb(250, 250, 252)))
                {
                    g.FillRectangle(bgBrush, 0, 40, graphPictureBox.Width, graphPictureBox.Height - 40);
                }

                double step = (b - a) / 150; // Больше точек для гладкости
                double minY = double.MaxValue;
                double maxY = double.MinValue;

                for (double x = a; x <= b; x += step)
                {
                    try
                    {
                        double y = f(x);
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                    catch { }
                }

                if (double.IsInfinity(minY) || double.IsNaN(minY) ||
                    double.IsInfinity(maxY) || double.IsNaN(maxY) ||
                    Math.Abs(maxY - minY) < 1e-10)
                {
                    minY = -10;
                    maxY = 10;
                }

                double yRange = maxY - minY;
                minY -= yRange * 0.15;
                maxY += yRange * 0.15;
                yRange = maxY - minY;

                float scaleX = (graphPictureBox.Width - 40) / (float)(b - a);
                float scaleY = (graphPictureBox.Height - 80) / (float)yRange;

                // Сетка
                using (Pen gridPen = new Pen(Color.FromArgb(240, 240, 245), 1))
                {
                    // Вертикальные линии
                    for (double x = a; x <= b; x += (b - a) / 15)
                    {
                        float screenX = 20 + (float)(x - a) * scaleX;
                        g.DrawLine(gridPen, screenX, 40, screenX, graphPictureBox.Height - 20);
                    }

                    // Горизонтальные линии
                    for (double y = minY; y <= maxY; y += yRange / 15)
                    {
                        float screenY = graphPictureBox.Height - 20 - (float)(y - minY) * scaleY;
                        g.DrawLine(gridPen, 20, screenY, graphPictureBox.Width - 20, screenY);
                    }
                }

                // Оси координат
                using (Pen axisPen = new Pen(primaryColor, 2))
                {
                    float yZero = graphPictureBox.Height - 20 - (float)(-minY) * scaleY;
                    if (yZero > 40 && yZero < graphPictureBox.Height - 20)
                    {
                        g.DrawLine(axisPen, 20, yZero, graphPictureBox.Width - 20, yZero);

                        // Подписи оси X
                        for (double x = a; x <= b; x += (b - a) / 8)
                        {
                            float screenX = 20 + (float)(x - a) * scaleX;
                            g.DrawLine(axisPen, screenX, yZero - 4, screenX, yZero + 4);

                            StringFormat format = new StringFormat();
                            format.Alignment = StringAlignment.Center;

                            using (Font font = new Font("Segoe UI", 8))
                            {
                                g.DrawString(x.ToString("F2"), font, Brushes.Black,
                                    screenX, yZero + 8, format);
                            }
                        }
                    }

                    float xZero = 20 + (float)(-a) * scaleX;
                    if (xZero > 20 && xZero < graphPictureBox.Width - 20)
                    {
                        g.DrawLine(axisPen, xZero, 40, xZero, graphPictureBox.Height - 20);

                        // Подписи оси Y
                        for (double y = minY; y <= maxY; y += yRange / 8)
                        {
                            float screenY = graphPictureBox.Height - 20 - (float)(y - minY) * scaleY;
                            g.DrawLine(axisPen, xZero - 4, screenY, xZero + 4, screenY);

                            StringFormat format = new StringFormat();
                            format.Alignment = StringAlignment.Far;
                            format.LineAlignment = StringAlignment.Center;

                            using (Font font = new Font("Segoe UI", 8))
                            {
                                g.DrawString(y.ToString("F2"), font, Brushes.Black,
                                    xZero - 8, screenY, format);
                            }
                        }
                    }
                }

                // График функции с градиентом
                using (Pen graphPen = new Pen(secondaryColor, 3))
                {
                    PointF? prevPoint = null;
                    List<PointF> points = new List<PointF>();

                    for (double x = a; x <= b; x += step)
                    {
                        try
                        {
                            double y = f(x);
                            if (double.IsNaN(y) || double.IsInfinity(y))
                                continue;

                            float screenX = 20 + (float)(x - a) * scaleX;
                            float screenY = graphPictureBox.Height - 20 - (float)(y - minY) * scaleY;

                            PointF currentPoint = new PointF(screenX, screenY);
                            points.Add(currentPoint);

                            if (prevPoint.HasValue)
                            {
                                g.DrawLine(graphPen, prevPoint.Value, currentPoint);
                            }

                            prevPoint = currentPoint;
                        }
                        catch
                        {
                            prevPoint = null;
                        }
                    }

                    // Заливка под графиком
                    if (points.Count > 1)
                    {
                        using (Brush fillBrush = new SolidBrush(Color.FromArgb(30, 70, 130, 180)))
                        {
                            PointF[] fillPoints = new PointF[points.Count + 2];
                            points.CopyTo(fillPoints, 0);
                            fillPoints[points.Count] = new PointF(points[points.Count - 1].X, graphPictureBox.Height - 20);
                            fillPoints[points.Count + 1] = new PointF(points[0].X, graphPictureBox.Height - 20);
                            g.FillPolygon(fillBrush, fillPoints);
                        }
                    }
                }

                // Точка минимума
                if (minX >= a && minX <= b)
                {
                    try
                    {
                        double minYValue = f(minX);
                        float screenMinX = 20 + (float)(minX - a) * scaleX;
                        float screenMinY = graphPictureBox.Height - 20 - (float)(minYValue - minY) * scaleY;

                        // Большая заметная точка
                        using (Brush pointBrush = new SolidBrush(accentColor))
                        {
                            g.FillEllipse(pointBrush, screenMinX - 8, screenMinY - 8, 16, 16);
                        }
                        g.DrawEllipse(new Pen(Color.DarkRed, 2), screenMinX - 8, screenMinY - 8, 16, 16);

                        // Анимированный эффект (кольца)
                        using (Pen ripplePen = new Pen(Color.FromArgb(100, accentColor), 1))
                        {
                            g.DrawEllipse(ripplePen, screenMinX - 12, screenMinY - 12, 24, 24);
                            g.DrawEllipse(ripplePen, screenMinX - 16, screenMinY - 16, 32, 32);
                        }

                        // Подпись точки
                        string label = $"📍 Минимум: x = {minX:F4}, f(x) = {minYValue:F4}";
                        using (Font font = new Font("Segoe UI", 9, FontStyle.Bold))
                        {
                            SizeF textSize = g.MeasureString(label, font);
                            RectangleF textRect = new RectangleF(screenMinX + 20, screenMinY - 25, textSize.Width + 20, textSize.Height + 10);

                            // Фон подписи
                            using (Brush bgBrush = new SolidBrush(Color.FromArgb(240, 240, 240)))
                            {
                                g.FillRectangle(bgBrush, textRect);
                            }
                            g.DrawRectangle(new Pen(accentColor, 1), textRect.X, textRect.Y, textRect.Width, textRect.Height);

                            g.DrawString(label, font, new SolidBrush(accentColor),
                                textRect.X + 10, textRect.Y + 5);
                        }
                    }
                    catch { }
                }

                // Информационная панель
                Rectangle infoRect = new Rectangle(30, 55, 250, 100);
                using (Brush infoBrush = new SolidBrush(Color.FromArgb(230, 240, 250)))
                {
                    g.FillRectangle(infoBrush, infoRect);
                }
                g.DrawRectangle(new Pen(secondaryColor, 1), infoRect);

                using (Font infoFont = new Font("Segoe UI", 9))
                {
                    g.DrawString($"Функция: f(x) = {txtFunction.Text}",
                        infoFont, Brushes.Black, 40, 65);
                    g.DrawString($"Интервал: [{a:F2}, {b:F2}]",
                        infoFont, Brushes.Black, 40, 85);
                    g.DrawString($"Точность: ε = {txtEpsilon.Text}",
                        infoFont, Brushes.Black, 40, 105);
                    g.DrawString($"Итераций: ~{Math.Ceiling(Math.Log((b - a) / double.Parse(txtEpsilon.Text), 2))}",
                        infoFont, Brushes.Black, 40, 125);
                }
            }

            graphPictureBox.Image = bitmap;
        }

        private void CalculateMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFunction.Text))
                {
                    MessageBox.Show("Введите функцию f(x)", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!double.TryParse(txtA.Text.Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double a))
                {
                    MessageBox.Show("Некорректное значение a", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!double.TryParse(txtB.Text.Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double b))
                {
                    MessageBox.Show("Некорректное значение b", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!double.TryParse(txtEpsilon.Text.Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double epsilon))
                {
                    MessageBox.Show("Некорректное значение точности ε", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (epsilon <= 0)
                {
                    MessageBox.Show("Точность должна быть положительным числом", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (a >= b)
                {
                    MessageBox.Show("a должно быть меньше b", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Func<double, double> function = ParseFunction(txtFunction.Text);

                try
                {
                    double test1 = function(a);
                    double test2 = function(b);
                    double test3 = function((a + b) / 2);

                    if (double.IsNaN(test1) || double.IsInfinity(test1) ||
                        double.IsNaN(test2) || double.IsInfinity(test2) ||
                        double.IsNaN(test3) || double.IsInfinity(test3))
                    {
                        throw new Exception("Функция возвращает нечисловое значение");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка в функции: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double minX = DichotomyMethod(function, a, b, epsilon);
                double minY = function(minX);

                // Красивый вывод результатов
                txtResult.Text = $"╔══════════════════════════════════════════╗\r\n" +
                               $"║         РЕЗУЛЬТАТ РАСЧЕТА               ║\r\n" +
                               $"╚══════════════════════════════════════════╝\r\n\r\n" +
                               $"🎯 Найденный минимум функции:\r\n" +
                               $"   ┌─────────────────────────────┐\r\n" +
                               $"   │ x* = {minX,15:F8} │\r\n" +
                               $"   │ f(x*) = {minY,12:F8} │\r\n" +
                               $"   └─────────────────────────────┘\r\n\r\n" +
                               $"📊 Параметры расчета:\r\n" +
                               $"   • Функция: f(x) = {txtFunction.Text}\r\n" +
                               $"   • Интервал: [{a}, {b}]\r\n" +
                               $"   • Точность: ε = {epsilon}\r\n" +
                               $"   • Итераций: ~{Math.Ceiling(Math.Log((b - a) / epsilon, 2))}\r\n\r\n" +
                               $"⏱ Дата расчета: {DateTime.Now:dd.MM.yyyy HH:mm:ss}";

                DrawGraph(function, a, b, minX);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearMenuItem_Click(object sender, EventArgs e)
        {
            txtFunction.Text = "x^2 - 4*x + 4";
            txtA.Text = "0";
            txtB.Text = "5";
            txtEpsilon.Text = "0.001";
            txtResult.Text = "Введите функцию и параметры,\nзатем нажмите 'Найти минимум'";

            if (graphPictureBox.Image != null)
            {
                graphPictureBox.Image.Dispose();
                graphPictureBox.Image = null;
            }

            using (Graphics g = graphPictureBox.CreateGraphics())
            {
                DrawInitialMessage(g);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Инициализация начального вида
            using (Graphics g = graphPictureBox.CreateGraphics())
            {
                DrawInitialMessage(g);
            }
        }
    }
}