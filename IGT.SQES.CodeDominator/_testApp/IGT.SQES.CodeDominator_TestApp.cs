using System;
using System.Text;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Collections.Generic;
using IGT.SQES.CodeDominator;


namespace IGT.SQES.CodeDominator_TestApp
{
	/// <summary>
	/// Example code builder using CodeDOM.
	/// </summary>
	public class TestApp : System.Windows.Forms.Form
	{
		private System.Windows.Forms.Button btnCalculate;
        private TextBox txtResult;
        private TextBox txtCalculate;
        private TextBox txtCompile;
        private Button button1;
        private Button button2;
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public TestApp()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.btnCalculate = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.txtCalculate = new System.Windows.Forms.TextBox();
            this.txtCompile = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCalculate
            // 
            this.btnCalculate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCalculate.Location = new System.Drawing.Point(194, 261);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(128, 23);
            this.btnCalculate.TabIndex = 1;
            this.btnCalculate.Text = "Use Equation Solver";
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // txtResult
            // 
            this.txtResult.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResult.Location = new System.Drawing.Point(64, 132);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtResult.Size = new System.Drawing.Size(389, 63);
            this.txtResult.TabIndex = 2;
            // 
            // txtCalculate
            // 
            this.txtCalculate.AcceptsReturn = true;
            this.txtCalculate.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCalculate.Location = new System.Drawing.Point(64, 12);
            this.txtCalculate.Multiline = true;
            this.txtCalculate.Name = "txtCalculate";
            this.txtCalculate.Size = new System.Drawing.Size(389, 114);
            this.txtCalculate.TabIndex = 3;
            // 
            // txtCompile
            // 
            this.txtCompile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCompile.Location = new System.Drawing.Point(64, 201);
            this.txtCompile.Multiline = true;
            this.txtCompile.Name = "txtCompile";
            this.txtCompile.ReadOnly = true;
            this.txtCompile.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtCompile.Size = new System.Drawing.Size(389, 57);
            this.txtCompile.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button1.Location = new System.Drawing.Point(328, 261);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(125, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "Use Script Executer";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button2.Location = new System.Drawing.Point(64, 261);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(124, 23);
            this.button2.TabIndex = 6;
            this.button2.Text = "Use CodeDominator";
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // TestApp
            // 
            this.ClientSize = new System.Drawing.Size(521, 296);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtCompile);
            this.Controls.Add(this.txtCalculate);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnCalculate);
            this.Name = "TestApp";
            this.Text = "CodeDominator_TestApp";
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() 
		{
			Application.Run(new TestApp());
		}


        void InitializeFields()
        {
            txtResult.Text = "\"this\"";
            txtCompile.Text = "";
        }


		private void btnCalculate_Click(object sender, System.EventArgs e)
		{
            // Blank out result fields and compile result fields
            InitializeFields();

            IGT.SQES.CodeDominator.EquationSolver mySolver = new IGT.SQES.CodeDominator.EquationSolver();
            // change evaluation string to pick up Math class members
            this.txtResult.Text = mySolver.Solve(txtCalculate.Text);
            this.txtCompile.Text = txtCalculate.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Blank out result fields and compile result fields
            InitializeFields();



            IGT.SQES.CodeDominator.ScriptExecuter myExecuter = new IGT.SQES.CodeDominator.ScriptExecuter();
            // change evaluation string to pick up Math class members
            this.txtResult.Text = myExecuter.Execute(txtCalculate.Text);
            this.txtCompile.Text = myExecuter.CompiledSource;
        }

        private void button2_Click(object sender, EventArgs e)
        {

            try
            {

                List<String> ReferencedAssemblies = new List<string>();
                ReferencedAssemblies.Add("IGT.PA.Framework.Common.dll");
                ReferencedAssemblies.Add("IGT.PA.Framework.EgmClients.Avp.dll");
                ReferencedAssemblies.Add("IGT.PA.Framework.EgmClients.Avp.UnitTests.dll");
                ReferencedAssemblies.Add("IGT.PA.Framework.EgmClients.Bronx.dll");
                ReferencedAssemblies.Add("IGT.PA.Framework.EgmClients.Interfaces.dll");
                ReferencedAssemblies.Add("IGT.PA.Framework.EgmClients.Sas.dll");
                ReferencedAssemblies.Add("IGT.SQES.CodeDominator.dll");

                List<String> NamespaceImports = new List<string>();
                NamespaceImports.Add("IGT.PA.Framework.EgmClients");
                NamespaceImports.Add("IGT.PA.Framework.EgmClients.Common");
                NamespaceImports.Add("IGT.PA.Framework.EgmClients.Avp");
                NamespaceImports.Add("IGT.PA.Framework.EgmClients.Avp.UnitTests");
                NamespaceImports.Add("IGT.PA.Framework.EgmClients.Bronx");
                NamespaceImports.Add("IGT.PA.Framework.EgmClients.Interfaces");
                NamespaceImports.Add("IGT.PA.Framework.EgmClients.Interfaces.Enumerations");
                NamespaceImports.Add("IGT.PA.Framework.EgmClients.Sas");
                NamespaceImports.Add("IGT.SQES.CodeDominator");

                // build the class using codedom
                CodeDomWrapper myCodeDom = new CodeDomWrapper("RuntimeScriptExecuter", "Executer", "Execute", "somethingelse", txtCalculate.Text, ReferencedAssemblies, NamespaceImports);

                // compile the class into an in-memory assembly.
                // if it doesn't compile, show errors in the window
                string results = myCodeDom.CompilerResult;
                this.txtCompile.Text = myCodeDom.CompiledSource;

                // if the code compiled okay,
                // run the code using the new assembly (which is inside the results)
                if (!results.ToUpper().Contains("ERROR"))
                {
                    // run the evaluation function
                    this.txtResult.Text = myCodeDom.RunCode();
                }
                else
                {
                    this.txtResult.Text = results;
                }
            }
            catch (Exception sysEx)
            {
                this.txtResult.Text = sysEx.Message;
            }

        }

    }
}

