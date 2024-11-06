using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace WindowsApplication1
{
    public partial class testViewForm : Form
    {

        public MasterForm MyParentForm;

        public testViewForm(MasterForm myParentForm)
        {
            InitializeComponent();

            MyParentForm = myParentForm;
        }

        private void nextButton_Click(object sender, EventArgs e)
        {        
            int selectedItem = MyParentForm.listView1.SelectedItems[0].Index;
            if (selectedItem < MyParentForm.listView1.Items.Count - 1)
            {
                MyParentForm.listView1.Items[selectedItem + 1].Selected = true;
                MyParentForm.listView1.SelectedItems[0].EnsureVisible();
                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    dataGridView1[i, 0].Value = MyParentForm.listView1.SelectedItems[0].SubItems[i].Text;
                }
                // update column header tips
                updateTips();
            }
        }
        
        private void previousButton_Click(object sender, EventArgs e)
        {
            int selectedItem = MyParentForm.listView1.SelectedItems[0].Index;
            if (selectedItem > 0)
            {
                MyParentForm.listView1.Items[selectedItem - 1].Selected = true;
                MyParentForm.listView1.SelectedItems[0].EnsureVisible();
                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    dataGridView1[i, 0].Value = MyParentForm.listView1.SelectedItems[0].SubItems[i].Text;
                }
                // update column header tips
                updateTips();
                
            }
        }
        // update the column header tips
        public void updateTips()
        {
            switch (dataGridView1.Rows[0].Cells[2].Value.ToString().ToUpper().Replace("!", ""))
            {
             
                case "TITLE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Displays a Title Page to the Tester";
                    dataGridView1.Columns[4].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "VERIFY SETTINGS":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Verifies TSR initial settings\r\n"
                                                         + "keywords: PAD,SAS,STOP_ON_FAILURE,SORT_ATTRIBUTES,\r\n"
                                                         + "AUTO_REPLY,SHOW_TX,VALIDATE_CMD_IDS,SERIAL_CLEANUP";
                    dataGridView1.Columns[4].ToolTipText = "Required TSR Settings - delimited by \",\"";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "NOTIFY":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Sends an Email to recipient(s)";
                    dataGridView1.Columns[4].ToolTipText = "Email Address(s) - ';' delimited.";
                    dataGridView1.Columns[5].ToolTipText = "Email Subject Text";
                    dataGridView1.Columns[6].ToolTipText = "Email Body Text";
                    dataGridView1.Columns[7].ToolTipText = "*Optional: Keyword 'Attachment'\r\n"
                                                         + "Sends the test script results as an attachment.";
                    break;
                case "EXCEL SAVE AS":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Converts an excel file to .csv or .txt";
                    dataGridView1.Columns[4].ToolTipText = "Source File Name";
                    dataGridView1.Columns[5].ToolTipText = "Result File Name";
                    dataGridView1.Columns[6].ToolTipText = "n/a";
                    dataGridView1.Columns[7].ToolTipText = "n/a";
                    break;
                case "SAVE RESULTS":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Saves the specified results";
                    dataGridView1.Columns[4].ToolTipText = "*Optional: Test Script Result File Name(*.xls or *.xlsx)";
                    dataGridView1.Columns[5].ToolTipText = "*Optional: G2S Message Log File Name(*.rtf)";
                    dataGridView1.Columns[6].ToolTipText = "*Optional: PAD Message Log File Name(*.rtf or *.txt)";
                    dataGridView1.Columns[7].ToolTipText = "*Optional: SAS Message Log File Name(*.rtf or *.txt)";
                    break;
                case "CLEAR LOGS":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Clears the test logs";
                    dataGridView1.Columns[4].ToolTipText = "Log(s) to clear (PAD,SAS,G2S MESSAGES,G2S EVENTS)";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "LOGIN":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Displays a login form to the user";
                    dataGridView1.Columns[4].ToolTipText = "Optional: Title of the Prompt";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "MATRIX MQL":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Runs a Matrix MQL statement/query";
                    dataGridView1.Columns[4].ToolTipText = "Matrix MQL command/statement to run";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "*Optional: Delimiter";
                    dataGridView1.Columns[7].ToolTipText = "Variable(s) to MQL result in";
                    break;
                case "PROMPT":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Displays an intructions window to the tester";
                    dataGridView1.Columns[4].ToolTipText = "Text that is shown to the tester";
                    dataGridView1.Columns[5].ToolTipText = "Optional: Title of the Prompt";
                    dataGridView1.Columns[6].ToolTipText = "TSR setting restrictions: keyword \"ShowDialog()\")";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "PROMPT IMAGE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup,Pass,Fail";
                    dataGridView1.Columns[2].ToolTipText = "Displays an image to the tester";
                    dataGridView1.Columns[4].ToolTipText = "Bit Map Image File to display";
                    dataGridView1.Columns[5].ToolTipText = "Optional: Title of the Window(can be used for instructions)";
                    dataGridView1.Columns[6].ToolTipText = "Optional: Delimiter - default is semi-colon";
                    dataGridView1.Columns[7].ToolTipText = "Optional: Variable to store rectangles in(for cropping purposes).";
                    break;
                case "PROMPT STORE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail\r\n"
                                                         + "note: Fail only occurs if an\r\n"
                                                         + "invalid variable name was designated";
                    dataGridView1.Columns[2].ToolTipText = "Stores input from the tester";
                    dataGridView1.Columns[4].ToolTipText = "Text that is shown to the tester";
                    dataGridView1.Columns[5].ToolTipText = "Variable(s) where input is stored";
                    dataGridView1.Columns[6].ToolTipText = "Delimiter <optional> default: ','";
                    dataGridView1.Columns[7].ToolTipText = "Optional: Title of the Prompt";
                    dataGridView1.Columns[8].ToolTipText = "Stored value(s)";
                    break;
                case "PROMPT SELECT":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail\r\n"
                                                         + "note: Fail only occurs if an\r\n"
                                                         + "invalid variable name was designated";
                    dataGridView1.Columns[2].ToolTipText = "Stores the selection from the tester";
                    dataGridView1.Columns[4].ToolTipText = "Available selections for the user";
                    dataGridView1.Columns[5].ToolTipText = "Variable where the selection is stored";
                    dataGridView1.Columns[6].ToolTipText = "Delimiter <optional> default: ','";
                    dataGridView1.Columns[7].ToolTipText = "Text/Instructions to display to the user.";
                    dataGridView1.Columns[8].ToolTipText = "Stored value(s)";
                    break;
                case "PROMPT CHECKBOX":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail\r\n"
                                                         + "note: Fail only occurs if an\r\n"
                                                         + "invalid variable name was designated";
                    dataGridView1.Columns[2].ToolTipText = "Stores the values of the checkboxes";
                    dataGridView1.Columns[4].ToolTipText = "Description(s) of checkbox items";
                    dataGridView1.Columns[5].ToolTipText = "Variable(s) where the checkbox states are stored";
                    dataGridView1.Columns[6].ToolTipText = "Delimiter <optional> default: ','";
                    dataGridView1.Columns[7].ToolTipText = "N/A";
                    dataGridView1.Columns[8].ToolTipText = "Stored value(s)";
                    break;
                case "PROMPT VERIFY":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Pass, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Tester Verification.";
                    dataGridView1.Columns[4].ToolTipText = "Text that is shown to the tester";
                    dataGridView1.Columns[5].ToolTipText = "Optional: Title of the Prompt";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "SET G2S PORT":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Sets the current G2S port to listen/send on.";
                    dataGridView1.Columns[4].ToolTipText = "New port to use.";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "G2S PERIODIC MESSAGE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Sends a periodical message/heart beat.";
                    dataGridView1.Columns[4].ToolTipText = "G2S Command Name (bonusActivity)";
                    dataGridView1.Columns[5].ToolTipText = "Timer Enabled (True,False)";
                    dataGridView1.Columns[6].ToolTipText = "Timer Interval (ms)";
                    dataGridView1.Columns[7].ToolTipText = "Class element of the command to send.";
                    break;
                case "G2S SEND RAW":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Sends a raw G2S command to the egm\r\n"
                                                         + "Only the SOAP Envelope is pre-packaged.";
                    dataGridView1.Columns[4].ToolTipText = "XML Command to Send";
                    dataGridView1.Columns[5].ToolTipText = "Optional: Label/g2sAck designator";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "Optional: Specified EGM ID, IP Address, or Index\r\n"
                                                         + "to send to (when multiple EGMS are connected).";
                    break;
                case "G2S SEND":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Sends a G2S command to the egm";
                    dataGridView1.Columns[4].ToolTipText = "Command to Send\r\n"
                                                         + "note:  uses the same format as\r\n"
                                                         + "the G2S HOST SIMULATOR scripts.";
                    dataGridView1.Columns[5].ToolTipText = "Optional: keyword (G2S_response)-\r\n"
                                                         + "sets the sessionType = G2S_response";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "Optional: Specified EGM ID, IP Address, or Index\r\n"
                                                         + "to send to (when multiple EGMS are connected).";
                    break;
                case "VERIFY G2S EVENTS":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Pass, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Verifies a G2S message from the\r\n"
                                                         + "Events/Errors List";
                    dataGridView1.Columns[4].ToolTipText = "Designated code to find from the list.\r\n"
                                                         + "note:  This is the first step in finding\r\n"
                                                         + "the message(was the message received?)";
                    dataGridView1.Columns[5].ToolTipText = "Optional:  Specified text that should be\r\n"
                                                         + "contained within the selected message";
                    dataGridView1.Columns[6].ToolTipText = "Optional:  Specified text that should NOT\r\n"
                                                         + "be contained in the selected message.";
                    dataGridView1.Columns[7].ToolTipText = "Optional:  Number of messages to look back\r\n"
                                                         + "note:  allows you to search past the last\r\n"
                                                         + "received event/error";
                    break;
                case "VERIFY G2S MESSAGE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Pass, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Verifies a G2S message from the\r\n"
                                                         + "G2S Messages List.";
                    dataGridView1.Columns[4].ToolTipText = "Designated Message(class.command) to find from the list.\r\n"
                                                         + "note:  This is the first step in finding the message\r\n"
                                                         + "ie- was the message received?";
                    dataGridView1.Columns[5].ToolTipText = "Specified XML text that should be\r\n"
                                                         + "contained within the specified message\r\n"
                                                         + "keywords: TSR_ignore - ignores the value of an attribute,\r\n"
                                                         + "but verifies the attribute is present.";
                    dataGridView1.Columns[6].ToolTipText = "N/A";
                    dataGridView1.Columns[7].ToolTipText = "Maximum Number of specified messages (input 1)\r\n"
                                                         + "to look back. ";
                    break;
                case "G2S MESSAGE CONTAINS":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Pass, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Verifies a G2S message from the\r\n"
                                                         + "G2S Messages List";
                    dataGridView1.Columns[4].ToolTipText = "Designated Message(class.command) to find from the list.\r\n"
                                                         + "note:  This is the first step in finding the message\r\n"
                                                         + "- was the message received?";
                    dataGridView1.Columns[5].ToolTipText = "Optional:  Specified text that should be\r\n"
                                                         + "contained within the selected message";
                    dataGridView1.Columns[6].ToolTipText = "Optional:  Specified text that should NOT\r\n"
                                                         + "be contained in the selected message.";
                    dataGridView1.Columns[7].ToolTipText = "Optional:  Number of messages to look back\r\n"
                                                         + "note:  allows you to search past the last\r\n"
                                                         + "received G2S Message";
                    break;
                case "G2S RESPONSE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Verifies a G2S message from the\r\n"
                                                         + "G2S Messages List and sends a response";
                    dataGridView1.Columns[4].ToolTipText = "Designated Message(class.command) to find from the list.\r\n"
                                                         + "note:  This is the first step in finding the message\r\n"
                                                         + "- was the message received?";
                    dataGridView1.Columns[5].ToolTipText = "Optional:  Specified text that should be\r\n"
                                                         + "contained within the selected message";
                    dataGridView1.Columns[6].ToolTipText = "Response to send to the selected message.";
                    dataGridView1.Columns[7].ToolTipText = "Optional:  Number of messages to look back\r\n"
                                                         + "note:  allows you to search past the last\r\n"
                                                         + "received G2S Message";
                    break;
                case "G2S EVENT STORE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Stores the text in between two specified\r\n"
                                                         + "texts. (preText'storedText'postText)";
                    dataGridView1.Columns[4].ToolTipText = "Designated G2S Event to find from the list.\r\n"
                                                         + "note:  This is the specified event to store from.";
                    dataGridView1.Columns[5].ToolTipText = "Specified preText,postText - what's in the middle\r\n"
                                                         + "is stored.";
                    dataGridView1.Columns[6].ToolTipText = "Variable(s) to be stored in.";
                    dataGridView1.Columns[7].ToolTipText = "Optional:  Number of messages to look back\r\n"
                                                         + "note:  allows you to search past the last\r\n"
                                                         + "received G2S Event";
                    dataGridView1.Columns[8].ToolTipText = "Stored value(s)";
                    break;
                case "G2S STORE1":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Stores the text in between two specified\r\n"
                                                         + "texts. (preText'storedText'postText)";
                    dataGridView1.Columns[4].ToolTipText = "Designated Message(class.command) to find from the list.\r\n"
                                                         + "note:  This is the designate message to store from.";
                    dataGridView1.Columns[5].ToolTipText = "Specified preText,postText - what's in the middle\r\n"
                                                         + "is stored.";
                    dataGridView1.Columns[6].ToolTipText = "Variable(s) to be stored in.";
                    dataGridView1.Columns[7].ToolTipText = "Optional:  Number of messages to look back\r\n"
                                                         + "note:  allows you to search past the last\r\n"
                                                         + "received G2S Message";
                    dataGridView1.Columns[8].ToolTipText = "Stored value(s)";
                    break;
                case "G2S STORE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Stores the value of the specified attribute\r\n"
                                                         + "within the selected message.";
                    dataGridView1.Columns[4].ToolTipText = "Designated Message(class.command) to find from the list.\r\n"
                                                         + "note:  This is the designate message to store from.";
                    dataGridView1.Columns[5].ToolTipText = "Attribute name(s) to store from.";
                    dataGridView1.Columns[6].ToolTipText = "Variable(s) to be stored in.";
                    dataGridView1.Columns[7].ToolTipText = "Optional:  Number of messages to look back\r\n"
                                                         + "note:  allows you to search past the last\r\n"
                                                         + "received G2S Message";
                    dataGridView1.Columns[8].ToolTipText = "Stored value(s)";
                    break;
                case "G2S ON/OFF":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Toggles G2S communication OFF and ON";
                    dataGridView1.Columns[4].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "SET MARKERS":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Sets received limit marker for the specified sent/received list.";
                    dataGridView1.Columns[4].ToolTipText = "The specified list (example: PAD,SAS,G2S MESSAGE,G2S EVENT)\r\n"
                                                         + "An <EMPTY> value applies to all protocols.)";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "G2S ACKS ON/OFF":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Toggles G2S Class/Command specific automatic\r\n"
                                                         + "responses OFF and ON";
                    dataGridView1.Columns[4].ToolTipText = "Specified class or command (bonus, commConfig, meters,\r\n"
                                                         + "communications, gat, eventHandler, idReader,\r\n"
                                                         + "player, voucher, g2sAck, and \"\"-all others";
                    dataGridView1.Columns[5].ToolTipText = "Specified Class/Response State - ON/TRUE or OFF/FALSE";
                    dataGridView1.Columns[6].ToolTipText = "Specified response you want to edit the reponse of.";
                    dataGridView1.Columns[7].ToolTipText = "Response Details";
                    dataGridView1.Columns[8].ToolTipText = "Automatic Responses State";
                    break;
                case "PAD SEND":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Setup";
                    dataGridView1.Columns[2].ToolTipText = "Sends PAD command(s) to the egm";
                    dataGridView1.Columns[4].ToolTipText = "First or multiple PAD commands to send\r\n"
                                                         + "note: multiple commands can be sent\r\n"
                                                         + "      when delimited by a comma (,)";
                    dataGridView1.Columns[5].ToolTipText = "*OPTIONAL: second PAD command to send";
                    dataGridView1.Columns[6].ToolTipText = "*OPTIONAL: specified COMMPORT or IP address to send to.";
                    dataGridView1.Columns[7].ToolTipText = "*OPTIONAL: delimiter for sending multiple commands.\r\n"
                                                         + "Keyword: 'Symbols' - lineEnding Delimiter with (;) ignoring\r\n"
                                                         + "Keyword: 'LineEnd' - LineEnding/new line delimiter";
                    break;
                case "PAD STORE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Stores text from the PAD text box";
                    dataGridView1.Columns[4].ToolTipText = "Variable(s) where text is stored";
                    dataGridView1.Columns[5].ToolTipText = "*Optional:  delimiter for multi-storage\r\n"
                                                         + "Keyword: 'LineEnd' - LineEnding/new line delimiter";
                    dataGridView1.Columns[6].ToolTipText = "*Optional:  outerText for storing innerText.";
                    dataGridView1.Columns[7].ToolTipText = "*Optional:  Offset from the last line\r\n"
                                                         + "in the text box, or Originating PAD COMMAND";
                    dataGridView1.Columns[8].ToolTipText = "Stored value(s)";
                    break;
                case "PAD VERIFY":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Pass, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Verifies text in the PAD text box\r\n"
                                                         + "from the last line";
                    dataGridView1.Columns[4].ToolTipText = "Specified verification text.";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "Optional:  Offset from last received text.\r\n"
                                                         + "Default is 1 if not specified";
                    break;
                case "PAD ON/OFF":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Toggles or sets the PAD communications OFF/ON";
                    dataGridView1.Columns[4].ToolTipText = "Optional: Desired State <ON> or <OFF>";
                    dataGridView1.Columns[5].ToolTipText = "Optional: EGM URI Connection<ipaddress:port> to control";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "SAS SEND":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Sends a sas command to the egm\r\n"
                                                         + "note:  address and crc are added\r\n"
                                                         + "       automatically";
                    dataGridView1.Columns[4].ToolTipText = "Command to Send(not including adr/crc)";
                    dataGridView1.Columns[5].ToolTipText = "*Optional:  Address to send to.";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "SAS STORE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Stores text from the SAS text box";
                    dataGridView1.Columns[4].ToolTipText = "Variable(s) where text is stored";
                    dataGridView1.Columns[5].ToolTipText = "*Optional:  delimiter for multi-storage";
                    dataGridView1.Columns[6].ToolTipText = "*Optional:  Byte Index, Number of Bytes";
                    dataGridView1.Columns[7].ToolTipText = "*Optional:  Offset from the last line\r\n"
                                                         + "            in the text box.";
                    dataGridView1.Columns[8].ToolTipText = "Stored value(s)";
                    break;
                case "SAS VERIFY":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Pass, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Verifies text in the SAS text box\r\n"
                                                         + "from the last line";
                    dataGridView1.Columns[4].ToolTipText = "Specified verification text.";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "Optional:  Offset from last received text.\r\n"
                                                         + "Default is 2 if not specified";
                    break;
                case "SAS CONTAINS":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Pass, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Searches the entire SAS text box for\r\n"
                                                         + "the specified text";
                    dataGridView1.Columns[4].ToolTipText = "Specified verification text.";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "SAS PARSE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Pass, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Verifies last line in the SAS text box\r\n"
                                                         + "with don't care(XX) logic.";
                    dataGridView1.Columns[4].ToolTipText = "Specified verification text not including\r\n"
                                                         + "address or CRC, XX-denotes don't care,\r\n"
                                                         + "and the CRC is verified separately";
                    dataGridView1.Columns[5].ToolTipText = "Optional: Offset from start";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "Optional:  Number of messages to look back.";
                    break;
                case "SET SAS ADDRESS":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Updates the SAS Address.";
                    dataGridView1.Columns[4].ToolTipText = "Address to be changed to.";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "SAS ON/OFF":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Toggles SAS communication OFF and ON";
                    dataGridView1.Columns[4].ToolTipText = "*Optional: state (ON,OFF,\"\") \r\n if left empty this toggles the current state";
                    dataGridView1.Columns[5].ToolTipText = "*Optional: serial port (COM1,COM2)";
                    dataGridView1.Columns[6].ToolTipText = "*Optional: ";
                    dataGridView1.Columns[7].ToolTipText = "*Optional: Periodic sas message to send";
                    break;
                case "FILTER ON/OFF":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Toggles filtering of the SAS idle-\r\n"
                                                         + "activity general polls(00, 1F)";
                    dataGridView1.Columns[4].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "SAS GPs ON/OFF":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Toggles SAS wake-up general polls off and on\r\n"
                                                         + "with out killing communication (80, 81)";
                    dataGridView1.Columns[4].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "SAS POLL RATE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Changes the SAS GP poll rate";
                    dataGridView1.Columns[4].ToolTipText = "Poll Rate in milliseconds";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "RUN CODE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Setup, Pass or Fail";
                    dataGridView1.Columns[2].ToolTipText = "Compiles and runs a c# code scriptlet";
                    dataGridView1.Columns[4].ToolTipText = "CSharp Scriptlet to run";
                    dataGridView1.Columns[5].ToolTipText = "*Optional: Pass/Fail criteria (example: result >= 5";
                    dataGridView1.Columns[6].ToolTipText = "*Optional: Delimiter to use for storing results";
                    dataGridView1.Columns[7].ToolTipText = "*Optional: Variable(s) to store result in.";
                    break;
                case "VARIABLE VERIFY":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Pass, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Variable Verification";
                    dataGridView1.Columns[4].ToolTipText = "Logical statement. example: Variable0<=100\r\n"
                                                         + "Supported operands: <, >, <=, >=, =, !=";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "VARIABLE EQUATION":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Manipulates Variables and stores the results";
                    dataGridView1.Columns[4].ToolTipText = "Method of manipulation (EQUATION, EQUALS, ADD, SUBTRACT, MULTIPLY, DIVIDE, FDIVIDE,\r\n"
                                                         + "RANDOM, REPLACE, SPLIT, PADLEFT, CAPITALIZE, INSERT, INDEXOF, LASTINDEXOF,\r\n"
                                                         + "STRINGTOSAS, STRINGTOHEX, HEXTODECIMAL, DECIMALTOHEX, XASCIITOSTRING, LENGTH,\r\n"
                                                         + "SUBSTRING, TIMESPAN, BASE64ENCODE, BASE64DECODE, IF, CRC32, SHA1, SHA256, MD5, and HMACSHA1).";
                    dataGridView1.Columns[8].ToolTipText = "Result of Equation";
                    switch (dataGridView1.Rows[0].Cells[4].Value.ToString())
                    {
                        case "EQUATION":
                            dataGridView1.Columns[4].ToolTipText = "Solves Mathematical and/or Logical Equations.";
                            dataGridView1.Columns[5].ToolTipText = "EQUATION; Examples:  1+2*(5-1), \"a\" + \"b\"";
                            dataGridView1.Columns[6].ToolTipText = "Delimiter to use for storing results";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store result in.";
                            break;
                        case "EXPRESSION":
                            dataGridView1.Columns[4].ToolTipText = "Mathematical/Logical/String operations and/or comparisons.";
                            dataGridView1.Columns[5].ToolTipText = "Expression (Example:  1+2*(5-1))";
                            dataGridView1.Columns[6].ToolTipText = "Result Type; Examples: System.Int32, System.Double, System.String, System.Boolean";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "ADD":
                            dataGridView1.Columns[4].ToolTipText = "Integer addition, time addition, or text concatenation.";
                            dataGridView1.Columns[5].ToolTipText = "First Argument in equation.";
                            dataGridView1.Columns[6].ToolTipText = "Second Argument in equation.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "SUBTRACT":
                            dataGridView1.Columns[4].ToolTipText = "Integer subtraction.";
                            dataGridView1.Columns[5].ToolTipText = "First Argument in equation.";
                            dataGridView1.Columns[6].ToolTipText = "Second Argument in equation.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "MULTIPLY":
                            dataGridView1.Columns[4].ToolTipText = "Integer multiplication.";
                            dataGridView1.Columns[5].ToolTipText = "First Argument in equation.";
                            dataGridView1.Columns[6].ToolTipText = "Second Argument in equation.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "DIVIDE":
                            dataGridView1.Columns[4].ToolTipText = "Integer division.";
                            dataGridView1.Columns[5].ToolTipText = "First Argument in equation.";
                            dataGridView1.Columns[6].ToolTipText = "Second Argument in equation.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "FDIVIDE":
                            dataGridView1.Columns[4].ToolTipText = "Floating Point division.";
                            dataGridView1.Columns[5].ToolTipText = "First Argument in equation.";
                            dataGridView1.Columns[6].ToolTipText = "Second Argument in equation.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "RANDOM":
                            dataGridView1.Columns[4].ToolTipText = "Integer randomization.";
                            dataGridView1.Columns[5].ToolTipText = "Minimum integer value.";
                            dataGridView1.Columns[6].ToolTipText = "Maximum integer value.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store random number\r\n"
                                                                 + "between min and max";
                            break;
                        case "REMOVE":
                            dataGridView1.Columns[4].ToolTipText = "Deletes all the characters at the specified Index.";
                            dataGridView1.Columns[5].ToolTipText = "Orignal text.";
                            dataGridView1.Columns[6].ToolTipText = "*Index of character to remove OR\r\n"
                                                                 + "**Index,Length of character(s) to remove.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "REPLACE":
                            dataGridView1.Columns[4].ToolTipText = "Text Replacement.";
                            dataGridView1.Columns[5].ToolTipText = "Orignal text.";
                            dataGridView1.Columns[6].ToolTipText = "text to replace,replacement text";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "SPLIT":
                            dataGridView1.Columns[4].ToolTipText = "Splits text into multiple Variables.";
                            dataGridView1.Columns[5].ToolTipText = "Orignal text.";
                            dataGridView1.Columns[6].ToolTipText = "Delimiter\r\n"
                                                                 + "Keywords: 'LineEnd' or 'Tab'.";
                            dataGridView1.Columns[7].ToolTipText = "StartingVariable to store results in.";
                            break;
                        case "INDEXOF":
                            dataGridView1.Columns[4].ToolTipText = "Returns the first occurrence of a letter in a string";
                            dataGridView1.Columns[5].ToolTipText = "Search String";
                            dataGridView1.Columns[6].ToolTipText = "Letter to find the index of";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "LASTINDEXOF":
                            dataGridView1.Columns[4].ToolTipText = "Returns the last occurrence of a letter in a string";
                            dataGridView1.Columns[5].ToolTipText = "Search String";
                            dataGridView1.Columns[6].ToolTipText = "Letter to find the index of";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "STRINGTOSAS":
                            dataGridView1.Columns[4].ToolTipText = "Converts input to a SAS byte format with spaces.";
                            dataGridView1.Columns[5].ToolTipText = "Orignal text.";
                            dataGridView1.Columns[6].ToolTipText = "Number of SAS bytes.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "STRINGTOHEX":
                            dataGridView1.Columns[4].ToolTipText = "Converts input string to ASCII Hex values.";
                            dataGridView1.Columns[5].ToolTipText = "Orignal text.";
                            dataGridView1.Columns[6].ToolTipText = "Delimiter/Spacer";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "PADLEFT":
                            dataGridView1.Columns[4].ToolTipText = "PADS the input with the specified character on the left.";
                            dataGridView1.Columns[5].ToolTipText = "Orignal text.";
                            dataGridView1.Columns[6].ToolTipText = "\"Length\",\"Character\"";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "PADRIGHT":
                            dataGridView1.Columns[4].ToolTipText = "PADS the input with the specified character on the right.";
                            dataGridView1.Columns[5].ToolTipText = "Orignal text.";
                            dataGridView1.Columns[6].ToolTipText = "\"Length\",\"Character\"";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "CAPITALIZE":
                            dataGridView1.Columns[4].ToolTipText = "Capitalizes the first character of the word(s).";
                            dataGridView1.Columns[5].ToolTipText = "Orignal text.";
                            dataGridView1.Columns[6].ToolTipText = "Delimiter/Spacer";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store result in.";
                            break;
                        case "INSERT":
                            dataGridView1.Columns[4].ToolTipText = "Inserts specified string to the specified index.";
                            dataGridView1.Columns[5].ToolTipText = "Orignal text.";
                            dataGridView1.Columns[6].ToolTipText = "\"StartIndex\",\"String Value\"";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "HEXTODECIMAL":
                            dataGridView1.Columns[4].ToolTipText = "Converts hex input(s) to decimal.";
                            dataGridView1.Columns[5].ToolTipText = "Hex value. ex: FFFF";
                            dataGridView1.Columns[6].ToolTipText = "Not Used, n/a";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store result in.";
                            break;
                        case "DECIMALTOHEX":
                            dataGridView1.Columns[4].ToolTipText = "Converts decimal input(s) to hex.";
                            dataGridView1.Columns[5].ToolTipText = "dec value(s)";
                            dataGridView1.Columns[6].ToolTipText = "Not Used, n/a";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store result in.";
                            break;
                        case "XASCIITOSTRING":
                            dataGridView1.Columns[4].ToolTipText = "Converts hex coded ASCII input(s) to a character or string.";
                            dataGridView1.Columns[5].ToolTipText = "ASCII value(s). ex: 30";
                            dataGridView1.Columns[6].ToolTipText = "Delimiter - for multiple values";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store result in. ex: 30->0";
                            break;
                        case "SUBSTRING":
                            dataGridView1.Columns[4].ToolTipText = "Gets subtext from a string.";
                            dataGridView1.Columns[5].ToolTipText = "Orignal text.";
                            dataGridView1.Columns[6].ToolTipText = "offset*,length\r\n"
                                                                 + "*,length - optional overload.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "GETINNERTEXT":
                            dataGridView1.Columns[4].ToolTipText = "Gets the inner text from the specifed outer text.";
                            dataGridView1.Columns[5].ToolTipText = "Orignal text.";
                            dataGridView1.Columns[6].ToolTipText = "preText,postText - keywords: LineEnd";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "LENGTH":
                            dataGridView1.Columns[4].ToolTipText = "Gets the length of a string.";
                            dataGridView1.Columns[5].ToolTipText = "String Input.";
                            dataGridView1.Columns[6].ToolTipText = "Not Used, n/a";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in. ex: abc->3";
                            break;
                        case "TIMESPAN":
                            dataGridView1.Columns[4].ToolTipText = "Returns the time span in seconds between Time1 and Time2.";
                            dataGridView1.Columns[5].ToolTipText = "Time1.";
                            dataGridView1.Columns[6].ToolTipText = "Time2.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "IF":
                            dataGridView1.Columns[4].ToolTipText = "Logical based results - similar to excel IF.";
                            dataGridView1.Columns[5].ToolTipText = "Logical statement (ie: Variable1<Variable2)\r\n"
                                                                 + "supported operands:  <, >, =";
                            dataGridView1.Columns[6].ToolTipText = "true result,false result";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "ISNULL":
                            dataGridView1.Columns[4].ToolTipText = "Initializes a variable if it's null.";
                            dataGridView1.Columns[5].ToolTipText = "Variable to check if exists(isnull)";
                            dataGridView1.Columns[6].ToolTipText = "Value to set the variable to if is null";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store the value in.";
                            break;
                        case "EQUALS":
                            dataGridView1.Columns[4].ToolTipText = "Sets the value of a Variable.";
                            dataGridView1.Columns[5].ToolTipText = "Value(s) to be stored.";
                            dataGridView1.Columns[6].ToolTipText = "Optional: Delimiter for multivariable storage";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to be stored in.";
                            break;
                        case "CLEAR":
                            dataGridView1.Columns[4].ToolTipText = "Deletes the specified Variable(s)";
                            dataGridView1.Columns[5].ToolTipText = "Variable Name(s) to be deleted.\r\n"
                                                                 + "- can use (*) as a wild card.";
                            dataGridView1.Columns[6].ToolTipText = "Optional: Delimiter for multivariable deletion.";
                            dataGridView1.Columns[7].ToolTipText = "N/A";
                            break;
                        case "SIGN&ENCODE":
                            dataGridView1.Columns[4].ToolTipText = "Signs and Base64Encodes the xml input string.";
                            dataGridView1.Columns[5].ToolTipText = "XML Input";
                            dataGridView1.Columns[6].ToolTipText = "n/a";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "BASE64ENCODE":
                            dataGridView1.Columns[4].ToolTipText = "Converts input(s) to a Base64Encoded string.";
                            dataGridView1.Columns[5].ToolTipText = "String Input";
                            dataGridView1.Columns[6].ToolTipText = "Integer Input(s)";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "BASE64DECODE":
                            dataGridView1.Columns[4].ToolTipText = "Converts base64encoded input to string/integer(s).";
                            dataGridView1.Columns[5].ToolTipText = "Base64Encoded input - to be converted to string";
                            dataGridView1.Columns[6].ToolTipText = "Base64Encoded input - to be converted to decimal";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store result(s) in.";
                            break;
                        case "CRC32":
                            dataGridView1.Columns[4].ToolTipText = "Returns the CRC32 hash of the specified file.";
                            dataGridView1.Columns[5].ToolTipText = "File Name(full path)";
                            dataGridView1.Columns[6].ToolTipText = "startOffet,endOffset,seed";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "HMACSHA1":
                            dataGridView1.Columns[4].ToolTipText = "Returns the HMAC-SHA1 hash of the specified file.";
                            dataGridView1.Columns[5].ToolTipText = "File Name(full path)";
                            dataGridView1.Columns[6].ToolTipText = "HMAC hexadecimal key(1-20 bytes long)";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "SHA1":
                            dataGridView1.Columns[4].ToolTipText = "Returns the SHA1 hash of the specified file.";
                            dataGridView1.Columns[5].ToolTipText = "File Name(full path)";
                            dataGridView1.Columns[6].ToolTipText = "Start Offset,End Offset(-1 for end of file).";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "SHA256":
                            dataGridView1.Columns[4].ToolTipText = "Returns the SHA256 hash of the specified file.";
                            dataGridView1.Columns[5].ToolTipText = "File Name(full path)";
                            dataGridView1.Columns[6].ToolTipText = "Start Offset,End Offset(-1 for end of file),salt.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                        case "MD5":
                            dataGridView1.Columns[4].ToolTipText = "Returns the MD5 hash of the specified file or text.";
                            dataGridView1.Columns[5].ToolTipText = "File Name(full path) -or- Text";
                            dataGridView1.Columns[6].ToolTipText = "Start Offset,End Offset(-1 for end of file).\r\n"
                                                                 + "-Not Used for Text hashing.";
                            dataGridView1.Columns[7].ToolTipText = "Variable to store result in.";
                            break;
                    }
                    break;
                case "ZIP":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Performs ZIP functions similar to winzip.";
                    dataGridView1.Columns[4].ToolTipText = "ZIP Function (Archive, Details, Extract, ExtractAll).";
                    dataGridView1.Columns[8].ToolTipText = "Unhandled Exception Details.";
                    switch (dataGridView1.Rows[0].Cells[4].Value.ToString())
                    {
                        case "Archive":
                            dataGridView1.Columns[4].ToolTipText = "Adds files to a zip file(archive)";
                            dataGridView1.Columns[5].ToolTipText = "File(s) to be archived";
                            dataGridView1.Columns[6].ToolTipText = "*Optional: Path in archive";
                            dataGridView1.Columns[7].ToolTipText = "Archive file name (*.zip)";
                            break;
                        case "Details":
                            dataGridView1.Columns[4].ToolTipText = "Get file details of the specified zip file";
                            dataGridView1.Columns[5].ToolTipText = "ZIP file - Source";
                            dataGridView1.Columns[6].ToolTipText = "*Optional: Entry/FileName filter(example: .package)";
                            dataGridView1.Columns[7].ToolTipText = "Variable to Store details in.";
                            break;
                        case "Extract":
                            dataGridView1.Columns[4].ToolTipText = "Extract Specified file names to location";
                            dataGridView1.Columns[5].ToolTipText = ".zip file name including location";
                            dataGridView1.Columns[6].ToolTipText = "file name to extract - extracts all files containing this text";
                            dataGridView1.Columns[7].ToolTipText = "Destination of file(s).";
                            break;
                        case "ExtractAll":
                            dataGridView1.Columns[4].ToolTipText = "Extract all files to location";
                            dataGridView1.Columns[5].ToolTipText = ".zip file name including location";
                            dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                            dataGridView1.Columns[7].ToolTipText = "Destination of file(s).";
                            break;
                    }
                    break;

                case "DIRECTORY":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Performs Directory class commands.";
                    dataGridView1.Columns[4].ToolTipText = "Directory Functions (Delete, GetDirectories, GetFiles).";
                    dataGridView1.Columns[8].ToolTipText = "Unhandled Exception Details.";
                    switch (dataGridView1.Rows[0].Cells[4].Value.ToString())
                    {
                        case "Browse":
                            dataGridView1.Columns[4].ToolTipText = "Brings up a browser window to select file(s)";
                            dataGridView1.Columns[5].ToolTipText = "Title of the Browser Window";
                            dataGridView1.Columns[6].ToolTipText = "File Filter";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store file name(s) in";
                            break;
                        case "Create":
                            dataGridView1.Columns[4].ToolTipText = "Creates the specified directory";
                            dataGridView1.Columns[5].ToolTipText = "Directory Name";
                            dataGridView1.Columns[6].ToolTipText = "n/a";
                            dataGridView1.Columns[7].ToolTipText = "n/a";
                            break;
                        case "Delete":
                            dataGridView1.Columns[4].ToolTipText = "Delete Specified Directory and sub folders";
                            dataGridView1.Columns[5].ToolTipText = "Directory Name";
                            dataGridView1.Columns[6].ToolTipText = "n/a";
                            dataGridView1.Columns[7].ToolTipText = "n/a";
                            break;
                        case "GetDirectories":
                            dataGridView1.Columns[4].ToolTipText = "Get Immediate Subfolder Names";
                            dataGridView1.Columns[5].ToolTipText = "Root Directory/Path";
                            dataGridView1.Columns[6].ToolTipText = "*Optional Search Options - <filter> or <filter,TopDirectoryOnly>";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store results";
                            break;
                        case "GetFiles":
                            dataGridView1.Columns[4].ToolTipText = "Get All Files Names";
                            dataGridView1.Columns[5].ToolTipText = "Root Directory/Path";
                            dataGridView1.Columns[6].ToolTipText = "*Optional Search Options - <filter> or <filter,TopDirectoryOnly>";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store results";
                            break;
                        case "GetParent":
                            dataGridView1.Columns[4].ToolTipText = "Retrieves the Parent Directory of the specified path";
                            dataGridView1.Columns[5].ToolTipText = "Directory Path";
                            dataGridView1.Columns[6].ToolTipText = "n/a";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store results";
                            break;
                    }
                    break;
                case "SCREEN CAPTURE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Gets the current screen shot of the egm";
                    dataGridView1.Columns[4].ToolTipText = "The file name of the current screen shot.";
                    dataGridView1.Columns[5].ToolTipText = "Optional: Screen Image (RAW,MAIN,TOP,FRONT,BACK) - Default is MAIN";
                    dataGridView1.Columns[6].ToolTipText = "Optional: Rectangle Cropped Image <x, y, width, height>";
                    dataGridView1.Columns[7].ToolTipText = "Optional: Egm's IP address (Default is EtherPAD selection).";
                    break;
                case "CROP IMAGE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Used to crop an image from a file(.tif or .bmp)";
                    dataGridView1.Columns[4].ToolTipText = "The file name of the source file.";
                    dataGridView1.Columns[5].ToolTipText = "Rectangle for Cropping the Image <x,y,width,height>";
                    dataGridView1.Columns[6].ToolTipText = "The file name of the output/result file.";
                    dataGridView1.Columns[7].ToolTipText = "N/A - not used";
                    break;
                case "FILE INFO":
                    dataGridView1.Columns[0].ToolTipText = "Available Results: Setup, Fail";
                    dataGridView1.Columns[2].ToolTipText = "Performs FileInfo class commands.";
                    dataGridView1.Columns[4].ToolTipText = "Supported FileInfo Functions (Name, Length, DirectoryName"
                                                         + "Extension, CreationTime, LastWriteTime, Delete).";
                    dataGridView1.Columns[8].ToolTipText = "Unhandled Exception Details.";
                    switch (dataGridView1.Rows[0].Cells[4].Value.ToString())
                    {
                        case "CreationTime":
                            dataGridView1.Columns[4].ToolTipText = "Get's the time the file was created";
                            dataGridView1.Columns[5].ToolTipText = "Full File Name";
                            dataGridView1.Columns[6].ToolTipText = "n/a";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store results";
                            break;
                        case "Delete":
                            dataGridView1.Columns[4].ToolTipText = "Deletes the Specified File";
                            dataGridView1.Columns[5].ToolTipText = "Full File Name";
                            dataGridView1.Columns[6].ToolTipText = "n/a";
                            dataGridView1.Columns[7].ToolTipText = "n/a";
                            break;
                        case "Dimensions":
                            dataGridView1.Columns[4].ToolTipText = "Gets the resolution of the image file.(example: 1920x1080)";
                            dataGridView1.Columns[5].ToolTipText = "Image File Name(example: c:\\temp\\image.tif)";
                            dataGridView1.Columns[6].ToolTipText = "*Optional: Delimiter for variable storage (\"x\" will split the x/y pixels)";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store results";
                            break;
                        case "DirectoryName":
                            dataGridView1.Columns[4].ToolTipText = "Get the Parent folder's Name.";
                            dataGridView1.Columns[5].ToolTipText = "Full File Name";
                            dataGridView1.Columns[6].ToolTipText = "n/a";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store results";
                            break;
                        case "Extension":
                            dataGridView1.Columns[4].ToolTipText = "Get's the extension of the file.";
                            dataGridView1.Columns[5].ToolTipText = "Full File Name";
                            dataGridView1.Columns[6].ToolTipText = "n/a";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store results";
                            break;
                        case "LastWriteTime":
                            dataGridView1.Columns[4].ToolTipText = "Get's the time the file was last written to.";
                            dataGridView1.Columns[5].ToolTipText = "Full File Name";
                            dataGridView1.Columns[6].ToolTipText = "n/a";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store results";
                            break;
                        case "Length":
                            dataGridView1.Columns[4].ToolTipText = "Get's the length of the file.";
                            dataGridView1.Columns[5].ToolTipText = "Full File Name";
                            dataGridView1.Columns[6].ToolTipText = "n/a";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store results";
                            break;
                        case "Name":
                            dataGridView1.Columns[4].ToolTipText = "Get's files short name.";
                            dataGridView1.Columns[5].ToolTipText = "Full File Name";
                            dataGridView1.Columns[6].ToolTipText = "n/a";
                            dataGridView1.Columns[7].ToolTipText = "Variable(s) to store results";
                            break;
                    }
                    break;
                case "FILE APPEND":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail.";
                    dataGridView1.Columns[2].ToolTipText = "Appends text to an existent or new file.";
                    dataGridView1.Columns[4].ToolTipText = "Destination File Name to write to including full path";
                    dataGridView1.Columns[5].ToolTipText = "Text to append to the file";
                    dataGridView1.Columns[6].ToolTipText = "n/a";
                    dataGridView1.Columns[7].ToolTipText = "n/a";
                    dataGridView1.Columns[8].ToolTipText = "If successful, shows what text was appended to what file.";
                    break;
                case "FILE MOVE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail.";
                    dataGridView1.Columns[2].ToolTipText = "Moves the specified file to the destination.\r\n"
                                                         + "Can also be used to rename a file, if the parent directory's match.";
                    dataGridView1.Columns[4].ToolTipText = "Source File Name including full path";
                    dataGridView1.Columns[5].ToolTipText = "Destination File Name including full path";
                    dataGridView1.Columns[6].ToolTipText = "n/a";
                    dataGridView1.Columns[7].ToolTipText = "n/a";
                    dataGridView1.Columns[8].ToolTipText = "Shows whether source was successfully moved to destination";
                    break;
                case "FILE COPY":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail.";
                    dataGridView1.Columns[2].ToolTipText = "Copies a file from one location to another.\r\n"
                                                         + "Can also be used to combine files into one - similar to copy/b in command line.";
                    dataGridView1.Columns[4].ToolTipText = "Source File - or File1+File2+File3";
                    dataGridView1.Columns[5].ToolTipText = "Destination File";
                    dataGridView1.Columns[6].ToolTipText = "*optional: Overwrite";
                    dataGridView1.Columns[7].ToolTipText = "n/a";
                    dataGridView1.Columns[8].ToolTipText = "File that was copied.";
                    break;
                case "FILE STORE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail.";
                    dataGridView1.Columns[2].ToolTipText = "Stores input from a text file.";
                    dataGridView1.Columns[4].ToolTipText = "File name including location.";
                    dataGridView1.Columns[5].ToolTipText = "*Optional: Leading Text,Trailing Text";
                    dataGridView1.Columns[6].ToolTipText = "Delimiter <optional> default: ','\r\n"
                                                         + "Keyword: 'LineEnd' - LineEnding/new line delimiter";
                    dataGridView1.Columns[7].ToolTipText = "Variable(s) to store result";
                    dataGridView1.Columns[8].ToolTipText = "Stored value(s)";
                    break;
                case "FTP DETAILS":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail.";
                    dataGridView1.Columns[2].ToolTipText = "Gets the directly list from the specified ftp directory.";
                    dataGridView1.Columns[4].ToolTipText = "URI of the ftp directory (format >> ftp://user:pass@ipAddress/subdirectory/)";
                    dataGridView1.Columns[5].ToolTipText = "Optional: Filter";
                    dataGridView1.Columns[6].ToolTipText = "n/a";
                    dataGridView1.Columns[7].ToolTipText = "Variable Array to store the list of files/folders.";
                    dataGridView1.Columns[8].ToolTipText = "Variable result";
                    break;
                case "FTP DELETE":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail.";
                    dataGridView1.Columns[2].ToolTipText = "Deletes a file from an ftp server.";
                    dataGridView1.Columns[4].ToolTipText = "URI of the file to be deleted.";
                    dataGridView1.Columns[5].ToolTipText = "n/a";
                    dataGridView1.Columns[6].ToolTipText = "n/a";
                    dataGridView1.Columns[7].ToolTipText = "n/a";
                    dataGridView1.Columns[8].ToolTipText = "FTP Response";
                    break;
                case "FTP DOWNLOAD":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail.";
                    dataGridView1.Columns[2].ToolTipText = "Downloads a file from an ftp server.";
                    dataGridView1.Columns[4].ToolTipText = "FTP URI";
                    dataGridView1.Columns[5].ToolTipText = "FileName result(folder\fileName).";
                    dataGridView1.Columns[6].ToolTipText = "n/a";
                    dataGridView1.Columns[7].ToolTipText = "n/a";
                    dataGridView1.Columns[8].ToolTipText = "FTP Response";
                    break;
                case "FTP UPLOAD":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup, Fail.";
                    dataGridView1.Columns[2].ToolTipText = "Uploads a file to an ftp server.";
                    dataGridView1.Columns[4].ToolTipText = "Filename to be uploaded";
                    dataGridView1.Columns[5].ToolTipText = "URI of the ftp server";
                    dataGridView1.Columns[6].ToolTipText = "n/a";
                    dataGridView1.Columns[7].ToolTipText = "n/a";
                    dataGridView1.Columns[8].ToolTipText = "FTP Response";
                    break;
                case "COPY SHEET":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Copy's the current test script sheet to the result file.";
                    dataGridView1.Columns[4].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[5].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "IMPORT SHEET":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Calls/Opens a new test script to run.";
                    dataGridView1.Columns[4].ToolTipText = "Filename (including location) of test script.";
                    dataGridView1.Columns[5].ToolTipText = "Trial Number to start at (1, if empty).";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "SELECT SHEET":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Imports test trials from the specified sheet in the current test script.";
                    dataGridView1.Columns[4].ToolTipText = "Test Sheet Name or Index(1 based) to select.";
                    dataGridView1.Columns[5].ToolTipText = "Trial Number(0 based) to start at on the specified sheet.";
                    dataGridView1.Columns[6].ToolTipText = "Optional:  Test Script Name - intended for clearing the results.";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "TIME INTERVAL":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Updates the duration between trials (Test Speed).";
                    dataGridView1.Columns[4].ToolTipText = "New trial interval in milli-seconds.";
                    dataGridView1.Columns[5].ToolTipText = "*optional: keyword TIMER2 - changes the\r\n" +
                                                           "progressive/playerContext broadcast interval.";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;
                case "GOTO":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Goes to Trial containing the specified text.";
                    dataGridView1.Columns[4].ToolTipText = "Specified Trial to go to.";
                    dataGridView1.Columns[5].ToolTipText = "Result Text to populate in skipped trials.\r\n"
                                                         + "Keywords:  <EMPTY> - doesn't update results, <CLEAR> - clears results.";
                    dataGridView1.Columns[6].ToolTipText = "Alternate Goto Destination";
                    dataGridView1.Columns[7].ToolTipText = "Alternate Result Text";
                    break;
                case "LOOP":
                    dataGridView1.Columns[0].ToolTipText = "Available Results:  Setup";
                    dataGridView1.Columns[2].ToolTipText = "Goes back to a previous trial so many times,\r\n"
                                                         + "or can be used as a wait if go back is not specified.";
                    dataGridView1.Columns[4].ToolTipText = "Number of times to LOOP back - 1.";
                    dataGridView1.Columns[5].ToolTipText = "Number of trials to go back.";
                    dataGridView1.Columns[6].ToolTipText = "not used - n/a";
                    dataGridView1.Columns[7].ToolTipText = "not used - n/a";
                    break;

                // if case is not found
                default:
                    dataGridView1.Columns[2].ToolTipText = "Not a valid test type";
                    break;
            }
        }

        private void skipButton_Click(object sender, EventArgs e)
        {
            MyParentForm.listView1.SelectedItems[0].SubItems[0].Text = "SKIP";
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            string[] values = new string[12];
            
            if (MessageBox.Show("Do you wish to update the Trial?\r\nWARNING:  This will NOT update the original test script file.", "Confirm Test Trial Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string index = (MyParentForm.listView1.SelectedItems[0].Index + 2).ToString();
                string cell1 = "A" + index;
                string cell2 = "L" + index;
                //Excel.Worksheet sheet = (Excel.Worksheet)MyParentForm.myExcelApp.Workbooks.get_Item(MyParentForm.temporaryFileName).Sheets.get_Item(MyParentForm.workSheetNumber);
                Excel.Range rng = MyParentForm.myWorksheet.get_Range(cell1, cell2);
                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    if (dataGridView1[i, 0].Value == null)
                    {
                        MyParentForm.listView1.SelectedItems[0].SubItems[i].Text = "";
                        values[i] = "";
                    }
                    else
                    {
                        MyParentForm.listView1.SelectedItems[0].SubItems[i].Text = dataGridView1[i, 0].Value.ToString();
                        values[i] = dataGridView1[i, 0].Value.ToString();
                    }
                    rng.Cells[1, i + 1] = values[i];
                }
                
            }
           
        }

        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dataGridView1.SelectedCells.Count > 0)
            {
                dataGridView1.SelectedCells[0].Value = "";
            }
        }
    }
}