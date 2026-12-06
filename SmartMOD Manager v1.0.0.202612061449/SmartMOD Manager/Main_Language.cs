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
        //定义默认弹出消息显示的默认内容
        string messageBox_ShutdownTitle = "使用提示";
        string messageBox_Shutdown = "1、在使用该软件管理MOD的时候，你需要确保已经关闭了相关的游戏进程，并且没有游戏或MOD资源文件被打开、后台占用，以免造成文件错误。\n2、注销后重新登录windows系统后操作可能是个好办法。\n\n注意：如果选择“是”，意味着将注销Windows系统。";
        string messageBox_AddGameTitle = "添加游戏";
        string messageBox_AddGame = "监测到游戏列表不存在，你还没有添加过任何一款游戏到MOD管理器中，是否现在就手动添加？\n\n注意：如果选择“否”，意味着应用程序所在目录即为游戏目录。";
        string messageBox_NoAddGame = "你已经添加过该游戏了，不需要重复添加！";
        string messageBox_SetupMODTitle = "安装MOD";
        string messageBox_NoSelectMOD = "未选择任何需要安装的MOD！";
        string messageBox_SetupMODError = "未找到MOD文件树，安装失败！";
        string messageBox_UninsMODTitle = "卸载MOD";
        string messageBox_NoSelectLastDONE = "你选择的MOD是后来安装MOD的依赖项，为了防止后来安装的MOD运行时出错，有必要将其一起删除，请问是否将后面安装的MOD一起删除？\n\n注意：如果选择“否”，意味着什么都不做。";
        string messageBox_DeleteEmptyFolder = "MOD已卸载完成，是否清理游戏目录内残存的空文件夹？\n\n注意：如果选择“否”，意味着什么都不做。";
        string messageBox_UninsNoneDONE = "没有卸载任何MOD，你必须连同后来安装的MOD一起卸载！";
        string messageBox_NoSelectDONE = "未选择任何需要卸载的MOD！";
        string messageBox_UninsMODError = "未找到MOD文件树，卸载失败！";
        string messageBox_ImportMODTitle = "导入MOD";
        string messageBox_ImportMODSucess = "已成功导入到MODS库文件夹！";
        string messageBox_ImportLikeMOD = "已安装了同名的MOD文件，请检查文件！\n\n注意：zip压缩包名应与压缩包内基目录名一致，且不能与已安装的MOD同名";
        string messageBox_ImportMODError = "导入MOD失败！";
        string messageBox_ExportMODTitle = "导出MOD";
        string messageBox_ExportMODSucess = "已成功导出MOD文件到指定位置！";
        string messageBox_NoSeleceExportMOD = "未选择任何需要导出的MOD！";
        string messageBox_ExportMODError = "导出MOD失败！";
        string messageBox_DeleteMODTitle = "删除MOD";
        string messageBox_DeleteMODSucess = "已成功从MOD库中删除选择的MOD文件！";
        string messageBox_NoSeleceDeleteMOD = "未选择任何需要删除的MOD！";
        string messageBox_DeleteMODError = "删除MOD失败！";
        string messageBox_ExitAppTitle = "退出程序";
        string messageBox_ExitApp = "确定要退出应用程序吗？";

        /// <summary>
        /// 设置窗口显示为本地化内容
        /// </summary>
        /// <param name="xmlFilePath">本地化配置文件路径</param>
        public void GetMainFormLanguage(string xmlFilePath)
        {
            //如果本地化文件存在，则读取
            if (File.Exists(xmlFilePath))
            {
                //工具栏1
                this.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "Main");//窗口标题
                toolStripDropDownButton_GameList.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripDropDownButton_GameList");//切换游戏 (&T)
                toolStripMenuItem_EditGame.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_EditGame");//编辑游戏列表 (&G)
                toolStripButton_AddGame.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_AddGame");//添加游戏 (&A)
                toolStripButton_ImportMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_ImportMOD");//导入MOD (&I)
                toolStripButton_ExportMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_ExportMOD");//导出MOD (&E)
                toolStripButton_InstallMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_InstallMOD");//安装MOD (&S)
                toolStripButton_UninstallMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_UninstallMOD");//安装MOD (&S)
                toolStripButton_DeleteMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_DeleteMOD");//删除MOD (&D)
                toolStripButton_RefreshListView.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_RefreshListView");//刷新界面 (&R)
                toolStripDropDownButton_Option.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripDropDownButton_Option");//显示模式 (&V)
                toolStripButton_About.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_About");//关于 (&I)

                toolStripMenuItem_ShowIconMODS.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ShowIconMODS");//MOD库显示为图标
                toolStripMenuItem_ShowListMODS.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ShowListMODS");//MOD库显示为列表
                toolStripMenuItem_ShowIconDONE.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ShowIconDONE");//已安装库显示为图标
                toolStripMenuItem_ShowListDONE.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ShowListDONE");//已安装库显示为列表

                //工具栏2
                toolStripLabel_GameFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripLabel_GameFolder");//游戏目录：
                toolStripButton_OpenGameFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_OpenGameFolder");//打开游戏目录 (&O)
                toolStripButton_OpenMODSFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_OpenMODSFolder");//打开MOD目录 (&M)

                //右键菜单
                toolStripMenuItem_SetupMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_InstallMOD");//安装MOD (&S)
                toolStripMenuItem_UninsMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_UninstallMOD");//安装MOD (&S)
                toolStripMenuItem_AddGame.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_AddGame");//添加游戏 (&A)
                toolStripMenuItem_GameList.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_EditGame");//编辑游戏列表 (&G)
                toolStripMenuItem_OpenGameFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_OpenGameFolder");//打开游戏目录 (&O)
                toolStripMenuItem_ImportMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_ImportMOD");//导入MOD (&I)
                toolStripMenuItem_ExportMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_ExportMOD");//导出MOD (&E)
                toolStripMenuItem_DeleteMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_DeleteMOD");//删除MOD (&D)
                toolStripMenuItem_OpenMODSFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_OpenMODSFolder");//打开MOD目录 (&M)
                toolStripMenuItem_RefreshListView.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_RefreshListView");//刷新界面 (&R)
                toolStripMenuItem_Option.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripDropDownButton_Option");//显示模式 (&V)
                toolStripMenuItem_About.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_About");//关于 (&I)

                toolStripMenuItem3_ShowIconMODS.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ShowIconMODS");//MOD库显示为图标
                toolStripMenuItem3_ShowListMODS.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ShowListMODS");//MOD库显示为列表
                toolStripMenuItem3_ShowIconDONE.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ShowIconDONE");//已安装库显示为图标
                toolStripMenuItem3_ShowListDONE.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ShowListDONE");//已安装库显示为列表

                //MessageBox显示的内容
                messageBox_ShutdownTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ShutdownTitle");
                messageBox_Shutdown = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_Shutdown").Replace("\\n", "\n");
                messageBox_AddGameTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_AddGameTitle");
                messageBox_AddGame = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_AddGame").Replace("\\n", "\n");
                messageBox_NoAddGame = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_NoAddGame").Replace("\\n", "\n");
                messageBox_SetupMODTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_SetupMODTitle");
                messageBox_NoSelectMOD = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_NoSelectMOD").Replace("\\n", "\n");
                messageBox_SetupMODError = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_SetupMODError").Replace("\\n", "\n");
                messageBox_UninsMODTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_UninsMODTitle");
                messageBox_NoSelectLastDONE = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_NoSelectLastDONE").Replace("\\n", "\n");
                messageBox_DeleteEmptyFolder = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_DeleteEmptyFolder").Replace("\\n", "\n");
                messageBox_UninsNoneDONE = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_UninsNoneDONE").Replace("\\n", "\n");
                messageBox_NoSelectDONE = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_NoSelectDONE").Replace("\\n", "\n");
                messageBox_UninsMODError = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_UninsMODError").Replace("\\n", "\n");
                messageBox_ImportMODTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ImportMODTitle");
                messageBox_ImportMODSucess = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ImportMODSucess").Replace("\\n", "\n");
                messageBox_ImportLikeMOD = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ImportLikeMOD").Replace("\\n", "\n");
                messageBox_ImportMODError = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ImportMODError").Replace("\\n", "\n");
                messageBox_ExportMODTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ExportMODTitle");
                messageBox_ExportMODSucess = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ExportMODSucess").Replace("\\n", "\n");
                messageBox_NoSeleceExportMOD = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_NoSeleceExportMOD").Replace("\\n", "\n");
                messageBox_ExportMODError = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ExportMODError").Replace("\\n", "\n");
                messageBox_DeleteMODTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_DeleteMODTitle");
                messageBox_DeleteMODSucess = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_DeleteMODSucess").Replace("\\n", "\n");
                messageBox_NoSeleceDeleteMOD = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_NoSeleceDeleteMOD").Replace("\\n", "\n");
                messageBox_DeleteMODError = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_DeleteMODError").Replace("\\n", "\n");
                messageBox_ExitAppTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ExitAppTitle");
                messageBox_ExitApp = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ExitApp").Replace("\\n", "\n");
            }
            else
            {
                //从资源文件创建文件到根目录
                ControlRESFile.ExportRESFile("SmartMOD_Manager.AppLanguage.xml", Application.StartupPath + "\\AppLanguage.xml");

                //获取本地化内容
                GetMainFormLanguage(Application.StartupPath + "\\AppLanguage.xml");
            }
        }
    }
}
