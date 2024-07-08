using System;
using System.Xml;

namespace WindowsApplication1
{
    class Helper {
        public static XmlNode AddG2SElement(string tagName, XmlNode parent) {
            return AddElement("g2s", "http://www.gamingstandards.com/g2s/schemas/v1.0.3", tagName, parent);
        }

        public static XmlNode AddPCElement(string tagName, XmlNode parent)
        {
            return AddElement("igtPC", "http://g2s.igt.com/playerContext/v1.0.0", tagName, parent);
        }

        public static XmlNode AddGenericElement(string nsPrefix, string nsUri, string tagName, XmlNode parent)
        {
            return AddElement(nsPrefix, nsUri, tagName, parent);
        }

        public static XmlNode AddG2SAttribute(string attributeName, string attributeValue, XmlNode parent) {
            return AddAttribute("g2s", "http://www.gamingstandards.com/g2s/schemas/v1.0.3", attributeName, attributeValue, parent);
        }

        public static XmlNode AddPCAttribute(string attributeName, string attributeValue, XmlNode parent)
        {
            return AddAttribute("igtPC", "http://g2s.igt.com/playerContext/v1.0.0", attributeName, attributeValue, parent);
        }

        public static XmlNode AddGenericAttribute(string nsPrefix, string nsUri, string attributeName, string attributeValue, XmlNode parent)
        {
            return AddAttribute(nsPrefix, nsUri, attributeName, attributeValue, parent);
        }

        public static XmlNode AddElement(string nameSpace, string version, string tagName, XmlNode parent) {
            XmlNode node = parent.OwnerDocument.CreateElement(nameSpace, tagName, version);
            parent.AppendChild(node);
            return node;
        }

        public static XmlNode AddAttribute(string nameSpace, string version, string attributeName, string attributeValue, XmlNode parent) {
            XmlAttribute attribute;
            attribute = parent.OwnerDocument.CreateAttribute(nameSpace, attributeName, version);
            attribute.Value = attributeValue;
            parent.Attributes.Append(attribute);
            return attribute;
        }

