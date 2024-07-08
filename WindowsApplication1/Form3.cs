using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsApplication1
{
    public partial class PictureForm : Form
    {
        private Point initialMousePos;
        public PictureForm()
        {
            InitializeComponent();
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            pxlTextBox.Text = e.X.ToString() + ", " + e.Y.ToString();
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            initialMousePos = e.Location;
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            Point finalMousePos = e.Location;
            // get the rectangle LTRB coordinates
            int xMin = Math.Min(this.initialMousePos.X, finalMousePos.X);
            int xMax = Math.Max(this.initialMousePos.X, finalMousePos.X);
            int yMin = Math.Min(this.initialMousePos.Y, finalMousePos.Y);
            int yMax = Math.Max(this.initialMousePos.Y, finalMousePos.Y);
            //Rectangle drawnRect = Rectangle.FromLTRB(this.initialMousePos.X, this.initialMousePos.Y, finalMousePos.X, finalMousePos.Y);
            Rectangle drawnRect = Rectangle.FromLTRB(xMin, yMin, xMax, yMax);
            using (Pen pen = new Pen(Color.Red, 2))
            {
                pictureBox1.CreateGraphics().DrawRectangle(pen, drawnRect);
            }
            if (dataTextBox.Text == "")
            {
                dataTextBox.Text = xMin.ToString() + ","
                                 + yMin.ToString() + ","
                                 + (xMax - xMin).ToString() + ","
                                 + (yMax - yMin).ToString();
            }
            else
            {
                dataTextBox.Text += ";" + xMin.ToString() + ","
                                 + yMin.ToString() + ","
                                 + (xMax - xMin).ToString() + ","
                                 + (yMax - yMin).ToString();
            }
        }

        private void PictureForm_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                try
                {
                    //load the first file
                    this.pictureBox1.Image = new Bitmap(files[0]);
                    this.pictureBox1.Size = this.pictureBox1.Image.Size;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return;
                }
            }
        }

        private void PictureForm_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }


    }
}
