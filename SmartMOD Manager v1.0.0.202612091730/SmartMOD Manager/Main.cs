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

        /// <summary>
        /// 游戏目录路径（游戏目录）
        /// </summary>
        private string gameFolder = null;

        /// <summary>
        /// 游戏MODS主目录路径（用来放置未安装的MOD子目录）
        /// </summary>
        private string gameMODSFolder = null;

        /// <summary>
        /// 游戏DONE主目录路径（用来放置安装完成后的MOD子目录）
        /// </summary>
        private string gameDONEFolder = null;

        /// <summary>
        /// 游戏BACK主目录路径（与需要安装的MOD子目录同名的文件夹，用来备份游戏目录中会被替换的文件）
        /// </summary>
        private string gameBACKFolder = null;

        /// <summary>
        /// 用来确定游戏安装/卸载模式，默认为关联模式。
        /// </summary>
        private string modInstallOption = "关联模式";

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------定义加载、添加、切换游戏的内容-----------------------------------------------------------------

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

            //获取安装/卸载模式设置、最后编辑游戏设置，如果APPSetting.xml文件存在则读取，否则就从资源文件创建文件到根目录
            if (File.Exists(Application.StartupPath + "\\APPSetting.xml"))
            {
                modInstallOption = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "InstallOption");
                toolStripTextBox1.Text = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "LastEditGame");

                //更改安装/卸载模式状态栏信息
                toolStripStatusLabel_Mode.Text = modInstallOption;
            }
            else
            {
                //如果APPSetting.xml文件不存在，从资源文件创建APPSetting.xml文件到根目录
                ControlRESFile.ExportRESFile("SmartMOD_Manager.APPSetting.xml", Application.StartupPath + "\\APPSetting.xml");
                toolStripTextBox1.Text = Application.StartupPath;//设置为APP所在目录
            }

            //读取记录游戏列表的GAMEList.ini文本，获取游戏列表到数组，并通过遍历添加到菜单项中
            string[] gamePathList = ControlTXTFile.ReadAllLines(Application.StartupPath + "\\GAMEList.ini");
            if (gamePathList != null && gamePathList.Length > 0)
            {
                //提醒是否注销电脑
                DialogResult dlg = MessageBox.Show(messageBox_Shutdown, messageBox_ShutdownTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);//【提示】是否注销Windows
                if (dlg == DialogResult.Yes)
                {
                    //方法解释：shutdown [-i | -l | -s | -r | -a] [-f] [-m //computername] [-t xx] [-c "comment"] [-d up:xx:yy] -i 显示 GUI 界面，-l 注销，-s 关机，-r 重启，-a 放弃关机，-f 强制程序关闭而没有警告，-m //computername 远程关机/重启动/放弃，-t xx 超时为 xx 秒，-c "comment" 关闭注释(最大 127 个字符) -d [u][p]:xx:yy 关闭原因代码,u 是用户代码,p 是一个计划的关闭代码,xx 是一个主要原因代码(小于 256 的正整数),yy 是一个次要原因代码(小于 65536 的正整数)
                    System.Diagnostics.Process.Start("shutdown.exe", "-l");
                }

                //遍历数列添加一行记录到toolStripDropDownButton1下拉菜单和toolStripTextBox1路径信息栏
                foreach (string gamePath in gamePathList)
                {
                    //添加到下拉列表，当前游戏路径更新
                    toolStripDropDownButton_GameList.DropDownItems.Add(gamePath);
                    toolStripDropDownButton_GameList.DropDownItems[toolStripDropDownButton_GameList.DropDownItems.Count - 1].Image = imageList1.Images[0];
                }
            }
            else
            {
                //如果GAMEList.ini文本不存在，则提示添加新游戏
                DialogResult res = MessageBox.Show(messageBox_AddGame, messageBox_AddGameTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);//【提示】是否添加新游戏
                if (res == DialogResult.Yes)
                {
                    toolStripButton_AddGame_Click(sender, e);//添加新游戏
                }
            }

            //更新ListView显示
            RefreshListView(toolStripTextBox1.Text);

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

                //读取记录游戏列表的GAMEList.ini文本，获取游戏列表到字符串，如果没有任何游戏或不存在相同名称游戏，则添加到游戏目录
                string gamePathListString = ControlTXTFile.ReadAllText((Application.StartupPath + "\\GAMEList.ini"));
                if (gamePathListString != null && gamePathListString.Trim() != "")
                {
                    //如果已经存在这条游戏记录，则不需要添加
                    if (gamePathListString.ToLower().Contains(gamePath.ToLower()))
                    {
                        MessageBox.Show(messageBox_NoAddGame, messageBox_AddGameTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】不需要添加

                        //当前游戏路径更新
                        toolStripTextBox1.Text = gamePath;
                    }
                    else
                    {
                        //如果不存在这条游戏记录，添加一行记录到游戏列表的GAMEList.ini文本中
                        ControlTXTFile.AppendLine(Application.StartupPath + "\\GAMEList.ini", gamePath);

                        //添加到下拉列表，当前游戏路径更新
                        toolStripDropDownButton_GameList.DropDownItems.Add(gamePath);
                        toolStripDropDownButton_GameList.DropDownItems[toolStripDropDownButton_GameList.DropDownItems.Count - 1].Image = imageList1.Images[0];
                        toolStripTextBox1.Text = gamePath;
                    }
                }
                else
                {
                    //如果不存在任何游戏记录，添加一行记录到游戏列表的GAMEList.ini文本中
                    ControlTXTFile.AppendLine(Application.StartupPath + "\\GAMEList.ini", gamePath);

                    //添加到下拉列表，当前游戏路径更新
                    toolStripDropDownButton_GameList.DropDownItems.Add(gamePath);
                    toolStripDropDownButton_GameList.DropDownItems[toolStripDropDownButton_GameList.DropDownItems.Count - 1].Image = imageList1.Images[0];
                    toolStripTextBox1.Text = gamePath;
                }
            }

            //更新ListView显示
            RefreshListView(toolStripTextBox1.Text);

            //显示过去游戏目录文件总数
            toolStripStatusLabel_Previous.Text = "/ " + (ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text) - ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text + "\\SmartMM_DB")).ToString() + " Previous Files";

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 切换游戏
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripDropDownButton_GameList_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //获取点击的下拉项，如果不是选择了“编辑游戏列表”的菜单项，则切换游戏
            if (e.ClickedItem.ToString() == toolStripMenuItem_EditGame.Text)
            {
                //打开GAMEList.ini文件
                toolStripMenuItem_GameList_Click(sender, e);
            }
            else
            {
                //当前游戏路径设置为选择行
                toolStripTextBox1.Text = e.ClickedItem.ToString();
            }

            //更新ListView显示
            RefreshListView(toolStripTextBox1.Text);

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

            //设置listView2显示模式为图标，复选框隐藏
            listView2.View = View.LargeIcon;
            listView2.CheckBoxes = false;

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

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------切换模式，安装、卸载游戏的内容-----------------------------------------------------------------

        /// <summary>
        /// 设置为关联模式
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_Relation_Click(object sender, EventArgs e)
        {
            //读取记录游戏列表的GAMEList.ini文本，获取游戏列表到数组，遍历所有游戏内游戏DONE主目录均为空，则可以更改，否则不允许
            string[] gamePathList = ControlTXTFile.ReadAllLines(Application.StartupPath + "\\GAMEList.ini");
            if (gamePathList != null && gamePathList.Length > 0)
            {
                //遍历判断所有游戏列表内游戏DONE主目录路径内是否有空文件夹,默认均“是-空文件夹”
                bool allDONEFolderIsEmpty = true;
                foreach (string gamePath in gamePathList)
                {
                    //如果某个游戏DONE主目录内存在非空文件夹，则设置为“不是-空文件夹”
                    if (!ControlALLFile.IsEmptyFolder(gamePath + "\\SmartMM_DB\\DONE"))
                    {
                        allDONEFolderIsEmpty = false;
                    }
                }
                //如果所有游戏列表内游戏DONE主目录路径均“是-空文件夹”，则更改设置，并写入APPSetting.xml配置为关联模式
                if (allDONEFolderIsEmpty)
                {
                    modInstallOption = "关联模式";//定义变量值
                    ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "InstallOption", "关联模式");//窗口标题
                    MessageBox.Show(messageBox_RelationInstallOptionSucess, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】切换关联模式成功
                }
                else
                {
                    MessageBox.Show(messageBox_RelationInstallOptionError, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】切换关联模式失败
                }
            }
            else
            {
                //如果记录游戏列表的GAMEList.ini文本不存在，并判断当前应用程序目录内游戏DONE主目录路径均“是-空文件夹”，则更改设置，并写入APPSetting.xml配置为关联模式
                if (ControlALLFile.IsEmptyFolder(Application.StartupPath + "\\SmartMM_DB\\DONE"))
                {
                    modInstallOption = "关联模式";//定义变量值
                    ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "InstallOption", "关联模式");//窗口标题
                    MessageBox.Show(messageBox_RelationInstallOptionSucess, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】切换关联模式成功
                }
                else
                {
                    MessageBox.Show(messageBox_RelationInstallOptionError, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】切换安装/卸载模式失败
                }
            }

            //更改安装/卸载模式状态栏信息
            toolStripStatusLabel_Mode.Text = modInstallOption;
        }

        /// <summary>
        /// 设置为严格模式
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_Severe_Click(object sender, EventArgs e)
        {
            //读取记录游戏列表的GAMEList.ini文本，获取游戏列表到数组，遍历所有游戏内游戏DONE主目录均为空，则可以更改，否则不允许
            string[] gamePathList = ControlTXTFile.ReadAllLines(Application.StartupPath + "\\GAMEList.ini");
            if (gamePathList != null && gamePathList.Length > 0)
            {
                //遍历判断所有游戏列表内游戏DONE主目录路径内是否有空文件夹,默认均“是-空文件夹”
                bool allDONEFolderIsEmpty = true;
                foreach (string gamePath in gamePathList)
                {
                    //如果某个游戏DONE主目录内存在非空文件夹，则设置为“不是-空文件夹”
                    if (!ControlALLFile.IsEmptyFolder(gamePath + "\\SmartMM_DB\\DONE"))
                    {
                        allDONEFolderIsEmpty = false;
                    }
                }
                //如果所有游戏列表内游戏DONE主目录路径均“是-空文件夹”，则更改设置，并写入APPSetting.xml配置为关联模式
                if (allDONEFolderIsEmpty)
                {
                    modInstallOption = "严格模式";//定义变量值
                    ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "InstallOption", "严格模式");//窗口标题
                    MessageBox.Show(messageBox_SevereInstallOptionSucess, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】切换安装/卸载模式成功
                }
                else
                {
                    MessageBox.Show(messageBox_SevereInstallOptionError, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】切换安装/卸载模式失败
                }
            }
            else
            {
                //如果记录游戏列表的GAMEList.ini文本不存在，并判断当前应用程序目录内游戏DONE主目录路径均“是-空文件夹”，则更改设置，并写入APPSetting.xml配置为关联模式
                if (ControlALLFile.IsEmptyFolder(Application.StartupPath + "\\SmartMM_DB\\DONE"))
                {
                    modInstallOption = "严格模式";//定义变量值
                    ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "InstallOption", "严格模式");//窗口标题
                    MessageBox.Show(messageBox_SevereInstallOptionSucess, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】切换安装/卸载模式成功
                }
                else
                {
                    MessageBox.Show(messageBox_SevereInstallOptionError, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】切换安装/卸载模式失败
                }
            }

            //更改安装/卸载模式状态栏信息
            toolStripStatusLabel_Mode.Text = modInstallOption;
        }

        /// <summary>
        /// 安装MOD
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_InstallMOD_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //读取设置信息，按照不同模式安装MOD
            if (modInstallOption == "关联模式")
            {
                RelationInstallMOD();
            }
            else
            {
                SevereInstallMOD();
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

            //读取设置信息，按照不同模式卸载MOD
            if (modInstallOption == "关联模式")
            {
                RelationUninstallMOD();
            }
            else
            {
                SevereUninstMOD();
            }

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------导入、导出ZIP格式MOD文件，删除MOD--------------------------------------------------------------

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

                    //判断选择解压的MOD文件是否已经在MODS主目录和DONE主目录存在同名的子文件夹，如果不存在则可以解压缩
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
                    //判断选择解压的MOD文件是否已经在MODS主目录和DONE主目录存在同名的子文件夹，如果不存在则可以解压缩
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

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 删除选择的MOD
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

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------listView2点击时显示关联MOD---------------------------------------------------------------------

        /// <summary>
        /// 点击listView2的时候，显示关联的MOD
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void listView2_Click(object sender, EventArgs e)
        {
            //设置listView2显示模式为列表，调整列宽,复选框
            listView2.View = View.Details;
            listView2.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);//自动调整列宽
            listView2.CheckBoxes = true;

            //先把listView2全部复选框都去掉
            int itemCount = listView2.Items.Count;//listView2总行数
            for (int i = 0; i < itemCount; i++)
            {
                listView2.Items[i].Checked = false;//第i行
            }

            //读取设置信息，根据不同模式，显示不同的关联MOD信息信息
            if (modInstallOption == "关联模式")
            {
                relationMODList = new List<string>();//记录关联的MOD列表重新赋予空值
                string selectDONEItemFolderPath = GetSelectItemPath(this.listView2);//获取选择的DONE内MOD子目录的路径
                GetSelectRelationMOD(selectDONEItemFolderPath);//递归获取关联的MOD列表

                //遍历关联的MOD列表的路径是否与当前listView2路径相同，如果相同则选中
                foreach (string relationMOD in relationMODList)
                {
                    for (int i = 0; i < listView2.Items.Count; i++)
                    {
                        if (relationMOD == listView2.Items[i].SubItems[1].Text)
                        {
                            listView2.Items[i].Checked = true; ;//第i行
                        }
                    }
                }
            }
            else
            {
                //获取当前选择的listView行，将后面的所有行均选中
                int selectItemIndex = listView2.SelectedIndices[0];//选择行的序号
                int lastItemIndex = listView2.Items.Count - 1;//最后一行的序号
                for (int i = listView2.Items.Count - 1; i >= selectItemIndex; i--)
                {
                    listView2.Items[i].Checked = true; ;//第i行
                }
            }
        }

        /// <summary>
        /// listView2失去焦点时候，复位
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void listView2_Leave(object sender, EventArgs e)
        {
            //设置listView2显示模式为图标，复选框隐藏
            listView2.View = View.LargeIcon;
            listView2.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);//自动调整列宽
            listView2.CheckBoxes = false;
        }

        /// <summary>
        /// 记录所有关联的MOD列表
        /// </summary>
        private List<string> relationMODList = new List<string>();

        /// <summary>
        /// 【方法】关联模式下，通过递归获取所有当前选择的MOD和相关联的MOD文件夹列表到relationMODList变量中
        /// </summary>
        /// <param name="selectDONESubfolderPath">当前选择的DONE内MOD子目录路径</param>
        private void GetSelectRelationMOD(string selectDONESubfolderPath)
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
                            //添加上该关联的MOD
                            relationMODList.Add(relationDONESubfolderPath);
                        }
                        else
                        {
                            //如果存在，则递归到更深目录进行检查添加
                            GetSelectRelationMOD(relationDONESubfolderPath);
                        }
                    }
                }

                //遍历递归完成，把当前选择行的MOD添加上
                relationMODList.Add(selectDONESubfolderPath);
            }
            else
            {
                //如果RelationMODList.ini文件不存在，则表明选择的DONE内MOD子目录没有关联的MOD，把当前选择行的MOD添加上
                relationMODList.Add(selectDONESubfolderPath);
            }
        }

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------其他-------------------------------------------------------------------------------------------

        /// <summary>
        /// 更改界面语言
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void languageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //选择XML语言文件,复制到根目录,然后更改界面语言
            OpenFileDialog fileBrowserDialog1 = new OpenFileDialog();
            fileBrowserDialog1.Filter = "XML language File (*.xml)|*.xml|All File (*.*)|*.*";
            fileBrowserDialog1.InitialDirectory = Application.StartupPath + "\\Language";
            if (fileBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectFile = fileBrowserDialog1.FileName;//选择的XML文件
                string destFile = Application.StartupPath + "\\AppLanguage.xml";//XML文件复制到的位置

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
        /// 刷新界面显示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_RefreshListView_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //刷新窗体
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
        /// 编辑游戏列表文件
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
        /// listView1显示为图标
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_ShowIconMODS_Click(object sender, EventArgs e)
        {
            listView1.View = View.LargeIcon;
        }

        //listView1显示为列表
        private void toolStripMenuItem_ShowListMODS_Click(object sender, EventArgs e)
        {
            listView1.View = View.Details;
            listView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);//自动调整列宽
            if (listView1.Items.Count == 0)//如果为0行，则设置固定列宽
            {
                listView1.Columns[0].Width = 300;
                listView1.Columns[1].Width = 400;
                listView1.Columns[2].Width = 150;
            }
        }

        //listView2显示为图标
        private void toolStripMenuItem_ShowIconDONE_Click(object sender, EventArgs e)
        {
            listView2.View = View.LargeIcon;
        }

        //listView2显示为列表
        private void toolStripMenuItem_ShowListDONE_Click(object sender, EventArgs e)
        {
            listView2.View = View.Details;
            listView2.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);//自动调整列宽
            if (listView2.Items.Count == 0)//如果为0行，则设置固定列宽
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
            //退出时，写入最后修改的游戏目录到设置文件，以便于下次直接加载
            ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "LastEditGame", toolStripTextBox1.Text);

            if (MessageBox.Show(messageBox_ExitApp, messageBox_ExitAppTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
            {
                //关闭
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 自动调整toolStripTextBox宽度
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