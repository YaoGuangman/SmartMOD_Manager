using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;//
using System.Collections;//

namespace SmartMOD_Manager
{
    /// <summary>
    /// 普通文件操作类
    /// </summary>
    public class ControlALLFile
    {
        //字段声明
        private List<string> filePathList = new List<string>();
        private List<string> fileNameList = new List<string>();

        /// <summary>
        /// 文件路径
        /// </summary>
        public List<string> FilePathList
        {
            get { return filePathList; }
        }

        /// <summary>
        /// 文件名称
        /// </summary>
        public List<string> FileNameList
        {
            get { return fileNameList; }
        }

        /// <summary>
        /// 构造函数，通过遍历文件夹获取文件名称，路径到的List列表
        /// </summary>
        /// <param name="sourceFolder">文件夹路径</param>
        /// <param name="nextFolder">是否继续查找更深路径</param>
        public ControlALLFile(string sourceFolder, bool nextFolder)
        {
            DirectoryInfo sourceDirectoryInfo = new DirectoryInfo(sourceFolder);
            GetFolderFileList(sourceDirectoryInfo, nextFolder);
        }

        /// <summary>
        /// 【方法】获取目录内所有的文件
        /// </summary>
        /// <param name="sourceFolderInfo">文件目录信息实例</param>
        /// <param name="nextFold">查找更深目录</param>
        public void GetFolderFileList(DirectoryInfo sourceFolderInfo, bool nextFolder = true)
        {
            try
            {
                //遍历获取当前目录内所有文件，添加文件信息到List<string>列表
                foreach (FileInfo fileInfo in sourceFolderInfo.GetFiles())
                {
                    filePathList.Add(fileInfo.FullName);
                    fileNameList.Add(fileInfo.Name);
                }

                //如果需要向更深的目录获取文件，则递归获取子目录内所有文件
                if (nextFolder)
                {
                    //递归向更深的子目录
                    foreach (DirectoryInfo sourceSubfolderInfo in sourceFolderInfo.GetDirectories())
                    {
                        GetFolderFileList(sourceSubfolderInfo, nextFolder);
                    }
                }
            }
            catch
            { }
        }

        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        //---------------------------------------------------------------------------定义了一些静态方法用来操作文件-------------------------------------------------------
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// 创建目录或获取子目录，如果存在目录则返回子目录路径，如果不存在目录则创建
        /// </summary>
        /// <param name="folderPath">目录路径</param>
        /// <returns>一个存放子目录路径的数组</returns>
        public static string[] CreateFolderOrGetSubfolderList(string folderPath)
        {
            if (Directory.Exists(folderPath))
            {
                string[] subfolderPathList = Directory.GetDirectories(folderPath);
                return subfolderPathList;
            }
            else
            {
                Directory.CreateDirectory(folderPath);
                return null;
            }
        }

        /// <summary>
        /// 复制单个文件，自动创建目标所在的文件夹
        /// </summary>
        /// <param name="sourceFile">源文件路径</param>
        /// <param name="destFile">目标文件路径</param>
        /// <param name="overwrite">是否覆盖</param>
        /// <returns>如果成功返回true，否则为false</returns>
        public static bool CopyFile(string sourceFile, string destFile, bool overwrite = true)
        {
            try
            {
                if (File.Exists(sourceFile))
                {
                    // 获取目标文件所在目录，不存在就创建
                    string destFolder = Path.GetDirectoryName(destFile);//仅为路径中的目录信息，不包含文件名或最后一个目录字符之后的字符
                    Directory.CreateDirectory(destFolder);

                    //拷贝文件
                    File.Copy(sourceFile, destFile, overwrite);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 移动某个文件夹到新路径，移动后原始目录将删除
        /// </summary>
        /// <param name="sourceFolder">源文件夹路径</param>
        /// <param name="destFolder">目标文件夹路径</param>
        /// <returns>如果成功返回true，否则为false（移动到已存在的目录则报错返回false）</returns>
        public static bool MoveFolder(string sourceFolder, string destFolder)
        {
            try
            {
                if (Directory.Exists(sourceFolder))
                {
                    Directory.Move(sourceFolder, destFolder);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 删除指定文件夹
        /// </summary>
        /// <param name="folderPath">文件夹路径</param>
        /// <param name="overwrite">是否覆盖</param>
        /// <returns>如果成功返回true，否则为false</returns>
        public static bool DeleteFolder(string folderPath, bool overwrite = true)
        {
            try
            {
                if (Directory.Exists(folderPath))
                {
                    Directory.Delete(folderPath, overwrite);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 删除指定文件
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>是否成功</returns>
        public static bool DeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        //---------------------------------------------------------------------------定义了一些静态方法用来操作文件-------------------------------------------------------
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// 删除指定目录下的所有空文件夹
        /// </summary>
        /// <param name="folderPath">目录路径</param>
        public static void DeleteAllEmptyFolder(string folderPath)
        {
            try
            {
                // 获取所有子目录（递归）
                var subfolderPathList = Directory.GetDirectories(folderPath, "*", SearchOption.AllDirectories);

                // 按路径长度降序排列（深度优先：从最深层开始）
                var sortedSubfolderPathList = subfolderPathList.OrderByDescending(d => d.Length).ToList();

                // 遍历删除空目录
                foreach (var subfolderPath in sortedSubfolderPathList)
                {
                    if (IsEmptyFolder(subfolderPath))
                    {
                        Directory.Delete(subfolderPath);
                    }
                }
            }
            catch
            { }
        }

        /// <summary>
        /// 【方法】判断一个文件夹是否为空文件夹
        /// </summary>
        /// <param name="folderPath">文件夹路径</param>
        /// <returns>如果是空文件夹返回true，否则为false</returns>
        public static bool IsEmptyFolder(string folderPath)
        {
            // 如果目录不存在，返回 true
            if (!Directory.Exists(folderPath))
            {
                return true;
            }

            // 检查是否包含任何文件或子目录
            return !Directory.EnumerateFileSystemEntries(folderPath).Any();
        }

        /// <summary>
        /// 获取一个目录内所有文件数量
        /// </summary>
        /// <param name="folderPath">文件夹路径</param>
        /// <returns>文件数量</returns>
        public static int GetFolderFileCount(string folderPath)
        {
            try
            {
                // 如果目录不存在，返回 true
                if (Directory.Exists(folderPath))
                {
                    return Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories).Length;
                }
                else
                {
                    return 0;
                }
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// 判断一个路径是文件还是文件夹【未使用】
        /// </summary>
        /// <param name="path">文件或文件夹的路径</param>
        /// <returns>如果是文件夹则返回true,否则为false</returns>
        public static bool IsFolder(string path)
        {
            try
            {
                FileInfo fileInfo = new FileInfo(path);
                if ((fileInfo.Attributes & FileAttributes.Directory) != 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 获取目录占用空间大小
        /// </summary>
        /// <param name="folderPath">文件夹路径</param>
        /// <returns>占用空间大小值</returns>
        public static double GetFolderSize(string folderPath)
        {
            double result = 0d;
            try
            {
                if (Directory.Exists(folderPath))
                {
                    dynamic fso = Activator.CreateInstance(Type.GetTypeFromProgID("Scripting.FileSystemObject"));
                    dynamic folder = fso.GetFolder(folderPath);
                    result = (double)folder.size; // 字节
                    result = result / 1024 ; // 转换为KB
                }
            }
            catch
            {
                result = 0d;
            }
            return result;
        }
    }
}