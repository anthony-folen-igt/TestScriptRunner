using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Xml;
using System.Xml.Schema;
using System.IO;
using System.Windows.Forms;

namespace WindowsApplication1
{
    public class Host : IDisposable {
        private MasterForm mainForm;                // stores the reference to the main form
        private HttpListenerResponse serverResponse;        // server response
        private HttpWebRequest clientRequest;               // client request
        //private TcpClient server;                           // host server port
        //private TcpClient client;                           // host client port
        //private NetworkStream sStream;                      // network stream for the server
        //private NetworkStream cStream;                      // network stream for the client
        //private byte[] sRecBuf, cRecBuf;                    // receiving buffers for the server and client
        private string egmIP, egmID;
        private XmlDocument optionList;
        public XmlDocument OptionList {
            get {
                return optionList;
            }
        }

        //private static bool validG2SMessage;                // indicate whether the message passed the validation test against XSDs schemas
        private string deviceId;
        public string egmId, hostId;//, egmLocation;          // EGM ID, HOST ID, and the http location of the EGM
        public Dictionary<string, string> egmLocation = new Dictionary<string, string>();
        private string g2sNsUri = "http://www.gamingstandards.com/wsdl/g2s/v1.0";
        private string g2sNS = "g2s";
        private string dateTimeFormat = "yyyy-MM-dd'T'HH:mm:ssZ";
        private string communicationsState;                 // closing, closed, opening, sync, onLine, overflow
        public int egmCommandId;//, hostCommandId;            // current command Id of the EGM and HOST
        public Dictionary<string, int> hostCommandId = new Dictionary<string, int>();
        public int egmSessionId, hostSessionId;            // current session Id of the EGM and HOST
        public bool sendG2SAcks = true;
        public bool g2sAckOverride = false;
        public int g2sAckDelay = 0;
        private int udpMessageId = 0;
        private int modifiedG2SAck;                         // indicates how many modified g2sAcks to send to the EGM
        private string eCode, eText;                        // the errorCode and errorText to send to the EGM in the g2sAck
        private LicensePayload payload = new LicensePayload(); // Licensing payload instance

        private Dictionary<string, string[]> classIds;
        public Dictionary<string, string[]> ClassIds {
            get {
                return classIds;
            }
        }
        private Dictionary<string, string[]> commandsImplemented;
        private Dictionary<string, string> selectedClassId;
        public Dictionary<string, string> SelectedClassId {
            get {
                return selectedClassId;
            }
        }

        private bool descriptorListReceived;

       
        public Host(MasterForm formRef, string egmIp, Dictionary<string, string[]> commandsImplemented) {
            mainForm = formRef;
            this.commandsImplemented = commandsImplemented;
            egmIP = egmIp;
            egmID = "";
            egmId = "";
            hostId = "";
            communicationsState = "closed";
            //hostCommandId = 0;
            hostSessionId = 0;

            descriptorListReceived = false;

            modifiedG2SAck = 0;
            classIds = new Dictionary<string, string[]>();
            selectedClassId = new Dictionary<string, string>();
          
        }

