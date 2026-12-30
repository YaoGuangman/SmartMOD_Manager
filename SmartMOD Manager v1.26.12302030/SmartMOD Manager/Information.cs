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
    public partial class Information : Form
    {
        /// <summary>
        /// 构造函数，获取选择的MOD文件夹路径，获取当前窗口颜色样式
        /// </summary>
        /// <param name="selectMODFolderPath">选择的MOD文件夹路径</param>
        /// <param name="setStyleFormColor">窗体显示样式</param>
        public Information(string selectMODFolderPath, string setStyleFormColor)
        {
            InitializeComponent();

            //获取需要查看信息的MOD文件夹路径
            modFolderPath = selectMODFolderPath;

            //获取当前窗口颜色样式
            styleFormColor = setStyleFormColor;
        }

        /// <summary>
        /// 需要查看信息的MOD文件夹路径
        /// </summary>
        private string modFolderPath = null;

        /// <summary>
        /// 【缓存】目录内图片文件路径列表
        /// </summary>
        private List<string> imageFilePathList = new List<string>();

        /// <summary>
        /// 用来确定当前窗口颜色样式（浅色模式、深色模式），默认为浅色模式。
        /// </summary>
        private string styleFormColor = "浅色模式";

        /// <summary>
        /// 初始化加载本地化语言，设置当前窗口颜色样式；获取指定目录内图片文件路径列表、文字说明信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Manual_Load(object sender, EventArgs e)
        {
            #region 【读取本地化内容】
            //如果本地化文件存在，则读取默认信息
            string xmlFilePath = Application.StartupPath + "\\AppLanguage.xml";
            if (File.Exists(xmlFilePath))
            {
                this.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "Information");
                richTextBox_TXTInfo.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "richTextBox_TXTInfo").Replace("\\n", "\n");
            }
            #endregion

            #region 【设置窗口颜色样式】
            //设置当前窗口颜色样式
            if (styleFormColor == "深色模式")
            {
                this.BackColor = Color.FromArgb(32, 32, 35);
                richTextBox_TXTInfo.BackColor = Color.FromArgb(23, 23, 26);
                richTextBox_TXTInfo.ForeColor = Color.LightGray;
            }
            else
            {
                this.BackColor = Color.FromArgb(51, 60, 78);
                richTextBox_TXTInfo.BackColor = Color.White;
                richTextBox_TXTInfo.ForeColor = Color.Black;
            }
            #endregion

            #region 【读取MOD信息文件夹内容，加载图片列表和txt文本信息内容】
            //需要查看信息的MOD文件夹路径，如果不为空，则加载图片和文字信息
            if (modFolderPath != null)
            {
                //遍历将子目录内的所有文件的路径信息，判断判断是否是jpg或txt，并加载图片和文字信息
                ControlALLFile controlAllFile = new ControlALLFile(modFolderPath + "\\SMM_MANUAL", true);
                List<string> filePathList = controlAllFile.FilePathList;//获取子目录内文件的路径到List<string>
                foreach (string filePath in filePathList)
                {
                    //获取文件扩展名，判断是否是jpg，或者txt
                    if (Path.GetExtension(filePath) == ".jpg")
                    {
                        //如果是jpg，则加入图片列表
                        imageFilePathList.Add(filePath);
                    }
                    else if (Path.GetExtension(filePath) == ".txt")
                    {
                        //如果是txt，则设置richTextBox内文字内容
                        richTextBox_TXTInfo.Text = ControlTXTFile.ReadAllText(filePath);
                    }
                }

                //如果存在信息文件，则设置默认图片为第一张
                if (imageFilePathList != null && imageFilePathList.Count > 0)
                {
                    pictureBox_PicInfo.Image = Image.FromFile(imageFilePathList[0]);
                }

                //标题栏信息更新
                this.Text = "[" + modFolderPath + "] " + this.Text;
            }
            #endregion
        }

        #region 【通过索引导航查看图片】
        /// <summary>
        /// 【缓存】图片索引
        /// </summary>
        private int index = 0;

        /// <summary>
        /// 查看前一张图
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_left_Click(object sender, EventArgs e)
        {
            if (index > 0)
            {
                index--;
                pictureBox_PicInfo.Image = Image.FromFile(imageFilePathList[index]);
            }
        }

        /// <summary>
        /// 查看后一张图
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_right_Click(object sender, EventArgs e)
        {
            if (index < imageFilePathList.Count - 1)
            {
                index++;
                pictureBox_PicInfo.Image = Image.FromFile(imageFilePathList[index]);
            }
        }
        #endregion
    }
}
