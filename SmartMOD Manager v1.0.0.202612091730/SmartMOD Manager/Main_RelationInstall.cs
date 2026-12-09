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
    /// 分解的类成员文件，用于定义关联模式下安装、卸载MOD的方法
    /// </summary>
    partial class Main
    {
        /// <summary>
        /// 关联模式安装MOD
        /// </summary>
        private void RelationInstallMOD()
        {
            //获取选择的MODS内MOD子目录
            string selectMODItemFolderPath = GetSelectItemPath(this.listView1);//MODS内MOD子目录的路径
            if (selectMODItemFolderPath != null)
            {
                //读取MODFileList.ini文件，获取选择行对应的DONE内MOD子目录内所有文件信息到数组
                string[] selectMODItemFolderFileList = ControlTXTFile.ReadAllLines(selectMODItemFolderPath + "\\MODFileList.ini");//读取到数列

                //循环获取listView2中对应的DONE内MOD子目录路径，分别读取MODFileList.ini文件，获取当前行对应的DONE内MOD子目录内所有文件信息到数组,对比选择行和当前行数组是否有同名交集
                for (int i = 0; i < listView2.Items.Count; i++)
                {
                    //分别读取MODFileList.ini文件，获取当前行对应的DONE内MOD子目录内所有文件信息到数组
                    string lastDONEItemfolderPath = listView2.Items[i].SubItems[1].Text;
                    string[] lastDONEItemfolderFileList = ControlTXTFile.ReadAllLines(lastDONEItemfolderPath + "\\MODFileList.ini");//读取到数列

                    //对比选择行和当前行数组是否有同名交集，如果存在文件名重复的，则在这个已安装DONE内MOD子目录内RelationMODList.ini记录表中增加一条关联MOD记录，记录当前选择的MOD文件，以便于卸载时识别
                    bool hasInter = lastDONEItemfolderFileList.Intersect(selectMODItemFolderFileList).Any();
                    if (hasInter)
                    {
                        string relationDONESubfolderPath = gameDONEFolder + "\\" + selectMODItemFolderPath.Substring(selectMODItemFolderPath.LastIndexOf("\\") + 1).ToString();//安装完成后的将产生的路径
                        ControlTXTFile.AppendLine(lastDONEItemfolderPath + "\\RelationMODList.ini", relationDONESubfolderPath);//添加记录
                    }
                }

                //安装MOD
                RelationInstallMODFolder(selectMODItemFolderPath);
            }
            else
            {
                //没有选择任何MOD，则提示
                MessageBox.Show(messageBox_NoSelectMOD, messageBox_SetupMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】未选择任何MOD
            }
        }

        /// <summary>
        /// 关联模式卸载MOD
        /// </summary>
        private void RelationUninstallMOD()
        {
            //获取选择的DONE内MOD子目录
            string selectDONEItemFolderPath = GetSelectItemPath(this.listView2);//DONE内MOD子目录的路径
            if (selectDONEItemFolderPath != null)
            {
                //提醒卸载时候需要一起卸载
                DialogResult res = MessageBox.Show(messageBox_HaveRelationDONE, messageBox_UninsMODTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);//【提示】是否一起卸载关联的MOD
                if (res == DialogResult.OK)
                {
                    //卸载当前选择的MOD和所有关联MOD
                    RelationUninstallSelectMOD(selectDONEItemFolderPath);

                    //卸载完成后清理空文件夹
                    DeleteGameEmptyFolder();
                }
                else
                {
                    //没有卸载任何MOD，则提示
                    MessageBox.Show(messageBox_UninsNoneDONE, messageBox_UninsMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】未卸载任何MOD
                }
            }
            else
            {
                //没有选择任何MOD，则提示
                MessageBox.Show(messageBox_NoSelectDONE, messageBox_UninsMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】未选择任何MOD
            }
        }

        /// <summary>
        /// 【方法】关联模式下，通过递归卸载所有当前选择的MOD和相关联的MOD文件夹
        /// </summary>
        /// <param name="selectDONESubfolderPath">当前选择的DONE内MOD子目录路径</param>
        private void RelationUninstallSelectMOD(string selectDONESubfolderPath)
        {
            //读取RelationMODList.ini文件，获取选择的DONE内MOD子目录关联的MOD信息到数组
            string[] relationDONESubfolderPathList = ControlTXTFile.ReadAllLines(selectDONESubfolderPath + "\\RelationMODList.ini");//读取到数列

            //如果存在关联的MOD信息，则进行递归卸载
            if (relationDONESubfolderPathList != null && relationDONESubfolderPathList.Length > 0)
            {
                //倒序循环获关联的MOD信息数组，并逐个卸载关联的MOD
                for (int i = relationDONESubfolderPathList.Length - 1; i >= 0; i--)
                {
                    string relationDONESubfolderPath = relationDONESubfolderPathList[i];
                    if (Directory.Exists(relationDONESubfolderPath))
                    {
                        //如果关联的MOD子目录内，不存在RelationMODList.ini文件，则表明该关联的MOD没有更多的关联的MOD
                        if (!File.Exists(relationDONESubfolderPath + "\\RelationMODList.ini"))
                        {
                            //直接卸载该关联的MOD
                            RelationUninstallMODFolder(relationDONESubfolderPath);
                        }
                        else
                        {
                            //如果存在，则递归到更深目录进行检查卸载
                            RelationUninstallSelectMOD(relationDONESubfolderPath);
                        }
                    }
                }

                //遍历递归完成，把当前选择行的MOD也卸载掉
                RelationUninstallMODFolder(selectDONESubfolderPath);
            }
            else
            {
                //如果RelationMODList.ini文件不存在，则表明选择的DONE内MOD子目录没有关联的MOD，把当前选择行的MOD卸载掉
                RelationUninstallMODFolder(selectDONESubfolderPath);
            }
        }

        /// <summary>
        /// 【方法】关联模式下，安装MOD时，操作相关子文件夹文件的方法
        /// </summary>
        /// <param name="folderPath">选择安装的MOD子目录的路径</param>
        private void RelationInstallMODFolder(string folderPath)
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
        /// 【方法】关联模式下，卸载MOD时，操作相关子文件夹文件的方法
        /// </summary>
        /// <param name="folderPath">选择卸载的MOD子目录的路径</param>
        private void RelationUninstallMODFolder(string folderPath)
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