        public void Dispose() {

            if (mainForm != null) 
            {
                mainForm.removeEGM(egmID, egmIP);
                mainForm = null;
            }

            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Gets the commands from the client port of the EGM and passes them to the serverMessageLevel.
        /// </summary>
        /// @Nic Herndon
        /// <param name="ar"></param>
        public void serverReceive(string soapMsg, HttpListenerResponse response) 
        {
            this.serverResponse = response;
            XmlDocument xmlEnv = new XmlDocument();
            XmlDocument xmlMsg = new XmlDocument();
            
            try
            {
                xmlEnv.LoadXml(soapMsg);

                // remove the envelope and load the message
                if (xmlEnv.GetElementsByTagName("g2sRequest", g2sNsUri).Count > 1)
                    xmlMsg.LoadXml(xmlEnv.GetElementsByTagName("g2sRequest", g2sNsUri)[1].InnerText);
                else // after each comms cylcle the egm sends an envelope with only <g2s:g2sTransportReqVersion>1.0</g2s:g2sTransportReqVersion> in the body
                {

                    string msg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                        "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:SOAP-ENC=\"http://schemas.xmlsoap.org/soap/encoding/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:g2s=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\">" +
                        "<SOAP-ENV:Body>" +
                        "<g2s:g2sTransportResp><g2s:option>NO_GZIP</g2s:option></g2s:g2sTransportResp>".Replace("<", "&lt;").Replace(">", "&gt;") +
                        "</SOAP-ENV:Body>" +
                        "</SOAP-ENV:Envelope>";
                    try
                    {
                        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(msg);
                        serverResponse.ContentType = "text/xml; charset=utf-8";
                        serverResponse.ContentLength64 = buffer.Length;
                        serverResponse.OutputStream.Write(buffer, 0, buffer.Length);
                    }
                    catch (IOException) { Dispose(); }
                    catch (NullReferenceException) { Dispose(); }
                    catch (InvalidOperationException) { Dispose(); }
                    // HANDLE TRANSPORT
                    return;
                }

                getG2SPrefix(xmlMsg);

                #region no current EGM
                if (egmId == "")
                {
                    // first message received from the egm
                    egmId = xmlEnv.GetElementsByTagName("g2sEgmId", g2sNsUri)[0].InnerText;
                    egmID = egmId;
                    hostId = xmlEnv.GetElementsByTagName("g2sHostId", g2sNsUri)[0].InnerText;
                    if(!hostCommandId.ContainsKey(egmId))
                        hostCommandId.Add(egmId, 0);
                    foreach (string key in commandsImplemented.Keys)
                    {
                        classIds.Add(key, new string[] { hostId });
                        selectedClassId.Add(key, hostId);
                    }

                    mainForm.addEGM(egmId, egmIP, hostId, "init", this);
                }
                //else if
                #endregion

                string msgClass = xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].ChildNodes[0].LocalName;
                string msgCommand = xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].ChildNodes[0].HasChildNodes ? xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].ChildNodes[0].ChildNodes[0].LocalName : "";
                string msgCommandId = xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].ChildNodes[0].Attributes[g2sNS + ":commandId"] != null ? xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].ChildNodes[0].Attributes[g2sNS + ":commandId"].Value : "";
                string msgSessionId = xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].ChildNodes[0].Attributes[g2sNS + ":sessionId"] != null ? xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].ChildNodes[0].Attributes[g2sNS + ":sessionId"].Value : "";
                string msgDateTime = xmlMsg.GetElementsByTagName(g2sNS + ":g2sBody")[0].ChildNodes[0].Attributes[g2sNS + ":dateTime"].Value;

                #region validate hostId and egmId
                if (hostId != xmlEnv.GetElementsByTagName("g2sHostId", g2sNsUri)[0].InnerText)
                {
                    if (xmlMsg.GetElementsByTagName("commsOnLine", "http://www.gamingstandards.com/g2s/schemas/v1.0.3").Count == 0)
                    {
                        mainForm.addToG2SMessagesListView(egmId, msgClass + "." + msgCommand, msgCommandId, msgSessionId, "Received", msgDateTime, soapMsg);
                        
                        serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:errorCode=\"G2S_MSX001\" g2s:errorText=\"Incorrect hostId Specified\" /></g2s:g2sMessage>", "G2S_MSX001");
                        return;
                    }
                    else
                    {
                        // set hostId = communications.commsonline.deviceId
                        hostId = xmlMsg.GetElementsByTagName(g2sNS + ":communications")[0].Attributes[g2sNS + ":deviceId"].Value;
                        
                        // update host is in mainform
                        if (mainForm.ConnectedEGMsListView.SelectedItems.Count > 0)
                            mainForm.ConnectedEGMsListView.SelectedItems[0].SubItems[2].Text = hostId;
                        
                        // update classid's
                        classIds = new Dictionary<string, string[]>();
                        foreach (string className in commandsImplemented.Keys)
                        {
                            if (!classIds.ContainsKey(className))
                                classIds.Add(className, new string[] { hostId });
                            selectedClassId[className] = classIds[className][0];
                        }

                    }   
                    
                }

                if (egmId != xmlEnv.GetElementsByTagName("g2sEgmId", g2sNsUri)[0].InnerText)
                {
                    bool egmFound = false;
                    egmId = xmlEnv.GetElementsByTagName("g2sEgmId", g2sNsUri)[0].InnerText;
                    egmID = egmId;
                    for (int i = 0; i < mainForm.ConnectedEGMsListView.Items.Count; i++)
                    {
                        if (egmId == mainForm.ConnectedEGMsListView.Items[i].SubItems[0].Text)
                            egmFound = true;
                    }
                    if (!egmFound)
                    {
                        mainForm.addEGM(egmId, egmIP, hostId, "init", this);
                        if (!hostCommandId.ContainsKey(egmId))
                            hostCommandId.Add(egmId, 0);
                        

                    }

                    /*if (!ebpAdded)
                    {
                        mainForm.addToG2SMessagesListView(egmId, msgClass + "." + msgCommand, msgCommandId, msgSessionId, "Received", msgDateTime, soapMsg);
                        serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:errorCode=\"G2S_MSX002\" g2s:errorText=\"Incorrect egmId Specified\" /></g2s:g2sMessage>", "G2S_MSX002");
                        return;
                    }*/
                }
                #endregion
                #region communicationsState=closed
                if (communicationsState == "closed" && xmlMsg.GetElementsByTagName("commsOnLine", "http://www.gamingstandards.com/g2s/schemas/v1.0.3").Count != 1)
                {
                    if (msgCommand != "")
                        mainForm.addToG2SMessagesListView(egmId, msgClass + "." + msgCommand, msgCommandId, msgSessionId, "Received", msgDateTime, soapMsg);

                    else
                        mainForm.addToG2SMessagesListView(egmId, msgClass + "." +
                            xmlMsg.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes[0].Attributes["g2s:errorCode"].Value.Replace("g2s:", ""),
                            msgCommandId, msgSessionId, "Received", msgDateTime, soapMsg);
   
                    serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:errorCode=\"G2S_MSX003\" g2s:errorText=\"Communications Not Online\" /></g2s:g2sMessage>", "G2S_MSX003");
                    return;
                }
                #endregion
                #region validate commandId order
                if (communicationsState != "closed" && mainForm.validCommandIdCheckBox.Checked && (++egmCommandId).ToString() != msgCommandId)
                {
                    if (msgCommand != "")
                    {
                        mainForm.addToG2SMessagesListView(egmId, msgClass + "." + msgCommand, msgCommandId, msgSessionId, "Received", msgDateTime, soapMsg);

                    }
                    else
                    {   //error response
                        mainForm.addToG2SMessagesListView(egmId, msgClass + "." +
                            xmlMsg.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes[0].Attributes["g2s:errorCode"].Value.Replace("g2s:", ""),
                            msgCommandId, msgSessionId, "Received", msgDateTime, soapMsg);

                        mainForm.addToEventsAndErrorsListView(egmId,
                            xmlMsg.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes[0].Attributes["g2s:errorCode"].Value,
                            (xmlMsg.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes[0].Attributes["g2s:errorText"] == null) ? "<not found>" : xmlMsg.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes[0].Attributes["g2s:errorText"].Value,
                            msgDateTime, soapMsg);
                    }

                    if (modifiedG2SAck-- > 0)
                        serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:errorCode=\"" + eCode + "\" g2s:errorText=\"" + eText + "\" /></g2s:g2sMessage>", eCode);
                    else if (msgClass == "communications")
                    {
                        if (msgCommand == "commsOnLine")
                        {
                            serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" /></g2s:g2sMessage>", "");
                            ApplicationLevel(xmlMsg, soapMsg);
                        }
                    }
                    else if (egmCommandId > System.Convert.ToInt32(msgCommandId))
                        serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:errorCode=\"G2S_MSX007\" g2s:errorText=\"Commands Not In commandId Order\" /></g2s:g2sMessage>", "G2S_MSX007");
                    else
                    {
                        egmCommandId = System.Convert.ToInt32(msgCommandId);
                        serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:errorCode=\"G2S_MSX007\" g2s:errorText=\"Commands Not In commandId Order : Incremented by more than 1.\" /></g2s:g2sMessage>", "G2S_MSX007");
                    }

                    return;
                }
                #endregion

                #region message valid at the message level
                if (msgCommand != "")
                { // command response
                    mainForm.addToG2SMessagesListView(egmId, msgClass + "." + msgCommand, msgCommandId, msgSessionId, "Received", msgDateTime, soapMsg);

                    if (modifiedG2SAck-- > 0)
                        serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:errorCode=\"" + eCode + "\" g2s:errorText=\"" + eText + "\" /></g2s:g2sMessage>", eCode);
                    else
                        serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" /></g2s:g2sMessage>", "");
                    
                    //message is valid
                    ApplicationLevel(xmlMsg, soapMsg);
                }
                else
                {         // error response
                    mainForm.addToG2SMessagesListView(egmId, msgClass + "." +
                            xmlMsg.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes[0].Attributes["g2s:errorCode"].Value.Replace("g2s:", ""),
                            msgCommandId, msgSessionId, "Received", msgDateTime, soapMsg);

                    mainForm.addToEventsAndErrorsListView(egmId,
                        xmlMsg.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes[0].Attributes["g2s:errorCode"].Value,
                        (xmlMsg.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes[0].Attributes["g2s:errorText"] == null) ? "<not found>" : xmlMsg.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes[0].Attributes["g2s:errorText"].Value,
                        msgDateTime, soapMsg);
                    serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" /></g2s:g2sMessage>", "");
                }
                return;
                #endregion
            }
            /* commenting out per radblue zip messages
            catch (XmlException)
            {
                mainForm.addToG2SMessagesListView(egmId, "unknown.unknown", (++egmCommandId).ToString(), (++egmSessionId).ToString(), "Received", DateTime.UtcNow.ToString(dateTimeFormat), soapMsg);
                serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:errorCode=\"G2S_MSX004\" g2s:errorText=\"Incomplete/Malformed XML\" /></g2s:g2sMessage>", "G2S_MSX004");
            }*/
  
            catch (Exception ex)
            {
                if (mainForm.g2sExceptionCheckBox.Checked)
                {
                    mainForm.setPadText(ex.ToString());
                    mainForm.setPadText(soapMsg);
                }
                serverSend("<?xml version=\"1.0\" encoding=\"UTF-8\"?><g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\"><g2s:g2sAck g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:errorCode=\"G2S_MSX003\" g2s:errorText=\"" + ex.Message + "\" /></g2s:g2sMessage>", "G2S_MSX003");
                //communicationsState = "closed";
            }

        }

        /// <summary>
        /// Gets the g2sAcks from the server port of the EGM and passes them to the clientMessageLevel.
        /// </summary>
        /// @Nic Herndon
        /// <param name="ar"></param>
        private void clientReceive(IAsyncResult ar) {
            HttpWebRequest clientRequest = (HttpWebRequest)ar.AsyncState;

            try
            {
                HttpWebResponse clientResponse = (HttpWebResponse)clientRequest.EndGetResponse(ar);
                StreamReader sr = new StreamReader(clientResponse.GetResponseStream());
                clientMessageLevel(sr.ReadToEnd());
                sr.Close();
            }
            catch (WebException)
            {
                return;
            }

        }

        /// <summary>
        /// Displays the g2sAcks received from the server port of the EGM.
        /// </summary>
        /// <param name="msg">'Raw' data received from the server port of the EGM.</param>
        private void clientMessageLevel(string msg) {
            XmlDocument xmlEnv = new XmlDocument();
            XmlDocument xmlMsg = new XmlDocument();

            xmlEnv.LoadXml(msg);
            if (xmlEnv.GetElementsByTagName("g2sResponse", "http://www.gamingstandards.com/wsdl/g2s/v1.0").Count > 0)
            {
                // remove the envelope
                xmlMsg.LoadXml(xmlEnv.GetElementsByTagName("g2sResponse", "http://www.gamingstandards.com/wsdl/g2s/v1.0")[0].InnerText);
                foreach (XmlNode xNode in xmlMsg.GetElementsByTagName("g2sMessage", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes)
                {
                    switch (xNode.LocalName)
                    {
                        case "g2sAck":
                            mainForm.addToG2SMessagesListView(xNode.Attributes["g2s:egmId"].Value,
                                (xNode.Attributes["g2s:errorCode"] == null) ? "g2sAck" : "g2sAck." + xNode.Attributes["g2s:errorCode"].Value,
                                "", "", "Received", xNode.Attributes["g2s:dateTimeSent"].Value, msg);
                            if (xNode.Attributes["g2s:errorCode"] != null)
                            {
                                mainForm.addToEventsAndErrorsListView(xNode.Attributes["g2s:egmId"].Value,
                                    xNode.Attributes["g2s:errorCode"].Value,
                                    (xNode.Attributes["g2s:errorText"] == null) ? "" : xNode.Attributes["g2s:errorText"].Value,
                                    xNode.Attributes["g2s:dateTimeSent"].Value, msg);
                            }
                            break;
                        default:    // should not receive any data other than g2sAcks
                            mainForm.addToEventsAndErrorsListView(egmId, xNode.Name, "", DateTime.UtcNow.ToString(dateTimeFormat), msg);
                            break;
                    }
                }
            }

        }

        /// <summary>
        /// Sets validG2SMessage to false when the G2S message received doesn't conform with the XSD schemas.
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event data</param>
        //static void XmlValidationWarningsAndErrors(object sender, ValidationEventArgs e) {
        //    switch (e.Severity) {
        //        case XmlSeverityType.Error:
        //        case XmlSeverityType.Warning:
        //            //validG2SMessage = false;
        //            break;
        //    }
        //}

        /// <summary>
        /// 'Handles' at the application level the commands received from the client port of the EGM.
        /// </summary>
        /// <param name="xmlMsg">The G2S message received.</param>
        private void ApplicationLevel(XmlDocument xmlMsg, string msg) {
            //get all class nodes
            XmlNodeList classNodes = xmlMsg.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes;
            for (int i = 0; i < classNodes.Count; i++)
            {    
                XmlDocument xDoc = new XmlDocument();
                XmlNode xNode = xDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
                xDoc.AppendChild(xNode);
                xNode = xDoc.CreateElement("g2s", "g2sMessage", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
                xDoc.AppendChild(xNode);
                XmlDocument xDocCustom;

                string cls = classNodes[i].LocalName;
                string nsUri = classNodes[i].NamespaceURI;
                string prefix = classNodes[i].Prefix;
                string cmd = classNodes[i].ChildNodes[0].LocalName;
                //bool sendSetKeepAlive = true;
                egmSessionId = classNodes[i].Attributes["g2s:sessionId"] != null ? System.Convert.ToInt32(classNodes[i].Attributes["g2s:sessionId"].Value) : 0;
                string cmdId = classNodes[i].Attributes["g2s:commandId"].Value;
                deviceId = classNodes[i].Attributes["g2s:deviceId"].Value;
                string cmdDateTime = classNodes[i].Attributes["g2s:dateTime"].Value;

                if (i > 0)
                    mainForm.addToG2SMessagesListView(egmId, cls + "." + cmd, cmdId, egmSessionId.ToString(), "Received", cmdDateTime, msg);

                // hard coded responses
                switch (cls) {
                    case "bonus":
                        #region bonus responses
                        switch (cmd) {
                            case "commitBonus":
                                #region commitBonusAck
                                if (mainForm.bonusResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request")) {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddG2SElement("bonus", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    //Helper.AddG2SAttribute("deviceId", selectedClassId["bonus"], xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddG2SElement("commitBonusAck", xNode);
                                    Helper.AddG2SAttribute("transactionId", xmlMsg.GetElementsByTagName("g2s:commitBonus")[0].Attributes["g2s:transactionId"].Value, xNode);
                                    Helper.AddG2SAttribute("bonusId", xmlMsg.GetElementsByTagName("g2s:commitBonus")[0].Attributes["g2s:bonusId"].Value, xNode);
                                    clientSendRequest("bonus", "commitBonusAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                        }
                        break;
                        #endregion
                    case "commConfig":
                        #region commConfig responses
                        switch (cmd) {
                            case "commHostList":
                                #region commHostListAck
                                if (mainForm.commConfigResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request")) {
                                    clientSendRequest("commConfig", "commHostListAck", (hostCommandId[egmId] + 1).ToString(), egmSessionId.ToString(), commandAck("commConfig", "commHostListAck"));
                                }
                                break;
                                #endregion
                            case "commChangeStatus":
                                #region commChangeStatusAck
                                if (mainForm.commConfigResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddG2SElement("commConfig", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddG2SElement("commChangeStatusAck", xNode);
                                    Helper.AddG2SAttribute("configurationId", xmlMsg.GetElementsByTagName("g2s:commChangeStatus")[0].Attributes["g2s:configurationId"].Value, xNode);
                                    Helper.AddG2SAttribute("transactionId", xmlMsg.GetElementsByTagName("g2s:commChangeStatus")[0].Attributes["g2s:transactionId"].Value, xNode);
                                    clientSendRequest("commConfig", "commChangeStatusAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml); 
                                }
                                break;
                                #endregion
                            case "commConfigModeStatus":
                            case "commConfigProfile":
                            case "commChangeLogStatus":
                            case "commChangeLogList":
                                break;
                        }
                        break;
                    #endregion

                    case "eventHandler":
                        #region eventHandler responses
                        string eventDesc = "";
                            XmlNode cmdNode = classNodes[i].ChildNodes[0];
                            if (cmd == "eventReport")
                            {
                                if (cmdNode.Attributes["g2s:eventText"] == null || cmdNode.Attributes["g2s:eventText"].Value == "")
                                    eventDesc = eventText(cmdNode.Attributes["g2s:eventCode"].Value);
                                else
                                    eventDesc = cmdNode.Attributes["g2s:eventText"].Value;
                                mainForm.addToEventsAndErrorsListView(egmId, cmdNode.Attributes["g2s:eventCode"].Value, eventDesc, cmdNode.Attributes["g2s:eventDateTime"].Value, msg);

                                if (mainForm.eventHandlerResponses && (classNodes[i].Attributes["g2s:sessionType"] == null || classNodes[i].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddG2SElement("eventHandler", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddG2SElement("eventAck", xNode);
                                    Helper.AddG2SAttribute("eventId", cmdNode.Attributes["g2s:eventId"].Value, xNode);
                                    clientSendRequest("eventHandler", "eventAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                            }
                        #endregion
                        break;

                    case "meters":
                        #region meters responses
                        switch (cmd) {
                            case "meterInfo":
                                #region meterInfoAck
                                if (mainForm.metersResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                    clientSendRequest("meters", "meterInfoAck", (hostCommandId[egmId] + 1).ToString(), egmSessionId.ToString(), commandAck("meters", "meterInfoAck"));
                                break;
                                #endregion
                            case "meterSubList":
                                break;
                        }
                        break;
                        #endregion
              
                    case "playerContext":
                        #region playerContext responses
                        switch (cmd)
                        {
                            case "cancelPlayerContextUpdate":
                                #region cancelPlayerContextUpdateAck
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "cancelPlayerContextUpdateAck", xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "transactionId", xmlMsg.GetElementsByTagName(prefix + ":cancelPlayerContextUpdate")[0].Attributes[prefix + ":transactionId"].Value, xNode);
                                    clientSendRequest("playerContext", "cancelPlayerContextUpdateAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break; 
	                            #endregion
                            case "checkoutPlayerContext":
                                #region playerContextData
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContextData", xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "playerId", xmlMsg.GetElementsByTagName(prefix + ":checkoutPlayerContext")[0].Attributes[prefix + ":playerId"].Value, xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "applicationId", xmlMsg.GetElementsByTagName(prefix + ":checkoutPlayerContext")[0].Attributes[prefix + ":applicationId"].Value, xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "lockEgmId", egmId, xNode);//optional:lockEgmId
                                    Helper.AddGenericAttribute(prefix, nsUri, "updateCount", "1", xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "lastUpdateEgmId", egmId, xNode);//optional:lastUpdateEgmId
                                    Helper.AddGenericAttribute(prefix, nsUri, "expired", "false", xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "monetaryValue", "0", xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContextData", xNode);
                                    clientSendRequest("playerContext", "playerContextData", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "createPlayerId":
                                #region createPlayerIdStatus
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "createPlayerIdStatus", xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "transactionId", xmlMsg.GetElementsByTagName(prefix + ":createPlayerId")[0].Attributes[prefix + ":transactionId"].Value, xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "applicationId", xmlMsg.GetElementsByTagName(prefix + ":createPlayerId")[0].Attributes[prefix + ":applicationId"].Value, xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "playerId", "69", xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "playerIdCreationStatus", "IGT_created", xNode);
                                    //option textMessage
                                    clientSendRequest("playerContext", "createPlayerIdStatus", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                    //playerIdUpdate for scavengerhunt
                                    if (mainForm.PlayerContextCheckBox.Checked)
                                    {
                                        xDoc.ChildNodes[1].RemoveAll();
                                        xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                        Helper.AddG2SAttribute("hostId", hostId, xNode);
                                        Helper.AddG2SAttribute("egmId", egmId, xNode);
                                        Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                        xNode = Helper.AddGenericElement(prefix, nsUri, "playerContext", xNode);
                                        Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                        Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                        Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                        Helper.AddG2SAttribute("sessionId", (++hostSessionId).ToString(), xNode);
                                        Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                        Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                        Helper.AddG2SAttribute("sessionType", "G2S_request", xNode);
                                        xNode = Helper.AddGenericElement(prefix, nsUri, "playerIdUpdate", xNode);
                                        Helper.AddGenericAttribute(prefix, nsUri, "playerId", "69", xNode);
                                        Helper.AddGenericAttribute(prefix, nsUri, "playerIdStatus", "IGT_valid", xNode);
                                        //option textMessage
                                        clientSendRequest("playerContext", "playerIdUpdate", hostCommandId[egmId].ToString(), hostSessionId.ToString(), xDoc.InnerXml);
                                    }
                                }
                                break;
                                #endregion
                            case "forceUnlock":
                                #region forceUnlockAck
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "forceUnlockAck", xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "transactionId", xmlMsg.GetElementsByTagName(prefix + ":forceUnlock")[0].Attributes[prefix + ":transactionId"].Value, xNode);
                                    clientSendRequest("playerContext", "forceUnlockAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "forceUnlockAll":
                                #region forceUnlockAllAck
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "forceUnlockAllAck", xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "transactionId", xmlMsg.GetElementsByTagName(prefix + ":forceUnlockAll")[0].Attributes[prefix + ":transactionId"].Value, xNode);
                                    clientSendRequest("playerContext", "forceUnlockAllAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "gameExit":
                                #region gameExitAck
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "gameExitAck", xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "transactionId", xmlMsg.GetElementsByTagName(prefix + ":gameExit")[0].Attributes[prefix + ":transactionId"].Value, xNode);
                                    clientSendRequest("playerContext", "gameExitAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "lockPlayerContext":
                                #region lockPlayerContextAck
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "lockPlayerContextAck", xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "transactionId", xmlMsg.GetElementsByTagName(prefix + ":lockPlayerContext")[0].Attributes[prefix + ":transactionId"].Value, xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "applicationId", xmlMsg.GetElementsByTagName(prefix + ":lockPlayerContext")[0].Attributes[prefix + ":applicationId"].Value, xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "playerId", xmlMsg.GetElementsByTagName(prefix + ":lockPlayerContext")[0].Attributes[prefix + ":playerId"].Value, xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "lockEgmId", egmId, xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "updateCount", "0", xNode);
                                    Helper.AddGenericAttribute(prefix, nsUri, "monetaryValue", "0", xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContextData", xNode);
                                    xNode.InnerText = "JwAYABgAEwATAAkABADHAAQAAgA=";//start:2009-10-12T08:00:00; end:2010-10-12T08:00:00
                                    clientSendRequest("playerContext", "lockPlayerContextAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "playerContextHeartbeat":
                                #region playerContextHeartbeatAck
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddGenericElement(prefix, nsUri, "playerContextHeartbeatAck", xNode);
                                    clientSendRequest("playerContext", "playerContextHeartbeatAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "reprintPlayerTicket":
                                #region reprintTicketStatus
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddElement(prefix, nsUri, "reprintTicketStatus", xNode);
                                    Helper.AddAttribute(prefix, nsUri, "transactionId", xmlMsg.GetElementsByTagName(prefix + ":reprintPlayerTicket")[0].Attributes[prefix + ":transactionId"].Value, xNode);
                                    Helper.AddAttribute(prefix, nsUri, "ticketReprintStatus", "IGT_created", xNode);
                                    //option textMessage
                                    clientSendRequest("playerContext", "reprintTicketStatus", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "requestApplicationData":
                                #region applicationData
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddElement(prefix, nsUri, "applicationData", xNode);
                                    Helper.AddAttribute(prefix, nsUri, "applicationId", xmlMsg.GetElementsByTagName(prefix + ":requestApplicationData")[0].Attributes[prefix + ":applicationId"].Value, xNode);
                                    //xNode.InnerText = "AOLSSoAVtEw=";//start:2009-10-12T08:00:00; end:2010-10-12T08:00:00
                                    xNode = Helper.AddElement(prefix, nsUri, "applicationData", xNode);
                                    xNode.InnerText = "AOLSSoAVtEw=";//start:2009-10-12T08:00:00; end:2010-10-12T08:00:00
                                    clientSendRequest("playerContext", "applicationData", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "requestPlayerContextUpdate":
                                #region requestPlayerContextUpdateAck
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddElement(prefix, nsUri, "requestPlayerContextUpdateAck", xNode);
                                    Helper.AddAttribute(prefix, nsUri, "transactionId", xmlMsg.GetElementsByTagName(prefix + ":requestPlayerContextUpdate")[0].Attributes[prefix + ":transactionId"].Value, xNode);
                                    clientSendRequest("playerContext", "requestPlayerContextUpdateAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "unlockPlayerContext":
                                #region unlockPlayerContextAck
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddElement(prefix, nsUri, "unlockPlayerContextAck", xNode);
                                    Helper.AddAttribute(prefix, nsUri, "transactionId", xmlMsg.GetElementsByTagName(prefix + ":unlockPlayerContext")[0].Attributes[prefix + ":transactionId"].Value, xNode);
                                    clientSendRequest("playerContext", "unlockPlayerContextAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "updatePlayerContext":
                                #region updatePlayerContextAck
                                if (mainForm.playerContextResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddElement(prefix, nsUri, "playerContext", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddElement(prefix, nsUri, "updatePlayerContextAck", xNode);
                                    Helper.AddAttribute(prefix, nsUri, "transactionId", xmlMsg.GetElementsByTagName(prefix + ":updatePlayerContext")[0].Attributes[prefix + ":transactionId"].Value, xNode);
                                    clientSendRequest("playerContext", "updatePlayerContextAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                        }
                        break; 
                        #endregion
                    case "voucher":
                    #region voucher responses
                        switch (cmd)
                        {
                            case "getValidationData":
                                #region validationData
                                if (mainForm.voucherResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddG2SElement("voucher", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddG2SElement("validationData", xNode);
                                    Helper.AddG2SAttribute("validationListId", xmlMsg.GetElementsByTagName("g2s:getValidationData")[0].Attributes["g2s:validationListId"].Value, xNode);
                                    Helper.AddG2SAttribute("deleteCurrent", xmlMsg.GetElementsByTagName("g2s:getValidationData")[0].Attributes["g2s:valIdListExpired"] == null ? "false" : "true", xNode);
                                    //foreach(num){
                                    int numValidationIds = xmlMsg.GetElementsByTagName("g2s:getValidationData")[0].Attributes["g2s:numValidationIds"] == null ? 0
                                                            : Int32.Parse(xmlMsg.GetElementsByTagName("g2s:getValidationData")[0].Attributes["g2s:numValidationIds"].Value);
                                    Int64 startValidationId = 123456789000000000;
                                    Int64 startValidationSeed = 1234567890000;
                                    XmlNode pNode = xNode;
                                    for (int j = 0; j < numValidationIds; j++)
                                    {
                                        xNode = Helper.AddG2SElement("validationIdItem", pNode);
                                        Helper.AddG2SAttribute("validationId", (startValidationId++).ToString(), xNode);
                                        Helper.AddG2SAttribute("validationSeed", (startValidationSeed++).ToString(), xNode);

                                    }//end foreach
                                    clientSendRequest("voucher", "validationData", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                    
                                }
                                break;
                                #endregion
                            case "issueVoucher":
                                #region issueVoucherAck
                                if (mainForm.voucherResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddG2SElement("voucher", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddG2SElement("issueVoucherAck", xNode);
                                    Helper.AddG2SAttribute("transactionId", xmlMsg.GetElementsByTagName("g2s:issueVoucher")[0].Attributes["g2s:transactionId"].Value, xNode);
                                    clientSendRequest("voucher", "issueVoucherAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "redeemVoucher":
                                #region authorizeVoucher
                                if (mainForm.voucherResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {

                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddG2SElement("voucher", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddG2SElement("authorizeVoucher", xNode);
                                    Helper.AddG2SAttribute("transactionId", xmlMsg.GetElementsByTagName("g2s:redeemVoucher")[0].Attributes["g2s:transactionId"].Value, xNode);
                                    Helper.AddG2SAttribute("validationId", xmlMsg.GetElementsByTagName("g2s:redeemVoucher")[0].Attributes["g2s:validationId"].Value, xNode);
                                    Helper.AddG2SAttribute("voucherAmt", mainForm.voucherTextBox.Text + "000", xNode);
                                    string creditType = "";
                                    if (mainForm.voucherComboBox.Text.StartsWith("00"))
                                        creditType = "G2S_cashable";
                                    else if (mainForm.voucherComboBox.Text.StartsWith("01"))
                                        creditType = "G2S_nonCash";
                                    else
                                        creditType = "G2S_promo";
                                    Helper.AddG2SAttribute("creditType", creditType, xNode);
                                    string hostAction = "G2S_reject";
                                    if (mainForm.voucherCheckBox.Checked)
                                        hostAction = "G2S_egmAction";
                                    Helper.AddG2SAttribute("hostAction", hostAction, xNode);
                                    clientSendRequest("voucher", "authorizeVoucher", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                            case "commitVoucher":
                                #region commitVoucherAck
                                if (mainForm.voucherResponses && (xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"] == null || xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:sessionType"].Value == "G2S_request"))
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddG2SElement("voucher", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
                                    xNode = Helper.AddG2SElement("commitVoucherAck", xNode);
                                    Helper.AddG2SAttribute("transactionId", xmlMsg.GetElementsByTagName("g2s:commitVoucher")[0].Attributes["g2s:transactionId"].Value, xNode);
                                    clientSendRequest("voucher", "commitVoucherAck", hostCommandId[egmId].ToString(), egmSessionId.ToString(), xDoc.InnerXml);
                                }
                                break;
                                #endregion
                        }
                        break; 

                    #endregion

                    // editable responses
                    default:
                        bool sendSetKeepAlive = false;
                        if (cls == "communications")
                        {
                            switch (cmd)
                            {
                                case "commsClosing":
                                    communicationsState = "closed";
                                    break;
                                case "commsOnLine":
                                    communicationsState = "opening";
                                    string eLoc = xmlMsg.GetElementsByTagName(cmd, nsUri)[0].Attributes["g2s:egmLocation"].Value;
                                    if (egmLocation.ContainsKey(egmId))
                                        egmLocation[egmId] = eLoc;
                                    else
                                        egmLocation.Add(egmId, eLoc);
                                    egmCommandId = System.Convert.ToInt32(xmlMsg.GetElementsByTagName(cls, nsUri)[0].Attributes["g2s:commandId"].Value);
                                    clientRequest = (HttpWebRequest)WebRequest.Create(egmLocation[egmId]);
                                    clientRequest.Method = "POST";
                                    clientRequest.ContentType = "text/xml; charset=utf-8";
                                    clientRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip, deflate");
                                    clientRequest.Headers.Add("SOAPAction", "http://G2S.gamingstandards.com/SendG2SMessage");
                                    break;
                                case "commsDisabled":
                                    communicationsState = "sync";
                                    break;
                                case "descriptorList":
                                    #region set class Ids
                                    classIds = new Dictionary<string, string[]>();
                                    foreach (XmlNode descriptor in classNodes[i].ChildNodes[0].ChildNodes)
                                    {
                                        // addId(descriptor.Attributes["g2s:deviceClass"].Value.Substring(descriptor.Attributes["g2s:deviceClass"].Value.IndexOf("_") + 1), descriptor.Attributes["g2s:deviceId"].Value);
                                        if (descriptor.Attributes["g2s:deviceClass"] != null && descriptor.Attributes["g2s:deviceId"] != null)
                                            addId(descriptor.Attributes["g2s:deviceClass"].Value.Substring(4), descriptor.Attributes["g2s:deviceId"].Value);
                                        if (descriptor.Attributes["g2s:productName"] != null && (descriptor.Attributes["g2s:productName"].Value == "UC" || descriptor.Attributes["g2s:productName"].Value == "EBP"))
                                            sendSetKeepAlive = true;

                                    }
                                    foreach (string className in commandsImplemented.Keys)
                                    {
                                        if (!classIds.ContainsKey(className))
                                            classIds.Add(className, new string[] { hostId });
                                        if (className == "gat" || className == "meters" || className == "eventHandler" || className == "communications" || className == "optionConfig")
                                            selectedClassId[className] = hostId;
                                        else
                                            selectedClassId[className] = classIds[className][0];
                                    }
                                    descriptorListReceived = true;

                                    break;
                                    #endregion
                            }
                            //update commstate in the mainform
                            foreach (ListViewItem item in mainForm.ConnectedEGMsListView.Items)
                            {
                                var machineId = item.SubItems[0];
                                if (machineId.Text == egmId)
                                {
                                    item.SubItems[3].Text = communicationsState;
                                    break;
                                }
                            }

                        }

                        /*else if (cls == "eventHandler")
                        {
                            XmlNode cmdNode = classNodes[i].ChildNodes[0];
                            if (cmd == "eventReport")
                            {
                                if (cmdNode.Attributes["g2s:eventText"] == null || cmdNode.Attributes["g2s:eventText"].Value == "")
                                    eventDesc = eventText(cmdNode.Attributes["g2s:eventCode"].Value);
                                else
                                    eventDesc = cmdNode.Attributes["g2s:eventText"].Value;
                                mainForm.addToEventsAndErrorsListView(egmId, cmdNode.Attributes["g2s:eventCode"].Value, eventDesc, cmdNode.Attributes["g2s:eventDateTime"].Value, msg);
                            }
                        }*/

                        if (mainForm.RequestResponse.ContainsKey(prefix + ":" + cmd))
                        {
                            string response = mainForm.RequestResponse[prefix + ":" + cmd].Split(':')[1];
                            if (mainForm.responses.ContainsKey(prefix + ":" + cmd))
                                response = mainForm.RequestResponse[prefix + ":" + cmd];
                            //MessageBox.Show(mainForm.sendResponse[cls, nsUri.Split(':')[1]].ToString());
                            if (mainForm.sendResponse[cls] && mainForm.sendResponse[cmd])
                            {
                                //xDocCustom = customXMLHostResponse(cmd, cmd + " - " + response, xmlMsg);
                                xDocCustom = customXMLHostResponse(cmd, response, xmlMsg);
                                if (response == "getDescriptor")
                                {
                                    xDocCustom.InnerXml = xDocCustom.InnerXml.Replace("g2s:sessionType=\"G2S_response\"", "");
                                    clientSendRequest(cls, response, (hostCommandId[egmId]).ToString(), (hostSessionId).ToString(), xDocCustom.InnerXml);
                                }
                                else if (response == "setKeepAlive")
                                {
                                    xDocCustom.InnerXml = xDocCustom.InnerXml.Replace("g2s:sessionType=\"G2S_response\"", "");
                                    if (sendSetKeepAlive)
                                        clientSendRequest(cls, response, (hostCommandId[egmId]).ToString(), (hostSessionId).ToString(), xDocCustom.InnerXml);
                                    else
                                        --hostCommandId[egmId]; //after customXMLHostResponse, hostCommandId increments by 1.
                                }
                                else if (!((xmlMsg.InnerXml.Contains("sessionType=\"G2S_response\"") || xmlMsg.InnerXml.Contains("sessionType=\"G2S_notification\"")) && response.Contains("Ack")))
                                {
                                    //xDocCustom.InnerXml = xDocCustom.InnerXml.Replace("g2s:sessionType=\"G2S_response\"", "");
                                    clientSendRequest(cls, response, (hostCommandId[egmId]).ToString(), (egmSessionId).ToString(), xDocCustom.InnerXml);
                                }
                                else
                                    --hostCommandId[egmId]; //after customXMLHostResponse, hostCommandId increments by 1. 
                                // If a command is not sent it needs to decrement by 1.

                                if (response == "setCommState")
                                    communicationsState = "onLine";

                                if (cmd == "commsDisabled" && mainForm.sendResponse[cls] && mainForm.syncState == true)
                                {
                                    xDoc.ChildNodes[1].RemoveAll();
                                    xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
                                    Helper.AddG2SAttribute("hostId", hostId, xNode);
                                    Helper.AddG2SAttribute("egmId", egmId, xNode);
                                    Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    xNode = Helper.AddG2SElement("communications", xNode);
                                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
                                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
                                    Helper.AddG2SAttribute("deviceId", deviceId, xNode);
                                    Helper.AddG2SAttribute("sessionId", (++hostSessionId).ToString(), xNode);
                                    Helper.AddG2SAttribute("sessionMore", "false", xNode);
                                    Helper.AddG2SAttribute("sessionRetry", "false", xNode);
                                    Helper.AddG2SAttribute("sessionType", "G2S_request", xNode);
                                    Helper.AddG2SAttribute("timeToLive", "86400000", xNode);
                                    xNode = Helper.AddG2SElement("setCommsState", xNode);
                                    Helper.AddG2SAttribute("enable", (mainForm.syncState == true) ? "true" : "false", xNode);
                                    Helper.AddG2SAttribute("disableText", "", xNode);
                                    clientSendRequest("communications", "setCommsState", hostCommandId[egmId].ToString(), hostSessionId.ToString(), xDoc.InnerXml);
                                    communicationsState = "onLine";
                                }
                            }
                        }
                        break;

                }
            }
        }

        /// <summary>
        /// Parses the response details.xml item for the requested host response. Uses parseHostXml to:
        /// - autofill data from egm request
        /// - remove "not sent" commands from message
        /// - populate desired information
        /// Returns and XmlDocument
        /// </summary>
        /// <param name="egmRequest">The EGM request command.</param>
        /// <param name="hostResponse">The host response command found in response details.xml.</param>
        /// <param name="xmlMsg">The EGM xml request message.</param>
        public XmlDocument customXMLHostResponse(string egmRequest, string hostResponse, XmlDocument xmlMsg)
        {
            XmlDocument xDoc = new XmlDocument();
            XmlNode xNode = xDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            xDoc.AppendChild(xNode);
            xNode = xDoc.CreateElement("g2s", "g2sMessage", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");

            //JTA solution #1
            //XmlAttribute tempAttribute = xDoc.CreateAttribute("xmlns:igtLicensing");
            //tempAttribute.Value = "http://g2s.igt.com/licensing/v1.0.0";
            //xNode.Attributes.Append(tempAttribute);

            xDoc.AppendChild(xNode);
            

            //JTA solution #2
            //XmlElement tempElement = xDoc.CreateElement("g2s", "g2sMessage", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
            //tempElement.SetAttribute("xmlns:igtLicensing", "http://igtlisendingl;akdfjaljdf");                                            
            //xDoc.AppendChild(tempElement);



            xDoc.ChildNodes[1].RemoveAll();
            xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
            Helper.AddG2SAttribute("hostId", hostId, xNode);
            Helper.AddG2SAttribute("egmId", egmId, xNode);
            Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
            string hresp = hostResponse;
            string resp = mainForm.responses[hresp];

            XmlTextReader savedResponse = new XmlTextReader(new StringReader(mainForm.responses[hostResponse]));

            XmlNode nodeSavedResponse = xDoc.ReadNode(savedResponse);
            nodeSavedResponse.Attributes.RemoveAll();

            xNode.AppendChild(nodeSavedResponse);
            //if (mainForm.manualOverrideClassDeviceId())                                             //if "Override Device ID" is checked, 
            Helper.AddG2SAttribute("deviceId", deviceId, xNode.FirstChild);                     //use the same device ID in the EGM request
            //else
            //    Helper.AddG2SAttribute("deviceId", selectedClassId[xNode.FirstChild.Name.Split(':')[1]], xNode.FirstChild); //use the deviceId of the selected class in the "Class" group box
            Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode.FirstChild);
            if (!hostCommandId.ContainsKey(egmId))
                hostCommandId.Add(egmId, 0);
            Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode.FirstChild);
            Helper.AddG2SAttribute("sessionType", "G2S_response", xNode.FirstChild);
            Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode.FirstChild);
            Helper.AddG2SAttribute("sessionMore", "false", xNode.FirstChild);
            Helper.AddG2SAttribute("sessionRetry", "false", xNode.FirstChild);
            if (resp.Contains("getDescriptor"))
            {
                Helper.AddG2SAttribute("timeToLive", "86400000", xNode.FirstChild);
            }
            if (resp.Contains("errorCode="))
            {
                string errorCode = resp.Substring(resp.IndexOf("errorCode=") + 11);
                errorCode = errorCode.Substring(0, errorCode.IndexOf("\""));
                Helper.AddG2SAttribute("errorCode", errorCode, xNode.FirstChild);
            }
            if (resp.Contains("errorText="))
            {
                string errorText = resp.Substring(resp.IndexOf("errorText=") + 11);
                errorText = errorText.Substring(0, errorText.IndexOf("\""));
                Helper.AddG2SAttribute("errorText", errorText, xNode.FirstChild);
            }
            parseHostXml(xmlMsg.GetElementsByTagName("g2s:g2sMessage")[0], xDoc.GetElementsByTagName("g2s:g2sMessage")[0]);

            return xDoc;
        }

        /// <summary>
        /// Recursive function to parse the xml host response from customXMLHostResponse()
        /// - autofills data from egm request
        public void parseHostXml(XmlNode xNodeRxd, XmlNode xNodeResult)
        {
            if (xNodeResult.NodeType == XmlNodeType.Element && xNodeResult.Attributes.Count > 0)
            {
                foreach (XmlAttribute tempAttribute in xNodeResult.Attributes)
                {
                    if (tempAttribute.Value == "autofill")
                    {
                        // Licensing Payload autofill
                        if (xNodeResult.Name.Contains("payload"))
                            licensingPayloadResponse(ref xNodeRxd, ref xNodeResult);
                        // communications.igtVerificationData
                        else if (tempAttribute.LocalName == "igtVerificationData" && xNodeRxd.Attributes["ns1:igtComments"] != null)
                            tempAttribute.Value = xNodeRxd.Attributes["ns1:igtComments"].Value.ToUpper().Contains("ERROR")
                                ? "" : DispatcherUtility.Encrypt(xNodeRxd.Attributes["ns1:igtComments"].Value);
                        // communications.igtVerificationVersion
                        else if (tempAttribute.LocalName == "igtVerificationVersion")
                            tempAttribute.Value = xNodeRxd.Attributes["ns1:igtVerificationVersion"] != null
                                ? xNodeRxd.Attributes["ns1:igtVerificationVersion"].Value : string.Empty;
                        // igtLicensing.licenseId
                        else if (tempAttribute.LocalName == "licenseId")
                            tempAttribute.Value = xNodeRxd.Attributes["igtLicensing:licenseId"] != null
                                ? xNodeRxd.Attributes["igtLicensing:licenseId"].Value
                                : getLicenseId(xNodeRxd.Attributes["igtLicensing:featureId"].Value);
                        // igtLicensing.licensingExceptions
                        else if (tempAttribute.LocalName == "licenseExceptions")
                        {
                            tempAttribute.Value = "0";
                            if (xNodeRxd.Attributes["igtLicensing:featureId"] != null)
                            {
                                if (xNodeRxd.Attributes["igtLicensing:featureId"].Value.Contains("UNLOCKCODE"))
                                    tempAttribute.Value = "2";
                            }                       
                        }
                        // noteAcceptor.authorizeNote
                        else if (tempAttribute.LocalName == "hostCashableAmt")
                        {
                            int baseCashableAmt = 0;
                            int egmCashableAmt = 0;
                            if (xNodeRxd.Attributes["gtk:baseCashableAmt"] != null)
                                baseCashableAmt = Int32.Parse(xNodeRxd.Attributes["gtk:baseCashableAmt"].Value);
                            if (xNodeRxd.Attributes["gtk:egmCashableAmt"] != null)
                                egmCashableAmt = Int32.Parse(xNodeRxd.Attributes["gtk:egmCashableAmt"].Value);
                            tempAttribute.Value = (baseCashableAmt + egmCashableAmt).ToString();
                        }
                        // progressive.progWinAmt and progressive.progWinValue
                        else if (tempAttribute.LocalName == "progWinAmt" || tempAttribute.LocalName == "progWinSeq")
                            tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name.Replace("Win", "Value")] != null
                                ? xNodeRxd.Attributes[tempAttribute.Name.Replace("Win", "Value")].Value : string.Empty;
                        // progressive.progWinText
                        else if (tempAttribute.LocalName == "progWinText")
                            tempAttribute.Value = xNodeRxd.Attributes["g2s:progValueText"] != null
                                ? xNodeRxd.Attributes["g2s:progValueText"].Value
                                : string.Empty;
                        //spc.commitSpcAdjustmentLevelAck
                        else if (tempAttribute.LocalName == "adjustmentId")
                        {
                            tempAttribute.Value = xNodeRxd.Attributes["ns1:adjustmentId"] != null
                                ? xNodeRxd.Attributes["ns1:adjustmentId"].Value
                                : string.Empty;

                            if (tempAttribute.Value == string.Empty)
                                tempAttribute.Value = xNodeRxd.Attributes["igtRemoteAdjust:adjustmentId"] != null
                                ? xNodeRxd.Attributes["igtRemoteAdjust:adjustmentId"].Value
                                : string.Empty;
                        }
                        //cabinet.masterResetStatusAck
                        else if (tempAttribute.LocalName == "requestId")
                        {
                            tempAttribute.Value = xNodeRxd.Attributes["ns1:requestId"] != null
                                ? xNodeRxd.Attributes["ns1:requestId"].Value
                                : "-2";
                            if (tempAttribute.Value == "-2")
                                tempAttribute.Value = xNodeRxd.Attributes["GtkMR:requestId"] != null
                                ? xNodeRxd.Attributes["GtkMR:requestId"].Value
                                : "-1";
                            if (tempAttribute.Value == "-1")
                                tempAttribute.Value = xNodeRxd.Attributes["g2s:requestId"] != null
                                ? xNodeRxd.Attributes["g2s:requestId"].Value
                                : "1";
                            //MessageBox.Show(tempAttribute.Value);
                        }
                        // voucher.validationData.deleteCurrent
                        else if (tempAttribute.LocalName == "deleteCurrent")
                            if (xNodeRxd.Attributes["g2s:valIdListExpired"] != null && xNodeRxd.Attributes["g2s:numValidationIds"] == null)
                                tempAttribute.Value = "true";
                            else
                                tempAttribute.Value = "false";
                        // wat.authCashableAmt,authNonCashAmt,authPromoAmt
                        else if (tempAttribute.LocalName == "authCashableAmt" || tempAttribute.LocalName == "authPromoAmt" || tempAttribute.LocalName == "authNonCashAmt")
                            tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name.Replace("auth", "req")] != null
                                ? xNodeRxd.Attributes[tempAttribute.Name.Replace("auth", "req")].Value : "0";
                        // wat.payMethod
                        else if (tempAttribute.LocalName == "payMethod")
                            tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name] != null
                                ? xNodeRxd.Attributes[tempAttribute.Name].Value : "G2S_payCredit";
                        // Standard autofill attribute
                        else
                            tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name] != null
                                ? xNodeRxd.Attributes[tempAttribute.Name].Value : string.Empty;
                    }
                    else if (tempAttribute.Value == "egmId")
                        tempAttribute.Value = egmId;
                }
            }

            if (xNodeResult.HasChildNodes)
                foreach (XmlNode tempNode in xNodeResult.ChildNodes)
                    parseHostXml(xNodeRxd.HasChildNodes ? xNodeRxd.FirstChild : xNodeRxd,tempNode);
        }


        /// <summary>
        /// OVERLOADED FUNCTION FOR LICENSING AND SECURITY DATA
        /// Recursive function to parse the xml host response from customXMLHostResponse()
        /// - autofills data from egm request
        public void parseHostXml(XmlNode xParentNodeRxd, XmlNode xNodeRxd, XmlNode xNodeResult)
        {
            // standard autofill of attribute
            if (xNodeResult.NodeType == XmlNodeType.Element && xNodeResult.Attributes.Count > 0)
            {
                foreach (XmlAttribute tempAttribute in xNodeResult.Attributes)
                {
                    if (tempAttribute.Value == "autofill")
                        tempAttribute.Value = xNodeRxd.Attributes[tempAttribute.Name] != null
                            ? xNodeRxd.Attributes[tempAttribute.Name].Value : string.Empty;
                }
            }
            // autofill element value - such as licenseSecurityData.nonce
            else if (xNodeResult.HasChildNodes && xNodeResult.FirstChild.Value == "autofill")
            {
                try
                {
                    // check payload element first
                    XmlNode nextNode = xNodeRxd.NextSibling;
                    while (nextNode != null)
                    {
                        foreach (XmlNode childNode in nextNode.ChildNodes)
                            if (childNode.HasChildNodes && xNodeResult.Name == childNode.Name)
                            {
                                xNodeResult.FirstChild.Value = childNode.FirstChild.Value != null
                                    ? childNode.FirstChild.Value : string.Empty;
                                break;
                            }
                        if (xNodeResult.FirstChild.Value != "autofill")
                            break;
                        nextNode = nextNode.NextSibling;
                    }
                    // if autofill value not found, check parent node values
                    if (xNodeResult.FirstChild.Value == "autofill" && xNodeResult.LocalName != "certificate")
                        if (xParentNodeRxd.Attributes.Count > 0)
                            foreach (XmlAttribute tempAttribute in xParentNodeRxd.Attributes)
                            {
                                if (xNodeResult.LocalName == "licenseId")
                                {
                                    xNodeResult.FirstChild.Value = getLicenseId(xParentNodeRxd.Attributes["igtLicensing:featureId"].Value);
                                    break;
                                }
                                else if (xNodeResult.LocalName == tempAttribute.LocalName)
                                {
                                    xNodeResult.FirstChild.Value = tempAttribute.Value;
                                    break;
                                }
                            }
                }
                catch { }
            }

            if (xNodeResult.HasChildNodes)
                foreach (XmlNode tempNode in xNodeResult.ChildNodes)
                    parseHostXml(xParentNodeRxd, xNodeRxd.HasChildNodes ? xNodeRxd.FirstChild : xNodeRxd, tempNode);
        }


        /// <summary>
        /// Recursive function to parse the xml host response from customXMLHostResponse()
        /// - autofills data from egm request
        /// - removes "not sent" commands from message
        /// Adds items to ref XmlNode from customXMLHostResponse()
        /// </summary>
        /// <param name="xNode">The current XmlNode to parse.</param>
        /// <param name="level">The number of times the funtion has been called.</param>
        /// <param name="xNodeMain">The master XmlNode to which the parsed data is appended.</param>
        /// <param name="egmRequest">The EGM request command.</param>
        /// <param name="xmlMsg">The EGM xml request message.</param>
        public void parseHostXml(XmlNode xNode, int level, XmlNode xNodeMsg, ref XmlNode xNodeMain, ref string egmRequest, ref XmlDocument xmlMsg)
        {
            XmlNode xNodeWorking;

            if (xNode.NodeType == XmlNodeType.Element)
            {
                xNodeMain = Helper.AddG2SElement(xNode.Name, xNodeMain);
                if (level == 1)
                {
                    Helper.AddG2SAttribute("deviceId", selectedClassId[xNode.Name], xNodeMain);
                    Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNodeMain);
                    Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNodeMain);
                    Helper.AddG2SAttribute("sessionType", "G2S_response", xNodeMain);
                    Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNodeMain);
                    Helper.AddG2SAttribute("sessionMore", "false", xNodeMain);
                    Helper.AddG2SAttribute("sessionRetry", "false", xNodeMain);
                }
                else
                {
                    for (int i = 0; i < xNode.Attributes.Count; i++)
                    {
                        string attName = xNode.Attributes.Item(i).Name;
                        string attValue = xNode.Attributes.Item(i).Value;

                        switch (attValue)
                        {
                            case "autofill":
                                //string attAutofillValue = xNodeMsg.Attributes["g2s:" + attName].Value;
                                string attAutofillValue = xNodeMsg.Attributes[attName].Value;
                                Helper.AddG2SAttribute(attName, attAutofillValue, xNodeMain);
                                break;
                            case "not sent":
                                break;
                            case "egmId":
                                Helper.AddG2SAttribute(attName, egmId, xNodeMain);
                                break;
                            default:
                                //Helper.AddAttribute(attName.Split(':')[0], "xmlns", attName.Split(':')[1], attValue, xNodeMain);
                                Helper.AddG2SAttribute(attName, attValue, xNodeMain);
                                break;
                        }
                    }
                }
            }
            if (xNode.HasChildNodes)
            {
                xNodeWorking = xNode.FirstChild;
                if (level > 1)
                    xNodeMsg = xNodeMsg.FirstChild;
                while (xNodeWorking != null)
                {
                    parseHostXml(xNodeWorking, level + 1, xNodeMsg, ref xNodeMain, ref egmRequest, ref xmlMsg);
                    xNodeWorking = xNodeWorking.NextSibling;
                    xNodeMain = xNodeMain.ParentNode;
                    if (level > 2)
                        xNodeMsg = xNodeMsg.NextSibling;
                }
            }
        }


        /// <summary>
        /// Decode license payload value, create a payload response, encode payload response value
        /// </summary>
        /// <param name="xNodeRxd"></param>
        /// <param name="xNodeResult"></param>
        private void licensingPayloadResponse(ref XmlNode xNodeRxd, ref XmlNode xNodeResult)
        {
            List<string> namespaces = new List<string>();
            XmlDocument payloadRequest = new XmlDocument(),
                payloadSecurityData = new XmlDocument(),
                payloadResponse = new XmlDocument(),
                signedXML = new XmlDocument();

            payloadRequest.PreserveWhitespace = true;
            payloadSecurityData.PreserveWhitespace = true;
            payloadResponse.PreserveWhitespace = true;

            // decode request
            string decodedXML = payload.Base64DecodeBinary(xNodeRxd.Attributes[0].Value);
            payloadRequest.LoadXml(decodedXML.Replace("\\\"", "\""));
            string cmd = payloadRequest.DocumentElement.Name;
            //MessageBox.Show(cmd);
            // if response is not in the dictionary, return
            if (!mainForm.RequestResponse.ContainsKey(cmd))
              return;

            string response = mainForm.RequestResponse[cmd].Split(':')[1];
            // if the response is not checked and should not be sent, return
            //if (mainForm.sendResponse(cmd + " - " + response) != "Checked")
            //    return;
            string strResponse = mainForm.responses[response];
            payloadSecurityData.LoadXml(payload.FormatXml2(strResponse.Replace("\\\"", "\"")));
            // get only payload element node, strip securityData outer node
            payloadResponse.AppendChild((XmlDeclaration)payloadResponse.CreateXmlDeclaration("1.0", "UTF-8", null));
            payloadResponse.AppendChild(payloadResponse.ImportNode(payloadSecurityData.DocumentElement.ChildNodes[1], true));


            // loop through each element and attribute and populate autofills
            foreach (XmlNode tempNode in payloadResponse.ChildNodes)
                parseHostXml(xNodeRxd.ParentNode, payloadRequest.HasChildNodes ? payloadRequest.FirstChild : payloadRequest, tempNode);
            //MessageBox.Show(strResponse);
            // sign and verify XML
            payload.SignDocument(payloadResponse);
            //MessageBox.Show("document signed");
            if (payload.VerifyDocument(payloadResponse))
            {   
                string formatCmd = payload.FormatXml(payloadResponse.OuterXml);
                xNodeResult.Attributes[0].Value = payload.Base64EncodeString(formatCmd);
            }
        }

        /// <summary>
        /// getLicenseId
        /// Dictionary of featureId and licenseId
        /// </summary>
        /// <param name="featureId"></param>
        /// <returns></returns>
        private string getLicenseId(string featureId)
        {
            if (featureId.Contains("UNLOCKCODE"))
                return "0";

            else if (!payload.licenseIds.ContainsKey(featureId))
            {
                // add licenseId to dictionary
                payload.licenseIds.Add(featureId, (payload.licenseIds.Count + 1).ToString());

                // add licenseId to xml doc
                XmlDocument doc = new XmlDocument();
                doc.PreserveWhitespace = true;
                doc.AppendChild((XmlDeclaration)doc.CreateXmlDeclaration("1.0", "UTF-8", null));
                doc.AppendChild((XmlElement)doc.CreateElement("HostLicenses"));
                foreach (string key in payload.licenseIds.Keys)
                {
                    XmlElement elem = doc.CreateElement("HostLicense");
                    elem.SetAttribute("featureId", key);
                    elem.SetAttribute("licenseId", payload.licenseIds[key]);
                    doc.ChildNodes[1].AppendChild(elem);
                }
                doc.Save(payload.fileLicenses);
            }

            return payload.licenseIds[featureId];
        }

        public void sendMcast(List<string> cls, List<string> cmd, List<string> command, string sid, string multicastId, bool udp)
        {
            string msg;
            List<string> cid = new List<string>();
            msg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                "<g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\" xmlns:igtMediaDisplay=\"http://g2s.igt.com/mediaDisplay/v1.0.0\">" +
                "<g2s:g2sMulticast g2s:hostId=\"" + hostId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:multicastId=\"" + multicastId + "\">";

            for (int i = 0; i < cls.Count; i++)
            {
                cid.Add((++hostCommandId[egmId]).ToString());
                string classNodeText = command[i].Substring(0, command[i].IndexOf(">"));
                //string clsNode = classNodeText.Contains("g2s:deviceId") ? "" : " g2s:deviceId=\"" + selectedClassId[cls[i].Replace("Multicast", "")] + "\"";
                string clsNode = " g2s:dateTime=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:commandId=\"" + cid[i] + "\"";
                //clsNode += classNodeText.Contains("g2s:sessionId") ? "" : " g2s:sessionId=\"" + sid + "\"";
                //clsNode += classNodeText.Contains("g2s:sessionType") ? "" : " g2s:sessionType=\"G2S_request\"";
                //clsNode += classNodeText.Contains("g2s:sessionRetry") ? "" : " g2s:sessionRetry=\"false\"";
                //clsNode += classNodeText.Contains("g2s:sessionMore") ? "" : " g2s:sessionMore=\"false\"";
                
                msg += command[i].Insert(command[i].IndexOf(">"), clsNode);
            }
            
            msg += "</g2s:g2sMulticast></g2s:g2sMessage>";

            if (udp)
                sendUDP(cls, cmd, cid, "", msg);
            else
                clientSendMultipleCommandsRequest(cls, cmd, cid, sid, msg, udp);
            /*if (mainForm != null && mainForm.SendCmd2ClientCheckBox.Checked)
                serverSendCmd(cls, cmd, cid, sid, msg);*/
        }
        /// <summary>
        /// Sends the command to the EGM as a request, sent from the server port of the host.
        /// </summary>
        /// @Nic Herndon
        /// <param name="cls"></param>
        /// <param name="cmd"></param>
        /// <param name="command"></param>
        public void sendCmd(List<string> cls, List<string> cmd, List<string> command, string sid) {
            string msg;
            List<string> cid = new List<string>();
            if (sid == "")
                sid = (++hostSessionId).ToString();
            msg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                "<g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\" xmlns:igtMediaDisplay=\"http://g2s.igt.com/mediaDisplay/v1.0.0\" xmlns:igtPC=\"http://g2s.igt.com/playerContext/v1.0.0\">" +
                "<g2s:g2sBody g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\">";

            for (int i = 0; i < cls.Count; i++) {
                cid.Add((++hostCommandId[egmId]).ToString());
                string classNodeText = command[i].Substring(0, command[i].IndexOf(">"));
                string clsNode = classNodeText.Contains("g2s:deviceId") ? "" : " g2s:deviceId=\"" + selectedClassId[cls[i]] + "\"";
                clsNode += classNodeText.Contains("g2s:dateTime") ? "" : " g2s:dateTime=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\"";
                clsNode += classNodeText.Contains("g2s:commandId") ? "" : " g2s:commandId=\"" + cid[i] + "\"";
                clsNode += classNodeText.Contains("g2s:sessionId") ? "" : " g2s:sessionId=\"" + sid + "\"";
                clsNode += classNodeText.Contains("g2s:sessionType") ? "" : " g2s:sessionType=\"G2S_request\"";
                clsNode += classNodeText.Contains("g2s:sessionRetry") ? "" : " g2s:sessionRetry=\"false\"";
                clsNode += classNodeText.Contains("g2s:sessionMore") ? "" : " g2s:sessionMore=\"false\"";
                //msg += command[i].Insert(command[i].IndexOf(">"), " g2s:deviceId=\"" + selectedClassId[cls[i]] + "\" g2s:dateTime=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:commandId=\"" + cid[i] + "\" g2s:sessionId=\"" + sid + "\"" + " g2s:sessionType=\"G2S_request\" g2s:sessionRetry=\"false\" g2s:sessionMore=\"false\"");
                msg += command[i].Insert(command[i].IndexOf(">"), clsNode); 
            }

            msg += "</g2s:g2sBody></g2s:g2sMessage>";
            clientSendMultipleCommandsRequest(cls, cmd, cid, sid, msg, false);
            /*if (mainForm != null && mainForm.SendCmd2ClientCheckBox.Checked)
                serverSendCmd(cls, cmd, cid, sid, msg);*/
        }

        public void sendResponse(List<string> cls, List<string> cmd, List<string> command, string sid)
        {
            string msg;
            List<string> cid = new List<string>();
            if (sid == "")
                sid = egmSessionId.ToString();
            msg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                "<g2s:g2sMessage xmlns:g2s=\"http://www.gamingstandards.com/g2s/schemas/v1.0.3\" xmlns:igtMediaDisplay=\"http://g2s.igt.com/mediaDisplay/v1.0.0\" xmlns:igtPC=\"http://g2s.igt.com/playerContext/v1.0.0\">" +
                "<g2s:g2sBody g2s:hostId=\"" + hostId + "\" g2s:egmId=\"" + egmId + "\" g2s:dateTimeSent=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\">";

            for (int i = 0; i < cls.Count; i++)
            {
                //cid.Add((++hostCommandId).ToString());
                //msg += command[i].Insert(command[i].IndexOf(">"), " g2s:deviceId=\"" + did + "\" g2s:dateTime=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:commandId=\"" + cid[i] + "\" g2s:sessionId=\"" + sid + "\"" + " g2s:sessionType=\"G2S_response\" g2s:sessionRetry=\"false\" g2s:sessionMore=\"false\"");
                cid.Add((++hostCommandId[egmId]).ToString());
                string classNodeText = command[i].Substring(0, command[i].IndexOf(">"));
                string clsNode = classNodeText.Contains("g2s:deviceId") ? "" : " g2s:deviceId=\"" + selectedClassId[cls[i]] + "\"";
                clsNode += " g2s:dateTime=\"" + DateTime.UtcNow.ToString(dateTimeFormat) + "\" g2s:commandId=\"" + cid[i] + "\"";
                clsNode += classNodeText.Contains("g2s:sessionId") ? "" : " g2s:sessionId=\"" + sid + "\"";
                clsNode += classNodeText.Contains("g2s:sessionType") ? "" : " g2s:sessionType=\"G2S_response\"";
                clsNode += classNodeText.Contains("g2s:sessionRetry") ? "" : " g2s:sessionRetry=\"false\"";
                clsNode += classNodeText.Contains("g2s:sessionMore") ? "" : " g2s:sessionMore=\"false\"";

                msg += command[i].Insert(command[i].IndexOf(">"), clsNode);           
            }

            msg += "</g2s:g2sBody></g2s:g2sMessage>";
            clientSendMultipleCommandsRequest(cls, cmd, cid, sid, msg, false);
            /*if (mainForm != null && mainForm.SendCmd2ClientCheckBox.Checked)
                serverSendCmd(cls, cmd, cid, sid, msg);*/
        }

        /// <summary>
        /// Sends the raw text to the EGM as a request, sent from the server port of the host.
        /// </summary>
        /// @Nic Herndon
        /// <param name="command">The command to send.</param>
        public void sendRaw(string command, string cls, string cmd) {
 
            // Check if it is a request or response.
            bool request = true;
            if (command.Contains("g2s:sessionType=\"G2S_response\""))
                request = false;

            command = command.Replace("hostSessionId", (++hostSessionId).ToString());
            if (command.Contains("hostCommandId"))
            {
                string[] tempCommand = command.Replace("hostCommandId", ((char)167).ToString()).Split((char)167);
                command = "";
                for (int i = 0; i < tempCommand.Length - 1; i++)
                    command += tempCommand[i] + (++hostCommandId[egmId]).ToString();

                command += tempCommand[tempCommand.Length - 1];
            }
            //multiple commandId's end
            string commandId, sessionId;
            if (command.Contains("commandId=\""))
            {
                //commandId = command.Replace("commandId=\"", ",").Split(',')[1];
                //commandId = commandId.Substring(0, commandId.IndexOf("\"")).Replace("hostCommandId", (hostCommandId).ToString());
                //multiple commandId's
                string[] commandIds = command.Replace("commandId=\"", ((char)167).ToString()).Split((char)167);
                int maxCommandId = 0;
                int result = 0;
                for (int i = 1; i < commandIds.Length; i++)
                {
                    string tempString = commandIds[i].Substring(0, commandIds[i].IndexOf("\""));
                    Int32.TryParse(tempString, out result);
                    maxCommandId = Math.Max(result, maxCommandId);
                }
                commandId = maxCommandId.ToString();
                
            }
            else commandId = (++hostCommandId[egmId]).ToString();

            sessionId = hostSessionId.ToString();
            if (command.Contains("sessionId=\""))
            {
                sessionId = command.Replace("sessionId=\"", ((char)167).ToString()).Split((char)167)[1];
                sessionId = sessionId.Substring(0, sessionId.IndexOf("\"")).Replace("hostSessionId", (hostSessionId).ToString());
            }
            else if (request)
                sessionId = (++hostSessionId).ToString();

            clientSendRequest(cls, cmd, commandId, sessionId, command);
            //update hostCommandId and sessionId if raw Id's are greater.
            try
            {
                int cid = Int32.Parse(commandId);
                int sid = Int32.Parse(sessionId);
                if (cid > hostCommandId[egmId])
                    hostCommandId[egmId] = cid;
                if (request && sid > hostSessionId)
                    hostSessionId = sid;
            }
            catch
            {
                ++hostCommandId[egmId];
                if (request)
                    ++hostSessionId;
            }

        }
        public void sendUDP(List<string> cls, List<string> cmd, List<string> cmdId, string sessionId, string msg)
        {
            string udpmsg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + 
                        "<mtpCoordination>" + 
                        "<currentMsgId>" + (++udpMessageId).ToString() + "</currentMsgId>" + 
                        "</mtpCoordination>" + msg;
            Socket mcast = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            EndPoint ep = new IPEndPoint(IPAddress.Parse("239.129.0.1"), 2828);
            mcast.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.MulticastTimeToLive, 50);
            //byte[] data = Encoding.ASCII.GetBytes(udpmsg);
            byte[] data = Encoding.UTF8.GetBytes(udpmsg);
            //mcast.Send(data, data.Length, SocketFlags.None);
            mcast.SendTo(data, ep);
            mcast.Close();

            for (int i = 0; i < cls.Count; i++)
                mainForm.addToG2SMessagesListView(egmId, cls[i] + "." + cmd[i], cmdId[i], sessionId, "Sent", DateTime.UtcNow.ToString(dateTimeFormat), msg);

        }

        /// <summary>
        /// Adds HTTP header and envelopes the g2sAck in a 'response' envelope, displays the message and the sends it to the EGM.
        /// </summary>
        /// <param name="g2sAck"></param>
        /// <param name="errorCode"></param>
        public void serverSend(string g2sAck, string errorCode) {
            if (sendG2SAcks || g2sAckOverride)
                try {
                        string msg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                            "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"" +
                            " xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                            "<SOAP-ENV:Body><g2sResponse xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\">" +
                            g2sAck.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                            "</g2sResponse>\n" +
                            "</SOAP-ENV:Body>\n" +
                            "</SOAP-ENV:Envelope>";

                        //msg = "HTTP/1.1 200 OK\n" +
                        //    "Host: 10.21.160.218\n" +
                        //    "User-Agent: server\n" +
                        //    "Content-Type: text/xml; charset=utf-8\n" +
                        //    "Content-Length: " + msg.Length + "\n" +
                        //    "Connection: keep-alive\n" +
                        //    "Accept-Encoding: gzip, deflate\n" +
                        //    "SOAPAction: \"http://G2S.gamingstandards.com/SendG2SMessage\"\n\n" + msg;
                        //sStream.Write(Encoding.ASCII.GetBytes(msg), 0, Encoding.ASCII.GetBytes(msg).Length);
                        //sStream.Flush();
                        //byte[] buffer = System.Text.Encoding.ASCII.GetBytes(msg);
                        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(msg);
                        serverResponse.ContentType = "text/xml; charset=utf-8";
                        serverResponse.ContentLength64 = buffer.Length;
                        if (g2sAckDelay > 0)
                            System.Threading.Thread.Sleep(g2sAckDelay);
                        serverResponse.OutputStream.Write(buffer, 0, buffer.Length);
                        mainForm.addToG2SMessagesListView(egmId, (errorCode == "") ? "g2sAck" : "g2sAck." + errorCode, "", "", "Sent", DateTime.UtcNow.ToString(dateTimeFormat), msg);
                }
                catch (IOException) {
                    Dispose();
                }
                catch (NullReferenceException){}
                catch (InvalidOperationException){}
                
        }

        private void serverSendCmd(List<string> cls, List<string> cmd, List<string> cmdId, string sessionId, string commands) {
            string msg;

            msg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
                "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
                commands.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                "</g2sRequest><g2sEgmId>" + egmId + "</g2sEgmId>" +
                "<g2sHostId>" + hostId + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";


            try {

                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(msg);
                serverResponse.ContentType = "text/xml; charset=utf-8";
                serverResponse.ContentLength64 = buffer.Length;
                serverResponse.OutputStream.Write(buffer, 0, buffer.Length);
            }
            catch (IOException) { }
            catch (NullReferenceException) { }
            catch (InvalidOperationException) { }
        }

        /// <summary>
        /// Adds HTTP header and envelopes the g2sMessage in a 'request' envelope, displays the message and the sends it to the EGM.
        /// </summary>
        /// <param name="cls">Name of the class.</param>
        /// <param name="cmd">Name of the command.</param>
        /// <param name="cmdId">Command Id.</param>
        /// <param name="sessionId">Session Id.</param>
        /// <param name="command">The whole command.</param>
        public void clientSendRequest(string cls, string cmd, string cmdId, string sessionId, string command) {
            string msg;

            try {
                msg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                    "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
                    "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                    "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
                    command.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                    "</g2sRequest><g2sEgmId>" + egmId + "</g2sEgmId>" +
                    "<g2sHostId>" + hostId + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";


                //byte[] buffer = System.Text.Encoding.ASCII.GetBytes(msg);
                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(msg);
                clientRequest = (HttpWebRequest)WebRequest.Create(egmLocation[egmId]);
                clientRequest.Method = "POST";
                clientRequest.ContentType = "text/xml; charset=utf-8";
                clientRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip, deflate");
                clientRequest.Headers.Add("SOAPAction", "http://G2S.gamingstandards.com/SendG2SMessage"); clientRequest.ContentLength = buffer.Length;
                Stream reqStream = clientRequest.GetRequestStream();
                reqStream.Write(buffer, 0, buffer.Length);
                reqStream.Close();
                mainForm.addToG2SMessagesListView(egmId, (cls + "." + cmd).Replace("igtLicensing:","").Replace("g2s:",""), cmdId, sessionId, "Sent", DateTime.UtcNow.ToString(dateTimeFormat), msg);
                clientRequest.BeginGetResponse(new AsyncCallback(clientReceive), clientRequest);

                /*if (mainForm.debug) {
                    using (StreamWriter w = File.AppendText("clientSendLog.txt")) {
                        w.WriteLine(msg);
                        w.Close();
                    }
                }*/
            }
            catch (IOException) {
                Dispose();
            }
        }

        /// <summary>
        /// Adds HTTP header and envelopes the g2sMessage in a 'request' envelope, displays the message and the sends it to the EGM.
        /// </summary>
        /// <param name="cls">Names of the classes.</param>
        /// <param name="cmd">Names of the commands.</param>
        /// <param name="cmdId">Command Ids.</param>
        /// <param name="sessionId">Session Id.</param>
        /// <param name="command">All the commands concatenated.</param>
        private void clientSendMultipleCommandsRequest(List<string> cls, List<string> cmd, List<string> cmdId, string sessionId, string commands, bool udp) {
            string msg;

            try
            {
                msg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                    "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
                    "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                    "<SOAP-ENV:Body><g2sRequest xmlns=\"http://www.gamingstandards.com/wsdl/g2s/v1.0\"><g2sRequest>" +
                    commands.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                    "</g2sRequest><g2sEgmId>" + egmId + "</g2sEgmId>" +
                    "<g2sHostId>" + hostId + "</g2sHostId></g2sRequest></SOAP-ENV:Body></SOAP-ENV:Envelope>";


                //byte[] buffer = System.Text.Encoding.ASCII.GetBytes(msg);
                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(msg);
                clientRequest = (HttpWebRequest)WebRequest.Create(egmLocation[egmId]);
                clientRequest.Method = "POST";
                clientRequest.ContentType = "text/xml; charset=utf-8";
                clientRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip, deflate");
                clientRequest.Headers.Add("SOAPAction", "http://G2S.gamingstandards.com/SendG2SMessage");
                clientRequest.ContentLength = buffer.Length;
                Stream reqStream = clientRequest.GetRequestStream();
                reqStream.Write(buffer, 0, buffer.Length);
                reqStream.Close();

                for (int i = 0; i < cls.Count; i++)
                {
                    mainForm.addToG2SMessagesListView(egmId, cls[i] + "." + cmd[i], cmdId[i], sessionId, "Sent", DateTime.UtcNow.ToString(dateTimeFormat), msg);
                }

                 clientRequest.BeginGetResponse(new AsyncCallback(clientReceive), clientRequest);
                
                /*if (mainForm.debug) {
                    using (StreamWriter w = File.AppendText("clientSendLog.txt")) {
                        w.WriteLine(msg);
                        w.Close();
                    }
                }*/
            }
            catch (IOException)
            {
                Dispose();
            }
            catch (NullReferenceException)
            {
                Dispose();
            }
            catch (SocketException)
            {
                Dispose();
            }
        }

        /// <summary>
        /// Creates and returns a commandAck (e.g., commsClosingAck) for the commands that are not empty (i.e., have attributes and/or elements).
        /// </summary>
        /// @Nic Herndon
        /// <param name="cls">Class name</param>
        /// <param name="cmdAck">Command name</param>
        /// <returns>g2sMessage</returns>
        private string commandAck(string cls, string cmdAck) {
            XmlDocument xDoc = new XmlDocument();
            XmlNode xNode = xDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            
            xDoc.AppendChild(xNode);
            xNode = xDoc.CreateElement("g2s", "g2sMessage", "http://www.gamingstandards.com/g2s/schemas/v1.0.3");
            xDoc.AppendChild(xNode);
            
            xNode = Helper.AddG2SElement("g2sBody", xDoc.ChildNodes[1]);
            Helper.AddG2SAttribute("hostId", hostId, xNode);
            Helper.AddG2SAttribute("egmId", egmId, xNode);
            Helper.AddG2SAttribute("dateTimeSent", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
            xNode = Helper.AddG2SElement(cls, xNode);
            Helper.AddG2SAttribute("commandId", (++hostCommandId[egmId]).ToString(), xNode);
            Helper.AddG2SAttribute("dateTime", DateTime.UtcNow.ToString(dateTimeFormat), xNode);
            if (!descriptorListReceived && cmdAck == "commHostListAck" || cls == "g2s:download")
                Helper.AddG2SAttribute("deviceId", "1", xNode);
            else
                Helper.AddG2SAttribute("deviceId", deviceId, xNode);//attempting to fix cathy's bug with commHostListAck
                //Helper.AddG2SAttribute("deviceId", selectedClassId[cls], xNode);
            Helper.AddG2SAttribute("sessionId", egmSessionId.ToString(), xNode);
            Helper.AddG2SAttribute("sessionMore", "false", xNode);
            Helper.AddG2SAttribute("sessionRetry", "false", xNode);
            Helper.AddG2SAttribute("sessionType", "G2S_response", xNode);
            Helper.AddG2SElement(cmdAck, xNode);

            return xDoc.InnerXml;
        }

        private void addId(string cls, string id) {
            if (!classIds.ContainsKey(cls)) 
                classIds.Add(cls, new string[] { id });
            else {
                if (classIds[cls] == null) {
                    classIds[cls] = new string[] { id };
                }
                else {
                    string[] oldIds = classIds[cls];
                    string[] newIds = new string[oldIds.Length + 1];

                    int i = 0;
                    foreach (string oldId in oldIds)
                        newIds[i++] = oldId;
                    newIds[i] = id;
                    classIds[cls] = newIds;
                }
            }
        }

        /// <summary>
        /// Returns the eventText for the given eventCode.
        /// </summary>
        /// @Nic Herndon
        /// <param name="eventCode">eventCode</param>
        /// <returns>eventText</returns>
        private string eventText(string eventCode) {
            switch (eventCode) {
                #region adr event codes
                case "G2S_ADE001": return "Device Disabled by EGM";
                case "G2S_ADE002": return "Device Not Disabled by EGM";
                case "G2S_ADE003": return "Device Disabled by Host";
                case "G2S_ADE004": return "Device Not Disabled by Host";
                case "G2S_ADE005": return "Device Configuration Changed by Host";
                case "G2S_ADE006": return "Device Configuration Changed by Operator";
                case "G2S_ADE101": return "ADR Data Capture Created";
                case "G2S_ADE102": return "ADR Data Capture Deleted";
                case "G2S_ADE103": return "ADR Data Capture Available";
                case "G2S_ADE104": return "ADR Data Capture Aborted";
                #endregion
                #region g2sMessage event codes
                case "G2S_APE001": return "At Least One Syntax/Semantic Command Error";
                case "G2S_APE002": return "Invalid sessionId Received In Response";
                #endregion

                #region bonus event codes
                case "G2S_BNE001": return "Device Disabled by EGM";
                case "G2S_BNE002": return "Device Enabled by EGM";
                case "G2S_BNE003": return "Device Disabled by host";
                case "G2S_BNE004": return "Device Enabled by host";
                case "G2S_BNE005": return "Device Configuration Changed by Host";
                case "G2S_BNE006": return "Device Configuration Changed by Operator";
                case "G2S_BNE007": return "EGM Locked by Host";
                case "G2S_BNE008": return "EGM Unlocked by Host";
                case "G2S_BNE101": return "Bonus Period Started";
                case "G2S_BNE102": return "Bonus Period Ended";
                case "G2S_BNE103": return "Bonus Award Pending";
                case "G2S_BNE104": return "Bonus Award Paid";
                case "G2S_BNE105": return "Bonus Award Failed";
                case "G2S_BNE106": return "Bonus Award Canceled";
                case "G2S_BNE107": return "Bonus Award Acknowledged";
                case "G2S_BNE108": return "Bonus Host Communications Lost";
                case "G2S_BNE109": return "Bonus Host Communications Restored";
                case "IGT_BNE001": return "MJT Bonus Mode Started";
                case "IGT_BNE002": return "Reserved";
                case "IGT_BNE003": return "Display Limit Exceeded";
                case "IGT_BNE004": return "WM Limit Exceeded";
                case "IGT_BNE005": return "Partial Bonus Awarded";
                case "IGT_BNE100": return "External Bonus Game Mode Entered";
                case "IGT_BNE101": return "External Bonus Game Mode Exited";
                #endregion
                #region cabinet event codes
                case "G2S_CBE001": return "EGM Disabled Cabinet";
                case "G2S_CBE002": return "EGM Enabled Cabinet";
                case "G2S_CBE003": return "Host Disabled Cabinet";
                case "G2S_CBE004": return "Host Enabled Cabinet";
                case "G2S_CBE005": return "Host Changed Cabinet Config";
                case "G2S_CBE006": return "Operator Changed Cabinet Config";
                case "G2S_CBE009": return "Host Locked Cabinet";
                case "G2S_CBE010": return "Host Unlocked Cabinet";
                case "G2S_CBE101": return "Host Disabled Game Play";
                case "G2S_CBE102": return "Host Enabled Game Play";
                case "G2S_CBE103": return "Host Disabled Money In";
                case "G2S_CBE104": return "Host Enabled Money In";
                case "G2S_CBE105": return "Host Disabled Money Out";
                case "G2S_CBE106": return "Host Enabled Money Out";
                case "G2S_CBE201": return "Comms Issue EGM Disabled";
                case "G2S_CBE202": return "EGM Disabled - Operator Menu";
                case "G2S_CBE203": return "Device Failure Disabled EGM";
                case "G2S_CBE204": return "Host Command Disabled EGM";
                case "G2S_CBE205": return "EGM Enabled and Playable";
                case "G2S_CBE206": return "Operator Menu Activated";
                case "G2S_CBE207": return "Demo Mode Activated";
                case "G2S_CBE208": return "Meters/Audit Mode Initiated";
                case "G2S_CBE209": return "EGM Locked - Operator Menu";
                case "G2S_CBE210": return "Device Action Locked EGM";
                case "G2S_CBE211": return "Host Action Locked EGM";
                case "G2S_CBE301": return "Service Lamp On";
                case "G2S_CBE302": return "Service Lamp Off";
                case "G2S_CBE303": return "Logic Door Open";
                case "G2S_CBE304": return "Logic Door Closed";
                case "G2S_CBE305": return "Auxiliary Door Open";
                case "G2S_CBE306": return "Auxiliary Door Closed";
                case "G2S_CBE307": return "Cabinet Door Open";
                case "G2S_CBE308": return "Cabinet Door Closed";
                case "G2S_CBE309": return "General Cabinet Tilt";
                case "G2S_CBE310": return "Video Display Error";
                case "G2S_CBE311": return "NVM Failure";
                case "G2S_CBE312": return "General Memory Failure";
                case "G2S_CBE313": return "Cabinet Tilt Cleared";
                case "G2S_CBE314": return "Game Combo Activated";
                case "G2S_CBE315": return "Date/Time Changed";
                case "G2S_CBE316": return "Cash-Out Button Pressed";
                case "G2S_CBE317": return "Power Off - Logic Door Open";
                case "G2S_CBE318": return "Power Off - Auxiliary Door Open";
                case "G2S_CBE319": return "Power Off - Cabinet Door Open";
                case "G2S_CBE320": return "Operator Reset Cabinet";
                case "G2S_CBE321": return "Life-To-Date Meters Reset";
                case "G2S_CBE322": return "NVM Cleared";
                case "G2S_CBE323": return "Backup Battery Low";
                case "G2S_CBE324": return "EGM Power Lost";
                case "G2S_CBE325": return "EGM Power Up";
                case "G2S_CBE326": return "Hard Meters Disconnected";
                case "G2S_CBE327": return "Hard Meters Reconnected";
                case "G2S_CBE401": return "Cabinet Reset Started";
                case "G2S_CBE402": return "Remote Cabinet Reset";
                case "GTK_CBE001": return "Host Sets Operating Hours";
                case "GTK_CBE002": return "EGM Sets Operating Hours";
                case "GTK_CBE003": return "Operating Hours Expired";
                case "GTK_CBE004": return "Operating Hours Enabled";
                case "GTK_CBE005": return "Master Reset Pending";
                case "GTK_CBE006": return "Master Reset Authorized";
                case "GTK_CBE007": return "Master Reset Started";
                case "GTK_CBE008": return "Master Reset Aborted";
                case "GTK_CBE009": return "Master Reset Cancelled";
                case "GTK_CBE010": return "Master Reset Waiting for Authorization";
                case "GTK_CBE011": return "Host Authorization Received";
                case "GTK_CBE012": return "Master Reset Time-Out";
                #endregion 
                #region central event condes
                case "G2S_CLE001": return "Device Disabled by EGM";
                case "G2S_CLE002": return "Device Not Disabled by EGM";
                case "G2S_CLE003": return "Device Disabled by Host";
                case "G2S_CLE004": return "Device Not Disabled by Host";
                case "G2S_CLE005": return "Device Configuration changed by Host";
                case "G2S_CLE006": return "Device Configuration changed by Operator";
                case "G2S_CLE101": return "Central Device Outcome Requested";
                case "G2S_CLE102": return "Central Device Outcome Fault";
                case "G2S_CLE103": return "Central Device Outcome Received";
                case "G2S_CLE104": return "Central Device Outcome Committed";
                #endregion
                #region coinAcceptor event codes
                case "G2S_CAE001": return "Device Disabled by EGM";
                case "G2S_CAE002": return "Device Enabled by EGM";
                case "G2S_CAE003": return "Device Disabled by Host";
                case "G2S_CAE004": return "Device Enabled by Host";
                case "G2S_CAE005": return "Device Configuration Changed by Host";
                case "G2S_CAE006": return "Device Configuration Changed by Operator";
                case "G2S_CAE099": return "Device Faults Cleared";
                case "G2S_CAE101": return "Acceptor Jammed";
                case "G2S_CAE102": return "Acceptor Fault";
                case "G2S_CAE103": return "Diverter Fault";
                case "G2S_CAE104": return "Coin Acceptor Lockout Malfunction";
                case "G2S_CAE105": return "Inappropriate Coin Not Returned";
                case "G2S_CAE106": return "Coin In Limit Reached";
                case "G2S_CAE107": return "Drop Door Opened";
                case "G2S_CAE108": return "Drop Door Closed";
                case "G2S_CAE109": return "Coins Accepted";
                case "G2S_CAE901": return "Device Disconnected";
                case "G2S_CAE902": return "Device Connected";
                case "G2S_CAE903": return "Device Firmware Fault";
                case "G2S_CAE904": return "Device Mechanical Fault";
                case "G2S_CAE905": return "Device Optical Fault";
                case "G2S_CAE906": return "Device Component Fault";
                case "G2S_CAE907": return "Device Non-Volatile Memory Fault";
                case "G2S_CAE908": return "Illegal Activity Detected";
                #endregion
                #region commConfig event codes
                case "G2S_CCE001": return "commConfig Disabled by EGM";
                case "G2S_CCE002": return "commConfig Enabled by EGM";
                case "G2S_CCE003": return "commConfig Changed by Host";
                case "G2S_CCE004": return "commConfig Changed by Operator";
                case "G2S_CCE101": return "commConfig Entered Configuration Mode";
                case "G2S_CCE102": return "commConfig Exited Configuration Mode";
                case "G2S_CCE103": return "commConfig Configuration Change Pending";
                case "G2S_CCE104": return "commConfig Configuration Authorized by Host";
                case "G2S_CCE105": return "commConfig Configuration Cancelled";
                case "G2S_CCE106": return "commConfig Configuration Changes Applied";
                case "G2S_CCE107": return "commConfig Configuration Aborted";
                case "G2S_CCE108": return "commConfig Error";
                case "G2S_CCE109": return "commConfig Configuration Waiting on Authorization";
                case "G2S_CCE110": return "commConfig Configuration Change Authorization Timeout";
                #endregion
                #region communications event codes
                case "G2S_CME001": return "Comms Disabled by EGM";
                case "G2S_CME002": return "Comms Enabled by EGM";
                case "G2S_CME003": return "Comms Disabled by Host";
                case "G2S_CME004": return "Comms Enabled by Host";
                case "G2S_CME005": return "Comms Configuration Change by Host";
                case "G2S_CME006": return "Comms Configuration Change by EGM";
                case "G2S_CME099": return "Comms All Faults Cleared";
                case "G2S_CME100": return "Comms Established";
                case "G2S_CME101": return "Comms Not Established";
                case "G2S_CME102": return "Comms Outbound Overflow";
                case "G2S_CME103": return "Comms Outbound Overflow Cleared";
                case "G2S_CME104": return "Comms Inbound Overflow";
                case "G2S_CME105": return "Comms Inbound Overflow Cleared";
                case "G2S_CME110": return "Join Multicast Group";
                case "G2S_CME111": return "Leave Multicast Group";
                case "G2S_CME112": return "Multicast Message Error";
                case "G2S_CME113": return "Security Parameters Updated";
                case "G2S_CME120": return "Comms Host Unreachable";
                case "G2S_CME121": return "Comms Transport Up";
                case "G2S_CME122": return "Comms Transport Down";
                #endregion
                #region download event codes
                case "G2S_DLE001": return "Device Disabled by EGM";
                case "G2S_DLE002": return "Device Enabled by EGM";
                case "G2S_DLE003": return "Device Disabled by Host";
                case "G2S_DLE004": return "Device Enabled by Host";
                case "G2S_DLE005": return "Device Configuration Changed by Host";
                case "G2S_DLE006": return "Device Configuration Changed at EGM";
                case "G2S_DLE007": return "EGM Locked by Device";
                case "G2S_DLE008": return "EGM Unlocked by Device";
                case "G2S_DLE101": return "Package Added";
                case "G2S_DLE102": return "Package Download Initiated";
                case "G2S_DLE103": return "Package Download Refused";
                case "G2S_DLE104": return "Insufficient Storage for Package Download";
                case "G2S_DLE105": return "Package Download in Progress";
                case "G2S_DLE106": return "Package Download Complete";
                case "G2S_DLE107": return "Package Download Aborted";
                case "G2S_DLE108": return "Package Passed Validation";
                case "G2S_DLE109": return "Package Failed Validation";
                case "G2S_DLE110": return "Package Created";
                case "G2S_DLE120": return "Package Upload Requested";
                case "G2S_DLE121": return "Package Upload Initiated";
                case "G2S_DLE122": return "Package Upload Refused";
                case "G2S_DLE123": return "Package Upload in Progress";
                case "G2S_DLE124": return "Package Upload Complete";
                case "G2S_DLE125": return "Package Upload Aborted";
                case "G2S_DLE140": return "Package Deleted";
                case "G2S_DLE201": return "Script Set";
                case "G2S_DLE202": return "Script Authorization Enabled by Host";
                case "G2S_DLE203": return "Script Authorization Disabled by Host";
                case "G2S_DLE204": return "Script Time Started";
                case "G2S_DLE205": return "Script Time Ended";
                case "G2S_DLE206": return "Script EGM Disable Started";
                case "G2S_DLE207": return "Script Waiting on Authorization";
                case "G2S_DLE208": return "Script Waiting on Operator Initiation";
                case "G2S_DLE209": return "Script Initiated, Commands Executing";
                case "G2S_DLE210": return "Script Command Execution In Progress";
                case "G2S_DLE211": return "Script Completed";
                case "G2S_DLE212": return "Script Error";
                case "G2S_DLE213": return "Script Cancelled";
                case "G2S_DLE301": return "Module Added";
                case "G2S_DLE302": return "Module Deleted";
                case "G2S_DLE303": return "Module Enabled";
                case "G2S_DLE304": return "Module Disabled";
                case "G2S_DLE305": return "Module Error";
                #endregion
                #region eventHandler event codes
                case "G2S_EHE001": return "Event Handler Disabled by EGM";
                case "G2S_EHE002": return "Event Handler Enabled by EGM";
                case "G2S_EHE003": return "Event Handler Disabled by Host";
                case "G2S_EHE004": return "Event Handler Enabled by Host";
                case "G2S_EHE005": return "Event Handler Configuration Changed by Host";
                case "G2S_EHE006": return "Event Handler Configuration Changed by Operator";
                case "G2S_EHE101": return "Event Subscription Changed";
                case "G2S_EHE102": return "Event Handler Queue Overflow";
                case "G2S_EHE103": return "Event Handler Queue Overflow Cleared";
                #endregion
                #region informedPlayer event codes
                case "G2S_IPE001": return "Device Disabled by EGM";
                case "G2S_IPE002": return "Device Not Disabled by EGM";
                case "G2S_IPE003": return "Device Disabled by Host";
                case "G2S_IPE004": return "Device Not Disabled by Host";
                case "G2S_IPE005": return "Device Configuration Changed by Host";
                case "G2S_IPE006": return "Device Configuration Changed by Operator";
                case "G2S_IPE100": return "Money-In Disabled";
                case "G2S_IPE101": return "Money-In Enabled";
                case "G2S_IPE102": return "Game-Play Disabled";
                case "G2S_IPE103": return "Game-Play Enabled";
                case "G2S_IPE104": return "Session Limit Changed";
                case "G2S_IPE107": return "Security Key Changed";
                case "G2S_IPE108": return "Informed Player Game Delay Started";
                case "G2S_IPE109": return "Informed Player Game Delay End";
                case "G2S_IPE110": return "Informed Player Host Communications Lost";
                case "G2S_IPE111": return "Informed Player Host Communications Restored";
                case "G2S_IPE112": return "Informed Player Session Start";
                case "G2S_IPE113": return "Informed Player Session Update";
                case "G2S_IPE114": return "Informed Player Session End";
                #endregion
                #region gamePlay event codes
                case "G2S_GPE001": return "Device Disabled by EGM";
                case "G2S_GPE002": return "Device Enabled by EGM";
                case "G2S_GPE003": return "Device Disabled by Host";
                case "G2S_GPE004": return "Device Enabled by Host";
                case "G2S_GPE005": return "Device Configuration Changed by Host";
                case "G2S_GPE006": return "Device Configuration Changed at EGM";
                case "G2S_GPE099": return "Device Tilts Cleared";
                case "G2S_GPE101": return "Primary Game Escrow";
                case "G2S_GPE102": return "Primary Game Failed";
                case "G2S_GPE103": return "Primary Game Started";
                case "G2S_GPE104": return "Wager Changed";
                case "G2S_GPE105": return "Primary Game Ended";
                case "G2S_GPE106": return "Secondary Game Choice";
                case "G2S_GPE107": return "Secondary Game Escrow";
                case "G2S_GPE108": return "Secondary Game Failed";
                case "G2S_GPE109": return "Secondary Game Started";
                case "G2S_GPE110": return "Secondary Game Ended";
                case "G2S_GPE111": return "Game Result";
                case "G2S_GPE112": return "Game Ended";
                case "G2S_GPE113": return "Game Idle";
                case "G2S_GPE201": return "Active Denominations Changed";
                case "G2S_GPE202": return "Device Tilt";
                case "IGT_GPE101": return "Initial Outcome Logged";
                case "IGT_GPE102": return "Initial Outcome Updated";
                case "IGT_GPE103": return "Final Outcome Logged";
                #endregion
                #region gameConfig event codes
                case "GTK_GCE001": return "gameConfig Disabled by EGM";
                case "GTK_GCE002": return "gameConfig Enabled by EGM";
                case "GTK_GCE003": return "gameConfig Configuration Changed by Host";
                case "GTK_GCE004": return "gameConfig Configuration Changed by Operator";
                case "GTK_GCE100": return "Game Configuration Changed by Host";
                case "GTK_GCE101": return "Game Entered Configuration Mode";
                case "GTK_GCE102": return "Game Exited Configuration Mode";
                case "GTK_GCE103": return "Game Configuration Change Pending";
                case "GTK_GCE104": return "Game Configuration Authorized by Host";
                case "GTK_GCE105": return "Game Configuration Cancelled";
                case "GTK_GCE106": return "Game Configuration Change Applied";
                case "GTK_GCE107": return "Game Configuration Aborted";
                case "GTK_GCE108": return "Game Configuration Error";
                case "GTK_GCE109": return "Game Configuration Waiting on Authorization";
                case "GTK_GCE110": return "Game Configuration Changed Authorization Timeout";
                #endregion
                #region gameSet event codes
                case "IGT_GSE100": return "gameSet Configuration Change Pending";
                case "IGT_GSE101": return "gameSet Configuration Change Authorized by Host";
                case "IGT_GSE102": return "gameSet Configuration Change Cancelled";
                case "IGT_GSE103": return "gameSet Configuration Change Applied";
                case "IGT_GSE104": return "gameSet Configuration Change Aborted";
                case "IGT_GSE105": return "gameSet Configuration Change Error";
                case "IGT_GSE106": return "gameSet Configuration Change Waiting on Authorization";
                case "IGT_GSE107": return "gameSet Configuration Change Authorization Timeout";
                #endregion
                #region gat event codes
                case "G2S_GAE005": return "Device Configuration Changed by Host";
                case "G2S_GAE006": return "Device Configuration Changed by Operator";
                case "G2S_GAE101": return "Verification Queued";
                case "G2S_GAE102": return "Verification Started";
                case "G2S_GAE103": return "Verification Complete";
                case "G2S_GAE104": return "Verification Error";
                case "G2S_GAE105": return "Verification Result Acknowledged and Passed";
                case "G2S_GAE106": return "Verification Result Acknowledged and Failed";
                case "G2S_GAE107": return "Special Function Executed";
                #endregion
                #region handpay event codes
                case "G2S_JPE001": return "Handpays Disabled by EGM";
                case "G2S_JPE002": return "Handpays Enabled by EGM";
                case "G2S_JPE003": return "Handpays Disabled by Host";
                case "G2S_JPE004": return "Handpays Enabled by Host";
                case "G2S_JPE005": return "Handpay Configuration Changed by Host";
                case "G2S_JPE006": return "Handpay Configuration Changed by Operator";
                case "G2S_JPE101": return "Handpay Pending";
                case "G2S_JPE102": return "Handpay Request Acknowledged";
                case "G2S_JPE103": return "Remote Key-Off Initiated";
                case "G2S_JPE104": return "Handpay Keyed Off";
                case "G2S_JPE105": return "Key-Off Acknowledged";
                case "G2S_JPE106": return "Cancelled-Credit Request Cancelled";
                #endregion
                #region hardware event codes
                case "G2S_HWE100": return "Hardware Device List Updated";
                #endregion
                #region hopper event codes
                case "G2S_HPE001": return "Device Disabled by EGM";
                case "G2S_HPE002": return "Device Enabled by EGM";
                case "G2S_HPE003": return "Device Disabled by Host";
                case "G2S_HPE004": return "Device Enabled by Host";
                case "G2S_HPE005": return "Device Configuration Changed by Host";
                case "G2S_HPE006": return "Device Configuration Changed by Operator";
                case "G2S_HPE099": return "Device Faults Cleared";
                case "G2S_HPE101": return "Hopper Empty";
                case "G2S_HPE102": return "Hopper Full";
                case "G2S_HPE103": return "Hopper Jammed";
                case "G2S_HPE104": return "Hopper Below High Water Mark";
                case "G2S_HPE105": return "Hopper Above High Water Mark";
                case "G2S_HPE106": return "Hopper Below Low Water Mark";
                case "G2S_HPE107": return "Hopper Above Low Water Mark";
                case "G2S_HPE108": return "Hopper Fault";
                case "G2S_HPE109": return "Extra Coins Paid";
                case "G2S_HPE110": return "Runaway Hopper";
                case "G2S_HPE111": return "Dispenser Door Opened";
                case "G2S_HPE112": return "Dispenser Door Closed";
                case "G2S_HPE113": return "Coins Dispensed";
                case "G2S_HPE901": return "Device Disconnected";
                case "G2S_HPE902": return "Device Connected";
                case "G2S_HPE903": return "Device Firmware Fault";
                case "G2S_HPE904": return "Device Mechanical Fault";
                case "G2S_HPE905": return "Device Optical Fault";
                case "G2S_HPE906": return "Device Component Fault";
                case "G2S_HPE907": return "Device Non-Volatile Memory Fault";
                case "G2S_HPE908": return "Illegal Activity Detected";
                #endregion
                #region idReader event codes
                case "G2S_IDE001": return "Device Disabled by EGM";
                case "G2S_IDE002": return "Device Enabled by EGM";
                case "G2S_IDE003": return "Device Disabled by Host";
                case "G2S_IDE004": return "ID Reader Enabled by Host";
                case "G2S_IDE005": return "Device Configuration Changed by Host";
                case "G2S_IDE006": return "Device Configuration Changed by Operator";
                case "G2S_IDE099": return "Device Faults Cleared";
                case "G2S_IDE101": return "Valid ID Presented";
                case "G2S_IDE102": return "Invalid ID Presented";
                case "G2S_IDE103": return "ID Cleared From Reader";
                case "G2S_IDE104": return "ID Validated Offline";
                case "G2S_IDE105": return "Unable To Validate Id Offline";
                case "G2S_IDE106": return "Validation Information Changed";
                case "G2S_IDE107": return "ID Validation Expired (ID Abandoned)";
                case "G2S_IDE108": return "Invalid Validation Information Received";
                case "G2S_IDE901": return "Device Disconnected";
                case "G2S_IDE902": return "Device Connected";
                case "G2S_IDE903": return "Device Firmware Failure";
                case "G2S_IDE904": return "Device Mechanical Failure";
                case "G2S_IDE905": return "Device Optical Failure";
                case "G2S_IDE906": return "Device Component Failure";
                case "G2S_IDE907": return "Device Non-Volatile Memory Failure";
                #endregion
                #region license event codes
                case "IGT_LSE001": return "Licensing Device Disabled by EGM";
                case "IGT_LSE002": return "Licensing Device Enabled by EGM";
                case "IGT_LSE003": return "Licensing Device Disabled by Host";
                case "IGT_LSE004": return "Licensing Device Enabled by Host";
                case "IGT_LSE005": return "Configuration Changed by Host";
                case "IGT_LSE006": return "Configuration Changed by Operator";
                case "IGT_LSE101": return "License Pending Verification";
                case "IGT_LSE102": return "License Verified";
                case "IGT_LSE103": return "License Failed Verification";
                case "IGT_LSE104": return "License Active";
                case "IGT_LSE105": return "License Expired";
                case "IGT_LSE106": return "License Released";
                case "IGT_LSE107": return "License Revoked";
                case "IGT_LSE108": return "License Pending Release";
                case "IGT_LSE109": return "Licensing Configuration Update Requested";
                case "IGT_LSE110": return "Licensing Configuration Updated";
                case "IGT_LSE111": return "Valid Security Data Obtained";
                case "IGT_LSE112": return "Invalid Security Data Obtained";
                case "IGT_LSE113": return "License Denied";
                case "IGT_LSE114": return "License Pending Response";
                case "IGT_LSE115": return "Local License List Updated";
                #endregion
                #region mediaDisplay event codes
                case "IGT_MDE001": return "MediaDisplay Disabled by EGM";
                case "IGT_MDE002": return "MediaDisplay Enabled By EGM";
                case "IGT_MDE003": return "MediaDisplay Disabled By Host";
                case "IGT_MDE004": return "MediaDisplay Enabled By Host";
                case "IGT_MDE005": return "MediaDisplay Configuration Changed By Host";
                case "IGT_MDE006": return "MediaDisplay Configuration Changed By Operator";
                case "IGT_MDE007": return "EGM Locked by MediaDisplay Host";
                case "IGT_MDE008": return "EGM Unlocked by MediaDisplay Host";
                case "IGT_MDE101": return "Content Pending";
                case "IGT_MDE102": return "Content Loaded";
                case "IGT_MDE103": return "Content Executing";
                case "IGT_MDE104": return "Content Released";
                case "IGT_MDE105": return "Content Error";
                case "IGT_MDE106": return "MediaDisplay Shown";
                case "IGT_MDE107": return "MediaDisplay Hidden";
                case "IGT_MDE108": return "EGM Local MediaDisplay Interface Open";
                case "IGT_MDE109": return "EGM Local MediaDisplay Interface Closed";
                case "IGT_MDE110": return "EGM Local MediaDisplay Interface Failure";
                #endregion
                #region meters event codes
                case "G2S_MTE100": return "Meter Subscription Set";
                case "G2S_MTE101": return "Meter Subscription Cleared";
                #endregion
                #region mystery event codes
                case "G2S_MPE001": return "Device Disabled by EGM";
                case "G2S_MPE002": return "Device Not Disabled by EGM";
                case "G2S_MPE003": return "Device Disabled by Host";
                case "G2S_MPE004": return "Device Not Disabled by Host";
                case "G2S_MPE005": return "Device Configuration Changed by Host";
                case "G2S_MPE006": return "Device Configuration Changed by Operator";
                case "G2S_MPE009": return "Lock Requested by Host";
                case "G2S_MPE010": return "Lock Not Requested by Host";
                case "G2S_MPE100": return "Mystery Jackpot Money Wagered";
                case "G2S_MPE101": return "Game-Delay Period Started";
                case "G2S_MPE102": return "Game-Delay Period Ended";
                case "G2S_MPE103": return "Mystery Jackpot Award Pending";
                case "G2S_MPE104": return "Mystery Jackpot Awarded";
                case "G2S_MPE105": return "Mystery Jackpot Award Failed";
                case "G2S_MPE107": return "Mystery Jackpot Award Acknowledged";
                case "G2S_MPE108": return "Host Communications Lost";
                case "G2S_MPE109": return "Host Communications Restored";
                #endregion
                #region noteAcceptor event codes
                case "G2S_NAE001": return "Device Disabled by EGM";
                case "G2S_NAE002": return "Device Enabled by EGM";
                case "G2S_NAE003": return "Device Disabled by Host";
                case "G2S_NAE004": return "Device Enabled by Host";
                case "G2S_NAE005": return "Device Configuration Changed by Host";
                case "G2S_NAE006": return "Device Configuration Changed by Operator";
                case "G2S_NAE099": return "Device Faults Cleared";
                case "G2S_NAE101": return "Acceptor Jammed";
                case "G2S_NAE102": return "Acceptor Fault";
                case "G2S_NAE103": return "Stacker Removed";
                case "G2S_NAE104": return "Stacker Inserted";
                case "G2S_NAE105": return "Stacker Full";
                case "G2S_NAE106": return "Stacker Jammed";
                case "G2S_NAE107": return "Stacker Fault";
                case "G2S_NAE108": return "Note Returned";
                case "G2S_NAE109": return "Voucher Returned";
                case "G2S_NAE110": return "Note or Voucher Rejected";
                case "G2S_NAE111": return "Validator Totals Reset";
                case "G2S_NAE112": return "Stacker Door Opened";
                case "G2S_NAE113": return "Stacker Door Closed";
                case "G2S_NAE114": return "Note Stacked";
                case "G2S_NAE115": return "Voucher Stacked";
                case "G2S_NAE116": return "Note In Escrow";
                case "G2S_NAE117": return "Stacker Nearly Full";
                case "G2S_NAE901": return "Device Disconnected";
                case "G2S_NAE902": return "Device Connected";
                case "G2S_NAE903": return "Device Firmware Fault";
                case "G2S_NAE904": return "Device Mechanical Fault";
                case "G2S_NAE905": return "Device Optical Fault";
                case "G2S_NAE906": return "Device Component Fault";
                case "G2S_NAE907": return "Device Non-Volatile Memory Fault";
                case "G2S_NAE908": return "Illegal Activity Detected";
                case "GTK_NAE201": return "Note Redemption Requested";
                case "GTK_NAE202": return "Note Authorized";
                case "GTK_NAE203": return "Note Redeemed";
                case "GTK_NAE204": return "Note Rejected";
                case "GTK_NAE205": return "Note Commit Command Acknowledged";
                case "GTK_NAE206": return "Meter Synchronization Failure";
                #endregion
                #region optionConfig event codes
                case "G2S_OCE001": return "optionConfig Disabled by EGM";
                case "G2S_OCE002": return "optionConfig Enabled by EGM";
                case "G2S_OCE003": return "optionConfig Configuration Changed by Host";
                case "G2S_OCE004": return "optionConfig Configuration Changed by Operator";
                case "G2S_OCE101": return "optionConfig Entered Configuration Mode";
                case "G2S_OCE102": return "optionConfig Exited Configuration Mode";
                case "G2S_OCE103": return "optionConfig Configuration Change Pending";
                case "G2S_OCE104": return "optionConfig Configuration Authorized by Host";
                case "G2S_OCE105": return "optionConfig Configuration Cancelled";
                case "G2S_OCE106": return "optionConfig Configuration Change Applied";
                case "G2S_OCE107": return "optionConfig Configuration Aborted";
                case "G2S_OCE108": return "optionConfig Error";
                case "G2S_OCE109": return "optionConfig Configuration Waiting on Authorization";
                case "G2S_OCE110": return "optionConfig Configuration Change Authorization Timeout";
                #endregion
                #region player event codes
                case "G2S_PRE001": return "Player Device Disabled by EGM";
                case "G2S_PRE002": return "Player Device Enabled by EGM";
                case "G2S_PRE003": return "Player Device Disabled by Host";
                case "G2S_PRE004": return "Player Device Enabled by Host";
                case "G2S_PRE005": return "Player Device Configuration Changed by Host";
                case "G2S_PRE006": return "Player Device Configuration Changed by Operator";
                case "G2S_PRE100": return "Session Started";
                case "G2S_PRE101": return "Interval Rating";
                case "G2S_PRE102": return "Hot Player Threshold Reached";
                case "G2S_PRE103": return "Session Ended";
                case "G2S_PRE104": return "Session End Acknowledged";
                case "G2S_PRE105": return "RPN Processing Failure";
                case "G2S_PRE106": return "Generic Countdown Override Set";
                case "G2S_PRE107": return "Generic Countdown Override Activated";
                case "G2S_PRE108": return "Player Override Set";
                case "G2S_PRE109": return "Player Override Activated";
                case "G2S_PRE110": return "Base Countdown Activated";
                case "G2S_PRE111": return "Player Carryover Set";
                case "G2S_PRE112": return "Player Point Balance Set";
                case "G2S_PRE113": return "Host Points Set";
                case "G2S_PRE114": return "Session Updated";
                case "G2S_PRE115": return "Un-Carded Hot Player Level 0";
                case "G2S_PRE116": return "Un-Carded Hot Player Level 1";
                case "G2S_PRE117": return "Un-Carded Hot Player Level 2";
                case "G2S_PRE118": return "Un-Carded Hot Player Level 3";
                case "G2S_PRE119": return "Un-Carded Hot Player Level 4";
                case "G2S_PRE120": return "Un-Carded Hot Player Level 5";
                #endregion
                #region playerContext event codes
                case "IGT_PCE001": return "playerContext Device Disabled by EGM";
                case "IGT_PCE002": return "playerContext Device Enabled by EGM";
                case "IGT_PCE003": return "playerContext Device Disabled by Host";
                case "IGT_PCE004": return "playerContext Device Enabled by Host";
                case "IGT_PCE005": return "Configuration Changed by Host";
                case "IGT_PCE006": return "Configuration Changed by Operator";
                case "IGT_PCE101": return "Player Id Pending Creation";
                case "IGT_PCE102": return "Player Id Created";
                case "IGT_PCE103": return "Player Context Updated";
                case "IGT_PCE104": return "Player Context Locked";
                case "IGT_PCE105": return "Player Context Unlocked";
                case "IGT_PCE106": return "Application Data Updated";
                case "IGT_PCE107": return "Player Context Force Unlock";
                case "IGT_PCE108": return "Player Context Force Unlock All";
                case "IGT_PCE109": return "Player Ticket Pending Reprint";
                case "IGT_PCE110": return "Player Ticket Reprint Complete";
                case "IGT_PCE111": return "Request Player Context Updates";
                case "IGT_PCE112": return "Cancel Player Context Updates";
                case "IGT_PCE113": return "Game Exit";
                case "IGT_PCE114": return "Related Device Structure Changed";
                case "IGT_PCE115": return "Player Context Host Communications Lost";
                case "IGT_PCE116": return "Player Context Host Communications Restored";
                case "IGT_PCE117": return "Player Context Transaction Error";
                case "IGT_PCE118": return "Invalid applicationData Format";
                case "IGT_PCE119": return "Invalid playerContextData Format";
                case "IGT_PCE120": return "Heartbeat Timer Timed Out"; 
                #endregion
                #region printer event codes
                case "G2S_PTE001": return "Printer Disabled by EGM";
                case "G2S_PTE002": return "Printer Enabled by EGM";
                case "G2S_PTE003": return "Printer Disabled by Host";
                case "G2S_PTE004": return "Printer Enabled by Host";
                case "G2S_PTE005": return "Printer Configuration Changed by Host";
                case "G2S_PTE006": return "Printer Configuration Changed by Operator";
                case "G2S_PTE099": return "All Device Faults Cleared";
                case "G2S_PTE101": return "Print Transfer Failed";
                case "G2S_PTE102": return "Print Completed";
                case "G2S_PTE103": return "Print Failed";
                case "G2S_PTE201": return "Printer Chassis Opened";
                case "G2S_PTE202": return "Printer Chassis Closed";
                case "G2S_PTE203": return "Print Head Opened";
                case "G2S_PTE204": return "Print Head Closed";
                case "G2S_PTE205": return "Paper Jam";
                case "G2S_PTE206": return "Paper Low";
                case "G2S_PTE207": return "Paper Empty";
                case "G2S_PTE901": return "Device Disconnected";
                case "G2S_PTE902": return "Device Connected";
                case "G2S_PTE903": return "Device Firmware Failure";
                case "G2S_PTE904": return "Device Mechanical Failure";
                case "G2S_PTE905": return "Device Optical Failure";
                case "G2S_PTE906": return "Device Component Failure";
                case "G2S_PTE907": return "Device Non-Volatile Memory Failure";
                case "G2S_PTE908": return "Illegal Activity Detected";
                #endregion
                #region progressive event codes
                case "G2S_PGE001": return "Progressive Disabled by EGM";
                case "G2S_PGE002": return "Progressive Enabled by EGM";
                case "G2S_PGE003": return "Progressive Disabled by Host";
                case "G2S_PGE004": return "Progressive Enabled by Host";
                case "G2S_PGE005": return "Progressive Configuration Changed by Host";
                case "G2S_PGE006": return "Progressive Configuration Changed by Operator";
                case "G2S_PGE009": return "EGM Locked by Progressive Host";
                case "G2S_PGE010": return "EGM Unlocked by Progressive Host";
                case "G2S_PGE101": return "Progressive Money Wagered";
                case "G2S_PGE102": return "Progressive Hit";
                case "G2S_PGE103": return "Progressive Hit Ack";
                case "G2S_PGE104": return "Progressive Committed";
                case "G2S_PGE105": return "Progressive Win Acknowledged/Closed";
                case "G2S_PGE106": return "Progressive Failed";
                #endregion
                #region spc event codes
                case "G2S_SPE001": return "Device Disabled by EGM";
                case "G2S_SPE002": return "Device Not Disabled by EGM";
                case "G2S_SPE003": return "Device Disabled by Host";
                case "G2S_SPE004": return "Device Not Disabled by Host";
                case "G2S_SPE005": return "Device Configuration Changed by Host";
                case "G2S_SPE006": return "Device Configuration Changed by Operator";
                case "G2S_SPE101": return "Level Initiated";
                case "G2S_SPE102": return "Level Adjusted";
                case "G2S_SPE103": return "Level Update";
                case "G2S_SPE104": return "Level Hit";
                case "G2S_SPE105": return "Level Reset";
                case "G2S_SPE106": return "Level Reset Acknowledged";
                //remoteSPCExtenstion events
                case "IGT_SPE100": return "Adjustment Pending";
                case "IGT_SPE101": return "Adjustment Applied";
                case "IGT_SPE102": return "Adjustment Committed";
                case "IGT_SPE103": return "Adjustment Failed";
                #endregion
                #region tournament event codes
                case "IGT_TRE005": return "Tournament configuration changed by host";
                case "IGT_TRE006": return "Tournament configuration changed by operator";
                case "IGT_TRE100": return "Tournament Mode Enabled";
                case "IGT_TRE101": return "Tournament Mode Not-Enabled";
                case "IGT_TRE102": return "Tournament Session Started";
                case "IGT_TRE103": return "Tournament Session Cancelled";
                case "IGT_TRE104": return "Tournament Session Completed";
                case "IGT_TRE105": return "Tournament Session Closed";
                case "IGT_TRE106": return "Tournament Game Started";
                case "IGT_TRE107": return "Tournament Game Ended";
                case "IGT_TRE108": return "Tournament Error";
                #endregion
                #region voucher event codes
                case "G2S_VCE001": return "Vouchers Disabled by EGM";
                case "G2S_VCE002": return "Vouchers Enabled by EGM";
                case "G2S_VCE003": return "Vouchers Disabled by Host";
                case "G2S_VCE004": return "Vouchers Enabled by Host";
                case "G2S_VCE005": return "Voucher Configuration Changed by Host";
                case "G2S_VCE006": return "Voucher Configuration Changed by Operator";
                case "G2S_VCE009": return "EGM Locked by Voucher Host";
                case "G2S_VCE010": return "EGM Unlocked by Voucher Host";
                case "G2S_VCE101": return "Validation ID Data Expired";
                case "G2S_VCE102": return "Validation ID Data Updated";
                case "G2S_VCE103": return "Voucher Issued";
                case "G2S_VCE105": return "Voucher Issue Command Acknowledged";
                case "G2S_VCE106": return "Voucher Redemption Requested";
                case "G2S_VCE107": return "Voucher Authorized";
                case "G2S_VCE108": return "Voucher Redeemed";
                case "G2S_VCE109": return "Voucher Rejected";
                case "G2S_VCE111": return "Voucher Commit Command Acknowledged";
                case "G2S_VCE112": return "Validation System Offline";
                case "G2S_VCE113": return "Validation System Not Offline";
                #endregion
                #region wat event codes
                case "G2S_WTE001": return "WAT Disabled by EGM";
                case "G2S_WTE002": return "WAT Enabled by EGM";
                case "G2S_WTE003": return "WAT Disabled by Host";
                case "G2S_WTE004": return "WAT Enabled by Host";
                case "G2S_WTE005": return "WAT Configuration Changed by Host";
                case "G2S_WTE006": return "WAT Configuration Changed by Operator";
                case "G2S_WTE009": return "EGM locked by WAT Host";
                case "G2S_WTE010": return "EGM Unlocked by WAT Host";
                case "G2S_WTE101": return "WAT Cash-Out to Host Disabled";
                case "G2S_WTE102": return "WAT Cash-Out to Host Enabled";
                case "G2S_WTE103": return "WAT Transfer Requested by Host";
                case "G2S_WTE104": return "WAT Transfer Cancel Requested by Host";
                case "G2S_WTE105": return "WAT Transfer Initiated";
                case "G2S_WTE106": return "WAT Transfer Authorized";
                case "G2S_WTE107": return "WAT Transfer Completed";
                case "G2S_WTE108": return "WAT Commit Command Acknowledged";
                case "G2S_WTE109": return "New Key Pair Established";
                case "G2S_WTE110": return "New Key Pair Failed – Invalid Key Value";
                    #endregion
            }
            return "";
        }

        public void g2sAck(string errorCode, string errorText, int g2sAcks) {
            eCode = errorCode;
            eText = errorText;
            modifiedG2SAck = g2sAcks;
        }

        
        public void resendMessage(List<string> msgs) 
        {
            foreach (string msg in msgs) {
                List<string> cmd = new List<string>(),
                             cmdId = new List<string>();

                //string HTMLHeader = msg.Substring(0, msg.IndexOf("<"));

                XmlDocument SOAPEnvelope = new XmlDocument();
                SOAPEnvelope.LoadXml(msg);

                XmlDocument G2SMessage = new XmlDocument();
                G2SMessage.LoadXml(SOAPEnvelope.GetElementsByTagName("g2sRequest")[1].InnerText);

                //string sessionId = (++hostSessionId).ToString(),
                string sessionId = G2SMessage.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes[0].Attributes["g2s:sessionId"].Value,
                       dateTime = DateTime.UtcNow.ToString(dateTimeFormat);

                G2SMessage.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].Attributes["g2s:dateTimeSent"].Value = dateTime;
                foreach (XmlNode cls in G2SMessage.GetElementsByTagName("g2sBody", "http://www.gamingstandards.com/g2s/schemas/v1.0.3")[0].ChildNodes)
                {
                    cls.Attributes["g2s:dateTime"].Value = dateTime;
                    cls.Attributes["g2s:commandId"].Value = (++hostCommandId[egmId]).ToString();
                    //cls.Attributes["g2s:sessionId"].Value = sessionId;

                    cmd.Add(cls.Name.Replace("g2s:", "").Replace("igtMediaDisplay:", "").Replace("igtPC:", "") + "." + cls.ChildNodes[0].Name.Replace("g2s:", "").Replace("igtMediaDisplay:", "").Replace("igtPC:", ""));
                    cmdId.Add(cls.Attributes["g2s:commandId"].Value);
                }

                //SOAPEnvelope.GetElementsByTagName("g2sRequest")[1].InnerText = G2SMessage.OuterXml.Replace("<", "&lt;").Replace(">", "&gt;");
                SOAPEnvelope.GetElementsByTagName("g2sRequest")[1].InnerText = G2SMessage.OuterXml;

                //int start = HTMLHeader.IndexOf(" ", HTMLHeader.IndexOf("Content-Length:"));
                //int end = HTMLHeader.IndexOf("\r\n", start);
                //HTMLHeader = HTMLHeader.Substring(0, 116) + " " + SOAPEnvelope.OuterXml.Length + HTMLHeader.Substring(end);

                //string newMsg = HTMLHeader + SOAPEnvelope.OuterXml;

                for (int i = 0; i < cmd.Count; i++)
                    mainForm.addToG2SMessagesListView(egmId, cmd[i], cmdId[i], sessionId, "Sent", dateTime, SOAPEnvelope.OuterXml);

                //byte[] buffer = System.Text.Encoding.ASCII.GetBytes(SOAPEnvelope.OuterXml);
                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(SOAPEnvelope.OuterXml);
                clientRequest = (HttpWebRequest)WebRequest.Create(egmLocation[egmId]);
                clientRequest.Method = "POST";
                clientRequest.ContentType = "text/xml; charset=utf-8";
                clientRequest.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip, deflate");
                clientRequest.Headers.Add("SOAPAction", "http://G2S.gamingstandards.com/SendG2SMessage");
                clientRequest.ContentLength = buffer.Length;
                Stream reqStream = clientRequest.GetRequestStream();
                reqStream.Write(buffer, 0, buffer.Length);
                reqStream.Close();
                clientRequest.BeginGetResponse(new AsyncCallback(clientReceive), clientRequest);

                //cStream.Write(Encoding.ASCII.GetBytes(newMsg), 0, Encoding.ASCII.GetBytes(newMsg).Length);
                //cStream.Flush();
                /*if (mainForm.debug) {
                    using (StreamWriter w = File.AppendText("clientSendLog.txt")) {
                        w.WriteLine(newMsg);
                        w.Close();
                    }
                }*/
            }
        }
        /// <summary>
        /// Get the namespace prefix
        /// </summary>
        /// <param name="doc"></param>
        private void getG2SPrefix(XmlDocument doc)
        {
            Boolean nsFound = false;
            foreach (XmlAttribute attr in doc.DocumentElement.Attributes)
            {
                if (attr.Value.EndsWith("www.gamingstandards.com/g2s/schemas/v1.0.3"))
                {
                    g2sNS = attr.LocalName;
                    nsFound = true;
                    break;
                }
            }
            if (nsFound == false)
                g2sNS = "g2s";
        }
    }
}