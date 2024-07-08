using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace WindowsApplication1 {
    public partial class DisplayMessageForm : Form {
        private List<string> sMsgs;                 // list of messages to be displayed

        public DisplayMessageForm(List<string> msgs) {
            InitializeComponent();
            sMsgs = msgs;
            this.Cursor = Cursors.Arrow;
            int msgsLength = 0;
            foreach (string msg in msgs) {
                msgsLength += msg.Length;
                if (msgsLength > 100000)
                    break;
            }
           if (radioButton3.Checked) {
                if (msgsLength > 100000) {
                    radioButton3.Checked = false;
                    radioButton3.Enabled = false;
                    radioButton2.Checked = true;
                    radioButton_Enter(radioButton2, null);
                }
                else
                    radioButton_Enter(radioButton3, null);
            }
            else if (radioButton2.Checked) {
                radioButton3.Enabled = (msgsLength <= 100000);
                radioButton_Enter(radioButton2, null);
            }
        }

        private void radioButton_Enter(object sender, EventArgs e) {
            radioButton1.Checked = sender.Equals(radioButton1);
            radioButton2.Checked = sender.Equals(radioButton2);
            radioButton3.Checked = sender.Equals(radioButton3);
            //Properties.Settings.Default.radioViewMessageXML = sender.Equals(radioButton3);
            this.Cursor = Cursors.WaitCursor;
            richTextBox1.Clear();
            string g2sNsUri = "http://www.gamingstandards.com/wsdl/g2s/v1.0";
            if (radioButton1.Checked) {
                richTextBox1.WordWrap = true;
                foreach (string msg in sMsgs) {
                    richTextBox1.AppendText(msg + "\n\n\n");
                }
            }
            else if (radioButton2.Checked) {
                richTextBox1.WordWrap = false;
                foreach (string msg in sMsgs) {
                    if (msg.IndexOf("<?xml") != -1) {
                        displayMessage(msg.Substring(msg.IndexOf("<?xml")));
                        richTextBox1.AppendText("\n\n\n");
                    }
                }
            }
            else if (radioButton3.Checked)
            {
                this.Cursor = Cursors.WaitCursor;
                richTextBox1.Clear();

                XmlDocument xmlEnv = new XmlDocument();

                richTextBox1.WordWrap = false;
                foreach (string msg in sMsgs)
                {
                    if (msg.IndexOf("<?xml") != -1)
                    {
                        try
                        {
                            xmlEnv.LoadXml(msg.Substring(msg.IndexOf("<?xml")));
                            //xmlEnv.LoadXml(msg.Trim());
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(msg);
                            richTextBox1.AppendText(ex.ToString());
                            this.Cursor = Cursors.Arrow;
                            return;
                        }
                        if (xmlEnv.GetElementsByTagName("g2sRequest", g2sNsUri)[1] != null)
                        {
                            displayMessage(xmlEnv.GetElementsByTagName("g2sRequest", g2sNsUri)[1].InnerText);
                            richTextBox1.AppendText("\n\n\n");
                        }
                        else if (xmlEnv.GetElementsByTagName("g2s:g2sRequest")[1] != null)
                        {
                            displayMessage(xmlEnv.GetElementsByTagName("g2s:g2sRequest")[1].InnerText);
                            richTextBox1.AppendText("\n\n\n");
                        }
                        else if (xmlEnv.GetElementsByTagName("g2sRequest")[1] != null)
                        {
                            displayMessage(xmlEnv.GetElementsByTagName("g2sRequest")[1].InnerText);
                            richTextBox1.AppendText("\n\n\n");
                        }
                        else if (xmlEnv.GetElementsByTagName("g2sResponse", g2sNsUri)[0] != null)
                        {
                            displayMessage(xmlEnv.GetElementsByTagName("g2sResponse", g2sNsUri)[0].InnerText);
                            richTextBox1.AppendText("\n\n\n");
                        }
                        else if (xmlEnv.GetElementsByTagName("g2s:g2sResponse")[0] != null)
                        {
                            displayMessage(xmlEnv.GetElementsByTagName("g2s:g2sResponse")[0].InnerText);
                            richTextBox1.AppendText("\n\n\n");
                        }
                        else if (xmlEnv.GetElementsByTagName("g2sResponse")[0] != null)
                        {
                            displayMessage(xmlEnv.GetElementsByTagName("g2sResponse")[0].InnerText);
                            richTextBox1.AppendText("\n\n\n");
                        }
                    }
                }
            }
            this.Cursor = Cursors.Arrow;
        }

        /// <summary>
        /// Displays the message with XML colors if the message does not contain malformed XML
        /// </summary>
        /// @Nic Herndon
        /// <param name="sMsg">XML message to display</param>
        private void displayMessage(string sMsg) {
            XmlDocument xmlMsg = new XmlDocument();
            try {
                xmlMsg.LoadXml(sMsg);
                foreach (XmlNode x in xmlMsg.ChildNodes)
                    displayNode(x, "");
            }
            catch (XmlException) {
                richTextBox1.AppendText(sMsg);
            }
        }

        /// <summary>
        /// Displays recursively each node contained in the sMsg.ChildNodes.
        /// </summary>
        /// @Nic Herndon
        /// <param name="xNode">Node to display</param>
        /// <param name="indent">Indent of this node</param>
        private void displayNode(XmlNode xNode, string indent) {
            switch (xNode.NodeType) {
                case XmlNodeType.XmlDeclaration:
                    #region XmlDeclaration
                    int sIndex;
                    int eIndex;
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "<?";
                    richTextBox1.SelectionColor = Color.Brown; richTextBox1.SelectedText = "xml ";
                    richTextBox1.SelectionColor = Color.Red; richTextBox1.SelectedText = "version";
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "=";
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\"";
                    sIndex = xNode.Value.IndexOf("\"");
                    eIndex = xNode.Value.IndexOf("\"", sIndex + 1);
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = xNode.Value.Substring(sIndex + 1, eIndex - sIndex - 1);
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\" ";
                    richTextBox1.SelectionColor = Color.Red; richTextBox1.SelectedText = "encoding";
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "=";
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\"";
                    sIndex = xNode.Value.IndexOf("\"", eIndex + 1);
                    eIndex = xNode.Value.IndexOf("\"", sIndex + 1);
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = xNode.Value.Substring(sIndex + 1, eIndex - sIndex - 1);
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\"";
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "?>\n";
                    break;
                    #endregion
                case XmlNodeType.Element:
                    #region Element
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = indent + "<";
                    richTextBox1.SelectionColor = Color.Brown; richTextBox1.SelectedText = xNode.Name;
                    if (xNode.Attributes != null)
                        foreach (XmlAttribute a in xNode.Attributes)
                            displayNode(a, indent);
                    int element = 0;        // 0 - empty, 1 - has subelements, 2 - has text, 3 - has text and subelements
                    foreach (XmlNode n in xNode.ChildNodes) {
                        // if this element has subelements
                        if (n.NodeType == XmlNodeType.Element) {
                            if (element == 0)
                                element = 1;
                            else if (element == 2)
                                element = 3;
                        }
                        // if this element has text
                        else if (n.NodeType == XmlNodeType.Text) {
                            if (element == 0)
                                element = 2;
                            if (element == 1)
                                element = 3;
                        }
                    }
                    // if this element has text
                    if (element > 1) {
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = ">";
                        // display the text
                        foreach (XmlNode n in xNode.ChildNodes) {
                            // if this element has text
                            if (n.NodeType == XmlNodeType.Text) {
                                displayNode(n, indent);
                            }
                        }
                        // if this element has subelements, as well
                        if (element > 2) {
                            richTextBox1.SelectedText = "\n";
                            // display the subelements
                            foreach (XmlNode n in xNode.ChildNodes) {
                                // if this element has subelements
                                if (n.NodeType == XmlNodeType.Element) {
                                    displayNode(n, indent + "  ");
                                }
                            }
                            richTextBox1.SelectedText = indent;
                        }
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "</";
                        richTextBox1.SelectionColor = Color.Brown; richTextBox1.SelectedText = xNode.Name;
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = ">\n";
                    }
                    // if this element has only subelements
                    else if (element == 1) {
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = ">\n";
                        // display the subelements
                        foreach (XmlNode n in xNode.ChildNodes) {
                            // if this element has subelements
                            if (n.NodeType == XmlNodeType.Element) {
                                displayNode(n, indent + "  ");
                            }
                        }
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = indent + "</";
                        richTextBox1.SelectionColor = Color.Brown; richTextBox1.SelectedText = xNode.Name;
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = ">\n";
                    }
                    // if this element has no subelements and no text
                    else {
                        richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "/>\n";
                    }
                    break;
                    #endregion
                case XmlNodeType.Attribute:
                    #region Attribute
                    richTextBox1.SelectionColor = Color.Red; richTextBox1.SelectedText = " " + xNode.Name;
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = "=";
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\"";
                    richTextBox1.SelectionColor = Color.Blue; richTextBox1.SelectedText = xNode.Value;
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = "\"";
                    break;
                    #endregion
                case XmlNodeType.Text:
                    #region Text
                    richTextBox1.SelectionColor = Color.Black; richTextBox1.SelectedText = xNode.InnerText;
                    break; 
                    #endregion
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void OKbutton_Click(object sender, EventArgs e)
        {
            Close();
        }

        public int FindNextText(string text, int start, bool forward)
        {
            // Initialize the return value to false by default.
            int returnValue = -1;

            // Ensure that a search string has been specified and a valid start point.
            if (text.Length > 0 && start >= 0)
            {
                // Obtain the location of the search string in richTextBox1.
                int indexToText;
                if (forward)
                {
                    indexToText = richTextBox1.Find(text, start, RichTextBoxFinds.None);
                }
                else
                {
                    indexToText = richTextBox1.Find(text, 0, start, RichTextBoxFinds.Reverse);
                }
     
                // Determine whether the text was found in richTextBox1.
                if (indexToText >= 0)
                {
                    returnValue = indexToText;
                }
            }

            return returnValue;
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            if (findTextBox.Text != "")
            {
                int index = richTextBox1.SelectionStart;
                
                if (index < richTextBox1.TextLength - 2)
                    index++;

                string findText = findTextBox.Text;
                index = FindNextText(findText, index, true);
                
                if (index < 1)
                    TopMostMessageBox.Show("Reached the End");
                else
                {
                    //richTextBox1.Select(index, findText.Length);
                    //richTextBox1.Focus();
                    //richTextBox1.ScrollToCaret();
                    richTextBox1.Focus();
                    richTextBox1.Select();
                    richTextBox1.SelectionBackColor = Color.Yellow;
                    richTextBox1.SelectionStart = index;
                    richTextBox1.SelectionLength = findText.Length;
                    richTextBox1.ScrollToCaret();
                    richTextBox1.Select(index + findText.Length, 0);
                }
            }
        }

        private void prevButton_Click(object sender, EventArgs e)
        {
            if (findTextBox.Text != "")
            {
                int index = richTextBox1.SelectionStart;

                string findText = findTextBox.Text;

                if (index > 0)
                    index--;

                index = FindNextText(findText, index, false);

                if (index < 1)
                    TopMostMessageBox.Show("Reached the Beginning");
                else
                {
                    richTextBox1.Focus();
                    richTextBox1.Select();
                    richTextBox1.SelectionBackColor = Color.Yellow;
                    richTextBox1.SelectionStart = index;
                    richTextBox1.SelectionLength = findText.Length;
                    richTextBox1.ScrollToCaret();
                    richTextBox1.Select(index + findText.Length, 0);
    
                }
            }
        }

        private void findTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                prevButton.PerformClick();
            }
        }
        // ctrl+u pressed
        private void richTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F && e.Control)
                findTextBox.Focus();
        }

    }
}