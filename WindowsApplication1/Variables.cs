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
    public partial class Variables : Form
    {
        public delegate void FormSavedEventHandler(object sender, EventArgs args, SortedList<string, string> newVariableList);
        public FormSavedEventHandler FormSavedEvent;

        public Variables()
        {
            InitializeComponent();
        }

        // Initialize the datagridview with the internal list from the MasterForm.
        public Variables(SortedList<string, string> vars)
        {
            InitializeComponent();

            foreach (KeyValuePair<string, string> pair in vars)
            {
                int rowIndex = dataGridVariables.Rows.Add();
                dataGridVariables[0, rowIndex].Value = pair.Key;
                dataGridVariables[1, rowIndex].Value = pair.Value;
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            SaveChanges();

            // Close form
            Close();
        }

        private void SaveChanges()
        {
            SortedList<string, string> newVariableList = new SortedList<string, string>();
            // Create new list to send back to masterform.

            // Since adding rows by users is enabled, the row count is one more than it should be.
            for (int i = 0; i < (dataGridVariables.Rows.Count - 1); i++)
            {
                // If the name is null do not save the variable.
                if (dataGridVariables[0, i].Value == null)
                    continue;
                // If the value is null change it to an empty string or it will cause an exception.
                if (dataGridVariables[1, i].Value == null)
                    dataGridVariables[1, i].Value = string.Empty;

                string key = dataGridVariables[0, i].Value.ToString();
                string val = dataGridVariables[1, i].Value.ToString();
                if (newVariableList.ContainsKey(key))
                    newVariableList[key] = val;
                else
                    newVariableList.Add(key, val);
            }

            // Send event
            if (FormSavedEvent != null)
            {
                FormSavedEvent(this, new EventArgs(), newVariableList);
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            DialogResult continueYesNo = MessageBox.Show(@"Are you sure you want to clear all variables?", @"Clear Variables", MessageBoxButtons.YesNo);
            if (continueYesNo == DialogResult.No)
                return;
            dataGridVariables.Rows.Clear();
            SaveChanges();
            Close();
        }

        private void Variables_Load(object sender, EventArgs e)
        {
            dataGridVariables.ClearSelection();
        }

        // Do not allow either the name to be blank.
        private void dataGridVariables_RowValidating(object sender, DataGridViewCellCancelEventArgs e)
        {
            if ((dataGridVariables[0, e.RowIndex].Value == null) && (dataGridVariables[1, e.RowIndex].Value != null))
            {
                MessageBox.Show("Name cannot be empty.");
                e.Cancel = true;
            }

            // Stop the RowValidating event from being triggered when the datagridview loses focus
            dataGridVariables.CurrentRow.DataGridView.EndEdit();
       }

        private void dataGridVariables_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dataGridVariables_KeyDown(object sender, KeyEventArgs e)
        {
            // Allow individual cells to be deleted with the delete key when it's not in edit mode.
            if (e.KeyCode == Keys.Delete)
            {
                for (int i = 0; i < dataGridVariables.SelectedCells.Count; i++)
                    dataGridVariables.SelectedCells[i].Value = null;
            }

            // If the user hits escape they want to undo their editing.
            if (e.KeyCode == Keys.Escape)
            {
                dataGridVariables.CurrentRow.DataGridView.EndEdit();
            }

            // Allow the user to paste text into the selected cell without needing to select it first.
            if ((e.Control == true) && (e.KeyCode == Keys.V))
            {
                // Get selected cell.  If more than one is selected, use the first one.
                if (dataGridVariables.SelectedCells.Count > 0)
                    dataGridVariables.SelectedCells[0].Value = Clipboard.GetText();
            }
        }

        // Allow users to restore the variables from within the variables form.
        private void restoreVariablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserVariables userVariables = new UserVariables();
            try
            {
                // Load variables from TSR.
                userVariables.LoadTSRVariables();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(@"Error restoring variables: " + ex.InnerException);
                return;
            }

            // Clear current list
            dataGridVariables.Rows.Clear();

            // Load values into datagrid
            SortedList<string, string> newVariableList = new SortedList<string, string>();
            foreach (XmlVariable variable in userVariables.VariableList)
            {
                if (newVariableList.ContainsKey(variable.Name))
                    newVariableList[variable.Name] = variable.VariableValue;
                else
                    newVariableList.Add(variable.Name, variable.VariableValue);

                int rowIndex = dataGridVariables.Rows.Add();
                dataGridVariables[0, rowIndex].Value = variable.Name;
                dataGridVariables[1, rowIndex].Value = variable.VariableValue;
            }

            // Send event so internal list for MasterForm will be updated.
            if (FormSavedEvent != null)
            {
                FormSavedEvent(this, new EventArgs(), newVariableList);
            }

        }
    }
}
