using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Xsl;
using System.Xml.Serialization;

namespace WindowsApplication1
{
    public abstract class XmlSorter
    {
        // #################################################################### //
        // These code is derived from Mainsoft.com                              //
        // http://www.koders.com/csharp/fid439BB5BEF93D1AEFAF0B9206236AB0ECE49BC229.aspx
        // #################################################################### //

        public static string getG2Smessage(string xmlData)
        {
            string message = xmlData;
            XmlTextReader reader = new XmlTextReader(new StringReader(xmlData));
            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                     case XmlNodeType.Text:
                        if (reader.Value.StartsWith("<?xml version=\"1.0\" encoding=\"UTF-8\"?>"))
                            message = reader.Value;
                        break;

                }
            }
            return message;
        }

        public static string xmlSorter(string xmlData)
        {
            try
            {
                string output = xmlData;
                string message = getG2Smessage(xmlData);
                XmlTextReader reader = new XmlTextReader(new StringReader(message));
                while (reader.Read())
                {
                    switch (reader.NodeType)
                    {
                        case XmlNodeType.Element:
                            if (reader.AttributeCount > 1)
                            {
                                string oldValue = reader.Name;
                                string newValue = reader.Name;

                                SortedList<string, string> attributes = new SortedList<string, string>();
                                while (reader.MoveToNextAttribute())
                                {
                                    attributes.Add(reader.Name, reader.Value);
                                    oldValue += " " + reader.Name + "=\"" + reader.Value + "\"";
                                }

                                foreach (KeyValuePair<string, string> pair in attributes)
                                    newValue += " " + pair.Key + "=\"" + pair.Value + "\"";

                                output = output.Replace(oldValue, newValue);
                            }
                            break;

                    }
                }
                return output;
            }
            catch
            {
                return xmlData;
            }
        }

        public static string xmlAlphaBetizer(string xmlData, int NSI)
        {
            string[] lessThan = { "<", "&lt;" };
            string[] greaterThan = { ">\n", "&gt;" };
            string output = "";
            XmlTextReader reader = new XmlTextReader(new StringReader(xmlData));
            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.XmlDeclaration:
                            output += lessThan[NSI] + "?xml version=\"1.0\" encoding=\"UTF-8\"?" + greaterThan[NSI];

                        break;
                    case XmlNodeType.Element:
                        output += lessThan[NSI] + reader.Name;
                        //add each attribute to a list 
                        SortedList<string, string> attributes = new SortedList<string, string>();
                        while (reader.MoveToNextAttribute())
                            attributes.Add(reader.Name, reader.Value);

                        foreach (KeyValuePair<string, string> pair in attributes)
                            output += " " + pair.Key + "=\"" + pair.Value + "\"";
                        //reader.MoveToAttribute(
                        reader.MoveToElement();
                        if (reader.IsEmptyElement)
                            output += "/" + greaterThan[NSI];
                        else
                            output += greaterThan[NSI];
                        break;
                    case XmlNodeType.Text:
                        if (reader.Value.StartsWith("<?xml version=\"1.0\" encoding=\"UTF-8\"?>"))
                        {
                            NSI = 1;
                            output += xmlAlphaBetizer(reader.Value, 1);
                            NSI = 0;
                        }
                        else
                            output += reader.Value;
                        break;
                    case XmlNodeType.EndElement:
                          output += lessThan[NSI]+ "/" + reader.Name + greaterThan[NSI];
                        break;
                }
            }
            return output;
        }

        /// -----------------------------------------------------------
        /// <summary>
        /// Alphabetical sorting of the XmlNodes 
        /// and their  attributes in the <see cref="System.Xml.XmlDocument"/>.
        /// </summary>
        /// <param name="document"><see cref="System.Xml.XmlDocument"/> to be sorted</param>
        /// -----------------------------------------------------------
        public static void SortXml(XmlDocument document)
        {
            //if (document.GetElementsByTagName("g2sRequest", "http://www.gamingstandards.com/wsdl/g2s/v1.0").Count > 0)
            //    SortXml(document.GetElementsByTagName("g2sRequest", "http://www.gamingstandards.com/wsdl/g2s/v1.0")[1]);
            //else  // after a cold boot the egm sends an envelope with only <g2s:g2sTransportReqVersion>1.0</g2s:g2sTransportReqVersion> in the body
            //    return;

            SortXml(document.DocumentElement);
        }


        /// -----------------------------------------------------------
        /// <summary>
        /// Inplace pre-order recursive alphabetical sorting of the XmlNodes child 
        /// elements and <see cref="System.Xml.XmlAttributeCollection" />.
        /// </summary>
        /// <param name="rootNode">The root to be sorted.</param>
        /// -----------------------------------------------------------
        public static void SortXml(XmlNode rootNode)
        {
            SortAttributes(rootNode.Attributes);
            SortElements(rootNode);
            foreach (XmlNode childNode in rootNode.ChildNodes)
            {
                SortXml(childNode);
            }
        }

        /// -----------------------------------------------------------
        /// <summary>
        /// Sorts an attributes collection alphabetically.
        /// It uses the bubble sort algorithm.
        /// </summary>
        /// <param name="attribCol">The attribute collection to be sorted.</param>
        /// -----------------------------------------------------------
        public static void SortAttributes(XmlAttributeCollection attribCol)
        {
            if (attribCol == null)
                return;

            bool hasChanged = true;
            while (hasChanged)
            {
                hasChanged = false;
                for (int i = 1; i < attribCol.Count; i++)
                {
                    if (String.Compare(attribCol[i].Name, attribCol[i - 1].Name, true) < 0)
                    {
                        //Replace
                        attribCol.InsertBefore(attribCol[i], attribCol[i - 1]);
                        hasChanged = true;
                    }
                }
            }

        }

        /// -----------------------------------------------------------
        /// <summary>
        /// Sorts a <see cref="XmlNodeList" /> alphabetically, by the names of the elements.
        /// It uses the bubble sort algorithm.
        /// </summary>
        /// <param name="node">The node in which its childNodes are to be sorted.</param>
        /// -----------------------------------------------------------
        public static void SortElements(XmlNode node)
        {
            foreach (XmlNode childNode in node.ChildNodes)
            {
                SortXml(childNode);
            }
            // sort elements
            //bool changed = true;
            //while (changed)
            //{
            //    changed = false;
            //    for (int i = 1; i < node.ChildNodes.Count; i++)
            //    {
            //        if (String.Compare(node.ChildNodes[i].Name, node.ChildNodes[i - 1].Name, true) < 0)
            //        {
            //            //Replace:
            //            node.InsertBefore(node.ChildNodes[i], node.ChildNodes[i - 1]);
            //            changed = true;
            //        }
            //    }
            //}
        }

    }
}
