using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;//
using System.IO;//
using System.IO.Compression;//

namespace SmartMOD_Manager
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private string gameFolder = null;//游戏目录路径（游戏目录）
        private string gameMODSFolder = null;//游戏MODS主目录路径（用来放置未安装的MOD子目录）
        private string gameDONEFolder = null;//游戏DONE主目录路径（用来放置安装完成后的MOD子目录）
        private string gameBACKFolder = null;//游戏BACK主目录路径（与需要安装的MOD子目录同名的文件夹，用来备份游戏目录中会被替换的文件）

        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------定义加载游戏的内容-----------------------------------------------------------------------
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// 加载软件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Main_Load(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //获取本地化语言内容
            GetMainFormLanguage(Application.StartupPath + "\\AppLanguage.xml");

            //读取记录游戏列表的GAMEList.ini文本
            string[] gamePathList = ControlTXTFile.ReadAllLines(Application.StartupPath + "\\GAMEList.ini");
            if (gamePathList != null && gamePathList.Length > 0)
            {
                //提醒是否注销电脑
                DialogResult dlg = MessageBox.Show(messageBox_Shutdown, messageBox_ShutdownTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);//【提示】是否注销Windows
                if (dlg == DialogResult.Yes)
                {
                    //shutdown [-i | -l | -s | -r | -a] [-f] [-m //computername] [-t xx] [-c "comment"] [-d up:xx:yy]
                    //-i 显示 GUI 界面，-l 注销，-s 关机，-r 重启，-a 放弃关机，-f 强制程序关闭而没有警告，-m //computername 远程关机/重启动/放弃，-t xx 超时为 xx 秒，-c "comment" 关闭注释(最大 127 个字符)
                    //-d [u][p]:xx:yy 关闭原因代码,u 是用户代码,p 是一个计划的关闭代码,xx 是一个主要原因代码(小于 256 的正整数),yy 是一个次要原因代码(小于 65536 的正整数)
                    System.Diagnostics.Process.Start("shutdown.exe", "-l");
                }

                //toolStripDropDownButton_GameList.DropDownItems.Clear();//清理组件内容
                //遍历数列添加一行记录到toolStripDropDownButton1下拉菜单和toolStripTextBox1路径信息栏
                foreach (string gamePath in gamePathList)
                {
                    //添加到下拉列表，当前游戏路径更新
                    toolStripDropDownButton_GameList.DropDownItems.Add(gamePath);
                    toolStripDropDownButton_GameList.DropDownItems[toolStripDropDownButton_GameList.DropDownItems.Count - 1].Image = imageList1.Images[0];
                    toolStripTextBox1.Text = gamePath;
                }

                //更新ListView显示
                RefreshListView(toolStripTextBox1.Text);
            }
            else
            {
                //提示添加新游戏
                DialogResult res = MessageBox.Show(messageBox_AddGame, messageBox_AddGameTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);//【提示】是否添加新游戏
                if (res == DialogResult.Yes)
                {
                    toolStripButton_AddGame_Click(sender, e);//添加新游戏
                }
                else
                {
                    toolStripTextBox1.Text = Application.StartupPath;//设置为APP所在目录
                }

                //更新ListView显示
                RefreshListView(toolStripTextBox1.Text);
            }

            //显示过去游戏目录文件总数
            toolStripStatusLabel_Previous.Text = "/ " + (ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text) - ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text + "\\SmartMM_DB")).ToString() + " Previous Files";

            //调整toolStripTextBox1显示尺寸
            toolStripTextBox1.Width = toolStrip2.Width - toolStripLabel_GameFolder.Width - toolStripButton_OpenGameFolder.Width - toolStripButton_OpenMODSFolder.Width - 30;

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 添加新游戏
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_AddGame_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //选择游戏目录
            FolderBrowserDialog folderBrowserDialog1 = new FolderBrowserDialog();
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                string gamePath = folderBrowserDialog1.SelectedPath;

                //读取记录游戏列表的GAMEList.ini文本
                string gamePathListString = ControlTXTFile.ReadAllText((Application.StartupPath + "\\GAMEList.ini"));
                if (gamePathListString != null && gamePathListString.Trim() != "")
                {
                    //如果已经存在这条游戏列表记录，则不需要添加
                    if (gamePathListString.ToLower().Contains(gamePath.ToLower()))
                    {
                        MessageBox.Show(messageBox_NoAddGame, messageBox_AddGameTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】不需要添加

                        //当前游戏路径更新
                        toolStripTextBox1.Text = gamePath;
                    }
                    else
                    {
                        //添加一行记录到游戏列表的GAMEList.ini文本中
                        ControlTXTFile.AppendLine(Application.StartupPath + "\\GAMEList.ini", gamePath);

                        //添加到下拉列表，当前游戏路径更新
                        toolStripDropDownButton_GameList.DropDownItems.Add(gamePath);
                        toolStripDropDownButton_GameList.DropDownItems[toolStripDropDownButton_GameList.DropDownItems.Count - 1].Image = imageList1.Images[0];
                        toolStripTextBox1.Text = gamePath;
                    }
                }
                else
                {
                    //添加一行记录到游戏列表的GAMEList.ini文本中
                    ControlTXTFile.AppendLine(Application.StartupPath + "\\GAMEList.ini", gamePath);

                    //添加到下拉列表，当前游戏路径更新
                    toolStripDropDownButton_GameList.DropDownItems.Add(gamePath);
                    toolStripDropDownButton_GameList.DropDownItems[toolStripDropDownButton_GameList.DropDownItems.Count - 1].Image = imageList1.Images[0];
                    toolStripTextBox1.Text = gamePath;
                }

                //更新ListView显示
                RefreshListView(toolStripTextBox1.Text);
            }

            //显示过去游戏目录文件总数
            toolStripStatusLabel_Previous.Text = "/ " + (ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text) - ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text + "\\SmartMM_DB")).ToString() + " Previous Files";

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 切换游戏目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripDropDownButton_GameList_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //获取点击的下拉项
            if (e.ClickedItem.ToString() == toolStripMenuItem_EditGame.Text)
            {
                //打开游戏列表的GAMEList.ini
                toolStripMenuItem_GameList_Click(sender, e);
            }
            else
            {
                //当前游戏路径设置为选择行
                toolStripTextBox1.Text = e.ClickedItem.ToString();

                //更新ListView显示
                RefreshListView(toolStripTextBox1.Text);
            }

            //显示过去游戏目录文件总数
            toolStripStatusLabel_Previous.Text = "/ " + (ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text) - ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text + "\\SmartMM_DB")).ToString() + " Previous Files";

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 【方法】刷新ListView界面信息
        /// </summary>
        /// <param name="gamePath">游戏目录</param>
        private void RefreshListView(string gamePath)
        {
            //设置各主目录路径
            gameFolder = gamePath;
            gameMODSFolder = gameFolder + "\\SmartMM_DB\\MODS";
            gameDONEFolder = gameFolder + "\\SmartMM_DB\\DONE";
            gameBACKFolder = gameFolder + "\\SmartMM_DB\\BACK";

            //如果不存在各主目录则创建各主目录
            ControlALLFile.CreateFolderOrGetSubfolderList(gameMODSFolder);
            ControlALLFile.CreateFolderOrGetSubfolderList(gameDONEFolder);
            ControlALLFile.CreateFolderOrGetSubfolderList(gameBACKFolder);

            //根据游戏目录；获取MODS主目录内所有子目录，更新到ListView1，获取DONE主目录内所有子目录，更新到ListView2
            GetAllFolderToListView(gameMODSFolder, this.listView1);//获取MODS主目录内所有子目录，更新到ListView1
            GetAllFolderToListView(gameDONEFolder, this.listView2);//获取DONE主目录内所有子目录，更新到ListView2

            //自动调整ListView列宽
            listView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            listView2.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            if (listView1.Items.Count == 0)
            {
                listView1.Columns[0].Width = 300;
                listView1.Columns[1].Width = 400;
                listView1.Columns[2].Width = 150;
            }
            if (listView2.Items.Count == 0)
            {
                listView2.Columns[0].Width = 300;
                listView2.Columns[1].Width = 400;
                listView2.Columns[2].Width = 150;
            }

            //自动开关Panel2显示
            if (listView2.Items.Count == 0)
            {
                splitContainer1.Panel2Collapsed = true;
            }
            else
            {
                splitContainer1.Panel2Collapsed = false;
            }

            //显示当前游戏目录文件总数
            toolStripStatusLabel_Current.Text = " Current " + (ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text) - ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text + "\\SmartMM_DB")).ToString();
        }

        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        //---------------------------------------------------------------------------定义安装、卸载MOD--------------------------------------------------------------------
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// 安装MOD
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_InstallMOD_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //获取选择的MODS主目录内的MOD子目录
            string selectItemFolderPath = GetSelectItemPath(this.listView1);//MODS内MOD子目录的路径
            if (selectItemFolderPath != null)
            {
                //安装MOD
                InstallMODFolder(selectItemFolderPath);
            }
            else
            {
                //没有选择任何MOD，则提示
                MessageBox.Show(messageBox_NoSelectMOD, messageBox_SetupMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】未选择任何MOD
            }

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 卸载MOD
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_UninstallMOD_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //获取选择的DONE内MOD子目录
            string selectItemFolderPath = GetSelectItemPath(this.listView2);//DONE内MOD子目录的路径
            if (selectItemFolderPath != null)
            {
                //获取当前选择的listView行
                int selectIndex = listView2.SelectedIndices[0];//当前行序号
                int lastIndex = listView2.Items.Count - 1;//最后一行的序号
                if (selectIndex < lastIndex)
                {
                    //如果选择的listView行不是最后一行，则提示卸载剩余行对应的MOD
                    DialogResult res = MessageBox.Show(messageBox_NoSelectLastDONE, messageBox_UninsMODTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);//【提示】是否一起卸载后来安装的MOD
                    if (res == DialogResult.Yes)
                    {
                        //循环获取listView剩余行对应的DONE内MOD子目录信息，并卸载MOD（包含本行对应的MOD）
                        while (selectIndex <= lastIndex)
                        {
                            //获取最后一行对应的DONE内MOD子目录路径
                            ListViewItem lastItem = listView2.Items[listView2.Items.Count - 1];
                            string lastItemFolderPath = lastItem.SubItems[1].Text;
                            //卸载该MOD
                            UninstallMODFolder(lastItemFolderPath);
                            selectIndex++;//计数增加
                        }

                        //卸载完成提醒清理空文件夹
                        DialogResult dlg = MessageBox.Show(messageBox_DeleteEmptyFolder, messageBox_UninsMODTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);//【提示】是否清理空文件夹
                        if (dlg == DialogResult.Yes)
                        {
                            ControlALLFile.DeleteAllEmptyFolder(gameFolder);

                            //更新ListView显示（以便于删除后重建被删除的空的MODS、DONE、BACK主目录）
                            RefreshListView(toolStripTextBox1.Text);
                        }
                    }
                    else
                    {
                        //没有卸载任何MOD，则提示
                        MessageBox.Show(messageBox_UninsNoneDONE, messageBox_UninsMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】未卸载任何MOD
                    }
                }
                else
                {
                    //卸载当前选择行对应的MOD
                    UninstallMODFolder(selectItemFolderPath);

                    //卸载完成提醒清理空文件夹
                    DialogResult dlg = MessageBox.Show(messageBox_DeleteEmptyFolder, messageBox_UninsMODTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);//【提示】是否清理空文件夹
                    if (dlg == DialogResult.Yes)
                    {
                        ControlALLFile.DeleteAllEmptyFolder(gameFolder);

                        //更新ListView显示（以便于删除后重建被删除的空的MODS、DONE、BACK主目录）
                        RefreshListView(toolStripTextBox1.Text);
                    }
                }
            }
            else
            {
                //没有选择任何MOD，则提示
                MessageBox.Show(messageBox_NoSelectDONE, messageBox_UninsMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】未选择任何MOD
            }

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        //----------------------------------------------------------------定义解压导入、压缩导出、删除的MOD的方法---------------------------------------------------------
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// 打开ZIP格式的MOD文件，解压缩到MODS主目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_ImportMOD_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            try
            {
                //选择MOD压缩包所在的位置
                OpenFileDialog fileBrowserDialog1 = new OpenFileDialog();
                fileBrowserDialog1.Filter = "ZIP Mod File (*.zip)|*.zip|All File (*.*)|*.*";
                if (fileBrowserDialog1.ShowDialog() == DialogResult.OK)
                {
                    //获取选择的ZIP压缩包路径
                    string selectZIPFilePath = fileBrowserDialog1.FileName;

                    //判断选择解压的MOD是否已经在MODS主目录和DONE主目录存在同名的文件夹，如果不存在则可以解压缩
                    bool existsListView = false;
                    string selectZIPFileName = Path.GetFileNameWithoutExtension(selectZIPFilePath);//获取选择的ZIP压缩包文件名，不包括扩展名（压缩包名应与压缩包内基目录名一致）
                    for (int i = 0; i < listView1.Items.Count; i++)
                    {
                        ListViewItem item = listView1.Items[i];
                        string subfolderName = item.SubItems[0].Text;//获取listView1中记录的子目录名
                        if (subfolderName.ToLower().Contains(selectZIPFileName.ToLower()))//如果选择的ZIP压缩包文件名存在于listView1中记录中,返回true
                        {
                            existsListView = true;
                        }
                    }
                    for (int i = 0; i < listView2.Items.Count; i++)
                    {
                        ListViewItem item = listView2.Items[i];
                        string subfolderName = item.SubItems[0].Text;//获取listView2中记录的子目录名
                        if (subfolderName.ToLower().Contains(selectZIPFileName.ToLower()))//如果选择的ZIP压缩包文件名存在于listView1中记录中,返回true
                        {
                            existsListView = true;
                        }
                    }
                    if (!existsListView)
                    {
                        //均不存在，则解压缩
                        ZipFile.ExtractToDirectory(selectZIPFilePath, gameMODSFolder);

                        //更新ListView显示
                        RefreshListView(toolStripTextBox1.Text);
                        MessageBox.Show(messageBox_ImportMODSucess, messageBox_ImportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】导入成功
                    }
                    else
                    {
                        //导入同名的MOD,则提醒不成功
                        MessageBox.Show(messageBox_ImportLikeMOD, messageBox_ImportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】存在同名MOD,导入失败
                    }
                }
            }
            catch
            {
                //导入MOD失败
                MessageBox.Show(messageBox_ImportMODError, messageBox_ImportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);//【提示】导入失败
            }

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 通过拖拽打开ZIP格式的MOD文件，解压缩到MODS主目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void listView1_DragEnter(object sender, DragEventArgs e)
        {
            // 判断拖拽的数据格式
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Link;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        //释放拖拽
        private void listView1_DragDrop(object sender, DragEventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            try
            {
                //获取拖拽文件的路径
                string selectZIPFilePath = ((Array)e.Data.GetData(DataFormats.FileDrop)).GetValue(0).ToString();

                //如果格式为zip，则可以继续操作
                if (Path.GetExtension(selectZIPFilePath) == ".zip")
                {
                    //判断选择解压的MOD是否已经在MODS主目录和DONE主目录存在同名的文件夹，如果不存在则可以解压缩
                    bool existsListView = false;
                    string selectZIPFileName = Path.GetFileNameWithoutExtension(selectZIPFilePath);//获取选择的ZIP压缩包文件名，不包括扩展名（压缩包名应与压缩包内基目录名一致）
                    for (int i = 0; i < listView1.Items.Count; i++)
                    {
                        ListViewItem item = listView1.Items[i];
                        string subfolderName = item.SubItems[0].Text;//获取listView1中记录的子目录名
                        if (subfolderName.ToLower().Contains(selectZIPFileName.ToLower()))//如果选择的ZIP压缩包文件名存在于listView1中记录中,返回true
                        {
                            existsListView = true;
                        }
                    }
                    for (int i = 0; i < listView2.Items.Count; i++)
                    {
                        ListViewItem item = listView2.Items[i];
                        string subfolderName = item.SubItems[0].Text;//获取listView2中记录的子目录名
                        if (subfolderName.ToLower().Contains(selectZIPFileName.ToLower()))//如果选择的ZIP压缩包文件名存在于listView1中记录中,返回true
                        {
                            existsListView = true;
                        }
                    }
                    if (!existsListView)
                    {
                        //均不存在，则解压缩
                        ZipFile.ExtractToDirectory(selectZIPFilePath, gameMODSFolder);

                        //更新ListView显示
                        RefreshListView(toolStripTextBox1.Text);
                        MessageBox.Show(messageBox_ImportMODSucess, messageBox_ImportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】导入成功
                    }
                    else
                    {
                        //导入同名的MOD,则提醒不成功
                        MessageBox.Show(messageBox_ImportLikeMOD, messageBox_ImportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】存在同名MOD,导入失败
                    }
                }
            }
            catch
            {
                //导入MOD失败，则提示
                MessageBox.Show(messageBox_ImportMODError, messageBox_ImportMODTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);//【提示】导入失败
            }

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 压缩选择的MODS内MOD子目录到压缩包
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_ExportMOD_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            try
            {
                //获取选择的MODS内MOD子目录
                string selectItemFolderPath = GetSelectItemPath(this.listView1);//MODS内MOD子目录的路径
                if (selectItemFolderPath != null)
                {
                    //选择压缩到的位置
                    FolderBrowserDialog folderBrowserDialog1 = new FolderBrowserDialog();
                    if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                    {
                        //需要压缩成的zip文件路径，压缩包名为选择压缩的MOD子目录的名字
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

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 删除选择的MODS内MOD子目录的文件夹及所有文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_DeleteMOD_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            try
            {
                //获取选择的MODS内MOD子目录
                string selectItemFolderPath = GetSelectItemPath(this.listView1);//MODS内MOD子目录的路径
                if (selectItemFolderPath != null)
                {
                    //删除MODS内MOD子目录的文件夹及所有文件
                    ControlALLFile.DeleteFolder(selectItemFolderPath, true);

                    //更新ListView显示
                    RefreshListView(toolStripTextBox1.Text);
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

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        //----------------------------------------------------------------------定义其他必要的设置内容--------------------------------------------------------------------
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// 选择语言版本
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void languageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //选择XML语言文件所在的位置
            OpenFileDialog fileBrowserDialog1 = new OpenFileDialog();
            fileBrowserDialog1.Filter = "XML language File (*.xml)|*.xml|All File (*.*)|*.*";
            fileBrowserDialog1.InitialDirectory = Application.StartupPath;
            if (fileBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectFile = fileBrowserDialog1.FileName;
                string destFile = Application.StartupPath + "\\AppLanguage.xml";

                //复制到根目录
                ControlALLFile.CopyFile(selectFile, destFile, true);

                //获取本地化语言内容
                GetMainFormLanguage(Application.StartupPath + "\\AppLanguage.xml");

                //重新调整下toolStripTextBox1宽度
                Main_Resize(sender, e);

                //重启程序
                //Application.Restart();
            }

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 刷新界面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_RefreshListView_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            RefreshListView(toolStripTextBox1.Text);

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 【方法】滞后关闭进度条
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer_toolStripProgressBar_Tick(object sender, EventArgs e)
        {
            toolStripProgressBar_Sucess.Visible = false;//隐藏进度条
            timer_toolStripProgressBar.Enabled = false;//关闭计时器
        }

        /// <summary>
        /// 打开游戏目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_OpenGameFolder_Click(object sender, EventArgs e)
        {
            Process.Start(gameFolder);
        }

        /// <summary>
        /// 编辑游戏目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_GameList_Click(object sender, EventArgs e)
        {
            //打开游戏列表的GAMEList.ini
            string gameListINIFilePath = Application.StartupPath + "\\GAMEList.ini";
            if (File.Exists(gameListINIFilePath))
            {
                Process.Start(gameListINIFilePath);
            }
        }

        /// <summary>
        /// 打开MODS主目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_OpenMODSFolder_Click(object sender, EventArgs e)
        {
            Process.Start(gameMODSFolder);
        }

        /// <summary>
        /// listView图标选项
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_ShowIconMODS_Click(object sender, EventArgs e)
        {
            listView1.View = View.LargeIcon;
        }

        //列表
        private void toolStripMenuItem_ShowListMODS_Click(object sender, EventArgs e)
        {
            listView1.View = View.Details;
            listView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            if (listView1.Items.Count == 0)
            {
                listView1.Columns[0].Width = 300;
                listView1.Columns[1].Width = 400;
                listView1.Columns[2].Width = 150;
            }
        }

        //图标
        private void toolStripMenuItem_ShowIconDONE_Click(object sender, EventArgs e)
        {
            listView2.View = View.LargeIcon;
        }

        //列表
        private void toolStripMenuItem_ShowListDONE_Click(object sender, EventArgs e)
        {
            listView2.View = View.Details;
            listView2.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            if (listView2.Items.Count == 0)
            {
                listView2.Columns[0].Width = 300;
                listView2.Columns[1].Width = 400;
                listView2.Columns[2].Width = 150;
            }
        }

        /// <summary>
        /// 关于
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_About_Click(object sender, EventArgs e)
        {
            About about = new About();
            about.Show();
        }

        /// <summary>
        /// 退出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show(messageBox_ExitApp, messageBox_ExitAppTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 自动调整toolStripTextBox框大小
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Main_Resize(object sender, EventArgs e)
        {
            toolStripTextBox1.Width = toolStrip2.Width - toolStripLabel_GameFolder.Width - toolStripButton_OpenGameFolder.Width - toolStripButton_OpenMODSFolder.Width - 30;
        }
    }
}

//--------------------------------------------------------------------------------------------------------------------------------------------------------------------
//-------------------------------------------------------------------------作者：姚广满（Matt.Yao）-------------------------------------------------------------------
//--------------------------------------------------------------------------------------------------------------------------------------------------------------------