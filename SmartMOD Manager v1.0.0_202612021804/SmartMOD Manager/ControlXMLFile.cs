using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;//引入XML命名空间
using System.Collections;//
using System.IO;//

namespace SmartMOD_Manager
{
    /// <summary>
    /// XML文件读写类
    /// </summary>
    public class ControlXMLFile
    {
        /// <summary>
        /// 读取XML节点值
        /// </summary>
        /// <param name="xmlFilePath">XML文件路径</param>
        /// <param name="father">父节点名</param>
        /// <param name="son">子节点名</param>
        /// <returns>子节点值</returns>
        public static string ReadXMLNodeValue(string xmlFilePath, string father, string son)
        {
            if (File.Exists(xmlFilePath))
            {
                string nodeValue = "";
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.Load(xmlFilePath);
                XmlNode xmlFatherNode = xmlDocument.SelectSingleNode(father);
                XmlNodeList xmlSonNodeList = xmlFatherNode.ChildNodes;
                foreach (XmlNode xmlSonNode in xmlSonNodeList)
                {
                    if (xmlSonNode.Name == son)
                    {
                        nodeValue = xmlSonNode.InnerText;
                    }
                }
                return nodeValue;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 写入XML节点值
        /// </summary>
        /// <param name="xmlFilePath">XML文件路径</param>
        /// <param name="father">父节点名</param>
        /// <param name="son">子节点名</param>
        /// <param name="value">子节点值</param>
        public static void WriteXMLNodeValue(string xmlFilePath, string father, string son, string value)
        {
            if (File.Exists(xmlFilePath))
            {
                //如果存在文件
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.Load(xmlFilePath);
                XmlNode xmlFatherNode = xmlDocument.SelectSingleNode(father);
                XmlNodeList xmlSonNodeList = xmlFatherNode.ChildNodes;
                foreach (XmlNode xmlSonNode in xmlSonNodeList)
                {
                    if (xmlSonNode.Name == son)
                    {
                        xmlSonNode.InnerText = value;
                    }
                }
                xmlDocument.Save(xmlFilePath);
            }
        }
    }
}

//--------------------------------------------------------------------------------------------------------------------------------------------------------------------
//------------------------------------------------------------------------  XML配置文件结构      ---------------------------------------------------------------------
//------------------------------------------------------------------------  <father>             ---------------------------------------------------------------------
//------------------------------------------------------------------------     <son1>123</son1>  ---------------------------------------------------------------------
//------------------------------------------------------------------------     <son2>ABC</son1>  ---------------------------------------------------------------------
//------------------------------------------------------------------------     .......           ---------------------------------------------------------------------
//------------------------------------------------------------------------  <father>             ---------------------------------------------------------------------
//--------------------------------------------------------------------------------------------------------------------------------------------------------------------
