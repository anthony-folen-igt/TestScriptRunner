using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Xml;

namespace WindowsApplication1
{
    public class ConnectionServer : IDisposable {
        private MasterForm mainForm;                // stores the reference to the main form
        private TcpListener connectionServer;               // listens to incomming connection requests
        private IPAddress ipAddress;                        // IP address of the server
        private Int32 port;                                 // the port number that the server listens on
        private Dictionary<string, Host> host;              // (key,value) pairs of (IP address of the EGM, host reference)
        private Dictionary<string, string[]> commandsImplemented;

        /// <summary>
        /// Creates a new TcpListener, connectionServer, and begins listening for connection requests.
        /// </summary>
        /// @Nic Herndon
        /// <param name="formRef">Reference to the main form.</param>
        /// <param name="portNumber">Port number to listen on.</param>
        public ConnectionServer(MasterForm formRef, Int32 portNumber, Dictionary<string, string[]> commandsImplemented) {
            mainForm = formRef;
            port = portNumber;
            this.commandsImplemented = commandsImplemented;

            host = new Dictionary<string, Host>();
            ipAddress = Dns.GetHostAddresses("")[0];

            try {
                 connectionServer = new TcpListener(ipAddress, port);
                connectionServer.Start();
                connectionServer.BeginAcceptTcpClient(new AsyncCallback(EstablishConnection), null);
            }
            catch (SocketException) {
                MessageBox.Show("Could not open port " + port.ToString() + ".", "Test Script Runner", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Ends the asynchronous connection request.
        /// Creates (and passes the reference to the main form to) a new host and adds it to the list of hosts.
        /// (Passes control to the newly created host.)
        /// Adds the ip address of the egm to the list of egms.
        /// Starts listening for other connection requests.
        /// </summary>
        /// @Nic Herndon
        /// <param name="ar"></param>
        private void EstablishConnection(IAsyncResult ar) {
            TcpClient tcpServer;

            try {
                tcpServer = connectionServer.EndAcceptTcpClient(ar);
            }
            catch (ObjectDisposedException) {
                return;
            }

            string ip = tcpServer.Client.RemoteEndPoint.ToString().Substring(0, tcpServer.Client.RemoteEndPoint.ToString().IndexOf(":"));

            if (host.ContainsKey(ip)) { // remove this EGM if it is already in the dictionary
                host[ip].Dispose();
                host.Remove(ip);
            }
            //host.Add(ip, new Host(mainForm, this, tcpServer));
            host.Add(ip, new Host(mainForm, tcpServer, commandsImplemented));

            // listen for other connection requests
            connectionServer.BeginAcceptTcpClient(new AsyncCallback(EstablishConnection), null);
        }

        public void Dispose() {
            connectionServer.Stop();
            foreach (Host h in host.Values)
                h.Dispose();
            host.Clear();
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Sends the command(s) to the egm with IP address egmIp.
        /// </summary>
        /// @Nic Herndon
        /// <param name="egmIp">IP address of the EGM.</param>
        /// <param name="cls">Class names.</param>
        /// <param name="cmd">Command names.</param>
        /// <param name="command">Concatenated commands.</param>
        //public void sendCmd(string egmIp, List<string> cls, List<string> cmd, List<string> command) {
        //    try {
        //        host[egmIp].sendCmd(cls, cmd, command);
        //    }
        //    catch (KeyNotFoundException) {
        //        mainForm.removeEGM(egmIp);
        //        //host[egmIp].Dispose();
        //    }
        //}

        //public XmlDocument OptionList(string egmIp) {
        //    try {
        //        return host[egmIp].OptionList;
        //    }
        //    catch (ArgumentOutOfRangeException) {
        //        return null;
        //    }
        //}

        /// <summary>
        /// Sends the raw command to the egm with IP address egmIp.
        /// </summary>
        /// @Nic Herndon
        /// <param name="egmIp">IP address of the EGM.</param>
        /// <param name="command">Full command.</param>
        //public void sendRaw(string egmIp, string command) {
        //    try {
        //        host[egmIp].sendRaw(command);
        //    }
        //    catch (KeyNotFoundException) {
        //        mainForm.removeEGM(egmIp);
        //        host[egmIp].Dispose();
        //    }
        //}

        /// <summary>
        /// Returns the list of command Ids for the given egm-class pair.
        /// </summary>
        /// @Nic Herndon
        /// <param name="egmIp">IP address of the EGM</param>
        /// <param name="cls">Class name</param>
        /// <returns>[classId1, classId2, ...]</returns>
        //public string[] availableClassIds(string egmIp, string cls) {
        //    return host[egmIp].classIds(cls);
        //}

        /// <summary>
        /// Removes an egm from the connected egm list at the host's request.
        /// </summary>
        /// @Nic Herndon
        /// <param name="egmIp">The IP address of the EGM.</param>
        //public void removeEgm(string egmIp) {
        //    if (host.ContainsKey (egmIp)) {
        //        host[egmIp].Dispose();
        //        mainForm.removeEGM(egmIp);
        //        host.Remove(egmIp);
        //    }
        //}

        //public void g2sAck(string egmIp, string errorCode, string errorText, int g2sAcks) {
        //    try {
        //        host[egmIp].g2sAck(errorCode, errorText, g2sAcks);
        //    }
        //    catch (ArgumentOutOfRangeException) {
        //        //MessageBox.Show("ConnectionServer.g2sAck.ArgumentOutOfRangeException");
        //    }
        //}
    }
}
