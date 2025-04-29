using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Xml;

namespace WindowsApplication1
{
    class LicensePayload
    {

        private Regex base64BinaryPattern = new Regex("[^a-zA-Z0-9+/=]");   // RegEx for testing base64Binary strings
        private string fileCer = Path.Combine(System.Windows.Forms.Application.StartupPath, "IGT_Licensing_TestCer.cer");
        private string filePfx = Path.Combine(System.Windows.Forms.Application.StartupPath, "IGT_Licensing_TestCer.pfx");
        private string nsPrefix = "igtLicensingSecurityData";
        public Dictionary<string, string> licenseIds = new Dictionary<string, string>();
        public string fileLicenses = Path.Combine(Directory.GetParent(System.Windows.Forms.Application.StartupPath).FullName, "G2S_Game_LicenseID.xml");


        //-----------------------------------------
        // Get LicensingSecurityData commands and attributes
        public Dictionary<string, string[]> getSecurityDataCmds()
        {
            XmlDocument tempDictionary = new XmlDocument();
            Dictionary<string, string[]> payloadCommands = new Dictionary<string, string[]>();
            StreamReader sr = new StreamReader(Path.Combine(System.Windows.Forms.Application.StartupPath, "payloadCommands.xml"));
            tempDictionary.Load(sr);
            sr.Close();
            ArrayList cmd2 = new ArrayList();

            foreach (XmlNode node in tempDictionary.ChildNodes[1].ChildNodes)
                if (node.Name == "command")
                    cmd2.Add(node.Attributes["name"].Value);
            payloadCommands.Add(nsPrefix, cmd2.ToArray(typeof(string)) as string[]);
            return (payloadCommands);
        }

        //-----------------------------------------
        // Encode XML doc into base64
        public string encodePayload(XmlDocument xmlPayload)
        {
            XmlDocument signedXML = new XmlDocument();
            SignDocument(xmlPayload);
            if (!VerifyDocument(xmlPayload))
                return ("ERROR");
            return (Base64EncodeString(signedXML.OuterXml));
        }

        //-----------------------------------------
        // Decode XML doc from base64
        public XmlDocument decodePayload(string strPayload)
        {
            string decodedPayload = Base64DecodeBinary(strPayload);
            XmlDocument decodedXml = new XmlDocument();
            decodedXml.LoadXml(decodedPayload);
            return (decodedXml);
        }


