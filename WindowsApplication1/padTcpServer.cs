using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.Threading;
using System.Windows.Forms;
using System.Collections.Generic;

namespace WindowsApplication1
{
    class PadServer : IDisposable
    {
        //private MasterForm mainForm;
        //private TcpListener tcpListener;
        //private Thread listenThread;
        public System.Windows.Forms.Timer padTimer = new System.Windows.Forms.Timer();
        public List<string> timerCommands;
        private MasterForm mainForm;
        private int port = 5741;
        public Dictionary<string, TcpClient> connectedEgms;
        private string EgmUri = "10.213.81.58:5741";
        private int defTimer = 50;

        public PadServer(MasterForm formRef)
        {
            connectedEgms = new Dictionary<string, TcpClient>();
            timerCommands = new List<string>();
            mainForm = formRef;
            padTimer.Tick += new System.EventHandler(padTimer_Tick);
            padTimer.Interval = defTimer;
        }

        private void HandleClientComm(object egmUri)
        {
            string sEgmUri = (string)egmUri;
            string Ip = sEgmUri.Split(':')[0];

            int size = 4096;
            byte[] message = new byte[size];
            int bytesRead;
            try
            {
                while (connectedEgms != null && connectedEgms.ContainsKey(sEgmUri))
                {
                    bytesRead = 0;
                    // check if connection is still good by pinging the egm
                    //if (!ipValid(Ip))
                    //{
                    //    connectedEgms[sEgmUri].Close();
                    //    connectedEgms.Remove(sEgmUri);
                    //    mainForm.setPadText("connection lost with: " + sEgmUri);
                    //}
                    // get the current message if available
                    if (connectedEgms[sEgmUri].Available != 0)
                    {
                        NetworkStream clientStream = connectedEgms[sEgmUri].GetStream();
                        bytesRead = clientStream.Read(message, 0, size);
                    }
                    //write the received data to the mainform pad text box
                    if (bytesRead > 0)
                    {
                        ASCIIEncoding encoder = new ASCIIEncoding();
                        if (sEgmUri.EndsWith("5743") && mainForm.eventLoggerCheckBox.Checked)
                        {
                            string path = System.Windows.Forms.Application.StartupPath + "/eventServer.xml";
                            if (System.IO.File.Exists(path))
                            {
                                using (System.IO.StreamWriter sw = System.IO.File.AppendText(path))
                                {
                                    sw.WriteLine(encoder.GetString(message, 0, bytesRead));
                                }
                            }
                        }
                        else
                            mainForm.setPadText(encoder.GetString(message, 0, bytesRead));
                    }
                    //allow other threads to execute
                    Thread.Sleep(100);
                }

            }
            catch
            {
                if (connectedEgms != null && connectedEgms.ContainsKey(sEgmUri))
                {
                    connectedEgms[sEgmUri].Close();
                    connectedEgms.Remove(sEgmUri);
                }
                return;
            }
            return;
        }

        public bool pingSuccess(string ipAddress)
        {
            try
            {
                if (ipAddress.Contains(":"))
                    ipAddress = ipAddress.Split(':')[0];
                Ping pingSender = new Ping();
                PingOptions options = new PingOptions();
                options.DontFragment = true;
                string data = "aaaaaaaaaaaaaaaaaaa";
                byte[] buffer = Encoding.ASCII.GetBytes(data);
                int timeout = 200;
                PingReply reply = pingSender.Send(ipAddress, timeout, buffer, options);
                //make 5 attemps to ping egm
                int retryCount = 0;
                while (reply.Status != IPStatus.Success && retryCount < 4)
                {
                    retryCount++;
                    reply = pingSender.Send(ipAddress, timeout, buffer, options);
                }

                if (reply.Status == IPStatus.Success)
                {
                    return true;
                }
                else
                {
                    mainForm.setPadText("Could Not Ping: " + ipAddress + "\r\n");
                    return false;
                }
            }
            catch
            {

                return false;
            }
        }

