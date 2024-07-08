using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Windows.Forms;
using System.IO;
using System.Web;
using System.Xml;

namespace WindowsApplication1 {
    class HttpServer : IDisposable {
        private MasterForm mainForm;                // stores the reference to the main form
        private Dictionary<string, string[]> commandsImplemented;   // (G2S class, (command1, command2, ...)) pairs of class names and host commands implemented
        private Dictionary<string, Host> host;              // (key,value) pairs of (IP address of the EGM, host reference)
        private HttpListener httpListener;                  // HTTP protocol listener

        /// <summary>
        /// Stores the references to the main form and to the commandsImplemented in the local variables.
        /// Creates a new host dictionary.
        /// Starts listening to the indicated port number if it can open it, otherwise sets all local variables to null
        /// and displays an error message.
        /// </summary>
        /// <param name="mainForm"></param>
        /// <param name="portNumber"></param>
        /// <param name="commandsImplemented"></param>
        public HttpServer(MasterForm mainForm, int portNumber, Dictionary<string, string[]> commandsImplemented)
        {
            this.mainForm = mainForm;
            this.commandsImplemented = commandsImplemented;
            host = new Dictionary<string, Host>();

            httpListener = new HttpListener();
            httpListener.Prefixes.Add("http://+:" + portNumber + "/");
            try {
                httpListener.Start();
                httpListener.BeginGetContext(new AsyncCallback(retrieveIncomingRequest), null);
            }
            catch (HttpListenerException) {
                mainForm = null;
                commandsImplemented = null;
                host = null;
                httpListener = null;
                MessageBox.Show("Could not open port " + portNumber.ToString() + ".  You need to run this program as Administrator.", "Test Script Runner", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                mainForm = null;
                commandsImplemented = null;
                host = null;
                httpListener = null;
                MessageBox.Show(ex.ToString(), "Test Script Runner", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        /// <summary>
        /// Destructor - stops listening on the indicated port and sets all local variables to null.
        /// </summary>
        public void Dispose() {
            try {
                mainForm = null;
                commandsImplemented = null;
                if (host != null) {
                    foreach (Host h in host.Values)
                        h.Dispose();
                    host.Clear();
                    host = null;
                }
                if (httpListener != null)
                {
                    httpListener.Stop();
                    httpListener = null;
                }
            }
            catch (ObjectDisposedException) { }
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Retrieves messages from EGM(s) and passes them to the host(s).
        /// </summary>
        private void retrieveIncomingRequest(IAsyncResult ar)
        {
            string ipAddress;
            HttpListenerContext httpListenerContext;
            //HttpListenerRequest httpRequest;
            //HttpListenerResponse httpResponse;
            try
            {
                httpListenerContext = httpListener.EndGetContext(ar);
                //httpRequest = httpListenerContext.Request;
                //httpResponse = httpListenerContext.Response;
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            catch (NullReferenceException)
            {
                return;
            }
            catch (Exception)
            {
                return;
            }

            ipAddress = httpListenerContext.Request.RemoteEndPoint.Address.ToString();

            if (!host.ContainsKey(ipAddress))
                host.Add(ipAddress, new Host(mainForm, ipAddress, commandsImplemented));


            StreamReader sr = new StreamReader(httpListenerContext.Request.InputStream);
            try
            {
                string msg = sr.ReadToEnd();
  
                if (msg.Contains("soap"))
                {
                    host[ipAddress].serverReceive(msg, httpListenerContext.Response);
                }
            }
            catch (Exception e)
            {
                if (mainForm != null && mainForm.g2sExceptionCheckBox.Checked)
                    mainForm.setPadText(e.ToString());
                sr.Close();
                return;
            }
            sr.Close();
            try
            {
                httpListener.BeginGetContext(new AsyncCallback(retrieveIncomingRequest), null);
            }
            catch (Exception e)
            {
                if (mainForm != null && mainForm.g2sExceptionCheckBox.Checked)
                    mainForm.setPadText(e.ToString());
                return;
            }
        }

        /// <summary>
        /// Retrieves messages from EGM(s) and passes them to the host(s).
        /// </summary>
        private void newRetrieveIncomingRequest(IAsyncResult ar) 
        {
            string ipAddress = "", hostId = "";
            HttpListenerContext httpListenerContext;
            HttpListenerRequest httpRequest;
            HttpListenerResponse httpResponse;
            try
            {
                httpListenerContext = httpListener.EndGetContext(ar);
                httpRequest = httpListenerContext.Request;
                httpResponse = httpListenerContext.Response;
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            catch (NullReferenceException)
            {
                return;
            }
            catch (Exception)
            {
                return;
            }

            // set websocket scheme(s)
            string scheme = null;
            if (httpRequest.Url.Scheme == "http")
                scheme = "ws";
            else if (httpRequest.Url.Scheme == "https")
                scheme = "wss";
            UriBuilder wsUri = new UriBuilder(httpRequest.Url.Authority){Scheme = scheme};

            //get egm and host ids
            System.Collections.Specialized.NameValueCollection queryDictionary = HttpUtility.ParseQueryString(httpRequest.Url.Query);
            hostId = queryDictionary.Get("HOSTID");
            string egmId = queryDictionary.Get("EGMID");

            if (httpRequest.RawUrl.Contains("gsaTransportOptions"))
            {
                if (mainForm.gsaTransportOptions)
                {
                    XmlWriterSettings settings = new XmlWriterSettings();
                    settings.Encoding = new UTF8Encoding(false);
                    settings.Indent = true;
                    settings.NewLineOnAttributes = true;
                    MemoryStream stream = new MemoryStream();
                    using (XmlWriter writer = XmlWriter.Create(stream, settings))
                    {
                        writer.WriteStartDocument();
                        writer.WriteStartElement("ws", "gsaTransportOptions", "http://www.gamingstandards.com/xpt/schemas/negotiation");
                        writer.WriteStartElement("ws", "gsaService", null);
                        writer.WriteAttributeString("ws", "gsaTransport", null, "webSocket");// Changed to capital S to work with UC.
                        writer.WriteAttributeString("ws", "gsaTransportVersion", null, "2.0");
                        writer.WriteAttributeString("ws", "gsaProtocol", null, "G2S");
                        writer.WriteAttributeString("ws", "gsaProtocolVersion", null, "3.0");
                        writer.WriteAttributeString("ws", "gsaEncoding", null, "xml-gzip");
                        writer.WriteAttributeString("ws", "gsaService", null, wsUri.ToString() + "g2s");
                        writer.WriteEndElement();
                        writer.WriteEndElement();
                        writer.WriteEndDocument();
                    }
                    string responseString = Encoding.UTF8.GetString(stream.ToArray());
                    byte[] buffer = stream.ToArray();
                    stream.Close();
                    stream.Dispose();
                    httpResponse.StatusCode = 200;
                    httpResponse.ContentType = "application/xml";
                    httpResponse.ContentLength64 = buffer.Length;
                    // Send trasport negotiation response
                    using (Stream output = httpResponse.OutputStream)
                    {
                        output.Write(buffer, 0, buffer.Length);
                    }
                }
                else
                {
                    //set response status code to 400 - bad request
                    //httpResponse.StatusCode = (int) HttpStatusCode.BadRequest;
                    //send response and release resources held by the httpListenerResponse
                    //httpResponse.Close();
                }

            }
            else if (httpRequest.InputStream != null && httpRequest.RemoteEndPoint != null)
            {
                ipAddress = httpRequest.RemoteEndPoint.Address.ToString();
                if (!host.ContainsKey(ipAddress))
                    host.Add(ipAddress, new Host(mainForm, ipAddress, commandsImplemented));

                StreamReader sr = new StreamReader(httpListenerContext.Request.InputStream);
                try
                {
                    host[ipAddress].serverReceive(sr.ReadToEnd(), httpListenerContext.Response);
                }
                catch (Exception e)
                {
                    if (mainForm != null && mainForm.g2sExceptionCheckBox.Checked)
                        mainForm.setPadText(e.ToString());
                    sr.Close();
                    return;
                }
                sr.Close();
                try
                {
                    httpListener.BeginGetContext(new AsyncCallback(retrieveIncomingRequest), null);
                }
                catch (Exception e)
                {
                    if (mainForm != null && mainForm.g2sExceptionCheckBox.Checked)
                        mainForm.setPadText(e.ToString());
                    return;
                }
            }
        }
    }
}