        //-----------------------------------------
        // Digitally sign XML
        /// UPDATING EXPIRED CERTIFICATES
        /// 1. Copy "DevCertificate_SHA2(exp xx-xx-xxx).zip (2048-bit)(exp xx-xx-20xx).zip" from "https://igt-casinosystems.atlassian.net/wiki/spaces/PPA/pages/28114993/License+Support+Files"
        /// 2. Install PFX onto computer by double clicking and following instructions; make exportable; password in txt file in zip above
        /// 3. Using certmgr.msc, find "sbX Signing Certificate (Dev FYxx)", right-click, all tasks, export .CER file as DER encoded binary X.509; use same name as current license;
        /// 4. Update password in certPass variable in SignDocument() in LicensePayload.cs
        /// 5. Update licensing instructions document (open in word, make editable, change password, save as pdf)
        /// 6. rename original .pfx file from step 1 to IGT_Licensing_TestCer.pfx (this step may also be done in step 1, but didn't try)
        /// 7. Place .cer, .pfx, and instructions in root directly of Test Script Runner and/or this project
        public void SignDocument(XmlDocument signThisXml)
        {
            string certPass = "D1071CCN";
            string insertAfterNode = nsPrefix + ":nonce";

            #region strip Signature nodes
            if (signThisXml.GetElementsByTagName("Signature").Count > 0)
            {
                XmlNode removeSig = signThisXml.GetElementsByTagName("Signature")[0];
                removeSig.ParentNode.RemoveChild(removeSig);
            }
            signThisXml.LoadXml(FormatXml2(signThisXml.InnerXml.ToString()));
            #endregion strip Signature nodes

            #region add certificate chain
            XmlNodeList temp = signThisXml.GetElementsByTagName(nsPrefix + ":certificate");
            if (temp.Count > 0)
            {
                if (temp[0].HasChildNodes && temp[0].ChildNodes[0].Value == "autofill")
                {
                    bool first = true;
                    X509Certificate2 signingCert = new X509Certificate2(filePfx, certPass);
                    X509Chain rawChain = getCertificateChain(signingCert, certPass);
                    foreach (X509ChainElement element in rawChain.ChainElements)
                    {
                        string certificateValue = Convert.ToBase64String(element.Certificate.GetRawCertData());
                        if (first)
                        {
                            temp[0].FirstChild.Value = certificateValue;
                            first = false;
                        }
                        else
                        {
                            XmlNode certElement = signThisXml.CreateElement(temp[0].Name, temp[0].NamespaceURI);
                            certElement.AppendChild(signThisXml.CreateTextNode(certificateValue));
                            temp[0].ParentNode.AppendChild(certElement);
                        }
                    }
                }
            }
            #endregion add certificate chain

            #region signingCertificate
            // For licenseResponsePayload only, add new signingCertificate after nonce node
            /*
            if (signThisXml.GetElementsByTagName(nsPrefix + ":licenseResponsePayload").Count > 0)
            {
                insertAfterNode = nsPrefix + ":signingCertificate";
                if (signThisXml.GetElementsByTagName(insertAfterNode).Count == 0)
                {
                    XmlNode signCert = signThisXml.CreateElement(nsPrefix, "signingCertificate", "http://g2s.igt.com/licensing/securityData/v1.0.0");
                    signCert.AppendChild(signThisXml.CreateTextNode(getPublicCert(true)));
                    signThisXml.DocumentElement.InsertAfter(signCert, signThisXml.GetElementsByTagName(nsPrefix + ":nonce")[0]);
                }
                else if (signThisXml.GetElementsByTagName(insertAfterNode)[0].HasChildNodes)
                    signThisXml.GetElementsByTagName(nsPrefix + ":signingCertificate")[0].FirstChild.Value = getPublicCert(true);
                else
                    signThisXml.GetElementsByTagName(nsPrefix + ":signingCertificate")[0].AppendChild(signThisXml.CreateTextNode(getPublicCert(true)));
            }
            */
            #endregion signingCertificate

            // Import certificate info from PKCS#12 file
            X509Certificate2 cert = new X509Certificate2();
            Byte[] rawData = ReadFile(filePfx);
            cert.Import(rawData, certPass, X509KeyStorageFlags.DefaultKeySet);

            // Create a SignedXml object using licenseDoc and private key from certificate
            SignedXml signedXml = new SignedXml(signThisXml);
            signedXml.SigningKey = cert.PrivateKey;

            // Add key info to signedXml so that it will be included in the signed doc
            X509Certificate2 public_cert = new X509Certificate2();
            Byte[] rawData2 = ReadFile(fileCer);
            public_cert.Import(rawData2);
            KeyInfo keyInfo = new KeyInfo();
            keyInfo.AddClause(new KeyInfoX509Data(public_cert));
            signedXml.KeyInfo = keyInfo;

            // Set canonicalization method
            signedXml.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigC14NTransformUrl;

            // Create a reference to be signed.
            Reference reference = new Reference();
            reference.Uri = "";

            // Add an enveloped transformation to the reference.
            reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
 
            // Add the reference to the SignedXml object.
            signedXml.AddReference(reference);

            //try had to set target framework to 4.6
            //{
                signedXml.ComputeSignature();
            //}
            //catch (Exception computeException)
            //{
               // TopMostMessageBox.Show(computeException.ToString());
            //}
            

            // Get the XML representation of the signature and save it to an XmlElement object
            XmlElement xmlDigitalSignature = signedXml.GetXml();

            // Insert Signature node after nonce or signingCertificate
            signThisXml.DocumentElement.InsertAfter(signThisXml.ImportNode(xmlDigitalSignature, true), signThisXml.GetElementsByTagName(insertAfterNode)[0]);
        }

