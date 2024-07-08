using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WindowsApplication1
{
    public partial class Form1 : Form
    {

        public MasterForm MyParentForm;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //textBox2.Focus();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            int textLength = textBox1.Text.Length;
            int textLines = textBox1.GetLineFromCharIndex(textLength) + 1;
            
            if (textLines > 30)
            {
                this.Size = new Size(522, 500);
                label1.Visible = true;
            }
            else if (textLines < 2)
            {
                label1.Visible = false;
                this.Size = new Size(522, 132);
            }
            else
            {
                this.Size = new Size(522, (368 * textLines / 30) + 132);
            }
     
            //MessageBox.Show("Lines=" + textLines.ToString() + "\n" + "Height=" + this.Size.Height.ToString());
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            if(textBox2.Visible)
                textBox2.Focus();
        }

        private void textBox2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DialogResult = DialogResult.OK;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Close Variable Window
            if (this.Text == "Variables")
            {
                this.Close();
            }
            //else if (this.Text == "Exception")
            //{
            //    if (MyParentForm.exWindowShown)
            //        MyParentForm.exWindowShown = false;
            //    this.Close();
            //}
            //Close Prompt Window
            else if (button1.Text == "CONTINUE")
            {
                //MyParentForm.button3.Enabled = true;
                if (MyParentForm.button3.Enabled && MyParentForm.button3.Text != "Pause Auto Test")
                    MyParentForm.button3_Click("Form1", e);
                this.Close();

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Save updated Variables
            if (this.Text == "Variables")
            {
                for (int i = 0; i < textBox1.Lines.Length; i++)
                {
                    string lineText = textBox1.Lines[i];
                    if (lineText.Length > 3 && lineText.Contains("=\""))
                    {
                        string key = lineText.Split('=')[0];
                        string val = lineText.Substring(0, lineText.Length - 1);
                        val = val.Substring(val.IndexOf("=") + 2);
                        if (MyParentForm.dynamicVariables.ContainsKey(key))
                            MyParentForm.dynamicVariables[key] = val;
                        else
                            MyParentForm.dynamicVariables.Add(key, val);
                    }
                }
                this.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Clear all Variables
            if (this.Text == "Variables")
            {
                if (MessageBox.Show("Are you sure you want to Clear all variables", "Clear Variables?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    MyParentForm.dynamicVariables.Clear();
                this.Close();
            }
        }
    }
}