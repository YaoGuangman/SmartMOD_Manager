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
        /// <summary>
        /// 构造函数，获取当前窗口颜色样式
        /// </summary>
        /// <param name="setStyleFormColor"></param>
        public About(string setStyleFormColor)
        {
            InitializeComponent();

            //获取当前窗口颜色样式
            styleFormColor = setStyleFormColor;
        }

        /// <summary>
        /// 用来确定当前窗口背景颜色（浅色模式、深色模式），默认为浅色模式。
        /// </summary>
        private string styleFormColor = "浅色模式";

        /// <summary>
        /// 初始化加载本地化语言，设置当前窗口颜色样式
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void About_Load(object sender, EventArgs e)
        {
            #region 【读取本地化内容，修改窗体文字】
            //如果本地化文件AppLanguage.xml存在，则读取
            string xmlFilePath = Application.StartupPath + "\\AppLanguage.xml";
            if (File.Exists(xmlFilePath))
            {
                this.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "About");
                label_Title.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "label_Title").Replace("\\n", "\n");
                richTextBox_Info.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "richTextBox_Info").Replace("\\n", "\n");
                button_Close.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "button_Close").Replace("\\n", "\n");
            }
            #endregion

            #region 【设置窗口颜色样式】
            //设置当前窗口颜色样式
            if (styleFormColor == "深色模式")
            {
                this.BackColor = Color.FromArgb(32, 32, 35);
                richTextBox_Info.BackColor = Color.FromArgb(23, 23, 26);
                label_Title.ForeColor = richTextBox_Info.ForeColor = Color.LightGray;
                button_Close.BackColor = Color.FromArgb(23, 23, 26);
            }
            else
            {
                this.BackColor = Color.White;
                richTextBox_Info.BackColor = Color.FromArgb(245, 245, 245);
                label_Title.ForeColor = richTextBox_Info.ForeColor = Color.Black;
                button_Close.BackColor = Color.FromArgb(51, 60, 78);
            }
            #endregion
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