        /// <summary>
        /// Returns an array of items to be added to the combo box, or null.
        /// </summary>
        /// @Nic Herndon
        /// <param name="row">The index of the row.</param>
        /// <returns>Array of items to be added to the combo box.</returns>
        //public static string[] discreteAttributeValues(int row) {
        public static string[] discreteAttributeValues(string attributeType, string eventClass) {
            string[] items = null;
            switch (attributeType) {
                case "algorithmTypes":
                    items = new string[] { "G2S_CRC16", "G2S_CRC32", "G2S_MD5", "G2S_SHA1", "G2S_SHA256", "G2S_SHA384", "G2S_SHA512" };
                    break;
                case "applyConditions":
                    items = new string[] { "G2S_immediate", "G2S_disable", "G2S_egmAction", "G2S_cancel" };
                    break;
                case "bonusPayMethods":
                    items = new string[] { "G2S_payAny", "G2S_payCredit", "G2S_payHandpay", "G2S_payVoucher", "G2S_payWat" };
                    break;
                case "boolean":
                    items = new string[] { "true", "false" };
                    break;
                case "creditTypes":
                    items = new string[] { "G2S_cashable", "G2S_promo", "G2S_nonCash" };
                    break;
                case "deviceClass":
                    items = new string[] { "G2S_all", "G2S_cabinet", "G2S_commConfig", "G2S_communications", "G2S_download", "G2S_eventHandler", "G2S_gamePlay", "G2S_gat", "G2S_meters", "G2S_optionConfig", "G2S_bonus", "G2S_idReader", "G2S_player", "G2S_printer" };
                    break;
                case "disableConditions":
                    items = new string[] { "G2S_none", "G2S_immediate", "G2S_zeroCredits", "G2S_idle" };
                    break;
                case "eventCode":
                    switch (eventClass) {
                        #region eventClasses
                        case "G2S_all":
                            items = new string[] { "G2S_all", "G2S_APE001", "G2S_APE002",
                                    // communications
                                    "G2S_CME001", "G2S_CME002", "G2S_CME003", "G2S_CME004", "G2S_CME005", "G2S_CME006", "G2S_CME099", "G2S_CME100", "G2S_CME101", "G2S_CME102", "G2S_CME103", "G2S_CME104", "G2S_CME105", "G2S_CME110", "G2S_CME111", "G2S_CME112", "G2S_CME113", "G2S_CME120", "G2S_CME121", "G2S_CME122",
                                    // cabinet
                                    "G2S_CBE001", "G2S_CBE002", "G2S_CBE003", "G2S_CBE004", "G2S_CBE005", "G2S_CBE006", "G2S_CBE009", "G2S_CBE010", "G2S_CBE101", "G2S_CBE102", "G2S_CBE103", "G2S_CBE104", "G2S_CBE105", "G2S_CBE106", "G2S_CBE201", "G2S_CBE202", "G2S_CBE203", "G2S_CBE204", "G2S_CBE205", "G2S_CBE206", "G2S_CBE207", "G2S_CBE208", "G2S_CBE209", "G2S_CBE210", "G2S_CBE211", "G2S_CBE301", "G2S_CBE302", "G2S_CBE303", "G2S_CBE304", "G2S_CBE305", "G2S_CBE306", "G2S_CBE307", "G2S_CBE308", "G2S_CBE309", "G2S_CBE310", "G2S_CBE311", "G2S_CBE312", "G2S_CBE313", "G2S_CBE314", "G2S_CBE326", "G2S_CBE327", "G2S_CBE315", "G2S_CBE401", "G2S_CBE402", "G2S_CBE316", "G2S_CBE317", "G2S_CBE318", "G2S_CBE319", "G2S_CBE320", "G2S_CBE321", "G2S_CBE322", "G2S_CBE323", "G2S_CBE324", "G2S_CBE325",
                                    // eventHandler
                                    "G2S_EHE001", "G2S_EHE002", "G2S_EHE003", "G2S_EHE004", "G2S_EHE005", "G2S_EHE006", "G2S_EHE101", "G2S_EHE102", "G2S_EHE103",
                                    // meters
                                    "G2S_MTE100", "G2S_MTE101",
                                    // gamePlay
                                    "G2S_GPE001", "G2S_GPE002", "G2S_GPE003", "G2S_GPE004", "G2S_GPE005", "G2S_GPE006", "G2S_GPE099", "G2S_GPE101", "G2S_GPE102", "G2S_GPE103", "G2S_GPE104", "G2S_GPE105", "G2S_GPE106", "G2S_GPE107", "G2S_GPE108", "G2S_GPE109", "G2S_GPE110", "G2S_GPE111", "G2S_GPE112", "G2S_GPE113", "G2S_GPE201", "G2S_GPE202",
                                    // commConfig
                                    "G2S_CCE001", "G2S_CCE002", "G2S_CCE003", "G2S_CCE004", "G2S_CCE101", "G2S_CCE102", "G2S_CCE103", "G2S_CCE104", "G2S_CCE105", "G2S_CCE106", "G2S_CCE107", "G2S_CCE108", "G2S_CCE109", "G2S_CCE110",
                                    // optionConfig
                                    "G2S_OCE001", "G2S_OCE002", "G2S_OCE003", "G2S_OCE004", "G2S_OCE101", "G2S_OCE102", "G2S_OCE103", "G2S_OCE104", "G2S_OCE105", "G2S_OCE106", "G2S_OCE107", "G2S_OCE108", "G2S_OCE109", "G2S_OCE110",
                                    // download    
                                    "G2S_DLE001", "G2S_DLE002", "G2S_DLE003", "G2S_DLE004", "G2S_DLE005", "G2S_DLE006", "G2S_DLE007", "G2S_DLE008", "G2S_DLE101", "G2S_DLE102", "G2S_DLE103", "G2S_DLE104", "G2S_DLE105", "G2S_DLE106", "G2S_DLE107", "G2S_DLE108", "G2S_DLE109", "G2S_DLE110", "G2S_DLE120", "G2S_DLE121", "G2S_DLE122", "G2S_DLE123", "G2S_DLE124", "G2S_DLE125", "G2S_DLE140", "G2S_DLE201", "G2S_DLE202", "G2S_DLE203", "G2S_DLE204", "G2S_DLE205", "G2S_DLE206", "G2S_DLE207", "G2S_DLE208", "G2S_DLE209", "G2S_DLE210", "G2S_DLE211", "G2S_DLE212", "G2S_DLE213", "G2S_DLE301", "G2S_DLE302", "G2S_DLE303", "G2S_DLE304", "G2S_DLE305",
                                    // gat
                                    "G2S_GAE005", "G2S_GAE006", "G2S_GAE101", "G2S_GAE102", "G2S_GAE103", "G2S_GAE104", "G2S_GAE105", "G2S_GAE106", "G2S_GAE107",
                                    // bonus
                                    "G2S_BNE001", "G2S_BNE002", "G2S_BNE003", "G2S_BNE004", "G2S_BNE005", "G2S_BNE006", "G2S_BNE007", "G2S_BNE008", "G2S_BNE101", "G2S_BNE102", "G2S_BNE103", "G2S_BNE104", "G2S_BNE105", "G2S_BNE106", "G2S_BNE107", "G2S_BNE108", "G2S_BNE109",
                                    // idReader
                                    "G2S_IDE001", "G2S_IDE002", "G2S_IDE003", "G2S_IDE004", "G2S_IDE005", "G2S_IDE006", "G2S_IDE099", "G2S_IDE101", "G2S_IDE102", "G2S_IDE103", "G2S_IDE104", "G2S_IDE105", "G2S_IDE106", "G2S_IDE107", "G2S_IDE108", "G2S_IDE901", "G2S_IDE902", "G2S_IDE903", "G2S_IDE904", "G2S_IDE905", "G2S_IDE906", "G2S_IDE907",
                                    // player
                                    "G2S_PRE001", "G2S_PRE002", "G2S_PRE003", "G2S_PRE004", "G2S_PRE005", "G2S_PRE006", "G2S_PRE100", "G2S_PRE101", "G2S_PRE102", "G2S_PRE103", "G2S_PRE104", "G2S_PRE105", "G2S_PRE106", "G2S_PRE107", "G2S_PRE108", "G2S_PRE109", "G2S_PRE110", "G2S_PRE111", "G2S_PRE112", "G2S_PRE113", "G2S_PRE114", "G2S_PRE115", "G2S_PRE116", "G2S_PRE117", "G2S_PRE118", "G2S_PRE119", "G2S_PRE120",
                                    // printer
                                    "G2S_PTE001", "G2S_PTE002", "G2S_PTE003", "G2S_PTE004", "G2S_PTE005", "G2S_PTE006", "G2S_PTE099", "G2S_PTE101", "G2S_PTE102", "G2S_PTE103", "G2S_PTE201", "G2S_PTE202", "G2S_PTE203", "G2S_PTE204", "G2S_PTE205", "G2S_PTE206", "G2S_PTE207", "G2S_PTE901", "G2S_PTE902", "G2S_PTE903", "G2S_PTE904", "G2S_PTE905", "G2S_PTE906", "G2S_PTE907" };
                            break;
                        case "G2S_communications":
                            items = new string[] { "G2S_all", "G2S_CME001", "G2S_CME002", "G2S_CME003", "G2S_CME004", "G2S_CME005", "G2S_CME006", "G2S_CME099", "G2S_CME100", "G2S_CME101", "G2S_CME102", "G2S_CME103", "G2S_CME104", "G2S_CME105", "G2S_CME110", "G2S_CME111", "G2S_CME112", "G2S_CME113", "G2S_CME120", "G2S_CME121", "G2S_CME122" };
                            break;
                        case "G2S_cabinet":
                            items = new string[] { "G2S_all", "G2S_CBE001", "G2S_CBE002", "G2S_CBE003", "G2S_CBE004", "G2S_CBE005", "G2S_CBE006", "G2S_CBE009", "G2S_CBE010", "G2S_CBE101", "G2S_CBE102", "G2S_CBE103", "G2S_CBE104", "G2S_CBE105", "G2S_CBE106", "G2S_CBE201", "G2S_CBE202", "G2S_CBE203", "G2S_CBE204", "G2S_CBE205", "G2S_CBE206", "G2S_CBE207", "G2S_CBE208", "G2S_CBE209", "G2S_CBE210", "G2S_CBE211", "G2S_CBE301", "G2S_CBE302", "G2S_CBE303", "G2S_CBE304", "G2S_CBE305", "G2S_CBE306", "G2S_CBE307", "G2S_CBE308", "G2S_CBE309", "G2S_CBE310", "G2S_CBE311", "G2S_CBE312", "G2S_CBE313", "G2S_CBE314", "G2S_CBE326", "G2S_CBE327", "G2S_CBE315", "G2S_CBE401", "G2S_CBE402", "G2S_CBE316", "G2S_CBE317", "G2S_CBE318", "G2S_CBE319", "G2S_CBE320", "G2S_CBE321", "G2S_CBE322", "G2S_CBE323", "G2S_CBE324", "G2S_CBE325" };
                            break;
                        case "G2S_eventHandler":
                            items = new string[] { "G2S_all", "G2S_EHE001", "G2S_EHE002", "G2S_EHE003", "G2S_EHE004", "G2S_EHE005", "G2S_EHE006", "G2S_EHE101", "G2S_EHE102", "G2S_EHE103" };
                            break;
                        case "G2S_meters":
                            items = new string[] { "G2S_all", "G2S_MTE100", "G2S_MTE101" };
                            break;
                        case "G2S_gamePlay":
                            items = new string[] { "G2S_all", "G2S_GPE001", "G2S_GPE002", "G2S_GPE003", "G2S_GPE004", "G2S_GPE005", "G2S_GPE006", "G2S_GPE099", "G2S_GPE101", "G2S_GPE102", "G2S_GPE103", "G2S_GPE104", "G2S_GPE105", "G2S_GPE106", "G2S_GPE107", "G2S_GPE108", "G2S_GPE109", "G2S_GPE110", "G2S_GPE111", "G2S_GPE112", "G2S_GPE113", "G2S_GPE201", "G2S_GPE202" };
                            break;
                        case "G2S_commConfig":
                            items = new string[] { "G2S_all", "G2S_CCE001", "G2S_CCE002", "G2S_CCE003", "G2S_CCE004", "G2S_CCE101", "G2S_CCE102", "G2S_CCE103", "G2S_CCE104", "G2S_CCE105", "G2S_CCE106", "G2S_CCE107", "G2S_CCE108", "G2S_CCE109", "G2S_CCE110" };
                            break;
                        case "G2S_optionConfig":
                            items = new string[] { "G2S_all", "G2S_OCE001", "G2S_OCE002", "G2S_OCE003", "G2S_OCE004", "G2S_OCE101", "G2S_OCE102", "G2S_OCE103", "G2S_OCE104", "G2S_OCE105", "G2S_OCE106", "G2S_OCE107", "G2S_OCE108", "G2S_OCE109", "G2S_OCE110" };
                            break;
                        case "G2S_download":
                            items = new string[] { "G2S_all", "G2S_DLE001", "G2S_DLE002", "G2S_DLE003", "G2S_DLE004", "G2S_DLE005", "G2S_DLE006", "G2S_DLE007", "G2S_DLE008", "G2S_DLE101", "G2S_DLE102", "G2S_DLE103", "G2S_DLE104", "G2S_DLE105", "G2S_DLE106", "G2S_DLE107", "G2S_DLE108", "G2S_DLE109", "G2S_DLE110", "G2S_DLE120", "G2S_DLE121", "G2S_DLE122", "G2S_DLE123", "G2S_DLE124", "G2S_DLE125", "G2S_DLE140", "G2S_DLE201", "G2S_DLE202", "G2S_DLE203", "G2S_DLE204", "G2S_DLE205", "G2S_DLE206", "G2S_DLE207", "G2S_DLE208", "G2S_DLE209", "G2S_DLE210", "G2S_DLE211", "G2S_DLE212", "G2S_DLE213", "G2S_DLE301", "G2S_DLE302", "G2S_DLE303", "G2S_DLE304", "G2S_DLE305" };
                            break;
                        case "G2S_handpay":
                            items = new string[] { "G2S_all", "G2S_JPE001", "G2S_JPE002", "G2S_JPE003", "G2S_JPE004", "G2S_JPE005", "G2S_JPE006", "G2S_JPE101", "G2S_JPE102", "G2S_JPE103", "G2S_JPE104", "G2S_JPE105", "G2S_JPE106" };
                            break;
                        case "G2S_coinAcceptor":
                            items = new string[] { "G2S_all", "G2S_CAE001", "G2S_CAE002", "G2S_CAE003", "G2S_CAE004", "G2S_CAE005", "G2S_CAE006", "G2S_CAE099", "G2S_CAE101", "G2S_CAE102", "G2S_CAE103", "G2S_CAE104", "G2S_CAE105", "G2S_CAE106", "G2S_CAE107", "G2S_CAE108", "G2S_CAE109", "G2S_CAE901", "G2S_CAE902", "G2S_CAE903", "G2S_CAE904", "G2S_CAE905", "G2S_CAE906", "G2S_CAE907", "G2S_CAE908" };
                            break;
                        case "G2S_noteAcceptor":
                            items = new string[] { "G2S_all", "G2S_NAE001", "G2S_NAE002", "G2S_NAE003", "G2S_NAE004", "G2S_NAE005", "G2S_NAE006", "G2S_NAE099", "G2S_NAE101", "G2S_NAE102", "G2S_NAE103", "G2S_NAE104", "G2S_NAE105", "G2S_NAE106", "G2S_NAE107", "G2S_NAE108", "G2S_NAE109", "G2S_NAE110", "G2S_NAE111", "G2S_NAE112", "G2S_NAE113", "G2S_NAE114", "G2S_NAE115", "G2S_NAE116", "G2S_NAE117", "G2S_NAE901", "G2S_NAE902", "G2S_NAE903", "G2S_NAE904", "G2S_NAE905", "G2S_NAE906", "G2S_NAE907", "G2S_NAE908" };
                            break;
                        case "G2S_hopper":
                            items = new string[] { "G2S_all", "G2S_HPE001", "G2S_HPE002", "G2S_HPE003", "G2S_HPE004", "G2S_HPE005", "G2S_HPE006", "G2S_HPE099", "G2S_HPE101", "G2S_HPE102", "G2S_HPE103", "G2S_HPE104", "G2S_HPE105", "G2S_HPE106", "G2S_HPE107", "G2S_HPE108", "G2S_HPE109", "G2S_HPE110", "G2S_HPE111", "G2S_HPE112", "G2S_HPE113", "G2S_HPE901", "G2S_HPE902", "G2S_HPE903", "G2S_HPE904", "G2S_HPE905", "G2S_HPE906", "G2S_HPE907", "G2S_HPE908" };
                            break;
                        case "G2S_noteDispenser":
                            items = new string[] { "G2S_all", "G2S_NDE001", "G2S_NDE002", "G2S_NDE003", "G2S_NDE004", "G2S_NDE005", "G2S_NDE006", "G2S_NDE099", "G2S_NDE101", "G2S_NDE102", "G2S_NDE103", "G2S_NDE104", "G2S_NDE105", "G2S_NDE106", "G2S_NDE107", "G2S_NDE108", "G2S_NDE109", "G2S_NDE110", "G2S_NDE111", "G2S_NDE901", "G2S_NDE902", "G2S_NDE903", "G2S_NDE904", "G2S_NDE905", "G2S_NDE906", "G2S_NDE907", "G2S_NDE908" };
                            break;
                        case "G2S_printer":
                            items = new string[] { "G2S_all", "G2S_PTE001", "G2S_PTE002", "G2S_PTE003", "G2S_PTE004", "G2S_PTE005", "G2S_PTE006", "G2S_PTE099", "G2S_PTE101", "G2S_PTE102", "G2S_PTE103", "G2S_PTE201", "G2S_PTE202", "G2S_PTE203", "G2S_PTE204", "G2S_PTE205", "G2S_PTE206", "G2S_PTE207", "G2S_PTE901", "G2S_PTE902", "G2S_PTE903", "G2S_PTE904", "G2S_PTE905", "G2S_PTE906", "G2S_PTE907" };
                            break;
                        case "G2S_progressive":
                            items = new string[] { "G2S_all", "G2S_PGE001", "G2S_PGE002", "G2S_PGE003", "G2S_PGE004", "G2S_PGE005", "G2S_PGE006", "G2S_PGE009", "G2S_PGE010", "G2S_PGE101", "G2S_PGE102", "G2S_PGE103", "G2S_PGE104", "G2S_PGE105", "G2S_PGE106" };
                            break;
                        case "G2S_idReader":
                            items = new string[] { "G2S_all", "G2S_IDE001", "G2S_IDE002", "G2S_IDE003", "G2S_IDE004", "G2S_IDE005", "G2S_IDE006", "G2S_IDE099", "G2S_IDE101", "G2S_IDE102", "G2S_IDE103", "G2S_IDE104", "G2S_IDE105", "G2S_IDE106", "G2S_IDE107", "G2S_IDE108", "G2S_IDE901", "G2S_IDE902", "G2S_IDE903", "G2S_IDE904", "G2S_IDE905", "G2S_IDE906", "G2S_IDE907" };
                            break;
                        case "G2S_bonus":
                            items = new string[] { "G2S_all", "G2S_BNE001", "G2S_BNE002", "G2S_BNE003", "G2S_BNE004", "G2S_BNE005", "G2S_BNE006", "G2S_BNE007", "G2S_BNE008", "G2S_BNE101", "G2S_BNE102", "G2S_BNE103", "G2S_BNE104", "G2S_BNE105", "G2S_BNE106", "G2S_BNE107", "G2S_BNE108", "G2S_BNE109" };
                            break;
                        case "G2S_player":
                            items = new string[] { "G2S_all", "G2S_PRE001", "G2S_PRE002", "G2S_PRE003", "G2S_PRE004", "G2S_PRE005", "G2S_PRE006", "G2S_PRE100", "G2S_PRE101", "G2S_PRE102", "G2S_PRE103", "G2S_PRE104", "G2S_PRE105", "G2S_PRE106", "G2S_PRE107", "G2S_PRE108", "G2S_PRE109", "G2S_PRE110", "G2S_PRE111", "G2S_PRE112", "G2S_PRE113", "G2S_PRE114", "G2S_PRE115", "G2S_PRE116", "G2S_PRE117", "G2S_PRE118", "G2S_PRE119", "G2S_PRE120" };
                            break;
                        case "G2S_voucher":
                            items = new string[] { "G2S_all", "G2S_VCE001", "G2S_VCE002", "G2S_VCE003", "G2S_VCE004", "G2S_VCE005", "G2S_VCE006", "G2S_VCE009", "G2S_VCE010", "G2S_VCE101", "G2S_VCE102", "G2S_VCE103", "G2S_VCE105", "G2S_VCE106", "G2S_VCE107", "G2S_VCE108", "G2S_VCE109", "G2S_VCE111" };
                            break;
                        case "G2S_wat":
                            items = new string[] { "G2S_all", "G2S_WTE001", "G2S_WTE002", "G2S_WTE003", "G2S_WTE004", "G2S_WTE005", "G2S_WTE006", "G2S_WTE009", "G2S_WTE010", "G2S_WTE101", "G2S_WTE102", "G2S_WTE103", "G2S_WTE104", "G2S_WTE105", "G2S_WTE106", "G2S_WTE107", "G2S_WTE108", "G2S_WTE109", "G2S_WTE110" };
                            break;
                        case "G2S_gat":
                            items = new string[] { "G2S_all", "G2S_GAE005", "G2S_GAE006", "G2S_GAE101", "G2S_GAE102", "G2S_GAE103", "G2S_GAE104", "G2S_GAE105", "G2S_GAE106", "G2S_GAE107" };
                            break;
                        case "G2S_central":
                            items = new string[] { "G2S_all", "G2S_CLE001", "G2S_CLE002", "G2S_CLE003", "G2S_CLE004", "G2S_CLE005", "G2S_CLE006", "G2S_CLE101", "G2S_CLE102", "G2S_CLE103", "G2S_CLE104" };
                            break;
                        #endregion
                    }
                    break;
                case "idGenders":
                    items = new string[] { "G2S_Female", "G2S_Male", "G2S_Unknown" };
                    break;
                case "idReaderTypes":
                    items = new string[] { "G2S_magCard", "G2S_proxCard", "G2S_fingerScan", "G2S_retinaScan", "G2S_smartCard", "G2S_barCode", "G2S_keyPad", "G2S_hollerith", "G2S_none" };
                    break;
                case "idRestricts":
                    items = new string[] { "G2S_thisId", "G2S_anyId", "G2S_none" };
                    break;
                case "idSources":
                    items = new string[] { "G2S_host", "G2S_self", "G2S_offLine", "G2S_none" };
                    break;
                case "idStates":
                    items = new string[] { "G2S_active", "G2S_inactive", "G2S_lost" };
                    break;
                case "idTypes":
                    items = new string[] { "G2S_player", "G2S_employee", "G2S_regulator", "G2S_vendor", "G2S_anonymous", "G2S_invalid", "G2S_unknown", "G2S_none" };
                    break;
                case "meterSubTypes":
                    items = new string[] { "G2S_onPeriodic", "G2S_onEOD" };
                    break;
                case "operModule":
                    items = new string[] { "G2S_install", "G2S_uninstall" };
                    break;
                case "operPackage":
                    items = new string[] { "G2S_install", "G2S_uninstall", "G2S_exec" };
                    break;
                case "operSystem":
                    items = new string[] { "G2S_disableEgm", "G2S_enableEgm", "G2S_resetEgm" };
                    break;
                case "timeoutActionTypes":
                    items = new string[] { "G2S_abort", "G2S_ignore" };
                    break;
                case "transferTypes":
                    items = new string[] { "G2S_downloadGet", "G2S_downloadPut", "G2S_uploadGet", "G2S_uploadPut" };
                    break;
            }
            return items;
        }
    }
}
