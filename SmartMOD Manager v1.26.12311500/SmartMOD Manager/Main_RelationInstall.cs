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
            string selectMODItemFolderPath = GetSelectItemPath(listViewMODS.listView1);//MODS内MOD子目录的路径
            if (selectMODItemFolderPath != null)
            {
                //检查关联MOD并记录到关联MOD记录文件中
                AppendToRelationMODList(selectMODItemFolderPath);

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
        /// 关联模式卸载MOD
        /// </summary>
        private void RelationUninstallMOD()
        {
            //获取选择的DONE内MOD子目录
            string selectDONEItemFolderPath = GetSelectItemPath(listViewDONE.listView2);//DONE内MOD子目录的路径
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
            }
            else
            {
                //没有选择任何MOD，则提示
                MessageBox.Show(messageBox_NoSelectDONE, messageBox_UninsMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】未选择任何MOD
            }
        }

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------关联模式下，安装、递归卸载当前MOD和关联MOD-----------------------------------------------------

        #region 【方法：检查当前MOD的关联MOD，记录到关联MOD记录文件中】
        /// <summary>
        /// 【方法】关联模式下，检查当前选择的MOD已安装的MOD文件是否同名，同名则记录到关联记录文件中
        /// </summary>
        /// <param name="selectMODItemFolderPath">当前选择的MODS内MOD子目录路径</param>
        private void AppendToRelationMODList(string selectMODItemFolderPath)
        {
            string[] selectMODItemFolderFileList = ControlTXTFile.ReadAllLines(selectMODItemFolderPath + "\\MODFileList.ini");//读取到数列

            //循环获取listView2中对应的DONE内MOD子目录路径，分别读取MODFileList.ini文件，获取当前行对应的DONE内MOD子目录内所有文件信息到数组,对比选择行和当前行数组是否有同名交集
            for (int i = 0; i < listViewDONE.listView2.Items.Count; i++)
            {
                //分别读取MODFileList.ini文件，获取当前行对应的DONE内MOD子目录内所有文件信息到数组
                string lastDONEItemfolderPath = listViewDONE.listView2.Items[i].SubItems[1].Text;
                string[] lastDONEItemfolderFileList = ControlTXTFile.ReadAllLines(lastDONEItemfolderPath + "\\MODFileList.ini");//读取到数列

                //对比选择行和当前行数组是否有同名交集，如果存在文件名重复的，则在这个已安装DONE内MOD子目录内RelationMODList.ini记录表中增加一条关联MOD记录，记录当前选择的MOD文件，以便于卸载时识别
                bool hasInter = lastDONEItemfolderFileList.Intersect(selectMODItemFolderFileList).Any();
                if (hasInter)
                {
                    string relationDONESubfolderPath = gameDONEFolder + "\\" + selectMODItemFolderPath.Substring(selectMODItemFolderPath.LastIndexOf("\\") + 1).ToString();//安装完成后的将产生的路径
                    ControlTXTFile.AppendLine(lastDONEItemfolderPath + "\\RelationMODList.ini", relationDONESubfolderPath);//添加记录
                }
            }
        }
        #endregion

        #region 【方法：递归卸载当前MOD和相关联的MOD文件夹】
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
                            UninstallMODFolder(relationDONESubfolderPath);
                        }
                        else
                        {
                            //如果存在，则递归到更深目录进行检查卸载
                            RelationUninstallSelectMOD(relationDONESubfolderPath);
                        }
                    }
                }

                //遍历递归完成，把当前选择行的MOD也卸载掉
                UninstallMODFolder(selectDONESubfolderPath);
            }
            else
            {
                //如果RelationMODList.ini文件不存在，则表明选择的DONE内MOD子目录没有关联的MOD，把当前选择行的MOD卸载掉
                UninstallMODFolder(selectDONESubfolderPath);
            }
        }
        #endregion
    }
}
