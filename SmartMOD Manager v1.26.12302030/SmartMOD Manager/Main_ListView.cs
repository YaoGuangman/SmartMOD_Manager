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
    /// 分解的类成员文件，用于操作Listview显示内容
    /// </summary>
    partial class Main
    {
        /// <summary>
        /// 【方法】获取目录内的所有子目录信息到ListView中,并分别在子目录内创建用于记录子目录内文件清单的MODFileList.ini文件
        /// </summary>
        /// <param name="folderPath">文件路径</param>
        /// <param name="listView">需要获取信息的ListView中</param>
        private void GetAllFolderToListView(string folderPath, ListView listView)
        {
            //设置ListView的初始状态
            listView.Items.Clear();//清空行
            listView.Sorting = SortOrder.Ascending;//listView数据行按照递增排序【按时间戳排序MOD安装顺序为递增】

            //如果指定文件路径存在子目录，则获取指定文件路径下的所有子目录到数组
            string[] subfolderPathList = ControlALLFile.CreateFolderOrGetSubfolderList(folderPath, false);
            if (subfolderPathList != null && subfolderPathList.Length > 0)
            {
                //遍历子目录信息并添加到ListView行中
                foreach (var subfolderPath in subfolderPathList)
                {
                    string subfolderName = Path.GetFileName(subfolderPath);//Path.GetFileName方法：如果是文件，则为文件名含扩展名；如果是路径，则为路径最后一个目录字符之后的字符
                    string subfolderSize = ControlALLFile.GetFolderSize(subfolderPath).ToString("0.00") + " kb";//获取文件夹大小
                    string subfolderTime = DateTime.Now.ToString("yyyyMMddHHmmss");//获取文件夹安装日期

                    //如果子目录内用于记录子目录安装卸载时间的MODDateTime.ini文件存在，则获取文件夹创建日期,否则获取系统创建实际
                    string modDateTimeINIFilePath = subfolderPath + "\\MODDateTime.ini";
                    if (File.Exists(modDateTimeINIFilePath))
                    {
                        subfolderTime = ControlTXTFile.ReadAllText(modDateTimeINIFilePath).Trim();
                    }
                    else
                    {
                        subfolderTime = Directory.GetCreationTime(subfolderPath).ToString("yyyyMMddHHmmss");//获取文件夹创建的系统时间
                    }

                    //添加一行到ListView
                    AddListViewItem("[" + subfolderTime.Trim() + "] " + subfolderName + " ", subfolderPath, subfolderSize, listView);

                    #region 【创建MOD说明文件夹】
                    //如果子目录内用于保存说明信息的SMM_MANUAL文件夹不存在，则创建文件夹
                    string modManualFolderPath = subfolderPath + "\\SMM_MANUAL";
                    ControlALLFile.CreateFolderOrGetSubfolderList(modManualFolderPath, true);
                    #endregion

                    #region 【创建MOD内文件清单信息文件】
                    //如果子目录内用于记录子目录内文件清单的MODFileList.ini文件不存在，则获取子目录内所有文件信息，并创建记录到MODFileList.ini文件
                    string modFileListINIFilePath = subfolderPath + "\\MODFileList.ini";
                    if (!File.Exists(modFileListINIFilePath))
                    {
                        //遍历将子目录内的所有文件的路径信息添加到MODFileList.ini文件中
                        ControlALLFile controlAllFile = new ControlALLFile(subfolderPath, true);
                        List<string> filePathList = controlAllFile.FilePathList;//获取子目录内文件的路径到List<string>
                        foreach (string filePath in filePathList)
                        {
                            string deleteCharPath = filePath.Replace(subfolderPath, "");//删除掉路径前缀，只保留子目录下级的字符串
                            ControlTXTFile.AppendLine(modFileListINIFilePath, deleteCharPath);//添加一行记录到MODFileList.ini文件
                        }
                    }
                    #endregion
                }
            }
        }

        #region 【方法：添加记录到listView行】
        /// <summary>
        /// 【方法】将数据添加到listView的行中
        /// </summary>
        /// <param name="item1">项一</param>
        /// <param name="item2">项二</param>
        private void AddListViewItem(string item1, string item2, string item3, ListView listView)
        {
            //ListView控件中项的建立
            ListViewItem lvItem; //ListViewItem 成员，初学者可以暂时把该项理解为在Details模式中的一整行信息
            ListViewItem.ListViewSubItem lvSubItem; //表示 ListViewItem 的子项，也就是ListViewItem一行中的一列信息。
            lvItem = new ListViewItem();
            lvItem.Text = item1;
            lvItem.ImageIndex = 0; //如果你添加了imageslist控件并设置了关联，在此可以选择需要显示的图标序列号。

            lvSubItem = new System.Windows.Forms.ListViewItem.ListViewSubItem();
            lvSubItem.Text = item2; //声明及设置Item的子项。
            lvItem.SubItems.Add(lvSubItem); //将子项添加到Item中。

            lvSubItem = new System.Windows.Forms.ListViewItem.ListViewSubItem();
            lvSubItem.Text = item3; //声明及设置Item的子项。
            lvItem.SubItems.Add(lvSubItem); //将子项添加到Item中。

            //添加Item项代码
            listView.BeginUpdate();
            listView.Items.Add(lvItem);
            listView.EndUpdate();
        }
        #endregion

        #region 【方法：选择listView行记录】
        /// <summary>
        /// 【方法】获取选中的文件名
        /// </summary>
        /// <returns>文件名</returns>
        private string GetSelectItemName(ListView listView)
        {
            try
            {
                string selectItemFilePath = listView.SelectedItems[0].SubItems[1].Text; //读取Item子项信息。
                string selectItemFileName = Path.GetFileName(selectItemFilePath);
                return selectItemFileName;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 【方法】获取选中的文件路径
        /// </summary>
        /// <returns>第一行，第1个子项</returns>
        private string GetSelectItemPath(ListView listView)
        {
            try
            {
                string selectItemFilePath = listView.SelectedItems[0].SubItems[1].Text; //读取Item子项信息。
                return selectItemFilePath;
            }
            catch
            {
                return null;
            }
        }
        #endregion
    }
}
