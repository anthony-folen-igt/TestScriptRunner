using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;
using System.Threading;
using System.IO.Ports;

namespace WindowsApplication1
{
    public class CommPort
    {
        public System.Timers.Timer TxGPTime = new System.Timers.Timer();
        private System.IO.Ports.SerialPort serialPort = new System.IO.Ports.SerialPort();
        //private Thread RxCommandsThread;
        //private Thread RxLPThread;
               
        
        private bool isEighty;
        public bool sendGPs = true;
        //private bool isTimeForGP;


        //private int counter;
        //private string readBytes = "";

        //Properties
        private bool isLPTx;
        private byte[] TxLPByte;
        private byte[] GP = new byte[2];// { 0x80, 0x81 };//Test input 
        private string bufferString = "";
        private string tempBuffer;
        private byte sasAddress;
        private string commandRealTime1;
        private string commandRealTime2;
        //private string commandRealTimeString1;
        //private string commandRealTimeString2;
        public bool filterEventsFlag = true;
        public bool enableInterByteDelay = false;
        public bool echoEnabled = false;
        private List<byte> echoCommand = new List<byte>();
        private List<string> adresses = new List<string>();

        public byte SasAddress
        {
            get { return sasAddress; }
            set { sasAddress = value;
                GP[0] = 0x80;
                GP[1] = Convert.ToByte((int)sasAddress | (int)0x80);
                commandRealTime1 = ConvertMe.ByteArrayCommandToString(ConvertMe.AddCRC(new byte[3] { SasAddress, 0xFF, 0x00 }));
                commandRealTime2 = ConvertMe.ByteArrayCommandToString(ConvertMe.AddCRC(new byte[3] { SasAddress, 0xFF, 0x1F }));
            }
        }
        
        public string BufferString
        { 
            get {
                tempBuffer = "";
                tempBuffer = bufferString;
                bufferString = ""; 
                return tempBuffer;
            }

            set {
                bufferString += value;
            }
        }

        //constructor
        public CommPort(string portName, string sasAddress, bool echo)
        {
            echoEnabled = echo;
            //RxCommandsThread = new Thread(new ThreadStart(RxThreadCallBack));
            serialPort.DataReceived += new SerialDataReceivedEventHandler(RxThreadCallBack);
            TxGPTime.Elapsed += new ElapsedEventHandler(TxCommandPoll);   
            TxGPTime.Interval = 200; //200
            TxGPTime.AutoReset = true;
            
            serialPort.PortName = portName;
            serialPort.BaudRate = 19200;
            serialPort.DataBits = 8;
            serialPort.DiscardNull = false;
            serialPort.DtrEnable = true; // works with fiber and enable interbyte timeout
            //if (!echoEnabled)
            //serialPort.DtrEnable = false; // doesn't with 
            serialPort.StopBits = System.IO.Ports.StopBits.Two;
            serialPort.Parity = System.IO.Ports.Parity.None;
            serialPort.ParityReplace = 0;
            serialPort.ReceivedBytesThreshold = 1;
            serialPort.ReadBufferSize = 4096;
            serialPort.Handshake = System.IO.Ports.Handshake.None;
            //serialPort.DataReceived += new SerialDataReceivedEventHandler(RxThreadCallBack);

            SasAddress = Convert.ToByte(sasAddress);
            if (!adresses.Contains(sasAddress))
                adresses.Add(sasAddress);
            //commandRealTime1 = ConvertMe.ByteArrayCommandToString(ConvertMe.AddCRC(new byte[3] { SasAddress, 0xFF, 0x00 }));
            //commandRealTime2 = ConvertMe.ByteArrayCommandToString(ConvertMe.AddCRC(new byte[3] { SasAddress, 0xFF, 0x1F }));
        }



        //GUD METHODS
        public void Start()
        {
            serialPort.Close();
            serialPort.Open();
            TxGPTime.Start();
           // RxCommandsThread.Start(); 
        }

        public void Stop()
        {
            serialPort.Close();
            TxGPTime.Stop();
           // RxCommandsThread.Abort();
            
        }




