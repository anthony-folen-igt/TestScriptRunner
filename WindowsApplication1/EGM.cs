using System;
using System.Collections.Generic;
using System.Text;

using System.IO;
using System.Net;
using System.Net.Sockets;

namespace WindowsApplication1 {
    public class EGM : IDisposable {
        private const int SERVER_BUFFER_SIZE = 65536,
                          CLIENT_BUFFER_SIZE = 1024,
                          MAX_SERVER_MESSAGE_LENGTH = 10000000,
                          MAX_CLIENT_MESSAGE_LENGTH = 4096;
        private const string LAST_CHARACTERS_IN_A_MESSAGE = "</SOAP-ENV:Envelope>";

        private TcpListener tcpListener;
        private TcpClient tcpServer, tcpClient;
        private NetworkStream serverNetworkStream, clientNetworkStream;
        private byte[] serverReceiveBuffer, serverMessage, clientReceiveBuffer, clientMessage;
        private int serverBufferCursor, clientBufferCursor;

        public delegate void CommandReceived(object sender, DataReceivedEvent e);
        public event CommandReceived OnCommandReceived;

        public delegate void AcknowledgementReceived(object sender, DataReceivedEvent e);
        public event AcknowledgementReceived OnAcknowledgementReceived;

        public EGM(int tcpIpPortNumber) {
            tcpListener = new TcpListener(Dns.GetHostAddresses("")[0], tcpIpPortNumber);
            tcpListener.Start();
            tcpListener.BeginAcceptTcpClient(new AsyncCallback(EGMAttemptsToConnect), null);

            serverReceiveBuffer = new byte[SERVER_BUFFER_SIZE];
            serverMessage = new byte[MAX_SERVER_MESSAGE_LENGTH];
            clientReceiveBuffer = new byte[CLIENT_BUFFER_SIZE];
            clientMessage = new byte[MAX_CLIENT_MESSAGE_LENGTH];
            serverBufferCursor = clientBufferCursor = 0;
        }

        public void Dispose() {
            if (tcpListener != null) tcpListener.Stop();
            if (serverNetworkStream != null) serverNetworkStream.Close();
            if (tcpServer != null) tcpServer.Close();
            if (clientNetworkStream != null) clientNetworkStream.Close();
            if (tcpClient != null) tcpClient.Close();
            GC.SuppressFinalize(this);
        }

        public void OpenClientPort(string IPAddress, int tcpIpPortNumber) {
            tcpClient = new TcpClient(IPAddress, tcpIpPortNumber);
            clientNetworkStream = tcpClient.GetStream();
            if (clientNetworkStream.CanRead)
                clientNetworkStream.BeginRead(clientReceiveBuffer, 0, clientReceiveBuffer.Length, new AsyncCallback(EGMSentAckOnClientPort), clientNetworkStream);
        }

        private void EGMAttemptsToConnect(IAsyncResult ar) {
            tcpServer = tcpListener.EndAcceptTcpClient(ar);

            serverNetworkStream = tcpServer.GetStream();
            if (serverNetworkStream.CanRead)
                serverNetworkStream.BeginRead(serverReceiveBuffer, 0, serverReceiveBuffer.Length, new AsyncCallback(EGMSentDataOnServerPort), serverNetworkStream);

            // listen for other connection requests
            tcpListener.BeginAcceptTcpClient(new AsyncCallback(EGMAttemptsToConnect), null);
        }

        private void EGMSentDataOnServerPort(IAsyncResult ar) {
            NetworkStream serverNetworkStream = (NetworkStream)ar.AsyncState;

            int bytesRead = 0;

            bytesRead = serverNetworkStream.EndRead(ar);
            for (int i = 0; i < bytesRead; i++)
                serverMessage[serverBufferCursor++] = serverReceiveBuffer[i];
            if (Encoding.ASCII.GetString(serverMessage, 0, serverMessage.Length).Contains(LAST_CHARACTERS_IN_A_MESSAGE)) {
                // invoke EGM_CommandReceived
                try {
                    OnCommandReceived(this, new DataReceivedEvent(Encoding.ASCII.GetString(serverMessage, 0, serverBufferCursor)));
                }
                catch (NullReferenceException) {
                    // 'nobody' subscribed to this event
                }
                serverBufferCursor = 0;
            }
            // 'listen' for more data from the EGM
            if (serverNetworkStream.CanRead)
                serverNetworkStream.BeginRead(serverReceiveBuffer, 0, serverReceiveBuffer.Length, new AsyncCallback(EGMSentDataOnServerPort), serverNetworkStream);
        }

        private void EGMSentAckOnClientPort(IAsyncResult ar) {
            NetworkStream clientNetworkStream = (NetworkStream)ar.AsyncState;

            int bytesRead = 0;

            bytesRead = clientNetworkStream.EndRead(ar);
            for (int i = 0; i < bytesRead; i++)
                clientMessage[clientBufferCursor++] = clientReceiveBuffer[i];
            if (Encoding.ASCII.GetString(clientMessage, 0, clientMessage.Length).Contains(LAST_CHARACTERS_IN_A_MESSAGE)) {
                // invoke EGM_CommandReceived
                try {
                    OnAcknowledgementReceived(this, new DataReceivedEvent(Encoding.ASCII.GetString(clientMessage, 0, clientBufferCursor)));
                }
                catch (NullReferenceException) {
                    // 'nobody' subscribed to this event
                }
                clientBufferCursor = 0;
            }
            // 'listen' for more data from the EGM
            if (clientNetworkStream.CanRead)
                clientNetworkStream.BeginRead(clientReceiveBuffer, 0, clientReceiveBuffer.Length, new AsyncCallback(EGMSentAckOnClientPort), clientNetworkStream);
        }

        public void SendAcknoledgement(string data) {
            serverNetworkStream.Write(Encoding.ASCII.GetBytes(data), 0, Encoding.ASCII.GetBytes(data).Length);
            serverNetworkStream.Flush();
        }

        public void SendCommand(string data) {
            clientNetworkStream.Write(Encoding.ASCII.GetBytes(data), 0, Encoding.ASCII.GetBytes(data).Length);
            clientNetworkStream.Flush();
        }
    }

    public class DataReceivedEvent : EventArgs {
        private string data;

        public DataReceivedEvent(string data) {
            this.data = data;
        }

        public string Data {
            get {
                return data;
            }
        }
    }
}
