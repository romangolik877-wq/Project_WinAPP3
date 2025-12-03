using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinAPP3
{
    public partial class Form1 : Form
    {

        private readonly Point[] points;
        private object btn;
        private object to;
        private object open;

        public Form1()
        {
            InitializeComponent();
            this.Paint += Form1_Paint;




            Point[] points = new Point[]
            {
                new Point(50, 200),
                new Point(100, 150),
                new Point(150, 100),
                new Point(200, 50),
                new Point(250, 100),
                new Point(300, 150),
                new Point(350, 200)
            };
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;


            foreach (var point in points)
            {
                g.FillEllipse(Brushes.Red, point.X - 3, point.Y - 3, 6, 6);
            }


            g.DrawLines(Pens.Blue, points);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (Graphics g = this.CreateGraphics())
            {
                var size = this.ClientSize;



                int centerX = size.Width / 2;
                int centerY = size.Height / 2;


                Point[] points = new Point[]
                {
                new Point(centerX + 50, centerY + 100),
                new Point(centerX + 100, centerY + 50),
                new Point(centerX + 150, centerY),
                new Point(centerX + 200, centerY - 50),
                new Point(centerX + 250, centerY - 100),
                new Point(centerX + 300, centerY - 50),
                new Point(centerX + 350, centerY)
                };

                // Рисуем точки
                foreach (var point in points)
                {
                    g.FillEllipse(Brushes.Red, point.X - 3, point.Y - 3, 6, 6);
                }


                g.DrawLines(Pens.Blue, points);
            }
        }

        private void btn_Click(object sender, EventArgs e)
        {
            // Получаем объект Graphics для рисования на форме
            using (Graphics g = this.CreateGraphics())
            {
                // Например, рисуем на форме
                // Например, рисуем линию
                g.DrawLine(Pens.Black, 10, 10, 100, 100);
            }
        }
    }
}