        //GUD..good
        /* TxCommandPoll
         *  Summary: Checks the buffer for existing command. If iLPTx is true then
         *           a command will be sent from the buffer using TxLPCommand. 
         *           Else General Poll will be sent.
         * 
         *      isEighty - bool property sets to true if the byte to be sent is the first
         *                 byte of the data. Parity should be Marked (This tricks the protocol)
         * 
         *        Problems: 
         *              - if TxGPTime.Interval = 100; times out it's going to crash..this should be fixed...
        */
        public void TxCommandPoll(object sender, EventArgs e)
        {
            if (isLPTx)
            {
                TxLPCommand(TxLPByte, sasAddress.ToString()); //should pass a property address and command
                isEighty = true;
                isLPTx = false;                      
                //RxThreadCallBack(); //if this is enabled the protocol is sync loop
            }
            
            else if (sendGPs)
            {
                serialPort.StopBits = System.IO.Ports.StopBits.One;
                serialPort.Parity = System.IO.Ports.Parity.Mark;

                if (isEighty)
                {
                    
                    serialPort.Write(GP, 0, 1);
                    if (echoEnabled)
                        echoCommand.Add(GP[0]);
                }
                else
                {
                    //Cycle through list of addresses
                    if (adresses.Count > 1)
                    {
                        //move bottom to top
                        adresses.Insert(0, adresses[adresses.Count - 1]);
                        //remove last address
                        adresses.RemoveAt(adresses.Count - 1);
                        //update GP[1]
                        SasAddress = Convert.ToByte(adresses[0]);
                    }
                    serialPort.Write(GP, 1, 1);
                    if (echoEnabled)
                    {
                        echoCommand.Add(GP[1]);
                        TxGPTime.Stop();
                    }
                    //RxThreadCallBack(); //if this is enabled the protocol is sync loop
                }
                isEighty = (!isEighty);
            }
        }

        //GUD..good
        /* SendLPToBufferTx
         *  Summary: Sends the byte[] into the buffer. 
         *      TxLPByte - byte[] property that holds the data. TxCommandPoll
         *                 reads this property.
         *      isLPTx - bool property sets to true if the data is loaded in TxLPByte.
         *               If this is true, TxCommandPoll have to send the data.
         * 
         *        Problems: 
         *              - isLpTx should be a property
        */
        public void SendLPToBufferTx(byte[] txCommand)
        {
            TxLPByte = new byte[txCommand.Length];

            TxLPByte = txCommand;
            isLPTx = true;
        }

        public byte[] PrepareTxLPCommand(byte[] bLPCommand)
        {
            byte[] tempBytes = new byte[bLPCommand.Length + 1];
            //byte[] returnBytes = new byte[tempBytes.Length + 2];

            for (int i = 0; i < tempBytes.Length; i++)
            {
                tempBytes[i] = i == 0 ? SasAddress : bLPCommand[i - 1];
            }
            if (ConvertMe.IncludeCRC(tempBytes[1]))
                return ConvertMe.AddCRC(tempBytes);
            else
                return tempBytes;
        }


        //GUD..good again
        /*  TxLPCommand
         *  Summary: Sends the byte[] to SerialPort's buffer. TxGPTime must be stopped to 
         *           cease sending General Poll commands. After sending the data TxGPTime is
         *           started to continue sending General Poll.
        */
        public void TxLPCommand(byte[] bLPCommand, string Address)
        {
            SasAddress = Convert.ToByte(Address);
            if (!adresses.Contains(Address))
                adresses.Insert(0, Address);
            byte[] bytesToSend = PrepareTxLPCommand(bLPCommand);
            TxGPTime.Stop();
            Delay(20);
            if (echoEnabled)
                echoCommand.AddRange(bytesToSend);
            serialPort.StopBits = System.IO.Ports.StopBits.One;
            serialPort.Parity = System.IO.Ports.Parity.Mark;
            serialPort.Write(bytesToSend, 0, 1);
            if (!echoEnabled)
                Delay(20); // works with serial / no interbyte time
            serialPort.StopBits = System.IO.Ports.StopBits.Two;
            serialPort.Parity = System.IO.Ports.Parity.Space;
            serialPort.Write(bytesToSend, 1, bytesToSend.Length - 1);
            //Thread.Sleep(100);
            //if (!echoEnabled)
            //{
            //    Delay(10);//Enable inter-byte timeOut check*/
            //    TxGPTime.Start();
            //}
        }

