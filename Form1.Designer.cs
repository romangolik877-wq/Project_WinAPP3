using System.Drawing;
using System;
using System.Windows.Forms;

namespace WinAPP3
{
    partial class Form1 : Form
    {
        
        private Point[] points1;

        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        
        private void InitializeComponent()
        {
            this.SuspendLayout();
           
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            this.ResumeLayout(false);
        }

        #endregion

        
        private void Form_Load(object sender, EventArgs e)
        {
           
            var size = this.ClientSize;
            int centerX = size.Width / 2;
            int centerY = size.Height / 2;

            Point [] points = new Point[]
            {
                new Point(centerX + 50, centerY + 100),
                new Point(centerX + 100, centerY + 50),
                new Point(centerX + 150, centerY),
                new Point(centerX + 200, centerY - 50)
            };
        }
    }
}


    