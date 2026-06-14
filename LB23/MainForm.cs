using System;
using System.Drawing;
using System.Windows.Forms;

public class MainForm : Form
{
    private TextBox txtA;
    private Button btnDraw;
    private Label lblA;
    private double a = 30.0;

    public MainForm()
    {
        this.Text = "Графік функції";
        this.Size = new Size(800, 600);
        this.Paint += MainForm_Paint;

        lblA = new Label();
        lblA.Text = "Коефіцієнт a:";
        lblA.Location = new Point(10, 15);
        lblA.AutoSize = true;

        txtA = new TextBox();
        txtA.Location = new Point(100, 12);
        txtA.Text = "30";

        btnDraw = new Button();
        btnDraw.Text = "Побудувати";
        btnDraw.Location = new Point(220, 10);
        btnDraw.Click += BtnDraw_Click;

        this.Controls.Add(lblA);
        this.Controls.Add(txtA);
        this.Controls.Add(btnDraw);
    }

    private void BtnDraw_Click(object sender, EventArgs e)
    {
        if (double.TryParse(txtA.Text, out double parsedA))
        {
            if (parsedA != 0)
            {
                a = parsedA;
            }
            else
            {
                a = 1.0;
            }
        }
        else
        {
            a = 30.0;
        }
        this.Invalidate();
    }

    private void MainForm_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Color.White);

        int width = this.ClientSize.Width;
        int height = this.ClientSize.Height;

        int centerX = width / 2;
        int centerY = height / 2;

        Pen axisPen = new Pen(Color.Black, 2);
        g.DrawLine(axisPen, 0, centerY, width, centerY);
        g.DrawLine(axisPen, centerX, 0, centerX, height);

        Font font = new Font("Arial", 10);
        Brush brush = Brushes.Black;

        if (width > 50)
        {
            g.DrawString("X", font, brush, width - 20, centerY + 5);
        }
        else
        {

        }

        if (height > 50)
        {
            g.DrawString("Y", font, brush, centerX + 5, 10);
        }
        else
        {

        }

        Pen graphPen = new Pen(Color.Red, 2);

        double tMin = -50.0;
        double tMax = 50.0;
        double step = 0.05;

        float prevX = 0;
        float prevY = 0;
        bool isFirst = true;

        for (double t = tMin; t <= tMax; t += step)
        {
            double xMath = a * (t - Math.Sin(t));
            double yMath = a * (t - Math.Cos(t));

            float screenX = 0;
            float screenY = 0;

            if (xMath > -100000)
            {
                if (xMath < 100000)
                {
                    screenX = centerX + (float)xMath;
                }
                else
                {
                    screenX = centerX + 100000;
                }
            }
            else
            {
                screenX = centerX - 100000;
            }

            if (yMath > -100000)
            {
                if (yMath < 100000)
                {
                    screenY = centerY - (float)yMath;
                }
                else
                {
                    screenY = centerY - 100000;
                }
            }
            else
            {
                screenY = centerY + 100000;
            }

            if (isFirst)
            {
                prevX = screenX;
                prevY = screenY;
                isFirst = false;
            }
            else
            {
                if (screenX > -2000)
                {
                    if (screenX < 3000)
                    {
                        if (screenY > -2000)
                        {
                            if (screenY < 3000)
                            {
                                g.DrawLine(graphPen, prevX, prevY, screenX, screenY);
                            }
                            else
                            {

                            }
                        }
                        else
                        {

                        }
                    }
                    else
                    {

                    }
                }
                else
                {

                }

                prevX = screenX;
                prevY = screenY;
            }
        }
    }
}