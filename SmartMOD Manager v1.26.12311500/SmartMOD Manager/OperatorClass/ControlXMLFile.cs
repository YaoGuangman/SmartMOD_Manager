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
        /// <returns>成功则子节点值，否则为null</returns>
        public static string ReadXMLNodeValue(string xmlFilePath, string father, string son)
        {
            try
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
            catch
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
        /// <returns>成功返回true，否则为false</returns>
        public static bool WriteXMLNodeValue(string xmlFilePath, string father, string son, string value)
        {
            try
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
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 添加子节点和设置XML节点值【未使用】
        /// </summary>
        /// <param name="xmlFilePath">XML文件路径</param>
        /// <param name="father">父节点名</param>
        /// <param name="son">子节点名</param>
        /// <param name="value">子节点值</param>
        /// <returns></returns>
        public static bool AddXMLNodeAndValue(string xmlFilePath, string father, string son, string value)
        {
            try
            {
                if (File.Exists(xmlFilePath))
                {
                    //如果存在文件
                    XmlDocument xmlDocument = new XmlDocument();
                    xmlDocument.Load(xmlFilePath);
                    XmlNode xmlFatherNode = xmlDocument.SelectSingleNode(father);
                    XmlElement xmlSonNode = xmlDocument.CreateElement(son);//创建一个子节点
                    xmlSonNode.InnerText = value;//设置子节点值 
                    xmlFatherNode.AppendChild(xmlSonNode);//添加到父亲节点中 
                    xmlDocument.Save(xmlFilePath);
                }
                return true;
            }
            catch
            {
                return false;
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
