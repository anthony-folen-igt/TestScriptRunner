using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

namespace WindowsApplication1
{
    public class TxRxCommands
    {
        public const string GP_DOOR_OPENED = "$11 = Slot door was opened.	Open main door.";
        public const string LP_SEND_METERS = "$11 = Send total coin in meter	0	n	n";
        public const string RX_SEND_METERS = "$11 = Send total coin in meter	n	1	Total Coin In = @3@4	n";


        public  byte[] GP = new byte[2] { 0x80, 0x81 };
        public static byte[] EGM_ADDRESS = new byte[1] { 0x1 };

        //LP COMMANDS with CRC for address 0x1
        public static byte[] CMDLP_VALIDATION = new byte[9] { 0x4C, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x98, 0xEB };
        public static byte[] CMDLP_LOCKUP = new byte[3] { 0x01, 0x51, 0x08 };
        public static byte[] CMDLP_STARTUP = new byte[3] { 0x02, 0xCA, 0x3A };
        public static byte[] CMDLP_METERS_11 = new byte[1] { 0x11 };
        public static byte[] CMDLP_METERS_0F = new byte[1] { 0x0F };
        public static byte[] CMDLP_AFT = new byte[71] {0x72 , 0x43 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x00 , 0x09 , 0x03 , 0x00 , 0x00 , 0x01 , 0x02 , 0x03 , 0x04 , 0x05 , 0x06 , 0x07 , 0x08 , 0x09 , 0x10 , 0x11 , 0x12 , 0x13 , 0x14 , 0x15 , 0x16 , 0x17 , 0x18 , 0x19 , 0x20 , 0x10 , 0x54 , 0x65 , 0x73 , 0x74 , 0x20 , 0x54 , 0x72 , 0x61 , 0x6E , 0x73 , 0x61 , 0x63 , 0x74 , 0x69 , 0x6F , 0x6E , 0x05 , 0x30 , 0x20 , 0x03 , 0x0C , 0x00 , 0x00 , 0x8E , 0xED};

        public static int CMDLB_METER_NO_OF_BYTES = 8;

        public System.Timers.Timer TxTimer = new System.Timers.Timer();

        private bool rxIsGPCommand;


        public bool RxIsGPCommand         
        {
            set { rxIsGPCommand = value; }
            get { return rxIsGPCommand; }
        }
        

        public TxRxCommands(bool isTx, byte[] commands)
        { 
            
        }


    }
}
