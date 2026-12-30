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
    /// 分解的类成员文件，用于侦听游戏目录文件夹的更改
    /// </summary>
    partial class Main
    {
        /// <summary>
        /// 构建侦听文件夹对象
        /// </summary>
        FileSystemWatcher fileSystemWatcher = new FileSystemWatcher();

        /// <summary>
        /// 侦听文件夹的变动
        /// </summary>
        /// <param name="gameFolderPath">文件夹路径</param>
        private void GameFolderWatcher(string gameFolderPath)
        {
            fileSystemWatcher.Path = gameFolderPath;//监视路径
            fileSystemWatcher.IncludeSubdirectories = true;//包含子文件夹检测
            fileSystemWatcher.NotifyFilter = NotifyFilters.Attributes | NotifyFilters.CreationTime | NotifyFilters.DirectoryName | NotifyFilters.FileName | NotifyFilters.LastAccess | NotifyFilters.LastWrite | NotifyFilters.Security | NotifyFilters.Size;//设置文件的哪些属性的变动会触发Changed事件
            fileSystemWatcher.Changed += new FileSystemEventHandler(FileEvent_Change);//改变事件
            fileSystemWatcher.Created += new FileSystemEventHandler(FileEvent_Change);//创建事件
            fileSystemWatcher.Deleted += new FileSystemEventHandler(FileEvent_Change);//删除事件
            fileSystemWatcher.Renamed += new RenamedEventHandler(FileEvent_Rename);//重命名事件
            fileSystemWatcher.EnableRaisingEvents = true;//开启检测
        }

        #region 【方法：定义文件变化和重命名需要绑定的事件】
        /// <summary>
        /// 变化事件,将结果写入文档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FileEvent_Change(object sender, FileSystemEventArgs e)
        {
            //如果不是SMM_DATABASE内的文件夹，则写入结果
            if (!e.FullPath.Contains("SMM_DATABASE"))
            {
                //读取侦听文件夹内容的变动的"Log.txt"到字符串，如果新添加的字符串没有被添加过，则添加记录
                string gameLogTXTFilePath = gameFolder + "\\SMM_DATABASE\\Log.txt";//文件路径
                string logTXTString = ControlTXTFile.ReadAllText(gameLogTXTFilePath);//读取内容到字符串
                string logTXTValue = "[" + DateTime.Now.ToString() + "] [Event:" + e.ChangeType.ToString() + "] Path:" + e.FullPath;//添加记录的内容
                if (logTXTString != null && logTXTString.Trim() != "")
                {
                    //如果不存在这条日志记录，则添加
                    if (!logTXTString.ToLower().Contains(logTXTValue.ToLower()))
                    {
                        ControlTXTFile.AppendLine(gameLogTXTFilePath, logTXTValue);//添加记录
                    }
                }
                else
                {
                    //如果文件没有被创建，则创建并添加记录
                    ControlTXTFile.AppendLine(gameLogTXTFilePath, "---------- [" + gameFolder + "] File Operation Log ----------");//添加抬头
                    ControlTXTFile.AppendLine(gameLogTXTFilePath, logTXTValue);//添加记录
                }
            }
        }

        /// <summary>
        /// 重命名事件,将结果写入文档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FileEvent_Rename(object sender, RenamedEventArgs e)
        {
            //如果不是SMM_DATABASE内的文件夹，则写入结果
            if (!e.FullPath.Contains("SMM_DATABASE"))
            {
                //读取侦听文件夹内容的变动的"Log.txt"到字符串，如果新添加的字符串没有被添加过，则添加记录
                string gameLogTXTFilePath = gameFolder + "\\SMM_DATABASE\\Log.txt";//文件路径
                string logTXTString = ControlTXTFile.ReadAllText(gameLogTXTFilePath);//读取内容到字符串
                string logTXTValue = "[" + DateTime.Now.ToString() + "] [Event:" + e.ChangeType.ToString() + "] Old Path:" + e.OldFullPath + ", New Path:" + e.FullPath;//添加记录的内容
                if (logTXTString != null && logTXTString.Trim() != "")
                {
                    //如果不存在这条日志记录，则添加
                    if (!logTXTString.ToLower().Contains(logTXTValue.ToLower()))
                    {
                        ControlTXTFile.AppendLine(gameLogTXTFilePath, logTXTValue);//添加记录
                    }
                }
                else
                {
                    //如果文件没有被创建，则创建并添加记录
                    ControlTXTFile.AppendLine(gameLogTXTFilePath, "---------- [" + gameFolder + "] File Operation Log ----------");//添加抬头
                    ControlTXTFile.AppendLine(gameLogTXTFilePath, logTXTValue);//添加记录
                }
            }
        }
        #endregion
    }
}
