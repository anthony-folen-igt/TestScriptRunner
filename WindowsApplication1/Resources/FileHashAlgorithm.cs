using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace WindowsApplication1
{
    public class FileHashAlgorithm
    {
        protected HashAlgorithm hashAlgorithm;
        //private ProgressBar progressBar;
        protected byte[] hash;   
        protected bool cancel = false;   
        protected int bufferSize = 4096;   
        //public delegate void FileHashingProgressHandler (object sender, FileHashingProgressArgs e);   
        //public event FileHashingProgressHandler FileHashingProgress;   
  
        public FileHashAlgorithm(HashAlgorithm hashAlgorithm)   
        {   
            this.hashAlgorithm = hashAlgorithm;   
        }   
  
        public byte[] ComputeHash(byte[] salt, Stream stream, ProgressBar pBar, Int64 startOffset, Int64 endOffset)   
        {
            //progressBar = pBar;
            cancel = false;   
            hash = null;   
            int _bufferSize = bufferSize; // this makes it impossible to change the buffer size while computing   
  
            byte[] readAheadBuffer;   
            int bytesRead = 0;   
            long size, numBytesToRead, totalBytesRead = 0;   

            size = stream.Length;   
            readAheadBuffer = new byte[_bufferSize];

            if (endOffset == -1)
            {
                numBytesToRead = size - startOffset;
                endOffset = (int)size;
            }
            else if (endOffset > startOffset)
                numBytesToRead = endOffset - startOffset;
            else
                numBytesToRead = size - startOffset + endOffset;

            
            stream.Position = startOffset;

            if (salt != null)
                hashAlgorithm.TransformBlock(salt, 0, salt.Length, salt, 0);

            while(totalBytesRead < numBytesToRead && !cancel)
            {

                if (stream.Position + readAheadBuffer.Length < endOffset || endOffset <= stream.Position)
                    bytesRead = stream.Read(readAheadBuffer, 0, readAheadBuffer.Length);
                else
                    bytesRead = stream.Read(readAheadBuffer, 0, (int)(endOffset - stream.Position));

                totalBytesRead += bytesRead;
                //numBytesToRead -= bytesRead;

                if (totalBytesRead == numBytesToRead)
                {
                    hashAlgorithm.TransformFinalBlock(readAheadBuffer, 0, bytesRead);
                    break;
                }
                else if (bytesRead == 0)
                    stream.Position = 0;
                else
                    hashAlgorithm.TransformBlock(readAheadBuffer, 0, bytesRead, readAheadBuffer, 0);
                // update progressbar
                try
                {
                    pBar.Value = (int)(100 * totalBytesRead / numBytesToRead);
                }
                catch
                {
                }

                Thread.Sleep(0);
            }

            stream.Close();
            if(cancel)   
                return hash = null;   
            
            return hash = hashAlgorithm.Hash;   
        }   
  
        public int BufferSize   
        {   
            get  
            { return bufferSize; }   
            set  
            { bufferSize = value; }   
        }   
  
        public byte[] Hash   
        {   
            get  
            { return hash; }   
        }   
  
        public void Cancel()   
        {   
            cancel = true;   
        }   
  
        public override string ToString ()   
        {   
            string hex = "";   
            foreach(byte b in Hash)   
                hex += b.ToString("X2");   
  
            return hex;   
        }   
    }  

    
}
