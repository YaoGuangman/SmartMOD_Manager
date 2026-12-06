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
        /// <param name="folderPath">选择安装的MOD子目录的路径</param>
        public void InstallMODFolder(string folderPath)
        {
            //获取选择安装的MOD子目录的名字
            string folderName = Path.GetFileName(folderPath);//Path.GetFileName方法：如果是文件，则为文件名含扩展名；如果是路径，则为路径最后一个目录字符之后的字符

            //读取MODS内MOD子目录内所有文件信息的MODFileList.ini文件内容
            string[] folderFileList = ControlTXTFile.ReadAllLines(folderPath + "\\MODFileList.ini");//读取到数列
            if (folderFileList != null && folderFileList.Length > 0)
            {
                //时间戳
                string dateTimeString = "【" + DateTime.Now.ToString("yyyyMMddHHmmss") + "】";

                //遍历MODS内MOD子目录内所有文件信息列表，进行复制和删除操作
                foreach (string file in folderFileList)
                {
                    //设置文件路径
                    string gameFilePath = gameFolder + file;//游戏目录路径
                    string gameMODSFilePath = gameMODSFolder + "\\" + folderName + file;//MODS内MOD子目录内的文件路径
                    string gameBACKFilePath = gameBACKFolder + "\\" + dateTimeString + folderName + file;//BACK内MOD同名游戏备份子目录内的文件路径【子目录增加时间戳】

                    //复制游戏源文件，到BACK内MOD同名游戏备份子目录
                    ControlALLFile.CopyFile(gameFilePath, gameBACKFilePath, true);
                    //复制MODS内MOD子目录内的文件，到游戏目录
                    ControlALLFile.CopyFile(gameMODSFilePath, gameFilePath, true);
                }

                //设置文件夹路径
                string gameMODSSubfolder = gameMODSFolder + "\\" + folderName;//选择安装的MODS内MOD子目录的路径
                string gameDONESubfolder = gameDONEFolder + "\\" + dateTimeString + folderName;//需要备份的DONE内MOD子目录的路径（子目录增加时间戳）

                //移动完成安装的MODS内MOD子目录到DONE内MOD子目录
                ControlALLFile.MoveFolder(gameMODSSubfolder, gameDONESubfolder);

                //更新ListView显示
                RefreshListView(toolStripTextBox1.Text);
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
        /// <param name="folderPath">选择卸载的MOD子目录的路径</param>
        public void UninstallMODFolder(string folderPath)
        {
            //获取选择卸载的MOD子目录的名字
            string folderName = Path.GetFileName(folderPath);//Path.GetFileName方法：如果是文件，则为文件名含扩展名；如果是路径，则为路径最后一个目录字符之后的字符

            //读取DONE内MOD子目录内所有文件信息的MODFileList.ini文件内容
            string[] folderFileList = ControlTXTFile.ReadAllLines(folderPath + "\\MODFileList.ini");//读取txt文本记录到数列
            if (folderFileList != null && folderFileList.Length > 0)
            {
                //遍历DONE内MOD子目录内所有文件信息列表，进行复制和删除操作
                foreach (string file in folderFileList)
                {
                    //设置文件路径
                    string gameFilePath = gameFolder + file;//游戏目录路径
                    string gameBACKFilePath = gameBACKFolder + "\\" + folderName + file;//BACK内MOD同名游戏备份子目录内的文件路径

                    //先删除游戏目录内所有MOD文件
                    ControlALLFile.DeleteFile(gameFilePath);
                    //复制BACK内MOD同名游戏备份子目录内文件，到游戏目录
                    ControlALLFile.CopyFile(gameBACKFilePath, gameFilePath, true);
                }

                //设置文件夹路径
                string gameMODSSubfolder = gameMODSFolder + "\\" + folderName.Substring(folderName.IndexOf("】") + 1);//选择卸载的MODS内MOD子目录的路径【删除子目录时间戳】
                string gameDONESubfolder = gameDONEFolder + "\\" + folderName;
                string gameBACKSubfolder = gameBACKFolder + "\\" + folderName;

                //移动完成卸载的DONE内MOD子目录到MODS内MOD子目录，删除完成卸载的BACK内MOD同名游戏备份子目录
                ControlALLFile.MoveFolder(gameDONESubfolder, gameMODSSubfolder);
                ControlALLFile.DeleteFolder(gameBACKSubfolder, true);

                //更新ListView显示
                RefreshListView(toolStripTextBox1.Text);
            }
            else
            {
                //未找到MOD文件树,则提示
                MessageBox.Show(messageBox_UninsMODError, messageBox_UninsMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);//【提示】未找到MOD文件树
            }
        }
    }
}
