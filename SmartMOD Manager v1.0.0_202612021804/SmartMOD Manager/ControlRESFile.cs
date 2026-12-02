using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;//
using System.IO;//
using System.Resources;//
using System.Drawing;//

namespace SmartMOD_Manager
{
    /// <summary>
    /// 资源文件读取类
    /// </summary>
    class ControlRESFile
    {
        /// <summary>
        /// 导出资源文件到系统
        /// </summary>
        /// <param name="resFilePath">资源路径：项目命名空间.资源文件所在文件夹名.资源文件名（资源文件一定是“嵌入的资源”, 并且资源文件名要带扩展名的）</param>
        /// <param name="exportFilePath">导出文件的路径</param>
        public static void ExportRESFile(string resFilePath, string exportFilePath)
        {
            try
            {
                //读取到stream流
                Assembly myAssembly = Assembly.GetEntryAssembly();//正在运行的应用程序的条目程序集
                using (Stream stm = myAssembly.GetManifestResourceStream(resFilePath))//例如：SmartMOD_Manager.Language.en.xml
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        stm.CopyTo(ms);
                        byte[] byRESfile = ms.ToArray();

                        //创建dll文件（覆盖模式）  
                        using (FileStream fs = new FileStream(exportFilePath, FileMode.Create))
                        {
                            fs.Write(byRESfile, 0, byRESfile.Length);
                        }
                    }
                }
            }
            catch
            { }
        }

        /// <summary>
        /// 读取资源文件内容到字符串
        /// </summary>
        /// <param name="resFilePath">资源路径：项目命名空间.资源文件所在文件夹名.资源文件名（资源文件一定是“嵌入的资源”, 并且资源文件名要带扩展名的）</param>
        /// <returns>文件内容的字符串</returns>
        public static string ReadRESString(string resFilePath)
        {
            try
            {
                //读取到stream流
                Assembly myAssembly = Assembly.GetEntryAssembly();//正在运行的应用程序的条目程序集
                using (Stream stm = myAssembly.GetManifestResourceStream(resFilePath))//例如：SmartMOD_Manager.Language.en.xml
                {
                    StreamReader sr = new StreamReader(stm);
                    //返回所有值
                    return sr.ReadToEnd();
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 获取resx格式资源文件中的字符串值
        /// </summary>
        /// <param name="resFilePath">资源路径：项目命名空间.资源文件所在文件夹名.资源文件名（resx格式资源文件读取不带扩展名）</param>
        /// <param name="stringName">字符串名</param>
        /// <returns>字符串值</returns>
        public static string GetRESStringValue(string resFilePath, string stringName)
        {
            try
            {
                //读取到ResourceManager
                Assembly myAssembly = Assembly.GetEntryAssembly();//正在运行的应用程序的条目程序集
                ResourceManager rm = new ResourceManager(resFilePath, myAssembly);//例如：SmartMOD_Manager.Properties.Resources
                //返回键值
                return rm.GetString(stringName);//资源文件中的字符串资源值
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 获取resx格式资源文件中的图片值
        /// </summary>
        /// <param name="resFilePath">资源路径：项目命名空间.资源文件所在文件夹名.资源文件名（resx格式资源文件读取不带扩展名）</param>
        /// <param name="imageName">图片名</param>
        /// <returns>图片值</returns>
        public static Image GetRESImageValue(string resFilePath, string imageName)
        {
            try
            {
                //读取到ResourceManager
                Assembly myAssembly = Assembly.GetEntryAssembly();//正在运行的应用程序的条目程序集
                ResourceManager rm = new ResourceManager(resFilePath, myAssembly);//例如：SmartMOD_Manager.Properties.Resources
                //返回键值
                return (Image)rm.GetObject(imageName);//资源文件中的图片资源值
            }
            catch
            {
                return null;
            }
        }
    }
}
