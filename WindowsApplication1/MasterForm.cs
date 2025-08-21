using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Timers;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Xml;
using System.Net;
using System.Diagnostics;
using MicroSoftWord;
using System.Media;
using System.Net.Mail;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;
using Ionic.Zip;
using WindowsApplication1.rnomxintf1_p;
using IGT.PA.Framework.EgmClients;
using IGT.PA.aCloudAnalyticsApi;
using IGT.PA.Framework.EgmClients.Avp;
using IGT.PA.Framework.EgmClients.Bronx;
using IGT.PA.Framework.EgmClients.Interfaces;
using IGT.PA.Framework.EgmClients.Interfaces.Enumerations;
//using IGT.PA.Framework.EgmClients.Bronx.Proxy;
using IGT.PA.Framework.Log;
using IGT.SQES.CodeDominator;
using UTPAPI;
using UTPAPI.Exceptions;

namespace WindowsApplication1
{
    public enum operation { add, remove };

    public partial class MasterForm : Form
    {
        #region Version History
        /* Version in about message
         * Test Author:  Tony Folen
         * Version notes:  
         * 1.01 Added About menu Item to show the current program's version
         * 1.02 Added "G2S SEND RAW" Test Type
         * 1.03 expanded G2S STORE1 to allow multi-line substring indexes and Variable usage in scan messages
         * 1.04 Added support for bonus extensions, set sas address command, and ability to edit g2s messages before sending them
         * 1.05 Added warning Sound check box, TopMostMessageBox for warning messages, optimized pad/sas memory usage
         * 1.06 Removed Clear Test List Button when opened previous tests are cleared, ensure prompts are TopMost, added DateTimeNow keyword for G2S SEND
         * 1.07 Added ability to concatenate strings in the ADD Variable Equation test type, added progress bar, added multi-node verification to VERIFY G2S EVENTS, allow multi-line expected G2S messages
         * 1.08 Keep test results hidden, auto-resize prompts up to a max of 500, Add Result Notes, update excelReport while test running
         * 1.09 Fixed for Frank's computer could not create workbook close event
         * 1.10 Added focus to user input text box for Form1, activate autoTest sheet, reduce pad thread CPU usage, added address/CRC to sas Tx data  
         * 1.11 Added pad command box, changed to saveResults to saveCopyAs method, this prevents renaming of results file
         * 1.12 Added find form so it can be used with muliple listviews, uncommented EnableVisualStyles(old bug), added additional find features
         * 1.13 Added view test form
         * 1.14 Updated debug to include all G2S texts not found., fixed G2S STORE1 logic when to remove last comma
         * 1.15 Added time addition, added multicast support
         * 1.16 Fixed removeWhitespace issue, fixed sas on/off crash, added passed,failed cnts to results, updated excel file when updating script 
         * 1.17 use section sign for removewhitespace delimiter, added split variable equation, 
         * 1.18 added substring equation, updated SAS PARSE to be able to test previous messages
         * 1.19 added Variable Verification test type
         * 1.20 added ability to turn g2sAcks Off, enable start button after padconnectbuttonclick, added ability send g2sAcks
         * 1.21 added keyword for G2S SEND RAW, so that commandId and sessionId can be auto populated, updated find feature to search up or down, fixed commitBonusAck response to get the correct devideId
         * 1.22 fixed G2S STORE1 - added ability to search subtext, enabled xlsx for file open filter, added re-send and edit and re-send, fixed storeVariables with intended commas
         * 1.23 added meters option for G2S Response Control, added ability to skip trials on a PASSED test case
         * 1.24 beefed up G2S SEND exception handling, fixed MSX007 issue, added PassOnFailure support, added ability to open multiple instances for TSR
         * 1.25 added suggested file names, added data binding for audible warning, fixed testviewform crash when updating excel cell that's too long
         * 1.26 added email notification support, added test duration, added GOTO test type.
         * 1.27 added support for playerContext igtPC:gameExit response, less restrictions on prompts
         * 1.28 updated title page, added support for settings verification
         * 1.29 added G2S_progressive Support: responses and events; fixed invalid server port crash
         * 1.30 added file store, Time span and base64encode variable equations, STRINGTOSAS variable equation, multi-pad commport 
         * 1.31 added full playercontext support and G2S progressive broadcasts, fixed tcp port for invalid integers
         * 1.32 added base64decode variable equation and playerContext broadcasts
         * 1.33 added optional delimiter input for pad send, Replace PadCommport with dynamic multi-port, added Title name inputs for prompt store/verify
         * 1.34 added ftp support to file store test case, added ability to update variables in the variables window, added ability to zip results files
         * 1.35 added SAS loop/echo/keep alive support, added address input for sas send
         * 1.36 updated SAS to allow more time to read 50+ bytes, added unhandled exception event handling, added player context events
         * 1.37 re-enabled beforeWorkBookClose event handler, added sas redeem voucher auto reply, added sasaddress for replaceVars, added zip file extraction support
         * 1.38 fixed issue with recieving large g2s messages, fixed issue with opening large messages, re-enabled XML+SOAP radioButton
         * 1.39 add import test script & copy test script test types, added TSRSTARTUPPATH key word. 
         * 1.40 added backup\restore variables support, added hextodecimal equation
         * 1.41 added Ascii to string conversion, added specified byte(s) storage for sas store, fixed unhandled exception of IF equation
         * 1.42 adding command line support, added find feature to displaymessageForm, addded Browse option for File Store
         * 1.43 changed sas debug1 log per derrick's request, updated verify settings to change the checkbox controls, added PADLEFT to variable equations
         * 1.44 added GetFiles and GetDirectories to Directory test type, added insert variable equation
         * 1.45 re did dynamicVariable to be completely dynamic in naming, updated zip results to remove the archive folders, added Variable array support, fixed multicommand commandId's G2S Raw messaging
         * 1.46 added DecimalToHex equation, updated pad store to allow multi line storage and by originating command
         * 1.47 added splitcontainer so the testlistview can be re-sized, added FDIVIDE equation, fixed sas realTimeCommand filtering for multiple addresses
         * 1.48 added delete egms support, added serial text box clean up, added Remove Equation, added notify help, fixed variable storage for multiple arrays
         * 1.49 added negative offset support for insert, remove, and substring equations; added starting offset for SAS PARSE and testmessage.TRIM()
         * 1.50 added stringtohex equation, added select sheet support, n/a'd skipped loop trials
         * 1.51 added ability to uncompress .iso files, added process start support for running console apps
         * 1.52 added ftp upload/ftp delete test types to allow copying to and deleting files from ftp servers.
         * 1.53 added drag and drop support to test list view, moved sendg2sack flags to host.cs, added getInnerText for pad store
         * 1.54 added fixes to namespace and date time for NGX, added scrolltocarrot for finding text
         * 1.55 added insert and delete row right click options, added user sheet selection control, added overwriteQuietly for zip extractions, added floating point support in logicalExpressions
         * 1.56 added licensing and dateTime/commandId control in g2s send trials, updated for variable support g2s doesn't contain method(input 3), added sas realtime event responses
         * 1.57 added support for multi-tsr instances, pad on/off, multi host support
         * 1.58 updated G2S protocol to work with non-g2s: prefixes, updated to sort g2s attributes alphabeticaly, added length variable equation
         * 1.59 added etherPad support, updated for new playerContext namespace, added STOP HERE feature, fixed attribute re-ordering to only effect received messages
         * 1.60 changed default g2s port to match egm's :21777, fixed null httplistener exception, updated communications responses to use response details
         * 1.61 optimized excel background updating and testlist updating, added licensing automation support, added set g2s port, and delete events below
         * 1.62 fixed memory leak for extended TSR runs, added support for multiple connected egm g2s testing, updated re-send eliminate timeToLive expired/dateTime nuisance
         * 1.63 added g2s event store test type, added alternate GOTO location, added no_gzip acknowledgement for each g2s comms cycle
         * 1.64 added md5 sha1 file hash support, added md5 ascii hash support, added pad right support, added variable cleanup support
         * 1.65 changed the sheet control to a combobox, re-prioritized logic expression to do =/!= comparisons before </>, updated g2s cleanup based of mem usage. 
         * 1.66 added: file info commands, file copy support with file merging capability, ftp download support, fixed excel exception when "=" is the first character
         * 1.67 updated random equation to be able to go beyond 2^31, updated logic expression to get comparison before substituting variables, added sas poll rate control
         * 1.68 added import g2s log support, added verify g2s message, added g2s response editing, added gameOutcome events.
         * 1.69 added G2S Message and Event Markers, added Expression Parsing support, fixed voucher.validationData response to dynamically generate the validationItems based on the numIds.
         * 1.70 added periodic message support, added dynamic response support for player and handpay, added g2s exception logging, upated variable equation.replace to be able to replace (,) with something else.
         * 1.71 added player context and player to verify settings, updated importLog to support multicast messages, added ftp details test type
         * 1.72 added ability to get attribute values in verify g2s message, fixed IF equation to separate true/false results before substituting for variables, fixed sas verify stopOnfFailure logic
         * 1.73 added pad port text box for full tcp/api support
         * 1.74 converted to vs2010, added sas marker support to sas verify/parse test types, added support to generate random floating point values
         * 1.75 added system validation support, added test script file validation(only allow excel file), prevent user from opening non excel test script files
         * 1.76 updated IGT licensing certificates to jun/2012-jun/2013, updated prompt verify to log variable data in debug column, fixed pad store crash with originating command.
         * 1.77 added marker support pad verify, updated the optionChangeStatusAck to include the correct class, removed getResults from email notification.
         * 1.78 added hmac-sha1 support, added matrix mql support, added LineEnd tag to GETINNERTEXT, set the contentType for g2sAcks, updated ui for pad.
         * 1.79 updated commandAck to use the current deviceId instead of selectedClassId, updated setCommsState/getDescriptor to use timeToLive of 0 to avoid timeToLive expirations on initial connection
         * 1.80 added indexOf and lastIndexOf variable equations, updated sha1/md5 equations to close the stream, put in excel compatibility check.
         * 1.81 updated sha1/md5 calculation to allow other threads to execute, updated to work with the new namespaces in B00, added file.appendText support
         * 1.82 added captilize variable equation, updated to new license files, added variable replacement to g2s message contains input1
         * 1.83 added g2sHardware support, added PROMPT SELECT test type, added file filter input to ftp details
         * 1.84 added screen capture capability, added wild card support to PAD VERIFY test type, added ability to update the pad settings, added mathematical equation support.
         * 1.85 added ability to run c# code snippets, added teseract in order to be able to do ocr of the egm screen, added clear logs and save results support, removed duplicate g2s egmids when ip changes
         * 1.86 added ability to crop screen shots with an image rectangle, fixed removing egm from g2s list, updated directory.getFiles to be able to return no files.
         * 1.87 added ability to select sheet by their name and added global TSR variable for the previous sheet/trial, added sas startup auto-reply
         * 1.88 added CROP IMAGE test type, fixed issue with g2s acks on/off not working when there is leading white space, added File.Move support, added support to allow searching subfolders or top only in getfiles/getdirectories
         * 1.89 added exception handling to IsValidCRC(string stringData) method, fixed delay with opening a test trial, added prompt image test type, added CLEAR keyword to Goto
         * 1.90 updated pad on/off to be able to specify the pad state and ipaddress.
         * 1.91 modified code snippet test type name to RUN CODE, updated save results to add a time stamp if the result file already exists
         * 1.92 added internal variable for pad ip address and sas port, added webexception catch to g2s send, updated verify settings to handle echo enabled and tsr variables
         * 1.93 fixed a file open dialog exception that was occurring when the preview pane is enabled, updated tool tip help for file info.dimensions
         * 1.94 added zip.archive and zip.details test types, added optionConfig response edit support, added excel save as test type, added user setting preservation upon upgrades
         * 1.95 fixed an issue with opening template files (.xlsm), modified to saving the result file workbook instead of just the first sheet.
         * 1.96 updated the tool tips for LOGIN and MATRIX MQL, fixed an issue with g2s communications recovery if ip address changes upon reboot, fixed a crash that can happen if the sas store is used before any sas messages are received
         * 1.97 update to allow user to open an excel file while tsr is running, updated default settings to more commonly used ones
         * 1.98 added autosave feature when autorun is true, added AUDIBLE_WARNINGS control to verify settings test type, updated g2s store to handle invalid values for input4 more gracefully
         * 1.99 updated egm api files from nuget package, updated title test type to updated variables correctly if the user enters a comma, added TestScriptSheetNames internal variable, added ability to archive directories
         * 2.00 modified test halted prompt to show up on the master form, made file append pass in the case there is no text to write, added is null variable equation
         * 2.01 merged cynthia's changes for the view variables form, added a try catch to sas on/off test type to prevent tsr crash when commport is already used, added event server logging file
         * 2.02 updated the test view from to be able update trials on any sheet in the test script, fixed a crash that could happen if an invalid sas address is set, fixed an issue if a selected or next trial exceed the number of items in the listview
         * 2.03 updated code dom to .net4.0, added progress to pad send command, added vce112/113 eventText
         * 2.04 added voucher_amount and voucher_type updating via to verify settings, updated to the latest egmapi-integration(required for ascent 2.7)
         * 2.05 updated notify to save the file as an xlsx and to use the tsr temp folder for the attachment file, added informedPlayer eventCodes, changed timeToLive(s) to 24 hours
         * 2.06 updated to be able to reconnect with an egm if a g2s send is sent while the egm is offline/rebooting, updated g2s message store to use variables in the command to find
         * 2.07 updated the insert/delete row functions to update all the goto indexes, updated test result data to inlude failed trials
         * 2.08 updated save results to limit the number g2s messages and pad messages which was causing threading issues
         * 2.09 updated per the latest NuGet Packages for the egm api to get screen capture fixes, updated to prevent memory leaks in excel, updated save results to pass even if no files get saved
         * 2.10 fixed an issue where the worksheet would be closed if there was only one workheet, updated tool tips for select sheet
         * 2.11 added performance monitor cmd for logging counters, updated licensing certificates
         * 2.12 updated all occurrences of serverPortTextBox.Text changes to also refresh the text box, updated g2s_connected_egmstate variable replacement when there are no selected egms.
         * 2.13 updated issue with switching from RadBlue RGS to TSR - cinthia's junk g2s message issue, updated with the latest nuget packages for the egm api
         * 2.14 updated per italy extensions, updated pad send to fail when ip cannot be reached
         * 2.15 updated to close gracefully during windows shutdown, added analytics api to log usage
         * 2.16 updated egm api to get touchscreen configuration functionality, added support for sha256, added crc32 support
         * 2.17 fixed an issue with crc32 where bytes to read was being converted to negative numbers on large files
         * 2.18 added error handling around analytics api, added support for the g2s mystery class
         * 2.19 updated to latest nuget package to getComponentVersionInfo
         * 2.20 fixed issues with the sha256 and crc32 calculations, added spc events and host reponse
         * 2.21 updated the pad send to accept lower case delay keyword
         * 2.22 added the PROMPT CHECKBOX test type; fixed unhandled exception errors in httpServer.cs
         * 2.23 adding utp api
         * 2.24 compiled in VS 2017
         * 2.25 added latest egm api
         * 2.26 increased attempts count parser from int16 to int32, added administrator error message, added varConnectedEgms variable list
         * 2.27 updated matrix webservice url to MYIGT.com domain
         * 2.28 compiled in VS 2019, added latest nuget packages, fixed issue with dateTime.Subtract using a hard coded time zone(UTC)
         * 2.29 had to set target framework to 4.6 for g2s licensing to work
         * 2.30 updated with latest egmapi for protocol instance support for N series and licensing certificates for 2021-2022
         * 2.31 updated to send licenseResponse with licenseId0 and licenseExceptions2 for the UNLOCKCODE featureId 
         * 2.32 updated g2s send to support sending commands to multiple egms, added sas logs with time stamps, added a scroll bar to the checkbox form
         * 2.33 added spc and gameSet events, updated applicationlevel code to support multiple eventReports being sent in a message, added internal progValueSeq variable
         * 2.34 added support for IGT_LSE115 event, modified result template to include cabinet style, added setKeepAlive for uc
         * 2.35 updated egmapi for peak dual screen capture fix, updated sas voucher redemption for foreign currency
         * 2.36 update pad send to only ping before sending the first command: for testing cashout/commit bet free game issue
         * 2.37 close pad socket after sending the reboot pad command, implement catch all in sas rxthreadcallback, updated pad store to limit seaching the last 200 lines
         * 2.38 added dpp case for screen capture
         * 2.39 added support for EBP, added ExtractAsync method, add support for hmacsha2, fixed issue with sending multiple g2s messages in 1 script
         * 2.40 updated latest egm api, added pass on failure logic to the g2s message store test type, updated matrix web service 
         * 2.41 added asyncrhonous pad send via script file
         * 2.42 added to github, added sas be2 and ability to send periodic sas messages
         * 2.43 added G2S ADR support, audit, added ability to send pad commands to multiple egms
         * 2.44 add support for remote master reset events and masterResetStatus response, added adr game analytics extension
        */
        #endregion
        private const string TSR_Version = "2.44";  
        // Create warning sound object
        public SoundPlayer[] warningSound = new SoundPlayer[4];
        // Declare Excel Application object to compiler will recognize it
        public Excel.Application otherExcelApp = null; 
        public Excel.Application myExcelApp = null;
        public Excel.Workbook myWorkbook = null;
        public Excel.Worksheet myWorksheet = null;
        bool autoRecovery = true;
        bool resultFile = false;
        public string temporaryFileName = "TempResults.xlsx";
        private string suggestedFileName = "";
        public int workSheetNumber = 1;
        //Declare default matrix login
        private string userName = "svc_SQES_db_ro";
        private string password = "Q9$rGUNf";
        //Declare protocol variables
        private delegate void SetTextCallback(string text);// Test
        public CommPort sasCommPort;
        private System.Timers.Timer writeStringTimer = new System.Timers.Timer(50);
        private bool isEnabled;
        private bool serverConnected = true;
        private HttpServer server;
        private int portNumber;             // TCP port number on which the application is listening for connections
        private Dictionary<string, Host> host;              // (key,value) pairs of (IP address of the EGM, host reference)
        private PadServer padServer;
        private Dictionary<string, string[]> commandsImplemented;
        public Dictionary<string, string> responses;
        private Dictionary<XmlDocument, string> nameSpace;
        private Dictionary<string, XmlDocument> schema;
        private Dictionary<string, System.Timers.Timer> heartBeatTimers = new Dictionary<string, System.Timers.Timer>();
        private Dictionary<string, string> periodicRequest = new Dictionary<string,string>();
        private Dictionary<string, string> requestResponse = new Dictionary<string, string>(); // request and response pair
        public Dictionary<string, string> RequestResponse
        { get { return requestResponse; } }
        public byte[] GP = new byte[2] { 0x80, 0x81 };
        public int readByte;
        string[] serialPortNames = SerialPort.GetPortNames();
        // intialize pad serial port
        public Dictionary<string, SerialPort> port;
        // initialize test script variables
        int selectedTrial = 0;
        int selectedEGM = 0;
        DateTime startTime = DateTime.MinValue;
        DateTime endTime = DateTime.MinValue;
        bool testScriptPassed = true;
        bool testPassed = false;
        bool setupTrial = false;
        bool retryFlag = false;
        int retryCount = 0;
        private SortedList <string, int> loopList = new SortedList <string, int> ();
        List <string> findText = new List <string> ();
        int findLocationX = 3;
        int findLocationY = 3;
        // initialize g2s variables
        public Dictionary<string, bool> sendResponse;
        int g2sMessageMark = 0;
        int g2sEventMark = -1;
        int padMark = 0;
        int sasMark = 0;
        long progValueSeq = 0;
        public bool gsaTransportOptions = false;
        public bool allAckResponses = true;
        public bool voucherResponses = false;
        public bool communicationsResponses = true;
        public bool playerContextResponses = true;
        public bool bonusResponses = true;
        public bool eventHandlerResponses = true;
        public bool commConfigResponses = true;
        public bool metersResponses = true;
        public bool progressiveResponses = true;
        public bool syncState = true;
        public bool getDeviceIDs = true;
        //initiaize commandLine variables
        string commandLineNotifier = "";
        bool commandLineQuit = false;
        bool autoRun = false;
        public Dictionary<String, int> gotoLocations;
        public string sasFile = Path.Combine(Application.StartupPath, "sasLog.txt");
        bool sas_real_time_tx = false;
        string sas_periodic_msg = "";
        public string testFile = Path.Combine(Application.StartupPath, "TSR_run_Log.txt");
        //initialize test script variables
        public SortedList<string, string> dynamicVariables = new SortedList<string, string>();
        /// <summary>
        /// Intialize master form and create excel applitcation and events
        /// </summary>
        public MasterForm()
        {
            InitializeComponent();
            //writeStringTimer.Start();
            otherExcelApp = new Excel.Application();
            myExcelApp = new Excel.Application();
            // See if the Excel Application Object was successfully constructed
            if (myExcelApp == null)
            {
                MessageBox.Show("ERROR: EXCEL couldn't be started!");
                System.Windows.Forms.Application.Exit();
            }
            try
            {
                myExcelApp.DisplayAlerts = false;
            }
            catch
            {
                Form1 prompt = new Form1();
                prompt.MyParentForm = this;
                prompt.button1.Visible = true;
                prompt.button2.Visible = false;
                prompt.button3.Visible = false;
                prompt.ControlBox = true;
                prompt.Text = "ERROR!";
                prompt.textBox1.Text = "Microsoft Excel version incompatiblity.  See below link for resolution:\r\n"
                                     + "http://blogs.msdn.com/b/dau-blog/archive/2012/04/20/how-to-solve-unable-to-cast-com-object-of-type-microsoft-office-interop-excel-applicationclass-to-interface-type-microsoft-office-interop-excel-application.aspx";
                prompt.TopMost = true;
                if (prompt.ShowDialog() == DialogResult.OK) 
                {
                    Close();
                }
    
            }
            //disable autoRover - possible memory leak
            autoRecovery = myExcelApp.AutoRecover.Enabled;
            myExcelApp.AutoRecover.Enabled = false;
            myExcelApp.UserControl = false; // prevent user from closing excel application
            // create an event so the application cannot be closed
            myExcelApp.WorkbookBeforeClose += new Excel.AppEvents_WorkbookBeforeCloseEventHandler(BeforeBookClose);
            myExcelApp.WorkbookDeactivate += new Microsoft.Office.Interop.Excel.AppEvents_WorkbookDeactivateEventHandler(WorkBookDeactivate);
            //myExcelApp.Visible = true;
            Init();
        }
        /// <summary>
        /// Intialize G2S responses, events, errors; sounds, available serial ports
        /// </summary>
        
        private void Init()
        {
            try
            {
                portNumber = System.Convert.ToInt16(serverPortTextBox.Text);
            }
            catch
            {
                //MessageBox.Show("Invalid Server Port");
                portNumber = 21777;
                Properties.Settings.Default.initialServerPort = "21777";
            }
            if (portNumber < 0)
            {
                portNumber = 21777;
                Properties.Settings.Default.initialServerPort = "21777";
                serverPortTextBox.Text = "21777";
                serverPortTextBox.Refresh();
            }

            host = new Dictionary<string, Host>();
            padServer = new PadServer(this);

            #region load commands implemented
            XmlDocument tempDictionary = new XmlDocument();
            StreamReader sr = new StreamReader(Path.Combine(Application.StartupPath, "commands implemented.xml"));
            tempDictionary.Load(sr);
            sr.Close();
            commandsImplemented = new Dictionary<string, string[]>();
            nameSpace = new Dictionary<XmlDocument, string>();
            schema = new Dictionary<string, XmlDocument>();
            XmlDocument tmp;
            foreach (XmlNode node in tempDictionary.ChildNodes[1].ChildNodes)
            {
                if (node.Name == "class")
                {
                    string[] cmds = new string[node.ChildNodes.Count];
                    int i = 0;
                    foreach (XmlNode n in node.ChildNodes)
                        cmds[i++] = n.Attributes["name"].Value;
                    commandsImplemented.Add(node.Attributes["name"].Value, cmds);
                    tmp = new XmlDocument();
                    tmp.Load(Application.StartupPath + "/schemas/" + node.Attributes["schemaFileName"].Value);
                    schema.Add(node.Attributes["name"].Value, tmp);
                    nameSpace.Add(tmp, node.Attributes["namespace"].Value);
                }
            }

            string[][] schemaNamespace = new string[][] {
                new string[] { "g2sIncludeGlobal.xsd", "g2sIncludeGlobal", "g2s" },
                new string[] { "g2sIncludeConfig.xsd", "g2sIncludeConfig", "g2s" },
                new string[] { "igtLicensingSecurityData.xsd", "igtLicensingSecurityData", "igtLicensingSecurityData"},
                new string[] { "xmldsig-core-schema.xsd", "xmldsig-core-schema", "xmldsig-core-schema" }
            };
            for (int i = 0; i < schemaNamespace.Length; i++)
            {
                tmp = new XmlDocument();
                tmp.XmlResolver = null;
                tmp.Load(Application.StartupPath + "/schemas/" + schemaNamespace[i][0]);
                schema.Add(schemaNamespace[i][1], tmp);
                nameSpace.Add(tmp, schemaNamespace[i][2]);
            }

            #endregion

            #region load 'responses implemented.xml'
            sr = new StreamReader(Path.Combine(Application.StartupPath, "responses implemented.xml"));
            tempDictionary.Load(sr);
            sr.Close();
            //TreeNode root = treeViewResponses.AddTreeNode(treeViewResponses.Nodes, "all", 0, state(tempDictionary.ChildNodes[1].Attributes["checkBoxState"].Value));
            //foreach (XmlNode xnode in tempDictionary.ChildNodes[1].ChildNodes) {
            //    if (xnode.ChildNodes.Count != 0) {
            //        TreeNode cls = treeViewResponses.AddTreeNode(root.Nodes, xnode.Attributes["name"].Value, 0, state(xnode.Attributes["checkBoxState"].Value));
            //        foreach (XmlNode xcmd in xnode.ChildNodes)
            //            treeViewResponses.AddTreeNode(cls.Nodes, xcmd.Attributes["response"].Value, 0, state(xcmd.Attributes["checkBoxState"].Value));
            //    }
            //}           
            sendResponse = new Dictionary<string, bool>();
            //classSupported = new Dictionary<string, bool>();
            //commandSupported = new Dictionary<string, bool>();
            foreach (XmlNode xnode in tempDictionary.ChildNodes[1].ChildNodes)
            {
                if (xnode.ChildNodes.Count != 0)
                {
                    if (!sendResponse.ContainsKey(xnode.Attributes["name"].Value.Split(':')[1]))
                        sendResponse.Add(xnode.Attributes["name"].Value.Split(':')[1], xnode.Attributes["checkBoxState"].Value == "Checked" ? true : false);
                    //TreeNode cls = treeViewResponses.AddTreeNode(root.Nodes, xnode.Attributes["name"].Value, 0, state(xnode.Attributes["checkBoxState"].Value));
                    foreach (XmlNode xcmd in xnode.ChildNodes)
                    {
                        //treeViewResponses.AddTreeNode(cls.Nodes, xcmd.Attributes["request"].Value + " - " + xcmd.Attributes["response"].Value, 0, state(xcmd.Attributes["checkBoxState"].Value));
                        if (!requestResponse.ContainsKey(xcmd.Attributes["request"].Value))
                        {
                            string request = xcmd.Attributes["request"].Value;
                            string response = xcmd.Attributes["response"].Value;
                            requestResponse.Add(request, response);
                        }
                        if (!sendResponse.ContainsKey(xcmd.Attributes["request"].Value.Split(':')[1]))
                            sendResponse.Add(xcmd.Attributes["request"].Value.Split(':')[1], xcmd.Attributes["checkBoxState"].Value == "Checked" ? true : false);
                    }
                }
            }
            
            //treeViewResponses.Nodes[0].Nodes[0].EnsureVisible();
            #endregion

            responses = new Dictionary<string, string>();

            //G2S automatic response setup
            sr = new StreamReader(Path.Combine(Application.StartupPath, "response details.xml"));
            tempDictionary.Load(sr);
            sr.Close();

            foreach (XmlNode classNode in tempDictionary.ChildNodes[1].ChildNodes)
            {
                if (classNode.ChildNodes.Count != 0)
                    foreach (XmlNode commandNode in classNode.ChildNodes)
                    {
                        string responseKey = commandNode.Name;
                        if (!responses.ContainsKey(responseKey.Split(':')[1]))
                            responses.Add(responseKey.Split(':')[1], tempDictionary.GetElementsByTagName(responseKey)[0].ParentNode.OuterXml);
                        else
                            responses.Add(responseKey, tempDictionary.GetElementsByTagName(responseKey)[0].ParentNode.OuterXml);
                    }
            }
            //G2S periodicRequest setup
            sr = new StreamReader(Path.Combine(Application.StartupPath, "periodic requests.xml"));
            tempDictionary.Load(sr);
            sr.Close();
            foreach (XmlNode classNode in tempDictionary.ChildNodes[1].ChildNodes)
            {
                if (classNode.ChildNodes.Count != 0)
                    foreach (XmlNode commandNode in classNode.ChildNodes)
                    {
                        //if (responses.ContainsKey(commandNode.Name.Split(':')[1]))
                        //responses.Add(commandNode.Name.Split(':')[1], tempDictionary.GetElementsByTagName(commandNode.Name)[0].ParentNode.OuterXml);
                        periodicRequest.Add(commandNode.Name.Split(':')[1], tempDictionary.GetElementsByTagName(commandNode.Name)[0].ParentNode.OuterXml);
                    }
            }
            //set voucher responses flag to the voucherCheckbox state
            voucherResponses = voucherCheckBox.Checked;
            
            if (ProgressiveCheckBox.Checked || PlayerContextCheckBox.Checked)
                timer2.Enabled = true;

            warningSound[0] = new SoundPlayer(Properties.Resources.doh);
            warningSound[1] = new SoundPlayer(Properties.Resources.umdoh);
            warningSound[2] = new SoundPlayer(Properties.Resources.doheth);
            //userName = Environment.UserName;
            if (Environment.UserName.ToUpper() == "CONWAYF") 
                warningSound[3] = new SoundPlayer(Properties.Resources.franks);
            else
                warningSound[3] = new SoundPlayer(Properties.Resources.excellent);
            // Create tool tips
            ToolTip tp = new ToolTip();
            tp.AutoPopDelay = 5000;
            tp.InitialDelay = 1000;
            tp.ReshowDelay = 500;
            tp.ShowAlways = true;
            tp.SetToolTip(this.padCommComboBox, "PC's CommPort for PAD communications");
            tp.SetToolTip(this.sasCommComboBox, "PC's CommPort for SAS communications");
            tp.SetToolTip(this.padCommandTextBox, "Pad Command Portal");
            tp.SetToolTip(this.padConnectButton, "For Serial PAD connections only");
            tp.SetToolTip(this.padIpsComboBox, "EGM's IP Address");
            tp.SetToolTip(this.g2sExceptionCheckBox, "Track G2S Exceptions in PAD Text Box");
            Array.Sort(serialPortNames);
            padCommComboBox.Items.AddRange(serialPortNames);
            sasCommComboBox.Items.AddRange(serialPortNames);
            // declare pad serial port
            port = new Dictionary<string, SerialPort>();
            // initialize pad IP endpoint
 
            this.padCommComboBox.Text = global::WindowsApplication1.Properties.Settings.Default.initialPadCommPort;
            this.sasCommComboBox.Text = global::WindowsApplication1.Properties.Settings.Default.initialSasCommport;
            //initialize variables
            dynamicVariables.Add("varFailedTrials", String.Empty);

            //delete previous sas log with time stamps
            if (System.IO.File.Exists(sasFile))
            {
                System.IO.File.Delete(sasFile);
            }
            //delete TSR run log
            if (System.IO.File.Exists(testFile))
            {
                System.IO.File.Delete(testFile);
            }

        }
        /// <summary>
        /// Process Command Line Inputs
        /// </summary>
        /// <param name="Args">Type: String[]</param>
        private void ProcessCommandLine(string[] Args)
        {
            for (int i = 0; i < Args.Length; i++)
            {
                switch (Args[i])
                {
                    case "/variable":
                        string Names = Args[++i];
                        string Values = Args[++i];
                        bool result = storeVariables(Names, Values, "");
                        break;
                    case "/sasport":
                        string sasPort = Args[++i];
                        for (int x = 0; x < serialPortNames.Length; x++)
                        {
                            if (serialPortNames[x] == sasPort)
                            {
                            sasCommComboBox.Text = sasPort;
                            sasConnectButton.PerformClick();
                            }
                        }
                        break;
                    case "/serialcleanup":
                        serialCleanupCheckBox.Checked = Convert.ToBoolean(Args[++i]);
                        break;
                    case "/sasreply":
                        SasAutoCheckBox.Checked = Convert.ToBoolean(Args[++i]);
                        break;
                    case "/sastx":
                        showSasTxCheckBox.Checked = Convert.ToBoolean(Args[++i]);
                        break;
                    case "/sasvouchers":
                        voucherCheckBox.Checked = Convert.ToBoolean(Args[++i]);
                        break;
                    case "/padport":
                        padEtherCheckBox.Checked = false;
                        padCommComboBox.Text = Args[++i];
                        padConnectButton.PerformClick();
                        break;
                    case "/g2sport":
                        serverPortTextBox.Focus();
                        portNumber = 21777;
                        Int32.TryParse(Args[++i], out portNumber);
                        Properties.Settings.Default.initialServerPort = portNumber.ToString();
                        serverPortTextBox.Text = portNumber.ToString();
                        serverPortTextBox.Refresh();
                        editG2SmsgCheckBox.Focus();
                        break;
                    case "/g2sprogressive":
                        ProgressiveCheckBox.Checked = Convert.ToBoolean(Args[++i]);
                        break;
                    case "/g2splayercontext":
                        PlayerContextCheckBox.Checked = Convert.ToBoolean(Args[++i]);
                        break;
                    case "/stoponfailure":
                        StopBox.Checked = Convert.ToBoolean(Args[++i]);
                        break;
                    case "/worksheetnumber":
                        try
                        {
                            workSheetNumber = Int32.Parse(Args[++i]);
                        }
                        catch
                        {
                            workSheetNumber = 1;
                        }
                        break;
                    case "/testscript":
                        string testScriptName = Args[++i];
                        try
                        {
                            if (!testScriptName.Contains("\\"))
                                testScriptName = Path.Combine(Application.StartupPath, testScriptName);
                            suggestedFileName = testScriptName;
                            //Load test script
                            OpenTestScript(testScriptName);
                        }
                        catch 
                        {
 
                        }

                        break;
                    case "/autorun":
                        autoRun = true;
                        break;
                    case "/quit":
                        commandLineQuit = true;
                        break;
                    case "/email":
                        commandLineNotifier = Args[++i];
                        break;
                    default:
                        break;
                }
            }
            if (autoRun)
            {
                button3.Focus();
                button3.PerformClick();
            }

        }
        /// <summary>
        /// Open a new test script
        /// </summary>
        /// <param name="testScriptName">fileName</param>
        private void OpenTestScript(string testScriptName)
        {
            myExcelApp.ScreenUpdating = true;
            if (testScriptName.Contains(".xl"))
            {
                if (myExcelApp == null)
                {
                    myExcelApp = new Excel.Application();
                    myExcelApp.AutoRecover.Enabled = false;
                }
                //close the current workbook if there is already one open
                if (resultFile)
                {
                    //myExcelApp.Visible = true;
                    resultFile = false;
                    object fileName = temporaryFileName;
                    myWorkbook = this.myExcelApp.Workbooks.get_Item(fileName);
                    myWorkbook.Close(true, System.Type.Missing, System.Type.Missing);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    if (myWorksheet != null)
                    {
                        //Marshal.FinalReleaseComObject(myWorksheet);
                        Marshal.ReleaseComObject(myWorksheet);
                        myWorksheet = null;
                    }
                    if (myWorkbook != null)
                    {
                        //Marshal.FinalReleaseComObject(myWorkbook);
                        Marshal.ReleaseComObject(myWorkbook);
                        myWorkbook = null;
                    }

                }
                try
                {

                    myWorkbook = myExcelApp.Workbooks.Open(testScriptName, // string FileName
                                                                        0,      // object UpdateLinks
                                                                        true,   // object ReadOnly
                                                                        5,      // object Format 5-nothing
                                                                        "",     // object Password
                                                                        "",     // object WriteResPassword
                                                                        true,   // object Ignore Read Only Recommended message
                                                                        Excel.XlPlatform.xlWindows, // object Origin
                                                                        "\t",   // object Delimiter
                                                                        false,  // object Editable
                                                                        false,  // object Notify
                                                                        0,      // object Converter
                                                                        false,   // object AddtoMru - recently used files
                                                                        false,  // object Local
                                                                        false); // object CorruptLoad */
                }
                catch (Exception wbe)
                {
                    MessageBox.Show(wbe.ToString());
                    return;
                }
                // get the collection of sheets in the workbook
                Excel.Sheets sheets = myWorkbook.Worksheets;

                //update sheetsComboBox
                sheetsComboBox.Enabled = true;
                sheetsComboBox.Items.Clear();
                string sheetNames = "";
                Excel.Worksheet tempSheet = null;
                for (int i = 1; i <= sheets.Count; i++)
                {
                    //sheetsComboBox.Items.Add((i + 1).ToString());
                    tempSheet = (Excel.Worksheet)sheets.get_Item(i);
                    sheetsComboBox.Items.Add(tempSheet.Name);
                    if (sheetNames == "")
                        sheetNames = tempSheet.Name;
                    else
                        sheetNames += "," + tempSheet.Name;
                }
                //clear up excel memory
                GC.Collect();
                GC.WaitForPendingFinalizers();
                //Marshal.FinalReleaseComObject(tempSheet);
                Marshal.ReleaseComObject(tempSheet);
                
                //store the sheet names in the TSR variable
                storeVariables("TestScriptSheetNames", sheetNames, "");
                sheetsComboBox.SelectedIndex = workSheetNumber - 1;
                // delete temporary file
                resultFile = true;//set resultFile flag - cannot delete if already opened
                try
                {
                    File.Delete(Application.StartupPath + "\\TempResults.xlsx");
                    myWorkbook.SaveAs(Application.StartupPath + "\\TempResults.xlsx", Excel.XlFileFormat.xlOpenXMLWorkbook, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Excel.XlSaveAsAccessMode.xlNoChange, Type.Missing, true, Type.Missing, Type.Missing, Type.Missing);
                   
                }
                catch (IOException)
                {
                    string fname = Application.StartupPath + "\\TempResults" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
                    myWorkbook.SaveAs(fname, Excel.XlFileFormat.xlOpenXMLWorkbook, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Excel.XlSaveAsAccessMode.xlNoChange, Type.Missing, true, Type.Missing, Type.Missing, Type.Missing);
                    temporaryFileName = fname.Substring(fname.LastIndexOf(@"\") + 1);
                }
                catch
                {
                    myWorkbook.Save();
                }
                //make the TempFile Hidden    
                try
                {
                    File.SetAttributes(Application.StartupPath + "\\" + temporaryFileName, FileAttributes.Hidden);
                }
                catch
                { }
                    //activate the current worksheet
                myWorksheet = (Excel.Worksheet)sheets.get_Item(workSheetNumber);
                myWorksheet.Activate();// force the auto_test sheet to be active - cathy's title page sheet was activated by default
                UpdateTestList(myWorksheet);
                testScriptPassed = true;

            }
            else
                MessageBox.Show("Unsupported Test Script File");
            myExcelApp.ScreenUpdating = false;
        }
        /// <summary>
        /// Save Test Results
        /// </summary>
        private void SaveResults()
        {

            List<string> fileNames = new List<string>();
            //save g2s data
            string extension = suggestedFileName.Substring(suggestedFileName.LastIndexOf("."));
            if (dynamicVariables.ContainsKey("TITLE.AI") && dynamicVariables["TITLE.AI"] != "")
            {
                suggestedFileName = suggestedFileName.Insert(suggestedFileName.LastIndexOf('.'), "_" + dynamicVariables["TITLE.AI"]);
            }
            if (dynamicVariables.ContainsKey("TITLE.GI") && dynamicVariables["TITLE.GI"] != "")
            {
                suggestedFileName = suggestedFileName.Insert(suggestedFileName.LastIndexOf('.'), "_" + dynamicVariables["TITLE.GI"]);
            }
            string savedFileName = suggestedFileName;
            if (G2SMessagesListView.Items.Count > 1)
            {
                SaveFileDialog saveG2SDialog = new SaveFileDialog();
                saveG2SDialog.FileName = suggestedFileName.Replace(".xlsx", "_messages").Replace(".xlsm", "_messages").Replace(".xls", "_messages");
                saveG2SDialog.Filter = "Rich Text Format (*.rtf)|*.rtf|All Files (*.*)|*.*";
                saveG2SDialog.Title = "Saving G2S Messages";
                if (saveG2SDialog.ShowDialog(this) == DialogResult.OK)
                {
                    fileNames.Add(saveG2SDialog.FileName);
                    savedFileName = saveG2SDialog.FileName.Replace("message", "result").Replace(".rtf", extension);
                    FileStream my_file = new FileStream(saveG2SDialog.FileName, FileMode.OpenOrCreate, FileAccess.Write);
                    StreamWriter my_writer = new StreamWriter(my_file);
                    this.Cursor = Cursors.WaitCursor;
                    for(int i = 0; i<G2SMessagesListView.Items.Count; i++)
                    {
                        //MessageBox.Show(G2SMessagesListView.Items[i].Tag.ToString());
                        string TAG = G2SMessagesListView.Items[i].Tag.ToString().Replace("\n", "");//.Replace("&gt;", ">").Replace("&lt;", "<").Replace("&#xA;", "\r\n").Replace("><",">\r\n<");
                        my_writer.WriteLine(TAG);
                    }
                    this.Cursor = Cursors.Arrow;
                    my_writer.Close();
                }
            }

            // Save worksheet as
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.FileName = savedFileName;
            saveFileDialog.Filter = "Excel Files (*" + extension + ")|*" + extension + "|All Files (*.*)|*.*";
            //saveFileDialog.Filter = "Excel Files (*.xls;*.xlsx)|*.xls;*.xlsx|All Files (*.*)|*.*";
            saveFileDialog.Title = "Saving Test Script Results";
            
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                //myExcelApp.Visible = true; //Crashes TSR if user closes object
                this.Cursor = Cursors.WaitCursor;
                fileNames.Add(saveFileDialog.FileName);
                //myExcelApp.ScreenUpdating = true;
                try
                {
                    myExcelApp.ActiveWorkbook.SaveCopyAs(saveFileDialog.FileName);
                }
                catch
                {   // if file is already open
                    string name = saveFileDialog.FileName.Replace(".", DateTime.Now.ToString("HH_mm_ss") + ".");
                    
                    myExcelApp.ActiveWorkbook.SaveCopyAs(name);
                }
                this.Cursor = Cursors.Arrow;
            }

            // create Zip
            if (fileNames.Count > 1)
            {
                saveFileDialog.FileName = savedFileName.Replace("_messages", "").Replace("_results", "").Replace(extension, "");
                saveFileDialog.Filter = "Zip Files (*.zip)|*.zip|All Files (*.*)|*.*";
                saveFileDialog.Title = "Zip It";

                if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
                {

                    ZipFile zip = new ZipFile();
                    foreach (string file in fileNames)
                        zip.AddFile(file, "");

                    zip.Save(saveFileDialog.FileName);
                    
                    foreach (string file in fileNames)
                        File.Delete(file);

                    this.Cursor = Cursors.Arrow;

                }
            }

        }

        
        /// <summary>
        /// Add/Open pad commport 
        /// </summary>
        /// <param name="portName">Name of the Port</param>
        /// <param name="portRef">Serial port object</param>
        public void addPort(string portName, SerialPort portRef)
        {
            if (!port.ContainsKey(portName))
            {
                port.Add(portName, portRef);
                port[portName].PortName = portName;
                port[portName].BaudRate = 19200;
                port[portName].StopBits = StopBits.One;
                port[portName].DtrEnable = true;
                port[portName].Parity = Parity.None;
                //port[portName].ReceivedBytesThreshold = 1;
                port[portName].Open();
                port[portName].DataReceived += new SerialDataReceivedEventHandler(port_Listener);
            }
        }
        /// <summary>
        /// Adds a new EGM to the form controls.
        /// </summary>
        /// @Nic Herndon
        /// <param name="egmid">EGM ID</param>
        /// <param name="ip">TCP/IP address of the EGM.</param>
        /// <param name="hostid">Host ID</param>
        /// <param name="state">Current communictions state.</param>
        public void addEGM(string egmid, string ip, string hostid, string state, Host hostRef)
        {
            if (host.ContainsKey(egmid))
                host[egmid] = hostRef;
            else
                host.Add(egmid, hostRef);
            addRemoveToConnectedEGMsListView(egmid, ip, hostid, state, operation.add);
        }
        /// <summary>
        /// Removes and EGM from the form controls.
        /// </summary>
        /// <param name="ip">TCP/IP address of the EGM.</param>
        public void removeEGM(string egmid, string egmip)
        {
            if (host.ContainsKey(egmid))
                host.Remove(egmid);
            addRemoveToConnectedEGMsListView(egmid, egmip, null, null, operation.remove);
        }

        delegate void AddRemoveToConnectedEGMsListView(string eid, string ip, string hid, string state, operation op);
        /// <summary>
        /// Adds/removes an EGM Id to/from ConnectedEGMsListView in a thread safe way.
        /// </summary>
        /// (For a detailed example consult the Visual Studio 2005 Documentation - How to: Make Thread-Safe Calls to Windows Forms Controls)
        /// @Nic Herndon
        /// <param name="eid">EGM Id</param>
        /// <param name="ip">TCP/IP address of the EGM</param>
        /// <param name="hid">Host Id for this EGM</param>
        /// <param name="state">Current communications state</param>
        /// <param name="op">operation.add/remove to add/remove the EGM to/from ConnectedEGMsListView</param>
        private void addRemoveToConnectedEGMsListView(string eid, string ip, string hid, string state, operation op)
        {
            if (this.ConnectedEGMsListView.InvokeRequired)
            {// the calling thread is different from the thread that created the ConnectedEGMsListView
                // create a delegate and call addToConnectedEGMsListView asynchronously
                AddRemoveToConnectedEGMsListView d = new AddRemoveToConnectedEGMsListView(addRemoveToConnectedEGMsListView);
                this.Invoke(d, new object[] { eid, ip, hid, state, op });
                d = null;
            }
            else
            {                                           // the calling thread is the same as the thread that created the ConnectedEGMsListView
                ConnectedEGMsListView.BeginUpdate();
                switch (op)
                {
                    case operation.add:
                        ListViewItem lvi = new ListViewItem(eid);
                        lvi.SubItems.Add(ip);
                        //check if etherpad contains this ip address
                        if (!padIpsComboBox.Items.Contains(ip))
                        {
                            padIpsComboBox.Items.Add(ip);
                            if (padIpsComboBox.Text == "127.0.0.1")
                                padIpsComboBox.Text = ip;
                        }
                        lvi.SubItems.Add(hid);
                        lvi.SubItems.Add(state);
                        for (int i = 0; i < ConnectedEGMsListView.Items.Count; i++)
                        {
                            if (ConnectedEGMsListView.Items[i].SubItems[0].Text == eid)
                            {
                                ConnectedEGMsListView.Items.RemoveAt(i);
                                ConnectedEGMsListView.Items.Insert(i, lvi);
                                storeVariables("connectedEgms[" + i.ToString() + "]", lvi.SubItems[1].Text, ",");
                                if (dynamicVariables.ContainsKey("varConnectedEgms"))
                                    storeVariables("varConnectedEgms", dynamicVariables["varConnectedEgms"] + "," + lvi.SubItems[1].Text, ",");
                                else
                                    storeVariables("varConnectedEgms", lvi.SubItems[1].Text, ",");
                                if (dynamicVariables.ContainsKey("varConnectedEgmIds"))
                                    storeVariables("varConnectedEgmIds", dynamicVariables["varConnectedEgmIds"] + "," + lvi.SubItems[0].Text, ",");
                                else
                                    storeVariables("varConnectedEgmIds", lvi.SubItems[0].Text, ",");
                                ConnectedEGMsListView.EndUpdate();
                                return;
                            }
                        }
                        ConnectedEGMsListView.Items.Add(lvi);
                        
                        // Ensure the egm is selected
                        if (ConnectedEGMsListView.Items.Count == 1)
                            ConnectedEGMsListView.Items[0].Selected = true;
                        
                        //select g2s tab
                        tabControl1.SelectedIndex = 1;
                        this.Refresh();
                        break;
                    case operation.remove:
                        for (int i = ConnectedEGMsListView.Items.Count - 1; i >= 0; i--)
                        {
                            if (ConnectedEGMsListView.Items[i].SubItems[1].Text == ip)
                            {
                                eid = ConnectedEGMsListView.Items[i].SubItems[0].Text;
                                
                                string varKey = "connectedEgms[" + i.ToString() + "]";
                                if (dynamicVariables.ContainsKey(varKey))
                                {
                                    dynamicVariables.Remove(varKey);
                                    string lenKey = "connectedEgms.Length";
                                    if (dynamicVariables.ContainsKey(lenKey))
                                        dynamicVariables[lenKey] = (Int32.Parse(dynamicVariables[lenKey]) - 1).ToString();
                                }
                                varKey = "varConnectedEgms";
                                if (dynamicVariables.ContainsKey(varKey))
                                {
                                    string connectedEgms = dynamicVariables[varKey];
                                    int index = connectedEgms.IndexOf(ip);

                                    connectedEgms = (index < 0) ? connectedEgms : connectedEgms.Remove(index, ip.Length);
                                    dynamicVariables[varKey] = connectedEgms.Replace(",,", "").Trim(',');
                                    //if (dynamicVariables[varKey] == "")
                                        //dynamicVariables.Remove(varKey);
                                }
                                varKey = "varConnectedEgmIds";
                                if (dynamicVariables.ContainsKey(varKey))
                                {
                                    dynamicVariables[varKey] = dynamicVariables[varKey].Replace("," + eid, "").Replace(eid + ",", "").Replace(eid, "");
                                    //if (dynamicVariables[varKey] == "")
                                        //dynamicVariables.Remove(varKey);
                                }
                                ConnectedEGMsListView.Items.RemoveAt(i);
                            }
                        }
                        break;
                }
                // Create TSR variables for each connected egm
                if (ConnectedEGMsListView.Items.Count >= 1)
                {
                    string connectedEgms = "";
                    string connectedEgmIds = "";
                    for (int i = 0; i < ConnectedEGMsListView.Items.Count; i++)
                    {
                        connectedEgms += ConnectedEGMsListView.Items[i].SubItems[1].Text + ",";
                        connectedEgmIds += ConnectedEGMsListView.Items[i].SubItems[0].Text + ",";
                    }
                    // remove last comma
                    connectedEgms = connectedEgms.Remove(connectedEgms.Length - 1);
                    connectedEgmIds = connectedEgmIds.Remove(connectedEgmIds.Length - 1);
                    storeVariables("connectedEgms[]", connectedEgms, ",");
                    storeVariables("varConnectedEgms", connectedEgms, ",");
                    storeVariables("varConnectedEgmIds", connectedEgmIds, ",");

                }

                ConnectedEGMsListView.EndUpdate();
                
            }
        }

        delegate void AddToG2SMessagesListView(string egmid, string class_command, string cmdid, string sessionid, string direction, string transactiondate, string message);
        /// <summary>
        /// Adds a message to the G2SMessagesListView and scrolls to this message if only one egm is connected.
        /// </summary>
        /// @Nic Herndon
        /// <param name="egmid">EGM ID</param>
        /// <param name="class_command">g2sClass.g2sCommand</param>
        /// <param name="cmdid">Command ID</param>
        /// <param name="sessionid">Session ID</param>
        /// <param name="direction">Sent/Received</param>
        /// <param name="transactiondate">Date and time when the message was sent/received</param>
        /// <param name="message">The whole message, including HTTP header and SOAP envelope</param>
        public void addToG2SMessagesListView(string egmid, string class_command, string cmdid, string sessionid, string direction, string transactiondate, string message)
        {
            if (this.G2SMessagesListView.InvokeRequired)
            {// the calling thread is different from the thread that created the G2SMessagesListView
                // create a delegate and call addToConnectedEGMsListView asynchronously
                AddToG2SMessagesListView d = new AddToG2SMessagesListView(addToG2SMessagesListView);
                this.Invoke(d, new object[] { egmid, class_command, cmdid, sessionid, direction, transactiondate, message });
                d = null;
            }
            else
            {                                           // the calling thread is the same as the thread that created the G2SMessagesListView
                ListViewItem lvi = new ListViewItem(egmid);
                lvi.SubItems.Add(class_command);
                lvi.SubItems.Add(cmdid);
                lvi.SubItems.Add(sessionid);
                lvi.SubItems.Add(direction);
                lvi.SubItems.Add(transactiondate);
                
                //Sort attributes alphabetically to accomodate for attribute priority changes
                if (alphaCheckBox.Checked && direction == "Received" && message.Length <= 1000000)
                    message = XmlSorter.xmlSorter(message);
                
                lvi.Tag = message;
                lvi.UseItemStyleForSubItems = true;
                lvi.ForeColor = (direction == "Sent") ? Color.RoyalBlue : Color.Black;
                lvi.ForeColor = (class_command != "") ? lvi.ForeColor : Color.Red;
                //messages[egmid].Add(lvi);
                try
                {

                    G2SMessagesListView.BeginUpdate();
                    G2SMessagesListView.Items.Add(lvi);
                    Process tsr = Process.GetCurrentProcess();
                    //if (g2sCleanupCheckBox.Checked && G2SMessagesListView.Items.Count > 4000)
                    if (g2sCleanupCheckBox.Checked && tsr.WorkingSet64 > 1000000000 && G2SMessagesListView.Items.Count > 100)
                    {
                        //for (int i = 0; i < 500; i++)
                        //{
                            G2SMessagesListView.Items.RemoveAt(0);
                        if (g2sMessageMark > 0)    
                            --g2sMessageMark;
                        //}
                    }
                    lvi.EnsureVisible();
                    G2SMessagesListView.EndUpdate();
                }
                catch (ArgumentOutOfRangeException)
                {
                    //throw;
                }
            }
        }

        delegate void AddToEventsAndErrorsListView(string egmid, string errorcode, string errortitle, string transactiondate, string message);
        /// <summary>
        /// Adds an error to the ErrorsListView and scrolls to this error if only one egm is connected.
        /// </summary>
        /// @ Nic Herndon
        /// <param name="egmid">EGM ID</param>
        /// <param name="errorcode">Error code</param>
        /// <param name="errortitle">Error text description</param>
        /// <param name="transactiondate">Date and time when the error was received</param>
        /// <param name="message">The whole message that contains this error</param>
        public void addToEventsAndErrorsListView(string egmid, string errorcode, string errortitle, string transactiondate, string message)
        {
            if (this.EventsAndErrorsListView.InvokeRequired)
            {// the calling thread is different from the thread that created the ErrorsListView
                // create a delegate and call addToConnectedEGMsListView asynchronously
                AddToEventsAndErrorsListView d = new AddToEventsAndErrorsListView(addToEventsAndErrorsListView);
                this.Invoke(d, new object[] { egmid, errorcode, errortitle, transactiondate, message });
                d = null;
            }
            else
            {                                           // the calling thread is the same as the thread that created the ErrorsListView
                ListViewItem lvi = new ListViewItem(egmid);
                lvi.SubItems.Add(errorcode);
                lvi.SubItems.Add(errortitle);
                lvi.SubItems.Add(transactiondate);
                
                //Sort attributes alphabetically to accomodate for attribute priority changes
                if (alphaCheckBox.Checked)
                    message = XmlSorter.xmlSorter(message);

                lvi.Tag = message;
                //errors[egmid].Add(lvi);
                try
                {
                    //if (ConnectedEGMsListView.SelectedItems.Count > 0 & ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text == egmid)
                    //{
                        EventsAndErrorsListView.BeginUpdate();
                        EventsAndErrorsListView.Items.Add(lvi);
                        if (g2sCleanupCheckBox.Checked && EventsAndErrorsListView.Items.Count > 1000)
                        {
                            for (int i = 0; i < 500; i++)
                            {
                                EventsAndErrorsListView.Items.RemoveAt(0);
                                if (g2sEventMark > 0)
                                    --g2sEventMark;
                            }
                        }
                        lvi.EnsureVisible();
                        EventsAndErrorsListView.EndUpdate();
                    //}
                }
                catch (ArgumentOutOfRangeException)
                {
                    //throw;
                }
            }
        }
        /// <summary>
        /// Checks if the value is found in the source in sensitive to case
        /// </summary>
        /// <param name="source">Source Text.</param>
        /// <param name="value">Value to be found in the source.</param>
        /// <returns>Boolean: Found or Not</returns>
        private bool ContainsCaseInsensitive(string source, string value)
        {
            int results = source.IndexOf(value, StringComparison.CurrentCultureIgnoreCase);
            return results == -1 ? false : true;
        }
        /// <summary>
        /// Converts a 2D system array to a 1D string array
        /// </summary>
        /// <param name="values">2D system array</param>
        /// <returns>1D string array</returns>
        string[] ConvertToStringArray(System.Array values)
        {
            // create a new string array
            string[] theArray = new string[values.Length];
            // loop through the 2-D System.Array and populate the 1-D String Array
            for (int i = 1; i <= values.Length; i++)
            {
                if (values.GetValue(1, i) == null)
                    theArray[i - 1] = "";
                else
                    theArray[i - 1] = (string)values.GetValue(1, i).ToString();
            }
            return theArray;
        }
        /// <summary>
        /// Cleanup the first 500 lines of the textbox
        /// </summary>
        /// <param name="textBox">text box to remove 500 lines from</param>
        private void TextBoxCleanup(RichTextBox rtb)
        {
            Int32 lines = rtb.Lines.Length;
            rtb.Clear();
            rtb.AppendText("Last " + lines + " Lines have been removed.\r");
        }
        /// <summary>
        /// Timer for writing to the SAS text box.
        /// </summary>
        /// <param name="sender">Original Sender Object</param>
        /// <param name="e">Elapsed Event Argument</param>
        private void TimeToWrite(object sender, ElapsedEventArgs e)
        {
            string tempString = sasCommPort.BufferString;
            if (tempString != string.Empty)
                SetText(tempString);
        }
        /// <summary>
        /// Writes data to the SAS text box and handles Auto responses
        /// </summary>
        /// <param name="text">Text to write</param>
        private void SetText(string text)
        {
            if (this.sasTextBox.InvokeRequired)
            {
                try
                {
                    SetTextCallback d = new SetTextCallback(SetText);
                    this.Invoke(d, new object[] { text });
                }
                catch { }
            }
            else
            {
                // Check if lines greater than 500
                if (serialCleanupCheckBox.Checked && sasTextBox.Lines.Length >= 500)
                {
                    TextBoxCleanup(sasTextBox);
                    sasMark = 0;

                }
                this.sasTextBox.AppendText(text);
                this.sasTextBox.ScrollToCaret();
                using (System.IO.StreamWriter sasWriter = System.IO.File.AppendText(sasFile))
                {
                    sasWriter.WriteLine(DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss.fff tt") + "|" + text);
                }

                //store sas variables
                try
                {
                    bool storeResult = false;
                    if (text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " 74 23"))
                    {
                        string assetNumber = text.Substring(17, 11);
                        string cashable = text.Substring(44, 14);
                        string restricted = text.Substring(59, 14);
                        string nonRestricted = text.Substring(74, 14);
                        storeResult = storeVariables("varAftLockAsset,varAftLockCashable,varAftLockRestricted,varAftLockNonRestricted", assetNumber + "," + cashable + "," + restricted + "," + nonRestricted, ",");

                    }
                }                        
                catch
                { }

            //auto reply code;
            if (SasAutoCheckBox.Checked)
                {
                    string sasText = string.Empty;
                    if (sas_real_time_tx)
                    {
                        //send selected game
                        if (text.StartsWith("01 FF 7E"))
                            sasText = "55";
                        //send game configuration
                        else if (text.StartsWith("LP RX<= 01 55"))
                        {
                            string selectedGame = text.Substring(14, 5);
                            sasText = "53 " + selectedGame;
                        }
                        //send total number of games enabled
                        else if (text.StartsWith("LP RX<= 01 53"))
                            sasText = "51";
                        //get card info
                        else if (text.Contains("01 FF 87 AB 55"))
                            sasText = "8E";
                        //send total coin in meter
                        else if (text.Contains("01 FF 8B"))
                            sasText = "11";
                        //aft lock interrogate
                        else if (text.StartsWith("LP RX<= 01 9A"))
                            sasText = "74 FF 00 00 00";
                    }
                    //ticket printed
                    if (text.StartsWith("GP RX<= 3D\r") || text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " FF 3D"))
                        sasText = "4D 00";
                    else if (text.StartsWith("GP RX<= 3E\r") || text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " FF 3E"))
                        sasText = "4D 00";
                    //handpay pending
                    else if (text.StartsWith("GP RX<= 51\r") || text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " FF 51"))
                        sasText = "1B";
                    //progressive hit
                    else if (text.StartsWith("GP RX<= 56\r") || text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " FF 56"))
                        sasText = "85";
                    //system validation
                    else if (text.StartsWith("GP RX<= 57\r") || text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " FF 57"))
                        sasText = "57";
                    else if (text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " 57"))
                        sasText = "58 01 08 06 07 05 03 00 09 01";
                    //legacy meter support ready
                    else if (text.StartsWith("GP RX<= A0\r") || text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " FF A0"))
                        sasText = "B6 01 01";
                    //send sas startup after reboot(required for select AI's)
                    else if (text.StartsWith("GP RX<= 17\r") || text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " FF 17"))
                        sasText = "02";
                    //Auto Initiate
                    else if (text.StartsWith("GP RX<= 3F\r") || text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " FF 3F"))
                        sasText = "4C 00 00 01 00 00 00";
                    //Aft interrogate
                    else if (text.StartsWith("GP RX<= 69\r") || text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " FF 69"))
                        sasText = "72 02 FF 00";
                    //voucher inserted
                    else if (text.StartsWith("GP RX<= 67\r") || text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " FF 67"))
                        sasText = "70";
                    //ticket txfr complete
                    else if (voucherCheckBox.Checked && (text.StartsWith("GP RX<= 68\r") || text.StartsWith("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " FF 68")))
                        sasText = "71 01 FF";
                    //redeem ticket
                    else if (text.Contains("LP RX<= " + Int16.Parse(sasAddressTextBox.Text).ToString("X2") + " 70 10") && voucherCheckBox.Checked)
                        try
                        { //              Type                                        Amount              Parsing Code        Validation Data
                            //               ||                                           ||                         ||             ||
                            //sasText = voucherComboBox.Text.Substring(0, 2) + voucherTextBox.Text.PadLeft(10, '0') + "00" + text.Substring(38, 26).Replace(" ", "");
                            sasText = voucherComboBox.Text.Substring(0, 2) + voucherTextBox.Text.PadLeft(10, '0') + text.Substring(35, 29).Replace(" ", "");
                            //      Redeem          Lenght of...            ...following data   
                            //        ||              ||                            ||
                            sasText = 71 + (sasText.Length / 2).ToString("X2") + sasText;
                            sasText = stringToSAS(sasText, sasText.Length / 2);
                        }
                        catch { }//do nothing
                            
                    //send sas command 
                    if (sasText != string.Empty)
                    {
                        sasCommPort.TxLPCommand(ConvertMe.StringCommandToByteArray(sasText), sasCommPort.SasAddress.ToString());
                        if (showSasTxCheckBox.Checked)
                        {
                            //show transmitted sas message
                            sasText = ConvertMe.ByteArrayCommandToString(sasCommPort.PrepareTxLPCommand(ConvertMe.StringCommandToByteArray(sasText)));
                            sasText = "TX=> " + sasText + "\n";
                            SetText(sasText);
                        }
                    }
                } 
            }
        }
        /// <summary>
        /// Writes to the pad text box
        /// </summary>
        /// <param name="text">Text to write</param>
        public void setPadText(string text)
        {
            string unknownEventTxt = @"UNKNOWN\4294967295:1536";
            if (this.padTextBox.InvokeRequired)
            {
                SetTextCallback d = new SetTextCallback(setPadText);
                this.Invoke(d, new object[] { text });
            }
            else if(!text.Contains(unknownEventTxt))
            {
                // check if lines should be removed
                if (serialCleanupCheckBox.Checked && padTextBox.Lines.Length >= 1000)
                {
                    TextBoxCleanup(padTextBox);
                    padMark = 0;
                }
                this.padTextBox.AppendText(text);
                this.padTextBox.ScrollToCaret();
            }
        }
        /// <summary>
        /// Listen to the PAD serial port
        /// </summary>
        /// <param name="sender">Original sender object</param>
        /// <param name="e">Event Arguments</param>
        private void port_Listener(object sender, EventArgs e)
        {
            string portName = ((SerialPort)sender).PortName;
            try
            {
                if (port[portName].BytesToRead > 0)
                {
                    //Thread.Sleep(50);
                    Thread.Sleep(100);
                    string text = port[portName].ReadExisting();
                    if (port.Count > 1)
                        setPadText(portName + ": " + text.Replace("\n", string.Empty).Replace("\r", "\r\n"));
                    else
                        setPadText(text.Replace("\n", string.Empty).Replace("\r", "\r\n"));
                }
            }
            catch
            {
                try
                {
                    padTextBox.AppendText(portName + ":" + " COULD NOT READ BYTES\r\n");
                    padTextBox.ScrollToCaret();
                }
                catch { }
            }
        }
                
        /// <summary>
        /// Writes pad data to a file not currently implemented
        /// </summary>
        /// <param name="io">Text to write</param>
        /// <param name="name">File Name</param>
        public void write_to_file(string io, string name)
        {
            FileStream my_file = new FileStream("C:\\" + name + ".txt", FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter my_writer = new StreamWriter(my_file);
            my_writer.WriteLine(io);
            my_writer.Close();

        }
        /// <summary>
        /// Gets the IP address of the connected EGM.
        /// </summary>
        /// <returns>String value of the IP address.</returns>
        private string GetIP()
        {
            string strHostName = "";
            strHostName = System.Net.Dns.GetHostName();
            IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
            IPAddress[] addr = ipEntry.AddressList;
            for (int i = 0; i < addr.Length; i++)
            {
                if (addr[i].AddressFamily.ToString() == "InterNetwork")
                    return addr[i].ToString();
            }
            return addr[addr.Length - 1].ToString();
        }
        private string sendCustomMQL(string customCommand)
        {
            string queryresults;
            MQLServiceService MQLService = new MQLServiceService();
            string MQLContextString = "set context user \"" + userName + "\" password \"" + password + "\"; ";
            //try
            //{
                queryresults = MQLService.executeMQL(MQLContextString + customCommand);
            //}
            //catch (Exception mqlException)
            //{
            //    return mqlException.ToString();
            //}
            return queryresults;
        }
        /// <summary>
        /// Sends G2S progressive and/or playerContext data at an interval
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void timer2_Tick(object sender, EventArgs e)
        {
            //send periodic sas message
            if (isEnabled && sas_periodic_msg != "")
            {
                try
                {
                    string sasTxText = sas_periodic_msg;
                    // use address 0 for progressive broadcasts
                    /*if (sasTxText.StartsWith("80") || sasTxText.StartsWith("86") || sasTxText.StartsWith("7A"))
                        sasCommPort.TxLPCommand(ConvertMe.StringCommandToByteArray(sasTxText), "0");
                    else*/
                        sasCommPort.TxLPCommand(ConvertMe.StringCommandToByteArray(sasTxText), sasAddressTextBox.Text);
                    if (showSasTxCheckBox.Checked)
                    {
                        sasTxText = ConvertMe.ByteArrayCommandToString(sasCommPort.PrepareTxLPCommand(ConvertMe.StringCommandToByteArray(sasTxText)));
                        sasTxText = "TX=> " + sasTxText + "\n";
                        SetText(sasTxText);
                    }
                }
                catch (Exception ex)
                {
                    
                }
            }
            //send g2s progressive message
            else if (ConnectedEGMsListView.SelectedItems.Count > 0 && ConnectedEGMsListView.SelectedItems[0].SubItems[3].Text != "offLine")
                try
                {
                    string egmId = ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text;
                    if (ProgressiveCheckBox.Checked)
                    {
                        string progressiveDeviceId = "1";
                        string smsg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                            "<g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\" xmlns:igtPC=\"http://g2s.igt.com/playerContext/v1.0.0\">" +
                            "<g2s:g2sBody g2s:hostId=\"" + host[ConnectedEGMsListView.Items[0].SubItems[0].Text].hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ssZ") + "\">";
                        smsg += this.responses["setProgressiveValue"].Insert(this.responses["setProgressiveValue"].IndexOf(">"), " g2s:commandId=\"" + (++host[ConnectedEGMsListView.Items[0].SubItems[0].Text].hostCommandId[egmId]).ToString() + "\" g2s:dateTime=\"" + DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ssZ") + "\" g2s:deviceId=\"" + progressiveDeviceId + "\" g2s:sessionId=\"" + (++host[ConnectedEGMsListView.Items[0].SubItems[0].Text].hostSessionId).ToString() + "\" g2s:sessionMore=\"false\" g2s:sessionRetry=\"false\" g2s:sessionType=\"G2S_request\"");
                        smsg += "</g2s:g2sBody></g2s:g2sMessage>";

                        // update the progValueSeq
                        if (smsg.Contains("varProgValueSeq"))
                            updateProgValueSeq();

                        smsg = replaceVariables(smsg);

                        host[ConnectedEGMsListView.Items[0].SubItems[0].Text].clientSendRequest("progressive", "setProgressiveValue", host[ConnectedEGMsListView.Items[0].SubItems[0].Text].hostCommandId[egmId].ToString(), host[ConnectedEGMsListView.Items[0].SubItems[0].Text].hostSessionId.ToString(), smsg);
                    }
                    if (PlayerContextCheckBox.Checked)
                    {
                        string smsg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                            "<g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\" xmlns:igtPC=\"http://g2s.igt.com/playerContext/v1.0.0\">" +
                            "<g2s:g2sBody g2s:hostId=\"" + host[ConnectedEGMsListView.Items[0].SubItems[0].Text].hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ssZ") + "\">";

                        smsg += "<igtPC:playerContext g2s:deviceId=\"1\" g2s:dateTime=\"" + DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ssZ") + "\" g2s:commandId=\"" + (++host[ConnectedEGMsListView.Items[0].SubItems[0].Text].hostCommandId[egmId]).ToString() + "\" g2s:sessionId=\"" + (++host[ConnectedEGMsListView.Items[0].SubItems[0].Text].hostSessionId).ToString() + "\" g2s:sessionMore=\"false\" g2s:sessionRetry=\"false\" g2s:sessionType=\"G2S_request\">" +
                                "<igtPC:playerContextHeartbeat/></igtPC:playerContext>" +
                                "</g2s:g2sBody></g2s:g2sMessage>";

                        host[ConnectedEGMsListView.Items[0].SubItems[0].Text].clientSendRequest("playerContext", "playerContextHeartbeat", host[ConnectedEGMsListView.Items[0].SubItems[0].Text].hostCommandId[egmId].ToString(), host[ConnectedEGMsListView.Items[0].SubItems[0].Text].hostSessionId.ToString(), smsg);
                    }
                }
                catch (WebException)
                {
                    ConnectedEGMsListView.SelectedItems[0].SubItems[3].Text = "offLine";
                }
                catch (Exception t2e)
                {
                    if (g2sExceptionCheckBox.Checked)
                    {
                        setPadText(t2e.ToString());
                    }
                }
        }

        /// <summary>
        /// Runs currently selected test trial.
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void timer1_Tick(object sender, EventArgs e)
        {
            SelectTestTrial:
            // Stop timer 1 to prevent going to next trial before current one if finished
            timer1.Enabled = false;
            string testType;
            string testTrial;
            string input1;
            string input2;
            string input3;
            string input4;
            string text = sasTextBox.Text;
            string lastRxRecieved = string.Empty;
            string previousRxRecieved1 = string.Empty;
            string previousRxRecieved2 = string.Empty;
            testPassed = false;
            setupTrial = false;
            bool passOnFailure = false;
            int retries;
            int goBack;

            // select Current Test trial
            if (selectedTrial < listView1.Items.Count)
                listView1.Items[selectedTrial].Selected = true;
            else
                listView1.Items[listView1.Items.Count - 1].Selected = true;
            
            // check if TSR currently running inside a loop
            if (loopList.Count > 0)
            {
                for (int i = loopList.Count - 1; i >= 0; i--)
                {
                    if (selectedTrial > loopList.Values[i])
                    {
                        loopList.RemoveAt(i);
                    }
                }
            }

            // get test type
            testType = listView1.SelectedItems[0].SubItems[2].Text.ToUpper();
            if (testType.Contains("!"))
            {
                testType = testType.Replace("!", "");
                passOnFailure = true;
            }
            // scroll list view to selected item
            listView1.SelectedItems[0].EnsureVisible();
            listView1.Refresh();

            testTrial = listView1.SelectedItems[0].SubItems[1].Text;
         
            // update progressBar
            progressBar1.Value = (100 * selectedTrial) / listView1.Items.Count;

            //log test item
            using (System.IO.StreamWriter tw = System.IO.File.AppendText(testFile))
            {
                tw.WriteLine(suggestedFileName + "." + myWorksheet.Name + "." + testTrial + " started at: " + DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss.fff tt"));
            }

            //skip trial?
            if (listView1.SelectedItems[0].SubItems[0].Text == "SKIP")
            {
                selectedTrial++;
                timer1.Enabled = true;
            }
            //stop on this trial?
            else if (listView1.SelectedItems[0].SubItems[0].Text == "STOP HERE")
            {
                timer1.Enabled = true;
                button3_Click("STOP HERE", e);
                //listView1.SelectedItems[0].SubItems[0].Text = "Test Paused";
                //listView1.SelectedItems[0].BackColor = Color.Silver;
            }
            // check if trial number is blank - then test has been completed.
            else if (testTrial == "" || testTrial == "END")
            {
                timer1.Enabled = false;
                if (warningSoundsCheckBox.Checked == true)
                    warningSound[3].Play();

                //save test results
                string testResults = getTestResults();
                listView1.Items[0].SubItems[8].Text += "\r\n" + testResults;

                if (listView1.Items[0].SubItems[2].Text == "TITLE")
                {
                    string cellRange = "H2";
                    List<string> titleData = new List<string>();
                    titleData.Add(listView1.Items[0].SubItems[8].Text);
                    updateExcelData(cellRange, cellRange, titleData);
                }

                selectedTrial = 0;
                button3.Text = "Start Auto Test";
                progressBar1.Value = 100;
                button6.Enabled = true;
                sheetsComboBox.Enabled = true;
                saveAsToolStripButton.Enabled = true;
                //add anayltics entry for completed testscript[sheet]

                    FileInfo thisFileInfo = new FileInfo(testScriptLabel.Text);
                try
                {
                    AnalyticsSession.AddEntry(EntryType.EVENT, "Script Completed", thisFileInfo.Name + "[" + sheetsComboBox.Text + "]");
                }
                catch
                { 
                }
                if (!commandLineQuit)
                    if (MessageBox.Show(testResults, "Test Completed - Save Results?", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        SaveResults();
                    }
                startTime = DateTime.MinValue;

                if (commandLineQuit)
                {
                    this.Close();
                }
            }

            //run the current trial
            else
            {
                // get number of retry attempts before moving forward
                if (listView1.SelectedItems[0].SubItems[10].Text == "")
                    retries = 0;
                else
                {
                    Int32.TryParse(replaceVariables(listView1.SelectedItems[0].SubItems[10].Text), out retries);
                    if (listView1.SelectedItems[0].SubItems[9].Text != "")
                        try
                        {
                            retryCount = Int32.Parse(listView1.SelectedItems[0].SubItems[9].Text);
                        }
                        catch
                        {
                            MessageBox.Show("Invalid Integer Value - Retries or Debug2");
                        }
                    else
                        retryCount = 0;
                }
                //get test inputs
                input1 = listView1.SelectedItems[0].SubItems[4].Text;
                input2 = listView1.SelectedItems[0].SubItems[5].Text;
                input3 = listView1.SelectedItems[0].SubItems[6].Text;
                input4 = listView1.SelectedItems[0].SubItems[7].Text;
                #region Test Types
                switch (testType)
                {

                    #region <TITLE> test case
                    case "TITLE":
                        setupTrial = true;
                        Form2 input = new Form2();
                        input.MyParentForm = this;
                        string tester = Properties.Settings.Default.UserName;
                        if (autoRun)
                            tester = Environment.UserName;
                        input.textBox1.Text = tester;
                        input.textBox5.Text = DateTime.Now.ToString("MM/dd/yyyy");//DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ssZ")

                        if (autoRun || input.ShowDialog() == DialogResult.OK)
                            try
                            {
                                if (tester == "")
                                    tester = input.textBox1.Text;
                                string ai = input.textBox2.Text;
                                string gi = input.textBox3.Text;
                                string desc = input.textBox4.Text;
                                string date = input.textBox5.Text;
                                string version = TSR_Version;
                                Properties.Settings.Default.UserName = input.textBox1.Text;

                                setupTrial = storeVariables("TITLE.Tester,TITLE.AI,TITLE.GI,TITLE.Description,TITLE.Date,TITLE.Version",
                                tester + "\n" + ai + "\n" + gi + "\n" + desc + "\n" + date + "\n" + version, "\n");

                                listView1.SelectedItems[0].SubItems[8].Text = "Tested By: " + tester + '\n'
                                                                            + "AI: " + ai + '\n'
                                                                            + "GI: " + gi + '\n'
                                                                            + "Description: " + desc + '\n'
                                                                            + "Date: " + date + '\n'
                                                                            + "TSR Version: " + version;

                            }
                            catch (Exception ttlexcpt)
                            {
                                setupTrial = false;
                                listView1.SelectedItems[0].SubItems[8].Text = ttlexcpt.ToString();
                            }
                        break;
                    #endregion
                    #region <VERIFY SETTINGS> Test Case
                    case "VERIFY SETTINGS":
                        try
                        {
                            setupTrial = true;
                            string[] settings = replaceVariables(input1).Split(',');
                            listView1.SelectedItems[0].SubItems[8].Text = "";
                            foreach (string item in settings)
                            {
                                switch (item)
                                {
                                    case "PAD":
                                        if (padEtherCheckBox.Checked && padIpsComboBox.Text != "127.0.0.1")
                                        {
                                            //Do Nothing
                                        }
                                        else if (padConnectButton.Enabled && !padEtherCheckBox.Checked && padIpsComboBox.Text != "127.0.0.1")
                                        {
                                            padEtherCheckBox.Checked = true;
                                        }
                                        else if (padConnectButton.Enabled)
                                        {
                                            setupTrial = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "PAD commport is not connected and/or there is no ipAddress entered\r\n";
                                        }
                                        break;
                                    case "SAS":
                                        if (sasConnectButton.Enabled)
                                        {
                                            setupTrial = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "SAS commport is not connected\r\n";
                                        }
                                        break;
                                    case "AUDIBLE_WARNINGS":
                                        warningSoundsCheckBox.Checked = true;
                                        break;
                                    case "!AUDIBLE_WARNINGS":
                                        warningSoundsCheckBox.Checked = false;
                                        break;
                                    case "STOP_ON_FAILURE":
                                        if (!StopBox.Checked)
                                        {
                                            StopBox.Checked = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += "Stop On Failure was not checked\r\n";
                                        }
                                        break;
                                    case "!STOP_ON_FAILURE":
                                        if (StopBox.Checked)
                                        {
                                            StopBox.Checked = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "Stop On Failure was checked\r\n";
                                        }
                                        break;
                                    case "ETHER_PAD":
                                        if (!padEtherCheckBox.Checked)
                                            padEtherCheckBox.Checked = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += "EtherPAD checkbox is checked\r\n";
                                        break;
                                    case "!ETHER_PAD":
                                        if (padEtherCheckBox.Checked)
                                            padEtherCheckBox.Checked = false;
                                        listView1.SelectedItems[0].SubItems[8].Text += "EtherPAD checkbox is unchecked\r\n";
                                        break;
                                    case "LOG_EVENTS":
                                        eventLoggerCheckBox.Checked = true;
                                        break;
                                    case "!LOG_EVENTS":
                                        eventLoggerCheckBox.Checked = false;
                                        break;
                                    case "SERIAL_CLEANUP":
                                        if (!serialCleanupCheckBox.Checked)
                                        {
                                            serialCleanupCheckBox.Checked = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += "Serial Cleanup was not checked\r\n";
                                        }
                                        break;
                                    case "!SERIAL_CLEANUP":
                                        if (serialCleanupCheckBox.Checked)
                                        {
                                            serialCleanupCheckBox.Checked = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "Serial Cleanup was checked\r\n";
                                        }
                                        break;
                                    case "ECHO_ENABLED":
                                        echoCheckBox.Checked = true;
                                        break;
                                    case "!ECHO_ENABLED":
                                        echoCheckBox.Checked = false;
                                        break;
                                    case "AUTO_REPLY":
                                        if (!SasAutoCheckBox.Checked)
                                        {
                                            SasAutoCheckBox.Checked = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += "SAS auto reply was not checked\r\n";
                                        }
                                        break;
                                    case "!AUTO_REPLY":
                                        if (SasAutoCheckBox.Checked)
                                        {
                                            SasAutoCheckBox.Checked = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "SAS auto reply was checked\r\n";
                                        }
                                        break;
                                    case "SHOW_TX":
                                        if (!showSasTxCheckBox.Checked)
                                        {
                                            showSasTxCheckBox.Checked = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += "SAS Show Tx was not checked\r\n";
                                        }
                                        break;
                                    case "!SHOW_TX":
                                        if (showSasTxCheckBox.Checked)
                                        {
                                            showSasTxCheckBox.Checked = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "SAS Show Tx was checked\r\n";
                                        }
                                        break;
                                    case "RDM_VOUCHERS":
                                        if (!voucherCheckBox.Checked)
                                        {
                                            voucherCheckBox.Checked = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += "Rdm Vouchers was not checked\r\n";
                                        }
                                        break;
                                    case "!RDM_VOUCHERS":
                                        if (voucherCheckBox.Checked)
                                        {
                                            voucherCheckBox.Checked = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "Rdm Vouchers was checked\r\n";
                                        }
                                        break;
                                    case "G2S_CLEANUP":
                                        if (!g2sCleanupCheckBox.Checked)
                                        {
                                            g2sCleanupCheckBox.Checked = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += "G2S Cleanup was not checked\r\n";
                                        }
                                        break;
                                    case "!G2S_CLEANUP":
                                        if (g2sCleanupCheckBox.Checked)
                                        {
                                            g2sCleanupCheckBox.Checked = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "G2S Cleanup was checked\r\n";
                                        }
                                        break;
                                    case "VALIDATE_CMD_IDS":
                                        if (!validCommandIdCheckBox.Checked)
                                        {
                                            validCommandIdCheckBox.Checked = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += "G2S Validate Cmd Id's was not checked\r\n";
                                        }
                                        break;
                                    case "!VALIDATE_CMD_IDS":
                                        if (validCommandIdCheckBox.Checked)
                                        {
                                            validCommandIdCheckBox.Checked = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "G2S Validate Cmd Id's was checked\r\n";
                                        }
                                        break;
                                    case "SORT_ATTRIBUTES":
                                        if (!alphaCheckBox.Checked)
                                        {
                                            alphaCheckBox.Checked = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += "G2S Sort Attributes was not checked\r\n";
                                        }
                                        break;
                                    case "!SORT_ATTRIBUTES":
                                        if (alphaCheckBox.Checked)
                                        {
                                            alphaCheckBox.Checked = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "G2S Sort Attributes was checked\r\n";
                                        }
                                        break;
                                    case "PLAYER_CONTEXT":
                                        if (!PlayerContextCheckBox.Checked)
                                        {
                                            PlayerContextCheckBox.Checked = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += "Player Context was not checked\r\n";
                                        }
                                        break;
                                    case "!PLAYER_CONTEXT":
                                        if (PlayerContextCheckBox.Checked)
                                        {
                                            PlayerContextCheckBox.Checked = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "Player Context was checked\r\n";
                                        }
                                        break;
                                    case "PROGRESSIVE":
                                        if (!ProgressiveCheckBox.Checked)
                                        {
                                            ProgressiveCheckBox.Checked = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += "Progressive was not checked\r\n";
                                        }
                                        break;
                                    case "!PROGRESSIVE":
                                        if (ProgressiveCheckBox.Checked)
                                        {
                                            ProgressiveCheckBox.Checked = false;
                                            listView1.SelectedItems[0].SubItems[8].Text += "Progressive was checked\r\n";
                                        }
                                        break;
                                    default:
                                        if (item.StartsWith("VOUCHER_AMOUNT("))
                                        {
                                            string vAmount = item.Replace("VOUCHER_AMOUNT(", "").Trim(')');
                                            voucherTextBox.Text = vAmount;
                                        }
                                        else if (item.StartsWith("VOUCHER_TYPE("))
                                        {
                                            string vType = item.Replace("VOUCHER_TYPE(", "").Trim(')');
                                            voucherComboBox.Text = vType;
                                        }
                                        break;
                                }
                            }
                            if (!setupTrial)
                                StopBox.Checked = true;
                        }
                        catch (Exception ex)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = ex.ToString();
                            setupTrial = false;
                            StopBox.Checked = true;
                        }
                        break;
                    #endregion
                    case "EXCEL SAVE AS":
                            string sFile = replaceVariables(input1);
                            string dFile = replaceVariables(input2);
                            object ffo;
                            if (dFile.EndsWith("csv"))
                                ffo = Excel.XlFileFormat.xlCSV;
                            else if (dFile.EndsWith("txt"))
                                ffo = Excel.XlFileFormat.xlUnicodeText;
                            else
                                ffo = Type.Missing;

                            if (sFile.EndsWith(".xlsx") || sFile.EndsWith(".xls"))
                            {
                                Excel.Application excelApp = null;
                                excelApp = new Excel.Application();
                                try
                                {
                                    Excel.Workbook wbook = excelApp.Workbooks.Open(sFile, 0, false, 5, "", "", true, Excel.XlPlatform.xlWindows, "\t,", false, false, 0, false, false, false);
                                    wbook.SaveAs(dFile, ffo, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Excel.XlSaveAsAccessMode.xlNoChange, Type.Missing, true, Type.Missing, Type.Missing, Type.Missing);
                                    wbook.Close(false, "", true);
                                    excelApp.Quit();
                                    setupTrial = true;
                                }
                                catch (Exception saEx)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = saEx.ToString();
                                    excelApp.Quit();
                                }
                            }


                        break;
                    case "SAVE RESULTS":
                        try
                        {
                            string excelFileName = "";
                            string g2sLogName = "";
                            string padLogName = "";
                            string sasLogName = "";
                            // initialize debug
                            setupTrial = true;
                            listView1.SelectedItems[0].SubItems[8].Text = "No results were saved saved.";
                            //save excel results
                            if (input1 != "")
                            {
                                excelFileName = replaceVariables(input1);
                                if (excelFileName.Contains(".xl"))
                                {
                                    if (File.Exists(excelFileName))
                                    {
                                        //delete the file if it exists
                                        try
                                        {
                                            File.Delete(excelFileName);
                                        }
                                        catch (IOException)
                                        {
                                            //rename the file if it exists
                                            listView1.SelectedItems[0].SubItems[8].Text = "File Could not be deleted, renaming...\r\n";
                                            FileInfo fInfo = new FileInfo(excelFileName);
                                            string extension = fInfo.Extension;
                                            excelFileName = excelFileName.Replace(extension, "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + extension);
                                        }
                                    }
                                    //myExcelApp.ActiveWorkbook.SaveCopyAs(excelFileName);
                                    myWorkbook.SaveCopyAs(excelFileName);
                                    listView1.SelectedItems[0].SubItems[8].Text += excelFileName + " was saved.\r\n";
                                }
                            }
                            //save g2s messages log
                            if (input2 != "" && G2SMessagesListView.Items.Count > 0)
                            {
                                g2sLogName = replaceVariables(input2);
                                FileStream myFileStream = new FileStream(g2sLogName, FileMode.OpenOrCreate, FileAccess.Write);
                                StreamWriter myWriter = new StreamWriter(myFileStream);
                                this.Cursor = Cursors.WaitCursor;
                                int messageCount = Math.Min(G2SMessagesListView.Items.Count, 9999);
                                for (int i = 0; i < messageCount; i++)
                                {
                                    string msgTag = G2SMessagesListView.Items[i].Tag.ToString().Replace("\n", "");
                                    myWriter.WriteLine(msgTag);
                                }
                                this.Cursor = Cursors.Arrow;
                                myWriter.Close();
                                myFileStream.Close();
                                listView1.SelectedItems[0].SubItems[8].Text += g2sLogName + " was saved.\r\n";
                            }
                            //save pad log
                            if (input3 != "")
                            {
                                //button3.Text = "Cancel";
                                padLogName = replaceVariables(input3);
                                FileStream myFileStream = new FileStream(padLogName, FileMode.OpenOrCreate, FileAccess.Write);
                                StreamWriter myWriter = new StreamWriter(myFileStream);
                                this.Cursor = Cursors.WaitCursor;
                                int lineCount = Math.Min(padTextBox.Lines.Length, 9999);
                                for (int i = 0; i < lineCount; i++)
                                {
                                    myWriter.WriteLine(padTextBox.Lines[i]);
                                    //Thread.Sleep(10);
                                }
                                this.Cursor = Cursors.Arrow;
                                myWriter.Close();
                                myFileStream.Close();
                                listView1.SelectedItems[0].SubItems[8].Text += padLogName + " was saved.\r\n";
                            }
                            //save sas log
                            if (input4 != "")
                            {
                                sasLogName = replaceVariables(input4); 
                                FileStream myFileStream = new FileStream(sasLogName, FileMode.OpenOrCreate, FileAccess.Write);
                                StreamWriter myWriter = new StreamWriter(myFileStream);
                                this.Cursor = Cursors.WaitCursor;
                                for (int i = 0; i < sasTextBox.Lines.Length; i++)
                                {
                                    myWriter.WriteLine(sasTextBox.Lines[i]);
                                }
                                this.Cursor = Cursors.Arrow;
                                myWriter.Close();
                                myFileStream.Close();
                                listView1.SelectedItems[0].SubItems[8].Text += sasLogName + " was saved.";
                            }

                        }
                        catch (Exception saveException)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = saveException.ToString();
                            setupTrial = false;
                        }
                        break;
                    #region <NOTIFY> Test Case
                    case "NOTIFY":
                        // create mail message object
                        string resFileName = Application.StartupPath + "\\temp\\resultsAttachment.xlsx";
                        try
                        {
                            setupTrial = true;
                            //string fileName = @"c:\temp\resultsAttachment.xlsx";
                            MailMessage mail = new MailMessage();
                            mail.From = new MailAddress("TSR_Notification@igt.com");
                            string[] recipients = replaceVariables(input1).Split(';');
                            if (commandLineNotifier != "")
                                recipients = commandLineNotifier.Split(';');
                            foreach (string emailToAdd in recipients)
                                mail.To.Add(emailToAdd);
                            mail.Subject = replaceVariables(input2);
                            mail.Body = replaceVariables(input3);// +getTestResults();
                            //attachement
                            if (input4.Contains("Attachment") || commandLineNotifier != "")
                            {
                                myExcelApp.ActiveWorkbook.SaveCopyAs(resFileName);
                                Attachment testResults = new Attachment(resFileName);
                                mail.Attachments.Add(testResults);
                                //File.Delete(fileName);
                            }
                            //mail.IsBodyHtml = true;
                            // and then send the mail
                            SmtpClient client = new SmtpClient("rnosmtp01.is.ad.igt.com"); // put smtp host you will use here 
                            client.Send(mail);
                            //cleanup
                            mail.Dispose();
                            if(File.Exists(resFileName))
                                File.Delete(resFileName);
                        }
                        catch (Exception ex)
                        {
                            setupTrial = false;
                            if (File.Exists(resFileName))
                                File.Delete(resFileName);
                            listView1.SelectedItems[0].SubItems[8].Text = ex.ToString();
                        }
                        break;
                    #endregion
                    #region <PROMPT> Test Case
                    case "PROMPT":

                        // put code in for form1
                        setupTrial = true;
                        Form1 prompt = new Form1();
                        prompt.MyParentForm = this;
                        prompt.button1.Visible = true;
                        prompt.button2.Visible = false;
                        prompt.button3.Visible = false;
                        prompt.ControlBox = true;
                        prompt.Text = "Instructions";
                        if (input2 != "")
                            prompt.Text = replaceVariables(input2);
                        prompt.textBox1.Text = replaceVariables(input1).Replace("\n", "\r\n");
                        prompt.TopMost = true;
                        if (input3 == "ShowDialog()")
                        {
                            if (prompt.ShowDialog() == DialogResult.OK) { }
                        }
                        else
                        {
                            prompt.button1.Text = "CONTINUE";
                            //prompt.Location = new Point(this.Location.X + this.Width - 3 * prompt.Width / 2, this.Location.Y + this.Height - 3 * prompt.Height / 2);
                            prompt.Location = new Point(this.Width / 2 - prompt.Width / 2 + this.Location.X, this.Height / 2 - prompt.Height / 2 + this.Location.Y);
                            prompt.StartPosition = FormStartPosition.Manual;
                            prompt.Show();
                            //timer1.Enabled = true;
                            button3.Enabled = true;
                            //button3_Click("PROMPT", e);
                            button3.Text = "Continue Test";
                            goto SETUPTRIAL;
                        }

                        break;
                    #endregion
                    case "PROMPT IMAGE":
                        try
                        {
                            string original = replaceVariables(input1);
                            string cDelim = ";";
                            if (input3 != "")
                            {
                                cDelim = replaceVariables(input3);
                            }
                            //update form title/text
                            PictureForm imgForm = new PictureForm();
                            if (input2 == "")
                            {
                                FileInfo ofi = new FileInfo(original);
                                imgForm.Text = ofi.Name;
                            }
                            else
                            {
                                imgForm.Text = replaceVariables(input2);
                            }
                            //load the image
                            Bitmap bmpOrig = new Bitmap(original);
                            imgForm.pictureBox1.Size = bmpOrig.Size;
                            imgForm.pictureBox1.Image = bmpOrig;
                            // get the width and height of the image.
                            imgForm.whTextBox.Text = imgForm.pictureBox1.Image.Width.ToString() + "x" + imgForm.pictureBox1.Image.Height.ToString();
                            if (imgForm.ShowDialog() == DialogResult.Cancel)
                            {
                                setupTrial = true;
                            }
                            else if (imgForm.DialogResult == DialogResult.No)
                            {
                                testPassed = false;
                            }
                            else if (imgForm.DialogResult == DialogResult.OK)
                            {
                                if (input4 != "")
                                {
                                    setupTrial = storeVariables(input4, imgForm.dataTextBox.Text, cDelim);
                                }
                                else
                                    testPassed = true;
                            }
                            //cleanup-teardown
                            bmpOrig.Dispose();
                            
                        }
                        catch(Exception pie)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = pie.ToString();
                        }
                        break;
                    case "PROMPT SELECT":
                 
                        FindForm comboSelect = new FindForm();
                        comboSelect.MyParentForm = this;
                        comboSelect.findPrevButton.Visible = false;
                        comboSelect.closeButton.Visible = false;
                        comboSelect.findNextButton.Text = "OK";
                        comboSelect.findWhatLabel.Visible = false;
                        comboSelect.Text = "User Selection";
                        comboSelect.tabControl1.TabPages[0].Text = "Select A Value";
                        
                        // get the delimter for the combo box
                        string comboDelim = ",";
                        if (input3 != "")
                            comboDelim = replaceVariables(input3);

                        // get the text to display on tab page
                        if (input4 != "")
                            comboSelect.tabControl1.TabPages[0].Text = replaceVariables(input4);

                        // get the collection of values to be selected
                        string[] comboValues = replaceVariables(input1).Replace(comboDelim, ((char)167).ToString()).Split((char)167);
                        comboSelect.findComboBox.Items.AddRange(comboValues);
                        
                        // wait for ok button to be pressed
                        if (comboSelect.ShowDialog() == DialogResult.OK)
                        {
                            if (comboSelect.findComboBox.Text == "")
                                listView1.SelectedItems[0].SubItems[8].Text = "No Selection Was Made";
                            else
                                setupTrial = storeVariables(input2, comboSelect.findComboBox.Text, "");
                        }

                        break;
                    case "PROMPT CHECKBOX":
                        try
                        {
                            CheckBoxForm checkBoxForm = new CheckBoxForm();

                            // get the delimter for the combo box
                            string checkDelim = ",";
                            if (input3 != "")
                                checkDelim = replaceVariables(input3);

                            // get the collection of values to display
                            string[] checkValues = replaceVariables(input1).Replace(checkDelim, ((char)167).ToString()).Split((char)167);

                            checkBoxForm.tableLayoutPanel1.RowCount = 0;
                            checkBoxForm.tableLayoutPanel1.RowStyles.Clear();
                            for (int cb = 0; cb < checkValues.Length; cb++)
                            {
                                checkBoxForm.tableLayoutPanel1.RowCount++;
                                checkBoxForm.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
                                CheckBox box = new CheckBox();
                                box.Tag = cb.ToString();
                                box.Text = checkValues[cb];
                                box.AutoSize = true;
                                checkBoxForm.tableLayoutPanel1.Controls.Add(box, 0, cb);
                            }

                            checkBoxForm.tableLayoutPanel1.RowCount++;
                            checkBoxForm.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
                            Button button = new Button();
                            button.Size = new System.Drawing.Size(75, 23);
                            button.Text = "OK";
                            button.Anchor = AnchorStyles.None;
                            button.DialogResult = DialogResult.OK;
                            checkBoxForm.tableLayoutPanel1.Controls.Add(button, 0, checkBoxForm.tableLayoutPanel1.RowCount - 1);

                            if (checkBoxForm.ShowDialog() == DialogResult.OK)
                            {
                                string cbString = "";
                                foreach (System.Windows.Forms.Control c in checkBoxForm.tableLayoutPanel1.Controls)
                                {
                                    if (c is CheckBox)
                                        cbString += "," + ((CheckBox) c).Checked.ToString().ToLower();
                                }
                                if (cbString.Length > 1)
                                    cbString = cbString.Substring(1);

                                setupTrial = storeVariables(input2, cbString, "");
                            }
                        }
                        catch (Exception pce)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = pce.ToString();
                        }
                        break;
                    #region <PROMPT STORE> Test Case
                    case "PROMPT STORE":

                        Form1 store = new Form1();
                        store.MyParentForm = this;
                        store.button1.Visible = true;
                        store.button2.Visible = false;
                        store.button3.Visible = false;
                        store.Text = "User Input";
                        if (input4 != "")
                            store.Text = replaceVariables(input4);
                        store.textBox1.Text = replaceVariables(input1).Replace("\n", "\r\n");
                        store.textBox2.Visible = true;
                        if (store.ShowDialog() == DialogResult.OK)
                        {
                            string delim = replaceVariables(input3);
                            setupTrial = storeVariables(input2, store.textBox2.Text, delim);
                        }
                        break;
                    #endregion
                    #region <SCREEN CAPTURE> Test Case
                    case "SCREEN CAPTURE":
                        try
                        {
                            //get arguments
                            string scFile = replaceVariables(input1);
                            string scMonitor = replaceVariables(input2);
                            string scRectangle = replaceVariables(input3);
                            string scip = replaceVariables(input4);
                            
                            
                            // connect to egm
                            if (scip == "")
                                scip = padIpsComboBox.Text;
                            // connect to egm
                            IEgm egm;
                            egm = EgmFactory.GetEgm(scip, Application.StartupPath);
                            egm.FastConnectNoConfig = true;
                            egm.DisableEventServer(true);
                            egm.Connect();
                            // create image
                            System.Drawing.Image img;
                            IEgmImage screenShot = egm.Api.GetScreenEgmImage();
                            // crop the image
                            switch(scMonitor)
                            {
                                case "TOP":
                                    img = screenShot.TopScreen;
                                    break;
                                case "RAW":
                                    img = screenShot.RawImage;
                                    break;
                                case "BACK":
                                    //if (screenShot.IsMld)
                                        img = screenShot.MldBackLayer;
                                    //else
                                    //    img = screenShot.MainScreen;
                                    break;
                                case "FRONT":
                                    //if (screenShot.IsMld)
                                        img = screenShot.MldFrontLayer;
                                    //else
                                    //    img = screenShot.MainScreen;
                                    break;
                                case "DPP":
                                        img = screenShot.DppScreen;
                                    break;
                                default:
                                    img = screenShot.MainScreen;
                                    break;
                            }
                            //crop image with rectangle
                            if (scRectangle != "")
                            {
                                int rectX = 0;
                                int rectY = 0;
                                int rectWidth = img.Width;
                                int rectHeight = img.Height;
                                PixelFormat pxlFormat = new PixelFormat();
                                pxlFormat = img.PixelFormat;

                                if (scRectangle.Contains(","))
                                {
                                    string[] rectVals = scRectangle.Split(',');
                                    if (rectVals.Length > 0)
                                        rectX = Int32.Parse(rectVals[0].Trim());
                                    if (rectVals.Length > 1)
                                        rectY = Int32.Parse(rectVals[1].Trim());
                                    if (rectVals.Length > 2)
                                        rectWidth = Int32.Parse(rectVals[2].Trim());
                                    if (rectVals.Length > 3)
                                        rectHeight = Int32.Parse(rectVals[3].Trim());
                                    // calculate xy coordinates if less than 0 (pixels from the right/bottom).
                                    if (rectX < 0)
                                        rectX = img.Width + rectX;
                                    if (rectY < 0)
                                        rectY = img.Height + rectY;
                                    // ensure rectangle does not go outside the boundaries of the image
                                    if (rectX + rectWidth > img.Width)
                                        rectWidth = img.Width - rectX;
                                    if (rectY + rectHeight > img.Height)
                                        rectHeight = img.Height - rectY;

                                }

                                Rectangle cropArea = new Rectangle(rectX, rectY, rectWidth, rectHeight);
                                Bitmap bmpImage = new Bitmap(img);
                                Bitmap bmpCrop = bmpImage.Clone(cropArea, pxlFormat);
                                //Bitmap target = new Bitmap(bmpCrop.Width, bmpCrop.Height);
                                //Graphics g = Graphics.FromImage(target);
                                //g.DrawImage(bmpCrop, 0, 0);
                                //MessageBox.Show(g.TextContrast.ToString());
                                if (File.Exists(scFile))
                                    File.Delete(scFile);
                                //target.Save(scFile);
                                bmpCrop.Save(scFile);

                                bmpImage.Dispose();
                                bmpCrop.Dispose();
                                //target.Dispose();
                                //g.Dispose();
                            }
                            else
                            {
                                // delete the file if it already exists
                                if (File.Exists(scFile))
                                    File.Delete(scFile);
                                // save the image
                                img.Save(scFile);
                            }
                            // clean up
                            screenShot.Dispose();
                            img.Dispose();
                            egm.Disconnect();
                            setupTrial = true;
                            listView1.SelectedItems[0].SubItems[8].Text += "Saved image from " + scip + " to " + scFile + "\r\n";
                        }
                        catch (Exception sce)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = sce.ToString();
                            setupTrial = false;
                        }
                        break;
                    #endregion
                    case "CROP IMAGE":
                        try
                        {
                            string srcFileName = replaceVariables(input1);
                            string sRectangle = replaceVariables(input2);
                            string resultFileName = replaceVariables(input3);
                            //get the image from the source file
                            Image img = Image.FromFile(srcFileName);

                            if (sRectangle != "")
                            {
                                int rectX = 0;
                                int rectY = 0;
                                int rectWidth = img.Width;
                                int rectHeight = img.Height;
                                PixelFormat pxlFormat = new PixelFormat();
                                pxlFormat = img.PixelFormat;

                                if (sRectangle.Contains(","))
                                {
                                    string[] rectVals = sRectangle.Split(',');
                                    if (rectVals.Length > 0)
                                        rectX = Int32.Parse(rectVals[0].Trim());
                                    if (rectVals.Length > 1)
                                        rectY = Int32.Parse(rectVals[1].Trim());
                                    if (rectVals.Length > 2)
                                        rectWidth = Int32.Parse(rectVals[2].Trim());
                                    if (rectVals.Length > 3)
                                        rectHeight = Int32.Parse(rectVals[3].Trim());
                                    // calculate xy coordinates if less than 0 (pixels from the right/bottom).
                                    if (rectX < 0)
                                        rectX = img.Width + rectX;
                                    if (rectY < 0)
                                        rectY = img.Height + rectY;
                                    // ensure rectangle does not go outside the boundaries of the image
                                    if (rectX + rectWidth > img.Width)
                                        rectWidth = img.Width - rectX;
                                    if (rectY + rectHeight > img.Height)
                                        rectHeight = img.Height - rectY;

                                }

                                Rectangle cropArea = new Rectangle(rectX, rectY, rectWidth, rectHeight);
                                Bitmap bmpImage = new Bitmap(img);
                                Bitmap bmpCrop = bmpImage.Clone(cropArea, pxlFormat);
                                if (File.Exists(resultFileName))
                                    File.Delete(resultFileName);
                                bmpCrop.Save(resultFileName);
                                bmpImage.Dispose();
                                bmpCrop.Dispose();
                                img.Dispose();
                                setupTrial = true;
                                listView1.SelectedItems[0].SubItems[8].Text = resultFileName + " was successfully created.";
                            }
                            else
                            {
                                // delete the file if it already exists
                                if (File.Exists(resultFileName))
                                    File.Delete(resultFileName);
                                // save the image
                                img.Save(resultFileName);
                                setupTrial = true;
                                listView1.SelectedItems[0].SubItems[8].Text = resultFileName + " was successfully created.";
                            }
                        }
                        catch (Exception cie)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = cie.ToString();
                        }
                        break;
                    #region <Login> Test Case
                    case "LOGIN":
                        try
                        {
                            Login_Form login = new Login_Form();
                            //update userName
                            login.userTextBox.Text = Environment.UserName;
                            //update title
                            if (input1 != "")
                                login.Text = input1;
                            //show login form
                            if (login.ShowDialog() == DialogResult.OK)
                            {
                                //secPassword.Clear();
                                userName = login.userTextBox.Text;
                                password = login.passwordTextBox.Text;
                                //foreach (char c in password)
                                //    secPassword.AppendChar(c);
                                setupTrial = true;
                            }
                        }
                        catch (Exception le)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = le.ToString();
                            setupTrial = false;
                        }
                        break;
                    case "MATRIX MQL":
                        try
                        {
                            string mqlCommand = replaceVariables(input1).Trim();
                            string mqlDelim = replaceVariables(input3);
                            string queryresults = sendCustomMQL(mqlCommand);
                            setupTrial = storeVariables(input4, queryresults, mqlDelim);
                        }
                        catch (Exception MQLexception)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = MQLexception.ToString();
                            setupTrial = false;
                        }
                        break;
                    #endregion
                    #region <PROMPT VERIFY> Test Case
                    case "PROMPT VERIFY":

                        // put code in for form1
                        Form1 verify = new Form1();
                        verify.MyParentForm = this;
                        verify.button1.Visible = false;
                        verify.button2.Visible = true;
                        verify.button3.Visible = true;
                        verify.Text = "Verification";
                        if (input2 != "")
                            verify.Text = replaceVariables(input2);
                        verify.textBox1.Text = replaceVariables(input1).Replace("\n", "\r\n");
                        //update debug column to be able to see variable text
                        listView1.SelectedItems[0].SubItems[8].Text = verify.textBox1.Text;
                        verify.TopMost = true;

                        if (verify.ShowDialog() == DialogResult.Yes)
                        {
                            testPassed = true;
                        }
                        break;
                    #endregion

                    case "UTP BUTTON":
                        //setupTrial = true;
                        input1 = replaceVariables(input1);
                        input2 = replaceVariables(input2);
                        if (input2 == "")
                            input2 = padIpsComboBox.Text;
                        input3 = replaceVariables(input3);

                        string debug = "";
                        UTP utp = new UTP();
                        if (utp.Connect(input2, true, 5780, 3))
                        {
                            var enabledButtonPaths = new List<string>();
                            if (utp.Modules.Buttons.Enabled)
                            {
                                var oldGetButtonsCommand = new AutomationCommand("Buttons", "GetButtonInformation", null);
                                var newGetButtonsCommand = new AutomationCommand("Buttons", "GetAllButtons", null);
                                var buttonInfo = new List<string>();
                                try
                                {
                                    var buttonsResponse = utp.SendCommandGetResponse(oldGetButtonsCommand);
                                    buttonInfo = CommandHelper.GetParameterValues(buttonsResponse, "ButtonInformation");
                                }
                                catch (Exception brex)
                                {
                                    if (brex is ResponseNotFoundException || brex is ErrorResponseException)
                                    {
                                        var buttonsResponse = utp.SendCommandGetResponse(newGetButtonsCommand);
                                        buttonInfo = CommandHelper.GetParameterValues(buttonsResponse, "Button");
                                    }
                                    else
                                    {
                                        debug = brex.ToString();
                                        listView1.SelectedItems[0].SubItems[8].Text = debug;
                                        break;
                                    }
                                }

                                var enabledRegex = new Regex(@"<Enabled>(\w+)</Enabled>");
                                var visibleRegex = new Regex(@"<Visible>(\w+)</Visible>");
                                var nameRegex = new Regex(@"<Name>(\w+)</Name>");
                                var fullPathRegex = new Regex(@"<FullPath>([^<^>]+)</FullPath>");

                                foreach (var button in buttonInfo)
                                {
                                    var enabledMatch = enabledRegex.Match(button);
                                    if (enabledMatch.Success && enabledMatch.Value.ToLower().Contains("true"))
                                    {
                                        var visibleMatch = visibleRegex.Match(button);
                                        if (visibleMatch.Success && visibleMatch.Value.ToLower().Contains("true"))
                                        {

                                            var fullPathMatch = fullPathRegex.Match(button);
                                            if (fullPathMatch.Success)
                                                enabledButtonPaths.Add(fullPathMatch.Groups[1].Value);
                                            else
                                            {
                                                var nameMatch = nameRegex.Match(button);
                                                if (nameMatch.Success)
                                                    enabledButtonPaths.Add(nameMatch.Groups[1].Value);
                                            }
                                        }
                                    }
                                }

                                if (input1 != "")
                                {

                                    foreach (string buttonString in enabledButtonPaths)
                                    {
                                        if (buttonString.Contains(input1))
                                        {
                                            var oldPressButtonCmd = new AutomationCommand("Buttons", "PressButton", new List<AutomationParameter> { new AutomationParameter("ButtonName", buttonString) });
                                            var newPressButtonCmd = new AutomationCommand("Buttons", "PressButtonByPath", new List<AutomationParameter> { new AutomationParameter("ButtonFullPath", buttonString) });
                                            try
                                            {
                                                var response = utp.SendCommandGetResponse(oldPressButtonCmd);
                                                setupTrial = bool.TryParse(CommandHelper.GetParameterValues(response, "ButtonPressedResult")[0], out setupTrial);
                                            }
                                            catch(Exception pube)
                                            {
                                                if (pube is ErrorResponseException || pube is ResponseNotFoundException)
                                                {
                                                    var response = utp.SendCommandGetResponse(newPressButtonCmd);
                                                    setupTrial = bool.TryParse(CommandHelper.GetParameterValues(response, "ButtonPressedResult")[0], out setupTrial);
                                                }
                                                else
                                                {
                                                    debug = pube.ToString();
                                                    listView1.SelectedItems[0].SubItems[8].Text = debug;
                                                    break;
                                                }
                                            }
                                            var backButton = utp.Modules.GameRules.GetBackButtonInfo();
                                            utp.Modules.GameRules.PressGameRulesButton(backButton[0].FullPath);
                                            bool con = utp.Connected;
                                        }
                                    }
                                }
                                else
                                {
                                    debug = "";
                                    foreach (string path in enabledButtonPaths)
                                    {
                                        debug += "," + path;
                                    }
                                    if (debug.Length > 1)
                                        debug = debug.Substring(1);
                                }

                                if (input4 != "")
                                    setupTrial = storeVariables(input4, debug, ",");

                            }

                            utp.Disconnect();
                            listView1.SelectedItems[0].SubItems[8].Text = debug;
                        }

                        break;
                    #region <PAD SEND> Test Case
                    case "PAD SEND":
                        setupTrial = true;
                        try
                        {
                            input1 = replaceVariables(input1);
                            input2 = replaceVariables(input2);
                            string[] padEgms = replaceVariables(input3).Split(',');
                            string padDelim = replaceVariables(input4);
                            string padSocket = "";
                            foreach (string portName in padEgms)
                            {
                                if (padDelim == "")
                                    padDelim = ",";

                                else if (padDelim == "LineEnd")
                                {
                                    padDelim = "\n";
                                    input1 = input1.Replace("\r", "");
                                }

                                // check for specified port
                                if (portName == "")
                                {
                                    if (padEtherCheckBox.Checked)
                                    {
                                        //portName = padIpsComboBox.Text;
                                        padSocket = padIpsComboBox.Text + ":" + etherPadPortTextBox.Text;
                                    }
                                    else
                                        //portName = padCommComboBox.Text;
                                        padSocket = padCommComboBox.Text;
                                }
                                // check if an ip address
                                else if (portName.Contains("."))
                                {
                                    if (portName.Contains(":"))
                                    {
                                        padSocket = portName;
                                        string[] egmUriSegments = portName.Split(':');
                                        //portName = egmUriSegments[0];
                                        etherPadPortTextBox.Text = egmUriSegments[1];
                                        padIpsComboBox.Text = egmUriSegments[0];
                                    }
                                    else
                                    {
                                        padSocket = portName + ":" + etherPadPortTextBox.Text;
                                        padIpsComboBox.Text = portName;
                                    }
                                }
                                // add port if it doesn't exist
                                else if (!port.ContainsKey(padSocket))
                                {
                                    SerialPort sPort = new SerialPort();
                                    addPort(padSocket, sPort);
                                }

                                //if the current ip cannot be pinged fail the test
                                if (padEtherCheckBox.Checked && portName.Contains(".") && !padServer.pingSuccess(portName))
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = padIpsComboBox.Text + " could not be reached.";
                                    setupTrial = false;
                                    padServer.closeSocket(padSocket);
                                }
                                else if (padDelim == "Symbols")
                                {
                                    input1 = input1.Replace("\r", "").Replace("\n", ((char)167).ToString());
                                    string[] padArray = input1.Split((char)167);
                                    foreach (string pad in padArray)
                                    {
                                        string arg = pad;
                                        if (arg.Contains(";"))
                                            arg = arg.Substring(0, arg.IndexOf(';'));

                                        //Check for delay between sending commands
                                        if (arg.StartsWith("Delay(") || arg.StartsWith("delay("))
                                        {
                                            string delayValue = arg.Replace("Delay(", "").Replace("delay(", "").Replace(")", "");
                                            Thread.Sleep(Int32.Parse(delayValue));
                                        }
                                        //Send the command
                                        else
                                        {
                                            //send command via ethernet
                                            if (padEtherCheckBox.Checked && portName.Contains("."))
                                                setupTrial = padServer.padTcpSend(padSocket, arg.Trim() + "\r\n");
                                            //send command via serial port
                                            else
                                                port[padSocket].Write(arg.Trim() + "\r\n");
                                        }
                                    }
                                }
                                else
                                {
                                    if (File.Exists(input1))
                                    {
                                        StreamReader padScript = new StreamReader(input1);
                                        string line;
                                        while ((line = padScript.ReadLine()) != null)
                                        {
                                            string[] commands = line.Split(';');
                                            if (commands[0] != "")
                                                foreach(string c in commands)
                                                  padServer.timerCommands.Add(c); 
                                        }
                                        setupTrial = padServer.padTcpSend(padSocket, "sendingScript");
                                    }
                                    else
                                    {
                                        input1 = input1.Replace(padDelim, ((char)167).ToString());
                                        string[] padArray = input1.Split((char)167);
                                        int count = padArray.Length;
                                        int current = 0;
                                        foreach (string pad in padArray)
                                        {
                                            current++;
                                            progressBar1.Value = 100 * current / count;
                                            //Check for delay between sending commands
                                            if (pad.StartsWith("Delay(") || pad.StartsWith("delay("))
                                            {
                                                string delayValue = pad.Replace("Delay(", "").Replace("delay(", "").Replace(")", "");
                                                Thread.Sleep(Int32.Parse(delayValue));
                                            }
                                            //Send the command
                                            else
                                            {
                                                //send command via ethernet
                                                if (padEtherCheckBox.Checked && padSocket.Contains("."))
                                                {
                                                    setupTrial = padServer.padTcpSend(padSocket, pad + "\r\n");
                                                    if (pad == "reboot")
                                                        padServer.closeSocket(padSocket);
                                                }
                                                //send command via serial port
                                                else
                                                    port[padSocket].Write(pad + "\r\n");
                                            }
                                        }
                                    }
                                }
                                // if command 2 is populated send the next pad command
                                if (input2 != "")
                                {
                                    //send command via ethernet
                                    if (padEtherCheckBox.Checked && portName.Contains("."))
                                        setupTrial = padServer.padTcpSend(padSocket, replaceVariables(input2) + "\r\n");
                                    //send command via serial port
                                    else
                                        port[padSocket].Write(replaceVariables(input2) + "\r\n");
                                }
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = "The PAD commPort is closed.";
                            StopBox.Checked = true;
                        }
                        catch (Exception ex)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = ex.ToString();
                        }
                        break;
                    #endregion
                    #region <PAD STORE> Test Case
                    case "PAD STORE":
                        //get the index of the message to store
                        int x = 0;
                        //get the delimiter of the message data
                        string del = replaceVariables(input2);
                        // get the index of the originating command
                        string originalCommand = replaceVariables(input4);
                        if (originalCommand == "")
                            originalCommand = "0";
                        // get the outerText input3
                        string outerText = input3;

                        try
                        {
                            // line index to store
                            x = Int16.Parse(originalCommand);
                            string padResponse = padTextBox.Lines[padTextBox.Lines.Length - x - 2];
                            if (outerText != "")
                                padResponse = getInnerText(padResponse, outerText);
                            setupTrial = storeVariables(input1, padResponse, del);
                        }
                        catch
                        {

                            bool found = false;
                            int startingIndex = padTextBox.Lines.Length - 1;
                            int searchCount = 0;
                            for (int i = padTextBox.Lines.Length - 1; i >= 0 && !found && searchCount < 200; i--)
                            {
                                if (padTextBox.Lines[i] == originalCommand)
                                {
                                    found = true;
                                    startingIndex = i + 1;
                                }
                                searchCount++;
                            }
                            // get all the lines after the originating command
                            if (found && padTextBox.Lines.Length > startingIndex + 1)
                            {
                                string data = "";
                                for (int i = startingIndex; i < padTextBox.Lines.Length - 1; i++)
                                {
                                    data += padTextBox.Lines[i] + "\n";
                                }
                                data = data.Substring(0, data.Length - 1);
                                if (del == "LineEnd")
                                    del = "\n";
                                if (outerText != "")
                                    data = getInnerText(data, outerText);

                                setupTrial = storeVariables(input1, data, del);
                            }
                            else
                                listView1.SelectedItems[0].SubItems[8].Text = "Originating command: " + originalCommand + " response not found.";
                        }
                        //Store data


                        break;
                    #endregion
                    #region <SAS SEND> Test Case
                    case "SAS SEND":
                        setupTrial = true;
                        try
                        {
                            string sasTxText = replaceVariables(input1);
                            string Address = sasAddressTextBox.Text;
                            if (input2 != "")
                                Address = replaceVariables(input2);
                            sasCommPort.TxLPCommand(ConvertMe.StringCommandToByteArray(sasTxText), Address);
                            if (showSasTxCheckBox.Checked)
                            {
                                sasTxText = ConvertMe.ByteArrayCommandToString(sasCommPort.PrepareTxLPCommand(ConvertMe.StringCommandToByteArray(sasTxText)));
                                sasTxText = "TX=> " + sasTxText + "\n";
                                SetText(sasTxText);
                            }
                        }
                        catch (NullReferenceException)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = "The SAS commPort is closed.";
                            StopBox.Checked = true;
                        }
                        catch (Exception ex)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = ex.ToString();
                        }
                        break;
                    #endregion
                    case "G2SACK DELAY":
                        try
                        {
                            setupTrial = true;
                            int ackDelay = Int32.Parse(replaceVariables(input1));
                            if (ackDelay >= 0)
                                host[ConnectedEGMsListView.SelectedItems[0].SubItems[1].Text].g2sAckDelay = ackDelay;
                            else
                            {
                                listView1.SelectedItems[0].SubItems[8].Text = "Input1Value<" + ackDelay.ToString() + "> must be greater than 0.";
                                setupTrial = false;
                            }
                        }
                        catch (Exception GADE)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = GADE.ToString();
                        }
                        break;
                    case "SET G2S PORT":
                        try
                        {
                            setupTrial = true;
                            int tempPort = Convert.ToInt16(replaceVariables(input1));
                            if (portNumber == tempPort)
                            {
                                listView1.SelectedItems[0].SubItems[8].Text = "G2S Port Unchanged: " + tempPort.ToString();
                                //serverPortTextBox.Refresh();
                            }
                            else if (tempPort > 0)
                            {
                                host.Clear();
                                server.Dispose();
                                portNumber = tempPort;
                                //this.tabPage2.Select();
                                tabControl1.SelectedIndex = 1;
                                serverPortTextBox.Focus();
                                serverPortTextBox.Text = tempPort.ToString();
                                serverPortTextBox.Refresh();
                                server = new HttpServer(this, portNumber, commandsImplemented);
                                listView1.SelectedItems[0].SubItems[8].Text = "G2S Port = " + tempPort.ToString();
                            }
                            else
                            {
                                setupTrial = false;
                                listView1.SelectedItems[0].SubItems[8].Text = tempPort.ToString() + " is an invalid G2S port.";
                            }
                        }
                        catch (Exception SGPE)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = SGPE.ToString();
                        }
                        break;
                    #region <G2S SEND RAW> Test Case
                    case "G2S SEND RAW":
                        setupTrial = true;
                        // get dynamic progressive value sequence
                        if (input1.Contains("varProgValueSeq"))
                            updateProgValueSeq();

                        string rawText = replaceVariables(input1);
                        string classCommand = "raw.raw";
                        if (input2 != "")
                            classCommand = replaceVariables(input2);
                        //Select specified egm (for multi-egm tests)
                        if (ConnectedEGMsListView.Items.Count > 1 && input4 != "")
                        {
                            SelectConnectedEgm(replaceVariables(input4));
                        }

                        if (editG2SmsgCheckBox.Checked == true)
                        {
                            List<string> sMsgs = new List<string>();
                            DisplayMessageForm dmf = new DisplayMessageForm(sMsgs);
                            dmf.richTextBox1.Text = rawText;
                            dmf.sendButton.Visible = true;
                            dmf.radioButton2.Enabled = false;
                            if (dmf.ShowDialog() == DialogResult.Yes)
                            {
                                rawText = dmf.richTextBox1.Text;
                                dmf.Close();
                            }
                        }

                        if (input2.Contains("g2sAck"))
                        {
                            host[ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text].g2sAckOverride = true;
                            host[ConnectedEGMsListView.Items[0].SubItems[0].Text].serverSend(rawText, classCommand.Replace("g2sAck", "").Replace(".", ""));
                            host[ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text].g2sAckOverride = false;
                        }
                        else
                        {
                            if (classCommand.Contains("."))
                                host[ConnectedEGMsListView.Items[0].SubItems[0].Text].sendRaw(rawText, classCommand.Split('.')[0], classCommand.Split('.')[1]);
                            else
                            {
                                setupTrial = false;
                                listView1.SelectedItems[0].SubItems[8].Text = "Invalid Label, example: Command2 = bonus.setBonusAward";
                            }
                        }
                        break;
                    #endregion
                    #region <G2S SEND> Test Case
                    case "G2S SEND":
                        setupTrial = true;
                        if (ConnectedEGMsListView.Items.Count > 0)
                        {
                            string[] egms = replaceVariables(input4).Split(',');
                            foreach (string egm in egms)
                            {
                                //for (int i = 0; i < ConnectedEGMsListView.Items.Count; i++)
                                //{
                                    // select specified egm
                                    //if (egm == "" || ConnectedEGMsListView.Items[i].SubItems[0].Text == egm || ConnectedEGMsListView.Items[i].SubItems[1].Text == egm)
                                    //{

                                        if (ConnectedEGMsListView.SelectedItems.Count == 0)
                                            ConnectedEGMsListView.Items[selectedEGM].Selected = true;
                                if (egm == "") { }
                                else if (ConnectedEGMsListView.Items[selectedEGM].SubItems[0].Text != egm || ConnectedEGMsListView.Items[selectedEGM].SubItems[1].Text != egm)
                                    SelectConnectedEgm(egm);

                                        string[] dynaGamePlayDeviceIds = new string[5];//keyword dynaGamePlayDevice1,2,3,4,5
                                        string gamePlayOwnership = string.Empty;//key word gamePlayOwership;
                                        string gamePlayConfigureship = string.Empty;//key word gamePlayConfigureship;
                                                                                    //Check to see if EGM listView item is selected.
                                        
                                        string selectedIp = ConnectedEGMsListView.SelectedItems[0].SubItems[1].Text;
                                        string selectedEgmId = ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text;
                                        if (ConnectedEGMsListView.Items[selectedEGM].SubItems[3].Text == "onLine" && !padServer.pingSuccess(selectedIp))
                                            ConnectedEGMsListView.Items[selectedEGM].SubItems[3].Text = "offLine";
                                        if (ConnectedEGMsListView.Items[selectedEGM].SubItems[3].Text != "offLine")
                                        {
                                            //getAllGamePlayDevices
                                            if (input1.Contains("dynaGamePlayDevice") || input1.Contains("<g2s:gamePlayOwnership/>") || input1.Contains("<g2s:gamePlayConfigureship/>"))
                                            {
                                                if (host[selectedEgmId].ClassIds.ContainsKey("gamePlay"))
                                                {
                                                    for (int n = 0; n < host[selectedEgmId].ClassIds["gamePlay"].Length; n++)
                                                    {
                                                        if (n < 5)
                                                            dynaGamePlayDeviceIds[n] = host[selectedEgmId].ClassIds["gamePlay"][n];
                                                        gamePlayOwnership += "<g2s:ownedDevice g2s:deviceClass=\"G2S_gamePlay\" g2s:deviceId=\"" + host[selectedEgmId].ClassIds["gamePlay"][n] + "\" g2s:deviceActive=\"true\"/>\r\n";
                                                        gamePlayConfigureship += "<g2s:configDevice g2s:deviceClass=\"G2S_gamePlay\" g2s:deviceId=\"" + host[selectedEgmId].ClassIds["gamePlay"][n] + "\" g2s:deviceActive=\"true\"/>\r\n";
                                                    }
                                                }
                                            }

                                            List<string> Cls = new List<string>(), Cmd = new List<string>(), Command = new List<string>();
                                            //Cls.Add(input1);
                                            //Cmd.Add(input2);
                                            XmlDocument xCommands = new XmlDocument();
                                            if (input1 != "")
                                            {

                                                string g2sMessage = input1;
                                                if (input1.Contains("dynaGamePlayDevice"))
                                                    g2sMessage = input1.Replace("dynaGamePlayDevice1", dynaGamePlayDeviceIds[0])
                                                                       .Replace("dynaGamePlayDevice2", dynaGamePlayDeviceIds[1])
                                                                       .Replace("dynaGamePlayDevice3", dynaGamePlayDeviceIds[2])
                                                                       .Replace("dynaGamePlayDevice4", dynaGamePlayDeviceIds[3])
                                                                       .Replace("dynaGamePlayDevice5", dynaGamePlayDeviceIds[4]);

                                                if (g2sMessage.Contains("<g2s:gamePlay"))
                                                    g2sMessage = g2sMessage.Replace("<g2s:gamePlayOwnership/>", gamePlayOwnership)
                                                                           .Replace("<g2s:gamePlayConfigureship/>", gamePlayConfigureship);

                                                // update the progValueSeq
                                                if (g2sMessage.Contains("varProgValueSeq"))
                                                    updateProgValueSeq();

                                                g2sMessage = replaceVariables(g2sMessage);

                                                if (editG2SmsgCheckBox.Checked == true)
                                                {
                                                    List<string> sMsgs = new List<string>();
                                                    DisplayMessageForm dmf = new DisplayMessageForm(sMsgs);
                                                    dmf.richTextBox1.Text = g2sMessage;
                                                    dmf.sendButton.Visible = true;
                                                    dmf.radioButton2.Enabled = false;
                                                    if (dmf.ShowDialog() == DialogResult.Yes)
                                                    {
                                                        g2sMessage = dmf.richTextBox1.Text;
                                                        dmf.Close();
                                                    }
                                                }

                                                try
                                                {
                                                    xCommands.LoadXml(g2sMessage);
                                                    // get sessionId
                                                    string sessionId = "";
                                                    if (g2sMessage.Contains("sessionId"))
                                                    {
                                                        foreach (XmlNode element in xCommands.ChildNodes)
                                                            if (element.NodeType == XmlNodeType.Element)
                                                            {
                                                                sessionId = attributeValueFromxMessage(element, "g2s:sessionId");
                                                            }
                                                    }
                                                    // add g2s extensions to each attribute.
                                                    foreach (XmlNode msg in xCommands.GetElementsByTagName("message"))
                                                    {
                                                        foreach (XmlNode cmd in msg.ChildNodes)
                                                        {
                                                            Cls.Add(cmd.ChildNodes[0].LocalName);
                                                            Cmd.Add(cmd.ChildNodes[0].ChildNodes[0].LocalName);
                                                            if (cmd.ChildNodes[0].Prefix != string.Empty)
                                                                Command.Add(cmd.ChildNodes[0].OuterXml.Replace("xmlns:igtMediaDisplay=\"http://g2s.igt.com/mediaDisplay/v1.0.0\"", "").Replace("xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"", ""));
                                                            else
                                                                Command.Add(addG2S(cmd.ChildNodes[0]));//for old and new script styles
                                                        }
                                                        host[selectedEgmId].egmId = selectedEgmId;
                                                        if (input2 == "G2S_response")
                                                            host[selectedEgmId].sendResponse(Cls, Cmd, Command, sessionId);
                                                        else if (input2.Contains("multicastId=") || ContainsCaseInsensitive(Cls[0], "multicast"))
                                                        {
                                                            string multicastId = input2.Split('=')[1];
                                                            bool udp = false;
                                                            if (replaceVariables(input3) == "UDP")
                                                                udp = true;
                                                            host[selectedEgmId].sendMcast(Cls, Cmd, Command, sessionId, multicastId, udp);
                                                        }
                                                        else
                                                        {
                                                            host[selectedEgmId].sendCmd(Cls, Cmd, Command, sessionId);
                                                        }

                                                        Cls.Clear();
                                                        Cmd.Clear();
                                                        Command.Clear();
                                                        //break if no egm was specified (only send to the selected egm)
                                                        //if (egm == "")
                                                          //  break;
                                                    }
                                                }
                                                catch (XmlException)
                                                {
                                                    listView1.SelectedItems[0].SubItems[8].Text = "Malformed Xml";
                                                    setupTrial = false;
                                                }
                                                catch (IndexOutOfRangeException)
                                                {
                                                    listView1.SelectedItems[0].SubItems[8].Text = "MulticastId is NULL";
                                                    setupTrial = false;
                                                }
                                                catch (ObjectDisposedException)
                                                {
                                                    listView1.SelectedItems[0].SubItems[8].Text = "No Current Connections";
                                                    setupTrial = false;
                                                }
                                                catch (WebException webExc)
                                                {
                                                    listView1.SelectedItems[0].SubItems[8].Text = webExc.ToString();
                                                    ConnectedEGMsListView.Items[selectedEGM].SubItems[3].Text = "offLine";
                                                    setupTrial = false;

                                                }
                                                catch (Exception ex)
                                                {
                                                    listView1.SelectedItems[0].SubItems[8].Text = ex.ToString();
                                                    setupTrial = false;
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                //MessageBox.Show("Nothing to send");
                                                listView1.SelectedItems[0].SubItems[8].Text = "Nothing to send";
                                                setupTrial = false;
                                            }
                                        }
                                        else
                                        {
                                            listView1.SelectedItems[0].SubItems[8].Text = "egm[" + selectedEgmId + "] is currently offLine.";
                                            setupTrial = false;
                                        }
                                    //}

                                //}

                            }

                        }
                        else
                        {
                            //MessageBox.Show("No Current Connections");
                            listView1.SelectedItems[0].SubItems[8].Text = "No Current Connections";
                            setupTrial = false;
                        }
                        break;
                    #endregion
                    #region <VERIFY G2S EVENTS> Test Case
                    case "VERIFY G2S EVENTS":
                        int scanXevents = 0;
                        int g2sEventCount = EventsAndErrorsListView.Items.Count;
                        if (input4 == "")
                            scanXevents = 0;
                        else if (input4 == "MARK")
                        {
                            scanXevents = g2sEventCount - g2sEventMark - 2;
                            if (g2sEventCount == 0)
                                scanXevents++;
                        }
                        else if (input4 == "ALL")
                            scanXevents = g2sEventCount - 1;
                        else
                            try
                            {
                                scanXevents = Int16.Parse(replaceVariables(input4));
                            }
                            catch
                            {
                                listView1.SelectedItems[0].SubItems[8].Text = "Column[Input4] has an invalid number";
                                goto SKIP_G2S_EVENT;
                            }
                        if (scanXevents > g2sEventCount - 1)
                            scanXevents = g2sEventCount - 1;
                        bool eventFound = false;
                        try
                        {
                            //Scan recieved events for message ie DLX001 error code
                            for (int i = 0; eventFound == false && i <= scanXevents; i++)
                            {
                                //Select the last Item in the events and errors listview and keep going back scanXevents times or until message found
                                EventsAndErrorsListView.Items[g2sEventCount - i - 1].Selected = true;
                                if (EventsAndErrorsListView.SelectedItems[0].SubItems[1].Text == input1)
                                {
                                    eventFound = true;
                                    testPassed = true;
                                    //verify multiple attributes are present
                                    if (input2.Contains(","))
                                    {
                                        string[] g2sVerifyArray = input2.Split(',');
                                        for (int j = 0; j < g2sVerifyArray.Length; j++)
                                        {
                                            string tempTag = removeWhiteSpace(EventsAndErrorsListView.SelectedItems[0].Tag.ToString().Replace("&amp;gt;", ">").Replace("&amp;lt;", "<").Replace("&amp;amp;", "&").Replace("&amp;apos;", "'").Replace("&amp;quot;", "\"").Replace("&gt;", ">").Replace("&lt;", "<").Replace("&#xA;", "\n").Replace("\n", ""));
                                            string tempData = removeWhiteSpace(replaceVariables(g2sVerifyArray[j].Replace("&#xA;", "\n").Replace("\n", "").Replace("\r", "")));
                                            if (!tempTag.Contains(tempData))
                                            {
                                                testPassed = false;
                                                listView1.SelectedItems[0].SubItems[8].Text = tempData + " was not found within message(" + scanXevents.ToString() + ").";
                                                if (i <= scanXevents)
                                                    eventFound = false;
                                            }
                                        }

                                    }
                                    //verify single attribute is present
                                    else if (input2 != "")
                                    {
                                        string tempTag = removeWhiteSpace(EventsAndErrorsListView.SelectedItems[0].Tag.ToString().Replace("&amp;gt;", ">").Replace("&amp;lt;", "<").Replace("&amp;amp;", "&").Replace("&amp;apos;", "'").Replace("&amp;quot;", "\"").Replace("&gt;", ">").Replace("&lt;", "<").Replace("&#xA;", "\n").Replace("\n", ""));
                                        string g2sMessageText = removeWhiteSpace(replaceVariables(input2.Replace("&#xA;", "\n").Replace("\n", "").Replace("\r", "")));
                                        if (!tempTag.Contains(g2sMessageText))
                                        {
                                            testPassed = false;
                                            listView1.SelectedItems[0].SubItems[8].Text = g2sMessageText + " was not found within message(" + scanXevents.ToString() + ").";
                                            if (i <= scanXevents)
                                                eventFound = false;
                                        }
                                        else
                                            listView1.SelectedItems[0].SubItems[8].Text = listView1.SelectedItems[0].SubItems[8].Text.Replace("was not found", "was found");
                                    }
                                    //verify multiple attributes are not present
                                    if (input3.Contains(","))
                                    {
                                        string[] g2sVerifyArray = replaceVariables(input3).Split(',');
                                        for (int j = 0; j < g2sVerifyArray.Length; j++)
                                        {
                                            if (EventsAndErrorsListView.SelectedItems[0].Tag.ToString().Contains(g2sVerifyArray[j]))
                                            {
                                                testPassed = false;
                                                listView1.SelectedItems[0].SubItems[8].Text = g2sVerifyArray[j] + " was found within message(" + scanXevents.ToString() + ").";
                                                if (i <= scanXevents)
                                                    eventFound = false;
                                            }
                                        }

                                    }
                                    //verify single attribute is not present
                                    else if (input3 != "")
                                    {
                                        string g2sMessageText = replaceVariables(input3);
                                        if (EventsAndErrorsListView.SelectedItems[0].Tag.ToString().Contains(g2sMessageText))
                                        {
                                            testPassed = false;
                                            listView1.SelectedItems[0].SubItems[8].Text = g2sMessageText + " was found within message(" + scanXevents.ToString() + ").";
                                            if (i <= scanXevents)
                                                eventFound = false;
                                        }
                                    }
                                }
                            }
                            
                            if (passOnFailure)
                                testPassed = !testPassed;
                        }
                        catch (Exception g2se)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = g2se.ToString();
                            testPassed = false;
                        }
                    SKIP_G2S_EVENT:
                        break;
                    #endregion
                    case "VERIFY G2S MESSAGE":
                        try
                        {
                            string response = input1;
                            string xmlTestMsg = replaceVariables(input2);
                            int lastMessage = 0;
                            if (input4 == "")
                                lastMessage = G2SMessagesListView.Items.Count - 1;
                            else if (input4 == "MARK")
                            {
                                lastMessage = g2sMessageMark + 1;
                            }
                            else
                            {
                                Int32.TryParse(input4, out lastMessage);
                                lastMessage = G2SMessagesListView.Items.Count - lastMessage - 1;
                            }
             
                            for (int i = G2SMessagesListView.Items.Count - 1; !testPassed && i >= lastMessage; i--)
                            {
                                if (G2SMessagesListView.Items[i].SubItems[1].Text == response)
                                {
                                    G2SMessagesListView.Items[i].Selected = true;
                                    testPassed = true;
                                    Dictionary<string, int> elementNames = new Dictionary<string, int>();
                                    XmlDocument xMsg = new XmlDocument();
                                    XmlTextReader reader = new XmlTextReader(new StringReader(xmlTestMsg));
                                    string dataString = "";
                                    while (reader.Read())
                                    {
                                        switch (reader.NodeType)
                                        {
                                            case XmlNodeType.Element:
                                                string elementName = reader.Name;
                                                if (elementNames.ContainsKey(elementName))
                                                    elementNames[elementName] = elementNames[elementName] + 1;
                                                else
                                                    elementNames.Add(reader.Name, 0);
                                               
                                                // load the soap message
                                                xMsg.LoadXml(G2SMessagesListView.Items[i].Tag.ToString());
                                                // remove the soap envelope
                                                if (xMsg.GetElementsByTagName("g2sRequest", "http://www.gamingstandards.com/wsdl/g2s/v1.0").Count > 0)
                                                {
                                                    xMsg.LoadXml(xMsg.GetElementsByTagName("g2sRequest", "http://www.gamingstandards.com/wsdl/g2s/v1.0")[1].InnerText);
                                                    // verify element name is found in the message
                                                    if (xMsg.GetElementsByTagName(elementName)[elementNames[elementName]] == null)
                                                    {
                                                        testPassed = false;
                                                        listView1.SelectedItems[0].SubItems[8].Text = elementName + " was not in the message.";
                                                    }
                                                    // check the text value of the element
                                                    else if (reader.Value != "" && reader.Value != xMsg.GetElementsByTagName(elementName)[elementNames[elementName]].Value)
                                                    {
                                                        testPassed = false;
                                                        listView1.SelectedItems[0].SubItems[8].Text = elementName + ".Value" + "=\"" + reader.Value + "\" was not in the message.";
                                                    }
                                                    // check all attributes in the element
                                                    else if (reader.AttributeCount > 0)
                                                    {
                                                        while (reader.MoveToNextAttribute())
                                                        {
                                                            //check if the attribute is present
                                                            if (xMsg.GetElementsByTagName(elementName)[elementNames[elementName]].Attributes[reader.Name] == null)
                                                            {
                                                                testPassed = false;
                                                                listView1.SelectedItems[0].SubItems[8].Text = elementName + "." + reader.Name + " was not in the message.";
                                      
                                                            }
                                                            //check for don't cares
                                                            else if(reader.Value == "TSR_ignore")
                                                            {
                                                            //Do Nothing
                                                            }
                                                            //get the value of the attribute
                                                            else if (reader.Value == "TSR_get")
                                                            {
                                                                dataString += "," + xMsg.GetElementsByTagName(elementName)[elementNames[elementName]].Attributes[reader.Name].Value;
                                                            }
                                                            //check if the attribute values match
                                                            else if (xMsg.GetElementsByTagName(elementName)[elementNames[elementName]].Attributes[reader.Name].Value != reader.Value)
                                                            {
                                                                testPassed = false;
                                                                listView1.SelectedItems[0].SubItems[8].Text = elementName + "." + reader.Name + "=\"" + reader.Value + "\" was not in the message.";
                                                            }

                                                        }
                                                    }

                                                }
                                                break;
                                        }
                                    }
                                    if (testPassed && dataString.Length > 0 && input3 != "")
                                    {
                                        setupTrial = storeVariables(input3, dataString.Substring(1), "");

                                    }
                                }
                            }

                            if (passOnFailure)
                                testPassed = !testPassed;

                        }
                        catch (Exception vgme)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = vgme.ToString();
                            testPassed = false;
                        }
                            break;
                    #region <G2S MESSAGE CONTAINS> Test Case
                    case "G2S MESSAGE CONTAINS":
                        //inputs: message from listview, text to find with in command ex. g2s:egmLocation="http://10.21.160.198:8080",
                        //max number of messages to scan from the last recieved message default none if left blank 
                        //Get the maximum number messages to go back
                        int scanXMessages;
                        int g2sMessageCount = G2SMessagesListView.Items.Count;
                        string msgToFind = replaceVariables(input1);
                        if (input4 == "")
                            scanXMessages = 0;
                        else if (input4 == "MARK")
                            scanXMessages = g2sMessageCount - g2sMessageMark - 2;

                        else if (input4 == "ALL")
                            scanXMessages = g2sMessageCount - 1;
                        else
                            try
                            {
                                scanXMessages = Int32.Parse(replaceVariables(input4));
                            }
                            catch
                            {
                                listView1.SelectedItems[0].SubItems[8].Text = "Column[Input4] has an invalid number";
                                goto SKIP_G2S_MESSAGE;
                            }
                        bool messageFound = false;
                        listView1.SelectedItems[0].SubItems[8].Text = "Could not find " + msgToFind + " command.";
                        if (scanXMessages > g2sMessageCount - 1)//ensure that you can't go back past the number of messages
                            scanXMessages = g2sMessageCount - 1;
                        //Scan recieved messages for message ie Class.Command
                        try
                        {
                            if (g2sMessageCount > 1)
                                for (int i = 0; messageFound == false && i <= scanXMessages; i++)
                                {
                                    //Select the last Item in the messages listview and keep going back until message found
                                    G2SMessagesListView.Items[g2sMessageCount - i - 1].Selected = true;
                                    if (G2SMessagesListView.SelectedItems[0].SubItems[1].Text == msgToFind)
                                    {
                                        messageFound = true;
                                        testPassed = true;
                                        listView1.SelectedItems[0].SubItems[8].Text = "";
                                        //verify multiple attributes are present
                                        if (input2.Contains(","))
                                        {
                                            string[] g2sVerifyArray = input2.Split(',');
                                            for (int j = 0; j < g2sVerifyArray.Length; j++)
                                            {
                                                g2sVerifyArray[j] = replaceVariables(g2sVerifyArray[j]);

                                                string tempTag = removeWhiteSpace(G2SMessagesListView.SelectedItems[0].Tag.ToString().Replace("&amp;gt;", ">").Replace("&amp;lt;", "<").Replace("&amp;amp;", "&").Replace("&amp;apos;", "'").Replace("&amp;quot;", "\"").Replace("&gt;", ">").Replace("&lt;", "<").Replace("&#xA;", "\n").Replace("\n", ""));
                                                string tempData = removeWhiteSpace(g2sVerifyArray[j].Replace("&#xA;", "\n").Replace("\n", "").Replace("\r", ""));
                                                if (!tempTag.Contains(tempData))
                                                {
                                                    testPassed = false;
                                                    listView1.SelectedItems[0].SubItems[8].Text += tempData + " was not found in the message.\r\n";
                                                    //Check previous messages if the same message type is sent more than once.
                                                    if (i <= scanXMessages)
                                                        messageFound = false;
                                                }
                                            }

                                        }
                                        //verify single attribute is present
                                        else if (input2 != "")
                                        {
                                            string g2sMessageText = input2;
                                            g2sMessageText = removeWhiteSpace(replaceVariables(g2sMessageText).Replace("&#xA;", "\n").Replace("\n", "").Replace("\r", ""));
                                            string tempTag = removeWhiteSpace(G2SMessagesListView.SelectedItems[0].Tag.ToString().Replace("&amp;gt;", ">").Replace("&amp;lt;", "<").Replace("&amp;amp;", "&").Replace("&amp;apos;", "'").Replace("&amp;quot;", "\"").Replace("&gt;", ">").Replace("&lt;", "<").Replace("&#xA;", "\n").Replace("\n", ""));
                                            if (!tempTag.Contains(g2sMessageText))
                                            {
                                                testPassed = false;
                                                listView1.SelectedItems[0].SubItems[8].Text = "Command2's Text was not found in the message.";
                                                //Check previous messages if the same message type is sent more than once.
                                                if (i <= scanXMessages)
                                                    messageFound = false;
                                            }
                                        }
                                        //verify multiple attributes are not present
                                        if (input3.Contains(","))
                                        {
                                            string[] g2sVerifyArray = replaceVariables(input3).Split(',');
                                            for (int j = 0; j < g2sVerifyArray.Length; j++)
                                            {
                                                if (G2SMessagesListView.SelectedItems[0].Tag.ToString().Replace("&amp;gt;", ">").Replace("&amp;lt;", "<").Replace("&amp;amp;", "&").Replace("&amp;apos;", "'").Replace("&amp;quot;", "\"").Replace("&gt;", ">").Replace("&lt;", "<").Contains(g2sVerifyArray[j]))
                                                {
                                                    testPassed = false;
                                                    listView1.SelectedItems[0].SubItems[8].Text = g2sVerifyArray[j] + " was found in the message.";
                                                    //Check previous messages if the same message type is sent more than once.
                                                    if (i <= scanXMessages)
                                                        messageFound = false;
                                                }
                                            }

                                        }
                                        //verify single attribute is not present
                                        else if (input3 != "")
                                        {
                                            string g2sMessageText = replaceVariables(input3);
                                            if (G2SMessagesListView.SelectedItems[0].Tag.ToString().Replace("&amp;gt;", ">").Replace("&amp;lt;", "<").Replace("&amp;amp;", "&").Replace("&amp;apos;", "'").Replace("&amp;quot;", "\"").Replace("&gt;", ">").Replace("&lt;", "<").Contains(g2sMessageText))
                                            {
                                                testPassed = false;
                                                listView1.SelectedItems[0].SubItems[8].Text = g2sMessageText + " was found in the message.";
                                                //Check previous messages if the same message type is sent more than once.
                                                if (i <= scanXMessages)
                                                    messageFound = false;
                                            }
                                        }
                                    }
                                }
                            if (passOnFailure)
                                testPassed = !testPassed;

                        }
                        catch
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = "Could Not find message";
                            testPassed = false;
                        }
                    SKIP_G2S_MESSAGE:
                        break;
                    #endregion
                    #region <G2S RESPONSE> Test Case
                    case "G2S RESPONSE":

                        //testPassed = findG2sAttributes(testPassed);
                        testPassed = selectListViewItem(G2SMessagesListView, input1, input2, input4);
                        if (testPassed)
                        {
                            XmlDocument xSoapEnvelope = new XmlDocument();
                            xSoapEnvelope.LoadXml(G2SMessagesListView.SelectedItems[0].Tag.ToString().Substring(G2SMessagesListView.SelectedItems[0].Tag.ToString().IndexOf("<?xml")));
                            XmlDocument xMessage = new XmlDocument();
                            xMessage.LoadXml(xSoapEnvelope.GetElementsByTagName("g2s:g2sRequest")[1].ChildNodes[0].Value);
                            //Check to see if EGM listView item is selected.
                            if (ConnectedEGMsListView.SelectedItems.Count == 0)
                                ConnectedEGMsListView.Items[selectedEGM].Selected = true;

                            List<string> cls = new List<string>(), cmd = new List<string>(), command = new List<string>();
                            //Cls.Add(input1);
                            //Cmd.Add(input2);
                            XmlDocument xResponseCommands = new XmlDocument();
                            //get the sessionId of the selected message
                            string sessionId = "";
                            try
                            {
                                foreach (XmlNode element in xMessage.ChildNodes)
                                    if (element.NodeType == XmlNodeType.Element)
                                    {
                                        sessionId = attributeValueFromxMessage(element, "g2s:sessionId");
                                    }

                            }
                            catch (Exception)
                            {
                                sessionId = "Not Found";
                            }

                            if (input3 != "")
                            {
                                string g2sResponseMessage = input3;
                                try
                                {
                                    xResponseCommands.LoadXml(g2sResponseMessage);
                                    foreach (XmlNode element in xResponseCommands.ChildNodes)
                                        if (element.NodeType == XmlNodeType.Element)
                                        {
                                            List<string> attributeName = look4AttributeValue(element);
                                            foreach (string attrName in attributeName)
                                            {
                                                string attributeValue = string.Empty;
                                                foreach (XmlNode el in xMessage.ChildNodes)
                                                    if (el.NodeType == XmlNodeType.Element)
                                                        attributeValue = attributeValueFromxMessage(el, attrName);
                                                if (attributeValue != string.Empty)
                                                {
                                                    setAttributeValue(element, attrName, attributeValue);
                                                }
                                            }
                                        }

                                    foreach (XmlNode msg in xResponseCommands.GetElementsByTagName("message"))
                                    {
                                        foreach (XmlNode cmnd in msg.ChildNodes)
                                        {
                                            cls.Add(cmnd.ChildNodes[0].LocalName);
                                            cmd.Add(cmnd.ChildNodes[0].ChildNodes[0].LocalName);
                                            //cls.Add(cmnd.ChildNodes[0].Name.Replace("igtMediaDisplay:", "").Replace("g2s:", ""));
                                            //cmd.Add(cmnd.ChildNodes[0].ChildNodes[0].Name.Replace("igtMediaDisplay:", "").Replace("g2s:", ""));
                                            if (cmnd.ChildNodes[0].Prefix == string.Empty)
                                                command.Add(addG2S(cmnd.ChildNodes[0]));
                                            else
                                                command.Add(cmnd.ChildNodes[0].OuterXml.Replace("xmlns:igtMediaDisplay=\"http://g2s.igt.com/mediaDisplay/v1.0.0\"", "").Replace("xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"", ""));
                                     
                                        }

                                        host[ConnectedEGMsListView.SelectedItems[0].SubItems[1].Text].sendResponse(cls, cmd, command, sessionId);

                                        cls.Clear();
                                        cmd.Clear();
                                        command.Clear();
                                    }
                                }
                                catch (Exception)
                                {
                                    MessageBox.Show("Malformed Xml");
                                    setupTrial = false;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Nothing to send");
                                setupTrial = false;
                            }
                        }
                        break;
                    #endregion
                    case "FILE APPEND":
                        try
                        {
                            string faPath = replaceVariables(input1);
                            string faText = replaceVariables(input2);
                            // setup default file name
                            if (faPath == "")
                                faPath = Application.StartupPath + "\\temp\\TSR_log.txt";
                            
                            // create the file if it doesn't exist
                            if (!File.Exists(faPath))
                            {
                                using (StreamWriter sw = File.CreateText(faPath))
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = faPath + " was created.";
                                }
                            }

                            //append specified text to the file
                            if (faText != string.Empty)
                            {
                                using (StreamWriter sw = File.AppendText(faPath))
                                {
                                    sw.WriteLine(faText);
                                    listView1.SelectedItems[0].SubItems[8].Text = faText + " was appended to file: " + faPath;

                                }
                            }
                            // set setupTrial attribute if no exceptions occurred.
                            setupTrial = true;
                        }
                        catch (Exception faE)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = faE.ToString();
                        }
                        break;
                    case "FILE MOVE":
                        try
                        {
                            string sourceFileName = replaceVariables(input1);
                            string destFileName = replaceVariables(input2);
                            if (File.Exists(sourceFileName))
                            {
                                File.Move(sourceFileName, destFileName);
                                listView1.SelectedItems[0].SubItems[8].Text = sourceFileName + " was succesfully moved to " + destFileName;
                                setupTrial = true;
                            }
                            else
                            {
                                setupTrial = false;
                                listView1.SelectedItems[0].SubItems[8].Text = sourceFileName + " could not be found.";
                            }
                        }
                        catch (Exception fme)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = fme.ToString();
                        }
                        break;
                    case "FILE COPY":
                        try
                        {
                            string sourceFile = replaceVariables(input1);
                            string destFile = replaceVariables(input2);
                            string overwrite = replaceVariables(input3);
                            if (overwrite == "")
                                overwrite = "true";
                            if (sourceFile.Contains("+"))
                            {
                                string[] inputFiles = sourceFile.Split('+');
                                BinaryWriter bw = new BinaryWriter(File.Create(destFile, 4096));
                                
                                foreach (string inputFile in inputFiles)
                                {
                                    FileStream fs = new FileStream(inputFile, FileMode.Open);
                                    BufferedStream buffy = new BufferedStream(fs);
                                    byte[] data = new byte[4096];
                                    int bytesReceived = 0;
                                    if (buffy.CanRead)
                                    {
                                        bytesReceived = buffy.Read(data, 0, 4096);
                                                                      
                                        while (bytesReceived > 0)
                                        {
                                            bw.Write(data, 0, bytesReceived);
                                            bytesReceived = buffy.Read(data, 0, 4096);
                     
                                        }
                                    }

                                    buffy.Close();
                                    fs.Close();
                                }
                                bw.Close();
                            }
                            else
                            {
                                File.Copy(sourceFile, destFile, Convert.ToBoolean(overwrite));
                            }
                            listView1.SelectedItems[0].SubItems[8].Text = sourceFile + " successfully copied to: " + destFile;    
                            setupTrial = true;
                        }
                        catch (Exception fce)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = fce.ToString();
                        }
                        break;
                    case "FILE INFO":
                        string fileInfoCommand = input1;
                        string source = replaceVariables(input2);
                        try
                        {
                            FileInfo fi = new FileInfo(source);
                            switch (fileInfoCommand)
                            {
                                case "Name":
                                    setupTrial = storeVariables(input4, fi.Name, "");
                                    break;
                                case "Length":
                                    setupTrial = storeVariables(input4, fi.Length.ToString(), "");
                                    break;
                                case "Dimensions":
                                    if (fi.Exists)
                                    {
                                        using (System.Drawing.Image img = System.Drawing.Image.FromFile(source))
                                        {
                                            string fiDelim = "";
                                            if (input3 != "")
                                                fiDelim = replaceVariables(input3);
                                            setupTrial = storeVariables(input4, img.Width.ToString() + "x" + img.Height.ToString(), fiDelim);
                                        }
                                    }
                                    else
                                        listView1.SelectedItems[0].SubItems[8].Text = source + " does not exist.";
                                    break;
                                case "DirectoryName":
                                    setupTrial = storeVariables(input4, fi.DirectoryName, "");
                                    break;
                                case "Extension":
                                    setupTrial = storeVariables(input4, fi.Extension, "");
                                    break;
                                case "CreationTime":
                                    setupTrial = storeVariables(input4, fi.CreationTime.ToString("yyyy-MM-dd'T'HH:mm:sszzz"), "");
                                    break;
                                case "LastWriteTime":
                                    setupTrial = storeVariables(input4, fi.LastWriteTime.ToString("yyyy-MM-dd'T'HH:mm:sszzz"), "");
                                    break;
                                case "Delete":
                                    fi.Delete();
                                    listView1.SelectedItems[0].SubItems[8].Text = source + " successfully deleted.";
                                    setupTrial = true;
                                    break;
                                default:
                                    listView1.SelectedItems[0].SubItems[8].Text = "Invalid/Unsupported File Info Command.";
                                    setupTrial = false;
                                    break;
                            }
                        }
                        catch (Exception fie)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = fie.ToString();
                        }
                        break;
                    #region <DIRECTORY> Command Test Cases
                    case "DIRECTORY":
                        string dirCommand = input1;
                        try
                        {
                            switch (dirCommand)
                            {
                                case "Delete":
                                    string dirLoc = replaceVariables(input2);
                                    if (Directory.Exists(dirLoc))
                                    {
                                        Directory.Delete(dirLoc, true);
                                        listView1.SelectedItems[0].SubItems[8].Text = "Deleting: " + dirLoc;
                                    }
                                    else
                                        listView1.SelectedItems[0].SubItems[8].Text = "Could not find:  " + dirLoc;
                                    setupTrial = true;
                                    break;
                                case "Create":
                                    string path = replaceVariables(input2);
                                    bool fileHasInvalidChars = false;
                                    char[] invalidPathChars = Path.GetInvalidPathChars();
                                    listView1.SelectedItems[0].SubItems[8].Text = path + " contains the following invalid characters:";
                                    string result = path.Replace(",", "").Replace(";", "").Replace("|", "l").Replace("\\", "l").Replace(" ‘", "").Replace("  4", "").Replace("t_", "t").Replace("<", "C").Replace(":", "").Replace("'", "").Replace("”", "").Replace("‘", "").Replace("\"", "").Trim();
                                    for (int i=0; i<invalidPathChars.Length; i++)
                                    {
                                        if (path.Contains(invalidPathChars[i].ToString()))
                                        {
                                            fileHasInvalidChars = true;
                                            listView1.SelectedItems[0].SubItems[8].Text += " {" + invalidPathChars[i] + "}";
                                        }
                                    }
                                    if (!fileHasInvalidChars)
                                    {
                                        Directory.CreateDirectory(path);
                                        listView1.SelectedItems[0].SubItems[8].Text = path + " - was created successully.";
                                        setupTrial = true;
                                    }
                                    else
                                        setupTrial = false;
                                    break;
                                case "GetDirectories":
                                    string rootFolder = replaceVariables(input2);
                                    string[] dirArgs = input3.Split(',');
                                    string gdVariables = input4;
                                    string[] directoryNames;// = Directory.GetDirectories(rootFolder, dirFilter);
                                    if (dirArgs.Length < 2)
                                    {
                                        //get directories
                                        dirArgs[0] = replaceVariables(dirArgs[0]);
                                        if (dirArgs[0] == "")
                                            directoryNames = Directory.GetDirectories(rootFolder);
                                        else
                                            directoryNames = Directory.GetDirectories(rootFolder, dirArgs[0]);
                                    }
                                    else
                                    {
                                        dirArgs[0] = replaceVariables(dirArgs[0]);
                                        dirArgs[1] = replaceVariables(dirArgs[1]);
                                        SearchOption searchOption = SearchOption.AllDirectories;
                                        if (dirArgs[1].ToUpper().StartsWith("TOP"))
                                            searchOption = SearchOption.TopDirectoryOnly;
                                        directoryNames = Directory.GetDirectories(rootFolder, dirArgs[0], searchOption);
                                    }
                                    string dnames = "";
                                    foreach (string item in directoryNames)
                                        dnames += item + ",";
                                    if (dnames.Length > 1)
                                        dnames = dnames.Substring(0, dnames.Length - 1);
                                    setupTrial = storeVariables(gdVariables, dnames, ",");
                                    listView1.SelectedItems[0].SubItems[8].Text = dnames;
                                    break;
                                case "GetFiles":
                                    string rootDir = replaceVariables(input2);
                                    //string fileFilter = replaceVariables(input3);
                                    string[] fileArgs = input3.Split(',');
                                    string gfVariables = input4;
                                    string[] fileNames;// = Directory.GetFiles(rootDir, fileFilter, SearchOption.AllDirectories);
                                    if (fileArgs.Length < 2)
                                    {
                                        //get directories
                                        fileArgs[0] = replaceVariables(fileArgs[0]);
                                        if (fileArgs[0] == "")
                                            fileNames = Directory.GetFiles(rootDir);
                                        else
                                            fileNames = Directory.GetFiles(rootDir, fileArgs[0], SearchOption.AllDirectories);
                                    }
                                    else
                                    {
                                        fileArgs[0] = replaceVariables(fileArgs[0]);
                                        fileArgs[1] = replaceVariables(fileArgs[1]);
                                        SearchOption searchOption = SearchOption.AllDirectories;
                                        if (fileArgs[1].ToUpper().StartsWith("TOP"))
                                            searchOption = SearchOption.TopDirectoryOnly;
                                        fileNames = Directory.GetFiles(rootDir, fileArgs[0], searchOption);
                                    }

                                    string fnames = "";
                                    if (fileNames.Length > 0)
                                    {
                                        foreach (string item in fileNames)
                                            fnames += item + ",";
                                        fnames = fnames.Substring(0, fnames.Length - 1);
                                    }
                                    setupTrial = storeVariables(gfVariables, fnames, ",");
                                    //listView1.SelectedItems[0].SubItems[8].Text = fnames;
                                    break;
                                case "GetParent":
                                    string gpPath = replaceVariables(input2);
                                    string parent = Directory.GetParent(gpPath).ToString();
                                    listView1.SelectedItems[0].SubItems[8].Text = parent;
                                    setupTrial = storeVariables(input4, parent, "");
                                    break;
                                case "Browse":
                                    this.openFileDialog1.Title = replaceVariables(input2);
                                    this.openFileDialog1.Filter = replaceVariables(input3);
                                    this.openFileDialog1.FileName = string.Empty;
                                    this.openFileDialog1.Multiselect = true;
                                    string browserFileName = "";

                                    if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
                                    {
                                        string[] fNames = this.openFileDialog1.FileNames;
                                        foreach (string filename in fNames)
                                            browserFileName += filename + ",";
                                        // remove the last delimiter
                                        browserFileName = browserFileName.Remove(browserFileName.Length - 1);

                                    }
                                    setupTrial = storeVariables(input4, browserFileName, "");
  
                                    break;
                                default:
                                    listView1.SelectedItems[0].SubItems[8].Text = "Invalid/Unsupported Directory Command.";
                                    setupTrial = false;
                                    break;
                            }
                        }
                        catch (Exception dE)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = dE.ToString();
                        }
                        break;
                    #endregion
                    #region <FILE STORE> Test Case
                    case "FILE STORE":
                        try
                        {
                            string fName = replaceVariables(input1);
                            if (fName == "BROWSE")
                            {
                                this.openFileDialog1.FileName = "";
                                this.openFileDialog1.Title = "Get File Name";
                                this.openFileDialog1.Filter = "All Files (*.*)|*.*";
                                if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
                                    fName = openFileDialog1.FileName;
                            }
                            string fileText = "";
                            if (fName.Contains("ftp://"))
                            {
                                string usernamePassword = fName.Remove(fName.IndexOf("@")).Replace("ftp://", "");
                                string[] userPass = usernamePassword.Split(':');
                                fName = fName.Replace(userPass[0] + ":" + userPass[1] + "@", "");
                                WebClient request = new WebClient();
                                request.Credentials = new NetworkCredential(userPass[0], userPass[1]);
                                fileText = request.DownloadString(fName);
                            }
                            else
                            {
                                StreamReader testText = new StreamReader(fName);
                                fileText = testText.ReadToEnd();
                                testText.Close();
                            }
                            string variableData = input4;
                            string data = fileText;
                            string del1 = replaceVariables(input3);
                            if (del1 == "")
                                del1 = ",";
                            //MessageBox.Show(fileText);
                            if (input2.Contains(","))
                            {
                                //get the startTag
                                string prefix = input2;
                                prefix = replaceVariables(prefix.Substring(0, prefix.IndexOf(',', 1)));
                                //get the endTag
                                string postfix = input2;
                                postfix = replaceVariables(postfix.Substring(postfix.IndexOf(',', 1) + 1));
                                if (postfix == "LineEnd")
                                {
                                    postfix = "\n";
                                    fileText = fileText.Replace("\r", "");
                                }
                                //get all text between (prefix*postfix)
                                data = getInnerTextIO(fileText, prefix, postfix);
                            }
                            setupTrial = storeVariables(variableData, data, del1);
                        }
                        catch (Exception fE)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = fE.ToString();
                            setupTrial = false;
                        }
                        break;
                    #endregion
                    #region <FTP DETAILS> Test Case
                    case "FTP DETAILS":
                        try
                        {
                            Uri serverUri = new Uri(replaceVariables(input1));
                            if (serverUri.Scheme != Uri.UriSchemeFtp)
                                setupTrial = false;
                            else
                            {
                                // setup the web request to the directory list
                                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(serverUri);
                                request.Method = WebRequestMethods.Ftp.ListDirectory;
                                //request.KeepAlive = false;
                                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                                
                                // setup a stream to get the response
                                Stream responseStream = response.GetResponseStream();
                                StreamReader reader = new StreamReader(responseStream);
                                string details = "";
                                
                                // get all files/folders
                                if (input2 == "")
                                    details = reader.ReadToEnd().Replace("\r", "");
                                
                                // get only files/folders containing the specified filter text
                                else
                                {
                                    string line;
                                    string ftpFilter = replaceVariables(input2);
                                    while ((line = reader.ReadLine()) != null)
                                    {
                                        if (line.Contains(ftpFilter))
                                            details += line + "\n";
                                    }
                                }
                                // remove last \n
                                details = details.Remove(details.Length - 1);
                                reader.Close();
                                response.Close();
                                setupTrial = storeVariables(input4, details, "\n");
                            }
                        }
                        catch (Exception ftpDtE)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = ftpDtE.ToString();
                        }
                        break;
                        #endregion
                    #region <FTP DELETE> Test Case
                    case "FTP DELETE":
                        try
                        {
                            Uri serverUri = new Uri(replaceVariables(input1));
                            if (serverUri.Scheme != Uri.UriSchemeFtp)
                                setupTrial = false;
                            else
                            {
                                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(serverUri);
                                request.Method = WebRequestMethods.Ftp.DeleteFile;
                                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                                listView1.SelectedItems[0].SubItems[8].Text = response.StatusDescription;
                                response.Close();
                                setupTrial = true;
                            }
                        }
                        catch (Exception ftpDE)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = ftpDE.ToString();
                        }
                        break;
                    #endregion

                    case "FTP UPLOAD":
                        try
                        {
                            // get a file info object to be uploaded
                            string fName = replaceVariables(input1);
                            FileInfo toUpload = new FileInfo(fName);
                            // ftp address and credentials
                            string ftpAddress = replaceVariables(input2);
                            string httpAddress = replaceVariables(input2);
                            string user = replaceVariables(input3);
                            string password = replaceVariables(input4);
                            if (ftpAddress.Contains("ftp:") && ftpAddress.Contains("@"))
                            {
                                string usernamePassword = ftpAddress.Remove(ftpAddress.IndexOf("@")).Replace("ftp://", "");
                                user = usernamePassword.Split(':')[0];
                                password = usernamePassword.Split(':')[1];
                            }
                            
                            ftpAddress = ftpAddress.Replace(user + ":" + password + "@", "") + "/" + toUpload.Name;
                            // get a new FTPwebrequest object
                            WebClient request = new WebClient();
 
                            // Set up credentials
                            if (user != "" && password != "")
                                request.Credentials = new NetworkCredential(user, password);

                            request.UploadFileCompleted += new UploadFileCompletedEventHandler(request_UploadFileCompleted);
                            request.UploadProgressChanged += new UploadProgressChangedEventHandler(request_UploadProgressChanged);

                            if (ftpAddress.StartsWith("http"))
                                request.UploadFileAsync(new Uri(httpAddress), "POST", fName);
                            else
                              request.UploadFileAsync(new Uri(ftpAddress), fName);
            
                            listView1.SelectedItems[0].SubItems[8].Text = "Upload started";
                            setupTrial = true;
                            listView1.Enabled = false;
                            goto SETUPTRIAL;
                        }
                        catch (Exception ftpUE)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = ftpUE.ToString();
                            setupTrial = false;
                        }
                        break;
                    case "FTP DOWNLOAD":
                        try
                        {
                            // get a file name and path to be downloaded
                            string fName = replaceVariables(input2);
                            FileInfo toUpload = new FileInfo(fName);
                            // ftp address and credentials
                            string ftpAddress = replaceVariables(input1);
                            string user = "";
                            string password = "";
                            if (ftpAddress.Contains(":") && ftpAddress.Contains("@"))
                            {
                                string usernamePassword = ftpAddress.Remove(ftpAddress.IndexOf("@")).Replace("ftp://", "");
                                user = usernamePassword.Split(':')[0];
                                password = usernamePassword.Split(':')[1];
                            }

                            ftpAddress = ftpAddress.Replace(user + ":" + password + "@", "");// +"/" + toUpload.Name;
                            // get a new FTPwebrequest object
                            WebClient request = new WebClient();

                            // Set up credentials
                            if (user != "" && password != "")
                                request.Credentials = new NetworkCredential(user, password);

                            request.DownloadFileCompleted += new AsyncCompletedEventHandler(DownloadCompleted);
                            request.DownloadProgressChanged += new DownloadProgressChangedEventHandler(ProgressChanged);
                            request.DownloadFileAsync(new Uri(ftpAddress), fName);
                            
                            listView1.SelectedItems[0].SubItems[8].Text = "Download started";
                            setupTrial = true;
                            listView1.Enabled = false;
                            goto SETUPTRIAL;
                        }
                        catch (Exception ftpDE)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = ftpDE.ToString();
                            setupTrial = false;
                        }
                        break;
                    #region <FTP UPLOAD> Test Case
                    case "FTP UPLOAD-OLD":
                        try
                        {
                            // get a file info object to be uploaded
                            string fName = replaceVariables(input1);
                            FileInfo toUpload = new FileInfo(fName);
                            // ftp address and credentials
                            string ftpAddress = replaceVariables(input2);
                            string user = "";
                            string password = "";
                            if (ftpAddress.Contains(":") && ftpAddress.Contains("@"))
                            {
                                string usernamePassword = ftpAddress.Remove(ftpAddress.IndexOf("@")).Replace("ftp://", "");
                                user = usernamePassword.Split(':')[0];
                                password = usernamePassword.Split(':')[1];
                            }

                            ftpAddress = ftpAddress.Replace(user + ":" + password + "@", "");
                            // get a new FTPwebrequest object
                            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpAddress + "/" + toUpload.Name);
                            //Method will be to Upload File
                            request.Method = WebRequestMethods.Ftp.UploadFile;
                            // Set up credentials
                            if (user != "" && password != "")
                                request.Credentials = new NetworkCredential(user, password);
                       
                            // setup stream
                            Stream ftpStream = request.GetRequestStream();
                            FileStream file = File.OpenRead(fName);
                            int length = 1024;
                            byte[] buffer = new byte[length];
                            int bytesRead = 0;
                            //int totalBytesRead = 0;
                            //long bytesToRead = file.Length;
                            //Write the file to the request stream
                            do
                            {
                                bytesRead = file.Read(buffer, 0, length);
                                ftpStream.Write(buffer, 0, bytesRead);
                                //totalBytesRead += bytesRead;
                                //progressBar1.Value = (int) (100 * totalBytesRead / bytesToRead);
                                //Thread.Sleep(10);
                            }
                            while (bytesRead != 0);
                            //Close the streams
                            file.Close();
                            ftpStream.Close();
                            setupTrial = true;
                            listView1.SelectedItems[0].SubItems[8].Text = "Upload complete";
                        }
                        catch (Exception ftpUE)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = ftpUE.ToString();
                            setupTrial = false;
                        }
                        break;
                    #endregion
                    #region <START PROCESS> Test Case
                    case "START PROCESS":
                        try
                        {
                            string spFileName = replaceVariables(input1);
                            string spArguments = replaceVariables(input2);
                            string spWait = replaceVariables(input3);
                            string spVariable = input4;
                            int processWait = 30000;
                            // save current settings
                            if (spFileName.EndsWith("Test Script Runner.exe"))
                                Properties.Settings.Default.Save();
                            // get maximum wait time for process to complete
                            if (spWait != "")
                                Int32.TryParse(spWait, out processWait);

                            string processResult = startProcess(spFileName, spArguments, processWait);

                            if (spVariable != "")
                            {
                                setupTrial = storeVariables(spVariable, processResult, "");
                            }
                            else
                            {
                                listView1.SelectedItems[0].SubItems[8].Text = processResult;
                                setupTrial = true;
                            }
                        }
                        catch (Exception spe)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = spe.ToString();
                        }
                        break;
                    #endregion
                    #region <ZIP> commands test cases
                    case "ZIP":
                        string zipFunction = replaceVariables(input1);
                        string zipArg1 = replaceVariables(input2);
                        string zipArg2 = replaceVariables(input3);
                        string zipArg3 = replaceVariables(input4);
                        setupTrial = zipCommands(zipFunction, zipArg1, zipArg2, zipArg3);
                        break;
                    #endregion
                    case "G2S EVENT STORE":
                        testPassed = selectListViewItem(EventsAndErrorsListView, input1, input2, input4);
                        if (testPassed)
                        {
                            string dataString = getSelectedListViewData(EventsAndErrorsListView, input2);
                            setupTrial = storeVariables(input3, dataString, "");
                        }

                        break;
                    #region <G2S STORE1> Test Case
                    case "G2S MESSAGE STORE":
                        try
                        {
                            string commandToFind = input1;
                            if (commandToFind.Length > 1)
                                commandToFind = replaceVariables(input1);
                            testPassed = selectListViewItem(G2SMessagesListView, commandToFind, input2, input4);
                            if (testPassed)
                            {
                                string dataString = getSelectedListViewDataNew(G2SMessagesListView, input2);
                                setupTrial = storeVariables(input3, dataString, "");
                            }
                            if (passOnFailure)
                            {
                                testPassed = !testPassed;
                                setupTrial = !setupTrial;
                            }
                        }
                        catch (Exception gmse)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = gmse.ToString();
                        }
                        break;
                    case "G2S STORE1":
                        try
                        {
                            testPassed = selectListViewItem(G2SMessagesListView, input1, input2, input4);
                            if (testPassed)
                            {
                                string dataString = getSelectedListViewData(G2SMessagesListView, input2);
                                setupTrial = storeVariables(input3, dataString, "");
                            }
                        }
                        catch (Exception g2s_str1)
                        {
                            testPassed = false;
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = g2s_str1.ToString();

                        }
                        break;
                    
                    #endregion
                    #region <G2S STORE> Test Case
                    case "G2S STORE":
                        //testPassed = findG2sAttributes(input1, input2, input4);
                        testPassed = selectListViewItem(G2SMessagesListView, input1, input2, input4);
                        if (testPassed)
                        {

                            XmlDocument xse = new XmlDocument();
                            xse.LoadXml(G2SMessagesListView.SelectedItems[0].Tag.ToString().Substring(G2SMessagesListView.SelectedItems[0].Tag.ToString().IndexOf("<?xml")));
                            XmlDocument xm = new XmlDocument();
                            try
                            {
                                //xm.LoadXml(xse.GetElementsByTagName("g2s:g2sRequest")[1].ChildNodes[0].Value);
                                xm.LoadXml(xse.GetElementsByTagName("g2sRequest", "http://www.gamingstandards.com/wsdl/g2s/v1.0")[1].ChildNodes[0].Value);
                            }
                            catch
                            {
                                xm.LoadXml(xse.GetElementsByTagName("g2sRequest")[1].ChildNodes[0].Value);
                            }
                            try
                            {
                                //store multiple values
                                if (input2.Contains(","))
                                {
                                    string[] indexes = input3.Split(',');
                                    string[] attributeNames = input2.Split(',');
                                    listView1.SelectedItems[0].SubItems[8].Text = "";
                                    for (int i = 0; i < indexes.Length && i < attributeNames.Length; i++)
                                    {
                                        foreach (XmlNode element in xm.ChildNodes)
                                            if (element.NodeType == XmlNodeType.Element)
                                            {
                                                if (dynamicVariables.ContainsKey(indexes[i]))
                                                    dynamicVariables[indexes[i]] = attributeValueFromxMessage(element, attributeNames[i]);
                                                else
                                                    dynamicVariables.Add(indexes[i], attributeValueFromxMessage(element, attributeNames[i]));
                                                listView1.SelectedItems[0].SubItems[8].Text += indexes[i] + "=\"" + dynamicVariables[indexes[i]] + "\"\r\n";
                                            }
                                    }
                                }
                                // get all instances of a single attribute
                                else if (input3.Contains("StartingVariable") || input3.EndsWith("[]"))
                                {
                                    string attributeName = input2;
                                    string[] values = G2SMessagesListView.SelectedItems[0].Tag.ToString().Replace(attributeName + "=\"", "`").Split('`');
                                    string data = "";
                                    for (int i = 1; i < values.Length; i++)
                                    {
                                        // do not append a comma on the last occurence
                                        if (i == values.Length - 1)
                                            data += values[i].Substring(0, values[i].IndexOf("\""));
                                        else
                                            data += values[i].Substring(0, values[i].IndexOf("\"")) + ",";
                                    }
                                    setupTrial = storeVariables(input3, data, "");
                                }
                                else
                                {
                                    string attributeName = input2;
                                    foreach (XmlNode element in xm.ChildNodes)
                                        if (element.NodeType == XmlNodeType.Element)
                                        {
                                            string index = input3;
                                            //if (dynamicVariables.ContainsKey(index))
                                            //    dynamicVariables[index] = attributeValueFromxMessage(element, attributeName);
                                            //else
                                            //    dynamicVariables.Add(index, attributeValueFromxMessage(element, attributeName));
                                            setupTrial = storeVariables(index, attributeValueFromxMessage(element, attributeName), "");
                                        }
                                }
                            }
                            catch (Exception)
                            {
                                MessageBox.Show("invalid variable name");
                            }

                        }
                        break;
                    #endregion
                    #region <PAD VERIFY> Test Case
                    case "PAD VERIFY":
                        try
                        {
                            string padText = replaceVariables(input1);
                            string pIndex = replaceVariables(input4);
                            string[] padTextLines = padText.Replace("\r\n", "\n").Split('\n');
                            if (padTextBox.Lines.Length > padTextLines.Length)
                            {
                                int index = 1;
                                if (pIndex.StartsWith("MARK"))
                                {
                                    index = padTextBox.Lines.Length - padMark - 2;
                                }
                                else if (pIndex != "")
                                    Int32.TryParse(pIndex, out index);

                                for (int i = 0; !testPassed && i <= index && i < padTextBox.Lines.Length - 1; i++)
                                {
                                    testPassed = wildCardCompare(padTextBox.Lines[padTextBox.Lines.Length - 2 - i], padTextLines[0]);
                                    if (testPassed)
                                        for (int j = 1; j < padTextLines.Length; j++)
                                        {
                                            testPassed = testPassed && wildCardCompare(padTextBox.Lines[padTextBox.Lines.Length - 2 - i + j], padTextLines[j]);
                                        }
                                }
                            }
                            if (testPassed)
                                listView1.SelectedItems[0].SubItems[8].Text = padText + " - was found";
                            else
                                listView1.SelectedItems[0].SubItems[8].Text = padText + " - was not found";
                        }
                        catch (Exception pvexc)
                        {
                            testPassed = false;
                            listView1.SelectedItems[0].SubItems[8].Text = pvexc.ToString();
                        }

                        if (passOnFailure)
                            testPassed = !testPassed;

                        break;
                    #endregion
                    #region <SAS STORE> Test Case
                    case "SAS STORE":
                        //get the index of the message to store
                        int y = 0;
                        if (input4 == "")
                            y = 0;
                        else
                            try
                            {
                                y = Int16.Parse(replaceVariables(input4));
                            }
                            catch
                            {
                                listView1.SelectedItems[0].SubItems[8].Text = "Invalid Integer[Command4]=" + replaceVariables(input4);
                            }
                        //get the delimiter of the message data and the specified sas line
                        string delimiter = replaceVariables(input2);
                        if (sasTextBox.Lines.Length > 1)
                        {
                            string sasLine = sasTextBox.Lines[sasTextBox.Lines.Length - y - 2];
                            //Store data
                            if (input3 == "")
                                setupTrial = storeVariables(input1, sasLine, delimiter);
                            else
                                try
                                {
                                    //remove unwanted text
                                    sasLine = sasLine.Replace("GP RX<= ", string.Empty).Replace("LP RX<= ", string.Empty).Replace(" \n", "\n");
                                    string sseCom3 = replaceVariables(input3);
                                    int offset = 0;
                                    if (sseCom3.Contains(","))
                                    {
                                        offset = 3 * Int32.Parse(sseCom3.Split(',')[0]);
                                        int length = Int32.Parse(sseCom3.Split(',')[1]);
                                        sasLine = sasLine.Substring(offset, (length * 3) - 1);
                                    }
                                    else
                                        sasLine = sasLine.Substring(Int32.Parse(sseCom3) * 3);

                                    setupTrial = storeVariables(input1, sasLine, delimiter);
                                }
                                catch (Exception sse)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = sse.ToString();
                                }
                        }
                        else
                        {
                            //store empty string in output variable
                            setupTrial = storeVariables(input1, "", "");
                        }
                        break;
                    #endregion
                    #region <SAS VERIFY> Test Case
                    case "SAS VERIFY":
                        listView1.SelectedItems[0].SubItems[8].Text = "";
                        string sasText = replaceVariables(input1);
                        string sIndex = replaceVariables(input4);
                        if (sasTextBox.Lines.Length > 1)
                        {
                            int index = 2;
                            if (sIndex.StartsWith("MARK"))
                            {
                                index = sasTextBox.Lines.Length - sasMark - 2;
                            }
                            else if (sIndex != "")
                                try
                                {
                                    index = Int16.Parse(sIndex);
                                }
                                catch { }
                            // update debug1 
                            for (int j = sasTextBox.Lines.Length - index - 2; j <= sasTextBox.Lines.Length - 2; j++)
                                if (j >= 0)
                                    listView1.SelectedItems[0].SubItems[8].Text += sasTextBox.Lines[j] + "\r\n";
                            try
                            {
                                for (int i = 0; !testPassed && i <= index && i < sasTextBox.Lines.Length - 1; i++)
                                {
                                    if (sasTextBox.Lines[sasTextBox.Lines.Length - 2 - i].Replace("GP RX<= ", string.Empty).Replace("LP RX<= ", string.Empty).TrimEnd() == sasText)
                                    {
                                        testPassed = true;
                                    }
                                }
                  
                            }
                            catch (Exception exc)
                            {
                                testPassed = false;
                                listView1.SelectedItems[0].SubItems[8].Text = exc.ToString();
                            }
                        }
                        if (passOnFailure)
                            testPassed = !testPassed;

                        break;
                    #endregion
                    #region <SAS CONTAINS> Test Case
                    case "SAS CONTAINS":
                        if (text.Contains(input1))
                        {
                            testPassed = true;
                        }
                        if (passOnFailure)
                            testPassed = !testPassed;
                        break;
                    #endregion
                    #region <SAS PARSE> Test Case
                    case "SAS PARSE":
                        if (text.Contains("\n"))
                        {
                            int index = 0;
                            string stIndex = replaceVariables(input4);
                            if (stIndex.StartsWith("MARK"))
                            {
                                index = sasTextBox.Lines.Length - sasMark - 2;
                            }
                            else if (stIndex != "")
                                try
                                {
                                    index = Int16.Parse(stIndex);
                                }
                                catch { }

                            for (int j = 0; j <= index && !testPassed; j++)
                                try
                                {
                                    lastRxRecieved = sasTextBox.Lines[sasTextBox.Lines.Length - 2 - j].Replace("GP RX<= ", string.Empty).Replace("LP RX<= ", string.Empty).Replace(" \n", "\n").TrimEnd();
                                    if (lastRxRecieved.Contains("CRC Error"))
                                    {
                                        listView1.SelectedItems[0].SubItems[8].Text = lastRxRecieved + "->CRC ERROR";
                                    }
                                    else if (lastRxRecieved.Contains(" "))
                                    {
                                        listView1.SelectedItems[0].SubItems[8].Text = lastRxRecieved + "\r\nXX ";
                                        string[] recievedData = lastRxRecieved.Split(' ');
                                        string[] testMessage = replaceVariables(input1).Trim().Split(' ');
                                        testPassed = true;
                                        //offset from start index
                                        int start = 0;
                                        if (input2 != "")
                                        {
                                            string startIndex = replaceVariables(input2);
                                            Int32.TryParse(startIndex, out start);
                                            for (int k = 0; k < start; k++)
                                                listView1.SelectedItems[0].SubItems[8].Text = listView1.SelectedItems[0].SubItems[8].Text + "XX ";
                                        }
                                        for (int i = 0; i < testMessage.Length; i++)
                                        {
                                            if (testMessage[i] != "XX")
                                            {
                                                if (testMessage[i] != recievedData[i + 1 + start])
                                                {
                                                    testPassed = false;
                                                }
                                            }
                                            listView1.SelectedItems[0].SubItems[8].Text += testMessage[i] + " ";
                                        }
                                    }
                                    else if (lastRxRecieved == replaceVariables(input1))
                                    {
                                        testPassed = true;
                                        listView1.SelectedItems[0].SubItems[8].Text = lastRxRecieved;
                                    }

                                }
                                catch (Exception excpt)
                                {
                                    testPassed = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = excpt.ToString();
                                }
                            if (passOnFailure)
                                testPassed = !testPassed;
                            if (!testPassed)
                                listView1.SelectedItems[0].SubItems[8].Text = replaceVariables(input1) + " could not be found.";
                        }

                        break;
                    #endregion
                    case "CLEAR LOGS":
                        try
                        {
                            string[] logReferences = replaceVariables(input1).Split(',');
                            for (int i = 0; i < logReferences.Length; i++)
                                switch (logReferences[i])
                                {
                                    case "PAD":
                                        setupTrial = true;
                                        padTextBox.Clear();
                                        padMark = 0;
                                        break;
                                    case "SAS":
                                        setupTrial = true;
                                        sasTextBox.Clear();
                                        sasMark = 0;
                                        break;
                                    case "G2S MESSAGES":
                                        setupTrial = true;
                                        G2SMessagesListView.Items.Clear();
                                        g2sMessageMark = 0;
                                        break;
                                    case "G2S EVENTS":
                                        setupTrial = true;
                                        EventsAndErrorsListView.Items.Clear();
                                        g2sEventMark = -1;
                                        break;
                                    case "ALL":
                                        setupTrial = true;
                                        sasTextBox.Clear();
                                        sasMark = 0;
                                        padTextBox.Clear();
                                        padMark = 0;
                                        G2SMessagesListView.Items.Clear();
                                        g2sMessageMark = 0;
                                        EventsAndErrorsListView.Items.Clear();
                                        g2sEventMark = -1;
                                        break;
                                    default:
                                        listView1.SelectedItems[0].SubItems[8].Text += logReferences[i] + " not supported(PAD, SAS, G2S MESSAGES, G2S EVENTS, or ALL)\r\n";
                                        break;
                                }
                        }
                        catch (Exception logsException)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = logsException.ToString();
                        }
                        break;
                    case "RUN CODE":
                        // get the code snippet to run
                        string codeSnippet = replaceVariables(input1);
                        // run the code snippet
                        // scriptExecuter method
                        //ScriptExecuter csExecuter = new ScriptExecuter();
                        //string csResult = csExecuter.Execute(codeSnippet);
                        //string compiledCode = csExecuter.CompiledSource;
                        //code dom method
                        List<String> ReferencedAssemblies = new List<string>();
                        ReferencedAssemblies.Add(Application.StartupPath + "\\egmfactory.dll");
                        ReferencedAssemblies.Add(Application.StartupPath + "\\IGT.PA.Framework.Common.dll");
                        ReferencedAssemblies.Add(Application.StartupPath + "\\IGT.PA.Framework.EgmClients.Avp.dll");
                        ReferencedAssemblies.Add(Application.StartupPath + "\\IGT.PA.Framework.EgmClients.Bronx.dll");
                        ReferencedAssemblies.Add(Application.StartupPath + "\\IGT.PA.Framework.EgmClients.Interfaces.dll");
                        ReferencedAssemblies.Add(Application.StartupPath + "\\IGT.PA.Framework.EgmClients.Sas.dll");
                        ReferencedAssemblies.Add(Application.StartupPath + "\\Nimbus.dll");
                        ReferencedAssemblies.Add(Application.StartupPath + "\\IGT.SQES.CodeDominator.dll");
                        ReferencedAssemblies.Add(Application.StartupPath + "\\UTPAPI.dll");
                        ReferencedAssemblies.Add(Application.StartupPath + "\\WebSocketLib.dll");
                        List<String> NamespaceImports = new List<string>();
                        NamespaceImports.Add("IGT.PA.Framework.EgmClients");
                        NamespaceImports.Add("IGT.PA.Framework.EgmClients.Common");
                        NamespaceImports.Add("IGT.PA.Framework.EgmClients.Avp");
                        NamespaceImports.Add("IGT.PA.Framework.EgmClients.Bronx");
                        NamespaceImports.Add("IGT.PA.Framework.EgmClients.Interfaces");
                        NamespaceImports.Add("IGT.PA.Framework.EgmClients.Interfaces.Enumerations");
                        NamespaceImports.Add("IGT.PA.Framework.EgmClients.Sas");
                        NamespaceImports.Add("IGT.SQES.CodeDominator");
                        NamespaceImports.Add("UTPAPI");
                        NamespaceImports.Add("UTPAPI.Exceptions");

                        CodeDomWrapper myCodeDom = new CodeDomWrapper("RuntimeScriptExecuter", "Executer", "Execute", "result", codeSnippet, ReferencedAssemblies, NamespaceImports);
                        string compileResult = myCodeDom.CompilerResult;
                        string compiledCode = myCodeDom.CompiledSource;
                        string csResult = "";
                        if (!compileResult.ToUpper().Contains("ERROR"))
                        {
                            // run the evaluation function
                            csResult = myCodeDom.RunCode();
                        }
                        else
                        {
                            csResult = compileResult;
                        }
                        //check if there were any errors in the code snippet.
                        if (csResult.StartsWith("COMPILE ERROR: ") || csResult.StartsWith("RUNTIME ERROR:"))
                        {
                            testPassed = false;
                            listView1.SelectedItems[0].SubItems[8].Text = csResult;
                        }
                        //store the result
                        else if (input4 != "")
                        {
                            string csDelim = "";
                            if (input3 != "")
                                csDelim = replaceVariables(input3);
                            setupTrial = storeVariables(input4, csResult, csDelim);
                        }
                        //check the pass criteria
                        else if (input2 != "")
                        {
                            string passCriteria = input2.Replace("result", csResult).Replace("Result", csResult);
                            passCriteria = replaceVariables(passCriteria);
                            EquationSolver mySolver = new EquationSolver();
                            string eResult = mySolver.Solve(passCriteria);
                            if (eResult.ToLower() == "true")
                                testPassed = true;
                            else
                                testPassed = false;
                            // update debug results
                            listView1.SelectedItems[0].SubItems[8].Text = passCriteria + " is " + eResult;
                            
                        }
                        //pass with void method and display compile code
                        else
                        {
                            setupTrial = true;
                            listView1.SelectedItems[0].SubItems[8].Text = "Result = " + csResult + "\r\nCompiled Code =\r\n" + compiledCode;
                        }
                        break;
                    #region <VARIABLE VERIFY> Test Cases
                    case "VARIABLE VERIFY":
                        try
                        {
                            testPassed = logicalExpression(input1);

                            if (passOnFailure)
                                testPassed = !testPassed;

                            listView1.SelectedItems[0].SubItems[8].Text = replaceVariables(input1) + " is " + testPassed.ToString();
                        }
                        catch
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = "Invalid Arguments";
                        }
                        break;
                    #endregion
                    #region <VARIABLE EQUATION> Test Cases
                    case "VARIABLE EQUATION":
                        setupTrial = true;
                        switch (input1)
                        {
                            case "SCRATCH":
                             
                                try
                                {
string result;
//get default gateway
foreach (System.Net.NetworkInformation.NetworkInterface f in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())
    if (f.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up)
    {
        foreach (System.Net.NetworkInformation.GatewayIPAddressInformation d in f.GetIPProperties().GatewayAddresses)
        {
            string gatewayAddress = d.Address.ToString();
            break;
        }
    }

//pasted
DateTime time1 = DateTime.Now;
IEgm egmInterface = EgmFactory.GetEgm("10.21.161.110", Application.StartupPath);
DateTime time2 = DateTime.Now;
egmInterface.Connect();
DateTime time3 = DateTime.Now;

if (!egmInterface.Configure.Network.AutoDetectNetworkSettings)
{
    egmInterface.Configure.Network.DefaultGateway = "varHostGateway";
    egmInterface.Configure.Network.Netmask = "varHostNetmask";
    egmInterface.Configure.Network.BroadcastAddress = "varHostBroadcast";
    egmInterface.Configure.Network.DNS1 = "varHostDns1";

}


egmInterface.KeySwitches[(int)SwitchType.Jackpot].Cycle();
Thread.Sleep(3000);
egmInterface.KeySwitches[(int)SwitchType.Jackpot].Cycle();
egmInterface.Api.PressButton(1, true);
egmInterface.ConfigureColdBootTouchScreen(0);
Thread.Sleep(2000);
egmInterface.ConfigureColdBootTouchScreen(1);

IEgm egm = new BronxEgm("10.21.161.110") { ConfigPath = @"C:\AutomationFramework\XMLs" };
                 
result = egmInterface.ActiveGame.Paytable.GetPaytableData();
if (egmInterface.GamePlatform == GamePlatform.Bronx)
{
    BronxEgmApi brnxApi = egmInterface.Api as BronxEgmApi;
                                        brnxApi.ClearBillMeters();
    brnxApi.AddPerfCounter("Processor", "% Processor Time", "0", 2000);
                                        brnxApi.PressButton(8, true);
                                        string[] systemLogs = brnxApi.GetSystemErrorLog();                        
    string meterName = "MasterMeterNames::AMOUNT_PLAYED_CASHABLE,Master";
    var meterValue = brnxApi.GetMeterBySymbolicName(meterName);
                                        var eFiles = brnxApi.GetDirectoryFileList(@"C:\IGTRuntime\AVP\Configuration\Boot");
                                        var rFiles = brnxApi.GetDirectoryFileList(@"C:\IGTRuntime\Games\Game020001F1PM02\Registries");
                                        var bFiles = brnxApi.GetMachineBootRegistryList();
                                        meterName = meterValue.Name;
                                        bool sas1 = egm.IsProtocolInstalled(InstalledProtocols.SerialSas1); 
                                        if (sas1)
                                        {
                                            egmInterface.Configure.Protocol<IGT.PA.Framework.EgmClients.Common.Protocol.ProtocolSas>().ComPort = COMPort.COMM_1;
                                            egmInterface.Configure.Protocol<IGT.PA.Framework.EgmClients.Common.Protocol.ProtocolSas>().Poll = 0;
                                            egmInterface.Configure.Protocol<IGT.PA.Framework.EgmClients.Common.Protocol.ProtocolSas>().Settings.Enabled = false;
                                        }
                                    }
//get cabinet information
//egmInterface.Configure.Attract.GameSelectionMenuIdleBehavior = GameSelectionMenuIdleBehaviorType.Cycle_enabled_themes;
egmInterface.Configure.Network.AutoDetectNetworkSettings = true;
egmInterface.Configure.CashHandling.MonetaryTypeOptions.NativeMonetaryType = MonetaryTypes.ALBANIA;
egmInterface.Configure.CashHandling.MonetaryTypeOptions.WholeCurrencySymbol = "$";
egmInterface.Configure.CashHandling.LimitOptions.MaxCancellableHandpayLimit = 100;
egmInterface.Configure.Clock.CurrentTime = DateTime.Now;
egmInterface.Configure.Clock.LocalTime = DateTime.Now;

result = egmInterface.Configure.Machine.Cabinet.CabinetSerialNumber;
result += "," + egmInterface.Configure.Machine.Cabinet.CabinetAssetNumber.ToString();
result += "," + egmInterface.Configure.Machine.Cabinet.MachineFloorLocation;

System.Collections.Generic.List<ITheme> egmThemes = egmInterface.Themes;

foreach (ITheme theme in egmThemes)
{
    egmInterface.Themes.Remove(theme);
    System.Collections.Generic.List<IGameVariation> games = theme.GameVariations;
    foreach (IGameVariation game in games)
    {
        if (game.Paytable.Name == "AVV01234")
        {
            game.Disable();
            if (game.IsEnabled)
            { }
            var api = egmInterface.Api as IGT.PA.Framework.EgmClients.Common.CommonEgmApi;
            int[] denoms = new int[5] {1, 2, 3, 5, 10};
            api.SetGameDenoms(game.Id, denoms);
            game.Activate(5);
            api.EnableGame(game.Id, true);
            //api.SwitchGame(game.Id, game.Denominations[0]);
            result = game.Paytable.Name + " was enabled";
            api.Disconnect();
            //return result;
        }
        result += game.Paytable.Name + "\n";
    }
                                        
}


egmInterface.ActiveGame.Disable();
egmInterface.Disconnect();
DateTime time4 = DateTime.Now;  
setupTrial = true;
//result = egmInterface.ActiveGame.Paytable.GetPaytableData();


                                }
                                catch (Exception rex)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = rex.ToString();
                                }
                               
                                break;
                            case "EQUATION":
                                try
                                {
                                    // get the equation
                                    string myEquation = replaceVariables(input2);
                                    // instaniate equation solver
                                    EquationSolver mySolver = new EquationSolver();
                                    string myResult = mySolver.Solve(myEquation);
                                    setupTrial = storeVariables(input4, myResult, "");

                                }
                                catch (Exception veee)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = veee.ToString();
                                }
                                break;
                            case "EXPRESSION":
                                try
                                {
                                    string expression = replaceVariables(input2);
                                    string type = replaceVariables(input3);
                                    Type t = Type.GetType(type);
                                    DataTable myTable = new DataTable(type);
                                    //dataTable.Columns.Add("col1", t, expression);
                                    //dataTable.Rows.Add(new object[] { });
                                    //string expResult = dataTable.Rows[0][0].ToString();
                                    DataColumn myColumn = new DataColumn();
                                    myColumn.DataType = t;
                                    myColumn.ColumnName = "col1";
                                    myColumn.Expression = expression;
                                    myTable.Columns.Add(myColumn);
                                    myTable.Rows.Add(new object[] { });
                                    string expResult = myTable.Rows[0][0].ToString();
                                    setupTrial = storeVariables(input4, expResult, "");
                                }
                                catch (Exception ee)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = ee.ToString();
                                }
                                    break;
                           #region <ADD> Equation
                            case "ADD":
                                // time addition
                                if (replaceVariables(input2).Contains(":") && replaceVariables(input3).Contains(":"))
                                {
                                    string index = input4;
                                    DateTime time = DateTime.Parse(replaceVariables(input2));
                                    string[] duration = replaceVariables(input3).Split(':');
                                    System.TimeSpan span = new System.TimeSpan(0, 0, 0, 0);
                                    if (duration.Length == 4)
                                        span = new TimeSpan(Int32.Parse(duration[0]), Int32.Parse(duration[1]), Int32.Parse(duration[2]), Int32.Parse(duration[3]));
                                    else if (duration.Length == 3)
                                        span = new TimeSpan(0, Int32.Parse(duration[0]), Int32.Parse(duration[1]), Int32.Parse(duration[2]));
                                    else if (duration.Length == 2)
                                        span = new TimeSpan(0, 0, Int32.Parse(duration[0]), Int32.Parse(duration[1]));

                                    time = time.Add(span);
                                    setupTrial = storeVariables(index, time.ToString("yyyy-MM-dd'T'HH:mm:sszzz"), ",");
                                    //MessageBox.Show(time.ToString("yyyy-MM-dd'T'HH:mm:ssZ"));
                                }
                                else
                                {
                                    try //integer Addition
                                    {
                                        string add1 = replaceVariables(input2);
                                        string add2 = replaceVariables(input3);
                                        long addResult = 0;
                                        if (add1.Contains(","))
                                        {
                                            string[] addValues = add1.Split(',');
                                            foreach (string value in addValues)
                                                addResult += Int64.Parse(value);
                                        }
                                        else
                                            addResult = Int64.Parse(add1) + Int64.Parse(add2);
                                        //store addResult
                                        setupTrial = storeVariables(input4, addResult.ToString(), ",");

                                    }
                                    catch
                                    {
                                        try //string concatenation
                                        {
                                            string concatResult = replaceVariables(input2) + replaceVariables(input3);
                                            setupTrial = storeVariables(input4, concatResult, ",");
                                        }
                                        catch
                                        {
                                            listView1.SelectedItems[0].SubItems[8].Text = "Invalid Variable Name";
                                            setupTrial = false;
                                        }
                                    }
                                }
                                break;
                            #endregion
                            #region <SUBTRACT> Equation
                            case "SUBTRACT":
                                // subtracting time
                                if (replaceVariables(input2).Contains(":") && replaceVariables(input3).Contains(":"))
                                {
                                    DateTime time = DateTime.Parse(replaceVariables(input2));
                                    string[] duration = replaceVariables(input3).Split(':');
                                    System.TimeSpan span = new System.TimeSpan(0, 0, 0, 0);
                                    if (duration.Length == 4)
                                        span = new TimeSpan(Int32.Parse(duration[0]), Int32.Parse(duration[1]), Int32.Parse(duration[2]), Int32.Parse(duration[3]));
                                    else if (duration.Length == 3)
                                        span = new TimeSpan(0, Int32.Parse(duration[0]), Int32.Parse(duration[1]), Int32.Parse(duration[2]));
                                    else if (duration.Length == 2)
                                        span = new TimeSpan(0, 0, Int32.Parse(duration[0]), Int32.Parse(duration[1]));

                                    time = time.Subtract(span);
                                    setupTrial = storeVariables(input4, time.ToString("yyyy-MM-dd'T'HH:mm:sszzz"), ",");
                                    //MessageBox.Show(time.ToString("yyyy-MM-dd'T'HH:mm:ssZ"));
                                }
                                else
                                {
                                    try
                                    {
                                        long concatResult = Int64.Parse(replaceVariables(input2)) - Int64.Parse(replaceVariables(input3));
                                        setupTrial = storeVariables(input4, concatResult.ToString(), ",");
                                    }
                                    catch
                                    {
                                        listView1.SelectedItems[0].SubItems[8].Text = "Non Integer Value";
                                        setupTrial = false;
                                    }
                                }
                                break;
                            #endregion
                            #region <MULTIPLY> Equation
                            case "MULTIPLY":
                                string mult1 = replaceVariables(input2);
                                string mult2 = replaceVariables(input3);
                                try
                                {
                                    long multResult = Int64.Parse(mult1) * Int64.Parse(mult2);
                                    setupTrial = storeVariables(input4, multResult.ToString(), ",");
                                }
                                catch
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = mult1 + " * " + mult2 + " = Non Integer Value";
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <DIVIDE> Equation
                            case "DIVIDE":
                                string div1 = replaceVariables(input2);
                                string div2 = replaceVariables(input3);
                                try
                                {
                                    long divResult = Int64.Parse(div1) / Int64.Parse(div2);
                                    setupTrial = storeVariables(input4, divResult.ToString(), ",");
                                }
                                catch
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = div1 + " / " + div2 + " = Non Integer Value";
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <FDIVIDE> FloatingPointDivide Equation
                            case "FDIVIDE":
                                string fDiv1 = replaceVariables(input2);
                                string fDiv2 = replaceVariables(input3);
                                try
                                {
                                    double numerator = Convert.ToDouble(fDiv1);
                                    double denominator = Convert.ToDouble(fDiv2);
                                    double divResult = numerator / denominator;
                                    setupTrial = storeVariables(input4, divResult.ToString(), ",");
                                }
                                catch
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = fDiv1 + " / " + fDiv2 + " = Non Floating Type value";
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <RANDOM> RNG Equation
                            case "RANDOM":
                                try
                                {
                                    string randResult;
                                    double max = double.Parse(replaceVariables(input3));
                                    double min = double.Parse(replaceVariables(input2));
                                    Random random = new Random();
                                    if (max >= min && max > 2147483646)
                                    {
                                        double mult = random.NextDouble(); //0.999,0.111,.222,etc 0.0-1.0
                                        randResult = ((long)(max - (mult * (max - min + 1)))).ToString();
                                    }
                                    else if ((max % 1 != 0) || (min % 1 != 0))
                                    {
                                        randResult = (min + (random.NextDouble() * (max - min))).ToString("N5");
                                    }
                                    else
                                    {
                                        
                                        int arg1 = Int32.Parse(replaceVariables(input2));
                                        int arg2 = Int32.Parse(replaceVariables(input3));

                                        if (arg2 >= arg1)
                                            randResult = (random.Next(arg1, arg2 + 1)).ToString();
                                        else
                                            randResult = (random.Next(arg2, arg1 + 1)).ToString();
                                    }
                                    setupTrial = storeVariables(input4, randResult, ",");
                                }
                                catch
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = "Non Integer Value";
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <TIMESPAN> Equation
                            case "TIMESPAN":
                                try
                                {
                                    DateTime time1 = DateTime.Parse(replaceVariables(input2));
                                    DateTime time2 = DateTime.Parse(replaceVariables(input3));
                                    System.TimeSpan span = time2 - time1;
                                    //string msTimeSpan = span.TotalMilliseconds.ToString();
                                    setupTrial = storeVariables(input4, span.TotalSeconds.ToString(), ",");
                                    //MessageBox.Show(time.ToString("yyyy-MM-dd'T'HH:mm:ssZ"));
                                }
                                catch (Exception exc)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = exc.ToString();
                                }
                                break;
                            #endregion.
                            #region <CONCATENATE> Equation
                            case "CONCATENATE":

                                try //string concatenation
                                {
                                    string concatResult = replaceVariables(input2) + replaceVariables(input3);
                                    setupTrial = storeVariables(input4, concatResult, ",");
                                }
                                catch
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = "Invalid Variable Name";
                                    setupTrial = false;
                                }

                                break;
                            #endregion
                            #region <REMOVE> Equation
                            case "REMOVE":
                                try
                                {
                                    string original = replaceVariables(input2);
                                    string offset = replaceVariables(input3);
                                    string removeResult = "";
                                    if (offset.Contains(","))
                                    {
                                        int startIndex = Int32.Parse(offset.Split(',')[0]);
                                        int count = Int32.Parse(offset.Split(',')[1]);
                                        if (startIndex < 0)
                                            startIndex = original.Length + startIndex;
                                        removeResult = original.Remove(startIndex, count);
                                    }
                                    else
                                    {
                                        int startIndex = Int32.Parse(offset);
                                        if (startIndex < 0)
                                            startIndex = original.Length + startIndex;
                                        removeResult = original.Remove(startIndex);
                                    }
                                    setupTrial = storeVariables(input4, removeResult, "");
                                }
                                catch (Exception rve)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = rve.ToString();
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <REPLACE> Equation
                            case "REPLACE":
                                try
                                {
                                    string command3 = replaceVariables(input3);
                                    string arg1 = command3.Substring(0, command3.IndexOf(","));
                                    string arg2 = command3.Substring(command3.IndexOf(",") + 1);
                                    if (command3.StartsWith(",,"))
                                    {
                                        arg1 = ",";
                                        if (command3.Length == 2)
                                            arg2 = "";
                                        else
                                            arg2 = command3.Substring(2);
                                    }
                                    string replaceResult;
                                    if (replaceVariables(input2).Contains(arg1))
                                        replaceResult = replaceVariables(input2).Replace(arg1, arg2);
                                    else
                                        replaceResult = replaceVariables(input2);

                                    setupTrial = storeVariables(input4, replaceResult, ",");
                                }
                                catch
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = "Unexpected Arguments: Command2=any string or valid variable; Command3=Old Text,New Text; Command4=Variable to store result";
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <STRINGTOSAS> Equation
                            case "STRINGTOSAS":
                                try
                                {
                                    string orig = replaceVariables(input2);
                                    int number = Int32.Parse(replaceVariables(input3));
                                    string Variable = input4;
                                    string stsResult = stringToSAS(orig, number);
                                    setupTrial = storeVariables(Variable, stsResult, ",");
                                    //listView1.SelectedItems[0].SubItems[8].Text = stsResult;
                                }
                                catch (Exception stos)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = stos.ToString();
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <PADLEFT> Equation
                            case "PADLEFT":
                                try
                                {
                                    string plo = replaceVariables(input2);
                                    string pldata = replaceVariables(input3);
                                    int plpad = Int32.Parse(pldata.Split(',')[0]);
                                    char plchar = pldata[pldata.Length - 1];
                                    string plvar = input4;
                                    string plres = plo.PadLeft(plpad, plchar);
                                    setupTrial = storeVariables(plvar, plres, "");
                                    //listView1.SelectedItems[0].SubItems[8].Text = plres;
                                }
                                catch (Exception ple)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = ple.ToString();
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <PADRIGHT> Equation
                            case "PADRIGHT":
                                try
                                {
                                    string pro = replaceVariables(input2);
                                    string prdata = replaceVariables(input3);
                                    int prpad = Int32.Parse(prdata.Split(',')[0]);
                                    char prchar = prdata[prdata.Length - 1];
                                    string prvar = input4;
                                    string prres = pro.PadRight(prpad, prchar);
                                    setupTrial = storeVariables(prvar, prres, "");
                                    //listView1.SelectedItems[0].SubItems[8].Text = plres;
                                }
                                catch (Exception pre)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = pre.ToString();
                                    setupTrial = false;
                                }
                                break;
                                #endregion
                            #region <HEXTODECIMAL> Equation
                            case "HEXTODECIMAL":
                                try
                                {
                                    string hexVal = replaceVariables(input2);
                                    string varData = input4;
                                    if (hexVal.Contains(","))
                                    {
                                        string[] hexVals = hexVal.Split(',');
                                        string decVals = "";
                                        foreach (string val in hexVals)
                                            decVals += Int32.Parse(val, System.Globalization.NumberStyles.AllowHexSpecifier).ToString() + ",";

                                        decVals = decVals.Substring(0, decVals.Length - 1);
                                        //listView1.SelectedItems[0].SubItems[8].Text = decVals;
                                        setupTrial = storeVariables(varData, decVals, ",");
                                    }
                                    else
                                    {
                                        string decVal = Int32.Parse(hexVal, System.Globalization.NumberStyles.AllowHexSpecifier).ToString();
                                        //listView1.SelectedItems[0].SubItems[8].Text = decVal;
                                        setupTrial = storeVariables(varData, decVal, ",");
                                    }
                                }
                                catch (Exception htod)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = htod.ToString();
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <DECIMALTOHEX> Equation
                            case "DECIMALTOHEX":
                                try
                                {
                                    string decVal = replaceVariables(input2);
                                    string varData = input4;
                                    if (decVal.Contains(","))
                                    {
                                        string[] decVals = decVal.Split(',');
                                        string hexVals = "";
                                        foreach (string val in decVals)
                                            hexVals += Int32.Parse(val).ToString("X2") + ",";

                                        hexVals = hexVals.Substring(0, hexVals.Length - 1);
                                        //listView1.SelectedItems[0].SubItems[8].Text = hexVals;
                                        setupTrial = storeVariables(varData, hexVals, ",");
                                    }
                                    else
                                    {
                                        string hexVal = Int32.Parse(decVal).ToString("X2");
                                        //listView1.SelectedItems[0].SubItems[8].Text = hexVal;
                                        setupTrial = storeVariables(varData, hexVal, ",");
                                    }
                                }
                                catch (Exception dtoh)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = dtoh.ToString();
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <STRINGTOHEX> Equation
                            case "STRINGTOHEX":
                                try
                                {
                                    string inputString = replaceVariables(input2);
                                    string sDelim = input3;
                                    if (sDelim == "")
                                        sDelim = ",";
                                    string hexResult = convertToHex(inputString, sDelim);
                                    setupTrial = storeVariables(input4, hexResult, "");

                                }
                                catch (Exception stoh)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = stoh.ToString();
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <XASCIITOSTRING> Equation
                            case "XASCIITOSTRING":
                                try
                                {
                                    string ASCII = replaceVariables(input2);
                                    string aDelim = input3;
                                    string aResult = "";
                                    if (aDelim == "")
                                        aDelim = ",";
                                    else
                                    {
                                        ASCII = ASCII.Replace(aDelim, ",");
                                        aDelim = ",";
                                    }

                                    if (ASCII.Contains(aDelim))
                                    {
                                        string[] ASCIIarray = ASCII.Split(',');

                                        foreach (string item in ASCIIarray)
                                        {
                                            aResult += (Char)Int32.Parse(item, System.Globalization.NumberStyles.AllowHexSpecifier);
                                        }
                                    }
                                    else
                                        aResult += (Char)Int32.Parse(ASCII, System.Globalization.NumberStyles.AllowHexSpecifier);

                                    setupTrial = storeVariables(input4, aResult, aDelim);
                                    //listView1.SelectedItems[0].SubItems[8].Text = aResult;
                                }
                                catch (Exception atos)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = atos.ToString();
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <SPLIT> Equation
                            case "SPLIT":
                                try
                                {
                                    string data = replaceVariables(input2);
                                    string delim = replaceVariables(input3);
                                    if (delim == "")
                                        delim = ",";
                                    else if (delim == "LineEnd")
                                    {
                                        delim = "\n";
                                        data = data.Replace("\r", "");
                                    }
                                    else if (delim == "Tab")
                                    {
                                        delim = "\t";
                                    }
                                    string startingVariable = input4;

                                    setupTrial = storeVariables(startingVariable, data, delim);
                                }
                                catch
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = "Unexpected Arguments: Command2=any data string or valid variable; Command3=delimiter string; Command4=StartingVariable to store results in";
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <INDEXOF>
                            case "INDEXOF":
                                try
                                {
                                    string ioText = replaceVariables(input2);
                                    string[] ioArgs = input3.Split(',');
                                    Int64 ioResult = -1;
                                    if (ioArgs.Length < 2)
                                        ioResult = ioText.IndexOf(replaceVariables(ioArgs[0]));
                                    else if (ioArgs.Length < 3)
                                    {
                                        string sValue = replaceVariables(ioArgs[0]);
                                        Int32 ioOffset = Int32.Parse(replaceVariables(ioArgs[1]));
                                        ioResult = ioText.IndexOf(sValue, ioOffset);
                                    }
                                    else
                                    {
                                        string sValue = replaceVariables(ioArgs[0]);
                                        Int32 ioOffset = Int32.Parse(replaceVariables(ioArgs[1]));
                                        Int32 ioCount = Int32.Parse(replaceVariables(ioArgs[2]));
                                        ioResult = ioText.IndexOf(sValue, ioOffset, ioCount);
                                    }
                                    setupTrial = storeVariables(input4, ioResult.ToString(), "");
                                }
                                catch(Exception IOe)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = IOe.ToString();
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <LASTINDEXOF>
                            case "LASTINDEXOF":
                                try
                                {
                                    string lioText = replaceVariables(input2);
                                    string[] lioArgs = input3.Split(',');
                                    Int64 lioResult = -1;
                                    if (lioArgs.Length < 2)
                                        lioResult = lioText.LastIndexOf(replaceVariables(lioArgs[0]));
                                    else if (lioArgs.Length < 3)
                                    {
                                        string sValue = replaceVariables(lioArgs[0]);
                                        Int32 lioOffset = Int32.Parse(replaceVariables(lioArgs[1]));
                                        lioResult = lioText.LastIndexOf(sValue, lioOffset);
                                    }
                                    else
                                    {
                                        string sValue = replaceVariables(lioArgs[0]);
                                        Int32 lioOffset = Int32.Parse(replaceVariables(lioArgs[1]));
                                        Int32 lioCount = Int32.Parse(replaceVariables(lioArgs[2]));
                                        lioResult = lioText.LastIndexOf(sValue, lioOffset, lioCount);
                                    }
                                    setupTrial = storeVariables(input4, lioResult.ToString(), "");
                                }
                                catch (Exception LIOe)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = LIOe.ToString();
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <LENGTH> Equation
                            case "LENGTH":
                                try
                                {
                                    string word = replaceVariables(input2);
                                    setupTrial = storeVariables(input4, word.Length.ToString(), "");
                                }
                                catch (Exception le)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = le.ToString();
                                    setupTrial = false;
                                }
                                break; 
                            #endregion
                            #region <SUBSTRING> Equation
                            case "SUBSTRING":
                                try
                                {
                                    string data = replaceVariables(input2);
                                    int startIndex = 0;
                                    string subsResult;
                                    if (replaceVariables(input3).Contains(","))
                                    {
                                        string[] values = replaceVariables(input3).Split(',');
                                        startIndex = Int32.Parse(values[0]);
                                        if (startIndex < 0)
                                            startIndex = data.Length + startIndex;
                                        int length = Int32.Parse(values[1]);
                                        subsResult = data.Substring(startIndex, length);
                                    }
                                    else
                                    {
                                        startIndex = Int32.Parse(replaceVariables(input3));
                                        if (startIndex < 0)
                                            startIndex = data.Length + startIndex;
                                        subsResult = data.Substring(startIndex);
                                    }
                                    setupTrial = storeVariables(input4, subsResult, ",");
                                }
                                catch
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = "Unexpected Arguments: Command2=any string or valid variable; Command3=startIndex,Length; Command4=Variable to store result";
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <GETINNERTEXT> Equation
                            case "GETINNERTEXT":
                                try
                                {
                                    string gitText = replaceVariables(input2);
                                    string gitOuterText = replaceVariables(input3);
                                    if (gitOuterText.Contains("LineEnd"))
                                    {
                                        gitOuterText = gitOuterText.Replace("LineEnd", "\n");
                                        gitText = gitText.Replace("\r", "");
                                    }
                                    string gitResult = getInnerText(gitText, gitOuterText);
                                    setupTrial = storeVariables(input4, gitResult, ",");
                                }
                                catch (Exception gite)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = gite.ToString();
                                }
                                break; 
                            #endregion
                            #region <INSERT> Equation
                            case "INSERT":
                                try
                                {
                                    string insertData = replaceVariables(input2);
                                    string insertParams = replaceVariables(input3);
                                    string insertVars = input4;
                                    int insertIndex = Int32.Parse(insertParams.Split(',')[0]);
                                    if (insertIndex < 0)
                                        insertIndex = insertData.Length + insertIndex;
                                    string insertResult = insertData.Insert(insertIndex, insertParams.Substring(insertParams.IndexOf(",") + 1));
                                    setupTrial = storeVariables(insertVars, insertResult, ",");
                                }
                                catch (Exception iE)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = iE.ToString();
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            #region <TOTITLECASE> Equation
                            case "CAPITALIZE":
                                try
                                {
                                    string cOriginal = replaceVariables(input2);
                                    string cDelim = replaceVariables(input3);
                                    string cVariables = input4;
                                    if (cDelim == "")
                                        cDelim = ",";
                                    string[] cSplitData = cOriginal.Replace(cDelim, ",").Split(',');
                                    string cResult = "";
                                    for (int i = 0; i < cSplitData.Length; i++)
                                    {
                                        string s = cSplitData[i];
                                        cResult = cResult + char.ToUpper(s[0]) + s.Substring(1) + ",";
                                    }
                                    // remove the last comma
                                    cResult = cResult.Remove(cResult.Length - 1);

                                    setupTrial = storeVariables(cVariables, cResult, "");
                                }
                                catch (Exception ttcE)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = ttcE.ToString();
                                    setupTrial = false;
                                }
                                break;
                            #endregion
                            case "ISNULL":
                                try
                                {
                                    string isNullInput = input2;
                                    string isNullValue = replaceVariables(input3);
                                    string isNullOutput = input4;
                                    if (dynamicVariables.ContainsKey(input2))
                                    {
                                        setupTrial = true;
                                        listView1.SelectedItems[0].SubItems[8].Text = input2 + " is already equal to: " + replaceVariables(input2);
                                    }
                                    else
                                    {
                                        setupTrial = storeVariables(isNullOutput, isNullValue, "");

                                    }
                                }
                                catch(Exception ine)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = ine.ToString();
                                }
                                break;
                            #region <IF> Equation
                            case "IF":
                                string Command2 = input2;
                                string[] results = input3.Split(',');
                                // get true result
                                results[0] = replaceVariables(results[0]);
                                // get false result
                                if (results.Length > 1)
                                    results[1] = replaceVariables(results[1]);
                                // Equals comparison - original 
                                if (Command2.Contains(","))
                                    Command2 = Command2.Replace(",", "=");
                                // Logical Comparison
                                if (Regex.IsMatch(Command2, "(<|>|=)+"))
                                    try
                                    {
                                        if (logicalExpression(Command2))
                                            setupTrial = storeVariables(input4, results[0], ",");
                                        else if (results.Length > 1)
                                            setupTrial = storeVariables(input4, results[1], ",");
                                        else
                                        {
                                            setupTrial = true;
                                            listView1.SelectedItems[0].SubItems[8].Text = "No results were saved - The False result was not specified";
                                        }
                                    }
                                    catch
                                    {
                                        listView1.SelectedItems[0].SubItems[8].Text = "Invalid argurments: <IF> <input1OPERANDinput2> <trueResult,falseResult> <resultVariable>";
                                        setupTrial = false;
                                    }

                                break;
                            #endregion
                            #region <EQUALS> Equation
                            case "EQUALS":
                                //string resultVariable = input4;
                                try
                                {
                                    string data = replaceVariables(input2);
                                    string variableData = input4;
                                    string eqDelim = ",";
                                    if (input3 != "")
                                        eqDelim = replaceVariables(input3);
                                    setupTrial = storeVariables(variableData, data, eqDelim);
                                
                                }
                                catch (Exception vee)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = vee.ToString();
                                }
                                break;
                            #endregion
                            #region <CLEAR> Equation
                            case "CLEAR":
                                //string resultVariable = input4;
                                try
                                {
                                    string eqDelim = ",";
                                    if (input3 != "")
                                        eqDelim = replaceVariables(input3);
                                    string[] variableNames = input2.Split(eqDelim[0]);
                                    listView1.SelectedItems[0].SubItems[8].Text = "";
                                    for (int i = 0; i < variableNames.Length; i++)
                                    {
                                        if (variableNames[i].Contains("*"))
                                        {
                                            for (int n = dynamicVariables.Count - 1; n >= 0; n--)
                                            {
                                                string[] mask = variableNames[i].Split('*');
                                                bool deleteVariable = true;
                                                for (int j = 0; j < mask.Length; j++)
                                                {
                                                    if (mask[j] == "")
                                                    { }
                                                    else if (j == 0 && !dynamicVariables.Keys[n].StartsWith(mask[j]))
                                                    {
                                                        deleteVariable = false;
                                                    }
                                                    else if (j == mask.Length - 1 && !dynamicVariables.Keys[n].EndsWith(mask[j]))
                                                    {
                                                        deleteVariable = false;
                                                    }
                                                    else if (!dynamicVariables.Keys[n].Contains(mask[j]))
                                                    {
                                                        deleteVariable = false;
                                                    }
                                                }
                                                if (deleteVariable)
                                                {
                                                    listView1.SelectedItems[0].SubItems[8].Text += dynamicVariables.Keys[n] + ".removed\r\n";
                                                    dynamicVariables.RemoveAt(n);
                                                }
                                            }
                                        }
                                        else if (dynamicVariables.ContainsKey(variableNames[i]))
                                        {
                                            dynamicVariables.Remove(variableNames[i]);
                                            listView1.SelectedItems[0].SubItems[8].Text += variableNames[i] + ".removed\r\n";
                                        }
                                    }

                                }
                                catch (Exception)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = "invalid variable name";
                                }
                                break;
                            #endregion
                            /*case "CRC_SAS":
                                try
                                {
                                    ushort poly = 4129;
                                    ushort table = new ushort[256];
                                    ushort initialValue = 0;
                                    FileHashAlgorithm hasher = new FileHashAlgorithm(System.Security.Cryptography.);
                                }
                                catch (Exception crcSasException)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = crcSasException.ToString();
                                    setupTrial = false;
                                }
                                break;*/
                            case "CRC32":
                                try
                                {
                                    UInt32 polynomial = 0xedb88320u;
                                    UInt32 seed = 0xffffffffu;
                                    Int64 startAddress = 0;
                                    Int64 endAddress = -1;
                                    
                                    if (input3 != String.Empty)
                                    {
                                        string[] vals = replaceVariables(input3).Split(',');
                                        if (vals.Length == 2)
                                        {
                                            startAddress = Int64.Parse(vals[0]);
                                            endAddress = startAddress;
                                            seed = UInt32.Parse(vals[1]);
                                        }
                                        else if (vals.Length > 2)
                                        {
                                            startAddress = Int64.Parse(vals[0]);
                                            endAddress = Int64.Parse(vals[1]);
                                            seed = UInt32.Parse(vals[2]);
                                        }
                                        else
                                            seed = UInt32.Parse(vals[0]);
                                    }
                                    Crc32 crc32 = new Crc32(polynomial, seed);
                                    String hash = String.Empty;
                                    using (FileStream fs = File.Open(replaceVariables(input2), FileMode.Open))
                                    {
                                        if (startAddress != 0 || endAddress != -1)
                                        {
                                            if (endAddress == -1)
                                                endAddress = fs.Length;
                                            if (!Directory.Exists(@"c:\temp"))
                                                Directory.CreateDirectory(@"c:\temp");
                                            string path = @"c:\temp\tempFile.bin";
                                            if (File.Exists(path))
                                                File.Delete(path);
                                            FileStream ts = File.Create(path, 32768, FileOptions.DeleteOnClose);
                                            byte[] buffer = new byte[32768];
                                            int read;
                                            fs.Position = startAddress;
                                            Int64 bytesToRead = endAddress - startAddress;
                                            if (endAddress <= startAddress)
                                                bytesToRead = fs.Length - startAddress + endAddress;
                                            int sByte = buffer.Length;
                                            if (bytesToRead < 2147483648)
                                                sByte = (int)bytesToRead;
                                            int resetCount = 0;
                                            while (bytesToRead > 0 && resetCount < 2)
                                            {
                                                read = fs.Read(buffer, 0, Math.Min(sByte, buffer.Length));
                                                bytesToRead -= read;
                                                if (read > 0)
                                                    ts.Write(buffer, 0, read);
                                                else if (bytesToRead > 0)
                                                {
                                                    fs.Position = 0;
                                                    resetCount++;
                                                }
                                                sByte = buffer.Length;
                                                if (bytesToRead < 2147483648)
                                                    sByte = (int)bytesToRead;
                                            }

                                            ts.Position = 0;
                                            //MessageBox.Show(ts.Length.ToString());
                                            foreach (byte f in crc32.ComputeHash(ts))
                                            {
                                                hash += f.ToString("X2");
                                            }
                                            //MessageBox.Show("temp stream: " + ts.Length.ToString());
                                            ts.Close();
                                            //MessageBox.Show("Hash: " + hash + "Count: " + count.ToString());
                                        }
                                        else
                                        {
                                            foreach (byte b in crc32.ComputeHash(fs))
                                            {
                                                hash += b.ToString("X2");
                                            }
                                        }

                                    }
                                    setupTrial = storeVariables(input4, hash, ",");
                                }
                                catch (Exception crcException)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = crcException.ToString();
                                    setupTrial = false;
                                }
                                break;
                            case "HMACSHA1":
                                try
                                {
                                    string sourceFile = replaceVariables(input2);
                                    string key = replaceVariables(input3).Replace(" ", "");
                                    string sbinary = string.Empty;
                                    //textString key
                                    //ASCIIEncoding ascii = new ASCIIEncoding();
                                    //byte[] keyByte = ascii.GetBytes(key);
                                    
                                    //hexString key
                                    if (key.Length % 2 > 0)
                                        key = "0" + key;
                                    byte[] keyByte = new byte[key.Length/2];
                                    for (int j = 0; j < key.Length / 2; j++)
                                    {
                                        keyByte[j] = Convert.ToByte("0x" + key.Substring(j * 2, 2), 16);
                                    }
                                    //get hmacsha1 hash
                                    using (System.Security.Cryptography.HMACSHA1 hmac = new System.Security.Cryptography.HMACSHA1(keyByte))
                                    {
                                        //create file stream
                                        using (FileStream inStream = new FileStream(sourceFile, FileMode.Open))
                                        {
                                            //compute hash
                                            byte[] computedHash = hmac.ComputeHash(inStream);
                                            //convert result back to hexString
                                            for (int i = 0; i < computedHash.Length; i++)
                                            {
                                                sbinary += computedHash[i].ToString("X2");
                                            }
                                            //store result
                                            setupTrial = storeVariables(input4, sbinary, "");
                                        }
                                    }
                                }
                                catch (Exception hmacsha1Exception)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = hmacsha1Exception.ToString();
                                }

                                break;
                            case "HMACSHA2":
                                try
                                {
                                    string sourceFile = replaceVariables(input2);
                                    string key = replaceVariables(input3).Replace(" ", "");
                                    string sbinary = string.Empty;
                                    //textString key
                                    //ASCIIEncoding ascii = new ASCIIEncoding();
                                    //byte[] keyByte = ascii.GetBytes(key);

                                    //hexString key
                                    if (key.Length % 2 > 0)
                                        key = "0" + key;
                                    byte[] keyByte = new byte[key.Length / 2];
                                    for (int j = 0; j < key.Length / 2; j++)
                                    {
                                        keyByte[j] = Convert.ToByte("0x" + key.Substring(j * 2, 2), 16);
                                    }
                                    //get hmacsha1 hash
                                    using (System.Security.Cryptography.HMACSHA256 hmac = new System.Security.Cryptography.HMACSHA256(keyByte))
                                    {
                                        //create file stream
                                        using (FileStream inStream = new FileStream(sourceFile, FileMode.Open))
                                        {
                                            //compute hash
                                            byte[] computedHash = hmac.ComputeHash(inStream);
                                            //convert result back to hexString
                                            for (int i = 0; i < computedHash.Length; i++)
                                            {
                                                sbinary += computedHash[i].ToString("X2");
                                            }
                                            //store result
                                            setupTrial = storeVariables(input4, sbinary, "");
                                        }
                                    }
                                }
                                catch (Exception hmacsha2Exception)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = hmacsha2Exception.ToString();
                                }
                                break;
                            case "SHA1":
                                try
                                {
                                    string fileAndPath = replaceVariables(input2);
                                    string[] offsets = replaceVariables(input3).Split(',');
                                    string endOffset = "-1";
                                    if (offsets.Length > 1)
                                        endOffset = offsets[1];
                                    FileHashAlgorithm hasher = new FileHashAlgorithm(System.Security.Cryptography.SHA1.Create());
                                    Stream stream = (Stream)File.Open(fileAndPath, FileMode.Open);
                                    long StartOffset = Int64.Parse(offsets[0]);
                                    long EndOffset = Int64.Parse(endOffset);
                                    if (StartOffset > stream.Length)
                                    {
                                        listView1.SelectedItems[0].SubItems[8].Text = offsets[0] + " is Greater Than File Size: " + stream.Length.ToString();
                                        stream.Close();
                                        setupTrial = false;
                                    }
                                    else if (EndOffset > stream.Length)
                                    {
                                        listView1.SelectedItems[0].SubItems[8].Text = endOffset + " is Greater Than File Size: " + stream.Length.ToString();
                                        stream.Close();
                                        setupTrial = false;
                                    }
                                    else
                                    {
                                        Thread t = new Thread(
                                            delegate() { hasher.ComputeHash(null, stream, progressBar1, StartOffset, EndOffset); }
                                            //delegate() { hasher.ComputeHash(stream, progressBar1, Int64.Parse(offsets[0]), Int64.Parse(endOffset)); }
                                            );
                                        t.Start();
                                        t.Join();
                                        setupTrial = storeVariables(input4, hasher.ToString(), "");
                                    }
                                    stream.Close();
                                }
                                catch (Exception sha1Exception)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = sha1Exception.ToString();
                                }
                                break;
                            case "SHA256":
                                try
                                {
                                    string fileAndPath = replaceVariables(input2);
                                    string[] offsets = replaceVariables(input3).Split(',');
                                    string endOffset = "-1";
                                    long StartOffset = 0;
                                    long EndOffset = -1;
                                    byte[] salt = null;
                                    if (offsets.Length == 2)
                                    {
                                        StartOffset = Int64.Parse(offsets[0]);
                                        EndOffset = Int64.Parse(offsets[1]);
                                    }
                                    else if (offsets.Length > 2)
                                    {
                                        StartOffset = Int64.Parse(offsets[0]);
                                        EndOffset = Int64.Parse(offsets[1]);
                                        salt = StrToByteArray(offsets[2]);
                                    }
                                    else
                                        salt = StrToByteArray(replaceVariables(input3));
                                    FileHashAlgorithm hasher = new FileHashAlgorithm(System.Security.Cryptography.SHA256.Create());
                                    //FileHashAlgorithm hasher = new FileHashAlgorithm(System.Security.Cryptography.HMACSHA256.Create());
                                    Stream stream = (Stream)File.Open(fileAndPath, FileMode.Open);

                                    if (StartOffset > stream.Length)
                                    {
                                        listView1.SelectedItems[0].SubItems[8].Text = offsets[0] + " is Greater Than File Size: " + stream.Length.ToString();
                                        stream.Close();
                                        setupTrial = false;
                                    }
                                    else if (EndOffset > stream.Length)
                                    {
                                        listView1.SelectedItems[0].SubItems[8].Text = endOffset + " is Greater Than File Size: " + stream.Length.ToString();
                                        stream.Close();
                                        setupTrial = false;
                                    }
                                    else
                                    {
                                        Thread t = new Thread(
                                            delegate() { hasher.ComputeHash(salt, stream, progressBar1, StartOffset, EndOffset); }
                                            //delegate() { hasher.ComputeHash(stream, progressBar1, Int64.Parse(offsets[0]), Int64.Parse(endOffset)); }
                                            );
                                        t.Start();
                                        t.Join();
                                        setupTrial = storeVariables(input4, hasher.ToString(), "");
                                    }
                                    stream.Close();
                                }
                                catch (Exception sha1Exception)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = sha1Exception.ToString();
                                }
                                break;

                            case "MD5":
                                try
                                {
                                    string fileAndPath = replaceVariables(input2);
                                    string[] offsets = replaceVariables(input3).Split(',');
                                    string endOffset = "-1";
                                    if (offsets.Length > 1)
                                        endOffset = offsets[1];
                          
                                    if (File.Exists(fileAndPath))
                                    {
                                        FileHashAlgorithm hasher = new FileHashAlgorithm(System.Security.Cryptography.MD5.Create());
                                        Stream stream = (Stream)File.Open(fileAndPath, FileMode.Open);
                                        long StartOffset = Int64.Parse(offsets[0]);
                                        long EndOffset = Int64.Parse(endOffset);
                                        if (StartOffset > stream.Length)
                                        {
                                            listView1.SelectedItems[0].SubItems[8].Text = offsets[0] + " is Greater Than File Size: " + stream.Length.ToString();
                                            stream.Close();
                                            setupTrial = false;
                                        }
                                        else if (EndOffset > stream.Length)
                                        {
                                            listView1.SelectedItems[0].SubItems[8].Text = endOffset + " is Greater Than File Size: " + stream.Length.ToString();
                                            stream.Close();
                                            setupTrial = false;
                                        }
                                        else 
                                        {
                                            Thread t = new Thread(
                                                delegate() { hasher.ComputeHash(null, stream, progressBar1, StartOffset, EndOffset); }
                                                );
                                            t.Start();
                                            t.Join();
                                            setupTrial = storeVariables(input4, hasher.ToString(), "");
                                        }
                                        stream.Close();
                                    }

                                    else
                                    {
                                        LicensePayload lp = new LicensePayload();
                                        string md5h = "";
                                        if (offsets.Length <= 1 && offsets[0] == "")
                                            md5h = lp.CalculateMD5(fileAndPath);


                                        setupTrial = storeVariables(input4, md5h, "");
                                    }
                                    
                                }
                                catch (Exception md5Exception)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = md5Exception.ToString();
                                }

                                break;
                            case "DECRYPTMD5":
                                try
                                {
                                    string md5String = replaceVariables(input2);
                                    string key = replaceVariables(input3);
                                    LicensePayload lp = new LicensePayload();
                                    setupTrial = storeVariables(input4, lp.Decrypt(md5String, key), "");
                                }
                                catch (Exception dmd5e)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = dmd5e.ToString();
                                }
                                break;
                            case "SIGN&ENCODE":
                                try
                                {
                                    XmlDocument payloadMsg = new XmlDocument();
                                    payloadMsg.PreserveWhitespace = true;
                                    payloadMsg.LoadXml(replaceVariables(input2));
                                    LicensePayload payload = new LicensePayload();
                                    // sign and verify XML
                                    payload.SignDocument(payloadMsg);
                                    if (payload.VerifyDocument(payloadMsg))
                                    {
                                        string formatCmd = payload.FormatXml(payloadMsg.OuterXml);
                                        setupTrial = storeVariables(input4, payload.Base64EncodeString(formatCmd), ",");
                                        //xNodeResult.Attributes[0].Value = payload.Base64EncodeString(formatCmd);
                                    }

                                }
                                catch (Exception saeE)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = saeE.ToString();
                                }
                                break;
                            #region <BASE64ENCODE> Equation
                            case "BASE64ENCODE":
                                try
                                {
                                    string index = input4;
                                    if (input3.Contains(","))
                                    {
                                        string[] inputs = replaceVariables(input3).Split(',');
                                        byte[] txtByte = new byte[inputs.Length * 2];
                                        for (int i = 0; i < inputs.Length; i++)
                                        {
                                            byte[] tempByte = BitConverter.GetBytes(Convert.ToUInt16(inputs[i]));
                                            txtByte[i * 2] = tempByte[0];
                                            txtByte[(i * 2) + 1] = tempByte[1];
                                        }
                                        setupTrial = storeVariables(index, Convert.ToBase64String(txtByte).ToString(), ",");

                                    }
                                    else if (input2 != "")
                                    {
                                        LicensePayload payload = new LicensePayload();
                                        setupTrial = storeVariables(input4, payload.Base64EncodeString(replaceVariables(input2)), ",");
                                    }
                                    else if (replaceVariables(input3).StartsWith("0x"))
                                    {
                                        string hexData = replaceVariables(input3).Replace("0x","");
                                        byte[] data = new byte[hexData.Length / 2];
                                        for (int i = 0; i < data.Length; i++)
                                        {
                                            data[i] += Convert.ToByte(hexData.Substring(i * 2, 2), 16);
                                        }
                                        string base64res = Convert.ToBase64String(data);
                                        setupTrial = storeVariables(index, base64res, ",");
                                    }
                                    else
                                    {
                                        byte[] txtByte = BitConverter.GetBytes(Convert.ToUInt64(replaceVariables(input3)));
                                        setupTrial = storeVariables(index, Convert.ToBase64String(txtByte), ",");
                                    }
                                }
                                catch (Exception excCode)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = excCode.ToString();
                                }
                                break;
                            #endregion
                            #region <BASE64DECODE> Equation
                            case "BASE64DECODE":
                                try
                                {
                                    string data = replaceVariables(input3);
                                    if (input4.Contains(",") || input4.Contains("StartingVariable") || input4.EndsWith("[]"))
                                    {
                                        byte[] txtByte = Convert.FromBase64CharArray(data.ToCharArray(), 0, data.Length);
                                        string b64dResult = "";

                                        for (int i = 0; i < txtByte.Length / 2; i++)
                                        {
                                            byte[] tempByte = new byte[] { txtByte[(i * 2)], txtByte[(i * 2) + 1] };
                                            b64dResult += (BitConverter.ToUInt16(txtByte, i * 2)).ToString() + ",";
                                        }
                                        b64dResult = b64dResult.Substring(0, b64dResult.Length - 1);
                                        setupTrial = storeVariables(input4, b64dResult, ",");
                                        //listView1.SelectedItems[0].SubItems[8].Text = b64dResult;
                                    }
                                    // decode to string
                                    else if (input2 != "")
                                    {
                                        string textData = replaceVariables(input2);
                                        LicensePayload payload = new LicensePayload();
                                        string b64dResult = payload.Base64DecodeBinary(textData);
                                        setupTrial = storeVariables(input4, b64dResult, ",");
                                    }
                                    // decode to decimal
                                    else if (input3 != "")
                                    {
                                        byte[] txtByte = Convert.FromBase64CharArray(data.ToCharArray(), 0, data.Length);
                                        string b64dResult = BitConverter.ToUInt64(txtByte, 0).ToString();
                                        setupTrial = storeVariables(input4, b64dResult, ",");
                                    }


                                }
                                catch (Exception excCode)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = excCode.ToString();
                                }
                                break;
                            #endregion

                            default:
                                setupTrial = false;
                                testPassed = false;
                                listView1.SelectedItems[0].SubItems[8].Text = "Equation: " + input1 + " - not supported.";
                                break;
                        }
                        break;
                    #endregion
                    case "SET MARKERS":
                        setupTrial = true;
                        string[] protocols = input1.Split(',');
                        try
                        {
                            foreach (string protocol in protocols)
                            {
                                switch (protocol)
                                {
                                    case "PAD":
                                        padMark = padTextBox.Lines.Length - 1;
                                        if (padTextBox.Lines.Length > 1)
                                        {
                                            int lLL = padTextBox.Lines[padTextBox.Lines.Length - 2].Length;
                                            int lSI = padTextBox.TextLength - lLL - 1;
                                            padTextBox.Select(lSI, lLL);
                                            padTextBox.SelectionBackColor = Color.Silver;
                                        }
                                        break;
                                    case "SAS":
                                        sasMark = sasTextBox.Lines.Length - 1;
                                        // set a visible marker
                                        if (sasTextBox.Lines.Length > 1)
                                        {
                                            int lastLineLength = sasTextBox.Lines[sasTextBox.Lines.Length - 2].Length;
                                            int lastStartIndex = sasTextBox.TextLength - lastLineLength - 1;
                                            sasTextBox.Select(lastStartIndex, lastLineLength);
                                            sasTextBox.SelectionBackColor = Color.Silver;
                                        }
                                        break;
                                    case "G2S MESSAGE":
                                        if (G2SMessagesListView.Items.Count > 0)
                                        {
                                            G2SMessagesListView.Items[g2sMessageMark].BackColor = System.Drawing.Color.Azure;
                                            g2sMessageMark = G2SMessagesListView.Items.Count - 1;
                                            G2SMessagesListView.Items[g2sMessageMark].BackColor = System.Drawing.Color.Silver;
                                        }
                                        break;
                                    case "G2S EVENT":
                                        if (EventsAndErrorsListView.Items.Count > 0)
                                        {
                                            if (g2sEventMark >= 0)
                                                EventsAndErrorsListView.Items[g2sEventMark].BackColor = System.Drawing.Color.PapayaWhip;
                                            g2sEventMark = EventsAndErrorsListView.Items.Count - 1;
                                            EventsAndErrorsListView.Items[g2sEventMark].BackColor = System.Drawing.Color.Silver;
                                        }
                                        else
                                            g2sEventMark = -1;
                                        break;

                                    default:
                                        if (G2SMessagesListView.Items.Count > 0)
                                        {
                                            G2SMessagesListView.Items[g2sMessageMark].BackColor = System.Drawing.Color.Azure;
                                            g2sMessageMark = G2SMessagesListView.Items.Count - 1;
                                            G2SMessagesListView.Items[g2sMessageMark].BackColor = System.Drawing.Color.Silver;
                                        }

                                        if (EventsAndErrorsListView.Items.Count > 0)
                                        {
                                            if (g2sEventMark >= 0)
                                                EventsAndErrorsListView.Items[g2sEventMark].BackColor = System.Drawing.Color.PapayaWhip;
                                            g2sEventMark = EventsAndErrorsListView.Items.Count - 1;
                                            EventsAndErrorsListView.Items[g2sEventMark].BackColor = System.Drawing.Color.Silver;
                                        }
                                        else
                                            g2sEventMark = -1;
                                        padMark = padTextBox.Lines.Length - 1;
                                        sasMark = sasTextBox.Lines.Length - 1;
                                        // set a visible marker for sas text box
                                        if (sasTextBox.Lines.Length > 1)
                                        {
                                            int lastLineLength = sasTextBox.Lines[sasTextBox.Lines.Length - 2].Length;
                                            int lastStartIndex = sasTextBox.TextLength - lastLineLength - 1;
                                            sasTextBox.Select(lastStartIndex, lastLineLength);
                                            sasTextBox.SelectionBackColor = Color.Silver;
                                        }
                                        break;
                                }
                            }
                        }
                        catch (Exception sgme)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = sgme.ToString();
                            setupTrial = false;
                        }
                        break;
                    case "G2S PERIODIC MESSAGE":
                        try
                        {
                            string hbCommand = replaceVariables(input1);
                            string hbEnabled = replaceVariables(input2);
                            string hbInterval = replaceVariables(input3);
                            string hbMessage = replaceVariables(input4);
                            if (hbMessage != "")
                            {
                                if (periodicRequest.ContainsKey(hbCommand))
                                    periodicRequest[hbCommand] = hbMessage;
                                else
                                    periodicRequest.Add(hbCommand, hbMessage);
                            }
                            if (hbEnabled == "")
                            {
                                hbEnabled = "false";
                            }
                            if (hbInterval == "")
                            {
                                hbInterval = "30000";
                            }
                            if (!heartBeatTimers.ContainsKey(hbCommand))
                            {
                                heartBeatTimers.Add(hbCommand, new System.Timers.Timer());
                                heartBeatTimers[hbCommand].Interval = Int32.Parse(hbInterval);
                                heartBeatTimers[hbCommand].Elapsed += delegate { sendPeriodicMessage(hbCommand); };
                                heartBeatTimers[hbCommand].Enabled = Boolean.Parse(hbEnabled);
                            }
                            else
                            {
                                heartBeatTimers[hbCommand].Interval = Int32.Parse(hbInterval);
                                heartBeatTimers[hbCommand].Enabled = Boolean.Parse(hbEnabled);
                            }
                            // update debug
                            setupTrial = true;
                            listView1.SelectedItems[0].SubItems[8].Text = "heartBeatTimer[" + hbCommand + "].Enabled=" + hbEnabled + "\r\n"
                                                                            + "heartBeatTimer[" + hbCommand + "].Interval=" + hbInterval + "\r\n"
                                                                            + "heartBeatTimer[" + hbCommand + "].Message=" + periodicRequest[hbCommand] + "\r\n";

                        }
                        catch (Exception hbe)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = hbe.ToString();
                        }
                        break;
                    #region <G2S ON/OFF> Toggle Test Case
                    case "G2S ON/OFF":
                        // true by default
                        if (serverConnected)
                        {
                            host.Clear();
                            server.Dispose();
                            listView1.SelectedItems[0].SubItems[8].Text = "OFF";
                        }
                        else
                        {
                            portNumber = System.Convert.ToInt32(serverPortTextBox.Text);
                            server = new HttpServer(this, portNumber, commandsImplemented);
                            listView1.SelectedItems[0].SubItems[8].Text = "ON";
                        }
                        // Toggle connectionFlag
                        serverConnected = !serverConnected;
                        setupTrial = true;
                        break;
                    #endregion
                    #region <G2S ACKS ON/OFF> Toggle Test Cases
                    case "G2S ACKS ON/OFF":
                        string respState = replaceVariables(input2).ToUpper();
                        string respClass = replaceVariables(input1);
                        string respCommand = replaceVariables(input3);
                        string respEdit = replaceVariables(input4).Trim();
                        if (respCommand != "" && respEdit != "")
                        {
                            if (responses.ContainsKey(respCommand))
                            {
                                responses[respCommand] = respEdit;
                                listView1.SelectedItems[0].SubItems[8].Text = respCommand + "=\"" + respEdit + "\"";
                                setupTrial = true;
                            }
                        }
                        else
                        switch (respClass)
                        {
                            case "bonus":
                                if (respState == "")
                                    bonusResponses = !bonusResponses;
                                else if (respState == "ON" || respState == "TRUE")
                                {
                                    bonusResponses = true;
                                }
                                else
                                    bonusResponses = false;
                                

                                if (bonusResponses)
                                    listView1.SelectedItems[0].SubItems[8].Text = "ON";
                                else
                                    listView1.SelectedItems[0].SubItems[8].Text = "OFF";
                                setupTrial = true;
                                break;

                            case "commConfig":
                                if (respState == "")
                                    commConfigResponses = !commConfigResponses;
                                else if (respState == "ON" || respState == "TRUE")
                                {
                                    commConfigResponses = true;
                                }
                                else
                                    commConfigResponses = false;

                                if (commConfigResponses)
                                    listView1.SelectedItems[0].SubItems[8].Text = "ON";
                                else
                                    listView1.SelectedItems[0].SubItems[8].Text = "OFF";
                                setupTrial = true;
                                break;

                                case "eventHandler":
                                    if (respState == "")
                                        eventHandlerResponses = !eventHandlerResponses;
                                    else if (respState == "ON" || respState == "TRUE")
                                    {
                                        eventHandlerResponses = true;
                                    }
                                    else
                                        eventHandlerResponses = false;

                                    if (eventHandlerResponses)
                                        listView1.SelectedItems[0].SubItems[8].Text = "ON";
                                    else
                                        listView1.SelectedItems[0].SubItems[8].Text = "OFF";
                                    setupTrial = true;
                                    break;

                                case "meters":
                                if (respState == "")
                                    metersResponses = !metersResponses;
                                else if (respState == "ON" || respState == "TRUE")
                                {
                                    metersResponses = true;
                                }
                                else
                                    metersResponses = false;

                                if (metersResponses)
                                    listView1.SelectedItems[0].SubItems[8].Text = "ON";
                                else
                                    listView1.SelectedItems[0].SubItems[8].Text = "OFF";
                                setupTrial = true;
                                break;

                            case "playerContext":
                                if (respState == "")
                                    playerContextResponses = !playerContextResponses;
                                else if (respState == "ON" || respState == "TRUE")
                                {
                                    playerContextResponses = true;
                                }
                                else
                                    playerContextResponses = false;

                                if (playerContextResponses)
                                    listView1.SelectedItems[0].SubItems[8].Text = "ON";
                                else
                                    listView1.SelectedItems[0].SubItems[8].Text = "OFF";
                                setupTrial = true;
                                break;


                            case "voucher":
                                if (respState == "")
                                    voucherResponses = !voucherResponses;
                                else if (respState == "ON" || respState == "TRUE")
                                {
                                    voucherResponses = true;
                                }
                                else
                                    voucherResponses = false;

                                voucherCheckBox.Checked = voucherResponses;
                                if (voucherResponses)
                                    listView1.SelectedItems[0].SubItems[8].Text = "ON";
                                else
                                    listView1.SelectedItems[0].SubItems[8].Text = "OFF";
                                setupTrial = true;
                                break;

                            case "g2sAcks":
                                    try
                                    {
                                        if (host.Count > 0)
                                        {
                                            if (respState == "")
                                                host[ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text].sendG2SAcks = !host[ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text].sendG2SAcks;
                                            else if (respState == "ON" || respState == "TRUE")
                                            {
                                                host[ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text].sendG2SAcks = true;
                                            }
                                            else
                                                host[ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text].sendG2SAcks = false;


                                            if (host[ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text].sendG2SAcks)
                                                listView1.SelectedItems[0].SubItems[8].Text = "ON";
                                            else
                                                listView1.SelectedItems[0].SubItems[8].Text = "OFF";
                                            setupTrial = true;
                                        }
                                    }
                                    catch (Exception g2sAcksException)
                                    {
                                        setupTrial = false;
                                        listView1.SelectedItems[0].SubItems[8].Text = g2sAcksException.ToString();
                                    }
                                    break;

                            case "":
                                allAckResponses = !allAckResponses;
                                if (allAckResponses)
                                    listView1.SelectedItems[0].SubItems[8].Text = "ON";
                                else
                                    listView1.SelectedItems[0].SubItems[8].Text = "OFF";

                                setupTrial = true;
                                break;
                            default:
                                //new implementation - note: will need to leave g2sAcks case, but can remove the normal classes
                                try
                                {

                                    // all class level responses
                                    if (respClass != "")
                                    {
                                        if (respState == "")
                                            sendResponse[respClass] = !sendResponse[respClass];
                                        else if (respState == "ON" || respState == "TRUE")
                                        {
                                            sendResponse[respClass] = true;
                                        }
                                        else
                                            sendResponse[respClass] = false;

                                        listView1.SelectedItems[0].SubItems[8].Text = respClass + ".ResponsesEnabled=" + sendResponse[respClass].ToString();
                                    }

                                    setupTrial = true;
                                }
                                catch (Exception g2sResponsesException)
                                {
                                    setupTrial = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = g2sResponsesException.ToString();
                                }
                                break;
                        }

                        break;
                    #endregion
                    #region <SET SAS ADDRESS> Test Case
                    case "SET SAS ADDRESS":
                        try
                        {
                            int sasAddress = Int32.Parse(replaceVariables(input1));
                            if (sasAddress >= 0 && sasAddress <= 127)
                            {
                                sasAddressTextBox.Text = sasAddress.ToString();
                                //update address if connected
                                if (isEnabled)
                                {
                                    sasCommPort.Stop();
                                    writeStringTimer.Stop();
                                    sasCommPort = new CommPort(sasCommComboBox.Text, sasAddressTextBox.Text, echoCheckBox.Checked);
                                    //sasCommPort.echoEnabled = echoCheckBox.Checked;
                                    sasCommPort.Start();
                                    writeStringTimer.Elapsed += new ElapsedEventHandler(TimeToWrite);
                                    writeStringTimer.Start();
                                }
                                setupTrial = true;
                            }
                            else
                            {
                                setupTrial = false;
                                listView1.SelectedItems[0].SubItems[8].Text = "Invalid address specified: " + sasAddress.ToString();
                            }
                        }
                        catch
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = "Failed to Update Address";
                        }
                        break;
                    #endregion
                    #region <PAD ON/OFF>
                    case "PAD ON/OFF":
                        string padState = replaceVariables(input1);
                        string padIp = replaceVariables(input2);
                        setupTrial = true;
                        //set padState toggle current pad connection
                        if (padState == "")
                        {
                            if (port.Count > 0 || (padEtherCheckBox.Checked && padServer.connectedEgms.ContainsKey(padIpsComboBox.Text + ":" + etherPadPortTextBox.Text)))
                                padState = "OFF";
                            else
                                padState = "ON";
                            listView1.SelectedItems[0].SubItems[8].Text = padState;
                        }

                        // close etherpad socket
                        if (padState == "OFF" && padServer.connectedEgms.ContainsKey(padIp))
                        {
                            padServer.closeSocket(padIp);
                        }
                        // close all serial ports
                        else if (padState == "OFF" && port.Count > 0)
                        {
                            foreach (KeyValuePair<string, SerialPort> kvp in port)
                                port[kvp.Key].Close();
                            port.Clear();
                            if (!padEtherCheckBox.Checked)
                                padConnectButton.Enabled = true;
                        }
                        // open serial port
                        else if (padState == "ON")
                        {
                            if (padEtherCheckBox.Checked && !padServer.connectedEgms.ContainsKey(padIp))
                            {
                                setupTrial = padServer.padTcpSend(padIp, "version");
                            }
                            else if (!port.ContainsKey(padCommComboBox.Text))
                                try
                                {
                                    SerialPort sPort = new SerialPort();
                                    addPort(padCommComboBox.Text, sPort);
                                    padConnectButton.Enabled = false;
                                }
                                catch
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = "COMMPORT IS NOT AVAILABLE";
                                    setupTrial = false;
                                }
                            else
                                //MessageBox.Show("COMMPORT IS NOT AVAILABLE!");
                                listView1.SelectedItems[0].SubItems[8].Text = "COMMPORT IS NOT AVAILABLE";
                        }
                        break;
                    #endregion
                    #region <SAS ON/OFF> Toggle Test Case
                    case "SAS ON/OFF":
                        string sasFlag = replaceVariables(input1);
                        string sasPort = replaceVariables(input2);
                        string sasBE2 = replaceVariables(input3);
                        string sasPeriodic = replaceVariables(input4);
                        try
                        {
                            if (sasPort == "")
                                sasPort = sasCommComboBox.Text;
                            if (sasBE2 == "BE2")
                            {
                                if (sasFlag == "ON")
                                {
                                    sas_real_time_tx = true;
                                    sas_periodic_msg = "9A 00 00";
                                }
                                else
                                {
                                    sas_real_time_tx = false;
                                }

                            }
                            else if (!isEnabled || sasFlag == "ON")
                            {
                                if (isEnabled)
                                {
                                    sasCommPort.Stop();
                                    writeStringTimer.Stop();
                                }
                                sasCommPort = new CommPort(sasPort, sasAddressTextBox.Text, echoCheckBox.Checked);
                                tabControl1.SelectedTab = tabPage1;
                                sasCommPort.Start();
                                writeStringTimer.Elapsed += new ElapsedEventHandler(TimeToWrite);
                                writeStringTimer.Start();
                                sasCommComboBox.Text = sasPort;
                                sasConnectButton.Enabled = false;
                                listView1.SelectedItems[0].SubItems[8].Text = sasPort + " is now connected.";
                                isEnabled = true;
                                if (sasPeriodic != "")
                                    sas_periodic_msg = sasPeriodic;
                            }
                            else
                            {
                                sasCommPort.Stop();
                                writeStringTimer.Stop();
                                //serialPort2.Close();
                                sasConnectButton.Enabled = true;
                                listView1.SelectedItems[0].SubItems[8].Text = sasPort + " is now disconnected.";
                                isEnabled = false;
                            }
                            setupTrial = true;
                        }
                        catch (Exception sasonoffException)
                        {
                            setupTrial = false;
                            listView1.SelectedItems[0].SubItems[8].Text = sasonoffException.ToString();
                        }
                        break;
                    #endregion
                    case "SAS POLL RATE":
                        try
                        {
                            int pollRate = Int32.Parse(replaceVariables(input1));
                            if (sasCommPort != null)
                            {
                                sasCommPort.TxGPTime.Interval = pollRate;
                                listView1.SelectedItems[0].SubItems[8].Text = "poll rate = " + pollRate.ToString();
                                setupTrial = true;
                            }
                        }
                        catch (Exception spre)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = spre.ToString();
                            setupTrial = false;
                        }
                        break;
                    #region <TIME INTERVAL> Test Case
                    case "TIME INTERVAL":
                        try
                        {
                            setupTrial = true;
                            int testInterval = Int32.Parse(replaceVariables(input1));
                            testSpeedTextBox.Text = testInterval.ToString();
                            if (input2.Contains("TIMER2"))
                                timer2.Interval = testInterval;
                            else
                                timer1.Interval = testInterval;
                        }
                        catch
                        {
                            MessageBox.Show("Not a valid Time Interval");
                            setupTrial = false;
                        }
                        break;
                    #endregion
                    #region <COPY SHEET> test case
                    case "COPY SHEET":
                        setupTrial = true;
                        try
                        {
                            //debug
                            listView1.SelectedItems[0].SubItems[8].Text = getTestResults();
                            UpdateTrialResults();
                            //myExcelApp.Visible = true;
                            if (input1 != "")
                                myWorksheet.Name = replaceVariables(input1);
                            //myExcelApp.ActiveWorkbook.Save();
                            myWorkbook.Save();
                            myWorksheet.Copy(myWorksheet, System.Type.Missing);
                        }
                        catch (Exception cse)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = cse.ToString();
                            setupTrial = false;
                        }
                        break;
                    #endregion
                    #region <IMPORT SHEET> case
                    case "IMPORT SHEET":
                        try
                        {
                            setupTrial = true;
                            string newFileName = replaceVariables(input1);
                            string trialNumber = replaceVariables(input2);
                            if (trialNumber == "")
                                trialNumber = "1";
                            resultFile = false;
                            Excel.Workbook tempWB = myExcelApp.Workbooks.Open(newFileName, // string FileName
                                                                        0,      // object UpdateLinks
                                                                        true,   // object ReadOnly
                                                                        5,      // object Format 5-nothing
                                                                        "",     // object Password
                                                                        "",     // object WriteResPassword
                                                                        true,   // object Ignore Read Only Recommended message
                                                                        Excel.XlPlatform.xlWindows, // object Origin
                                                                        "\t",   // object Delimiter
                                                                        false,  // object Editable
                                                                        false,  // object Notify
                                                                        0,      // object Converter
                                                                        false,   // object AddtoMru - recently used files
                                                                        false,  // object Local
                                                                        false); // object CorruptLoad */

                            // get the first and only worksheet from the collection of worksheets
                            Excel.Worksheet tempWS = (Excel.Worksheet)tempWB.Sheets.get_Item(1);
                            workSheetNumber = 1;
                            tempWS.Copy(myExcelApp.Workbooks[temporaryFileName].Sheets[1], System.Type.Missing);
                            //myExcelApp.Visible = true;
                            resultFile = true;
                            listView1.Items.Clear();
                            UpdateTestList(tempWS);
                            tempWB.Close(false, System.Type.Missing, false);
                            myExcelApp.ActiveWorkbook.Save();
                            selectedTrial = UInt16.Parse(trialNumber);
                            goto SelectTestTrial;
                            //tempExcel.Quit();

                        }
                        catch (Exception ise)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = ise.ToString();
                            setupTrial = false;
                        }

                        break;
                    #endregion
                    #region <SELECT SHEET> Test Case
                    case "SELECT SHEET":
                        string ssTrialNumber = replaceVariables(input2);
                        string ssScriptName = replaceVariables(input3);
                        if (ssScriptName != "" && File.Exists(ssScriptName))
                        {
                            OpenTestScript(ssScriptName);
                        }
                        if (ssTrialNumber == "")
                            ssTrialNumber = "1";
                        try
                        {
                            setupTrial = true;
                            int ssSheetNumber = 0;
                            Int32.TryParse(replaceVariables(input1), out ssSheetNumber);
                            //get the sheet number from the comboxBoxItem
                            if (ssSheetNumber <= 0)
                            {
                                string sheetName = replaceVariables(input1);
                                setupTrial = false;

                                for (int j = 0; j < sheetsComboBox.Items.Count && !setupTrial; j++)
                                {
                                    string comboItemText = sheetsComboBox.Items[j].ToString();
                                    if (comboItemText == sheetName)
                                    {
                                        ssSheetNumber = j + 1;
                                        setupTrial = true;
                                    }
                                }

                            }
                            if (ssSheetNumber > 0 && ssSheetNumber <= sheetsComboBox.Items.Count + 1)
                            {
                
                                //update current test cases excel results before selecting the next sheet
                                /*
                                listView1.SelectedItems[0].SubItems[0].Text = "SETUP";
                                string testResults = getTestResults();
                                listView1.SelectedItems[0].SubItems[8].Text = testResults;
                                List<string> listViewData = new List<string>();
                                for (int i = 0; i < 9; i++)
                                    listViewData.Add(listView1.SelectedItems[0].SubItems[i].Text);
                                updateExcelData("A" + (selectedTrial + 2).ToString(), "I" + (selectedTrial + 2).ToString(), listViewData);
                                */
                                //Store TSR global variable of the previous calling sheet
                                //myExcelApp.Workbooks.get_Item(temporaryFileName).Save();
                                myWorkbook.Save();
                                setupTrial = storeVariables("PREVIOUS_TEST_SHEET,PREVIOUS_TEST_TRIAL", workSheetNumber.ToString() + "," + selectedTrial.ToString(), "");
                                //select the next sheet and go to the specified trial number
                                sheetsComboBox.SelectedIndex = ssSheetNumber - 1;
                                selectedTrial = UInt16.Parse(ssTrialNumber);
                                listView1.Items[selectedTrial].Selected = true;

                            }
                            else
                            {
                                listView1.SelectedItems[0].SubItems[8].Text = "Sheet Number and/or Name Could not be found.";
                                setupTrial = false;
                            }

                        }
                        catch (Exception sse)
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = sse.ToString();
                            setupTrial = false;
                        }
                        break;
                    #endregion
                    #region <FILTER ON/OFF> SAS filtering toggle
                    case "FILTER ON/OFF":
                        sasCommPort.filterEventsFlag = !sasCommPort.filterEventsFlag;
                        setupTrial = true;
                        if (sasCommPort.filterEventsFlag)
                            listView1.SelectedItems[0].SubItems[8].Text = "FILTER ON";
                        else
                            listView1.SelectedItems[0].SubItems[8].Text = "FILTER OFF";
                        break;
                    #endregion
                    #region <SAS GPs ON/OFF> Test Case
                    case "SAS GPs ON/OFF":
                        sasCommPort.sendGPs = !sasCommPort.sendGPs;
                        setupTrial = true;
                        if (sasCommPort.sendGPs)
                            listView1.SelectedItems[0].SubItems[8].Text = "GP's ON";
                        else
                            listView1.SelectedItems[0].SubItems[8].Text = "GP's OFF";
                        break;
                    #endregion
                    #region <GOTO> Test Case
                    case "GOTO":
                        setupTrial = false;

                        int nextTrial = selectedTrial;
                        string gotoText = replaceVariables(input1);
                        string resultText = replaceVariables(input2);
                        string altGoto = replaceVariables(input3);
                        string altResult = replaceVariables(input4);

                        // find the next trial
                        if (gotoLocations.ContainsKey(gotoText))
                        {
                            nextTrial = gotoLocations[gotoText] - 1;
                            setupTrial = true;
                        }
                        else if (gotoLocations.ContainsKey(altGoto))
                        {
                            nextTrial = gotoLocations[altGoto] - 1;
                            setupTrial = true;
                            resultText = altResult;
                        }

                        // get the result text.
                        if (resultText == "")
                            resultText = "N/A";
                        else if (resultText == "EMPTY")
                            resultText = "";

                        if (!setupTrial)
                            listView1.SelectedItems[0].SubItems[8].Text = "Trial Not Found";
                        else if (resultText == "CLEAR")
                        {
                            int tMin = Math.Min(nextTrial, selectedTrial);
                            int tMax = Math.Max(nextTrial, selectedTrial);
                            //update results in listview
                            for (int i = tMax; i >= tMin; i--)
                                listView1.Items[i].SubItems[0].Text = "";
                            // update results in excel
                            string cell1 = "A" + (selectedTrial + 2).ToString();
                            string cell2 = "A" + (nextTrial + 3).ToString();
                            List<string> values = new List<string>();
                            values.Add(string.Empty);
                            updateExcelData(cell1, cell2, values);

                            //finally
                            selectedTrial = nextTrial;
                        }
                        else if (resultText == "" || nextTrial < selectedTrial)
                            selectedTrial = nextTrial;
                        else
                        {
                            for (int i = selectedTrial; i <= nextTrial; i++)
                            {
                                listView1.Items[i].SubItems[0].Text = resultText;
                            }
                            string cell1 = "A" + (selectedTrial + 2).ToString();
                            string cell2 = "A" + (nextTrial + 3).ToString();
                            List<string> values = new List<string>();
                            values.Add(resultText);
                            updateExcelData(cell1, cell2, values);

                            selectedTrial = nextTrial;
                        }
          
                        break;
                    #endregion
                    #region <LOOP> Test Case
                    case "LOOP":
                            setupTrial = true;
                            //get number of trials to jump back
                            string Arg2 = replaceVariables(input2);
                            if (Arg2 == "")
                                goBack = 0;
                            else if (!Int32.TryParse(Arg2, out goBack))
                            {
                                setupTrial = false;
                                listView1.SelectedItems[0].SubItems[8].Text = "NON-integer value for Input2";
                            }


                            // get command1
                            string Command1 = input1;
                            // logical expression for loop
                            if (Regex.IsMatch(Command1, "(<|>|=)+"))
                                try
                                {
                                    if (logicalExpression(Command1))
                                    {
                                        //do nothing
                                    }
                                    else
                                        testPassed = true;
                                    listView1.SelectedItems[0].SubItems[8].Text = replaceVariables(Command1) + " is " + (!testPassed).ToString();
                                }
                                catch
                                {
                                    testPassed = true;
                                    listView1.SelectedItems[0].SubItems[8].Text = replaceVariables(Command1) + " is " + (!testPassed).ToString();
                                }
                            // loop x number of times
                            else
                                try
                                {
                                    int loopCount;
                                    if (listView1.SelectedItems[0].SubItems[9].Text == "")
                                        loopCount = 0;
                                    else
                                        loopCount = Int32.Parse(listView1.SelectedItems[0].SubItems[9].Text);
                                    // increment the current count
                                    loopCount++;
                                    listView1.SelectedItems[0].SubItems[9].Text = loopCount.ToString();
                                    //get number of retries
                                    if (replaceVariables(Command1) == "")
                                        retries = 1;
                                    else
                                        retries = Int32.Parse(replaceVariables(Command1));

                                    // end loop
                                    if (loopCount >= retries)
                                    {
                                        testPassed = true;
                                        listView1.SelectedItems[0].SubItems[9].Text = "";
                                    }

                                }
                                catch (Exception lnte)
                                {
                                    listView1.SelectedItems[0].SubItems[8].Text = lnte.ToString();
                                    setupTrial = false;
                                    testPassed = false;
                                    goto SETUPTRIAL;
                                }

                            if (!testPassed)
                            {
                                try
                                {
                                    if (goBack < 0)
                                    {
                                        List<string> values = new List<string>();
                                        string cell1 = "A" + (selectedTrial + 2).ToString();
                                        string cell2 = "A" + (selectedTrial + 2 - goBack).ToString();
                                        for (int i = 0; i < -1 * goBack; i++)
                                        {
                                            listView1.Items[selectedTrial + i].SubItems[0].Text = "N/A";
                                            values.Add("N/A");
                                        }
                                        updateExcelData(cell1, cell2, values);
                                    }

                                    // set up loopList flag
                                    else if (goBack > 0 && !loopList.ContainsKey(selectedTrial.ToString()))
                                        loopList.Add(selectedTrial.ToString(), selectedTrial);

                                    selectedTrial = selectedTrial - goBack - 1;
                                    if (selectedTrial >= listView1.Items.Count - 1)
                                    {
                                        selectedTrial = listView1.SelectedItems[0].Index;
                                        setupTrial = false;
                                        testPassed = false;
                                        listView1.SelectedItems[0].SubItems[8].Text = "GoBack(input2) value is outside the bounds of the test list view";
                                    }
                                }
                                catch(Exception loopexc)
                                {
                                    setupTrial = false;
                                    testPassed = false;
                                    listView1.SelectedItems[0].SubItems[8].Text = loopexc.ToString();
                                }
                            }

                        break;
                    #endregion
                    #region <Default> Invalid Test Case
                    default:
                        listView1.SelectedItems[0].SubItems[8].Text = "Invalid Test Type";
                        break;
                    #endregion

                }

                #endregion

                // turn timer1 back on
                timer1.Enabled = true;

                // Go to the next trial to perform if setup or test passed
            SETUPTRIAL:
                if (setupTrial)
                {
                    listView1.SelectedItems[0].SubItems[0].Text = "SETUP";
                    listView1.SelectedItems[0].BackColor = Color.White;
                    if (testType != "LOOP" && testType != "FTP UPLOAD" && testType != "FTP DOWNLOAD")
                        listView1.SelectedItems[0].SubItems[9].Text = "";
                    selectedTrial++;
                }
                else if (testPassed)
                {
                    if (loopList.Count > 0 && listView1.SelectedItems[0].SubItems[0].Text != "")
                        listView1.SelectedItems[0].SubItems[0].Text += ",PASS";
                    else
                        listView1.SelectedItems[0].SubItems[0].Text = "PASS";
                    
                    if (!listView1.SelectedItems[0].SubItems[0].Text.Contains("FAIL"))
                        listView1.SelectedItems[0].BackColor = Color.White;

                    listView1.SelectedItems[0].SubItems[9].Text = "";

                    selectedTrial++;

                    if (!retryFlag)
                        retryCount = 0;
                    else
                        retryFlag = !retryFlag;
                }
                // Go to next trial when max retries are reached
                else if (retryCount >= retries)
                {
                    if (loopList.Count > 0)
                        listView1.SelectedItems[0].SubItems[0].Text += ",FAIL";
                    else
                        listView1.SelectedItems[0].SubItems[0].Text = "FAIL";
                    listView1.SelectedItems[0].BackColor = Color.Red;
                    listView1.SelectedItems[0].SubItems[9].Text = "";
                    selectedTrial++;
                    //update failed trials log
                    if (!dynamicVariables.ContainsKey("varFailedTrials"))
                        dynamicVariables.Add("varFailedTrials", testTrial);
                    else if (dynamicVariables["varFailedTrials"] == String.Empty)
                        dynamicVariables["varFailedTrials"] = testTrial;
                    else
                        dynamicVariables["varFailedTrials"] += ";" + testTrial;
                    retryCount = 0;
                    // play warning sound
                    if (warningSoundsCheckBox.Checked == true)
                    {
                        Random x = new Random();
                        int y = x.Next(5);
                        if (y < 2)
                            warningSound[0].Play();
                        else if (y < 4)
                            warningSound[1].Play();
                        else
                            warningSound[2].Play();
                    }
                    // Stop Test on failure if checkbox is checked
                    if (StopBox.Checked == true)
                    {
                        timer1.Enabled = false;
                        selectedTrial--;
                        button3.Text = "Start Auto Test";
                        button6.Enabled = true;
                        sheetsComboBox.Enabled = true;
                        saveAsToolStripButton.Enabled = true;
                        string txt = "Test Failed!\r\n";
                        txt += "Trial: " + listView1.SelectedItems[0].SubItems[1].Text + "\r\n";
                        txt += "Description: " + listView1.SelectedItems[0].SubItems[3].Text + "\r\n";
                        txt += (listView1.SelectedItems[0].SubItems[8].Text == "") ? "Reason:  Undefined" : "Reason:\r\n" + listView1.SelectedItems[0].SubItems[8].Text;
                        Form1 note = new Form1();
                        note.MyParentForm = this;
                        note.StartPosition = FormStartPosition.CenterParent;
                        note.textBox1.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                        note.textBox1.Text = txt;
                        note.button1.Visible = true;
                        note.button2.Visible = false;
                        note.button3.Visible = false;
                        note.Text = "Test Halted";
                        note.textBox2.Visible = true;
                        note.commentLabel.Text = "Result:";
                        note.commentLabel.Visible = true;
                        //note.TopMost = true;
                        if (note.ShowDialog() == DialogResult.OK)
                        {
                            if (note.textBox2.Text != "")
                            {
                                //Excel.Worksheet sheet = (Excel.Worksheet)myExcelApp.Workbooks.get_Item(temporaryFileName).Sheets.get_Item(workSheetNumber);
                                string cellRange = "A" + (listView1.SelectedItems[0].Index + 2).ToString();
                                Excel.Range rng1 = myWorksheet.get_Range(cellRange, cellRange);
                                try
                                {
                                    rng1.AddComment(note.textBox2.Text);
                                }
                                catch
                                {
                                    rng1.ClearComments();
                                    rng1.AddComment(note.textBox2.Text);
                                }

                            }
                        }
                    }
                }

                // Increment the retry count and go back to previous trial if needed
                else
                {
                    retryCount++;
                    listView1.SelectedItems[0].SubItems[9].Text = retryCount.ToString();
                    // get number of trials to go back
                    if (listView1.SelectedItems[0].SubItems[11].Text == "")
                        goBack = 0;
                    else
                    {
                        goBack = Int16.Parse(replaceVariables(listView1.SelectedItems[0].SubItems[11].Text));
                        if (goBack < 0)
                        {
                            for (int i = 0; i < -1 * goBack; i++)
                            {
                                listView1.Items[selectedTrial + i].SubItems[0].Text = "N/A";
                            }
                        }
                        selectedTrial = selectedTrial - goBack;
                        retryFlag = true;
                    }
                }
                UpdateTrialResults();

            }           
        }
        /// <summary>
        /// Update the Passed Column and the debug1 column
        /// </summary>
        private void UpdateTrialResults()
        {
        //Update Test Results and Debug1 column of results spreadsheet
            try
            {
                //Excel.Worksheet sheet = (Excel.Worksheet)myExcelApp.Workbooks.get_Item(temporaryFileName).Sheets.get_Item(workSheetNumber);
                myWorksheet.Cells[listView1.SelectedItems[0].Index + 2, 1] = listView1.SelectedItems[0].SubItems[0].Text;
                if (listView1.SelectedItems[0].SubItems[8].Text.StartsWith("="))
                    myWorksheet.Cells[listView1.SelectedItems[0].Index + 2, 9] = " " + listView1.SelectedItems[0].SubItems[8].Text;
                else
                    myWorksheet.Cells[listView1.SelectedItems[0].Index + 2, 9] = listView1.SelectedItems[0].SubItems[8].Text;
            }
            catch (Exception re)
            {
                timer1.Enabled = false;
                button3.Enabled = true;
                button3.Text = "Start Auto Test";
                MessageBox.Show(re.ToString());
                myExcelApp.Visible = true;
            }
        }

        private static byte[] StrToByteArray(string str)
        {
            Dictionary<string, byte> hexindex = new Dictionary<string, byte>();
            for (int i = 0; i <= 255; i++)
                hexindex.Add(i.ToString("X2"), (byte)i);

            List<byte> hexres = new List<byte>();
            for (int i = 0; i < str.Length; i += 2)
                hexres.Add(hexindex[str.Substring(i, 2)]);

            return hexres.ToArray();
        }


        private void ProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
        }

        private void DownloadCompleted(object sender, AsyncCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                this.listView1.SelectedItems[0].SubItems[8].Text = e.Error.ToString();

                //retries/goback
                int attempts, retries = 0;
                Int32.TryParse(listView1.SelectedItems[0].SubItems[9].Text, out attempts);
                Int32.TryParse(replaceVariables(listView1.SelectedItems[0].SubItems[10].Text), out retries);
                if (attempts < retries)
                {
                    int goback = Int32.Parse(listView1.SelectedItems[0].SubItems[11].Text);
                    {
                        selectedTrial = selectedTrial - goback - 1;
                        attempts++;
                        listView1.SelectedItems[0].SubItems[9].Text = attempts.ToString();
                        timer1.Enabled = true;
                    }
                }
                else
                {
                    this.listView1.SelectedItems[0].SubItems[0].Text = "FAIL";
                    selectedTrial--;
                    this.button3.Text = "Start Auto Test";
                    this.button3.Enabled = true;
                    sheetsComboBox.Enabled = true;
                }
            }
            else
            {
                this.listView1.SelectedItems[0].SubItems[8].Text = "Download Completed";
                this.listView1.SelectedItems[0].SubItems[0].Text = "SETUP";
                this.timer1.Enabled = true;
            }
            this.UpdateTrialResults();
            listView1.Enabled = true;
        }

        private void request_UploadProgressChanged(object sender, UploadProgressChangedEventArgs e)
        {
            //this.listView1.SelectedItems[0].SubItems[8].Text = e.ProgressPercentage.ToString() + "% complete.";
            int progress = e.ProgressPercentage * 2;
            if (progress <= 100)
                this.progressBar1.Value = progress;
        }

        private void request_UploadFileCompleted(object sender, UploadFileCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                this.listView1.SelectedItems[0].SubItems[8].Text = e.Error.ToString();
                
                //retries/goback
                int attempts, retries = 0;
                Int32.TryParse(listView1.SelectedItems[0].SubItems[9].Text, out attempts);
                Int32.TryParse(replaceVariables(listView1.SelectedItems[0].SubItems[10].Text), out retries);
                if (attempts < retries)
                {
                    int goback = 0;
                    Int32.TryParse(listView1.SelectedItems[0].SubItems[11].Text, out goback);
                    {
                        selectedTrial = selectedTrial - goback - 1;
                        attempts++;
                        listView1.SelectedItems[0].SubItems[9].Text = attempts.ToString();
                        timer1.Enabled = true;
                    }
                }
                else
                {
                    this.listView1.SelectedItems[0].SubItems[0].Text = "FAIL";
                    selectedTrial--;
                    this.button3.Text = "Start Auto Test";
                    this.button3.Enabled = true;
                    sheetsComboBox.Enabled = true;
                }
            }
            else
            {
                this.listView1.SelectedItems[0].SubItems[8].Text = "Upload Completed";
                this.listView1.SelectedItems[0].SubItems[0].Text = "SETUP";
                this.timer1.Enabled = true;
            }
            this.UpdateTrialResults();
            listView1.Enabled = true;
        }

        private bool wildCardCompare(string input, string pattern)
        {
        Boolean result;
            if (pattern.Contains("*"))
            {
                result = true;
                string[] sPattern = pattern.Split('*');
                for (int i = 0; i < sPattern.Length; i++)
                {
                    if (sPattern[i] != "")
                    {
                        if (i == 0)
                        {
                            if (!input.StartsWith(sPattern[i]))
                                result = false;
                        }
                        else if (i == sPattern.Length - 1)
                        {
                            if (!input.EndsWith(sPattern[i]))
                                result = false;
                        }
                        else if (!input.Contains(sPattern[i]))
                            result = false;
                    }
                }
            }
            else
                result = input.Equals(pattern);

        return result;
        }

        private string convertToHex(string asciiString, string delim)
        {
            string hex = "";
            foreach (char c in asciiString)
            {
                int tmp = (int) c;
                hex += tmp.ToString("X2") + delim;
            }
            hex = hex.Remove(hex.Length - delim.Length, delim.Length);
            return hex;
        }
        /// <summary>
        /// Converts a string to a space delimited sas format
        /// </summary>
        /// <param name="text">Orignal Text</param>
        /// <param name="numberOfBytes">Number of Bytes to PADLEFT</param>
        /// <returns></returns>
        private string stringToSAS(string text, int numberOfBytes)
        {
            string result = "";
            //pad with zeroes
            text = text.PadLeft(numberOfBytes * 2, '0');
            //spaces between bytes
            for (int i = 0; i < numberOfBytes * 2; i = i + 2)
                result = result + text.Substring(i, 1) + text.Substring(i + 1, 1) + " ";
            //remove last space
            result = result.TrimEnd();
            return result;
        }


        public static async Task<int> RunProcessAsync(string fileName, string args)
        {
            using (var process = new Process
            {
                StartInfo =
                {
                    FileName = fileName, Arguments = args,
                    UseShellExecute = false, CreateNoWindow = true,
                    RedirectStandardOutput = true, RedirectStandardError = true
                },
                EnableRaisingEvents = true
            })
            {
                return await RunProcessAsync(process).ConfigureAwait(false);

            }
        }


        private static Task<int> RunProcessAsync(Process process)
        {
            var tcs = new TaskCompletionSource<int>();


            //request.UploadFileCompleted += new UploadFileCompletedEventHandler(request_UploadFileCompleted);
            //request.UploadProgressChanged += new UploadProgressChangedEventHandler(request_UploadProgressChanged);
            process.Exited += (s, ea) => tcs.SetResult(process.ExitCode);

            process.OutputDataReceived += (s, ea) => Console.WriteLine(ea.Data);
            //process.OutputDataReceived += (s, ea) => settext(ea.Data);
            process.ErrorDataReceived += (s, ea) => Console.WriteLine("ERR: " + ea.Data);

            bool started = process.Start();
            if (!started)
            {
                //you may allow for the process to be re-used (started = false) 
                //but I'm not sure about the guarantees of the Exited event in such a case
                throw new InvalidOperationException("Could not start process: " + process);
            }

            process.BeginOutputReadLine();
            process.BeginErrorReadLine();



            return tcs.Task;
        }



        public string startProcess(string process, string inputs, int processMaxTime)
        {

            ProcessStartInfo startInfo = new ProcessStartInfo(process, inputs);
           
            //startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            //startInfo.WindowStyle = ProcessWindowStyle.Minimized;
            //startInfo.WindowStyle = ProcessWindowStyle.Normal;

            Process myProcess = Process.Start(startInfo);
            if (processMaxTime > 0)
            {
                myProcess.WaitForExit(processMaxTime);
                if (myProcess.HasExited)
                {
                    return "Process Completed - ExitCode(" + myProcess.ExitCode + ")";
                    //return myProcess.StandardOutput.ReadToEnd();
                }
                else
                {
                    myProcess.Kill();
                    while (!myProcess.HasExited) ;
                    return "Process did not finish in allocated time (" + (processMaxTime / 60000).ToString() + " minutes).\n";
                }
            }
            else
                return "Process left running indefinitely...";
 
        }

        
        /// <summary>
        /// Performs zip functions: Extract, ExtractALL
        /// </summary>
        /// <param name="command">Function to perform</param>
        /// <param name="arg1">Zip File Name</param>
        /// <param name="arg2">Text Quantifier</param>
        /// <param name="destination">Output destination</param>
        /// <returns>bool: success</returns>
        private bool zipCommands(string command, string arg1, string arg2, string destination)
        {
            try
            {

                bool success = false;

                if (destination == "")
                    destination = Application.StartupPath;
                listView1.SelectedItems[0].SubItems[8].Text = "Opening: " + arg1;
                
                if (arg1.Contains(".ISO") || arg1.Contains(".iso"))
                {
                    string overWrite = "-aoa"; //over write old files
                    if (arg2.StartsWith("-ao") && arg2.Length == 4)
                        overWrite = arg2;
                    string SevenZPath = Path.Combine(Application.StartupPath + "\\7z\\", "7z.exe");
                    string inputs = " x \"" + arg1 + "\" -o\"" + destination + "\\" + "\" " + overWrite;
                    int processWait = 900000;
                    string isoExtractText = startProcess(SevenZPath, inputs, processWait);
                    if (isoExtractText.StartsWith("Process Completed"))
                    {
                        //string isoName = arg1.Substring(arg1.LastIndexOf(@"\") + 1);
                        listView1.SelectedItems[0].SubItems[8].Text = "Extracted: igt_full_install.zip from " + arg1;
                        arg1 = Path.Combine(destination, "igt_full_install.zip");
                        success = true;
                    }
                }
                
                switch (command)
                {
                    case "Archive":
                        if (File.Exists(destination))
                        {
                            using (ZipFile zip = new ZipFile(destination))
                            {
                                string zFileName = destination;
                                string[] zFiles = arg1.Split(',');
                                listView1.SelectedItems[0].SubItems[8].Text = "";
                                foreach (string zFile in zFiles)
                                {
                                    if (zFile.Contains("."))
                                        zip.AddFile(zFile, arg2);
                                    else
                                        zip.AddDirectory(zFile);
                                    listView1.SelectedItems[0].SubItems[8].Text += zFile + " added to " + zFileName + "\n";
                                }
                                zip.Save(zFileName);
                                success = true;
                            }
                        }
                        else
                        {
                            using (ZipFile zip = new ZipFile())
                            {
                                string zFileName = destination;
                                string[] zFiles = arg1.Split(',');
                                listView1.SelectedItems[0].SubItems[8].Text = "";
                                    foreach (string zFile in zFiles)
                                    {
                                        if (zFile.Contains("."))
                                            zip.AddFile(zFile, arg2);
                                        else
                                            zip.AddDirectory(zFile);
                                        listView1.SelectedItems[0].SubItems[8].Text += zFile + " added to " + zFileName + "\n";
                                    }
                                zip.Save(zFileName);
                                success = true;
                            }
                        }
                        break;

                    case "ExtractIsoOnly":
                        // Do Nothing
                        break;
                    case "Details":
                        using (ZipFile zip = ZipFile.Read(arg1))
                        {
                            string zDetails = "";
                            zDetails = "<details source=\"" + arg1 + "\">\n";
                            foreach (ZipEntry e in zip)
                            {
                                //skip getting information if filter is not met
                                if (arg2 != "" && !e.FileName.Contains(arg2))
                                {
                                    //skip this file
                                }
                                //get details
                                else
                                {
                                    FileInfo fi = new FileInfo(e.FileName);
                                    zDetails += "  <file>\n";
                                    zDetails += "    <Name>" + fi.Name + "</Name>\n";
                                    zDetails += "    <Type>" + fi.Extension + "</Type>\n";
                                    zDetails += "    <Modified>" + e.ModifiedTime.ToString() + "</Modified>\n";
                                    long asize = e.UncompressedSize;
                                    zDetails += "    <Size>" + asize.ToString() + "</Size>\n";
                                    double ratio = e.CompressionRatio;
                                    zDetails += "    <Ratio>" + ratio.ToString("N0") + "%" + "</Ratio>\n";
                                    long csize = e.CompressedSize;
                                    zDetails += "    <Packed>" + csize.ToString() + "</Packed>\n";
                                    zDetails += "    <Attributes>" + e.Attributes + "</Attributes>\n";
                                    zDetails += "    <Path>" + e.FileName.Replace(fi.Name, "") + "</Path>\n";
                                    long crc = e.Crc;
                                    zDetails += "    <Crc>" + e.Crc.ToString("X2") + "</Crc>\n";
                                    zDetails += "  </file>\n";
                                }
                                
                            }
                            zDetails += "</details>";
                            success = storeVariables(listView1.SelectedItems[0].SubItems[7].Text, zDetails, "");
                        }
                        break;
                    case "Extract":
                        success = false;        
                        using (ZipFile zip = ZipFile.Read(arg1))
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = "Extracting: " + arg2 + " from " + arg1;
                            foreach (ZipEntry e in zip)
                            {
                                if (e.FileName.Contains(arg2))
                                {
                                    e.Extract(destination, ExtractExistingFileAction.OverwriteSilently);
                                    success = true;
                                }

                            }
                        }
                        break;
                                                                    
                    case "ExtractAll":
                        success = false;
                        //button3.Text = "Cancel Extraction";
                        using (ZipFile zip = ZipFile.Read(arg1))
                        {
                            listView1.SelectedItems[0].SubItems[8].Text = "Extracting: " + arg1;
                            zip.ExtractAll(destination, ExtractExistingFileAction.OverwriteSilently);
                            success = true;
                        }
                        break;

                    case "ExtractAsync":
                        success = true;
                        Task.Factory.StartNew(() =>
                        {
                            System.IO.Compression.ZipFile.ExtractToDirectory(arg1, destination);
                        }); 

                        break;

                    default:
                        success = false;
                        break;
                }

                return success;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// Handles logical comparison/expressions
        /// </summary>
        /// <param name="statement">Logical Expression</param>
        /// <returns>Boolean result of logical expression</returns>
        private bool logicalExpression(string statement)
        {
            bool result = false;

            //greater than equal to verification
            if (statement.Contains(">="))
            {
                string[] compareValues = statement.Replace(">=", ",").Split(',');
                if (Convert.ToDouble(replaceVariables(compareValues[0])) >= Convert.ToDouble(replaceVariables(compareValues[1])))
                //if (Int64.Parse(compareValues[0]) >= Int64.Parse(compareValues[1]))
                    result = true;
                
            }
            //less than equal to verification
            else if (statement.Contains("<="))
            {
                string[] compareValues = statement.Replace("<=", ",").Split(',');
                if (Convert.ToDouble(replaceVariables(compareValues[0])) <= Convert.ToDouble(replaceVariables(compareValues[1])))
                //if (Int64.Parse(compareValues[0]) <= Int64.Parse(compareValues[1]))
                {
                    result = true;
                    if (compareValues.Length > 2)
                    {
                        if (Convert.ToDouble(replaceVariables(compareValues[1])) <= Convert.ToDouble(replaceVariables(compareValues[2])))
                        //if (Int64.Parse(compareValues[1]) <= Int64.Parse(compareValues[2]))
                            result = true;
                        else
                            result = false;
                    }
                }
            }
            //equal to and not equal to comparisons
            else if (statement.Contains("="))
            {
                string modState = statement.Replace("!", "");
                int indexOfEqual = modState.IndexOf('=');
                string leftSideComp = modState.Substring(0, indexOfEqual);
                string rightSideComp = "";
                if (indexOfEqual < modState.Length - 1)
                    rightSideComp = modState.Substring(indexOfEqual + 1);
                
                leftSideComp = replaceVariables(leftSideComp);
                rightSideComp = replaceVariables(rightSideComp);

                if (rightSideComp.Contains("*"))
                {
                    result = true;
                    string[] ContainArgs = rightSideComp.Split('*');
                    for (int i = 0; i < ContainArgs.Length; i++)
                    {
                        if (ContainArgs[i] != "")
                        {
                            if (i == 0)
                            {
                                if (!leftSideComp.StartsWith(ContainArgs[i], StringComparison.CurrentCultureIgnoreCase))
                                    result = false;
                            }

                            else if (i == ContainArgs.Length - 1)
                            {
                                if (!leftSideComp.EndsWith(ContainArgs[i], StringComparison.CurrentCultureIgnoreCase))
                                    result = false;
                            }

                            else if (!ContainsCaseInsensitive(leftSideComp, ContainArgs[i]))
                                result = false;
                        }
                    }
                }
                else
                    if (leftSideComp == rightSideComp)
                        result = true;

                // != check >> !-NOT the results if true.
                if (statement.Contains("!="))
                    result = !result;
            }
            //greater than comparison
            else if (statement.Contains(">"))
            {
                string[] compareValues = statement.Split('>');
                if (Convert.ToDouble(replaceVariables(compareValues[0])) > Convert.ToDouble(replaceVariables(compareValues[1])))
                //if (Int64.Parse(compareValues[0]) > Int64.Parse(compareValues[1]))
                    result = true;
            }
            //less than comparison
            else if (statement.Contains("<"))
            {
                string[] compareValues = statement.Split('<');
                if (Convert.ToDouble(replaceVariables(compareValues[0])) < Convert.ToDouble(replaceVariables(compareValues[1])))
                //if (Int64.Parse(compareValues[0]) < Int64.Parse(compareValues[1]))
                    result = true;
            }

            //result
            return result;
        }

        private void SelectConnectedEgm(string EGM)
        {
            int index = 0;
            if (Int32.TryParse(EGM, out index))
            {
                if (index < ConnectedEGMsListView.Items.Count)
                {
                    ConnectedEGMsListView.Items[index].Selected = true;
                    selectedEGM = index;
                }
            }
            else
            {
                for (int i = 0; i < ConnectedEGMsListView.Items.Count; i++)
                {
                    if (ConnectedEGMsListView.Items[i].SubItems[0].Text == EGM || ConnectedEGMsListView.Items[i].SubItems[1].Text == EGM)
                    { 
                        ConnectedEGMsListView.Items[i].Selected = true;
                        selectedEGM = i;
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Creates and stores values in to Variables
        /// </summary>
        /// <param name="variableString">Variable Name(s)</param>
        /// <param name="dataString">Value(s) to store</param>
        /// <param name="delimiter">Delimiter of the Values</param>
        /// <returns>Boolean Success</returns>
        private bool storeVariables(string variableString, string dataString, string delimiter)
        {
            if (variableString != "")
            {
                try
                {
                    // clear debug1
                    if (listView1.Items.Count > 0 && listView1.SelectedItems.Count > 0)
                        listView1.SelectedItems[0].SubItems[8].Text = "";
                    if (delimiter != "")
                        dataString = dataString.Replace(delimiter, ((char)167).ToString());
                    else
                        dataString = dataString.Replace(",", ((char)167).ToString());
                    // check for variables within the variable name
                    Regex regexVars = new Regex("\\$\\{[^\\}]+\\}");
                    if (regexVars.IsMatch(variableString))
                    {
                        variableString = replaceVariables(variableString);
                    }
                    else if (variableString.Contains("VariableVariable"))
                    {
                        variableString = "Variable" + dynamicVariables[variableString.Replace("VariableVariable", "Variable")];
                    }
                    else if (!variableString.EndsWith("[]") && variableString.Contains("[") && variableString.Contains("]"))
                    {
                        string[] splitVals = variableString.Split('[');
                        variableString = splitVals[0];
                        for (int i = 1; i < splitVals.Length; i++)
                        {
                            string key = splitVals[i].Substring(0, splitVals[i].IndexOf("]"));
                            if (dynamicVariables.ContainsKey(key))
                                variableString += "[" + dynamicVariables[key] + splitVals[i].Substring(splitVals[i].IndexOf("]"));
                            //variableString = variableString.Substring(0, variableString.IndexOf('[') + 1) + dynamicVariables[key] + "]";
                            else
                                variableString += "[" + splitVals[i];
                        }
                    }

                    if (variableString.Contains(","))
                    {
                        string[] indexes = variableString.Split(',');
                        string[] values = dataString.Split((char)167);
                        for (int i = 0; i < indexes.Length && i < values.Length; i++)
                        {
                            if (dynamicVariables.ContainsKey(indexes[i]))
                                dynamicVariables[indexes[i]] = values[i];

                            else
                                dynamicVariables.Add(indexes[i], values[i]);
                            if (listView1.Items.Count > 0 && listView1.SelectedItems.Count > 0)
                                listView1.SelectedItems[0].SubItems[8].Text += indexes[i] + "=\"" + values[i] + "\"\r\n";
                        }
                    }
                    else if (!variableString.Contains("StartingVariable"))
                    {
                        //array impementation
                        if (variableString.EndsWith("[]"))
                        {
                            string[] values = dataString.Split((char)167);
                            string key = variableString.Replace("[]", ".Length");
                            if (dynamicVariables.ContainsKey(key))
                                dynamicVariables[key] = values.Length.ToString();
                            else
                                dynamicVariables.Add(key, values.Length.ToString());

                            for (int i = 0; i < values.Length; i++)
                            {
                                key = variableString.Insert(variableString.IndexOf(']'), i.ToString());
                                if (dynamicVariables.ContainsKey(key))
                                    dynamicVariables[key] = values[i];
                                else
                                    dynamicVariables.Add(key, values[i]);
                                if (listView1.Items.Count > 0 && listView1.SelectedItems.Count > 0)
                                    listView1.SelectedItems[0].SubItems[8].Text += key + "=\"" + values[i] + "\"\r\n";
                            }
                        }

                        else
                        {
                            if (dataString.Contains(((char)167).ToString()))
                                dataString = dataString.Replace(((char)167).ToString(), ",");
                            if (dynamicVariables.ContainsKey(variableString))
                                dynamicVariables[variableString] = dataString;
                            else
                                dynamicVariables.Add(variableString, dataString);
                            //debug
                            if (listView1.Items.Count > 0 && listView1.SelectedItems.Count > 0)
                                listView1.SelectedItems[0].SubItems[8].Text = variableString + "=\"" + dataString + "\"\r\n";
                        }
                    }
                    else
                    {
                        int startIndex = Int16.Parse(variableString.Replace("StartingVariable", ""));
                        string[] values = dataString.Split((char)167);
                        string variableName = variableString.Replace("Starting", "");
                        // store the length of the variables in the first variable
                        if (dynamicVariables.ContainsKey(variableName))
                            dynamicVariables[variableName] = values.Length.ToString();
                        else
                            dynamicVariables.Add(variableName, values.Length.ToString());

                        for (int i = 0; i < values.Length; i++)
                        {
                            variableName = "Variable" + (startIndex + i + 1).ToString();
                            if (dynamicVariables.ContainsKey(variableName))
                                dynamicVariables[variableName] = values[i];
                            else
                                dynamicVariables.Add(variableName, values[i]);
                            //debug
                            if (listView1.Items.Count > 0 && listView1.SelectedItems.Count > 0)
                                listView1.SelectedItems[0].SubItems[8].Text += variableName + "=\"" + values[i] + "\"\r\n";
                        }
                    }
                    return true;
                }
                catch (Exception e)
                {
                    //MessageBox.Show("invalid variable name");
                    if (listView1.Items.Count > 0 && listView1.SelectedItems.Count > 0)
                        listView1.SelectedItems[0].SubItems[8].Text = e.ToString();
                    return false;
                }
            }
            else
            {
                if (listView1.Items.Count > 0 && listView1.SelectedItems.Count > 0)
                    listView1.SelectedItems[0].SubItems[8].Text = "No Result Variable Specified";
                return false;
            }
        }
        /// <summary>
        /// Gets the value of the G2S attribute
        /// </summary>
        /// <param name="attributeName">Name of the attribute</param>
        /// <returns>The value of the attribute</returns>
        private string getAttributeValue(string attributeName)
        {
            string value = "";
            XmlDocument xse = new XmlDocument();
            xse.LoadXml(G2SMessagesListView.SelectedItems[0].Tag.ToString().Substring(G2SMessagesListView.SelectedItems[0].Tag.ToString().IndexOf("<?xml")));
            XmlDocument xm = new XmlDocument();
            // if the selected message was recieved
            try
            {
                xm.LoadXml(xse.GetElementsByTagName("g2s:g2sRequest")[1].ChildNodes[0].Value);
            }
            // if the selected message was sent
            catch
            {
                xm.LoadXml(xse.GetElementsByTagName("g2sRequest")[1].ChildNodes[0].Value);
            }
            try
            {
                foreach (XmlNode element in xm.ChildNodes)
                    if (element.NodeType == XmlNodeType.Element)
                    {                                            
                        value = attributeValueFromxMessage(element, attributeName);
                    }
                
            }
            catch (Exception)
            {
                value = "Not Found";
            }
            return value;
        }

        private string getSelectedListViewDataNew(ListView lvi, string criteria)
        {
            string data = "";
            if (lvi.SelectedItems.Count > 0)
            {
                if (criteria.Contains(","))
                {
                    string outerText = replaceVariables(removeWhiteSpace(criteria.Replace("&#xA;", "\n").Replace("\n", "").Replace("\r", "")));
                    string startTag = outerText.Substring(0, outerText.IndexOf(',', 1));
                    string endTag = outerText.Substring(outerText.IndexOf(',', 1) + 1);
                    string temp = removeWhiteSpace(lvi.SelectedItems[0].Tag.ToString().Replace("&amp;gt;", ">").Replace("&amp;lt;", "<").Replace("&amp;amp;", "&").Replace("&amp;apos;", "'").Replace("&amp;quot;", "\"").Replace("&gt;", ">").Replace("&lt;", "<").Replace("&#xA;", "\n").Replace("\n", ""));
                    data = getInnerTextIO(temp, startTag, endTag);
                }

                else if (criteria == "")
                {
                    data = lvi.SelectedItems[0].Tag.ToString();
                }

                else
                {
                    string attributeName = criteria;
                    string[] values = lvi.SelectedItems[0].Tag.ToString().Replace(attributeName + "=\"", "`").Split('`');
                    for (int i = 1; i < values.Length; i++)
                    {
                        // do not append a comma on the last occurence
                        if (i == values.Length - 1)
                            data += values[i].Substring(0, values[i].IndexOf("\""));
                        else
                            data += values[i].Substring(0, values[i].IndexOf("\"")) + ",";
                    }
                }
            }
            return data;
        }

        private string getSelectedListViewData(ListView lvi, string criteria)
        {
            string data = "";
            if (lvi.SelectedItems.Count > 0)
            {
                if (criteria.Contains(","))
                {
                    string[] headerTrailer = replaceVariables(removeWhiteSpace(criteria.Replace("&#xA;", "\n").Replace("\n", "").Replace("\r", ""))).Split(',');
                    string temp = removeWhiteSpace(lvi.SelectedItems[0].Tag.ToString().Replace("&amp;gt;", ">").Replace("&amp;lt;", "<").Replace("&amp;amp;", "&").Replace("&amp;apos;", "'").Replace("&amp;quot;", "\"").Replace("&gt;", ">").Replace("&lt;", "<").Replace("&#xA;", "\n").Replace("\n", ""));
                    string[] values = temp.Replace(headerTrailer[0], "`").Split('`');
                    for (int i = 1; i < values.Length; i++)
                        if (values[i].Contains(headerTrailer[1]))
                            data += values[i].Substring(0, values[i].IndexOf(headerTrailer[1])) + ",";
                    //remove the last comma
                    data = data.Substring(0, data.Length - 1);
                 }

                else if (criteria == "")
                {
                    data = lvi.SelectedItems[0].Tag.ToString();
                }

                else
                {
                    string attributeName = criteria;
                    string[] values = lvi.SelectedItems[0].Tag.ToString().Replace(attributeName + "=\"", "`").Split('`');
                    for (int i = 1; i < values.Length; i++)
                    {
                        // do not append a comma on the last occurence
                        if (i == values.Length - 1)
                            data += values[i].Substring(0, values[i].IndexOf("\""));
                        else
                            data += values[i].Substring(0, values[i].IndexOf("\"")) + ",";
                    }
                }
            }
            return data;
        }
        private bool selectListViewItem(ListView lvi, string subItemText, string tagText, string scanLimit)
        {
            bool itemSelected = false;
            int items = lvi.Items.Count;
            int scanPrevious;
            if (scanLimit == "")
                scanPrevious = 0;
            else if (scanLimit == "MARK")
            {
                if (lvi.Name == "G2SMessagesListView")
                    scanPrevious = items - g2sMessageMark - 2;
                else
                    scanPrevious = items - g2sEventMark - 2;
            }
            else if (scanLimit == "ALL")
                scanPrevious = items - 1;
            else
                Int32.TryParse(replaceVariables(scanLimit), out scanPrevious);
            bool found = false;
            if (scanPrevious > items - 1)//ensure that you can't go back past the number of messages
                scanPrevious = items - 1;
            //Scan received items
            for (int i = 0; found == false && i <= scanPrevious; i++)
            {
                //Select the last listview item and keep going back until message found
                lvi.Items[items - i - 1].Selected = true;

                if (lvi.SelectedItems[0].SubItems[1].Text == subItemText || subItemText == "")
                {
                    found = true;
                    itemSelected = true;
                    //verify multiple attributes are present
                    //if (tagText.Contains(","))
                    if (tagText != "")
                    {
                        string[] attributeArray = removeWhiteSpace(replaceVariables(tagText).Replace("&#xA;", "\n").Replace("\n", "").Replace("\r", "")).Split(',');
                        for (int j = 0; j < attributeArray.Length; j++)
                        {
                            string tempTag = removeWhiteSpace(lvi.SelectedItems[0].Tag.ToString().Replace("&amp;gt;", ">").Replace("&amp;lt;", "<").Replace("&amp;amp;", "&").Replace("&amp;apos;", "'").Replace("&amp;quot;", "\"").Replace("&gt;", ">").Replace("&lt;", "<").Replace("&#xA;", "\n").Replace("\n", ""));
                            if (!tempTag.Contains(attributeArray[j]))
                            {
                                itemSelected = false;
                                if (listView1.SelectedItems.Count > 0)
                                    listView1.SelectedItems[0].SubItems[8].Text = attributeArray[j] + " was not found in the message.";
                                //Check previous messages if the same message type is sent more than once.
                                if (i <= scanPrevious)
                                    found = false;
                            }
                        }

                    }

                }
            }
            return itemSelected;
        }

        /// <summary>
        /// Replaces the name of the Variable with it's value.
        /// </summary>
        /// <param name="message">Original Text with variable names.</param>
        /// <returns>Resulting text after replacemen.</returns>
        private string replaceVariables(string message)
        {
            string dynaHostLocation = "http://" + GetIP() + ":" + portNumber.ToString();  //keyword dynaHostLocation
            message = message.Replace("dynaHostLocation", dynaHostLocation);
            message = message.Replace("SASADDRESS", Int16.Parse(sasAddressTextBox.Text).ToString("X2"));

            // find pattern *${*}* 
            Regex regexVars = new Regex("\\$\\{[^\\}]+\\}");
            if (regexVars.IsMatch(message))
            {
                int replaceCount;
                do
                {
                    replaceCount = 0;
                    string[] keys = getInnerText(message, "${,}").Split(',');
                    foreach (string key in keys)
                    {
                        if (dynamicVariables.ContainsKey(key) && key.Length > 0)
                        {
                            message = message.Replace("${" + key + "}", dynamicVariables[key]);
                            replaceCount++;
                        }
                    }
                } while (replaceCount > 0);
            }
            // use old variable method
            else
            {
                for (int i = dynamicVariables.Count - 1; i >= 0; i--)
                {
                    message = message.Replace(dynamicVariables.Keys[i], dynamicVariables.Values[i]);
                }
            }
            //foreach (string item in dynamicVariables.
                //message = message.Replace("Variable" + i.ToString(), dynamicVariables[i]);

            if (message.Contains("TestScriptSheets"))
                message = message.Replace("TestScriptSheets", sheetsComboBox.Items.Count.ToString());
            if (message.Contains("DateTimeNow"))
                message = message.Replace("DateTimeNow", DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:sszzz"));
            if (message.Contains("TSRSTARTUPPATH"))
                message = message.Replace("TSRSTARTUPPATH", Application.StartupPath);
            if (message.Contains("TSR_sessionId"))
                message = message.Replace("TSR_sessionId", host[ConnectedEGMsListView.SelectedItems[0].SubItems[1].Text].hostSessionId.ToString());
            if (message.Contains("TSR_USERNAME"))
                message = message.Replace("TSR_USERNAME", userName);
            if (message.Contains("TSR_TESTRESULTS"))
                message = message.Replace("TSR_TESTRESULTS", getTestResults());
            if (message.Contains("TSR_PAD_IPADDRESS"))
                message = message.Replace("TSR_PAD_IPADDRESS", padIpsComboBox.Text);
            if (message.Contains("TSR_SAS_PORT"))
                message = message.Replace("TSR_SAS_PORT", sasCommComboBox.Text);
            if (message.Contains("G2S_EGM_COMMSTATE"))
            {
                if (ConnectedEGMsListView.SelectedItems.Count < 1 && ConnectedEGMsListView.Items.Count > 0)
                    ConnectedEGMsListView.Items[0].Selected = true;
                if (ConnectedEGMsListView.SelectedItems.Count > 0)
                    message = message.Replace("G2S_EGM_COMMSTATE", ConnectedEGMsListView.SelectedItems[0].SubItems[3].Text);
            }


            return message;
        }

        private void updateProgValueSeq()
        {
            progValueSeq++;
            if (dynamicVariables.ContainsKey(("varProgValueSeq")))
                dynamicVariables["varProgValueSeq"] = progValueSeq.ToString();
            else
                dynamicVariables.Add("varProgValueSeq", progValueSeq.ToString());
        }

        private string getInnerTextIO(string origText, string startTag, string endTag)
        {
            
            string resultText = "";
            if (startTag == "LineEnd")
                startTag = "\n";
            if (endTag == "LineEnd")
                endTag = "\n";
            int indexOfStartTag = 0;
            int indexOfEndTag = 1;
            while (indexOfStartTag >= 0 && indexOfEndTag >= 1 && indexOfStartTag + startTag.Length < origText.Length)
            {
                indexOfStartTag = origText.IndexOf(startTag, indexOfStartTag);
                indexOfEndTag = origText.IndexOf(endTag, indexOfStartTag + startTag.Length);
                if (indexOfStartTag > -1 && indexOfEndTag > -1)
                {
                    string innerText = origText.Substring(indexOfStartTag + startTag.Length, indexOfEndTag - startTag.Length - indexOfStartTag);
                    // get the inner most inner text
                    if (innerText.IndexOf(startTag) > -1)
                    {
                        int lioStartTag = innerText.LastIndexOf(startTag);
                        if (lioStartTag + startTag.Length < innerText.Length)
                            innerText = innerText.Substring(lioStartTag + startTag.Length);
                    }
                    resultText += innerText + ",";
                    indexOfStartTag = indexOfEndTag + endTag.Length;
                }
            }
            //remove the last comma
            if (resultText.Length > 0)
                return resultText.Substring(0, resultText.Length - 1);
            else
                return resultText;

        }
        private string getInnerText(string text, string outerText)
        {
            if (outerText.Contains(","))
            {
                string preText = replaceVariables(outerText.Substring(0, outerText.IndexOf(",")));
                string postText = replaceVariables(outerText.Substring(outerText.IndexOf(",") + 1));
                string data = "";
                if (postText.Contains(preText))
                {
                    string[] values = text.Replace(postText, "`").Split('`');
                    
                    for (int i = 0; i < values.Length - 1; i++)
                        if (values[i].Contains(preText))
                            data += values[i].Substring(values[i].LastIndexOf(preText) + 1) + ",";
                }
                else
                {
                    string[] values = text.Replace(preText, "`").Split('`');
     
                    for (int i = 1; i < values.Length; i++)
                        if (values[i].Contains(postText))
                            data += values[i].Substring(0, values[i].IndexOf(postText)) + ",";
                }
                //remove the last comma
                if (data.Length > 0)
                    data = data.Substring(0, data.Length - 1);

                return data;

            }
            //else if (text.Contains(outerText))
            //{
            //    return text.Substring(text.IndexOf(outerText));
            //}
            else
                return text;
        }

        /// <summary>
        /// Formats single line xml messages to indented multi-line.
        /// </summary>
        /// <param name="txt">Original Single Lined Text.</param>
        /// <returns>Indented multi-line result.</returns>
        private string addWhiteSpace(string txt)
        {
            if (txt.Contains("><"))
            {
                string[] splitString = txt.Replace("><", "`").Split('`');
                txt = splitString[0] + ">";
                string indent = "   ";
                for (int i = 1; i < splitString.Length; i++)
                {
                    txt += '\n' + indent + "<" + splitString[i] + ">";
                    if (i < splitString.Length / 2)
                        indent += "   ";
                    else if(indent.Length > 2)
                        indent.Substring(0, indent.Length - 3);
                }
            }
            return txt;
        }
        /// <summary>
        /// Removes white space/indentions from text
        /// </summary>
        /// <param name="txt">Orignal Text with white space</param>
        /// <returns>White space Trimmed result</returns>
        private string removeWhiteSpace(string txt)
        {
            if (txt.Contains(" <"))
            {
                string[] splitString = txt.Replace(" <", ((char)167).ToString()).Split((char)167);
                txt = splitString[0].TrimEnd();
                for (int i = 1; i < splitString.Length; i++)
                    txt += "<" + splitString[i].TrimEnd();
            }
            return txt;
        }
        /// <summary>
        /// Returns the name(s) of attribute(s) that have the value "GET"
        /// </summary>
        /// <param name="element">Xml Node Element</param>
        /// <returns>List of Attribute Names</returns>
        private List<string> look4AttributeValue(XmlNode element)
        {
            List<string> attributeNames = new List<string>();
            foreach (XmlAttribute attribute in element.Attributes)
                if (attribute.Value == "GET")
                {
                    attributeNames.Add(attribute.Name);
                }
            foreach (XmlNode subelement in element.ChildNodes)
            {
                attributeNames.AddRange(look4AttributeValue(subelement));
                return attributeNames;
            }
            return attributeNames;
        }
        /// <summary>
        /// Returns the values of attributes
        /// </summary>
        /// <param name="element">XML element node</param>
        /// <param name="attributeName">Name of the attribute</param>
        /// <returns>Value of the attribute</returns>
        private string attributeValueFromxMessage(XmlNode element, string attributeName)
        {
            foreach (XmlAttribute attribute in element.Attributes)
                if (attribute.Name == attributeName)
                {
                    return attribute.Value;
                }
            foreach (XmlNode subelement in element.ChildNodes)
            {
                return attributeValueFromxMessage(subelement, attributeName);
            }
            return string.Empty;
        }
        /// <summary>
        /// Sets the value of an xml attribute
        /// </summary>
        /// <param name="e">XML element node</param>
        /// <param name="attributeName">Attribute Name</param>
        /// <param name="attributeValue">Value of the attribute</param>
        private void setAttributeValue(XmlNode e, string attributeName, string attributeValue)
        {
            foreach (XmlAttribute attribute in e.Attributes)
                if (attribute.Name == attributeName)
                {
                    attribute.Value = attributeValue;
                    //break;
                }
            foreach (XmlNode subelement in e.ChildNodes)
            {
                setAttributeValue(subelement, attributeName, attributeValue);
            }
        }
        /// <summary>
        /// Adds the "g2s" name space to all the attributes and elements
        /// </summary>
        /// <param name="node">Xml element node</param>
        /// <returns>Result String</returns>
        private string addG2S(XmlNode node)
        {
            string cmd = "";
            if (node.NodeType == XmlNodeType.Element)
            {
               // if (node.Prefix == string.Empty)
                    cmd = "<g2s:" + node.Name;
                foreach (XmlAttribute a in node.Attributes)
                {
                   // if (a.Prefix == string.Empty)
                        cmd += " g2s:" + a.Name + "=\"" + a.Value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;") + "\"";
                }
                if (node.ChildNodes.Count > 0)
                {
                    cmd += ">";
                    foreach (XmlNode n in node.ChildNodes)
                        cmd += addG2S(n);
                    cmd += "</g2s:" + node.Name + ">";
                }
                else
                    cmd += " />";
            }
            else if (node.NodeType == XmlNodeType.Text)
                cmd += node.Value;
            // added for new version of g2s host simulator while also letting the old scripts work
            cmd = cmd.Replace("g2s:g2s:", "g2s:").Replace("g2s:igtMediaDisplay", "igtMediaDisplay").Replace("g2s:igtPC", "igtPC");
            return cmd;
        }

        /// <summary>
        /// File >> Exit Button Click Event
        /// </summary>
        /// <param name="sender">Original Sender Object</param>
        /// <param name="e">Event Argument</param>
        private void connectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isEnabled)
                sasCommPort.TxGPTime.Stop();
            Close();
        }
        /// <summary>
        /// Leave the server port text box event: Updates the G2S server port
        /// </summary>
        /// <param name="sender">Original Sender Object</param>
        /// <param name="e">Event Argument</param>
        private void ServerPortTextBox_Leave(object sender, EventArgs e)
        {
            int tempPort;         
            try
            {
                tempPort = Convert.ToInt16(serverPortTextBox.Text);
            }
            catch
            {
                MessageBox.Show("Invalid Port number :" + serverPortTextBox.Text);
                tempPort = 21777;
                serverPortTextBox.Text = "21777";
                serverPortTextBox.Refresh();
            }
            
            if (portNumber != tempPort)
            {
                host.Clear();
                portNumber = tempPort;
                if (portNumber > 0)
                {
                    server.Dispose();
                    server = new HttpServer(this, portNumber, commandsImplemented);
                }
                else
                    MessageBox.Show("Invalid Port number :" + portNumber.ToString());
            }
        }
        /// <summary>
        /// Cleanup to perform: Close commports, stop test execution, back up variables, close excel application
        /// </summary>
        private void TSRCleanup()
        {
            // stop test timer
            timer1.Enabled = false;
            // save current settings
            Properties.Settings.Default.Save();
            // close pad CommPorts
            foreach (KeyValuePair<string, SerialPort> kvp in port)
                port[kvp.Key].Close();
            // close sas CommPort
            if (isEnabled)
                sasCommPort.TxGPTime.Stop();
            // close tcp listener
            padServer.Dispose();
            // save backupvariables
            SaveVariablesToFile();
            File.Delete(Application.StartupPath + "\\VariableBackup.txt");
            FileStream backupVariables = new FileStream(Application.StartupPath + "\\VariableBackup.txt", FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter backupWriter = new StreamWriter(backupVariables);
            foreach (KeyValuePair<string, string> pair in dynamicVariables)
                backupWriter.WriteLine(pair.Key + "=\"" + pair.Value.Replace("\r", "").Replace("\n", "") + "\"");
            backupWriter.Close();
            //close analytics session
            try
            {
                AnalyticsSession.End();
            }
            catch
            { }
            // save and unhide temporary result file
            if (myExcelApp != null)
            {
                try
                {
                    myExcelApp.AutoRecover.Enabled = autoRecovery;
                    Excel.Workbooks myWorkbooks = myExcelApp.Workbooks;
                    // restore temp results properties and save the file before closing
                    if (myWorkbooks.Count > 0)
                    {
                        //Excel.Workbook myBook = myWorkbooks.get_Item(temporaryFileName);
                        File.SetAttributes(myWorkbook.FullName, FileAttributes.Normal);
                        myWorkbook.Save();
                        myWorkbook.Close();
                    }
                    myWorkbooks.Close();
                }
                catch { }
                //close the excel app used for testing
                try
                {
                    resultFile = false;
                    myExcelApp.Quit();
                }
                catch 
                {
                }
            }
            //close the alternate excel app if not used
            if (otherExcelApp != null)
            {
                try
                {
                    Excel.Workbooks wbs = otherExcelApp.Workbooks;

                    if (wbs.Count < 1)
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        Marshal.ReleaseComObject(wbs);
                        Marshal.ReleaseComObject(otherExcelApp);
                    }
                    if (otherExcelApp.UserControl)
                    {
                        foreach (Excel.Workbook wb in wbs)
                        {
                            wb.Save();
                        }
                            otherExcelApp.Quit();
                     }
                }
                catch 
                {
                }
            }

        }
        
        /// <summary>
        /// Closing main application event, check for user intention to close
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Cancel Event Argument</param>
        private void MasterForm_FormClosing(object sender, FormClosingEventArgs e)//System.ComponentModel.CancelEventArgs e) 
        {
            if (commandLineQuit)
            {
                TSRCleanup();
                if (!testScriptPassed)
                    Environment.Exit(1001);
            }
            /*else if (e.CloseReason != CloseReason.)
            {

                TSRCleanup();
            }*/
            else if (MessageBox.Show("Are you sure you want to exit?", "Confirm exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                TSRCleanup();
            }
        }
        /// <summary>
        /// Open File Dialog for test script
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // prepare open file dialog to only search for excel files (had trouble setting this in design view)
            //this.openFileDialog1.InitialDirectory = "\\\\rnoshpoint01\\EngineeringPA\\Test Scripts\\AVP Video\\TSR Approved Test Scripts\\";//default to approved folder
            if (File.Exists(suggestedFileName))
                this.openFileDialog1.FileName = suggestedFileName;
            else
            {
                //this.openFileDialog1.InitialDirectory = Application.StartupPath + "\\testScripts\\";
                this.openFileDialog1.FileName = Application.StartupPath + "\\testScripts\\G2S_Game_Auto_Test.xlsx";
            }
                this.openFileDialog1.Filter = "Excel Files (*.xls;*.xlsx)|*.xls;*.xlsx|All Files (*.*)|*.*";
            //this.openFileDialog1.Filter = "Excel Files (*.xls)|*.xls|All Files (*.*)|*.*";
            this.openFileDialog1.Title = "Open Test Script File";
            this.openFileDialog1.AutoUpgradeEnabled = false;
            if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (suggestedFileName != this.openFileDialog1.FileName)
                    workSheetNumber = 1;
               
                suggestedFileName = this.openFileDialog1.FileName;
                
                if (listView1.Items.Count > 0)
                    if (MessageBox.Show("Do you wish to clear the test list?", "Clear Test List?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        listView1.Items.Clear();
                        button6.Enabled = false;
                        saveAsToolStripButton.Enabled = false;
                    }
                //this.openFileDialog1.Dispose();
                OpenTestScript(suggestedFileName); 


            }
        }
        /// <summary>
        /// Update the Test Case List View
        /// </summary>
        /// <param name="worksheet">Excel Worksheet</param>
        private void UpdateTestList(Excel.Worksheet worksheet)
        {
            int rowCount = worksheet.UsedRange.Rows.Count + 1;
            this.Refresh();
            gotoLocations = new Dictionary<string, int>();
            // loop through rows of the spreadsheet and place each row in the list view
            listView1.BeginUpdate();
            Excel.Range range = null;
            for (int i = 2; i <= rowCount; i++)
            {
                range = worksheet.get_Range("A" + i.ToString(), "L" + i.ToString());
                System.Array myvalues = (System.Array)range.Cells.Value2;
                string[] strArray = ConvertToStringArray(myvalues);
                listView1.Items.Add(new ListViewItem(strArray));
                
                //add trial number to set, this makes goto very fast - ryan
                if(strArray[1] != "" && !gotoLocations.ContainsKey(strArray[1]))
                    gotoLocations.Add(strArray[1], i - 2);
                
                progressBar1.Value = (100 * i) / rowCount;
            }
            listView1.EndUpdate();
            //disable calculations in order to enhance performance while running the script
            try
            {
                worksheet.EnableCalculation = false;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.ToString());
            }
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Marshal.ReleaseComObject(range);
            //Marshal.FinalReleaseComObject(range);
            testScriptLabel.Text = suggestedFileName;
            storeVariables("TestScriptFileName", suggestedFileName, ""); 
            sheetsComboBox.SelectedIndex = workSheetNumber - 1;

        }
        /// <summary>
        /// Handle the deactivation of excel results file
        /// </summary>
        /// <param name="WorkBook">Work Book Name that was deactivated</param>
        private void WorkBookDeactivate(Excel.Workbook WorkBook)
        {
            //MessageBox.Show("Workbook Name = " + WorkBook.Name);
            if (WorkBook.Name == temporaryFileName && resultFile)
            {
                string fileName = myExcelApp.ActiveWorkbook.FullName; //get the fileName of the new workbook
                myExcelApp.Visible = false;  //make the main app invisible
                myExcelApp.ActiveWorkbook.Close(false, myExcelApp.ActiveWorkbook.FullName, false); //close the new workbook
                //start a new application
                otherExcelApp = new Excel.Application();
                otherExcelApp.Visible = true;
                Excel.Workbook newWorkBook = otherExcelApp.Workbooks.Open(fileName,
                                                    0,      // object UpdateLinks
                                                    false,   // object ReadOnly
                                                    5,      // object Format 5-nothing
                                                    "",     // object Password
                                                    "",     // object WriteResPassword
                                                    true,   // object Ignore Read Only Recommended message
                                                    Excel.XlPlatform.xlWindows, // object Origin
                                                    "\t",   // object Delimiter
                                                    true,  // object Editable
                                                    false,  // object Notify
                                                    0,      // object Converter
                                                    false,   // object AddtoMru - recently used files
                                                    false,  // object Local
                                                    false); // object CorruptLoad */

             }
        }
        private void updateExcelData(string cell1, string cell2, List<string> values)
        {
            //Excel.Workbook wbook = myExcelApp.Workbooks.get_Item(temporaryFileName);
            //Excel.Worksheet sheet = wbook.Sheets.get_Item(workSheetNumber);
            Excel.Range range = myWorksheet.get_Range(cell1, cell2);
            range.Value2 = values.ToArray();
            if (autoRun)
                try
                {
                    myWorkbook.Save();
                }
                catch { }
            GC.Collect();
            GC.WaitForPendingFinalizers();
            //Marshal.FinalReleaseComObject(range);
            Marshal.ReleaseComObject(range);
        }
        
        /// <summary>
        /// Prevent the closing of the Excel Results File
        /// </summary>
        /// <param name="WorkBook"></param>
        /// <param name="Cancel"></param>
        private void BeforeBookClose(Excel.Workbook WorkBook, ref bool Cancel)
        {
            //MessageBox.Show(WorkBook.Name + ", " + resultFile.ToString());
            if (WorkBook.Name == temporaryFileName && resultFile)
            {
                Cancel = true;
                if (myExcelApp.Workbooks.Count == 1)
                    myExcelApp.Visible = false;
            }
         
        }
        
        /// <summary>
        /// Clear all the pad text
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            padTextBox.Clear();
        }

        /// <summary>
        /// PAD Connect Button Click Event
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void padConnectButton_Click(object sender, EventArgs e)
        {
            if (padEtherCheckBox.Checked)
            {
                MessageBox.Show("Serial PAD and Ether PAD cannot talk at the same time.");
            }
            else
            {
                padEtherCheckBox.Enabled = false;
                if (!port.ContainsKey(padCommComboBox.Text))
                    try
                    {
                        SerialPort sPort = new SerialPort();
                        addPort(padCommComboBox.Text, sPort);
                        padConnectButton.Enabled = false;
                    }
                    catch
                    {
                        MessageBox.Show("COMMPORT IS NOT AVAILABLE!");
                    }
                else
                    MessageBox.Show("COMMPORT IS NOT AVAILABLE!");
            }
        }

        /// <summary>
        /// SAS Connect Button Click Event
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void sasConnectButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isEnabled)
                {
                    sasCommPort = new CommPort(sasCommComboBox.Text, sasAddressTextBox.Text, echoCheckBox.Checked);
                    //sasCommPort.echoEnabled = echoCheckBox.Checked;
                    sasCommPort.Start();
                    writeStringTimer.Elapsed += new ElapsedEventHandler(TimeToWrite);
                    writeStringTimer.Start();
                }
                else
                {
                    sasCommPort.Stop();
                    writeStringTimer.Stop();
                }
                isEnabled = !isEnabled;
                sasConnectButton.Enabled = false;
                //enable start test button
                //if (button3.Text == "Start Auto Test")
                //    button3.Enabled = true;
                
            }
            catch(Exception)
            {
                MessageBox.Show("COMMPORT IS NOT AVAILABLE!");
            }
        }
        /// <summary>
        /// Start/Pause Test Execution Button Click Event
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        public void button3_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count > 0)
            {
                if (timer1.Enabled == false)
                {
                    G2SMessagesListView.MultiSelect = false;
                    timer1.Enabled = true;
                    button3.Text = "Pause Auto Test";
                    button6.Enabled = false;
                    sheetsComboBox.Enabled = false;
                    saveAsToolStripButton.Enabled = false;
                    if (startTime == DateTime.MinValue)
                        startTime = DateTime.Now;
                }

                else
                {
                    timer1.Enabled = false;
                    button3.Text = "Start Auto Test";
                    string testResults = listView1.SelectedItems[0].SubItems[0].Text;
                    string testType = listView1.SelectedItems[0].SubItems[2].Text;
                    int nextItem = listView1.SelectedItems[0].Index + 1;
                    if (testType != "LOOP" && (testResults == "PASS" || testResults == "SETUP") && nextItem < listView1.Items.Count)
                    {
                        
                        listView1.Items[nextItem].SubItems[0].Text = "Test Paused";
                        listView1.Items[nextItem].BackColor = Color.Silver;
                    }
                    else
                    {
                        listView1.SelectedItems[0].SubItems[0].Text = "Test Paused";
                        listView1.SelectedItems[0].BackColor = Color.Silver;
                    }
                    button6.Enabled = true;
                    sheetsComboBox.Enabled = true;
                    saveAsToolStripButton.Enabled = true;
                }
            }
            else
                MessageBox.Show("No Test Items - Open Test Script File");
        }
        /// <summary>
        /// Future support
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void button4_Click(object sender, EventArgs e)
        {
            
        }
        /// <summary>
        /// Handle the return from the Save button of the View Variables form.
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        /// <param name="newVariableList">New list created by the variable form.</param>
        private void HandleVariableFormSaved(object sender, EventArgs args, SortedList<string, string> newVariableList)
        {
            dynamicVariables = newVariableList;
            SaveVariablesToFile();
        }
        /// <summary>
        /// View Variables Button Click Event: Show variables and values
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void button5_Click(object sender, EventArgs e)
        {
            /*Form1 vars = new Form1();
            vars.MyParentForm = this;
            vars.button2.Visible = true;
            vars.button2.Text = "SAVE";
            vars.button1.Visible = true;
            vars.button1.Text = "CLOSE";
            vars.button3.Visible = true;
            vars.button3.Text = "CLEAR";
            vars.Text = "Variables";
            vars.textBox1.ReadOnly = false;
            vars.textBox1.BackColor = SystemColors.Control;
            
            foreach (KeyValuePair<string, string> pair in dynamicVariables)
                vars.textBox1.Text += pair.Key + "=\"" + pair.Value.Replace("\r", "").Replace("\n", "") + "\"" + "\r\n";

            //new .show() method - so you can keep it open.
            vars.Show();*/
            Variables vars = new Variables(dynamicVariables);
            vars.FormSavedEvent += HandleVariableFormSaved;
            vars.Show();
        }
        /// <summary>
        /// Get the index of the selected EGM
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void ConnectedEGMsListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ConnectedEGMsListView.SelectedItems.Count > 0)
            {
                selectedEGM = ConnectedEGMsListView.SelectedIndices[0];
                string selEgmId = ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text;
                host[selEgmId].egmId = selEgmId;
            }
        }
        /// <summary>
        /// Get the user selected test case
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (button3.Text == "Start Auto Test")
            {
                if (listView1.SelectedItems.Count > 0)
                {
                    selectedTrial = listView1.SelectedIndices[0];
                }
            }
        }
        /// <summary>
        /// Save Button Click Event
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void button6_Click(object sender, EventArgs e)
        {
            SaveResults();
            button6.Enabled = false;
            saveAsToolStripButton.Enabled = false;
        }

        /// <summary>
        /// View G2S Message Double Click Event
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void G2SMessagesListView_DoubleClick_1(object sender, EventArgs e)
        {
            if (G2SMessagesListView.SelectedItems.Count != 0)
            {
                ListView.SelectedListViewItemCollection msgs;
                msgs = G2SMessagesListView.SelectedItems;               
                List<string> sMsgs = new List<string>();
                foreach (ListViewItem msg in msgs)
                    sMsgs.Add(msg.Tag.ToString());
                //this.Cursor = Cursors.WaitCursor;
                DisplayMessageForm dmf = new DisplayMessageForm(sMsgs);
                dmf.Show();
                //dmf.ShowDialog();
                //this.Cursor = Cursors.Arrow;
                //dmf.Close();
            }
        }

        /// <summary>
        /// View G2S Events and Errors Double Click Event
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void EventsAndErrorsListView_DoubleClick(object sender, EventArgs e)
        {
            if (EventsAndErrorsListView.SelectedItems.Count != 0)
            {
                List<string> sMsgs = new List<string>();
                sMsgs.Add(EventsAndErrorsListView.SelectedItems[0].Tag.ToString());
                //this.Cursor = Cursors.WaitCursor;
                DisplayMessageForm dmf = new DisplayMessageForm(sMsgs);
                dmf.Show();
                //dmf.ShowDialog();
                //this.Cursor = Cursors.Arrow;
                //dmf.Close();
            }
        }

        /// <summary>
        /// File Menu Save Click Event
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void saveAsToolStripButton_Click(object sender, EventArgs e)
        {
            SaveResults();
            button6.Enabled = false;
            saveAsToolStripButton.Enabled = false;
        }

        /// <summary>
        /// Disconnect PAD/SAS button click event
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void toolStripButtonDisconnect_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Commports will be closed", "Close Commports?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                //stop SAS commport if enabled
                if (isEnabled)
                {
                    sasCommPort.Stop();
                    writeStringTimer.Stop();
                }
                //close pad commports
                foreach (KeyValuePair<string, SerialPort> kvp in port)
                    port[kvp.Key].Close();
                port.Clear();
                isEnabled = false;
                padEtherCheckBox.Enabled = true;
                if (!padEtherCheckBox.Checked)
                    padConnectButton.Enabled = true;
                sasConnectButton.Enabled = true;
            }
        }
        /// <summary>
        /// Clear the results from the selected trial right click
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void clearSelectedResultsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(listView1.SelectedItems.Count > 0)
            listView1.SelectedItems[0].SubItems[0].Text = "";
            listView1.SelectedItems[0].BackColor = Color.White;
        }
        /// <summary>
        /// Clear all the test results right click
        /// </summary>
        /// <param name="sender">Original Sender</param>
        /// <param name="e">Event Argument</param>
        private void clearAllResultsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("All Results Will be cleared!", "Clear All Results?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                if (listView1.Items.Count > 0)
                {
                    for (int i = 0; i < listView1.Items.Count; i++)
                    {
                        listView1.Items[i].SubItems[0].Text = "";
                    }
                    listView1.BackColor = Color.White;
                }
            }
        }
        // Delete ALL Messages Below <right click> menuItem
        private void deleteALLMessagesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (G2SMessagesListView.SelectedItems.Count > 0)
            {
                if (MessageBox.Show("All G2S Messages below this will be removed", "Delete Below G2S Messages?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    int startIndex = G2SMessagesListView.SelectedItems[0].Index + 1;
                    
                    if (g2sMessageMark >= startIndex)
                        g2sMessageMark = startIndex - 1;
                    
                    deleteListViewItemsBelow(G2SMessagesListView, startIndex);

                }

            }
        }

        private void deleteListViewItemsBelow(ListView lvi, int startIndex)
        {
            int numberToRemove = lvi.Items.Count - startIndex;
            int count = 0;
            lvi.BeginUpdate();
            while (count < numberToRemove)
            {
                lvi.Items[startIndex].Tag = "";
                lvi.Items[startIndex].Remove();
                count++;
            }
            lvi.EndUpdate();
            lvi.Refresh();
          
        }
        
        // Delete Message with <right click> contextMenuItem
        private void deleteMessageMenuItem_Click(object sender, EventArgs e)
        {
        if (G2SMessagesListView.SelectedItems.Count > 0)
            {
                if (MessageBox.Show("Selected G2S Message will be removed", "Delete Message?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                    G2SMessagesListView.SelectedItems[0].Remove();
            }
        }
        // Delete all events and errors below <right click>
        private void deleteALLEventsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (EventsAndErrorsListView.SelectedItems.Count > 0)
            {
                if (MessageBox.Show("All Events below this will be removed", "Delete Below G2S Messages?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    int startIndex = EventsAndErrorsListView.SelectedItems[0].Index + 1;
                    
                    if (g2sEventMark >= startIndex)
                        g2sEventMark = startIndex - 1;

                    deleteListViewItemsBelow(EventsAndErrorsListView, startIndex);
                    //EventsAndErrorsListView.Items.Clear();
                }
            }

            //if (EventsAndErrorsListView.Items.Count > 0)
            //{
            //    if (MessageBox.Show("ALL Errors/Events will be removed.", "Delete ALL G2S Events/Errors?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            //        EventsAndErrorsListView.Items.Clear();
            //}
        }
        // Delete Message with delete key press.
        private void G2SMessagesListView_KeyUp(object sender, KeyEventArgs e)
        {
            //make sure test isn't running first
            if (button3.Text == "Start Auto Test")
            if (e.KeyCode == Keys.Delete)
            {
                if(G2SMessagesListView.SelectedItems.Count > 0)
                    if (MessageBox.Show("Selected G2S Message will be removed", "Delete Message?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                    {
                        int i = G2SMessagesListView.SelectedItems[0].Index;
                        G2SMessagesListView.SelectedItems[0].Remove();
                        if (i <= G2SMessagesListView.Items.Count - 1)
                            G2SMessagesListView.Items[i].Selected = true;
                    }
            }
        }
        // Delete Events with delete key press.
        private void EventsAndErrorsListView_KeyUp(object sender, KeyEventArgs e)
        {
            //make sure test isn't running first
            if (button3.Text == "Start Auto Test")
            if (e.KeyCode == Keys.Delete)
            {
                if (EventsAndErrorsListView.SelectedItems.Count > 0)
                    if (MessageBox.Show("Selected Event will be removed", "Delete Event?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                    {
                        int i = EventsAndErrorsListView.SelectedItems[0].Index;
                        EventsAndErrorsListView.SelectedItems[0].Remove();
                        if (i <= EventsAndErrorsListView.Items.Count - 1)
                            EventsAndErrorsListView.Items[i].Selected = true;
                    }
            }
        }
        // Help Doc
        private void toolGuideToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                object MSWord;
                Type objClassType = Type.GetTypeFromProgID("Word.Application");
                MSWord = Activator.CreateInstance(objClassType);
                object[] parameters;
                parameters = new object[1];
                parameters[0] = true;
                MSWord.GetType().InvokeMember("Visible", System.Reflection.BindingFlags.SetProperty, null, MSWord, parameters);

                //Create file extension for the doc you want to open
                string filename = Application.StartupPath + "\\Test_Script_Runner_Tool_Guide.doc";

                //Open my Word Document 
                //Get the currently opened documents in word
                object documents = MSWord.GetType().InvokeMember("Documents", System.Reflection.BindingFlags.GetProperty, null, MSWord, null);
                // Open up a document and make it visible to the user. 
                parameters = new object[15];
                parameters[0] = filename;             //File Name
                parameters[1] = System.Type.Missing;  //[ConfirmConversions]
                parameters[2] = System.Type.Missing;  //[ReadOnly]
                parameters[3] = System.Type.Missing;  //[Add to Recent Files]
                parameters[4] = System.Type.Missing;  //[passwordDocument]
                parameters[5] = System.Type.Missing;  //[Password Termplate]
                parameters[6] = System.Type.Missing;  //[Revert]
                parameters[7] = System.Type.Missing;  //[WritePasswordDocument]
                parameters[8] = System.Type.Missing;  //[WritePassword Template]
                parameters[9] = System.Type.Missing;  //[Format]
                parameters[10] = System.Type.Missing; //[Encoding]       
                parameters[11] = true;			      //[Visible]
                parameters[12] = System.Type.Missing; //[Open and Repair]
                parameters[13] = System.Type.Missing; //[Document Direction]
                parameters[14] = System.Type.Missing; //[NoEncodingDialog]

                //Get the active doc and store it in Current_doc				
                object Current_doc = documents.GetType().InvokeMember("Open", System.Reflection.BindingFlags.InvokeMethod, null, documents, parameters);
            }
            catch (Exception tge)
            {
                MessageBox.Show(tge.ToString());
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
         // Show the version of the TSR
         MessageBox.Show("Test Script Runner" + '\n' +
                         "Author: Anthony Folen" + '\n' +
                         "Version: " + TSR_Version + '\n', "About TSR", MessageBoxButtons.OK, MessageBoxIcon.Question);
        }

        private void deleteSelectedEventMenuItem_Click(object sender, EventArgs e)
        {
            if (EventsAndErrorsListView.SelectedItems.Count > 0)
                if (MessageBox.Show("Selected Event will be removed", "Delete Event?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    EventsAndErrorsListView.SelectedItems[0].Remove();
                }
        }
        /// <summary>
        /// Find and Select List View Item
        /// </summary>
        /// <param name="lvi">List View Object</param>
        private void findListViewItem(ListView lvi)
        {
            int selectedItem = 0;
            try
            {
                selectedItem = lvi.SelectedItems[0].Index;
            }
            catch
            { }
            FindForm find = new FindForm();
            find.MyParentForm = this;
            find.Location = new System.Drawing.Point(findLocationX, findLocationY);
            find.Text = lvi.Name.Replace("listView1", "Find Test").Replace("G2SMessagesListView", "Find Message").Replace("EventsAndErrorsListView", "Find Event");
            //update combo box items
            if (findText.Count > 0)
            {
                find.findComboBox.Text = findText[0];
                find.findComboBox.Items.AddRange(findText.ToArray());
            }

            if (find.ShowDialog() == DialogResult.OK)
            {
                if (find.findComboBox.Text != "")
                {
                    if (findText.Contains(find.findComboBox.Text))
                        findText.Remove(find.findComboBox.Text);
   
                    findText.Insert(0, find.findComboBox.Text);

                    bool found = false;
                    if (selectedItem == lvi.Items.Count - 1)
                        selectedItem = -1;
                    for (int i = selectedItem + 1; !found && i < lvi.Items.Count; i++)
                    {
                        for (int j = 0; !found && j < lvi.Items[0].SubItems.Count; j++)
                        {
                            //if (lvi.Items[i].SubItems[j].Text.Contains(findText[0]))
                            if (ContainsCaseInsensitive(lvi.Items[i].SubItems[j].Text, findText[0])) 
                            {
                                selectedItem = i;
                                found = true;
                            }
                        }
                    }
                    if (found)
                    {
                        lvi.Items[selectedItem].Selected = true;
                        // scroll found item
                        lvi.SelectedItems[0].EnsureVisible();
                    }
                    else if (selectedItem > 0)
                        MessageBox.Show("Reached the End");
                    else
                        MessageBox.Show("Could Not Find Text");
                }
                //leave find form open
                findLocationX = find.Location.X;
                findLocationY = find.Location.Y;
                find.Close();
                findListViewItem(lvi);
            }
            else if (find.DialogResult == DialogResult.Yes)
            {
                if (find.findComboBox.Text != "")
                {
                    if (findText.Contains(find.findComboBox.Text))
                        findText.Remove(find.findComboBox.Text);

                    findText.Insert(0, find.findComboBox.Text);
                    bool found = false;
                    if (selectedItem == 0)
                        selectedItem = lvi.Items.Count;
                    for (int i = selectedItem - 1; !found && i >= 0; i--)
                    {
                        for (int j = 0; !found && j < lvi.Items[0].SubItems.Count; j++)
                        {
                            //if (lvi.Items[i].SubItems[j].Text.Contains(findText[0]))
                            if (ContainsCaseInsensitive(lvi.Items[i].SubItems[j].Text, findText[0]))
                            {
                                selectedItem = i;
                                found = true;
                            }
                        }
                    }
                    if (found)
                    {
                        lvi.Items[selectedItem].Selected = true;
                        // scroll found item
                        lvi.SelectedItems[0].EnsureVisible();
                    }
                    else if (selectedItem < lvi.Items.Count - 1)
                        MessageBox.Show("Reached the Beginning");
                    else
                        MessageBox.Show("Could Not Find Text");
                }
                //leave find form open
                findLocationX = find.Location.X;
                findLocationY = find.Location.Y;
                find.Close();
                findListViewItem(lvi);
            }
            else
                find.Close();

        }

        private void findToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count > 1)
            {
                if (findLocationX == 3 && findLocationY == 3)
                {
                    findLocationX = this.Location.X + 30;
                    findLocationY = this.Location.Y + 30;
                }

                findListViewItem(listView1);
            }
        }

        private void findG2SmessageMNI_Click(object sender, EventArgs e)
        {
            if (G2SMessagesListView.Items.Count > 1)
            {
                if (findLocationX == 3 && findLocationY == 3)
                {
                    findLocationX = this.Location.X + 30;
                    findLocationY = this.Location.Y + 30;
                }

                findListViewItem(G2SMessagesListView);
            }
        }

        private void findEventsMenuItem_Click(object sender, EventArgs e)
        {
            if (EventsAndErrorsListView.Items.Count > 1)
            {
                if (findLocationX == 3 && findLocationY == 3)
                {
                    findLocationX = this.Location.X + 30;
                    findLocationY = this.Location.Y + 30;
                }

                findListViewItem(EventsAndErrorsListView);
            }
        }

        private void addCommentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                Form1 note = new Form1();
                note.MyParentForm = this;
                note.button1.Visible = true;
                note.button2.Visible = false;
                note.button3.Visible = false;
                note.Text = "Add Comment";
                note.textBox1.Text = "Result Notes";
                note.textBox2.Visible = true;
                note.commentLabel.Visible = true;
                if (note.ShowDialog() == DialogResult.OK)
                {
                    if (note.textBox2.Text != "")
                    {
                        //Excel.Worksheet sheet = (Excel.Worksheet)myExcelApp.Workbooks.get_Item(temporaryFileName).Sheets.get_Item(workSheetNumber);
                        string cellRange = "A" + (listView1.SelectedItems[0].Index + 2).ToString();
                        Excel.Range rng1 = myWorksheet.get_Range(cellRange, cellRange);
                        try
                        {
                            rng1.AddComment(note.textBox2.Text);
                        }
                        catch
                        {
                            rng1.ClearComments();
                            rng1.AddComment(note.textBox2.Text);
                        }
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        //Marshal.FinalReleaseComObject(rng1);
                        Marshal.ReleaseComObject(rng1);
                    }
                }
            }
        }
        /// <summary>
        /// Get the Test Results
        /// </summary>
        /// <returns>Result Text</returns>
        private string getTestResults()
        {
            string resultText;
            string failedTrials = "";
            float passedCount = 0;
            float failedCount = 0;
            float naCount = 0;
            float setupCount = 0;
            float skippedCount = 0;
            for (int i = listView1.SelectedItems[0].Index; i >= 0; i--)
            {
                string[] results = listView1.Items[i].SubItems[0].Text.Split(',');
                for (int j = 0; j < results.Length; j++)
                {
                    switch (results[j])
                    {
                        case "SETUP":
                            setupCount++;
                            break;
                        case "PASS":
                            passedCount++;
                            break;
                        case "FAIL":
                            failedCount++;
                            failedTrials += ';' + listView1.Items[i].SubItems[1].Text;
                            break;
                        case "N/A":
                            naCount++;
                            break;
                        default:
                            skippedCount++;
                            break;
                    }
                }
            }

            resultText = "Completed=" + (100*(setupCount + passedCount + failedCount + naCount) / (setupCount + passedCount + failedCount + naCount + skippedCount)).ToString() + "%";
            if (passedCount + failedCount == 0)
                resultText += ",Passed=100%";
            else
                resultText += ",Passed=" + (100 * (passedCount + naCount) / (passedCount + failedCount + naCount)).ToString() + "%";

            resultText += ",PassedCnt=" + passedCount.ToString() + ",N/A Cnt=" + naCount.ToString() + ",FailedCnt=" + failedCount.ToString() + ",SkippedCnt=" + skippedCount.ToString() + ",SetupCnt=" + setupCount.ToString();
            if (failedTrials.Length > 1)
            {
                failedTrials = failedTrials.Substring(1);
                resultText += "FailedTrials=" + failedTrials;
            }
            //calculate the test duration
            endTime = DateTime.Now;
            TimeSpan duration = endTime - startTime;
            resultText += ",TestDuration=" + duration;
            //check if script failed
            if (failedCount > 0)
                testScriptPassed = false;

            return resultText;
        }
        //enter button event in padCommand box
        private void padCommandTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if ((padConnectButton.Enabled == false || padEtherCheckBox.Checked) && button3.Text == "Start Auto Test")
            {
                if (e.KeyCode == Keys.Enter)
                {
                    try
                    {
                        if (padEtherCheckBox.Checked)
                        {
                            //port[padCommComboBox.Text].Write(padCommandTextBox.Text + "\r\n");
                            string egmUri = padIpsComboBox.Text + ":" + etherPadPortTextBox.Text;
                            string padCommand = padCommandTextBox.Text;
                            padServer.padTcpSend(egmUri, padCommand + "\r\n");
                            padCommandTextBox.Clear();
                            if (padCommand == "reboot")
                                padServer.closeSocket(egmUri);
                        }
                        else
                        {
                            if (!port.ContainsKey(padCommComboBox.Text))
                            {
                                SerialPort sPort = new SerialPort();
                                addPort(padCommComboBox.Text, sPort);
                            }
                        port[padCommComboBox.Text].Write(padCommandTextBox.Text + "\r\n");
                        padCommandTextBox.Clear();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("COMMPORT IS NOT AVAILABLE!");
                    }
                }
            }
            else
            {
                button3.Focus();
            }
                
        }

        private void findAssociationMessageMenuItem_Click(object sender, EventArgs e)
        {
            if (EventsAndErrorsListView.Items.Count > 1 && G2SMessagesListView.Items.Count > 1)
            {
                #region moreAccurateSearch_future dev
                /*bool found = false;
                string message;
                string textToFind;
                switch (EventsAndErrorsListView.SelectedItems[0].SubItems[1].Text)
                {
                    //For communications errors

                    //For class errors

                    //For all events
                    default:
                        message = "eventHandler.eventReport";
                        textToFind = "eventDateTime=\"" + EventsAndErrorsListView.SelectedItems[0].SubItems[3].Text;
                        found = findG2sAttributes(message, textToFind, "ALL");
                        if (found)
                            G2SMessagesListView.SelectedItems[0].EnsureVisible();

                        else
                            MessageBox.Show("Could not find associated message");
                        break;
                }*/
                
                #endregion
                
                string timeToFind = EventsAndErrorsListView.SelectedItems[0].SubItems[3].Text.Substring(0,21);
                int selectedItem = G2SMessagesListView.Items.Count - 1;
                
                try
                {
                    selectedItem = G2SMessagesListView.FindItemWithText(timeToFind, true, 0).Index;
                }
                catch
                {
                    MessageBox.Show("Could Not Find Associated Message");
                }

                G2SMessagesListView.Items[selectedItem].Selected = true;
                // scroll found item
                G2SMessagesListView.SelectedItems[0].EnsureVisible();
                //
                if(selectedItem != G2SMessagesListView.Items.Count - 1)
                    if (!G2SMessagesListView.SelectedItems[0].Tag.ToString().Contains(EventsAndErrorsListView.SelectedItems[0].SubItems[1].Text))
                    {
                        try
                        {
                            selectedItem = G2SMessagesListView.FindItemWithText(timeToFind, true, selectedItem + 1).Index;
                        }
                        catch
                        {
                            MessageBox.Show("Could Not Find Associated Message");
                        }
                        G2SMessagesListView.Items[selectedItem].Selected = true;
                        // scroll found item
                        G2SMessagesListView.SelectedItems[0].EnsureVisible();
                    }
            }
        }
        /// <summary>
        /// Bring up the test trial for viewing/editing
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0 && button3.Text == "Start Auto Test")
            {
                testViewForm tvf = new testViewForm(this);
                tvf.dataGridView1.Rows.Add();
                //tvf.dataGridView1.EditingPanel.Controls.
                //tvf.dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                tvf.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                for (int i = 0; i < tvf.dataGridView1.Columns.Count; i++)
                {
                    tvf.dataGridView1.Rows[0].Cells[i].Value = listView1.SelectedItems[0].SubItems[i].Text;
                }
                tvf.updateTips();
                //tvf.dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
                tvf.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

                tvf.Show();
            }
        }

        private void serverPortTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                editG2SmsgCheckBox.Focus();
            }
        }
        /// <summary>
        /// Resend/Edit and Resend G2S message
        /// </summary>
        /// <param name="edit"></param>
        private void reSendG2SMessage(bool edit)
        {
            string rawText = G2SMessagesListView.SelectedItems[0].Tag.ToString();
            string classCommand = G2SMessagesListView.SelectedItems[0].SubItems[1].Text;

            if (edit)
            {
                List<string> sMsgs = new List<string>();
                sMsgs.Add(rawText);
                DisplayMessageForm dmf = new DisplayMessageForm(sMsgs);
                //dmf.richTextBox1.Text = rawText;
                dmf.OKbutton.Text = "Cancel";
                dmf.sendButton.Visible = true;
                dmf.radioButton2.Enabled = false;
                if (dmf.ShowDialog() == DialogResult.Yes)
                {
                    rawText = dmf.richTextBox1.Text;
                    dmf.Close();
                }
                else
                {
                    dmf.Close();
                    return;
                }
            }
            else if (rawText.IndexOf("<?xml") != -1)
            {
                XmlDocument xmlEnv = new XmlDocument();
                try
                {
                    xmlEnv.LoadXml(rawText.Substring(rawText.IndexOf("<?xml")));
                }
                catch (XmlException)
                {
                    return;
                }
                if (xmlEnv.GetElementsByTagName("g2s:g2sRequest")[1] != null)
                {
                    rawText = xmlEnv.GetElementsByTagName("g2s:g2sRequest")[1].InnerText;
                }
                else if (xmlEnv.GetElementsByTagName("g2sRequest")[1] != null)
                {
                    rawText = xmlEnv.GetElementsByTagName("g2sRequest")[1].InnerText;
                }
                else if (xmlEnv.GetElementsByTagName("g2s:g2sResponse")[0] != null)
                {
                    rawText = xmlEnv.GetElementsByTagName("g2s:g2sResponse")[0].InnerText;
                }
                else if (xmlEnv.GetElementsByTagName("g2sResponse")[0] != null)
                {
                    rawText = xmlEnv.GetElementsByTagName("g2sResponse")[0].InnerText;
                }
            }
            else
                return;

            if (classCommand.Contains("g2sAck"))
            {
                host[ConnectedEGMsListView.SelectedItems[0].SubItems[1].Text].g2sAckOverride = true;
                host[ConnectedEGMsListView.SelectedItems[0].SubItems[1].Text].serverSend(rawText, classCommand.Replace("g2sAck", "").Replace(".", ""));
                host[ConnectedEGMsListView.SelectedItems[0].SubItems[1].Text].g2sAckOverride = false;
            }
            else
            {
                //try
                //{
                //string cmdIds = getInnerText(rawText, "g2s:commandId=\",\"");
                //string[] cmdId = cmdIds.Split(',');
                //for (int i = 0; i < cmdId.Length; i++)
                //    rawText = rawText.Replace("g2s:commandId=\"" + cmdId[i] + "\"", "g2s:commandId=\"hostCommandId\"");
                string cmdId = rawText.Substring(rawText.IndexOf("g2s:commandId=\"") + 15);
                cmdId = cmdId.Substring(0, cmdId.IndexOf("\""));
       
                string ssnId = rawText.Substring(rawText.IndexOf("g2s:sessionId=\"") + 15);
                ssnId = ssnId.Substring(0, ssnId.IndexOf("\""));
                
                string dateTime = rawText.Substring(rawText.IndexOf("g2s:dateTime=\"") + 14);
                dateTime = dateTime.Substring(0, dateTime.IndexOf("\""));

                rawText = rawText.Replace("g2s:commandId=\"" + cmdId + "\"", "g2s:commandId=\"hostCommandId\"").Replace("g2s:dateTime=\"" + dateTime + "\"", "g2s:dateTime=\"" + DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ssZ") + "\"");
                
                if (rawText.Contains("g2s:sessionType=\"G2S_response\""))
                {
                }
                else
                {
                    rawText = rawText.Replace("g2s:sessionId=\"" + ssnId + "\"", "g2s:sessionId=\"hostSessionId\"");
                }
                //}
                //catch { }
                try
                {
                    string selectedIp = ConnectedEGMsListView.SelectedItems[0].SubItems[1].Text;
                    string selectedEgmId = ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text;
                    host[selectedEgmId].egmId = selectedEgmId;
                    if (padServer.pingSuccess(selectedIp))
                        host[selectedEgmId].sendRaw(rawText, classCommand.Split('.')[0], classCommand.Split('.')[1]);
                    else
                        MessageBox.Show("egm[" + selectedIp + "] could not be reached.");
                }
                catch
                {
                    MessageBox.Show("No Current Connections");
                }

            }
            
        }

        private void reSendToolStripMenuItem_Click(object sender, EventArgs e)
        {
            reSendG2SMessage(false);
        }

        private void editAndReSendToolStripMenuItem_Click(object sender, EventArgs e)
        {
            reSendG2SMessage(true);
        }

        private void notificationsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ProgressiveCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (ProgressiveCheckBox.Checked)
            {
                timer2.Enabled = true;
                // update progressive responses when progressive check box checked
                StreamReader sr = new StreamReader(Path.Combine(Application.StartupPath, "response details.xml"));
                XmlDocument tempDictionary = new XmlDocument();
                tempDictionary.Load(sr);
                sr.Close();
                responses["progressiveHostInfo"] = tempDictionary.GetElementsByTagName("g2s:progressiveHostInfo")[0].ParentNode.OuterXml.Replace("xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"", "");
                responses["setProgressiveValue"] = tempDictionary.GetElementsByTagName("g2s:setProgressiveValue")[0].ParentNode.OuterXml.Replace("xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"", "");
                
                //responses.Add("progressiveHostInfo", tempDictionary.GetElementsByTagName("g2s:progressiveHostInfo")[0].ParentNode.OuterXml.Replace("xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"", ""));
                //responses.Add("setProgressiveValue", tempDictionary.GetElementsByTagName("g2s:setProgressiveValue")[0].ParentNode.OuterXml.Replace("xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"", ""));
            }
            else if (!PlayerContextCheckBox.Checked)
            {
                timer2.Enabled = false;
            }
        }

        private void PlayerContextCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (PlayerContextCheckBox.Checked)
            {
                timer2.Enabled = true;
            }
            else if (!ProgressiveCheckBox.Checked)
            {
                timer2.Enabled = false;
            }
        }

        private void echoCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (sasCommPort != null)
                sasCommPort.echoEnabled = echoCheckBox.Checked;
        }

        private void voucherCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (voucherCheckBox.Checked && !SasAutoCheckBox.Checked)
                SasAutoCheckBox.Checked = true;
            
            // enable/disable voucher responses
            voucherResponses = voucherCheckBox.Checked;
        }

        private void importVariablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadVariablesFromFile();
            /*MessageBox.Show("Could not find: " + Application.StartupPath + "\\VariableBackup.txt", "Restore Variables Error");*/
        }

        /// <summary>
        /// Load variables from a file to the internal sorted list used by TSR
        /// </summary>
        private void LoadVariablesFromFile()
        {
            UserVariables userVariables = new UserVariables();
            try
            {
                // Load variables from TSR.
                userVariables.LoadTSRVariables();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(@"Error loading TSR variables: " + ex.InnerException);
                return;
            }
            dynamicVariables = new SortedList<string, string>();
            // Load values into datagrid
            foreach (XmlVariable variable in userVariables.VariableList)
            {
                dynamicVariables.Add(variable.Name, variable.VariableValue);
                if (variable.Name == "varProgValueSeq")
                    progValueSeq = Int32.Parse(variable.VariableValue);
            }
        }
        /// <summary>
        /// Save variables from the internal list used by TSR to an XML backup file.
        /// </summary>
        private void SaveVariablesToFile()
        {
            UserVariables userVariables = new UserVariables { VariableList = new List<XmlVariable>() };

            foreach (KeyValuePair<string, string> pair in dynamicVariables)
            {
                string name = pair.Key;
                string value = pair.Value;
                // Add all rows to the variable list.
                name = name.Replace("]]>", ""); // Illegal to use in CDATA
                value = value.Replace("]]>", ""); // Illegal to use in CDATA

                XmlVariable var = new XmlVariable(name, value);
                userVariables.VariableList.Add(var);
            }

            userVariables.SaveTSRVariables(userVariables);
        }

        private void MasterForm_Load(object sender, EventArgs e)
        {
            string[] commandLineArgs = Environment.GetCommandLineArgs();
            if (commandLineArgs.Length > 0)
                ProcessCommandLine(commandLineArgs);
            //MessageBox.Show(portNumber.ToString());
            server = new HttpServer(this, portNumber, commandsImplemented);
            try
            {
                AnalyticsSession.CreateSession("Test Script Runner", TSR_Version, DevelopmentTeam.FOUNDATIONSDET);
            }
            catch
            { }
        }

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {
            this.Refresh();
        }

        private void removeEGMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ConnectedEGMsListView.Items.Count > 1 && ConnectedEGMsListView.SelectedItems.Count > 0)
                removeEGM(ConnectedEGMsListView.SelectedItems[0].SubItems[0].Text, ConnectedEGMsListView.SelectedItems[0].SubItems[1].Text);
        }

        private void listView1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop, false) == true)
            {
                e.Effect = DragDropEffects.All;
            }
        }

        private void listView1_DragDrop(object sender, DragEventArgs e)
        {
            //transfer the filenames to a string array
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            
            //Check if you wish to clear or append listview
            if (listView1.Items.Count > 0)
                if (MessageBox.Show("Do you wish to clear the test list?", "Clear Test List?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    listView1.Items.Clear();
                    button6.Enabled = false;
                    saveAsToolStripButton.Enabled = false;
                }

            foreach (string file in files)
            {
                if(file.EndsWith(".xls") || file.EndsWith(".xlsx"))
                {
                    if (suggestedFileName != file)
                        workSheetNumber = 1;
                    
                    suggestedFileName = file;
                    OpenTestScript(file); 
                }
            }

        }

        private void sheetsComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int newSheetNumber = sheetsComboBox.SelectedIndex + 1;
            
            if (newSheetNumber != workSheetNumber)
            {
                try
                {
                    workSheetNumber = newSheetNumber;
                    if (listView1.Items.Count > 1)
                    {
                        listView1.Items.Clear();
                        //Excel.Worksheet sheet = (Excel.Worksheet)myExcelApp.Workbooks.get_Item(temporaryFileName).Sheets.get_Item(workSheetNumber);
                        myWorksheet = (Excel.Worksheet)myWorkbook.Sheets.get_Item(workSheetNumber);
                        myWorkbook.Save();
                        UpdateTestList(myWorksheet);
                    }
                }
                catch (Exception wse)
                {
                    wse.ToString();
                }
            }
        }

        private void insertRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0 && button3.Text == "Start Auto Test")
            {
                string[] emptyRow = { "", "", "", "", "", "", "", "", "", "", "", "" };
                int listViewRowIndex = listView1.SelectedItems[0].Index;
                int excelRowIndex = listViewRowIndex + 2;
                listView1.Items.Insert(listViewRowIndex, new ListViewItem(emptyRow));
                //Excel.Worksheet sheet = (Excel.Worksheet)myExcelApp.Workbooks.get_Item(temporaryFileName).Sheets.get_Item(workSheetNumber);
                //myExcelApp.Visible = true;
                string cellRange = "A" + (excelRowIndex).ToString();
                Excel.Range rng1 = myWorksheet.get_Range(cellRange, cellRange);
                rng1 = rng1.EntireRow;
                rng1.Insert(Excel.XlInsertShiftDirection.xlShiftDown, System.Type.Missing);
                UpdateTestList(myWorksheet);
                GC.Collect();
                GC.WaitForPendingFinalizers();
                //Marshal.FinalReleaseComObject(rng1);
                Marshal.ReleaseComObject(rng1);
            }
        }

        private void deleteRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0 && button3.Text == "Start Auto Test")
            {
                string[] emptyRow = { "", "", "", "", "", "", "", "", "", "", "", "" };
                int excelRowIndex = listView1.SelectedItems[0].Index + 2;
                listView1.Items.Remove(listView1.SelectedItems[0]);
                //listView1.Items.
                //Excel.Worksheet sheet = (Excel.Worksheet)myExcelApp.Workbooks.get_Item(temporaryFileName).Sheets.get_Item(workSheetNumber);
                //myExcelApp.Visible = true;
                string cellRange = "A" + (excelRowIndex).ToString();
                Excel.Range rng1 = myWorksheet.get_Range(cellRange, cellRange);
                rng1 = rng1.EntireRow;
                rng1.Delete(Excel.XlInsertShiftDirection.xlShiftDown);
                UpdateTestList(myWorksheet);
                GC.Collect();
                GC.WaitForPendingFinalizers();
                //Marshal.FinalReleaseComObject(rng1);
                Marshal.ReleaseComObject(rng1);
            }
        }

        private void listView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F)
            {
                if (listView1.Items.Count > 1)
                {
                    if (findLocationX == 3 && findLocationY == 3)
                    {
                        findLocationX = this.Location.X + 30;
                        findLocationY = this.Location.Y + 30;
                    }

                    findListViewItem(listView1);
                }
            }
            
        }

        private void sendPeriodicMessage(string commandName)
        {
            try
            {
                if (periodicRequest.ContainsKey(commandName) && ConnectedEGMsListView.SelectedItems.Count > 0 && ConnectedEGMsListView.SelectedItems[0].SubItems[3].Text != "offLine")
                {
                    string sid = "";
                    List<string> Cls = new List<string>(), Cmd = new List<string>(), Command = new List<string>();
                    Cmd.Add(commandName);
                    Command.Add(periodicRequest[commandName].Replace(" xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"", ""));
                    Cls.Add(Command[0].Substring(Command[0].IndexOf(":") + 1, Command[0].IndexOf(">") - Command[0].IndexOf(":") - 1).Split(' ')[0]);
                    if (ContainsCaseInsensitive(Command[0], "g2s:multicastId"))
                    {
                        string multicastId = getInnerText(Command[0], "g2s:multicastId=\",\"");
                        Command[0] = Command[0].Replace(" g2s:multicastId=\"" + multicastId + "\"", "");
                        host[ConnectedEGMsListView.SelectedItems[0].SubItems[1].Text].sendMcast(Cls, Cmd, Command, sid, multicastId, false);
                    }
                    else
                        host[ConnectedEGMsListView.SelectedItems[0].SubItems[1].Text].sendCmd(Cls, Cmd, Command, sid);
                }
            }
            catch (WebException)
            {
                ConnectedEGMsListView.SelectedItems[0].SubItems[3].Text = "offLine";
            }
            catch
            {

            }
        }

        private void G2SMessagesListView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F)
            {
                if (G2SMessagesListView.Items.Count > 1)
                {
                    if (findLocationX == 3 && findLocationY == 3)
                    {
                        findLocationX = this.Location.X + 30;
                        findLocationY = this.Location.Y + 30;
                    }

                    findListViewItem(G2SMessagesListView);
                }
            }
            else if ((e.Control || e.Shift) && button3.Text == "Start Auto Test")
            {
                G2SMessagesListView.MultiSelect = true;
            }
        }

        private void stopTestHereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                listView1.SelectedItems[0].SubItems[0].Text = "STOP HERE";
            }
        }

        private void importG2SLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.openFileDialog1.Title = "Open G2S Log File";
            this.openFileDialog1.Filter = "All Files (*.*)|*.*";
            //this.openFileDialog1.Multiselect = true;
            string logFileName = "";

            if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                logFileName = this.openFileDialog1.FileName;
                string line;
                int counter = 0;
                string g2sNsUri = "http://www.gamingstandards.com/wsdl/g2s/v1.0";
                string g2sNsUri1 = "http://www.gamingstandards.com/g2s/schemas/v1.0.3";
                StreamReader file = new StreamReader(logFileName);
                Regex regexSoap = new Regex("<([^>]*):Envelope.*>.*</\\1:Envelope>");
                MatchCollection SoapMatches;
                progressBar1.Value = 0;
                while ((line = file.ReadLine()) != null)
                {
                    while (!regexSoap.IsMatch(line))
                    {
                        string newLine = file.ReadLine();
                        if (newLine != null)
                            line += newLine;
                        else
                            return;
                    }
                    SoapMatches = regexSoap.Matches(line);
                    foreach (Match soapLine in SoapMatches)
                    {
                        XmlDocument xmlEnv = new XmlDocument();
                        XmlDocument xmlMsg = new XmlDocument();
                        string msg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + soapLine.Value;
                        xmlEnv.LoadXml(soapLine.Value);
                        if (xmlEnv.GetElementsByTagName("g2sRequest", g2sNsUri).Count > 0)
                        {

                            xmlMsg.LoadXml(xmlEnv.GetElementsByTagName("g2sRequest", g2sNsUri)[1].InnerText);
                            string g2sNS = getG2SPrefix(xmlMsg);
                            if (xmlMsg.GetElementsByTagName("g2sMulticast", g2sNsUri1)[0] != null)
                            {
                                string mcId = xmlMsg.GetElementsByTagName("g2sMulticast", g2sNsUri1)[0].Attributes[g2sNS + ":multicastId"] != null ? xmlMsg.GetElementsByTagName(g2sNS + ":g2sMulticast")[0].Attributes[g2sNS + ":multicastId"].Value : "";
                                string mcClass = xmlMsg.GetElementsByTagName("g2sMulticast", g2sNsUri1)[0].ChildNodes[0].LocalName;
                                string mcCommand = xmlMsg.GetElementsByTagName("g2sMulticast", g2sNsUri1)[0].ChildNodes[0].HasChildNodes ? xmlMsg.GetElementsByTagName(g2sNS + ":g2sMulticast")[0].ChildNodes[0].ChildNodes[0].LocalName : "";
                                string mcCid = xmlMsg.GetElementsByTagName("g2sMulticast", g2sNsUri1)[0].ChildNodes[0].Attributes[g2sNS + ":commandId"] != null ? xmlMsg.GetElementsByTagName(g2sNS + ":g2sMulticast")[0].ChildNodes[0].Attributes[g2sNS + ":commandId"].Value : "";
                                string mcDateTime = xmlMsg.GetElementsByTagName("g2sMulticast", g2sNsUri1)[0].ChildNodes[0].Attributes[g2sNS + ":dateTime"].Value;
                                addToG2SMessagesListView(mcId, mcClass + "." + mcCommand, mcCid, "", "Sent", mcDateTime, msg);
                            }
                            else
                            {
                                string egmId = xmlMsg.GetElementsByTagName("g2sBody", g2sNsUri1)[0].Attributes[g2sNS + ":egmId"] != null ? xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].Attributes[g2sNS + ":egmId"].Value : "";
                                string msgClass = xmlMsg.GetElementsByTagName("g2sBody", g2sNsUri1)[0].ChildNodes[0].LocalName;
                                string msgCommand = xmlMsg.GetElementsByTagName("g2sBody", g2sNsUri1)[0].ChildNodes[0].HasChildNodes ? xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].ChildNodes[0].ChildNodes[0].LocalName : "";
                                if (msgCommand == "")
                                    msgCommand = xmlMsg.GetElementsByTagName("g2sBody", g2sNsUri1)[0].ChildNodes[0].Attributes["g2s:errorCode"].Value.Replace("g2s:", "");
                                string msgCommandId = xmlMsg.GetElementsByTagName("g2sBody", g2sNsUri1)[0].ChildNodes[0].Attributes[g2sNS + ":commandId"] != null ? xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].ChildNodes[0].Attributes[g2sNS + ":commandId"].Value : "";
                                string msgSessionId = xmlMsg.GetElementsByTagName("g2sBody", g2sNsUri1)[0].ChildNodes[0].Attributes[g2sNS + ":sessionId"] != null ? xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].ChildNodes[0].Attributes[g2sNS + ":sessionId"].Value : "";
                                string msgDateTime = xmlMsg.GetElementsByTagName("g2sBody", g2sNsUri1)[0].ChildNodes[0].Attributes[g2sNS + ":dateTime"].Value;

                                addToG2SMessagesListView(egmId, msgClass + "." + msgCommand, msgCommandId, msgSessionId, "", msgDateTime, msg);
                                if (msgCommand == "eventReport")
                                {
                                    string eventCode = xmlMsg.GetElementsByTagName("eventReport", g2sNsUri1)[0].Attributes[g2sNS + ":eventCode"] != null ? xmlMsg.GetElementsByTagName("eventReport", g2sNsUri1)[0].Attributes[g2sNS + ":eventCode"].Value : "";
                                    string eventText = xmlMsg.GetElementsByTagName("eventReport", g2sNsUri1)[0].Attributes[g2sNS + ":eventText"] != null ? xmlMsg.GetElementsByTagName("eventReport", g2sNsUri1)[0].Attributes[g2sNS + ":eventText"].Value : "";
                                    addToEventsAndErrorsListView(egmId, eventCode, eventText, msgDateTime, msg);
                                }
                            }
                        }
                        else if (xmlEnv.GetElementsByTagName("g2sResponse", g2sNsUri).Count > 0)
                        {
                            // remove the envelope
                            xmlMsg.LoadXml(xmlEnv.GetElementsByTagName("g2sResponse", g2sNsUri)[0].InnerText);
                            string g2sNS = getG2SPrefix(xmlMsg);
                            foreach (XmlNode xNode in xmlMsg.GetElementsByTagName("g2sMessage", g2sNsUri1)[0].ChildNodes)
                            {
                                switch (xNode.LocalName)
                                {
                                    case "g2sAck":
                                        addToG2SMessagesListView(xNode.Attributes[g2sNS + ":egmId"].Value,
                                            (xNode.Attributes[g2sNS + ":errorCode"] == null) ? "g2sAck" : "g2sAck." + xNode.Attributes[g2sNS + ":errorCode"].Value,
                                            "", "", "", xNode.Attributes[g2sNS + ":dateTimeSent"].Value, msg);
                                        if (xNode.Attributes[g2sNS + ":errorCode"] != null)
                                        {
                                            addToEventsAndErrorsListView(xNode.Attributes[g2sNS + ":egmId"].Value,
                                                xNode.Attributes[g2sNS + ":errorCode"].Value,
                                                (xNode.Attributes[g2sNS + ":errorText"] == null) ? "" : xNode.Attributes[g2sNS + ":errorText"].Value,
                                                xNode.Attributes[g2sNS + ":dateTimeSent"].Value, msg);
                                        }
                                        break;
                                    default:    // should not receive any data other than g2sAcks
                                        addToEventsAndErrorsListView("", xNode.Name, "", DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ssZ"), msg);
                                        break;
                                }
                            }
                        }
                        else
                        {
                            addToG2SMessagesListView("unknown", "unknown", "unknown", "unknown", "unknown", counter.ToString(), msg);
                        }
                        counter++;
                        //update progress bar
                        long percent = (file.BaseStream.Position * 100) / file.BaseStream.Length;
                        progressBar1.Value = (Int32) percent;
                    }
                }
                file.Close();
            }
        }
        /// <summary>
        /// Get the namespace prefix
        /// </summary>
        /// <param name="doc"></param>
        private string getG2SPrefix(XmlDocument doc)
        {
            foreach (XmlAttribute attr in doc.DocumentElement.Attributes)
            {
                if (attr.Value.Contains("www.gamingstandards.com"))
                {
                    return attr.LocalName;      
                }
            }
            return "g2s";
        }

        private void padEtherCheckBox_CheckedChanged(object sender, EventArgs e)
        {
             padConnectButton.Enabled = !padEtherCheckBox.Checked;
        }

        private void eventLoggerCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            string path = Application.StartupPath + "/eventServer.xml";
            if (eventLoggerCheckBox.Checked)
            {
                
                if (File.Exists(path))
                    File.Delete(path);
                using (StreamWriter sw = File.AppendText(path))
                {
                    sw.WriteLine("<allevents>");
                }
            }
            else if (File.Exists(path))
            {
                using (StreamWriter sw = File.AppendText(path))
                {
                    sw.WriteLine("</allevents>");
                }
            }
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {

        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {

        }


    }
}