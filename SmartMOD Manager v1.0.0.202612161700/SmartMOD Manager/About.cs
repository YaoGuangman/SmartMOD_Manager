using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;//

namespace SmartMOD_Manager
{
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 加载本地化语言
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void About_Load(object sender, EventArgs e)
        {
            //如果本地化文件存在，则读取
            string xmlFilePath = Application.StartupPath + "\\AppLanguage.xml";
            if (File.Exists(xmlFilePath))
            {
                this.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "About");
                label_Title.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "label_Title").Replace("\\n", "\n");
                richTextBox_Info.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "richTextBox_Info").Replace("\\n", "\n");
                button_Close.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "button_Close").Replace("\\n", "\n");
            }
        }

        /// <summary>
        /// 打开网址
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/YaoGuangman/SmartMOD_Manager");
        }

        /// <summary>
        /// 打开email
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("mailto:yao.gm@outlook.com");
        }

        /// <summary>
        /// 关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