        //-----------------------------------------
        // Verify signed XML is valid
        public bool VerifyDocument(XmlDocument signThisXml)
        {
            //get public certificate
            X509Certificate2 cert = new X509Certificate2();
            Byte[] rawData = ReadFile(fileCer);
            cert.Import(rawData);

            //load the Signature node as SignedXml	
            SignedXml signedXml = new SignedXml(signThisXml);
            XmlNodeList nodeList = signThisXml.GetElementsByTagName("Signature");
            if (nodeList.Count < 1)
                throw new CryptographicException("Verification failed: No Signature was found in the document.");
            signedXml.LoadXml((XmlElement)(nodeList[0]));

            //check signature
            return (signedXml.CheckSignature(cert, true));
        }

        //-----------------------------------------
        // Convert from binary to human readable
        public string Base64DecodeBinary(string binaryText)
        {
            try
            {
                // ERROR CHECK - Verify base64Binary string contains valid characters
                if (binaryText == null || base64BinaryPattern.IsMatch(binaryText))
                    return ("Error");

                // Decode string from base64 binary
                byte[] encodedDataAsBytes = System.Convert.FromBase64String(binaryText);
                return (System.Text.ASCIIEncoding.ASCII.GetString(encodedDataAsBytes));
            }
            catch (Exception) { return ("Error"); }
        }

        //-----------------------------------------
        // Get base64Binary encoded string from an input string.
        public string Base64EncodeString(string inputStr)
        {
            try
            {
                // Encode string into base64 binary
                byte[] toEncodeAsBytes = System.Text.ASCIIEncoding.ASCII.GetBytes(inputStr);
                return (System.Convert.ToBase64String(toEncodeAsBytes));
            }
            catch (Exception) { return (""); }
        }

        //-----------------------------------------
        // Read file into byte array
        public byte[] ReadFile(string fileName)
        {
            FileStream f = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            int size = (int)f.Length;
            byte[] data = new byte[size];
            size = f.Read(data, 0, size);
            f.Close();
            return data;
        }

        //-----------------------------------------
        // Format XML string
        public string FormatXml(string inputXml)
        {
            XmlDocument document = new XmlDocument();
            document.Load(new StringReader(inputXml));
            StringBuilder builder = new StringBuilder();
            using (XmlTextWriter writer = new XmlTextWriter(new StringWriter(builder)))
            {
                writer.Formatting = Formatting.Indented;
                document.Save(writer);
            }
            //return builder.ToString().Replace("utf-16", "UTF-8");
            return inputXml.Replace("utf-16", "UTF-8");
        }


        //-----------------------------------------
        // Format XML string
        public string FormatXml2(string inputXml)
        {
            XmlDocument document = new XmlDocument();
            document.Load(new StringReader(inputXml));
            StringBuilder builder = new StringBuilder();
            using (XmlTextWriter writer = new XmlTextWriter(new StringWriter(builder)))
            {
                writer.Formatting = Formatting.Indented;
                document.Save(writer);
            }
            return builder.ToString().Replace("utf-16", "UTF-8");
        }


        //-----------------------------------------
        // Get public certificate as a string
        public string getPublicCert(bool removeWhitespace)
        {
            X509Certificate2 public_cert = new X509Certificate2();
            Byte[] rawData2 = ReadFile(fileCer);
            System.Text.ASCIIEncoding enc = new System.Text.ASCIIEncoding();
            string str = enc.GetString(rawData2)
                .Replace("-----BEGIN CERTIFICATE-----", "")
                .Replace("-----END CERTIFICATE-----", "")
                .Trim();
            if (removeWhitespace)
                str = str.Replace("\r", "").Replace("\n", "");
            return (str);
        }


