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
    /// 分解的类成员文件，用于加载窗口本地化内容
    /// </summary>
    partial class Main
    {
        #region 【定义默认的消息框文字内容】
        //定义默认弹出消息显示的默认内容
        string messageBox_ShutdownTitle = "注销当前Windows提示";
        string messageBox_Shutdown = "1、在使用该软件管理MOD的时候，你需要确保已经关闭了相关的游戏进程，并且没有游戏或MOD资源文件被打开、后台占用，以免造成文件错误。\n2、注销后重新登录windows系统后操作可能是个好办法。\n\n注意：如果选择“是”，意味着将注销当前Windows系统。";
        string messageBox_AddGameTitle = "添加新游戏";
        string messageBox_NoAddGame = "你已经添加过该游戏了，不需要重复添加！";
        string messageBox_SetupMODTitle = "安装MOD";
        string messageBox_NoSelectMOD = "未选择任何需要安装的MOD！";
        string messageBox_SetupMODError = "未找到MOD文件树，安装失败！";
        string messageBox_UninsMODTitle = "卸载MOD";
        string messageBox_NoSelectLastDONE = "严格模式下，你必须卸载此MOD之后安装的所有MOD，以防止后来安装的MOD因依赖本MOD文件缺失而出错，是否继续操作？\n\n注意：如果选择“取消”，意味着什么都不做。";
        string messageBox_HaveRelationDONE = "关联模式下，因为你后来安装的一些MOD覆盖了本MOD的部分文件，所以在卸载前，需要先将这些MOD卸载，是否继续操作？\n\n注意：如果选择“取消”，意味着什么都不做。";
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
        string messageBox_InstallOptionTitle = "安装/卸载模式切换";
        string messageBox_RelationInstallOptionSucess = "更改为关联模式成功，关联模式卸载时仅需卸载受当前MOD影响的MOD。";
        string messageBox_RelationInstallOptionError = "更改为关联模式失败，模式切换必须先卸载所有游戏安装的MOD后才可以进行，请卸载后重试！";
        string messageBox_SevereInstallOptionSucess = "更改为严格模式成功，严格模式卸载时需卸载此MOD之后安装的所有MOD。";
        string messageBox_SevereInstallOptionError = "更改为严格模式失败，模式切换必须先卸载所有游戏安装的MOD后才可以进行，请卸载后重试！";
        string messageBox_OperationTitle = "提示信息";
        string messageBox_OperationCompleted = "当前操作完成！";
        string messageBox_ExitAppTitle = "退出程序";
        string messageBox_ExitApp = "退出前，请确保所有的操作已完成，确定要退出应用程序吗？";
        #endregion

        /// <summary>
        /// 通过加载本地化xml文件，修改窗口元素的本地化内容显示
        /// </summary>
        /// <param name="xmlFilePath">本地化配置文件路径</param>
        private void GetMainFormLanguage(string xmlFilePath)
        {
            //如果本地化AppLanguage.xml文件存在，则读取本地化文件内容到软件界面
            if (File.Exists(xmlFilePath))
            {
                #region 【读取本地化内容，修改主窗体文字】
                //主工具栏
                this.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "Main");//窗口标题
                toolStripDropDownButton_GameList.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripDropDownButton_GameList");//切换游戏
                toolStripMenuItem_EditGame.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_EditGame");//编辑游戏列表
                toolStripButton_AddGame.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_AddGame");//添加游戏
                toolStripButton_ImportMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_ImportMOD");//导入MOD
                toolStripButton_ExportMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_ExportMOD");//导出MOD
                toolStripButton_InstallMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_InstallMOD");//安装MOD
                toolStripButton_UninstallMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_UninstallMOD");//卸载MOD
                toolStripButton_UnistallAll.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_UnistallAll");//卸载全部MOD
                toolStripButton_MODInfo.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_MODInfo");//查看MOD信息
                toolStripButton_DeleteMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_DeleteMOD");//删除MOD
                toolStripButton_RefreshListView.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_RefreshListView");//刷新界面
                toolStripButton_log.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_log");//查看日志
                toolStripDropDownButton_Option.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripDropDownButton_Option");//设置
                toolStripButton_About.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_About");//关于
                //主工具栏设置菜单
                toolStripMenuItem_ShutdownInfo.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ShutdownInfo");//关闭注销Windows提示
                toolStripMenuItem_DelEmptyFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_DelEmptyFolder");//卸载后自动删除空文件夹

                toolStripMenuItem_InstallOption.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_InstallOption");//安装/卸载模式
                toolStripMenuItem_Relation.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_Relation");//设置为“关联模式”
                toolStripMenuItem_Severe.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_Severe");//设置为“严格模式”

                toolStripMenuItem_LayoutMdi.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_LayoutMdi");//窗口排列方式
                toolStripMenuItem_LayoutH.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_LayoutH");//显示为“水平平铺”
                toolStripMenuItem_LayoutV.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_LayoutV");//显示为“垂直平铺”
                toolStripMenuItem_LayoutC.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_LayoutC");//显示为“堆叠模式”

                toolStripMenuItem_ViewMode.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ViewMode");//列表显示方式
                toolStripMenuItem_MODSIcon.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_MODSIcon");//未安装MOD列表显示为“图标”
                toolStripMenuItem_MODSList.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_MODSList");//未安装MOD列表显示为“列表”
                toolStripMenuItem_DONEIcon.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_DONEIcon");//已安装MOD列表显示为“图标”
                toolStripMenuItem_DONEList.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_DONEList");//已安装MOD列表显示为“列表”

                toolStripMenuItem_MainColor.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_MainColor");//主窗口背景颜色
                toolStripMenuItem_ColorLight.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ColorLight");//显示为“浅色模式”
                toolStripMenuItem_ColorDark.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ColorDark");//显示为“深色模式”

                toolStripMenuItem_Background.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_Background");//主窗口背景图片
                toolStripMenuItem_Setbg.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_Setbg");//选择本地图片
                toolStripMenuItem_Alignbg.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_Alignbg");//切换图片对齐模式
                toolStripMenuItem_Clearbg.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_Clearbg");//清除背景图片

                toolStripMenuItem_DeleteGameList.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_DeleteGameList");//清除游戏列表文件“GAMEList.ini”
                toolStripMenuItem_DeleteFileList.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_DeleteFileList");//重建MOD文件树“MODFileList.ini”
                toolStripMenuItem_DeleteLog.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_DeleteLog");//清除游戏日志文件“Log.txt”

                //辅助工具栏
                toolStripLabel_GameFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripLabel_GameFolder");//游戏目录：
                toolStripButton_OpenGameFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_OpenGameFolder");//当前游戏目录
                toolStripButton_OpenMODSFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_OpenMODSFolder");//MODS库目录
                toolStripButton_OpenMODFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_OpenMODFolder");//选择的MOD目录

                //右键菜单
                contextStripMenuItem_SetupMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_InstallMOD");//安装MOD
                contextStripMenuItem_UninsMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_UninstallMOD");//卸载MOD
                contextStripMenuItem_UnistallAll.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_UnistallAll");//卸载全部MOD
                contextStripMenuItem_AddGame.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_AddGame");//添加游戏
                contextStripMenuItem_GameList.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_EditGame");//编辑游戏列表
                contextStripMenuItem_OpenGameFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_OpenGameFolder");//当前游戏目录
                contextStripMenuItem_ImportMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_ImportMOD");//导入MOD
                contextStripMenuItem_ExportMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_ExportMOD");//导出MOD
                contextStripMenuItem_MODInfo.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_MODInfo");//查看MOD信息
                contextStripMenuItem_DeleteMOD.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_DeleteMOD");//删除MOD
                contextStripMenuItem_OpenMODSFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_OpenMODSFolder");//MODS库目录
                contextStripMenuItem_OpenMODFolder.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_OpenMODFolder");//选择的MOD目录
                contextStripMenuItem_RefreshListView.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_RefreshListView");//刷新界面

                contextMenuItem_LayoutMdi.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_LayoutMdi");//窗口排列方式
                contextMenuItem_LayoutH.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_LayoutH");//显示为“水平平铺”
                contextMenuItem_LayoutV.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_LayoutV");//显示为“垂直平铺”
                contextMenuItem_LayoutC.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_LayoutC");//显示为“堆叠模式”

                contextStripMenuItem__ViewMode.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_ViewMode");//列表显示方式
                contextStripMenuItem_ModsIcon.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_MODSIcon");//未安装MOD列表显示为“图标”
                contextStripMenuItem_ModsList.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_MODSList");//未安装MOD列表显示为“列表”
                contextStripMenuItem_DoneIcon.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_DONEIcon");//已安装MOD列表显示为“图标”
                contextStripMenuItem_DoneList.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripMenuItem_DONEList");//已安装MOD列表显示为“列表”

                contextStripMenuItem_log.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_log");//查看日志
                contextStripMenuItem_About.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "toolStripButton_About");//关于
                #endregion

                #region 【读取本地化内容，修改子窗口标题】
                listViewDONE.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "listViewDONE");//DONE子窗口
                listViewMODS.Text = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "listViewMODS");//DONE子窗口
                #endregion

                #region 【读取本地化内容，修改消息框文字】
                //MessageBox显示的内容
                messageBox_ShutdownTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ShutdownTitle");
                messageBox_Shutdown = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_Shutdown").Replace("\\n", "\n");
                messageBox_AddGameTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_AddGameTitle");
                messageBox_NoAddGame = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_NoAddGame").Replace("\\n", "\n");
                messageBox_SetupMODTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_SetupMODTitle");
                messageBox_NoSelectMOD = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_NoSelectMOD").Replace("\\n", "\n");
                messageBox_SetupMODError = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_SetupMODError").Replace("\\n", "\n");
                messageBox_UninsMODTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_UninsMODTitle");
                messageBox_NoSelectLastDONE = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_NoSelectLastDONE").Replace("\\n", "\n");
                messageBox_NoSelectDONE = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_NoSelectDONE").Replace("\\n", "\n");
                messageBox_HaveRelationDONE = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_HaveRelationDONE").Replace("\\n", "\n");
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
                messageBox_InstallOptionTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_InstallOptionTitle");
                messageBox_RelationInstallOptionSucess = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_RelationInstallOptionSucess");
                messageBox_RelationInstallOptionError = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_RelationInstallOptionError");
                messageBox_SevereInstallOptionSucess = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_SevereInstallOptionSucess");
                messageBox_SevereInstallOptionError = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_SevereInstallOptionError");
                messageBox_OperationTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_OperationTitle");
                messageBox_OperationCompleted = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_OperationCompleted");
                messageBox_ExitAppTitle = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ExitAppTitle");
                messageBox_ExitApp = ControlXMLFile.ReadXMLNodeValue(xmlFilePath, "AppLanguage", "messageBox_ExitApp").Replace("\\n", "\n");
                #endregion
            }
            else
            {
                //如果本地化AppLanguage.xml文件不存在，从资源文件创建文件到根目录
                ControlRESFile.ExportRESFile("SmartMOD_Manager.AppLanguage.xml", Application.StartupPath + "\\AppLanguage.xml");

                //重新获取本地化内容
                GetMainFormLanguage(Application.StartupPath + "\\AppLanguage.xml");
            }

            //如果目录不存在，则释放所有本地化文件到Language文件夹
            if (!Directory.Exists(Application.StartupPath + "\\Language"))
            {
                #region 【释放本地化xml资源文件】
                ControlALLFile.CreateFolderOrGetSubfolderList(Application.StartupPath + "\\Language", true);
                ControlRESFile.ExportRESFile("SmartMOD_Manager.Language.de.xml", Application.StartupPath + "\\Language\\" + "de.xml");
                ControlRESFile.ExportRESFile("SmartMOD_Manager.Language.en.xml", Application.StartupPath + "\\Language\\" + "en.xml");
                ControlRESFile.ExportRESFile("SmartMOD_Manager.Language.es.xml", Application.StartupPath + "\\Language\\" + "es.xml");
                ControlRESFile.ExportRESFile("SmartMOD_Manager.Language.fr.xml", Application.StartupPath + "\\Language\\" + "fr.xml");
                ControlRESFile.ExportRESFile("SmartMOD_Manager.Language.it.xml", Application.StartupPath + "\\Language\\" + "it.xml");
                ControlRESFile.ExportRESFile("SmartMOD_Manager.Language.ja.xml", Application.StartupPath + "\\Language\\" + "ja.xml");
                ControlRESFile.ExportRESFile("SmartMOD_Manager.Language.ko.xml", Application.StartupPath + "\\Language\\" + "ko.xml");
                ControlRESFile.ExportRESFile("SmartMOD_Manager.Language.pt.xml", Application.StartupPath + "\\Language\\" + "pt.xml");
                ControlRESFile.ExportRESFile("SmartMOD_Manager.Language.ru.xml", Application.StartupPath + "\\Language\\" + "ru.xml");
                ControlRESFile.ExportRESFile("SmartMOD_Manager.Language.zh-cn.xml", Application.StartupPath + "\\Language\\" + "zh-cn.xml");
                ControlRESFile.ExportRESFile("SmartMOD_Manager.Language.zh-hant.xml", Application.StartupPath + "\\Language\\" + "zh-hant.xml");
                #endregion
            }
        }
    }
}
