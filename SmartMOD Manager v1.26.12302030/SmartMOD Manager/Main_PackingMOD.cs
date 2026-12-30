using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;//
using System.IO;//
using System.IO.Compression;//

namespace SmartMOD_Manager
{
    /// <summary>
    /// 分解的类成员文件，用于压缩和解压MOD
    /// </summary>
    partial class Main
    {
        /// <summary>
        /// 解压导入MOD
        /// </summary>
        /// <param name="selectZIPFilePath">选择的ZIP压缩包文件路径</param>
        private void ImportPackingMOD(string selectZIPFilePath)
        {
            try
            {
                //判断选择解压的MOD文件是否已经在MODS主目录和DONE主目录存在同名的子文件夹，如果不存在则可以解压缩
                bool existsListView = false;
                string selectZIPFileName = Path.GetFileNameWithoutExtension(selectZIPFilePath);//获取选择的ZIP压缩包文件名，不包括扩展名（压缩包名应与压缩包内基目录名一致）
                for (int i = 0; i < listViewMODS.listView1.Items.Count; i++)
                {
                    ListViewItem item = listViewMODS.listView1.Items[i];
                    string subfolderPath = item.SubItems[1].Text;//获取listView1中记录的子目录名
                    if (subfolderPath.ToLower().Contains(selectZIPFileName.ToLower()))//如果选择的ZIP压缩包文件名存在于listView1中记录中,返回true
                    {
                        existsListView = true;
                    }
                }
                for (int i = 0; i < listViewDONE.listView2.Items.Count; i++)
                {
                    ListViewItem item = listViewDONE.listView2.Items[i];
                    string subfolderPath = item.SubItems[1].Text;//获取listView2中记录的子目录名
                    if (subfolderPath.ToLower().Contains(selectZIPFileName.ToLower()))//如果选择的ZIP压缩包文件名存在于listView1中记录中,返回true
                    {
                        existsListView = true;
                    }
                }
                if (!existsListView)
                {
                    //均不存在，则解压缩
                    ZipFile.ExtractToDirectory(selectZIPFilePath, gameMODSFolder);

                    //更新ListView显示
                    RefreshFormDisplay(toolStripTextBox1.Text);
                    MessageBox.Show(messageBox_ImportMODSucess, messageBox_ImportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】导入成功
                }
                else
                {
                    //导入同名的MOD,则提醒不成功
                    MessageBox.Show(messageBox_ImportLikeMOD, messageBox_ImportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】存在同名MOD,导入失败
                }
            }
            catch
            {
                //导入MOD失败
                MessageBox.Show(messageBox_ImportMODError, messageBox_ImportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);//【提示】导入失败
            }
        }

        /// <summary>
        /// 压缩导出MOD
        /// </summary>
        /// <param name="selectItemFolderPath">需要导出MOD的文件夹路径</param>
        private void ExportPackingMOD(string selectItemFolderPath)
        {
            try
            {
                if (selectItemFolderPath != null)
                {
                    //选择压缩到的目标路径
                    FolderBrowserDialog folderBrowserDialog1 = new FolderBrowserDialog();
                    if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                    {
                        //设置需要压缩成的zip文件目标路径，压缩包名为选择压缩的MOD子目录相同的名字
                        string selectItemFolderName = Path.GetFileName(selectItemFolderPath);//获取选择压缩的MOD子目录的名字（Path.GetFileName方法：如果是文件，则为文件名含扩展名；如果是路径，则为路径最后一个目录字符之后的字符）
                        string exportToZIPFilePath = folderBrowserDialog1.SelectedPath + "\\" + selectItemFolderName + ".zip";//需要压缩成的zip文件路径

                        //压缩选择的MOD文件夹
                        ZipFile.CreateFromDirectory(selectItemFolderPath, exportToZIPFilePath, CompressionLevel.Fastest, true);
                        MessageBox.Show(messageBox_ExportMODSucess, messageBox_ExportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】压缩成功
                    }
                }
                else
                {
                    //未选择任何需要压缩的MOD,则提示
                    MessageBox.Show(messageBox_NoSeleceExportMOD, messageBox_ExportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】未选择任何MOD
                }
            }
            catch
            {
                //压缩失败，则提示
                MessageBox.Show(messageBox_ExportMODError, messageBox_ExportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);//【提示】压缩失败
            }
        }

        /// <summary>
        /// 删除选择MOD
        /// </summary>
        /// <param name="selectItemFolderPath">需要删除MOD的文件夹路径</param>
        private void DeletePackingMOD(string selectItemFolderPath)
        {
            try
            {
                if (selectItemFolderPath != null)
                {
                    //删除MODS内MOD子目录的文件夹及所有文件
                    ControlALLFile.DeleteFolder(selectItemFolderPath, true);

                    //更新ListView显示
                    RefreshFormDisplay(toolStripTextBox1.Text);
                    MessageBox.Show(messageBox_DeleteMODSucess, messageBox_DeleteMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】删除成功
                }
                else
                {
                    //未选择任何需要删除的MOD,则提示
                    MessageBox.Show(messageBox_NoSeleceDeleteMOD, messageBox_DeleteMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】未选择任何MOD
                }
            }
            catch
            {
                //删除失败，则提示
                MessageBox.Show(messageBox_DeleteMODError, messageBox_DeleteMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);//【提示】删除失败
            }
        }
    }
}
