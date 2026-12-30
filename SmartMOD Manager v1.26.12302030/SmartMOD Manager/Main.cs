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
        /// <summary>
        /// 构造函数,初始化子窗口
        /// </summary>
        public Main()
        {
            InitializeComponent();

            //初始化用于显示ListView的MODS和DONE子窗口
            listViewDONE.listView2.ContextMenuStrip = this.contextMenuStrip1;//设置ListView2右键菜单
            listViewDONE.listView2.Click += listView2_Click;//ListView2增加鼠标点击事件
            listViewDONE.listView2.Leave += listView2_Leave;//ListView2增加失去焦点事件
            listViewMODS.listView1.ContextMenuStrip = this.contextMenuStrip1;//设置ListView1右键菜单
            listViewMODS.listView1.DragEnter += listView1_DragEnter;//ListView1增加拖放事件
            listViewMODS.listView1.DragDrop += listView1_DragDrop;//ListView1增加拖放完成事件

            //显示用于显示ListView的MODS和DONE子窗口
            listViewDONE.MdiParent = this;
            listViewDONE.Show();
            listViewMODS.MdiParent = this;
            listViewMODS.Show();
        }

        #region 【定义MOD目录、设置信息、子窗口全局变量】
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
        /// 用来确定是否关闭注销提示框（关闭、不关闭），默认为不关闭。
        /// </summary>
        private string closeShutdownInfo = "不关闭";

        /// <summary>
        /// 用来确定游戏安装/卸载模式（严格模式、关联模式），默认为关联模式。
        /// </summary>
        private string modInstallOption = "关联模式";

        /// <summary>
        /// 用来确定自动清理空文件夹（清理、不清理），默认为不清理。
        /// </summary>
        private string deleteEmptyFolder = "不清理";

        /// <summary>
        /// 用来确定ListView1显示模式（列表、图标），默认为列表。
        /// </summary>
        private string styleListView1 = "列表";

        /// <summary>
        /// 用来确定ListView1显示模式（列表、图标），默认为图标。
        /// </summary>
        private string styleListView2 = "图标";

        /// <summary>
        /// 用来确定MDI子窗口显示模式（水平平铺、垂直平铺、堆叠模式），默认为堆叠模式。
        /// </summary>
        private string styleMDILayout = "堆叠模式";

        /// <summary>
        /// 用来确定主窗口颜色样式（浅色模式、深色模式），默认为浅色模式。
        /// </summary>
        private string styleMainColor = "浅色模式";

        /// <summary>
        /// 用来确定主窗口背景图片地址
        /// </summary>
        private string styleBackground = null;

        /// <summary>
        /// 用来确定主窗口背景图片平铺模式（满铺、居中、左上、拉伸、放大），默认为满铺。
        /// </summary>
        private string styleBackgroundAlign = "满铺";

        /// <summary>
        /// 创建显示MODS的子窗口
        /// </summary>
        private ListViewMODS listViewMODS = new ListViewMODS();

        /// <summary>
        /// 创建显示DONE的子窗口
        /// </summary>
        private ListViewDONE listViewDONE = new ListViewDONE();
        #endregion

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

            #region 【读取设置信息，初始化设置的内容】
            //获取相关的设置，如果APPSetting.xml文件存在则读取，否则就从资源文件创建文件到根目录
            if (File.Exists(Application.StartupPath + "\\APPSetting.xml"))
            {
                closeShutdownInfo = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "closeShutdownInfo");//获取关闭提示框设置
                modInstallOption = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "modInstallOption");//获取安装/卸载模式设置
                deleteEmptyFolder = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "deleteEmptyFolder");//获取删除空文件夹设置
                styleListView1 = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleListView1");//获取ListView1显示设置
                styleListView2 = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleListView2");//获取ListView2显示设置
                styleMDILayout = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleMDILayout");//获取MDI子窗口显示设置
                styleMainColor = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleMainColor");//获取主窗口颜色样式
                styleBackground = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleBackground");//获取主窗口背景图片
                styleBackgroundAlign = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleBackgroundAlign");//获取主窗口背景图片平铺方式
                toolStripTextBox1.Text = ControlXMLFile.ReadXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "lastEditGame");//获取当前游戏目录

                //依据获取设置，显示状态栏安装/卸载模式
                toolStripStatusLabel_Mode.Text = modInstallOption;

                //依据获取设置，“关闭注销Windows提示”显示对号图标
                if (closeShutdownInfo == "关闭")
                {
                    toolStripMenuItem_ShutdownInfo.Image = imageList_Option.Images[0];
                }

                //依据获取设置，“卸载后自动删除空文件夹”显示对号图标
                if (deleteEmptyFolder == "清理")
                {
                    toolStripMenuItem_DelEmptyFolder.Image = imageList_Option.Images[0];
                }

                //依据获取设置，切换显示“窗口排列方式”
                switch (styleMDILayout)
                {
                    case "水平平铺":
                        toolStripMenuItem_LayoutH_Click(sender, e);
                        break;
                    case "垂直平铺":
                        toolStripMenuItem_LayoutV_Click(sender, e);
                        break;
                    case "堆叠模式":
                        toolStripMenuItem_LayoutC_Click(sender, e);
                        break;
                }

                //依据获取设置，切换显示“列表显示方式”
                if (styleListView1 == "图标")
                {
                    toolStripMenuItem_MODSIcon_Click(sender, e);
                }
                else
                {
                    toolStripMenuItem_MODSList_Click(sender, e);
                }

                //依据获取设置，切换显示“列表显示方式”
                if (styleListView2 == "列表")
                {
                    toolStripMenuItem_DONEList_Click(sender, e);
                }
                else
                {
                    toolStripMenuItem_DONEIcon_Click(sender, e);
                }

                //依据获取设置，切换显示“主窗口背景颜色”
                if (styleMainColor == "深色模式")
                {
                    toolStripMenuItem_ColorDark_Click(sender, e);
                }
                else
                {
                    toolStripMenuItem_ColorLight_Click(sender, e);
                }

                //依据获取设置，显示窗体背景图片
                if (styleBackground != null && styleBackground.Trim() != "")
                {
                    this.BackgroundImage = Image.FromFile(styleBackground);
                }

                //依据获取设置，切换显示窗体图片对齐模式
                switch (styleBackgroundAlign)
                {
                    case "满铺":
                        this.BackgroundImageLayout = ImageLayout.Tile;
                        break;
                    case "居中":
                        this.BackgroundImageLayout = ImageLayout.Center;
                        break;
                    case "左上":
                        this.BackgroundImageLayout = ImageLayout.None;
                        break;
                    case "拉伸":
                        this.BackgroundImageLayout = ImageLayout.Stretch;
                        break;
                    case "放大":
                        this.BackgroundImageLayout = ImageLayout.Zoom;
                        break;
                }
            }
            else
            {
                //如果APPSetting.xml文件不存在，从资源文件创建APPSetting.xml文件到根目录
                ControlRESFile.ExportRESFile("SmartMOD_Manager.APPSetting.xml", Application.StartupPath + "\\APPSetting.xml");
                toolStripTextBox1.Text = Application.StartupPath;//设置为APP所在目录为当前游戏目录
            }
            #endregion

            #region 【读取游戏列表，添加到下拉菜单】
            //读取记录游戏列表的GAMEList.ini文本，获取游戏列表到数组，并通过遍历添加到菜单项中
            string[] gamePathList = ControlTXTFile.ReadAllLines(Application.StartupPath + "\\GAMEList.ini");
            if (gamePathList != null && gamePathList.Length > 0)
            {
                //如果设置为不关闭提醒，则一直提醒是否注销电脑
                if (closeShutdownInfo != "关闭")
                {
                    DialogResult dlg = MessageBox.Show(messageBox_Shutdown, messageBox_ShutdownTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);//【提示】是否注销Windows
                    if (dlg == DialogResult.Yes)
                    {
                        //方法解释：shutdown [-i | -l | -s | -r | -a] [-f] [-m //computername] [-t xx] [-c "comment"] [-d up:xx:yy] -i 显示 GUI 界面，-l 注销，-s 关机，-r 重启，-a 放弃关机，-f 强制程序关闭而没有警告，-m //computername 远程关机/重启动/放弃，-t xx 超时为 xx 秒，-c "comment" 关闭注释(最大 127 个字符) -d [u][p]:xx:yy 关闭原因代码,u 是用户代码,p 是一个计划的关闭代码,xx 是一个主要原因代码(小于 256 的正整数),yy 是一个次要原因代码(小于 65536 的正整数)
                        System.Diagnostics.Process.Start("shutdown.exe", "-l");
                    }
                }

                //遍历数列添加一行记录到toolStripDropDownButton1下拉菜单
                foreach (string gamePath in gamePathList)
                {
                    //添加到下拉列表，当前游戏路径更新
                    toolStripDropDownButton_GameList.DropDownItems.Add(gamePath);
                    toolStripDropDownButton_GameList.DropDownItems[toolStripDropDownButton_GameList.DropDownItems.Count - 1].Image = imageList_Game.Images[0];
                }
            }
            #endregion

            //更新ListView显示
            RefreshFormDisplay(toolStripTextBox1.Text);

            //显示过去游戏目录文件总数
            toolStripStatusLabel_Previous.Text = "/ " + (ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text) - ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text + "\\SMM_DATABASE")).ToString() + " Previous Files";

            //调整toolStripTextBox1显示尺寸
            toolStripTextBox1.Width = toolStrip2.Width - toolStripLabel_GameFolder.Width - toolStripButton_OpenGameFolder.Width - toolStripButton_OpenMODSFolder.Width - toolStripButton_OpenMODFolder.Width - 25;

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
                string gamePathListString = ControlTXTFile.ReadAllText(Application.StartupPath + "\\GAMEList.ini");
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
                        toolStripDropDownButton_GameList.DropDownItems[toolStripDropDownButton_GameList.DropDownItems.Count - 1].Image = imageList_Game.Images[0];
                        toolStripTextBox1.Text = gamePath;
                    }
                }
                else
                {
                    //如果GAMEList.ini文件不存在，或者其中没有任何记录，添加一行记录到游戏列表的GAMEList.ini文本中
                    ControlTXTFile.AppendLine(Application.StartupPath + "\\GAMEList.ini", gamePath);

                    //添加到下拉列表，当前游戏路径更新
                    toolStripDropDownButton_GameList.DropDownItems.Add(gamePath);
                    toolStripDropDownButton_GameList.DropDownItems[toolStripDropDownButton_GameList.DropDownItems.Count - 1].Image = imageList_Game.Images[0];
                    toolStripTextBox1.Text = gamePath;
                }
            }

            //更新ListView显示
            RefreshFormDisplay(toolStripTextBox1.Text);

            //显示过去游戏目录文件总数
            toolStripStatusLabel_Previous.Text = "/ " + (ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text) - ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text + "\\SMM_DATABASE")).ToString() + " Previous Files";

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
            RefreshFormDisplay(toolStripTextBox1.Text);

            //显示过去游戏目录文件总数
            toolStripStatusLabel_Previous.Text = "/ " + (ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text) - ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text + "\\SMM_DATABASE")).ToString() + " Previous Files";

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        #region 【方法：刷新界面及Listview显示信息】
        /// <summary>
        /// 【方法】刷新界面及Listview显示信息
        /// </summary>
        /// <param name="gamePath">游戏目录</param>
        private void RefreshFormDisplay(string gamePath)
        {
            //设置各主目录默认路径
            gameFolder = gamePath;
            gameMODSFolder = gameFolder + "\\SMM_DATABASE\\MODS";
            gameDONEFolder = gameFolder + "\\SMM_DATABASE\\DONE";
            gameBACKFolder = gameFolder + "\\SMM_DATABASE\\BACK";

            //如果不存在各主目录则创建各主目录
            ControlALLFile.CreateFolderOrGetSubfolderList(gameMODSFolder, true);
            ControlALLFile.CreateFolderOrGetSubfolderList(gameDONEFolder, true);
            ControlALLFile.CreateFolderOrGetSubfolderList(gameBACKFolder, true);

            //根据游戏目录；获取MODS主目录内所有子目录，更新到ListView1，获取DONE主目录内所有子目录，更新到ListView2
            GetAllFolderToListView(gameMODSFolder, listViewMODS.listView1);//获取MODS主目录内所有子目录，更新到ListView1
            GetAllFolderToListView(gameDONEFolder, listViewDONE.listView2);//获取DONE主目录内所有子目录，更新到ListView2

            //显示用于显示ListView的MODS和DONE子窗口
            listViewDONE.MdiParent = this;
            listViewDONE.Show();
            listViewMODS.MdiParent = this;
            listViewMODS.Show();

            //自动调整ListView的列宽
            listViewMODS.listView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            listViewDONE.listView2.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            if (listViewMODS.listView1.Items.Count == 0)
            {
                listViewMODS.listView1.Columns[0].Width = 150;
                listViewMODS.listView1.Columns[1].Width = 250;
                listViewMODS.listView1.Columns[2].Width = 100;
            }
            if (listViewDONE.listView2.Items.Count == 0)
            {
                listViewDONE.listView2.Columns[0].Width = 150;
                listViewDONE.listView2.Columns[1].Width = 250;
                listViewDONE.listView2.Columns[2].Width = 100;
            }

            //切换侦听文件夹内容的变动，写入"Log.txt"
            GameFolderWatcher(gameFolder);

            //显示当前游戏目录文件总数
            toolStripStatusLabel_Current.Text = " Current " + (ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text) - ControlALLFile.GetFolderFileCount(toolStripTextBox1.Text + "\\SMM_DATABASE")).ToString();
        }
        #endregion

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------切换模式，安装、卸载游戏的内容-----------------------------------------------------------------

        #region 【设置：“卸载后自动删除空文件夹”】
        /// <summary>
        /// 在设置中，设置是否在卸载完成后，清理空文件夹
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_DelEmptyFolder_Click(object sender, EventArgs e)
        {
            if (deleteEmptyFolder == "不清理")
            {
                deleteEmptyFolder = "清理";
                //设置菜单前面是否显示对号图标
                toolStripMenuItem_DelEmptyFolder.Image = imageList_Option.Images[0];
            }
            else
            {
                deleteEmptyFolder = "不清理";
                //设置菜单前面是否显示对号图标
                toolStripMenuItem_DelEmptyFolder.Image = null;
            }
        }
        #endregion

        #region 【设置：“安装/卸载模式”】
        /// <summary>
        /// 在设置中，设置为关联模式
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
                    if (!ControlALLFile.IsEmptyFolder(gamePath + "\\SMM_DATABASE\\DONE"))
                    {
                        allDONEFolderIsEmpty = false;
                    }
                }
                //如果所有游戏列表内游戏DONE主目录路径均“是-空文件夹”，则更改设置
                if (allDONEFolderIsEmpty)
                {
                    modInstallOption = "关联模式";//定义变量值
                    MessageBox.Show(messageBox_RelationInstallOptionSucess, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】切换关联模式成功
                }
                else
                {
                    MessageBox.Show(messageBox_RelationInstallOptionError, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】切换关联模式失败
                }
            }
            else
            {
                //如果记录游戏列表的GAMEList.ini文本不存在，并判断当前应用程序目录内游戏DONE主目录路径均“是-空文件夹”，则更改设置
                if (ControlALLFile.IsEmptyFolder(Application.StartupPath + "\\SMM_DATABASE\\DONE"))
                {
                    modInstallOption = "关联模式";//定义变量值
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
        /// 在设置中，设置为严格模式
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
                    if (!ControlALLFile.IsEmptyFolder(gamePath + "\\SMM_DATABASE\\DONE"))
                    {
                        allDONEFolderIsEmpty = false;
                    }
                }
                //如果所有游戏列表内游戏DONE主目录路径均“是-空文件夹”，则更改设置
                if (allDONEFolderIsEmpty)
                {
                    modInstallOption = "严格模式";//定义变量值
                    MessageBox.Show(messageBox_SevereInstallOptionSucess, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】切换安装/卸载模式成功
                }
                else
                {
                    MessageBox.Show(messageBox_SevereInstallOptionError, messageBox_InstallOptionTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);//【提示】切换安装/卸载模式失败
                }
            }
            else
            {
                //如果记录游戏列表的GAMEList.ini文本不存在，并判断当前应用程序目录内游戏DONE主目录路径均“是-空文件夹”，则更改设置
                if (ControlALLFile.IsEmptyFolder(Application.StartupPath + "\\SMM_DATABASE\\DONE"))
                {
                    modInstallOption = "严格模式";//定义变量值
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
        #endregion

        /// <summary>
        /// 安装MOD
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_InstallMOD_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //如果listView1是活动控件，才可以操作
            if (listViewMODS.listView1.Focused)
            {
                //读取设置信息，按照不同模式安装MOD
                if (modInstallOption == "关联模式")
                {
                    RelationInstallMOD();
                }
                else
                {
                    SevereInstallMOD();
                }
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

            //如果listView2是活动控件，才可以操作
            if (listViewDONE.listView2.Focused)
            {
                //读取设置信息，按照不同模式卸载MOD
                if (modInstallOption == "关联模式")
                {
                    RelationUninstallMOD();
                }
                else
                {
                    SevereUninstMOD();
                }
            }

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 卸载全部MOD
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_UnistallAll_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //如果listView2是活动控件，才可以操作
            if (listViewDONE.listView2.Focused)
            {
                UninstAllMOD();
            }

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------导入、导出ZIP格式MOD文件，查看信息，删除MOD----------------------------------------------------

        /// <summary>
        /// 打开ZIP格式的MOD文件，解压缩到MODS主目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_ImportMOD_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //选择MOD压缩包所在的位置
            OpenFileDialog fileBrowserDialog1 = new OpenFileDialog();
            fileBrowserDialog1.Filter = "ZIP Mod File (*.zip)|*.zip|All File (*.*)|*.*";
            if (fileBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                //获取选择的ZIP压缩包路径
                string selectZIPFilePath = fileBrowserDialog1.FileName;

                //解压导入MOD
                ImportPackingMOD(selectZIPFilePath);
            }

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        #region 【通过拖拽方法解压缩ZIP格式的MOD文件】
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

            //获取拖拽文件的路径
            string selectZIPFilePath = ((Array)e.Data.GetData(DataFormats.FileDrop)).GetValue(0).ToString();

            //如果格式为zip，则可以继续操作
            if (Path.GetExtension(selectZIPFilePath) == ".zip")
            {
                //解压导入MOD
                ImportPackingMOD(selectZIPFilePath);
            }

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }
        #endregion

        /// <summary>
        /// 压缩选择的MODS内MOD子目录到压缩包
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_ExportMOD_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //如果listView1是活动控件，才可以操作
            if (listViewMODS.listView1.Focused)
            {
                //获取选择的MODS内MOD子目录
                string selectItemFolderPath = GetSelectItemPath(listViewMODS.listView1);//MODS内MOD子目录的路径

                //压缩导出MOD
                ExportPackingMOD(selectItemFolderPath);
            }

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 查看选择的MOD信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_MODInfo_Click(object sender, EventArgs e)
        {
            //显示进度条状态
            toolStripProgressBar_Sucess.Visible = true;

            //判断哪个listView是活动控件，根据不同情况判断查看的是MODS内MOD子目录还是DONE内MOD子目录MOD信息
            string selectItemFolderPath = null;
            if (listViewMODS.listView1.Focused)
            {
                selectItemFolderPath = GetSelectItemPath(listViewMODS.listView1);//MODS内MOD子目录的路径
            }
            else if (listViewDONE.listView2.Focused)
            {
                selectItemFolderPath = GetSelectItemPath(listViewDONE.listView2);//DONE内MOD子目录的路径
            }

            //打开信息窗口
            Information information = new Information(selectItemFolderPath, styleMainColor);
            information.Show();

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

            //如果listView1是活动控件，才可以操作
            if (listViewMODS.listView1.Focused)
            {
                //获取选择的MODS内MOD子目录
                string selectItemFolderPath = GetSelectItemPath(listViewMODS.listView1);//MODS内MOD子目录的路径

                //删除选择MOD
                DeletePackingMOD(selectItemFolderPath);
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
            //点击时，设置listView2显示模式为列表，并显示复选框，自动调整列宽
            listViewDONE.listView2.View = View.Details;
            listViewDONE.listView2.CheckBoxes = true;
            listViewDONE.listView2.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);//自动调整列宽

            //先把listView2全部复选框都去掉
            int itemCount = listViewDONE.listView2.Items.Count;//listView2总行数
            for (int i = 0; i < itemCount; i++)
            {
                listViewDONE.listView2.Items[i].Checked = false;//第i行
            }

            //读取设置信息，根据不同模式，显示不同的关联MOD信息信息
            if (modInstallOption == "关联模式")
            {
                relationMODList = new List<string>();//记录关联的MOD列表重新赋予空值
                string selectDONEItemFolderPath = GetSelectItemPath(listViewDONE.listView2);//获取选择的DONE内MOD子目录的路径
                GetSelectRelationMOD(selectDONEItemFolderPath);//递归获取关联的MOD列表

                //遍历关联的MOD列表的路径是否与当前listView2路径相同，如果相同则选中
                foreach (string relationMOD in relationMODList)
                {
                    for (int i = 0; i < listViewDONE.listView2.Items.Count; i++)
                    {
                        if (relationMOD == listViewDONE.listView2.Items[i].SubItems[1].Text)
                        {
                            listViewDONE.listView2.Items[i].Checked = true; ;//第i行
                        }
                    }
                }
            }
            else
            {
                //获取当前选择的listView行，将后面的所有行均选中
                int selectItemIndex = listViewDONE.listView2.SelectedIndices[0];//选择行的序号
                int lastItemIndex = listViewDONE.listView2.Items.Count - 1;//最后一行的序号
                for (int i = listViewDONE.listView2.Items.Count - 1; i >= selectItemIndex; i--)
                {
                    listViewDONE.listView2.Items[i].Checked = true; ;//第i行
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
            //失去焦点时，根据用户设置恢复listView2显示模式，并且不显示复选框，自动调整列宽
            if (styleListView2 == "图标")
            {
                //如果设置listView2显示模式为图标，则复选框隐藏 
                listViewDONE.listView2.View = View.LargeIcon;
            }
            listViewDONE.listView2.CheckBoxes = false;
            listViewDONE.listView2.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);//自动调整列宽
        }

        #region 【方法：通过递归获取关联的MOD列表的方法】
        /// <summary>
        /// 【缓存】记录所有关联的MOD列表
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
                //倒序循环获关联的MOD信息数组，并检查关联的MOD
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
        #endregion

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------设置相关模式-----------------------------------------------------------------------------------

        #region 【设置：“关闭注销Windows提示”】
        /// <summary>
        /// 在设置中，设置打开软件时，是否自动弹出注销windows的消息框
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_ShutdownInfo_Click(object sender, EventArgs e)
        {
            if (closeShutdownInfo == "不关闭")
            {
                closeShutdownInfo = "关闭";
                //设置菜单前面是否显示对号图标
                toolStripMenuItem_ShutdownInfo.Image = imageList_Option.Images[0];
            }
            else
            {
                closeShutdownInfo = "不关闭";
                //设置菜单前面是否显示对号图标
                toolStripMenuItem_ShutdownInfo.Image = null;
            }
        }
        #endregion

        #region 【设置：“窗口排列方式”】
        /// <summary>
        /// 在设置中，设置MDI子窗口显示模式为“水平平铺”
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_LayoutH_Click(object sender, EventArgs e)
        {
            styleMDILayout = "水平平铺";
            this.LayoutMdi(MdiLayout.TileHorizontal);//窗口水平平铺

            //设置菜单前面是否显示对号图标
            contextMenuItem_LayoutH.Image = toolStripMenuItem_LayoutH.Image = imageList_Option.Images[0];
            contextMenuItem_LayoutV.Image = toolStripMenuItem_LayoutV.Image = null;
            contextMenuItem_LayoutC.Image = toolStripMenuItem_LayoutC.Image = null;
        }

        //显示模式为“垂直平铺”
        private void toolStripMenuItem_LayoutV_Click(object sender, EventArgs e)
        {
            styleMDILayout = "垂直平铺";
            this.LayoutMdi(MdiLayout.TileVertical);//窗口垂直平铺

            //设置菜单前面是否显示对号图标
            contextMenuItem_LayoutH.Image = toolStripMenuItem_LayoutH.Image = null;
            contextMenuItem_LayoutV.Image = toolStripMenuItem_LayoutV.Image = imageList_Option.Images[0];
            contextMenuItem_LayoutC.Image = toolStripMenuItem_LayoutC.Image = null;
        }

        //显示模式为“堆叠模式”
        private void toolStripMenuItem_LayoutC_Click(object sender, EventArgs e)
        {
            styleMDILayout = "堆叠模式";
            this.LayoutMdi(MdiLayout.Cascade);//窗口堆叠模式

            //设置菜单前面是否显示对号图标
            contextMenuItem_LayoutH.Image = toolStripMenuItem_LayoutH.Image = null;
            contextMenuItem_LayoutV.Image = toolStripMenuItem_LayoutV.Image = null;
            contextMenuItem_LayoutC.Image = toolStripMenuItem_LayoutC.Image = imageList_Option.Images[0];
        }
        #endregion

        #region 【设置：“列表显示方式”】
        /// <summary>
        /// 在设置中，设置listView1显示为“图标”
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_MODSIcon_Click(object sender, EventArgs e)
        {
            styleListView1 = "图标";
            listViewMODS.listView1.View = View.LargeIcon;

            //设置菜单前面是否显示对号图标
            contextStripMenuItem_ModsIcon.Image = toolStripMenuItem_MODSIcon.Image = imageList_Option.Images[0];
            contextStripMenuItem_ModsList.Image = toolStripMenuItem_MODSList.Image = null;
        }

        //listView1显示为“列表”
        private void toolStripMenuItem_MODSList_Click(object sender, EventArgs e)
        {
            styleListView1 = "列表";
            listViewMODS.listView1.View = View.Details;

            //设置菜单前面是否显示对号图标
            contextStripMenuItem_ModsIcon.Image = toolStripMenuItem_MODSIcon.Image = null;
            contextStripMenuItem_ModsList.Image = toolStripMenuItem_MODSList.Image = imageList_Option.Images[0];
        }

        //listView2显示为“图标”
        private void toolStripMenuItem_DONEIcon_Click(object sender, EventArgs e)
        {
            styleListView2 = "图标";
            listViewDONE.listView2.View = View.LargeIcon;
            listViewDONE.listView2.CheckBoxes = false;//刷新时去掉复选框

            //设置菜单前面是否显示对号图标
            contextStripMenuItem_DoneIcon.Image = toolStripMenuItem_DONEIcon.Image = imageList_Option.Images[0];
            contextStripMenuItem_DoneList.Image = toolStripMenuItem_DONEList.Image = null;
        }

        //listView2显示为“列表”
        private void toolStripMenuItem_DONEList_Click(object sender, EventArgs e)
        {
            styleListView2 = "列表";
            listViewDONE.listView2.View = View.Details;
            listViewDONE.listView2.CheckBoxes = false;//刷新时去掉复选框

            //设置菜单前面是否显示对号图标
            contextStripMenuItem_DoneIcon.Image = toolStripMenuItem_DONEList.Image = imageList_Option.Images[0];
            contextStripMenuItem_DoneList.Image = toolStripMenuItem_DONEIcon.Image = null;
        }
        #endregion

        #region 【设置：“主窗口背景颜色”】
        /// <summary>
        /// 在设置中，设置窗体默认颜色显示为“深色模式”
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_ColorDark_Click(object sender, EventArgs e)
        {
            styleMainColor = "深色模式";

            //设置菜单前面是否显示对号图标
            toolStripMenuItem_ColorLight.Image = null;
            toolStripMenuItem_ColorDark.Image = imageList_Option.Images[0];
            //设置主窗口颜色
            toolStrip1.BackColor = Color.FromArgb(32, 32, 35);
            toolStrip2.BackColor = statusStrip1.BackColor = Color.FromArgb(23, 23, 26);
            toolStripLabel_GameFolder.ForeColor = toolStripButton_OpenGameFolder.ForeColor = toolStripButton_OpenMODSFolder.ForeColor = toolStripButton_OpenMODFolder.ForeColor = toolStripStatusLabel_Mode.ForeColor = toolStripStatusLabel_Current.ForeColor = toolStripStatusLabel_Previous.ForeColor = toolStripStatusLabel_Design.ForeColor = Color.LightGray;
            toolStripTextBox1.BackColor = Color.DimGray;
            toolStripTextBox1.ForeColor = Color.FromArgb(23, 23, 26);
            //如果没有设置窗口背景图片，则设置为默认图片
            if (styleBackground == null || styleBackground.Trim() == "")
            {
                this.BackgroundImage = ControlRESFile.GetRESImageValue("SmartMOD_Manager.Properties.Resources", "Dark");
            }
            //设置子窗口内listView颜色
            listViewMODS.listView1.BackColor = listViewDONE.listView2.BackColor = Color.FromArgb(23, 23, 26);
            listViewMODS.listView1.ForeColor = listViewDONE.listView2.ForeColor = Color.LightGray;
        }

        //显示为“浅色模式”
        private void toolStripMenuItem_ColorLight_Click(object sender, EventArgs e)
        {
            styleMainColor = "浅色模式";

            //设置菜单前面是否显示对号图标
            toolStripMenuItem_ColorLight.Image = imageList_Option.Images[0];
            toolStripMenuItem_ColorDark.Image = null;
            //设置主窗口颜色
            toolStrip1.BackColor = Color.FromArgb(51, 60, 78);
            toolStrip2.BackColor = statusStrip1.BackColor = Color.White;
            toolStripLabel_GameFolder.ForeColor = toolStripButton_OpenGameFolder.ForeColor = toolStripButton_OpenMODSFolder.ForeColor = toolStripButton_OpenMODFolder.ForeColor = toolStripStatusLabel_Mode.ForeColor = toolStripStatusLabel_Current.ForeColor = toolStripStatusLabel_Previous.ForeColor = toolStripStatusLabel_Design.ForeColor = Color.Black;
            toolStripTextBox1.BackColor = Color.White;
            toolStripTextBox1.ForeColor = Color.FromArgb(64, 64, 64);
            //如果没有设置窗口背景图片，则设置为默认图片
            if (styleBackground == null || styleBackground.Trim() == "")
            {
                this.BackgroundImage = ControlRESFile.GetRESImageValue("SmartMOD_Manager.Properties.Resources", "Light");
            }
            //设置子窗口内listView颜色
            listViewMODS.listView1.BackColor = listViewDONE.listView2.BackColor = Color.White;
            listViewMODS.listView1.ForeColor = listViewDONE.listView2.ForeColor = Color.Black;
        }
        #endregion

        #region 【设置：“主窗口背景图片”及切换模式、重置】
        /// <summary>
        /// 在设置中，设置主窗体背景图片
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_Setbg_Click(object sender, EventArgs e)
        {
            //选择图片文件
            OpenFileDialog fileBrowserDialog1 = new OpenFileDialog();
            fileBrowserDialog1.Filter = "(*.jpg,*.png,*.jpeg,*.bmp,*.gif)|*.jgp;*.png;*.jpeg;*.bmp;*.gif|All files(*.*)|*.*";
            fileBrowserDialog1.InitialDirectory = Application.StartupPath + "\\Language";
            if (fileBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                styleBackground = fileBrowserDialog1.FileName;//选择的jpg文件
                this.BackgroundImage = Image.FromFile(styleBackground);
            }
        }

        /// <summary>
        /// 在设置中，设置主窗体背景图片平铺模式
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_Alignbg_Click(object sender, EventArgs e)
        {
            //如果窗体背景图片存在，则可以切换平铺模式
            if (styleBackground != null && styleBackground.Trim() != "")
            {
                //设置窗体图片平铺模式
                switch (this.BackgroundImageLayout)
                {
                    case ImageLayout.Zoom:
                        styleBackgroundAlign = "满铺";
                        this.BackgroundImageLayout = ImageLayout.Tile;
                        break;
                    case ImageLayout.Tile:
                        styleBackgroundAlign = "居中";
                        this.BackgroundImageLayout = ImageLayout.Center;
                        break;
                    case ImageLayout.Center:
                        styleBackgroundAlign = "左上";
                        this.BackgroundImageLayout = ImageLayout.None;
                        break;
                    case ImageLayout.None:
                        styleBackgroundAlign = "拉伸";
                        this.BackgroundImageLayout = ImageLayout.Stretch;
                        break;
                    case ImageLayout.Stretch:
                        styleBackgroundAlign = "放大";
                        this.BackgroundImageLayout = ImageLayout.Zoom;
                        break;
                }
            }
        }

        /// <summary>
        /// 在设置中，设置清除主窗体背景图片
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_Clearbg_Click(object sender, EventArgs e)
        {
            //设置为原始图片资源
            styleBackground = "";
            if (styleMainColor == "深色模式")
            {
                this.BackgroundImage = ControlRESFile.GetRESImageValue("SmartMOD_Manager.Properties.Resources", "Dark");
            }
            else
            {
                this.BackgroundImage = ControlRESFile.GetRESImageValue("SmartMOD_Manager.Properties.Resources", "Light");
            }

            //设置满铺
            styleBackgroundAlign = "满铺";
            this.BackgroundImageLayout = ImageLayout.Tile;
        }
        #endregion

        #region 【设置：清理有关配置文件】
        /// <summary>
        /// 删除“GAMEList.ini”文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_DeleteGameList_Click(object sender, EventArgs e)
        {
            //清除游戏目录下拉列表
            int listCount = toolStripDropDownButton_GameList.DropDownItems.Count;
            for (int i = listCount; i > 1; i--)
            {
                toolStripDropDownButton_GameList.DropDownItems[i - 1].Dispose();
            }

            //删除文件
            bool isSuccess = ControlALLFile.DeleteFile(Application.StartupPath + "\\GAMEList.ini");

            //如果删除操作完成，则提示
            MessageBox.Show(messageBox_OperationCompleted, messageBox_OperationTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】操作完成
        }

        /// <summary>
        /// 重建MODS主目录内所有“MODFileList.ini”文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_DeleteFileList_Click(object sender, EventArgs e)
        {
            //遍历将子目录内的所有文件的路径信息，如果文件名为MODFileList.ini，则删除该文件
            ControlALLFile controlAllFile = new ControlALLFile(gameMODSFolder, true);
            List<string> filePathList = controlAllFile.FilePathList;//获取子目录内文件的路径到List<string>
            foreach (string filePath in filePathList)
            {
                if (Path.GetFileName(filePath).ToString() == "MODFileList.ini")
                {
                    ControlALLFile.DeleteFile(filePath);//删除文件
                }
            }

            //刷新窗体（刷新后将自动重建）
            RefreshFormDisplay(toolStripTextBox1.Text);

            //如果删除操作完成，则提示
            MessageBox.Show(messageBox_OperationCompleted, messageBox_OperationTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】操作完成
        }

        /// <summary>
        /// 删除“Log.txt”文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem_DeleteLog_Click(object sender, EventArgs e)
        {
            //删除文件
            ControlALLFile.DeleteFile(gameFolder + "\\SMM_DATABASE\\Log.txt");

            //如果删除操作完成，则提示
            MessageBox.Show(messageBox_OperationCompleted, messageBox_OperationTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);//【提示】操作完成
        }
        #endregion

        #region 【设置：选择不同的语言文件】
        /// <summary>
        /// 更改界面语言
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void languageToolStripMenuItem_Click(object sender, EventArgs e)
        {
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
            }
        }
        #endregion

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------打开游戏目录、游戏列表、MODS主目录-------------------------------------------------------------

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
        /// 打开游戏文件日志
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_log_Click(object sender, EventArgs e)
        {
            string gameLogTXTFilePath = gameFolder + "\\SMM_DATABASE\\Log.txt";
            if (File.Exists(gameLogTXTFilePath))
            {
                Process.Start(gameLogTXTFilePath);
            }
        }

        /// <summary>
        /// 打开选择的MOD目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_OpenMODFolder_Click(object sender, EventArgs e)
        {
            //如果listView1是活动控件，才可以操作
            if (listViewMODS.listView1.Focused)
            {
                //获取选择的MODS内MOD子目录
                string selectItemFolderPath = GetSelectItemPath(listViewMODS.listView1);//MODS内MOD子目录的路径
                if (Directory.Exists(selectItemFolderPath))
                {
                    Process.Start(selectItemFolderPath);
                }
            }
        }

        /// <summary>
        /// 打开游戏目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_OpenGameFolder_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(gameFolder))
            {
                Process.Start(gameFolder);
            }
        }

        /// <summary>
        /// 打开MODS主目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_OpenMODSFolder_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(gameMODSFolder))
            {
                Process.Start(gameMODSFolder);
            }
        }

        /// <summary>
        /// 关于
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton_About_Click(object sender, EventArgs e)
        {
            About about = new About(styleMainColor);
            about.Show();
        }

        //-------------------------------------------------------------------------------------------------------------------------------------------------------
        //--------------------------------------------------------刷新界面、退出保存、自动调整TextBox宽度、调整工具栏状态栏显示----------------------------------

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
            RefreshFormDisplay(toolStripTextBox1.Text);

            //调整窗体显示
            Main_Resize(sender, e);

            //关闭进度条状态
            timer_toolStripProgressBar.Enabled = true;
        }

        /// <summary>
        /// 退出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            #region 【退出时保存所有设置信息】
            //退出时，写入当前的所有设置到APPSetting.xml文档
            ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "closeShutdownInfo", closeShutdownInfo);//关闭提示框设置
            ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "modInstallOption", modInstallOption);//安装/卸载模式设置
            ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "deleteEmptyFolder", deleteEmptyFolder);//删除空文件夹设置
            ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleListView1", styleListView1);//ListView1显示设置
            ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleListView2", styleListView2);//ListView2显示设置
            ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleMDILayout", styleMDILayout);//MDI子窗口显示设置
            ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleMainColor", styleMainColor);//主窗口颜色样式
            ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleBackground", styleBackground);//主窗口背景图片
            ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "styleBackgroundAlign", styleBackgroundAlign);//主窗口背景图片平铺模式
            ControlXMLFile.WriteXMLNodeValue(Application.StartupPath + "\\APPSetting.xml", "APPSetting", "lastEditGame", toolStripTextBox1.Text);//当前游戏目录设置
            #endregion

            if (MessageBox.Show(messageBox_ExitApp, messageBox_ExitAppTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
            {
                //关闭
                e.Cancel = true;

                //刷新窗体
                RefreshFormDisplay(toolStripTextBox1.Text);
            }
            else
            {
                //强制退出程序（即使子窗口线程为隐藏）
                Application.ExitThread();
            }
        }

        #region 【定义一些用于绘制界面显示的内容】
        /// <summary>
        /// 【方法】滞后关闭进度条,为了快速完成时能看到控件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer_toolStripProgressBar_Tick(object sender, EventArgs e)
        {
            toolStripProgressBar_Sucess.Visible = false;//隐藏进度条
            timer_toolStripProgressBar.Enabled = false;//关闭计时器
        }

        /// <summary>
        /// 自动调整显示尺寸
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Main_Resize(object sender, EventArgs e)
        {
            //调整toolStripTextBox1显示尺寸
            toolStripTextBox1.Width = toolStrip2.Width - toolStripLabel_GameFolder.Width - toolStripButton_OpenGameFolder.Width - toolStripButton_OpenMODSFolder.Width - toolStripButton_OpenMODFolder.Width - 25;

            //依据获取设置，切换显示“窗口排列方式”（为了更新界面显示）
            if (listViewMODS.WindowState != FormWindowState.Maximized && listViewDONE.WindowState != FormWindowState.Maximized)
            {
                switch (styleMDILayout)
                {
                    case "水平平铺":
                        toolStripMenuItem_LayoutH_Click(sender, e);
                        break;
                    case "垂直平铺":
                        toolStripMenuItem_LayoutV_Click(sender, e);
                        break;
                    case "堆叠模式":
                        toolStripMenuItem_LayoutC_Click(sender, e);
                        break;
                }
            }
        }

        /// <summary>
        /// 重新绘制toolStrip1控件，去掉边线
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStrip1_Paint(object sender, PaintEventArgs e)
        {
            if ((sender as ToolStrip).RenderMode == ToolStripRenderMode.System)
            {
                Rectangle rect = new Rectangle(0, 0, this.toolStrip1.Width, this.toolStrip1.Height - 2);
                e.Graphics.SetClip(rect);
            }
        }

        //重新绘制toolStrip2控件，去掉边线
        private void toolStrip2_Paint(object sender, PaintEventArgs e)
        {
            if ((sender as ToolStrip).RenderMode == ToolStripRenderMode.System)
            {
                Rectangle rect = new Rectangle(0, 0, this.toolStrip2.Width, this.toolStrip2.Height - 2);
                e.Graphics.SetClip(rect);
            }
        }

        //重新绘制statusStrip1控件，去掉边线
        private void statusStrip1_Paint(object sender, PaintEventArgs e)
        {
            if ((sender as StatusStrip).RenderMode == ToolStripRenderMode.System)
            {
                Rectangle rect = new Rectangle(0, 0, this.statusStrip1.Width, this.statusStrip1.Height - 2);
                e.Graphics.SetClip(rect);
            }
        }
        #endregion
    }
}