        private bool ipValid(string ipAddress)
        {
            try
            {
                IPAddress ip;
                if (!string.IsNullOrEmpty(ipAddress) && IPAddress.TryParse(ipAddress, out ip))
                {
                    return true;
                }
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }

        public bool padTcpSend(string egmUri, string text)
        {
            try
            {
                string[] egmUriSegments = egmUri.Split(':');
                string ipAddress = egmUriSegments[0];
                if (ipValid(ipAddress))
                {
                    if (egmUriSegments[1] == null)
                        Int32.TryParse(mainForm.etherPadPortTextBox.Text, out port);
                    else
                        Int32.TryParse(egmUriSegments[1], out port);

                    //if (pingSuccess(ipAddress))
                    //{
                        if (!connectedEgms.ContainsKey(egmUri))
                        {
                            TcpClient client = new TcpClient();
                            connectedEgms.Add(egmUri, client);
                            IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse(ipAddress), port);

                            connectedEgms[egmUri].Connect(serverEndPoint);

                            Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
                            clientThread.Start(egmUri);
                            if (!mainForm.padIpsComboBox.Items.Contains(ipAddress))
                                mainForm.padIpsComboBox.Items.Add(ipAddress);
                        }

                        EgmUri = egmUri;
                    if (timerCommands.Count < 1)
                    {
                        NetworkStream clientStream = connectedEgms[egmUri].GetStream();

                        //show sent pad command
                        mainForm.setPadText(text);

                        //send command
                        ASCIIEncoding encoder = new ASCIIEncoding();
                        byte[] buffer = encoder.GetBytes(text);
                        clientStream.Write(buffer, 0, buffer.Length);
                        clientStream.Flush();
                    }
                    else
                    {
                        padTimer.Enabled = true;
                    }
                        return true;
                    //}
                   // else
                       // return false;
                }
                else
                {
                    mainForm.setPadText("Invalid IPAddress: " + ipAddress + "\r\n");
                    return false;
                }

            }

            catch (Exception ex)
            {
                if (connectedEgms != null && connectedEgms.ContainsKey(egmUri))
                {
                    connectedEgms[egmUri].Close();
                    connectedEgms.Remove(egmUri);
                }
                if (mainForm.g2sExceptionCheckBox.Checked)
                    mainForm.setPadText(ex.ToString() + "\r\n");
                else
                    mainForm.setPadText("Could Not Reach: " + egmUri + "\r\n");
                return false;
            }
        }

        public void padTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                padTimer.Enabled = false;
                if (timerCommands.Count > 0)
                {
                    padTimer.Enabled = false;
                    string text = timerCommands[0] + "\r\n";
                    if (text.StartsWith("Delay(") || text.StartsWith("delay("))
                    {
                        int interval = defTimer;
                        Int32.TryParse(text.Replace("Delay(", "").Replace("delay(", "").Replace(")", ""), out interval);
                        if (interval > 0)
                            padTimer.Interval = interval;
                        else
                            padTimer.Interval = defTimer;
                    }
                    else
                    {
                        NetworkStream clientStream = connectedEgms[EgmUri].GetStream();
                        mainForm.setPadText(text);
                        ASCIIEncoding encoder = new ASCIIEncoding();
                        byte[] buffer = encoder.GetBytes(text);
                        clientStream.Write(buffer, 0, buffer.Length);
                        clientStream.Flush();
                        padTimer.Interval = defTimer;
                    }
                    timerCommands.RemoveAt(0);
                    if (timerCommands.Count > 0)
                        padTimer.Enabled = true;
                    else
                        padTimer.Interval = defTimer;
                }
            }
            catch (Exception ex)
            {
                timerCommands.Clear();
                if (connectedEgms != null && connectedEgms.ContainsKey(EgmUri))
                {
                    connectedEgms[EgmUri].Close();
                    connectedEgms.Remove(EgmUri);
                }
                if (mainForm.g2sExceptionCheckBox.Checked)
                    mainForm.setPadText(ex.ToString() + "\r\n");
                else
                    mainForm.setPadText("Could Not Reach: " + EgmUri + "\r\n");
            }

        }

            public void closeSocket(string egmUri)
        {
            if (connectedEgms.ContainsKey(egmUri))
            {
                connectedEgms[egmUri].Close();
                connectedEgms.Remove(egmUri);
            }
        }

        public void Dispose()
        {
            try
            {
                mainForm = null;
                timerCommands = null;
                if (connectedEgms != null)
                {
                    foreach (TcpClient c in connectedEgms.Values)
                        c.Close();
                    connectedEgms.Clear();
                    connectedEgms = null;
                }
                //tcpListener.Stop();
                //tcpListener = null;
                //this.listenThread.Abort();
            }
            catch (ObjectDisposedException) { }
            GC.SuppressFinalize(this);
        }
    }
}
