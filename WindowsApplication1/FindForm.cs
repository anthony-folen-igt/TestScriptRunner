using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WindowsApplication1
{
    public partial class FindForm : Form
    {
        public MasterForm MyParentForm;

        public FindForm()
        {
            InitializeComponent();
            //MyParentForm = myParentForm;
        }

        private void FindForm_Activated(object sender, EventArgs e)
        {
            findComboBox.Focus();
        }

        private void findComboBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                DialogResult = DialogResult.OK;
        }

        private void findWhatLabel_Click(object sender, EventArgs e)
        {

        }
    }
}