        public void RxThreadCallBack(object sender, EventArgs e)
        {
            int bytesToReadInBuffer = 0;
            int readByte = 0;
            string tempString = string.Empty;
            try
            {
                //int counter1 = 0;
                if (serialPort.BytesToRead > 0)
                {
                    
                    //Thread.Sleep(50);
                    Delay(50);
                    if (serialPort.BytesToRead > 50)
                    {
                        Delay(50);
                        //Thread.Sleep(50);
                    }
                         
                    if (serialPort.BytesToRead - echoCommand.Count > 2)//If true then the data is Long Poll
                    {
                        TxGPTime.Stop(); //prevents mixing LP and GP exceptions
                        bytesToReadInBuffer = serialPort.BytesToRead;
                        tempString = "LP RX<= ";
                        do
                        {
                            readByte = serialPort.ReadByte();
                            if (echoCommand.Count > 0)
                                if (readByte != (int)echoCommand[0])
                                    tempString += string.Format("{0:X2} ", readByte);
                                else
                                    echoCommand.RemoveAt(0);
                            else
                                tempString += string.Format("{0:X2} ", readByte);
                        } while (serialPort.BytesToRead > 0);
                        echoCommand.Clear();
                        //} while (counter1 != bytesToReadInBuffer);

                        tempString += "\r\n";

                        if (filterEventsFlag)
                        {
                            BufferString = tempString.Contains(commandRealTime1) || tempString.Contains(commandRealTime2) ? string.Empty : tempString;
                            if (bufferString != string.Empty)
                            {
                                bufferString = bufferString.Replace("\r\n", string.Empty);
                                if (!ConvertMe.IsValidCRC(bufferString.Replace("LP RX<= ", string.Empty).Replace("GP RX<= ", string.Empty)))
                                    bufferString += "<-CRC Error!\r\n";
                                else
                                    bufferString += "\r\n";
                            }
                        }
                        else
                            BufferString = tempString;

                        tempBuffer = string.Empty;

                    }
                    else //Else the data is General Poll
                    {
                        if (echoEnabled && serialPort.BytesToRead > 1)
                        {
                            int tempByte;
                            TxGPTime.Stop();
                            do
                            {
                                tempByte = serialPort.ReadByte();
                                if (echoCommand.Count > 0 && (tempByte == (int)echoCommand[0]))
                                    echoCommand.RemoveAt(0);
                                else if (tempByte == 128 || tempByte == (int)GP[1])
                                { }// filter wake up bytes
                                else if (filterEventsFlag && (tempByte == 0 || tempByte == 31))
                                { } //filter idle activity
                                else
                                    readByte = tempByte;
                            } while (serialPort.BytesToRead > 0);
                            echoCommand.Clear();
                        }
                        else
                        {
                            readByte = serialPort.ReadByte();
                        }
 
                        // filter echoed wake up bytes
                        if (echoEnabled && (readByte == 128 || readByte == (int)GP[1]))
                        {
                            echoCommand.Clear();
                            goto SKIPBUFFERSTRING;
                        }
                  
                        if (filterEventsFlag && (readByte == 0 || readByte == 31))
                        {
                         //do nothing                                                       
                        }
                        else
                            BufferString = string.Format("GP RX<= {0:X2}\r\n", readByte);
                        
                    }
                    SKIPBUFFERSTRING:
                    TxGPTime.Start();
                }

            }// while (serialPort.IsOpen);//take out while loop if thread is removed
            catch (System.InvalidOperationException)
            {
                BufferString = "Could Not Read Bytes - Commport Closed\r\n";
            }
            catch (Exception rxe)
            {
                BufferString = rxe.ToString();
                Thread.Sleep(100);
                this.Stop();
                //Thread.Sleep(200);
                //this.Start();
            }
        }

        public void Delay(int del)
        {
            //for (double counter = 0.0; counter < 1000000*del; counter++)
            //{ 
            
            //}
            
            int time = Environment.TickCount;
            do
            { 
            }
            while (Environment.TickCount - time <= del);

        }

    }
}
