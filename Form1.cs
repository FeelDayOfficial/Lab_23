using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab_23
{
    public partial class Form1 : Form
    {
        private double k = 40;
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonDraw_Click(object sender, EventArgs e)
        {
            double temp;
            if (double.TryParse(inputA.Text, out temp))
            {
                k = temp;
                Refresh();
            }
            else
            {
                MessageBox.Show("Помилка вводу!");
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics canvas = e.Graphics;
            canvas.Clear(Color.White);

            DrawAxes(canvas);
            DrawCurve(canvas);
        }

        private void DrawAxes(Graphics g)
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            int midX = w / 2;
            int midY = h / 2;

            double scale = Math.Min(w, h) / 220.0;

            Pen p = new Pen(Color.Black, 2);
            Pen grid = new Pen(Color.Gainsboro);

            Font f = new Font("Tahoma", 7);

            for (int i = -100; i <= 100; i += 10)
            {
                float x = (float)(midX + i * scale);
                float y = (float)(midY - i * scale);

                g.DrawLine(grid, x, 0, x, h);
                g.DrawLine(grid, 0, y, w, y);
            }

            g.DrawLine(p, 0, midY, w, midY);
            g.DrawLine(p, midX, 0, midX, h);

            g.DrawString("X", Font, Brushes.Black, w - 25, midY - 20);
            g.DrawString("Y", Font, Brushes.Black, midX + 5, 5);

            for (int i = -100; i <= 100; i += 20)
            {
                float x = (float)(midX + i * scale);
                float y = (float)(midY - i * scale);

                if (i != 0)
                {
                    g.DrawString(i.ToString(), f, Brushes.Black, x - 10, midY + 5);
                    g.DrawString(i.ToString(), f, Brushes.Black, midX + 5, y - 7);
                }
            }
        }

        private void DrawCurve(Graphics g)
        {
            int cx = ClientSize.Width / 2;
            int cy = ClientSize.Height / 2;

            double scale = Math.Min(ClientSize.Width, ClientSize.Height) / 220.0;

            Pen pen = new Pen(Color.DarkRed, 2);

            PointF[] points = new PointF[2000];
            int index = 0;

            for (double t = 0; t <= 2 * Math.PI; t += 0.01)
            {
                double x = k * Math.Cos(t) * (1 + Math.Cos(t));
                double y = k * Math.Sin(t) * (1 + Math.Cos(t));

                float px = (float)(cx + x * scale);
                float py = (float)(cy - y * scale);

                points[index++] = new PointF(px, py);
            }

            if (index > 1)
            {
                g.DrawLines(pen, points);
            }
        }
    }
}