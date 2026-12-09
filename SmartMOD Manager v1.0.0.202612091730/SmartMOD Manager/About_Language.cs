using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;//
using System.IO;//

namespace SmartMOD_Manager
{
    /// <summary>
    /// 分解的类成员文件，用于设置本地化内容
    /// </summary>
    partial class About
    {
        /// <summary>
        /// 设置本地化内容
        /// </summary>
        /// <param name="xmlFilePath">本地化配置文件路径</param>
        public void GetMainFormLanguage(string xmlFilePath)
        {
            //如果本地化文件存在，则读取
            if (File.Exists(xmlFilePath))
            {
                this.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "About");
                label_Title.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "label_Title").Replace("\\n", "\n");
                richTextBox_Info.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "richTextBox_Info").Replace("\\n", "\n");
                button_Close.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "button_Close").Replace("\\n", "\n");
            }
        }
    }
}
