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
    /// 分解的类成员文件，用于定义严格模式下安装、卸载MOD的方法
    /// </summary>
    partial class Main
    {
        /// <summary>
        /// 严格模式安装MOD
        /// </summary>
        private void SevereInstallMOD()
        {
            //获取选择的MODS主目录内的MOD子目录
            string selectMODItemFolderPath = GetSelectItemPath(listViewMODS.listView1);//MODS内MOD子目录的路径
            if (selectMODItemFolderPath != null)
            {
                //安装MOD
                InstallMODFolder(selectMODItemFolderPath);
            }
            else
            {
                //没有选择任何MOD，则提示
                MessageBox.Show(messageBox_NoSelectMOD, messageBox_SetupMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】未选择任何MOD
            }
        }

        /// <summary>
        /// 严格模式卸载MOD
        /// </summary>
        private void SevereUninstMOD()
        {
            //获取选择的DONE内MOD子目录
            string selectDONEItemFolderPath = GetSelectItemPath(listViewDONE.listView2);//DONE内MOD子目录的路径
            if (selectDONEItemFolderPath != null)
            {
                //提醒卸载时候需要一起卸载
                DialogResult res = MessageBox.Show(messageBox_NoSelectLastDONE, messageBox_UninsMODTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);//【提示】是否一起卸载后来安装的MOD
                if (res == DialogResult.OK)
                {
                    //获取当前选择的listView2行，倒序卸载剩余行对应的MOD
                    int selectItemIndex = listViewDONE.listView2.SelectedIndices[0];//选择行的序号
                    int lastItemIndex = listViewDONE.listView2.Items.Count - 1;//最后一行的序号
                    for (int i = lastItemIndex; i >= selectItemIndex; i--)
                    {
                        //获取最后一行对应的DONE内MOD子目录路径
                        ListViewItem lastItem = listViewDONE.listView2.Items[i];//第i行
                        string lastDONEItemFolderPath = lastItem.SubItems[1].Text;//第2列
                        //卸载该MOD
                        UninstallMODFolder(lastDONEItemFolderPath);
                    }

                    //卸载完成后清理空文件夹
                    DeleteGameEmptyFolder();
                }
            }
            else
            {
                //没有选择任何MOD，则提示
                MessageBox.Show(messageBox_NoSelectDONE, messageBox_UninsMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】未选择任何MOD
            }
        }

        /// <summary>
        /// 卸载全部MOD
        /// </summary>
        private void UninstAllMOD()
        {
            int lastItemIndex = listViewDONE.listView2.Items.Count - 1;//最后一行的序号
            for (int i = lastItemIndex; i >= 0; i--)
            {
                //获取最后一行对应的DONE内MOD子目录路径
                ListViewItem lastItem = listViewDONE.listView2.Items[i];//第i行
                string lastDONEItemFolderPath = lastItem.SubItems[1].Text;//第2列
                //卸载该MOD
                UninstallMODFolder(lastDONEItemFolderPath);
            }

            //卸载完成后清理空文件夹
            DeleteGameEmptyFolder();
        }

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------两种模式下，安装卸载操作文件夹的方法-----------------------------------------------------------

        #region 【方法：安装某个MOD子文件夹的文件】
        /// <summary>
        /// 【方法】安装MOD时，操作相关子文件夹文件的方法
        /// </summary>
        /// <param name="folderPath">选择安装的MOD子目录的路径</param>
        private void InstallMODFolder(string folderPath)
        {
            //获取选择安装的MOD子目录的名字
            string folderName = Path.GetFileName(folderPath);//Path.GetFileName方法：如果是文件，则为文件名含扩展名；如果是路径，则为路径最后一个目录字符之后的字符

            //读取MODFileList.ini文件，获取MODS内MOD子目录内所有文件信息到数组，遍历拷贝游戏内同名的文件到BACK内子目录、拷贝MODS子目录内文件到游戏目录，移动MODS子目录到DONE目录
            string[] folderFileList = ControlTXTFile.ReadAllLines(folderPath + "\\MODFileList.ini");//读取到数列
            if (folderFileList != null && folderFileList.Length > 0)
            {
                //遍历MODS内MOD子目录内所有文件信息列表，以便于进行复制和删除操作
                foreach (string file in folderFileList)
                {
                    //设置文件路径
                    string gameFilePath = gameFolder + file;//游戏目录路径
                    string gameMODSFilePath = gameMODSFolder + "\\" + folderName + file;//MODS内MOD子目录内的文件路径
                    string gameBACKFilePath = gameBACKFolder + "\\" + folderName + file;//BACK内MOD同名游戏备份子目录内的文件路径

                    //复制游戏源文件，到BACK内MOD同名游戏备份子目录
                    ControlALLFile.CopyFile(gameFilePath, gameBACKFilePath, true);
                    //复制MODS内MOD子目录内的文件，到游戏目录
                    ControlALLFile.CopyFile(gameMODSFilePath, gameFilePath, true);
                }

                //设置文件夹路径
                string gameMODSSubfolder = gameMODSFolder + "\\" + folderName;//选择安装的MODS内MOD子目录的路径
                string gameDONESubfolder = gameDONEFolder + "\\" + folderName;//需要备份的DONE内MOD子目录的路径

                //移动完成安装的MODS内MOD子目录到DONE内MOD子目录
                ControlALLFile.MoveFolder(gameMODSSubfolder, gameDONESubfolder);

                //将子目录创建时间记录在MODDateTime.ini文件中
                ControlALLFile.DeleteFile(gameDONESubfolder + "\\MODDateTime.ini");//记录安装时间前，需要先删除原来的（防止文件重复），再记录
                ControlTXTFile.AppendLine(gameDONESubfolder + "\\MODDateTime.ini", DateTime.Now.ToString("yyyyMMddHHmmss"));//添加一行记录到MODDateTime.ini文件

                //更新ListView显示
                RefreshFormDisplay(toolStripTextBox1.Text);
            }
            else
            {
                //未找到MOD文件树，则提示
                MessageBox.Show(messageBox_SetupMODError, messageBox_SetupMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);//【提示】未找到MOD文件树
            }
        }
        #endregion

        #region 【方法：卸载某个MOD子文件夹的文件】
        /// <summary>
        /// 【方法】卸载MOD时，操作相关子文件夹文件的方法
        /// </summary>
        /// <param name="folderPath">选择卸载的MOD子目录的路径</param>
        private void UninstallMODFolder(string folderPath)
        {
            //获取选择卸载的MOD子目录的名字
            string folderName = Path.GetFileName(folderPath);//Path.GetFileName方法：如果是文件，则为文件名含扩展名；如果是路径，则为路径最后一个目录字符之后的字符

            //读取MODFileList.ini文件，获取DONE内MOD子目录内所有文件信息到数组，遍历删除游戏内同名的文件、拷贝BACK子目录内文件到游戏目录，移动DONE子目录到MODS目录，删除BACK子目录
            string[] folderFileList = ControlTXTFile.ReadAllLines(folderPath + "\\MODFileList.ini");//读取txt文本记录到数列
            if (folderFileList != null && folderFileList.Length > 0)
            {
                //遍历DONE内MOD子目录内所有文件信息列表，以便于进行复制和删除操作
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
                string gameMODSSubfolder = gameMODSFolder + "\\" + folderName;//需要还原的MODS内MOD子目录的路径
                string gameDONESubfolder = gameDONEFolder + "\\" + folderName;//选择卸载的DONE内MOD子目录的路径
                string gameBACKSubfolder = gameBACKFolder + "\\" + folderName;//需要删除的BACK内MOD子目录的路径

                //移动完成卸载的DONE内MOD子目录到MODS内MOD子目录，删除完成卸载的BACK内MOD同名游戏备份子目录
                ControlALLFile.MoveFolder(gameDONESubfolder, gameMODSSubfolder);
                ControlALLFile.DeleteFolder(gameBACKSubfolder, true);

                //完成后，删除记录关联MOD的RelationMODList.ini文件
                ControlALLFile.DeleteFile(gameMODSSubfolder + "\\RelationMODList.ini");

                //完成后，删除记录子目录创建时间的MODDateTime.ini文件
                ControlALLFile.DeleteFile(gameMODSSubfolder + "\\MODDateTime.ini");

                //更新ListView显示
                RefreshFormDisplay(toolStripTextBox1.Text);
            }
            else
            {
                //未找到MOD文件树,则提示
                MessageBox.Show(messageBox_UninsMODError, messageBox_UninsMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);//【提示】未找到MOD文件树
            }
        }
        #endregion

        #region 【方法：清理空文件夹】
        /// <summary>
        /// 【方法】清理游戏目录内所有的空文件夹
        /// </summary>
        private void DeleteGameEmptyFolder()
        {
            //卸载完成判断是否清理空文件夹，如果是清理，则清理空文件夹
            if (deleteEmptyFolder.Trim() == "清理")
            {
                ControlALLFile.DeleteAllEmptyFolder(gameFolder);

                //更新ListView显示（以便于删除后重建被删除的空的MODS、DONE、BACK主目录）
                RefreshFormDisplay(toolStripTextBox1.Text);
            }
        }
        #endregion
    }
}
