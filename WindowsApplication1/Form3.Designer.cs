namespace WindowsApplication1
{
    partial class PictureForm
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
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.whTextBox = new System.Windows.Forms.TextBox();
            this.whLabel = new System.Windows.Forms.Label();
            this.dataTextBox = new System.Windows.Forms.TextBox();
            this.dataLabel = new System.Windows.Forms.Label();
            this.pxlTextBox = new System.Windows.Forms.TextBox();
            this.failButton = new System.Windows.Forms.Button();
            this.okButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tlpMain.SuspendLayout();
            this.tlpBottom.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpMain.Controls.Add(this.tlpBottom, 0, 1);
            this.tlpMain.Controls.Add(this.panel1, 0, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 2;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpMain.Size = new System.Drawing.Size(1276, 949);
            this.tlpMain.TabIndex = 0;
            // 
            // tlpBottom
            // 
            this.tlpBottom.ColumnCount = 7;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 81F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 81F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 81F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlpBottom.Controls.Add(this.whTextBox, 6, 0);
            this.tlpBottom.Controls.Add(this.whLabel, 5, 0);
            this.tlpBottom.Controls.Add(this.dataTextBox, 4, 0);
            this.tlpBottom.Controls.Add(this.dataLabel, 2, 0);
            this.tlpBottom.Controls.Add(this.pxlTextBox, 3, 0);
            this.tlpBottom.Controls.Add(this.failButton, 1, 0);
            this.tlpBottom.Controls.Add(this.okButton, 0, 0);
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottom.Location = new System.Drawing.Point(3, 916);
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Size = new System.Drawing.Size(1270, 30);
            this.tlpBottom.TabIndex = 0;
            // 
            // whTextBox
            // 
            this.whTextBox.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.whTextBox.Enabled = false;
            this.whTextBox.Location = new System.Drawing.Point(1196, 5);
            this.whTextBox.Name = "whTextBox";
            this.whTextBox.Size = new System.Drawing.Size(71, 20);
            this.whTextBox.TabIndex = 0;
            this.whTextBox.Text = "1440x900";
            // 
            // whLabel
            // 
            this.whLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.whLabel.AutoSize = true;
            this.whLabel.Location = new System.Drawing.Point(1156, 8);
            this.whLabel.Name = "whLabel";
            this.whLabel.Size = new System.Drawing.Size(31, 13);
            this.whLabel.TabIndex = 1;
            this.whLabel.Text = "WxH";
            // 
            // dataTextBox
            // 
            this.dataTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dataTextBox.Location = new System.Drawing.Point(273, 5);
            this.dataTextBox.Name = "dataTextBox";
            this.dataTextBox.Size = new System.Drawing.Size(877, 20);
            this.dataTextBox.TabIndex = 3;
            // 
            // dataLabel
            // 
            this.dataLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.dataLabel.AutoSize = true;
            this.dataLabel.Location = new System.Drawing.Point(166, 8);
            this.dataLabel.Name = "dataLabel";
            this.dataLabel.Size = new System.Drawing.Size(20, 13);
            this.dataLabel.TabIndex = 4;
            this.dataLabel.Text = "pxl";
            // 
            // pxlTextBox
            // 
            this.pxlTextBox.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.pxlTextBox.Enabled = false;
            this.pxlTextBox.Location = new System.Drawing.Point(196, 5);
            this.pxlTextBox.Name = "pxlTextBox";
            this.pxlTextBox.Size = new System.Drawing.Size(71, 20);
            this.pxlTextBox.TabIndex = 5;
            this.pxlTextBox.Text = "0, 0";
            // 
            // failButton
            // 
            this.failButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.failButton.DialogResult = System.Windows.Forms.DialogResult.No;
            this.failButton.Location = new System.Drawing.Point(84, 3);
            this.failButton.Name = "failButton";
            this.failButton.Size = new System.Drawing.Size(75, 23);
            this.failButton.TabIndex = 6;
            this.failButton.Text = "FAIL";
            this.failButton.UseVisualStyleBackColor = true;
            // 
            // okButton
            // 
            this.okButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(3, 3);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(75, 23);
            this.okButton.TabIndex = 2;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1270, 907);
            this.panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(587, 416);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseUp);
            // 
            // PictureForm
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1276, 949);
            this.Controls.Add(this.tlpMain);
            this.MinimizeBox = false;
            this.Name = "PictureForm";
            this.Text = "TSR Image";
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.PictureForm_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.PictureForm_DragEnter);
            this.tlpMain.ResumeLayout(false);
            this.tlpBottom.ResumeLayout(false);
            this.tlpBottom.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        public System.Windows.Forms.TextBox whTextBox;
        private System.Windows.Forms.Label whLabel;
        public System.Windows.Forms.Button okButton;
        public System.Windows.Forms.TextBox dataTextBox;
        private System.Windows.Forms.Label dataLabel;
        public System.Windows.Forms.TextBox pxlTextBox;
        public System.Windows.Forms.Button failButton;
        public System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.PictureBox pictureBox1;
    }
}