        //-----------------------------------------
        // Get certificate chain from pfx file
        static X509Chain getCertificateChain(X509Certificate2 source, string password)
        {
            X509Chain retChain = new X509Chain();
            X509Certificate2Collection certCollection = new X509Certificate2Collection();

            byte[] certs = source.GetRawCertData();//gets everything minus private key.
            certCollection.Import(certs, password, X509KeyStorageFlags.DefaultKeySet);

            retChain.ChainPolicy.ExtraStore.AddRange(certCollection);
            retChain.ChainPolicy.RevocationMode = X509RevocationMode.Offline;
            retChain.Build(source);

            return retChain;
        }

        public string CalculateSHA1(string fileName, int startOffset, int endOffset)
        {
            string hashText = "";
            
            byte[] fileData = File.ReadAllBytes(fileName);
            int count = fileData.Length;
            if (endOffset == -1)
                count = fileData.Length - startOffset;
            else if (endOffset > startOffset)
                count = endOffset - startOffset;
            else
                count = count - startOffset + endOffset;
            
            SHA1CryptoServiceProvider sha1h = new SHA1CryptoServiceProvider();
            hashText = BitConverter.ToString(sha1h.ComputeHash(fileData, startOffset, count));
            return hashText.Replace("-", "");
           
        }

        public string CalculateSHA1(string fileName)
        {
            string hashText = "";

            FileStream fs = new FileStream(fileName, FileMode.Open);
            SHA1CryptoServiceProvider sha1h = new SHA1CryptoServiceProvider();
            hashText = BitConverter.ToString(sha1h.ComputeHash(fs));
            fs.Close();
            return hashText.Replace("-", "");

        }

        public string CalculateMD5(string fileName, int startOffset, int endOffset)
        {
            string hashText = "";

            byte[] fileData = File.ReadAllBytes(fileName);
            int count = fileData.Length;
            if (endOffset == -1)
                count = fileData.Length - startOffset;
            else if (endOffset > startOffset)
                count = endOffset - startOffset;
            else
                count = count - startOffset + endOffset;

            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            
            hashText = BitConverter.ToString(md5.ComputeHash(fileData, startOffset, count));
            return hashText.Replace("-","");

        }

        public string CalculateMD5(string text)
        {
            string hashText = "";
            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(text);
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            hashText = BitConverter.ToString(md5.ComputeHash(inputBytes));
            return hashText.Replace("-", "");

        }

