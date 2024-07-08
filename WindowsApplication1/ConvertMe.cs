using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace WindowsApplication1
{
    public static class ConvertMe
    {
        /* GetCommandByte
         * Summary: Gets the command from the string and returns the byte value of the command
         *        Example: $12 - Main door open
         *         return value: 0x12           
         */
        public static byte GetCommandByte(string stringToConvert)
        {
            char[] tempChars = new char[2];
            tempChars = stringToConvert.ToCharArray(1, 2);
            return Convert.ToByte(new string(tempChars), 16);
        }

        /* StringCommandToByteArray
         *  Summary: Converts series of hex (in string) into byte array
         *        Example: 
         *         Passed value: FF 10 0A
         *         return value: {0xff,0x10,0xa}          
         *        
         *        Problems: 
         *              - Doesn't handle Hex with one character ei. A 1 2 C
         *              - Doesn't handle empty string
         *                  
        */
        public static byte[] StringCommandToByteArray(string stringToConvert)
        {
            int tempCount = Regex.Matches(stringToConvert, " ").Count;
            byte[] tempBytes = new byte[(stringToConvert.Length - tempCount) / 2];
            stringToConvert = stringToConvert.Replace(" ", "");

            System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
            //try
            //{
                for (int i = 0; i < stringToConvert.Length / 2; i++)
                {
                    tempBytes[i] = Convert.ToByte("0x" + stringToConvert.Substring(i * 2, 2), 16);
               //     tempBytes[i] = Convert.ToByte("",
                }

                // tempBytes = encoding.GetBytes(stringToConvert);            

                return tempBytes;
            /*}
            catch
            {
                return tempBytes;
            }*/
        }

        /* ByteArrayCommandToString
         *  Summary: Converts series of hex (in string) into byte array
         *        Example: 
         *         Passed value: {0xff,0x10,0xa} 
         *         return value: "FF 10 0A"        
         *        
         *        Problems: 
         *                  
        */
        public static string ByteArrayCommandToString(byte[] bytesToConvert)
        {
            string stringToReturn = string.Empty;

            foreach(byte tempByte in bytesToConvert)
            {
                stringToReturn += (tempByte < 0x10 ? "0" + tempByte.ToString("X") : tempByte.ToString("X")) + " ";
            }

            return stringToReturn.Remove(stringToReturn.Length-1);
        }

        /*
         */
        public static byte[] AddCRC(byte[] tempBytes)
        {
            byte[] returnBytes = new byte[tempBytes.Length + 2];
            for (int i = 0; i < tempBytes.Length; i++)
                returnBytes[i] = tempBytes[i];

            byte[] calcCRC = CalcCRC(tempBytes);

            returnBytes[tempBytes.Length] = calcCRC[0];
            returnBytes[tempBytes.Length + 1] = calcCRC[1];

            return returnBytes;
        }



        /* GetResponseValue
               *  Summary: Extracts the data from byte[]. It returns null if the data to be
               *           extracted is longer than the actual data.
               * 
               *      data - byte[] has the portion of data needed to be extracted.  
               *      index - offset of byte[]
               *      numOfBytes - number of bytes to be extracted
               *        
               *        Problems: 
               *              - Doesn't handle null data
              */
        public static byte[] GetResponseValue(byte[] data, int index, int numOfBytes)
        {
            byte[] tempBytes = new byte[numOfBytes];
            int iCounter = 0;
            if (data.Length >= (index + numOfBytes))
            {
                for (int i = 0; i < numOfBytes; i++)
                    tempBytes[iCounter++] = data[index + i];
                return tempBytes;
            }
            return null;

        }


        /* CalcCRC
         *  Summary: Calculates CRC. This code is taken from GSASAS6_02_20051115.pdf 
         *           Section 5 Figure 5.1. Converted from C++ to C# language.
         *        
         *        Problems: 
         *              - NONE
        */
        public static byte[] CalcCRC(byte[] data)
        {
            ushort crcval = 0;
            byte tempByte;
            byte[] tempBytes = new byte[2];
            ushort tempUshort;

            ushort b = 0xf, d = 4, a = 0x1081;
            int i = 0, dataLength = data.Length;

            if (dataLength > 0)
            {
                for (; dataLength > 0; dataLength--)
                {
                    tempByte = data[i++];
                    tempUshort = Convert.ToUInt16((crcval ^ tempByte) & b);
                    crcval = Convert.ToUInt16((crcval >> d) ^ (tempUshort * a));
                    tempUshort = Convert.ToUInt16((crcval ^ (tempByte >> d)) & b);
                    crcval = Convert.ToUInt16((crcval >> d) ^ (tempUshort * a));
                }

                tempBytes[1] = Convert.ToByte(crcval >> 8);
                tempBytes[0] = Convert.ToByte((tempBytes[1] << 8) ^ crcval);
                return tempBytes;
            }
            return null;
        }

        public static bool IsValidCRC(byte[] data)
        {
            byte[] dataCRC = GetResponseCRC(data);
            byte[] tempDataCRC;
            byte[] tempData = new byte[data.Length-2];

            for (int i = 0; i < tempData.Length; i++)
            {
                tempData[i] = data[i];            
            }

            tempDataCRC = CalcCRC(tempData);
            return tempDataCRC == dataCRC;        
        }

        public static bool IsValidCRC(string stringData)
        {
            try
            {
                byte[] data = StringCommandToByteArray(stringData);
                byte[] dataCRC = GetResponseCRC(data);
                byte[] tempDataCRC;
                byte[] tempData = new byte[data.Length - 2];

                for (int i = 0; i < tempData.Length; i++)
                {
                    tempData[i] = data[i];
                }

                tempDataCRC = CalcCRC(tempData);
                return (tempDataCRC[0] == dataCRC[0]) && (tempDataCRC[1] == dataCRC[1]);
            }
            catch
            {
                return false;
            }
        }



        /* GetResponseCRC
         *  Summary: Extracts the CRC from the message. Last 2 bytes of the message is the CRC
         *        
         *        Problems: 
         *              - NONE
         */
        public static byte[] GetResponseCRC(byte[] data)
        {
            byte[] tempBytes = new byte[2];
            if (data.Length > 0)
            {
                tempBytes[0] = data[data.Length - 2];
                tempBytes[1] = data[data.Length - 1];
                return tempBytes;
            }
            return null;
        }

        public static bool IncludeCRC(byte command)
        {
            switch (command)
            {
                case 0x0F: return false;
                case 0x10: return false;
                case 0x11: return false;
                case 0x12: return false;
                case 0x13: return false;
                case 0x14: return false;
                case 0x15: return false;
                case 0x16: return false;
                case 0x17: return false;
                case 0x18: return false;
                case 0x19: return false;
                case 0x1A: return false;
                case 0x1B: return false;
                case 0x1C: return false;
                case 0x1E: return false;
                case 0x1F: return false;
                case 0x20: return false;
                case 0x27: return false;
                case 0x2A: return false;
                case 0x2B: return false;
                case 0x2C: return false;
                case 0x31: return false;
                case 0x32: return false;
                case 0x33: return false;
                case 0x34: return false;
                case 0x35: return false;
                case 0x36: return false;
                case 0x37: return false;
                case 0x38: return false;
                case 0x39: return false;
                case 0x3A: return false;
                case 0x3B: return false;
                case 0x3C: return false;
                case 0x3D: return false;
                case 0x3E: return false;
                case 0x3F: return false;
                case 0x40: return false;
                case 0x41: return false;
                case 0x42: return false;
                case 0x43: return false;
                case 0x44: return false;
                case 0x45: return false;
                case 0x46: return false;
                case 0x47: return false;
                case 0x48: return false;
                case 0x49: return false;
                case 0x4A: return false;
                case 0x4F: return false;
                case 0x51: return false;
                case 0x54: return false;
                case 0x55: return false;
                case 0x56: return false;
                case 0x57: return false;
                case 0x70: return false;
                case 0x7E: return false;
                case 0x84: return false;
                case 0x85: return false;
                case 0x87: return false;
                case 0x8E: return false;
                case 0x8F: return false;
                case 0x90: return false;
                case 0xB1: return false;
                case 0xB2: return false;
                case 0xB3: return false;
                case 0xFD: return false;
                case 0x1D: return false;
                case 0x28: return false;
                case 0x6A: return false;
                
                default: return true;
            }
        }

    }
}

