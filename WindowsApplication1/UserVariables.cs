using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace WindowsApplication1
{
    [XmlRoot("UserVariables")]
    public class UserVariables
    {
        [XmlArray("VariableCollection"), XmlArrayItem(typeof(XmlVariable), ElementName = "XmlVariable")]
        public List<XmlVariable> VariableList;

        public UserVariables()
        {
            VariableList = new List<XmlVariable>();
        }

        private static string appPath = Application.StartupPath;
        private static string xmlVariablesFilename = "UserVariables.xml";
        private static string txtVariablesFilename = "VariableBackup.txt";

        public void LoadTSRVariables()
        {
            string userVariablesXmlFilepath = appPath + @"\" + xmlVariablesFilename;
            string userVariablesTxtFilePath = appPath + @"\" + txtVariablesFilename;

            // Load variables from TSR for use in test scripts.
            try
            {
                // If the new XML variable backup file exists, use that.
                if (File.Exists(userVariablesXmlFilepath))
                {
                    VariableList = DeserializeUserVariablesFromXml(userVariablesXmlFilepath);
                }

                // Otherwise use the old txt file of the XmlVariable Backup.
                else if (File.Exists(userVariablesTxtFilePath))
                {
                    VariableList = DeserializeUserVariablesFromTxt(userVariablesTxtFilePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(@"Error loading TSR variables: " + ex.Message);
            }
        }

        private List<XmlVariable> DeserializeUserVariablesFromXml(string filepath)
        {
            UserVariables userVariables = new UserVariables();
            StreamReader reader = new StreamReader(filepath);

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(UserVariables));
                using (XmlReader xmlReader = XmlReader.Create(reader))
                {
                    userVariables = (UserVariables)serializer.Deserialize(xmlReader);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(@"Error loading TSR variables: " + ex.Message);
            }

            reader.Close();

            return userVariables.VariableList;
        }

        private List<XmlVariable> DeserializeUserVariablesFromTxt(string filepath)
        {
            StreamReader reader = new StreamReader(filepath);
            SortedList<string, string> dynamicVariables = new SortedList<string, string>();
            string lineText;

            // Get the variables from the txt file. The format of the file is variable=value
            while ((lineText = reader.ReadLine()) != null)
            {
                string key = lineText.Split('=')[0];
                string val = lineText.Substring(0, lineText.Length - 1); //remove last '"'
                val = val.Substring(val.IndexOf("=", StringComparison.Ordinal) + 2); //remove 'XmlVariable="'
                if (dynamicVariables.ContainsKey(key))
                    dynamicVariables[key] = val;
                else
                    dynamicVariables.Add(key, val);
            }

            reader.Close();

            return dynamicVariables.Select((t, i) => new XmlVariable(dynamicVariables.Keys[i], dynamicVariables.Values[i])).ToList();
        }

        public void SaveTSRVariables(UserVariables userVariableList)
        {
            try
            {
                // Serialize
                TextWriter writer = new StreamWriter(appPath + @"\" + xmlVariablesFilename);

                XmlSerializer x = new XmlSerializer(userVariableList.GetType());
                x.Serialize(writer, userVariableList);
                writer.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(@"Error exporting variables: " + ex.Message);
            }
        }
    }

    public class XmlVariable
    {
        public XmlVariable(string n, string v)
        {
            Name = n;
            VariableValue = v;
        }

        public XmlVariable()
        {
            Name = string.Empty;
            VariableValue = string.Empty;
        }

        public string Name;

        [XmlIgnore]
        public string VariableValue { get; set; }

        [XmlElement("VariableValue")]
        public XmlCDataSection CDataValue // Use CData to allow XML within variables.
        {
            get
            {
                XmlDocument doc = new XmlDocument();
                return doc.CreateCDataSection(VariableValue);
            }
            set
            {
                VariableValue = value.Value;
            }
        }
    }
}
