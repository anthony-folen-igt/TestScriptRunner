namespace WindowsApplication1
{
    partial class FindForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FindForm));
            this.tlpFindMain = new System.Windows.Forms.TableLayoutPanel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.findPage = new System.Windows.Forms.TabPage();
            this.tlpFindPage = new System.Windows.Forms.TableLayoutPanel();
            this.findWhatLabel = new System.Windows.Forms.Label();
            this.findComboBox = new System.Windows.Forms.ComboBox();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.findNextButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.findPrevButton = new System.Windows.Forms.Button();
            this.tlpFindMain.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.findPage.SuspendLayout();
            this.tlpFindPage.SuspendLayout();
            this.tlpBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpFindMain
            // 
            this.tlpFindMain.BackColor = System.Drawing.Color.Transparent;
            this.tlpFindMain.ColumnCount = 1;
            this.tlpFindMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFindMain.Controls.Add(this.tabControl1, 0, 0);
            this.tlpFindMain.Controls.Add(this.tlpBottom, 0, 1);
            this.tlpFindMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFindMain.Location = new System.Drawing.Point(0, 0);
            this.tlpFindMain.Name = "tlpFindMain";
            this.tlpFindMain.RowCount = 2;
            this.tlpFindMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFindMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpFindMain.Size = new System.Drawing.Size(397, 202);
            this.tlpFindMain.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.findPage);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(3, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(391, 146);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.TabStop = false;
            // 
            // findPage
            // 
            this.findPage.Controls.Add(this.tlpFindPage);
            this.findPage.Location = new System.Drawing.Point(4, 22);
            this.findPage.Name = "findPage";
            this.findPage.Padding = new System.Windows.Forms.Padding(3);
            this.findPage.Size = new System.Drawing.Size(383, 120);
            this.findPage.TabIndex = 0;
            this.findPage.Text = "Find";
            this.findPage.UseVisualStyleBackColor = true;
            // 
            // tlpFindPage
            // 
            this.tlpFindPage.BackColor = System.Drawing.Color.Transparent;
            this.tlpFindPage.ColumnCount = 2;
            this.tlpFindPage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tlpFindPage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFindPage.Controls.Add(this.findWhatLabel, 0, 0);
            this.tlpFindPage.Controls.Add(this.findComboBox, 1, 0);
            this.tlpFindPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFindPage.Location = new System.Drawing.Point(3, 3);
            this.tlpFindPage.Name = "tlpFindPage";
            this.tlpFindPage.RowCount = 2;
            this.tlpFindPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44.55445F));
            this.tlpFindPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55.44555F));
            this.tlpFindPage.Size = new System.Drawing.Size(377, 114);
            this.tlpFindPage.TabIndex = 0;
            // 
            // findWhatLabel
            // 
            this.findWhatLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.findWhatLabel.AutoSize = true;
            this.findWhatLabel.Location = new System.Drawing.Point(9, 18);
            this.findWhatLabel.Name = "findWhatLabel";
            this.findWhatLabel.Size = new System.Drawing.Size(56, 13);
            this.findWhatLabel.TabIndex = 0;
            this.findWhatLabel.Text = "Find what:";
            this.findWhatLabel.Click += new System.EventHandler(this.findWhatLabel_Click);
            // 
            // findComboBox
            // 
            this.findComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.findComboBox.FormattingEnabled = true;
            this.findComboBox.Location = new System.Drawing.Point(78, 14);
            this.findComboBox.Name = "findComboBox";
            this.findComboBox.Size = new System.Drawing.Size(296, 21);
            this.findComboBox.TabIndex = 1;
            this.findComboBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.findComboBox_KeyUp);
            // 
            // tlpBottom
            // 
            this.tlpBottom.BackColor = System.Drawing.Color.Transparent;
            this.tlpBottom.ColumnCount = 4;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tlpBottom.Controls.Add(this.findNextButton, 2, 0);
            this.tlpBottom.Controls.Add(this.closeButton, 3, 0);
            this.tlpBottom.Controls.Add(this.findPrevButton, 1, 0);
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottom.Location = new System.Drawing.Point(3, 155);
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpBottom.Size = new System.Drawing.Size(391, 44);
            this.tlpBottom.TabIndex = 1;
            // 
            // findNextButton
            // 
            this.findNextButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.findNextButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.findNextButton.Location = new System.Drawing.Point(211, 10);
            this.findNextButton.Name = "findNextButton";
            this.findNextButton.Size = new System.Drawing.Size(75, 23);
            this.findNextButton.TabIndex = 2;
            this.findNextButton.Text = "Find Next";
            this.findNextButton.UseVisualStyleBackColor = true;
            // 
            // closeButton
            // 
            this.closeButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.closeButton.Location = new System.Drawing.Point(306, 10);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(75, 23);
            this.closeButton.TabIndex = 3;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            // 
            // findPrevButton
            // 
            this.findPrevButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.findPrevButton.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.findPrevButton.Location = new System.Drawing.Point(116, 10);
            this.findPrevButton.Name = "findPrevButton";
            this.findPrevButton.Size = new System.Drawing.Size(75, 23);
            this.findPrevButton.TabIndex = 4;
            this.findPrevButton.Text = "Find Prev";
            this.findPrevButton.UseVisualStyleBackColor = true;
            // 
            // FindForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(397, 202);
            this.Controls.Add(this.tlpFindMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FindForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Find";
            this.Activated += new System.EventHandler(this.FindForm_Activated);
            this.tlpFindMain.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.findPage.ResumeLayout(false);
            this.tlpFindPage.ResumeLayout(false);
            this.tlpFindPage.PerformLayout();
            this.tlpBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFindMain;
        private System.Windows.Forms.TabPage findPage;
        private System.Windows.Forms.TableLayoutPanel tlpFindPage;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        public System.Windows.Forms.ComboBox findComboBox;
        public System.Windows.Forms.TabControl tabControl1;
        public System.Windows.Forms.Label findWhatLabel;
        public System.Windows.Forms.Button findNextButton;
        public System.Windows.Forms.Button closeButton;
        public System.Windows.Forms.Button findPrevButton;
    }
}