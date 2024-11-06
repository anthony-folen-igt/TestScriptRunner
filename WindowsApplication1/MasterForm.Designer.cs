namespace WindowsApplication1
{
    partial class MasterForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MasterForm));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importVariablesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importG2SLogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.connectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolGuideToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.saveAsToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonDisconnect = new System.Windows.Forms.ToolStripButton();
            this.button3 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TestListViewMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.clearSelectedResultsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearAllResultsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addCommentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insertRowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteRowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stopTestHereToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.padConnectButton = new System.Windows.Forms.Button();
            this.sasConnectButton = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.sasAddressTextBox = new System.Windows.Forms.TextBox();
            this.sasAddressLabel = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.logFailuesButton = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tlpSerialTab = new System.Windows.Forms.TableLayoutPanel();
            this.tlpSasLeft = new System.Windows.Forms.TableLayoutPanel();
            this.voucherCheckBox = new System.Windows.Forms.CheckBox();
            this.voucherTextBox = new System.Windows.Forms.TextBox();
            this.voucherComboBox = new System.Windows.Forms.ComboBox();
            this.sasTextBox = new System.Windows.Forms.RichTextBox();
            this.padTextBox = new System.Windows.Forms.RichTextBox();
            this.tlpSasRight = new System.Windows.Forms.TableLayoutPanel();
            this.sasCommComboBox = new System.Windows.Forms.ComboBox();
            this.echoCheckBox = new System.Windows.Forms.CheckBox();
            this.showSasTxCheckBox = new System.Windows.Forms.CheckBox();
            this.SasAutoCheckBox = new System.Windows.Forms.CheckBox();
            this.tlpLeftPad = new System.Windows.Forms.TableLayoutPanel();
            this.padCommandLabel = new System.Windows.Forms.Label();
            this.padEtherCheckBox = new System.Windows.Forms.CheckBox();
            this.serialCleanupCheckBox = new System.Windows.Forms.CheckBox();
            this.eventLoggerCheckBox = new System.Windows.Forms.CheckBox();
            this.tlpPadRight = new System.Windows.Forms.TableLayoutPanel();
            this.padCommComboBox = new System.Windows.Forms.ComboBox();
            this.padCommandTextBox = new System.Windows.Forms.TextBox();
            this.padIpsComboBox = new System.Windows.Forms.ComboBox();
            this.etherPadPortTextBox = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tlpG2sTab = new System.Windows.Forms.TableLayoutPanel();
            this.G2SMessagesListView = new System.Windows.Forms.ListView();
            this.EGMIDColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.MessageColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CmdIDColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SessionIDColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DirectionColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TimeColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.g2sMessagesContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.deleteMessageMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteALLMessagesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findG2SmessageMNI = new System.Windows.Forms.ToolStripMenuItem();
            this.reSendToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editAndReSendToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.EventsAndErrorsListView = new System.Windows.Forms.ListView();
            this.EGMIDColumnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CodeColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TitleColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TimeColumnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.eventsContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.deleteSelectedEventMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteALLEventsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findEventsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findAssociationMessageMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ConnectedEGMsListView = new System.Windows.Forms.ListView();
            this.EGMIDHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.EGMIPAddressHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HostIDHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ConnectedOnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.EGMsContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.removeEGMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tlpG2StopLeft = new System.Windows.Forms.TableLayoutPanel();
            this.serverPortLabel = new System.Windows.Forms.Label();
            this.serverPortTextBox = new System.Windows.Forms.TextBox();
            this.editG2SmsgCheckBox = new System.Windows.Forms.CheckBox();
            this.validCommandIdCheckBox = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ProgressiveCheckBox = new System.Windows.Forms.CheckBox();
            this.PlayerContextCheckBox = new System.Windows.Forms.CheckBox();
            this.alphaCheckBox = new System.Windows.Forms.CheckBox();
            this.g2sCleanupCheckBox = new System.Windows.Forms.CheckBox();
            this.g2sExceptionCheckBox = new System.Windows.Forms.CheckBox();
            this.tlpTop = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCenter = new System.Windows.Forms.TableLayoutPanel();
            this.StopBox = new System.Windows.Forms.CheckBox();
            this.warningSoundsCheckBox = new System.Windows.Forms.CheckBox();
            this.testSpeedTextBox = new System.Windows.Forms.TextBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.TLPBottom = new System.Windows.Forms.TableLayoutPanel();
            this.TLPSubBottom = new System.Windows.Forms.TableLayoutPanel();
            this.testScriptLabel = new System.Windows.Forms.Label();
            this.sheetNumberLabel = new System.Windows.Forms.Label();
            this.sheetsComboBox = new System.Windows.Forms.ComboBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.TestListViewMenuStrip.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tlpSerialTab.SuspendLayout();
            this.tlpSasLeft.SuspendLayout();
            this.tlpSasRight.SuspendLayout();
            this.tlpLeftPad.SuspendLayout();
            this.tlpPadRight.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tlpG2sTab.SuspendLayout();
            this.g2sMessagesContextMenuStrip.SuspendLayout();
            this.eventsContextMenuStrip.SuspendLayout();
            this.EGMsContextMenuStrip.SuspendLayout();
            this.tlpG2StopLeft.SuspendLayout();
            this.tlpTop.SuspendLayout();
            this.tlpCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.TLPBottom.SuspendLayout();
            this.TLPSubBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.optionsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(6, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1209, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.importVariablesToolStripMenuItem,
            this.importG2SLogToolStripMenuItem,
            this.connectToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(54, 29);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openToolStripMenuItem.Size = new System.Drawing.Size(248, 34);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // importVariablesToolStripMenuItem
            // 
            this.importVariablesToolStripMenuItem.Name = "importVariablesToolStripMenuItem";
            this.importVariablesToolStripMenuItem.Size = new System.Drawing.Size(248, 34);
            this.importVariablesToolStripMenuItem.Text = "Restore Variables";
            this.importVariablesToolStripMenuItem.Click += new System.EventHandler(this.importVariablesToolStripMenuItem_Click);
            // 
            // importG2SLogToolStripMenuItem
            // 
            this.importG2SLogToolStripMenuItem.Name = "importG2SLogToolStripMenuItem";
            this.importG2SLogToolStripMenuItem.Size = new System.Drawing.Size(248, 34);
            this.importG2SLogToolStripMenuItem.Text = "Import G2S Log";
            this.importG2SLogToolStripMenuItem.Click += new System.EventHandler(this.importG2SLogToolStripMenuItem_Click);
            // 
            // connectToolStripMenuItem
            // 
            this.connectToolStripMenuItem.Name = "connectToolStripMenuItem";
            this.connectToolStripMenuItem.Size = new System.Drawing.Size(248, 34);
            this.connectToolStripMenuItem.Text = "Exit";
            this.connectToolStripMenuItem.Click += new System.EventHandler(this.connectToolStripMenuItem_Click);
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.Enabled = false;
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(92, 29);
            this.optionsToolStripMenuItem.Text = "Options";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolGuideToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(65, 29);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // toolGuideToolStripMenuItem
            // 
            this.toolGuideToolStripMenuItem.Name = "toolGuideToolStripMenuItem";
            this.toolGuideToolStripMenuItem.Size = new System.Drawing.Size(199, 34);
            this.toolGuideToolStripMenuItem.Text = "Tool Guide";
            this.toolGuideToolStripMenuItem.Click += new System.EventHandler(this.toolGuideToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(199, 34);
            this.aboutToolStripMenuItem.Text = "About TSR";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveAsToolStripButton,
            this.toolStripButtonDisconnect});
            this.toolStrip1.Location = new System.Drawing.Point(0, 33);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.toolStrip1.Size = new System.Drawing.Size(1209, 33);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // saveAsToolStripButton
            // 
            this.saveAsToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.saveAsToolStripButton.Enabled = false;
            this.saveAsToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("saveAsToolStripButton.Image")));
            this.saveAsToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.saveAsToolStripButton.Name = "saveAsToolStripButton";
            this.saveAsToolStripButton.Size = new System.Drawing.Size(34, 28);
            this.saveAsToolStripButton.Text = "Save Results";
            this.saveAsToolStripButton.Click += new System.EventHandler(this.saveAsToolStripButton_Click);
            // 
            // toolStripButtonDisconnect
            // 
            this.toolStripButtonDisconnect.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonDisconnect.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonDisconnect.Image")));
            this.toolStripButtonDisconnect.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonDisconnect.Name = "toolStripButtonDisconnect";
            this.toolStripButtonDisconnect.Size = new System.Drawing.Size(34, 28);
            this.toolStripButtonDisconnect.Text = "Serial Disconnect";
            this.toolStripButtonDisconnect.Click += new System.EventHandler(this.toolStripButtonDisconnect_Click);
            // 
            // button3
            // 
            this.button3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.button3.Location = new System.Drawing.Point(4, 5);
            this.button3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(168, 34);
            this.button3.TabIndex = 6;
            this.button3.Text = "Start Auto Test";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // listView1
            // 
            this.listView1.AllowDrop = true;
            this.listView1.BackColor = System.Drawing.SystemColors.Window;
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader10,
            this.columnHeader11,
            this.columnHeader12});
            this.listView1.ContextMenuStrip = this.TestListViewMenuStrip;
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(4, 5);
            this.listView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.listView1.MultiSelect = false;
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(1197, 395);
            this.listView1.TabIndex = 11;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            this.listView1.DragDrop += new System.Windows.Forms.DragEventHandler(this.listView1_DragDrop);
            this.listView1.DragEnter += new System.Windows.Forms.DragEventHandler(this.listView1_DragEnter);
            this.listView1.DoubleClick += new System.EventHandler(this.listView1_DoubleClick);
            this.listView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listView1_KeyDown);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Results";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Trial";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Test Type";
            this.columnHeader3.Width = 67;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Description";
            this.columnHeader4.Width = 86;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Input1";
            this.columnHeader5.Width = 70;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Input2";
            this.columnHeader6.Width = 68;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Input3";
            this.columnHeader7.Width = 68;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Input4";
            this.columnHeader8.Width = 70;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Debug";
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "Attempts";
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "Retries";
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "Go Back";
            // 
            // TestListViewMenuStrip
            // 
            this.TestListViewMenuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.TestListViewMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clearSelectedResultsToolStripMenuItem,
            this.clearAllResultsToolStripMenuItem,
            this.findToolStripMenuItem,
            this.addCommentToolStripMenuItem,
            this.insertRowToolStripMenuItem,
            this.deleteRowToolStripMenuItem,
            this.stopTestHereToolStripMenuItem});
            this.TestListViewMenuStrip.Name = "TestListViewMenuStrip";
            this.TestListViewMenuStrip.Size = new System.Drawing.Size(255, 228);
            this.TestListViewMenuStrip.Text = "Test List Select";
            // 
            // clearSelectedResultsToolStripMenuItem
            // 
            this.clearSelectedResultsToolStripMenuItem.Name = "clearSelectedResultsToolStripMenuItem";
            this.clearSelectedResultsToolStripMenuItem.Size = new System.Drawing.Size(254, 32);
            this.clearSelectedResultsToolStripMenuItem.Text = "Clear Selected Results";
            this.clearSelectedResultsToolStripMenuItem.Click += new System.EventHandler(this.clearSelectedResultsToolStripMenuItem_Click);
            // 
            // clearAllResultsToolStripMenuItem
            // 
            this.clearAllResultsToolStripMenuItem.Name = "clearAllResultsToolStripMenuItem";
            this.clearAllResultsToolStripMenuItem.Size = new System.Drawing.Size(254, 32);
            this.clearAllResultsToolStripMenuItem.Text = "Clear All Results";
            this.clearAllResultsToolStripMenuItem.Click += new System.EventHandler(this.clearAllResultsToolStripMenuItem_Click);
            // 
            // findToolStripMenuItem
            // 
            this.findToolStripMenuItem.Name = "findToolStripMenuItem";
            this.findToolStripMenuItem.Size = new System.Drawing.Size(254, 32);
            this.findToolStripMenuItem.Text = "Find ";
            this.findToolStripMenuItem.Click += new System.EventHandler(this.findToolStripMenuItem_Click);
            // 
            // addCommentToolStripMenuItem
            // 
            this.addCommentToolStripMenuItem.Name = "addCommentToolStripMenuItem";
            this.addCommentToolStripMenuItem.Size = new System.Drawing.Size(254, 32);
            this.addCommentToolStripMenuItem.Text = "Add Comment";
            this.addCommentToolStripMenuItem.Click += new System.EventHandler(this.addCommentToolStripMenuItem_Click);
            // 
            // insertRowToolStripMenuItem
            // 
            this.insertRowToolStripMenuItem.Name = "insertRowToolStripMenuItem";
            this.insertRowToolStripMenuItem.Size = new System.Drawing.Size(254, 32);
            this.insertRowToolStripMenuItem.Text = "Insert Row";
            this.insertRowToolStripMenuItem.Click += new System.EventHandler(this.insertRowToolStripMenuItem_Click);
            // 
            // deleteRowToolStripMenuItem
            // 
            this.deleteRowToolStripMenuItem.Name = "deleteRowToolStripMenuItem";
            this.deleteRowToolStripMenuItem.Size = new System.Drawing.Size(254, 32);
            this.deleteRowToolStripMenuItem.Text = "Delete Row";
            this.deleteRowToolStripMenuItem.Click += new System.EventHandler(this.deleteRowToolStripMenuItem_Click);
            // 
            // stopTestHereToolStripMenuItem
            // 
            this.stopTestHereToolStripMenuItem.Name = "stopTestHereToolStripMenuItem";
            this.stopTestHereToolStripMenuItem.Size = new System.Drawing.Size(254, 32);
            this.stopTestHereToolStripMenuItem.Text = "Stop Test Here";
            this.stopTestHereToolStripMenuItem.Click += new System.EventHandler(this.stopTestHereToolStripMenuItem_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // padConnectButton
            // 
            this.padConnectButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.padConnectButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.padConnectButton.Location = new System.Drawing.Point(4, 5);
            this.padConnectButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.padConnectButton.Name = "padConnectButton";
            this.padConnectButton.Size = new System.Drawing.Size(132, 35);
            this.padConnectButton.TabIndex = 24;
            this.padConnectButton.Text = "PAD Connect";
            this.padConnectButton.UseVisualStyleBackColor = true;
            this.padConnectButton.Click += new System.EventHandler(this.padConnectButton_Click);
            // 
            // sasConnectButton
            // 
            this.sasConnectButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.sasConnectButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sasConnectButton.Location = new System.Drawing.Point(4, 5);
            this.sasConnectButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.sasConnectButton.Name = "sasConnectButton";
            this.sasConnectButton.Size = new System.Drawing.Size(132, 35);
            this.sasConnectButton.TabIndex = 28;
            this.sasConnectButton.Text = "SAS Connect";
            this.sasConnectButton.UseVisualStyleBackColor = true;
            this.sasConnectButton.Click += new System.EventHandler(this.sasConnectButton_Click);
            // 
            // button6
            // 
            this.button6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.button6.Enabled = false;
            this.button6.Location = new System.Drawing.Point(180, 5);
            this.button6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(168, 34);
            this.button6.TabIndex = 30;
            this.button6.Text = "Save Report";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // sasAddressTextBox
            // 
            this.sasAddressTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sasAddressTextBox.Location = new System.Drawing.Point(19, 48);
            this.sasAddressTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.sasAddressTextBox.Name = "sasAddressTextBox";
            this.sasAddressTextBox.Size = new System.Drawing.Size(139, 26);
            this.sasAddressTextBox.TabIndex = 32;
            this.sasAddressTextBox.Text = "1";
            // 
            // sasAddressLabel
            // 
            this.sasAddressLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sasAddressLabel.AutoSize = true;
            this.sasAddressLabel.Location = new System.Drawing.Point(92, 49);
            this.sasAddressLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.sasAddressLabel.Name = "sasAddressLabel";
            this.sasAddressLabel.Size = new System.Drawing.Size(68, 20);
            this.sasAddressLabel.TabIndex = 33;
            this.sasAddressLabel.Text = "Address";
            // 
            // button5
            // 
            this.button5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button5.Location = new System.Drawing.Point(844, 5);
            this.button5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(160, 34);
            this.button5.TabIndex = 10;
            this.button5.Text = "Variables";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // logFailuesButton
            // 
            this.logFailuesButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.logFailuesButton.Location = new System.Drawing.Point(356, 5);
            this.logFailuesButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.logFailuesButton.Name = "logFailuesButton";
            this.logFailuesButton.Size = new System.Drawing.Size(168, 34);
            this.logFailuesButton.TabIndex = 7;
            this.logFailuesButton.Text = "Log Failures";
            this.logFailuesButton.UseVisualStyleBackColor = true;
            this.logFailuesButton.Visible = false;
            this.logFailuesButton.Click += new System.EventHandler(this.button4_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(2, 2);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1201, 488);
            this.tabControl1.TabIndex = 34;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tlpSerialTab);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Size = new System.Drawing.Size(1193, 455);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Serial";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tlpSerialTab
            // 
            this.tlpSerialTab.ColumnCount = 3;
            this.tlpSerialTab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 172F));
            this.tlpSerialTab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpSerialTab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSerialTab.Controls.Add(this.tlpSasLeft, 0, 1);
            this.tlpSerialTab.Controls.Add(this.sasTextBox, 2, 1);
            this.tlpSerialTab.Controls.Add(this.padTextBox, 2, 0);
            this.tlpSerialTab.Controls.Add(this.tlpSasRight, 1, 1);
            this.tlpSerialTab.Controls.Add(this.tlpLeftPad, 0, 0);
            this.tlpSerialTab.Controls.Add(this.tlpPadRight, 1, 0);
            this.tlpSerialTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSerialTab.Location = new System.Drawing.Point(4, 5);
            this.tlpSerialTab.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpSerialTab.Name = "tlpSerialTab";
            this.tlpSerialTab.RowCount = 2;
            this.tlpSerialTab.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.52632F));
            this.tlpSerialTab.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 49.47368F));
            this.tlpSerialTab.Size = new System.Drawing.Size(1185, 445);
            this.tlpSerialTab.TabIndex = 36;
            // 
            // tlpSasLeft
            // 
            this.tlpSasLeft.ColumnCount = 1;
            this.tlpSasLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSasLeft.Controls.Add(this.sasConnectButton, 0, 0);
            this.tlpSasLeft.Controls.Add(this.sasAddressLabel, 0, 1);
            this.tlpSasLeft.Controls.Add(this.voucherCheckBox, 0, 2);
            this.tlpSasLeft.Controls.Add(this.voucherTextBox, 0, 3);
            this.tlpSasLeft.Controls.Add(this.voucherComboBox, 0, 4);
            this.tlpSasLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSasLeft.Location = new System.Drawing.Point(4, 229);
            this.tlpSasLeft.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tlpSasLeft.Name = "tlpSasLeft";
            this.tlpSasLeft.RowCount = 5;
            this.tlpSasLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 49F));
            this.tlpSasLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpSasLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpSasLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpSasLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpSasLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tlpSasLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tlpSasLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tlpSasLeft.Size = new System.Drawing.Size(164, 211);
            this.tlpSasLeft.TabIndex = 37;
            // 
            // voucherCheckBox
            // 
            this.voucherCheckBox.AutoSize = true;
            this.voucherCheckBox.Checked = global::WindowsApplication1.Properties.Settings.Default.sasRedeemVchrs;
            this.voucherCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "sasRedeemVchrs", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.voucherCheckBox.Location = new System.Drawing.Point(4, 89);
            this.voucherCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.voucherCheckBox.Name = "voucherCheckBox";
            this.voucherCheckBox.Size = new System.Drawing.Size(141, 24);
            this.voucherCheckBox.TabIndex = 37;
            this.voucherCheckBox.Text = "Rdm Vouchers";
            this.voucherCheckBox.UseVisualStyleBackColor = true;
            this.voucherCheckBox.CheckedChanged += new System.EventHandler(this.voucherCheckBox_CheckedChanged);
            // 
            // voucherTextBox
            // 
            this.voucherTextBox.Location = new System.Drawing.Point(4, 131);
            this.voucherTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.voucherTextBox.Name = "voucherTextBox";
            this.voucherTextBox.Size = new System.Drawing.Size(148, 26);
            this.voucherTextBox.TabIndex = 38;
            this.voucherTextBox.Text = "2500";
            this.voucherTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // voucherComboBox
            // 
            this.voucherComboBox.FormattingEnabled = true;
            this.voucherComboBox.Items.AddRange(new object[] {
            "00 - Cashable",
            "01 - Restricted",
            "02 - Nonrestricted"});
            this.voucherComboBox.Location = new System.Drawing.Point(4, 171);
            this.voucherComboBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.voucherComboBox.Name = "voucherComboBox";
            this.voucherComboBox.Size = new System.Drawing.Size(152, 28);
            this.voucherComboBox.TabIndex = 39;
            this.voucherComboBox.Text = "00 - Cashable";
            // 
            // sasTextBox
            // 
            this.sasTextBox.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.sasTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sasTextBox.Location = new System.Drawing.Point(344, 226);
            this.sasTextBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.sasTextBox.Name = "sasTextBox";
            this.sasTextBox.Size = new System.Drawing.Size(839, 217);
            this.sasTextBox.TabIndex = 35;
            this.sasTextBox.Text = "";
            this.sasTextBox.WordWrap = false;
            // 
            // padTextBox
            // 
            this.padTextBox.BackColor = System.Drawing.Color.Azure;
            this.padTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.padTextBox.Location = new System.Drawing.Point(344, 2);
            this.padTextBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.padTextBox.Name = "padTextBox";
            this.padTextBox.Size = new System.Drawing.Size(839, 220);
            this.padTextBox.TabIndex = 34;
            this.padTextBox.Text = "";
            this.padTextBox.WordWrap = false;
            // 
            // tlpSasRight
            // 
            this.tlpSasRight.ColumnCount = 1;
            this.tlpSasRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSasRight.Controls.Add(this.sasCommComboBox, 0, 0);
            this.tlpSasRight.Controls.Add(this.sasAddressTextBox, 0, 1);
            this.tlpSasRight.Controls.Add(this.echoCheckBox, 0, 2);
            this.tlpSasRight.Controls.Add(this.showSasTxCheckBox, 0, 4);
            this.tlpSasRight.Controls.Add(this.SasAutoCheckBox, 0, 3);
            this.tlpSasRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSasRight.Location = new System.Drawing.Point(176, 229);
            this.tlpSasRight.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tlpSasRight.Name = "tlpSasRight";
            this.tlpSasRight.RowCount = 5;
            this.tlpSasRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 43F));
            this.tlpSasRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpSasRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpSasRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpSasRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpSasRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tlpSasRight.Size = new System.Drawing.Size(162, 211);
            this.tlpSasRight.TabIndex = 36;
            // 
            // sasCommComboBox
            // 
            this.sasCommComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sasCommComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::WindowsApplication1.Properties.Settings.Default, "initialSasCommport", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.sasCommComboBox.FormattingEnabled = true;
            this.sasCommComboBox.Location = new System.Drawing.Point(19, 5);
            this.sasCommComboBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.sasCommComboBox.Name = "sasCommComboBox";
            this.sasCommComboBox.Size = new System.Drawing.Size(139, 28);
            this.sasCommComboBox.TabIndex = 27;
            // 
            // echoCheckBox
            // 
            this.echoCheckBox.AutoSize = true;
            this.echoCheckBox.Checked = global::WindowsApplication1.Properties.Settings.Default.sasEchoEnabled;
            this.echoCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "sasEchoEnabled", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.echoCheckBox.Location = new System.Drawing.Point(4, 90);
            this.echoCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.echoCheckBox.Name = "echoCheckBox";
            this.echoCheckBox.Size = new System.Drawing.Size(135, 24);
            this.echoCheckBox.TabIndex = 36;
            this.echoCheckBox.Text = "Echo Enabled";
            this.echoCheckBox.UseVisualStyleBackColor = true;
            this.echoCheckBox.CheckedChanged += new System.EventHandler(this.echoCheckBox_CheckedChanged);
            // 
            // showSasTxCheckBox
            // 
            this.showSasTxCheckBox.AutoSize = true;
            this.showSasTxCheckBox.Checked = global::WindowsApplication1.Properties.Settings.Default.sasShowTx;
            this.showSasTxCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.showSasTxCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "sasShowTx", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.showSasTxCheckBox.Location = new System.Drawing.Point(4, 174);
            this.showSasTxCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.showSasTxCheckBox.Name = "showSasTxCheckBox";
            this.showSasTxCheckBox.Size = new System.Drawing.Size(95, 24);
            this.showSasTxCheckBox.TabIndex = 34;
            this.showSasTxCheckBox.Text = "Show Tx";
            this.showSasTxCheckBox.UseVisualStyleBackColor = true;
            // 
            // SasAutoCheckBox
            // 
            this.SasAutoCheckBox.AutoSize = true;
            this.SasAutoCheckBox.Checked = global::WindowsApplication1.Properties.Settings.Default.sasAutoReply;
            this.SasAutoCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.SasAutoCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "sasAutoReply", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.SasAutoCheckBox.Location = new System.Drawing.Point(4, 132);
            this.SasAutoCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.SasAutoCheckBox.Name = "SasAutoCheckBox";
            this.SasAutoCheckBox.Size = new System.Drawing.Size(113, 24);
            this.SasAutoCheckBox.TabIndex = 33;
            this.SasAutoCheckBox.Text = "Auto Reply";
            this.SasAutoCheckBox.UseVisualStyleBackColor = true;
            // 
            // tlpLeftPad
            // 
            this.tlpLeftPad.ColumnCount = 1;
            this.tlpLeftPad.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeftPad.Controls.Add(this.padConnectButton, 0, 0);
            this.tlpLeftPad.Controls.Add(this.padCommandLabel, 0, 1);
            this.tlpLeftPad.Controls.Add(this.padEtherCheckBox, 0, 2);
            this.tlpLeftPad.Controls.Add(this.serialCleanupCheckBox, 0, 4);
            this.tlpLeftPad.Controls.Add(this.eventLoggerCheckBox, 0, 3);
            this.tlpLeftPad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLeftPad.Location = new System.Drawing.Point(4, 5);
            this.tlpLeftPad.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tlpLeftPad.Name = "tlpLeftPad";
            this.tlpLeftPad.RowCount = 5;
            this.tlpLeftPad.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 49F));
            this.tlpLeftPad.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 43F));
            this.tlpLeftPad.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpLeftPad.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpLeftPad.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpLeftPad.Size = new System.Drawing.Size(164, 214);
            this.tlpLeftPad.TabIndex = 38;
            // 
            // padCommandLabel
            // 
            this.padCommandLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.padCommandLabel.AutoSize = true;
            this.padCommandLabel.Location = new System.Drawing.Point(69, 60);
            this.padCommandLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.padCommandLabel.Name = "padCommandLabel";
            this.padCommandLabel.Size = new System.Drawing.Size(91, 20);
            this.padCommandLabel.TabIndex = 34;
            this.padCommandLabel.Text = "To Send >>";
            // 
            // padEtherCheckBox
            // 
            this.padEtherCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.padEtherCheckBox.AutoSize = true;
            this.padEtherCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.padEtherCheckBox.Checked = global::WindowsApplication1.Properties.Settings.Default.etherPadChecked;
            this.padEtherCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.padEtherCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "etherPadChecked", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.padEtherCheckBox.Location = new System.Drawing.Point(53, 103);
            this.padEtherCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.padEtherCheckBox.Name = "padEtherCheckBox";
            this.padEtherCheckBox.Size = new System.Drawing.Size(107, 24);
            this.padEtherCheckBox.TabIndex = 35;
            this.padEtherCheckBox.Text = "EtherPAD";
            this.padEtherCheckBox.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.padEtherCheckBox.UseVisualStyleBackColor = true;
            this.padEtherCheckBox.CheckedChanged += new System.EventHandler(this.padEtherCheckBox_CheckedChanged);
            // 
            // serialCleanupCheckBox
            // 
            this.serialCleanupCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.serialCleanupCheckBox.AutoSize = true;
            this.serialCleanupCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.serialCleanupCheckBox.Checked = global::WindowsApplication1.Properties.Settings.Default.serialCleanupChecked;
            this.serialCleanupCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "serialCleanupChecked", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.serialCleanupCheckBox.Location = new System.Drawing.Point(22, 178);
            this.serialCleanupCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.serialCleanupCheckBox.Name = "serialCleanupCheckBox";
            this.serialCleanupCheckBox.Size = new System.Drawing.Size(138, 24);
            this.serialCleanupCheckBox.TabIndex = 27;
            this.serialCleanupCheckBox.Text = "Serial Cleanup";
            this.serialCleanupCheckBox.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.serialCleanupCheckBox.UseVisualStyleBackColor = true;
            // 
            // eventLoggerCheckBox
            // 
            this.eventLoggerCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.eventLoggerCheckBox.AutoSize = true;
            this.eventLoggerCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.eventLoggerCheckBox.Location = new System.Drawing.Point(45, 143);
            this.eventLoggerCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.eventLoggerCheckBox.Name = "eventLoggerCheckBox";
            this.eventLoggerCheckBox.Size = new System.Drawing.Size(115, 24);
            this.eventLoggerCheckBox.TabIndex = 36;
            this.eventLoggerCheckBox.Text = "Log Events";
            this.eventLoggerCheckBox.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.eventLoggerCheckBox.UseVisualStyleBackColor = true;
            this.eventLoggerCheckBox.CheckedChanged += new System.EventHandler(this.eventLoggerCheckBox_CheckedChanged);
            // 
            // tlpPadRight
            // 
            this.tlpPadRight.ColumnCount = 1;
            this.tlpPadRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPadRight.Controls.Add(this.padCommComboBox, 0, 0);
            this.tlpPadRight.Controls.Add(this.padCommandTextBox, 0, 1);
            this.tlpPadRight.Controls.Add(this.padIpsComboBox, 0, 2);
            this.tlpPadRight.Controls.Add(this.etherPadPortTextBox, 0, 3);
            this.tlpPadRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPadRight.Location = new System.Drawing.Point(176, 5);
            this.tlpPadRight.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tlpPadRight.Name = "tlpPadRight";
            this.tlpPadRight.RowCount = 4;
            this.tlpPadRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 49F));
            this.tlpPadRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 43F));
            this.tlpPadRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpPadRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpPadRight.Size = new System.Drawing.Size(162, 214);
            this.tlpPadRight.TabIndex = 39;
            // 
            // padCommComboBox
            // 
            this.padCommComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.padCommComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::WindowsApplication1.Properties.Settings.Default, "initialPadCommPort", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.padCommComboBox.FormattingEnabled = true;
            this.padCommComboBox.Location = new System.Drawing.Point(19, 5);
            this.padCommComboBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.padCommComboBox.Name = "padCommComboBox";
            this.padCommComboBox.Size = new System.Drawing.Size(139, 28);
            this.padCommComboBox.TabIndex = 26;
            // 
            // padCommandTextBox
            // 
            this.padCommandTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.padCommandTextBox.Location = new System.Drawing.Point(10, 54);
            this.padCommandTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.padCommandTextBox.Name = "padCommandTextBox";
            this.padCommandTextBox.Size = new System.Drawing.Size(148, 26);
            this.padCommandTextBox.TabIndex = 25;
            this.padCommandTextBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.padCommandTextBox_KeyUp);
            // 
            // padIpsComboBox
            // 
            this.padIpsComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::WindowsApplication1.Properties.Settings.Default, "padIPEndPoint", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.padIpsComboBox.FormattingEnabled = true;
            this.padIpsComboBox.Location = new System.Drawing.Point(4, 97);
            this.padIpsComboBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.padIpsComboBox.Name = "padIpsComboBox";
            this.padIpsComboBox.Size = new System.Drawing.Size(150, 28);
            this.padIpsComboBox.TabIndex = 28;
            this.padIpsComboBox.Text = global::WindowsApplication1.Properties.Settings.Default.padIPEndPoint;
            // 
            // etherPadPortTextBox
            // 
            this.etherPadPortTextBox.Location = new System.Drawing.Point(4, 143);
            this.etherPadPortTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.etherPadPortTextBox.Name = "etherPadPortTextBox";
            this.etherPadPortTextBox.Size = new System.Drawing.Size(100, 26);
            this.etherPadPortTextBox.TabIndex = 29;
            this.etherPadPortTextBox.Text = "5741";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.tlpG2sTab);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage2.Size = new System.Drawing.Size(1192, 444);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "G2S";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tlpG2sTab
            // 
            this.tlpG2sTab.ColumnCount = 2;
            this.tlpG2sTab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpG2sTab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpG2sTab.Controls.Add(this.G2SMessagesListView, 1, 0);
            this.tlpG2sTab.Controls.Add(this.EventsAndErrorsListView, 1, 1);
            this.tlpG2sTab.Controls.Add(this.ConnectedEGMsListView, 0, 1);
            this.tlpG2sTab.Controls.Add(this.tlpG2StopLeft, 0, 0);
            this.tlpG2sTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpG2sTab.Location = new System.Drawing.Point(2, 2);
            this.tlpG2sTab.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpG2sTab.Name = "tlpG2sTab";
            this.tlpG2sTab.RowCount = 2;
            this.tlpG2sTab.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpG2sTab.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpG2sTab.Size = new System.Drawing.Size(1188, 440);
            this.tlpG2sTab.TabIndex = 8;
            // 
            // G2SMessagesListView
            // 
            this.G2SMessagesListView.BackColor = System.Drawing.Color.Azure;
            this.G2SMessagesListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.EGMIDColumnHeader,
            this.MessageColumnHeader,
            this.CmdIDColumnHeader,
            this.SessionIDColumnHeader,
            this.DirectionColumnHeader,
            this.TimeColumnHeader});
            this.G2SMessagesListView.ContextMenuStrip = this.g2sMessagesContextMenuStrip;
            this.G2SMessagesListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.G2SMessagesListView.FullRowSelect = true;
            this.G2SMessagesListView.HideSelection = false;
            this.G2SMessagesListView.Location = new System.Drawing.Point(416, 2);
            this.G2SMessagesListView.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.G2SMessagesListView.MultiSelect = false;
            this.G2SMessagesListView.Name = "G2SMessagesListView";
            this.G2SMessagesListView.Size = new System.Drawing.Size(768, 218);
            this.G2SMessagesListView.TabIndex = 3;
            this.G2SMessagesListView.UseCompatibleStateImageBehavior = false;
            this.G2SMessagesListView.View = System.Windows.Forms.View.Details;
            this.G2SMessagesListView.DoubleClick += new System.EventHandler(this.G2SMessagesListView_DoubleClick_1);
            this.G2SMessagesListView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.G2SMessagesListView_KeyDown);
            this.G2SMessagesListView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.G2SMessagesListView_KeyUp);
            // 
            // EGMIDColumnHeader
            // 
            this.EGMIDColumnHeader.Text = "EGM ID";
            this.EGMIDColumnHeader.Width = 89;
            // 
            // MessageColumnHeader
            // 
            this.MessageColumnHeader.Text = "G2S Message (class.command)";
            this.MessageColumnHeader.Width = 187;
            // 
            // CmdIDColumnHeader
            // 
            this.CmdIDColumnHeader.Text = "Cmd ID";
            this.CmdIDColumnHeader.Width = 55;
            // 
            // SessionIDColumnHeader
            // 
            this.SessionIDColumnHeader.Text = "Session ID";
            this.SessionIDColumnHeader.Width = 66;
            // 
            // DirectionColumnHeader
            // 
            this.DirectionColumnHeader.Text = "Direction";
            // 
            // TimeColumnHeader
            // 
            this.TimeColumnHeader.Text = "Time";
            this.TimeColumnHeader.Width = 190;
            // 
            // g2sMessagesContextMenuStrip
            // 
            this.g2sMessagesContextMenuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.g2sMessagesContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.deleteMessageMenuItem,
            this.deleteALLMessagesToolStripMenuItem,
            this.findG2SmessageMNI,
            this.reSendToolStripMenuItem,
            this.editAndReSendToolStripMenuItem});
            this.g2sMessagesContextMenuStrip.Name = "g2sMessagesContextMenuStrip";
            this.g2sMessagesContextMenuStrip.Size = new System.Drawing.Size(281, 164);
            this.g2sMessagesContextMenuStrip.Text = "G2S Messages List Select";
            // 
            // deleteMessageMenuItem
            // 
            this.deleteMessageMenuItem.Name = "deleteMessageMenuItem";
            this.deleteMessageMenuItem.Size = new System.Drawing.Size(280, 32);
            this.deleteMessageMenuItem.Text = "Delete Selected Message";
            this.deleteMessageMenuItem.Click += new System.EventHandler(this.deleteMessageMenuItem_Click);
            // 
            // deleteALLMessagesToolStripMenuItem
            // 
            this.deleteALLMessagesToolStripMenuItem.Name = "deleteALLMessagesToolStripMenuItem";
            this.deleteALLMessagesToolStripMenuItem.Size = new System.Drawing.Size(280, 32);
            this.deleteALLMessagesToolStripMenuItem.Text = "Delete Messages Below";
            this.deleteALLMessagesToolStripMenuItem.Click += new System.EventHandler(this.deleteALLMessagesToolStripMenuItem_Click);
            // 
            // findG2SmessageMNI
            // 
            this.findG2SmessageMNI.Name = "findG2SmessageMNI";
            this.findG2SmessageMNI.Size = new System.Drawing.Size(280, 32);
            this.findG2SmessageMNI.Text = "Find";
            this.findG2SmessageMNI.Click += new System.EventHandler(this.findG2SmessageMNI_Click);
            // 
            // reSendToolStripMenuItem
            // 
            this.reSendToolStripMenuItem.Name = "reSendToolStripMenuItem";
            this.reSendToolStripMenuItem.Size = new System.Drawing.Size(280, 32);
            this.reSendToolStripMenuItem.Text = "Re-Send";
            this.reSendToolStripMenuItem.Click += new System.EventHandler(this.reSendToolStripMenuItem_Click);
            // 
            // editAndReSendToolStripMenuItem
            // 
            this.editAndReSendToolStripMenuItem.Name = "editAndReSendToolStripMenuItem";
            this.editAndReSendToolStripMenuItem.Size = new System.Drawing.Size(280, 32);
            this.editAndReSendToolStripMenuItem.Text = "Edit and Re-Send";
            this.editAndReSendToolStripMenuItem.Click += new System.EventHandler(this.editAndReSendToolStripMenuItem_Click);
            // 
            // EventsAndErrorsListView
            // 
            this.EventsAndErrorsListView.BackColor = System.Drawing.Color.PapayaWhip;
            this.EventsAndErrorsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.EGMIDColumnHeader2,
            this.CodeColumnHeader,
            this.TitleColumnHeader,
            this.TimeColumnHeader2});
            this.EventsAndErrorsListView.ContextMenuStrip = this.eventsContextMenuStrip;
            this.EventsAndErrorsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EventsAndErrorsListView.FullRowSelect = true;
            this.EventsAndErrorsListView.HideSelection = false;
            this.EventsAndErrorsListView.Location = new System.Drawing.Point(417, 222);
            this.EventsAndErrorsListView.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.EventsAndErrorsListView.MultiSelect = false;
            this.EventsAndErrorsListView.Name = "EventsAndErrorsListView";
            this.EventsAndErrorsListView.Size = new System.Drawing.Size(769, 216);
            this.EventsAndErrorsListView.TabIndex = 4;
            this.EventsAndErrorsListView.UseCompatibleStateImageBehavior = false;
            this.EventsAndErrorsListView.View = System.Windows.Forms.View.Details;
            this.EventsAndErrorsListView.DoubleClick += new System.EventHandler(this.EventsAndErrorsListView_DoubleClick);
            this.EventsAndErrorsListView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.EventsAndErrorsListView_KeyUp);
            // 
            // EGMIDColumnHeader2
            // 
            this.EGMIDColumnHeader2.Text = "EGM ID";
            this.EGMIDColumnHeader2.Width = 89;
            // 
            // CodeColumnHeader
            // 
            this.CodeColumnHeader.Text = "Event Code";
            this.CodeColumnHeader.Width = 130;
            // 
            // TitleColumnHeader
            // 
            this.TitleColumnHeader.Text = "Text";
            this.TitleColumnHeader.Width = 228;
            // 
            // TimeColumnHeader2
            // 
            this.TimeColumnHeader2.Text = "Time";
            this.TimeColumnHeader2.Width = 195;
            // 
            // eventsContextMenuStrip
            // 
            this.eventsContextMenuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.eventsContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.deleteSelectedEventMenuItem,
            this.deleteALLEventsToolStripMenuItem,
            this.findEventsMenuItem,
            this.findAssociationMessageMenuItem});
            this.eventsContextMenuStrip.Name = "eventsContextMenuStrip";
            this.eventsContextMenuStrip.Size = new System.Drawing.Size(285, 132);
            this.eventsContextMenuStrip.Text = "Events Menu";
            // 
            // deleteSelectedEventMenuItem
            // 
            this.deleteSelectedEventMenuItem.Name = "deleteSelectedEventMenuItem";
            this.deleteSelectedEventMenuItem.Size = new System.Drawing.Size(284, 32);
            this.deleteSelectedEventMenuItem.Text = "Delete Selected Event";
            this.deleteSelectedEventMenuItem.Click += new System.EventHandler(this.deleteSelectedEventMenuItem_Click);
            // 
            // deleteALLEventsToolStripMenuItem
            // 
            this.deleteALLEventsToolStripMenuItem.Name = "deleteALLEventsToolStripMenuItem";
            this.deleteALLEventsToolStripMenuItem.Size = new System.Drawing.Size(284, 32);
            this.deleteALLEventsToolStripMenuItem.Text = "Delete ALL Events Below";
            this.deleteALLEventsToolStripMenuItem.Click += new System.EventHandler(this.deleteALLEventsToolStripMenuItem_Click);
            // 
            // findEventsMenuItem
            // 
            this.findEventsMenuItem.Name = "findEventsMenuItem";
            this.findEventsMenuItem.Size = new System.Drawing.Size(284, 32);
            this.findEventsMenuItem.Text = "Find";
            this.findEventsMenuItem.Click += new System.EventHandler(this.findEventsMenuItem_Click);
            // 
            // findAssociationMessageMenuItem
            // 
            this.findAssociationMessageMenuItem.Name = "findAssociationMessageMenuItem";
            this.findAssociationMessageMenuItem.Size = new System.Drawing.Size(284, 32);
            this.findAssociationMessageMenuItem.Text = "Find Associated Message";
            this.findAssociationMessageMenuItem.Click += new System.EventHandler(this.findAssociationMessageMenuItem_Click);
            // 
            // ConnectedEGMsListView
            // 
            this.ConnectedEGMsListView.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.ConnectedEGMsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.EGMIDHeader,
            this.EGMIPAddressHeader,
            this.HostIDHeader,
            this.ConnectedOnHeader});
            this.ConnectedEGMsListView.ContextMenuStrip = this.EGMsContextMenuStrip;
            this.ConnectedEGMsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ConnectedEGMsListView.FullRowSelect = true;
            this.ConnectedEGMsListView.HideSelection = false;
            this.ConnectedEGMsListView.Location = new System.Drawing.Point(2, 222);
            this.ConnectedEGMsListView.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ConnectedEGMsListView.MultiSelect = false;
            this.ConnectedEGMsListView.Name = "ConnectedEGMsListView";
            this.ConnectedEGMsListView.Size = new System.Drawing.Size(411, 216);
            this.ConnectedEGMsListView.TabIndex = 5;
            this.ConnectedEGMsListView.UseCompatibleStateImageBehavior = false;
            this.ConnectedEGMsListView.View = System.Windows.Forms.View.Details;
            this.ConnectedEGMsListView.SelectedIndexChanged += new System.EventHandler(this.ConnectedEGMsListView_SelectedIndexChanged);
            // 
            // EGMIDHeader
            // 
            this.EGMIDHeader.Text = "EGM ID";
            this.EGMIDHeader.Width = 105;
            // 
            // EGMIPAddressHeader
            // 
            this.EGMIPAddressHeader.Text = "IP Address";
            this.EGMIPAddressHeader.Width = 95;
            // 
            // HostIDHeader
            // 
            this.HostIDHeader.Text = "Host ID";
            this.HostIDHeader.Width = 52;
            // 
            // ConnectedOnHeader
            // 
            this.ConnectedOnHeader.Text = "State";
            this.ConnectedOnHeader.Width = 150;
            // 
            // EGMsContextMenuStrip
            // 
            this.EGMsContextMenuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.EGMsContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.removeEGMToolStripMenuItem});
            this.EGMsContextMenuStrip.Name = "EGMsContextMenuStrip";
            this.EGMsContextMenuStrip.Size = new System.Drawing.Size(191, 36);
            // 
            // removeEGMToolStripMenuItem
            // 
            this.removeEGMToolStripMenuItem.Name = "removeEGMToolStripMenuItem";
            this.removeEGMToolStripMenuItem.Size = new System.Drawing.Size(190, 32);
            this.removeEGMToolStripMenuItem.Text = "Remove EGM";
            this.removeEGMToolStripMenuItem.Click += new System.EventHandler(this.removeEGMToolStripMenuItem_Click);
            // 
            // tlpG2StopLeft
            // 
            this.tlpG2StopLeft.ColumnCount = 2;
            this.tlpG2StopLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43.44262F));
            this.tlpG2StopLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56.55738F));
            this.tlpG2StopLeft.Controls.Add(this.serverPortLabel, 0, 1);
            this.tlpG2StopLeft.Controls.Add(this.serverPortTextBox, 1, 1);
            this.tlpG2StopLeft.Controls.Add(this.editG2SmsgCheckBox, 1, 2);
            this.tlpG2StopLeft.Controls.Add(this.validCommandIdCheckBox, 1, 3);
            this.tlpG2StopLeft.Controls.Add(this.label1, 0, 4);
            this.tlpG2StopLeft.Controls.Add(this.ProgressiveCheckBox, 0, 2);
            this.tlpG2StopLeft.Controls.Add(this.PlayerContextCheckBox, 0, 3);
            this.tlpG2StopLeft.Controls.Add(this.alphaCheckBox, 0, 0);
            this.tlpG2StopLeft.Controls.Add(this.g2sCleanupCheckBox, 1, 0);
            this.tlpG2StopLeft.Controls.Add(this.g2sExceptionCheckBox, 1, 4);
            this.tlpG2StopLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpG2StopLeft.Location = new System.Drawing.Point(2, 2);
            this.tlpG2StopLeft.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpG2StopLeft.Name = "tlpG2StopLeft";
            this.tlpG2StopLeft.RowCount = 5;
            this.tlpG2StopLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55.40541F));
            this.tlpG2StopLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44.59459F));
            this.tlpG2StopLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpG2StopLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 51F));
            this.tlpG2StopLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tlpG2StopLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tlpG2StopLeft.Size = new System.Drawing.Size(411, 216);
            this.tlpG2StopLeft.TabIndex = 6;
            // 
            // serverPortLabel
            // 
            this.serverPortLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.serverPortLabel.AutoSize = true;
            this.serverPortLabel.Location = new System.Drawing.Point(52, 57);
            this.serverPortLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.serverPortLabel.Name = "serverPortLabel";
            this.serverPortLabel.Size = new System.Drawing.Size(122, 20);
            this.serverPortLabel.TabIndex = 1;
            this.serverPortLabel.Text = "Server TCP Port";
            // 
            // serverPortTextBox
            // 
            this.serverPortTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.serverPortTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::WindowsApplication1.Properties.Settings.Default, "initialServerPort", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.serverPortTextBox.Location = new System.Drawing.Point(182, 54);
            this.serverPortTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.serverPortTextBox.Name = "serverPortTextBox";
            this.serverPortTextBox.Size = new System.Drawing.Size(146, 26);
            this.serverPortTextBox.TabIndex = 2;
            this.serverPortTextBox.Text = global::WindowsApplication1.Properties.Settings.Default.initialServerPort;
            this.serverPortTextBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.serverPortTextBox_KeyUp);
            this.serverPortTextBox.Leave += new System.EventHandler(this.ServerPortTextBox_Leave);
            // 
            // editG2SmsgCheckBox
            // 
            this.editG2SmsgCheckBox.AutoSize = true;
            this.editG2SmsgCheckBox.Location = new System.Drawing.Point(182, 92);
            this.editG2SmsgCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.editG2SmsgCheckBox.Name = "editG2SmsgCheckBox";
            this.editG2SmsgCheckBox.Size = new System.Drawing.Size(140, 24);
            this.editG2SmsgCheckBox.TabIndex = 9;
            this.editG2SmsgCheckBox.Text = "Edit Messages";
            this.editG2SmsgCheckBox.UseVisualStyleBackColor = true;
            // 
            // validCommandIdCheckBox
            // 
            this.validCommandIdCheckBox.AutoSize = true;
            this.validCommandIdCheckBox.Checked = global::WindowsApplication1.Properties.Settings.Default.g2sValidateCmdId;
            this.validCommandIdCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.validCommandIdCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "g2sValidateCmdId", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.validCommandIdCheckBox.Location = new System.Drawing.Point(182, 138);
            this.validCommandIdCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.validCommandIdCheckBox.Name = "validCommandIdCheckBox";
            this.validCommandIdCheckBox.Size = new System.Drawing.Size(162, 24);
            this.validCommandIdCheckBox.TabIndex = 10;
            this.validCommandIdCheckBox.Text = "Validate Cmd ID\'s";
            this.validCommandIdCheckBox.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 196);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Connected EGM\'s";
            // 
            // ProgressiveCheckBox
            // 
            this.ProgressiveCheckBox.AutoSize = true;
            this.ProgressiveCheckBox.Checked = global::WindowsApplication1.Properties.Settings.Default.g2sProgressive;
            this.ProgressiveCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "g2sProgressive", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ProgressiveCheckBox.Location = new System.Drawing.Point(4, 92);
            this.ProgressiveCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ProgressiveCheckBox.Name = "ProgressiveCheckBox";
            this.ProgressiveCheckBox.Size = new System.Drawing.Size(117, 24);
            this.ProgressiveCheckBox.TabIndex = 11;
            this.ProgressiveCheckBox.Text = "Progressive";
            this.ProgressiveCheckBox.UseVisualStyleBackColor = true;
            this.ProgressiveCheckBox.CheckedChanged += new System.EventHandler(this.ProgressiveCheckBox_CheckedChanged);
            // 
            // PlayerContextCheckBox
            // 
            this.PlayerContextCheckBox.AutoSize = true;
            this.PlayerContextCheckBox.Checked = global::WindowsApplication1.Properties.Settings.Default.g2sPlayerContext;
            this.PlayerContextCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "g2sPlayerContext", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.PlayerContextCheckBox.Location = new System.Drawing.Point(4, 138);
            this.PlayerContextCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.PlayerContextCheckBox.Name = "PlayerContextCheckBox";
            this.PlayerContextCheckBox.Size = new System.Drawing.Size(137, 24);
            this.PlayerContextCheckBox.TabIndex = 12;
            this.PlayerContextCheckBox.Text = "Player Context";
            this.PlayerContextCheckBox.UseVisualStyleBackColor = true;
            this.PlayerContextCheckBox.CheckedChanged += new System.EventHandler(this.PlayerContextCheckBox_CheckedChanged);
            // 
            // alphaCheckBox
            // 
            this.alphaCheckBox.AutoSize = true;
            this.alphaCheckBox.Checked = global::WindowsApplication1.Properties.Settings.Default.sortAttributes;
            this.alphaCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.alphaCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "sortAttributes", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.alphaCheckBox.Location = new System.Drawing.Point(4, 5);
            this.alphaCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.alphaCheckBox.Name = "alphaCheckBox";
            this.alphaCheckBox.Size = new System.Drawing.Size(138, 24);
            this.alphaCheckBox.TabIndex = 13;
            this.alphaCheckBox.Text = "Sort Attributes";
            this.alphaCheckBox.UseVisualStyleBackColor = true;
            // 
            // g2sCleanupCheckBox
            // 
            this.g2sCleanupCheckBox.AutoSize = true;
            this.g2sCleanupCheckBox.Location = new System.Drawing.Point(182, 5);
            this.g2sCleanupCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.g2sCleanupCheckBox.Name = "g2sCleanupCheckBox";
            this.g2sCleanupCheckBox.Size = new System.Drawing.Size(131, 24);
            this.g2sCleanupCheckBox.TabIndex = 14;
            this.g2sCleanupCheckBox.Text = "G2S Cleanup";
            this.g2sCleanupCheckBox.UseVisualStyleBackColor = true;
            // 
            // g2sExceptionCheckBox
            // 
            this.g2sExceptionCheckBox.AutoSize = true;
            this.g2sExceptionCheckBox.Location = new System.Drawing.Point(182, 189);
            this.g2sExceptionCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.g2sExceptionCheckBox.Name = "g2sExceptionCheckBox";
            this.g2sExceptionCheckBox.Size = new System.Drawing.Size(156, 22);
            this.g2sExceptionCheckBox.TabIndex = 15;
            this.g2sExceptionCheckBox.Text = "Track Exceptions";
            this.g2sExceptionCheckBox.UseVisualStyleBackColor = true;
            // 
            // tlpTop
            // 
            this.tlpTop.BackColor = System.Drawing.Color.Transparent;
            this.tlpTop.ColumnCount = 1;
            this.tlpTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTop.Controls.Add(this.tabControl1, 0, 0);
            this.tlpTop.Controls.Add(this.tlpCenter, 0, 1);
            this.tlpTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTop.Location = new System.Drawing.Point(0, 0);
            this.tlpTop.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpTop.Name = "tlpTop";
            this.tlpTop.RowCount = 2;
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpTop.Size = new System.Drawing.Size(1205, 540);
            this.tlpTop.TabIndex = 36;
            // 
            // tlpCenter
            // 
            this.tlpCenter.ColumnCount = 7;
            this.tlpCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 168F));
            this.tlpCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 132F));
            this.tlpCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 192F));
            this.tlpCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 182F));
            this.tlpCenter.Controls.Add(this.StopBox, 6, 0);
            this.tlpCenter.Controls.Add(this.button3, 0, 0);
            this.tlpCenter.Controls.Add(this.button6, 1, 0);
            this.tlpCenter.Controls.Add(this.button5, 5, 0);
            this.tlpCenter.Controls.Add(this.warningSoundsCheckBox, 3, 0);
            this.tlpCenter.Controls.Add(this.logFailuesButton, 2, 0);
            this.tlpCenter.Controls.Add(this.testSpeedTextBox, 4, 0);
            this.tlpCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCenter.Location = new System.Drawing.Point(2, 494);
            this.tlpCenter.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpCenter.Name = "tlpCenter";
            this.tlpCenter.RowCount = 1;
            this.tlpCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpCenter.Size = new System.Drawing.Size(1201, 44);
            this.tlpCenter.TabIndex = 35;
            // 
            // StopBox
            // 
            this.StopBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StopBox.AutoSize = true;
            this.StopBox.Checked = true;
            this.StopBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.StopBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "stopOnFailureChecked", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.StopBox.Location = new System.Drawing.Point(1024, 10);
            this.StopBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.StopBox.Name = "StopBox";
            this.StopBox.Size = new System.Drawing.Size(146, 24);
            this.StopBox.TabIndex = 31;
            this.StopBox.Text = "Stop On Failure";
            this.StopBox.UseVisualStyleBackColor = true;
            // 
            // warningSoundsCheckBox
            // 
            this.warningSoundsCheckBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.warningSoundsCheckBox.AutoSize = true;
            this.warningSoundsCheckBox.Checked = global::WindowsApplication1.Properties.Settings.Default.soundWarning;
            this.warningSoundsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.warningSoundsCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::WindowsApplication1.Properties.Settings.Default, "soundWarning", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.warningSoundsCheckBox.Location = new System.Drawing.Point(536, 10);
            this.warningSoundsCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.warningSoundsCheckBox.Name = "warningSoundsCheckBox";
            this.warningSoundsCheckBox.Size = new System.Drawing.Size(151, 24);
            this.warningSoundsCheckBox.TabIndex = 35;
            this.warningSoundsCheckBox.Text = "Audible Warning";
            this.warningSoundsCheckBox.UseVisualStyleBackColor = true;
            // 
            // testSpeedTextBox
            // 
            this.testSpeedTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.testSpeedTextBox.Enabled = false;
            this.testSpeedTextBox.Location = new System.Drawing.Point(733, 5);
            this.testSpeedTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.testSpeedTextBox.Name = "testSpeedTextBox";
            this.testSpeedTextBox.Size = new System.Drawing.Size(91, 26);
            this.testSpeedTextBox.TabIndex = 32;
            this.testSpeedTextBox.Text = "1000";
            // 
            // progressBar1
            // 
            this.progressBar1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.progressBar1.Location = new System.Drawing.Point(4, 9);
            this.progressBar1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(220, 22);
            this.progressBar1.TabIndex = 36;
            // 
            // timer2
            // 
            this.timer2.Interval = 25000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.Transparent;
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 66);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tlpTop);
            this.splitContainer1.Panel1MinSize = 35;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.TLPBottom);
            this.splitContainer1.Panel2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.splitContainer1.Panel2MinSize = 50;
            this.splitContainer1.Size = new System.Drawing.Size(1209, 996);
            this.splitContainer1.SplitterDistance = 544;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 37;
            this.splitContainer1.SplitterMoved += new System.Windows.Forms.SplitterEventHandler(this.splitContainer1_SplitterMoved);
            // 
            // TLPBottom
            // 
            this.TLPBottom.BackColor = System.Drawing.Color.Transparent;
            this.TLPBottom.ColumnCount = 1;
            this.TLPBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLPBottom.Controls.Add(this.listView1, 0, 0);
            this.TLPBottom.Controls.Add(this.TLPSubBottom, 0, 1);
            this.TLPBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLPBottom.Location = new System.Drawing.Point(0, 0);
            this.TLPBottom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TLPBottom.Name = "TLPBottom";
            this.TLPBottom.RowCount = 2;
            this.TLPBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLPBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.TLPBottom.Size = new System.Drawing.Size(1205, 445);
            this.TLPBottom.TabIndex = 0;
            // 
            // TLPSubBottom
            // 
            this.TLPSubBottom.ColumnCount = 4;
            this.TLPSubBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 238F));
            this.TLPSubBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.TLPSubBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 63F));
            this.TLPSubBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.TLPSubBottom.Controls.Add(this.progressBar1, 0, 0);
            this.TLPSubBottom.Controls.Add(this.testScriptLabel, 1, 0);
            this.TLPSubBottom.Controls.Add(this.sheetNumberLabel, 2, 0);
            this.TLPSubBottom.Controls.Add(this.sheetsComboBox, 3, 0);
            this.TLPSubBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLPSubBottom.Location = new System.Drawing.Point(0, 405);
            this.TLPSubBottom.Margin = new System.Windows.Forms.Padding(0);
            this.TLPSubBottom.Name = "TLPSubBottom";
            this.TLPSubBottom.RowCount = 1;
            this.TLPSubBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLPSubBottom.Size = new System.Drawing.Size(1205, 40);
            this.TLPSubBottom.TabIndex = 12;
            // 
            // testScriptLabel
            // 
            this.testScriptLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.testScriptLabel.AutoSize = true;
            this.testScriptLabel.Location = new System.Drawing.Point(789, 10);
            this.testScriptLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.testScriptLabel.Name = "testScriptLabel";
            this.testScriptLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.testScriptLabel.Size = new System.Drawing.Size(123, 20);
            this.testScriptLabel.TabIndex = 37;
            this.testScriptLabel.Text = "TestScriptName";
            // 
            // sheetNumberLabel
            // 
            this.sheetNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.sheetNumberLabel.AutoSize = true;
            this.sheetNumberLabel.Location = new System.Drawing.Point(923, 10);
            this.sheetNumberLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.sheetNumberLabel.Name = "sheetNumberLabel";
            this.sheetNumberLabel.Size = new System.Drawing.Size(52, 20);
            this.sheetNumberLabel.TabIndex = 38;
            this.sheetNumberLabel.Text = "Sheet";
            // 
            // sheetsComboBox
            // 
            this.sheetsComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sheetsComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sheetsComboBox.FormattingEnabled = true;
            this.sheetsComboBox.Location = new System.Drawing.Point(983, 5);
            this.sheetsComboBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.sheetsComboBox.Name = "sheetsComboBox";
            this.sheetsComboBox.Size = new System.Drawing.Size(218, 28);
            this.sheetsComboBox.TabIndex = 39;
            this.sheetsComboBox.SelectedIndexChanged += new System.EventHandler(this.sheetsComboBox_SelectedIndexChanged);
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // MasterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1209, 1062);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MasterForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "Test Script Runner";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MasterForm_FormClosing);
            this.Load += new System.EventHandler(this.MasterForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.TestListViewMenuStrip.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tlpSerialTab.ResumeLayout(false);
            this.tlpSasLeft.ResumeLayout(false);
            this.tlpSasLeft.PerformLayout();
            this.tlpSasRight.ResumeLayout(false);
            this.tlpSasRight.PerformLayout();
            this.tlpLeftPad.ResumeLayout(false);
            this.tlpLeftPad.PerformLayout();
            this.tlpPadRight.ResumeLayout(false);
            this.tlpPadRight.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tlpG2sTab.ResumeLayout(false);
            this.g2sMessagesContextMenuStrip.ResumeLayout(false);
            this.eventsContextMenuStrip.ResumeLayout(false);
            this.EGMsContextMenuStrip.ResumeLayout(false);
            this.tlpG2StopLeft.ResumeLayout(false);
            this.tlpG2StopLeft.PerformLayout();
            this.tlpTop.ResumeLayout(false);
            this.tlpCenter.ResumeLayout(false);
            this.tlpCenter.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.TLPBottom.ResumeLayout(false);
            this.TLPSubBottom.ResumeLayout(false);
            this.TLPSubBottom.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem connectToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        public System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button padConnectButton;
        public System.Windows.Forms.ComboBox padCommComboBox;
        public System.Windows.Forms.ComboBox sasCommComboBox;
        private System.Windows.Forms.Button sasConnectButton;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.CheckBox StopBox;
        private System.Windows.Forms.TextBox sasAddressTextBox;
        private System.Windows.Forms.Label sasAddressLabel;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button logFailuesButton;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        public System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label serverPortLabel;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private System.Windows.Forms.RichTextBox sasTextBox;
        private System.Windows.Forms.RichTextBox padTextBox;
        private System.Windows.Forms.ListView G2SMessagesListView;
        private System.Windows.Forms.ColumnHeader EGMIDColumnHeader;
        private System.Windows.Forms.ColumnHeader MessageColumnHeader;
        private System.Windows.Forms.ColumnHeader CmdIDColumnHeader;
        private System.Windows.Forms.ColumnHeader SessionIDColumnHeader;
        private System.Windows.Forms.ColumnHeader DirectionColumnHeader;
        private System.Windows.Forms.ColumnHeader TimeColumnHeader;
        private System.Windows.Forms.ListView EventsAndErrorsListView;
        private System.Windows.Forms.ColumnHeader EGMIDColumnHeader2;
        private System.Windows.Forms.ColumnHeader CodeColumnHeader;
        private System.Windows.Forms.ColumnHeader TitleColumnHeader;
        private System.Windows.Forms.ColumnHeader TimeColumnHeader2;
        private System.Windows.Forms.ColumnHeader EGMIDHeader;
        private System.Windows.Forms.ColumnHeader EGMIPAddressHeader;
        private System.Windows.Forms.ColumnHeader HostIDHeader;
        private System.Windows.Forms.ColumnHeader ConnectedOnHeader;
        private System.Windows.Forms.ToolStripButton saveAsToolStripButton;
        private System.Windows.Forms.TableLayoutPanel tlpTop;
        private System.Windows.Forms.TableLayoutPanel tlpCenter;
        private System.Windows.Forms.TableLayoutPanel tlpSerialTab;
        private System.Windows.Forms.TableLayoutPanel tlpSasRight;
        private System.Windows.Forms.TableLayoutPanel tlpSasLeft;
        private System.Windows.Forms.TableLayoutPanel tlpG2sTab;
        private System.Windows.Forms.TableLayoutPanel tlpG2StopLeft;
        private System.Windows.Forms.ToolStripButton toolStripButtonDisconnect;
        private System.Windows.Forms.ContextMenuStrip TestListViewMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem clearSelectedResultsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearAllResultsToolStripMenuItem;
        private System.Windows.Forms.TextBox testSpeedTextBox;
        private System.Windows.Forms.CheckBox SasAutoCheckBox;
        private System.Windows.Forms.CheckBox showSasTxCheckBox;
        private System.Windows.Forms.ContextMenuStrip g2sMessagesContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem deleteMessageMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolGuideToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.CheckBox warningSoundsCheckBox;
        private System.Windows.Forms.CheckBox editG2SmsgCheckBox;
        private System.Windows.Forms.ToolStripMenuItem deleteALLMessagesToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip eventsContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem deleteALLEventsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteSelectedEventMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findToolStripMenuItem;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ToolStripMenuItem addCommentToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tlpLeftPad;
        private System.Windows.Forms.TextBox padCommandTextBox;
        private System.Windows.Forms.TableLayoutPanel tlpPadRight;
        private System.Windows.Forms.Label padCommandLabel;
        private System.Windows.Forms.ToolStripMenuItem findG2SmessageMNI;
        private System.Windows.Forms.ToolStripMenuItem findEventsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findAssociationMessageMenuItem;
        public System.Windows.Forms.ListView listView1;
        public System.Windows.Forms.CheckBox validCommandIdCheckBox;
        private System.Windows.Forms.ToolStripMenuItem reSendToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editAndReSendToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
        public System.Windows.Forms.Button button3;
        private System.Windows.Forms.CheckBox ProgressiveCheckBox;
        public System.Windows.Forms.Timer timer2;
        public System.Windows.Forms.TextBox serverPortTextBox;
        public System.Windows.Forms.CheckBox echoCheckBox;
        private System.Windows.Forms.ToolStripMenuItem importVariablesToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel TLPBottom;
        private System.Windows.Forms.CheckBox serialCleanupCheckBox;
        private System.Windows.Forms.ContextMenuStrip EGMsContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem removeEGMToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel TLPSubBottom;
        public System.Windows.Forms.Label testScriptLabel;
        public System.Windows.Forms.ListView ConnectedEGMsListView;
        private System.Windows.Forms.Label sheetNumberLabel;
        private System.Windows.Forms.ToolStripMenuItem insertRowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteRowToolStripMenuItem;
        public System.Windows.Forms.TextBox voucherTextBox;
        public System.Windows.Forms.ComboBox voucherComboBox;
        public System.Windows.Forms.CheckBox voucherCheckBox;
        private System.Windows.Forms.CheckBox alphaCheckBox;
        private System.Windows.Forms.ToolStripMenuItem stopTestHereToolStripMenuItem;
        private System.Windows.Forms.CheckBox padEtherCheckBox;
        public System.Windows.Forms.ComboBox padIpsComboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox g2sCleanupCheckBox;
        private System.Windows.Forms.ComboBox sheetsComboBox;
        private System.Windows.Forms.ToolStripMenuItem importG2SLogToolStripMenuItem;
        public System.Windows.Forms.CheckBox PlayerContextCheckBox;
        public System.Windows.Forms.CheckBox g2sExceptionCheckBox;
        public System.Windows.Forms.TextBox etherPadPortTextBox;
        public System.Windows.Forms.CheckBox eventLoggerCheckBox;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}