        public string Decrypt(string text, string key)
        {
            string decryptText = "";
            byte[] toEncryptArray = System.Text.Encoding.ASCII.GetBytes(text);
            MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
            byte[] keyArray = hashmd5.ComputeHash(System.Text.Encoding.ASCII.GetBytes(key));
            //byte[] keyArray = System.Text.Encoding.ASCII.GetBytes(key);
            hashmd5.Clear();

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            //tdes.Padding = PaddingMode.PKCS7;
            tdes.Padding = PaddingMode.Zeros;
            ICryptoTransform cTransform = tdes.CreateDecryptor();
            //byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            tdes.Clear();
            decryptText = BitConverter.ToString(cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length));
            return decryptText.Replace("-", "");

        }
    }



    /// <summary>
    /// This class uses a symmetric key algorithm (Rijndael/AES) to encrypt and 
    /// decrypt data. As long as encryption and decryption routines use the same
    /// parameters to generate the keys, the keys are guaranteed to be the same.
    /// The class uses static functions with duplicate code to make it easier to
    /// demonstrate encryption and decryption logic. In a real-life application, 
    /// this may not be the most efficient way of handling encryption, so - as
    /// soon as you feel comfortable with it - you may want to redesign this class.
    /// </summary>
    internal class DispatcherUtility
    {
        /// <summary>
        /// Encrypts specified plaintext using AES symmetric key algorithm and returns a base64-encoded result.
        /// </summary>
        /// <param name="plainText">Plaintext value to be encrypted.</param>
        public static string Encrypt(string plainText)
        {
            // initialization vector (aggreed on by AVP and SB)
            byte[] initVectorBytes = Encoding.ASCII.GetBytes("!1BLcVe4M5s6g798");
            byte[] keyBytes = Convert.FromBase64String("NTU9cf9bttnNxwP9eRg9Og==");

            // Let us assume that plaintext contains UTF8-encoded characters.
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);

            // Create uninitialized AES encryption object.
            RijndaelManaged symmetricKey = new RijndaelManaged();

            // It is reasonable to set encryption mode to Cipher Block Chaining (CBC). Use default options 
            // for other symmetric key parameters.
            symmetricKey.Mode = CipherMode.CBC;
            symmetricKey.KeySize = 128;

            // Generate encryptor from the existing key bytes and initialization vector. Key size will 
            // be defined based on the number of the key bytes.
            ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes);

            // Define memory stream which will be used to hold encrypted data.
            MemoryStream memoryStream = new MemoryStream();

            // Define cryptographic stream (always use Write mode for encryption).
            CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
            // Start encrypting.
            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);

            // Finish encrypting.
            cryptoStream.FlushFinalBlock();

            // Convert our encrypted data from a memory stream into a byte array.
            byte[] cipherTextBytes = memoryStream.ToArray();

            // Close both streams.
            memoryStream.Close();
            cryptoStream.Close();

            // Convert encrypted data into a base64-encoded string.
            string cipherText = Convert.ToBase64String(cipherTextBytes);

            // Return encrypted string.
            return cipherText;
        }

        /// <summary>
        /// Decrypts specified ciphertext using Rijndael symmetric key algorithm.
        /// </summary>
        /// <param name="cipherText">Base64-formatted ciphertext value.</param>
        /// <returns>Decrypted string value.</returns>
        /// <remarks>
        /// Most of the logic in this function is similar to the Encrypt logic. In order for decryption to 
        /// work, all parameters of this function - except cipherText value - must match the corresponding 
        /// parameters of the Encrypt function which was called to generate the ciphertext.
        /// </remarks>
        public static string Decrypt(string cipherText)
        {
            // initialization vector (aggreed on by AVP and SB)
            byte[] initVectorBytes = Encoding.ASCII.GetBytes("!1BLcVe4M5s6g798");
            byte[] keyBytes = Convert.FromBase64String("NTU9cf9bttnNxwP9eRg9Og==");

            // Convert our ciphertext into a byte array.
            byte[] cipherTextBytes = Convert.FromBase64String(cipherText);

            // Create uninitialized Rijndael encryption object.
            RijndaelManaged symmetricKey = new RijndaelManaged();

            // It is reasonable to set encryption mode to Cipher Block Chaining
            // (CBC). Use default options for other symmetric key parameters.
            symmetricKey.Mode = CipherMode.CBC;

            // Generate decryptor from the existing key bytes and initialization vector.
            // Key size will be defined based on the number of the key bytes.
            ICryptoTransform decryptor = symmetricKey.CreateDecryptor(keyBytes, initVectorBytes);

            // Define memory stream which will be used to hold encrypted data.
            MemoryStream memoryStream = new MemoryStream(cipherTextBytes);

            // Define cryptographic stream (always use Read mode for encryption).
            CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);

            // Since at this point we don't know what the size of decrypted data will be, allocate 
            // the buffer long enough to hold ciphertext; plaintext is never longer than ciphertext.
            byte[] plainTextBytes = new byte[cipherTextBytes.Length];

            // Start decrypting.
            int decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);

            // Close both streams.
            memoryStream.Close();
            cryptoStream.Close();

            // Convert decrypted data into a string. Assume that the original plaintext string was UTF8-encoded.
            string plainText = Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);

            // Return decrypted string.   
            return plainText;
        }
        
    }
}
