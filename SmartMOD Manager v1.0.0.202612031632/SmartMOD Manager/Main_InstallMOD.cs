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
    /// 分解的类成员文件
    /// </summary>
    partial class Main
    {
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        //---------------------------------------------------------------------------定义安装、卸载MOD的方法--------------------------------------------------------------
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// 【方法】安装MOD文件的方法
        /// </summary>
        /// <param name="folderName">选择安装的MOD子目录的名字</param>
        /// <param name="folderPath">选择安装的MOD子目录的路径</param>
        public void SetupMODFolder(string folderName, string folderPath)
        {
            //更新状态信息
            toolStripProgressBar1.Value = 0;

            //读取MODS内MOD子目录内所有文件信息的MODFileList.ini文件内容
            string[] pathFileList = ControlTXTFile.ReadAllLines(folderPath + "\\MODFileList.ini");//读取到数列
            if (pathFileList != null && pathFileList.Length > 0)
            {
                //时间戳
                string dateTimeString = DateTime.Now.ToString("yyyyMMddHHmmss") + "_";

                //遍历MODS内MOD子目录内所有文件信息列表，进行复制和删除操作
                foreach (string path in pathFileList)
                {
                    //设置文件路径
                    string gameFilePath = gameFolder + path;//游戏目录路径
                    string gameMODSFilePath = gameMODSFolder + "\\" + folderName + path;//MODS内MOD子目录内的文件路径
                    string gameBACKFilePath = gameBACKFolder + "\\" + dateTimeString + folderName + path;//BACK内MOD同名游戏备份子目录内的文件路径【子目录增加时间戳】

                    //复制游戏源文件，到BACK内MOD同名游戏备份子目录
                    ControlALLFile.CopyFile(gameFilePath, gameBACKFilePath, true);
                    //复制MODS内MOD子目录内的文件，到游戏目录
                    ControlALLFile.CopyFile(gameMODSFilePath, gameFilePath, true);
                }

                //设置文件夹路径
                string gameMODSSubFolder = gameMODSFolder + "\\" + folderName;//选择安装的MODS内MOD子目录的路径
                string gameDONESubFolder = gameDONEFolder + "\\" + dateTimeString + folderName;//需要备份的DONE内MOD子目录的路径（子目录增加时间戳）

                //移动完成安装的MODS内MOD子目录到DONE内MOD子目录
                ControlALLFile.MoveFolder(gameMODSSubFolder, gameDONESubFolder);

                //更新界面
                RefreshFormInfo(toolStripTextBox1.Text);

                //更新状态信息
                toolStripProgressBar1.Value = 100;
            }
            else
            {
                //未找到MOD文件树，则提示
                MessageBox.Show(messageBox_SetupMODError, messageBox_SetupMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);//【提示】未找到MOD文件树
            }
        }

        /// <summary>
        /// 【方法】卸载MOD文件的方法
        /// </summary>
        /// <param name="folderName">选择卸载的MOD子目录的名字</param>
        /// <param name="folderPath">选择卸载的MOD子目录的路径</param>
        public void UninsMODFolder(string folderName, string folderPath)
        {
            //更新状态信息
            toolStripProgressBar1.Value = 0;

            //读取DONE内MOD子目录内所有文件信息的MODFileList.ini文件内容
            string[] pathFileList = ControlTXTFile.ReadAllLines(folderPath + "\\MODFileList.ini");//读取txt文本记录到数列
            if (pathFileList != null && pathFileList.Length > 0)
            {
                //遍历DONE内MOD子目录内所有文件信息列表，进行复制和删除操作
                foreach (string path in pathFileList)
                {
                    //设置文件路径
                    string gameFilePath = gameFolder + path;//游戏目录路径
                    string gameBACKFilePath = gameBACKFolder + "\\" + folderName + path;//BACK内MOD同名游戏备份子目录内的文件路径

                    //先删除游戏目录内所有MOD文件
                    ControlALLFile.DeleteFile(gameFilePath);
                    //复制BACK内MOD同名游戏备份子目录内文件，到游戏目录
                    ControlALLFile.CopyFile(gameBACKFilePath, gameFilePath, true);
                }

                //设置文件夹路径
                string gameMODSSubFolder = gameMODSFolder + "\\" + folderName.Substring(folderName.IndexOf('_') + 1);//选择卸载的MODS内MOD子目录的路径【删除子目录时间戳】
                string gameDONESubFolder = gameDONEFolder + "\\" + folderName;
                string gameBACKSubFolder = gameBACKFolder + "\\" + folderName;

                //移动完成卸载的DONE内MOD子目录到MODS内MOD子目录，删除完成卸载的BACK内MOD同名游戏备份子目录
                ControlALLFile.MoveFolder(gameDONESubFolder, gameMODSSubFolder);
                ControlALLFile.DeleteFolder(gameBACKSubFolder, true);

                //更新界面
                RefreshFormInfo(toolStripTextBox1.Text);

                //更新状态信息
                toolStripProgressBar1.Value = 100;
            }
            else
            {
                //未找到MOD文件树,则提示
                MessageBox.Show(messageBox_UninsMODError, messageBox_UninsMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);//【提示】未找到MOD文件树
            }
        }
    }
}
