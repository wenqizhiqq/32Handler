using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerData.FileOperation
{
    public static class Common
    {
        /// <summary>
        /// 序列化储存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="path"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool NJsonSerializer<T>(string path, T data)
        {
            try
            {
                if (string.IsNullOrEmpty(path))
                {
                    Log.WriteLine("NCommon::NJsonSerializer() Json序列化的路径不正确，path:{0}", Log.Error, path);
                    return false;
                }
                string directory = Path.GetDirectoryName(path);

                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string jsonstr = JsonConvert.SerializeObject(data);
                File.WriteAllText(path, jsonstr);
                return true;
            }
            catch (Exception ex)
            {
                Log.WriteLine("NCommon::NJsonSerializer() Json序列化发生异常，Exception:{0}", Log.Error, ex.Message);
                return false;
            }
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="path"></param>
        /// <returns></returns>
        public static T NJsonUnserializer<T>(string path)
        {
            string jsonstr = "";
            try
            {
                if (File.Exists(path))
                {
                    jsonstr = File.ReadAllText(path);
                    return JsonConvert.DeserializeObject<T>(jsonstr);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLine("NCommon::NJsonUnserializer() Json反序列化发生异常，Exception:{0}", Log.Error, ex.Message);
            }
            return default(T);
        }

        /// <summary>
        /// 获取指定文件夹下所有文件的名字（不包含路径）
        /// </summary>
        /// <param name="folderPath">文件夹路径</param>
        /// <returns>文件名列表</returns>
        public static List<string> GetAllFileNamesByPath(string folderPath)
        {
            List<string> fileNames = new List<string>();

            try
            {
                if (!Directory.Exists(folderPath))
                {
                    return null;
                }

                string[] allFiles = Directory.GetFiles(folderPath);

                foreach (string filePath in allFiles)
                {
                    string fileName = Path.GetFileName(filePath);
                    fileNames.Add(fileName.Split('.')[0]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("获取文件列表失败: " + ex.Message);
                return null;
            }
            return fileNames;
        }
        /// <summary>
        /// 根据路径删除文件，不能删除文件夹
        /// </summary>
        /// <param name="filePath"></param>
        public static bool DeleteFileByPath(string filePath)
        {
            try
            {
                if (File.Exists(filePath))  // 检查文件是否存在
                {
                    File.Delete(filePath);  // 删除文件
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"删除文件时发生错误: {ex.Message}");
                return false;
            }

        }

        /// <summary>
        /// 创建一个空文件
        /// </summary>
        /// <param name="filePath">文件完整路径（包含文件名和扩展名）</param>
        /// <returns>是否创建成功</returns>
        public static bool CreateEmptyFile(string filePath)
        {
            try
            {
                // 检查目录是否存在，不存在则创建
                string directoryPath = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                // 创建空文件（如果文件已存在，会被覆盖为空白文件）
                using (File.Create(filePath))
                {
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"创建空文件失败：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 根据原文件路径和新文件路径拷贝文件
        /// </summary>
        /// <param name="sourceFilePath">原文件完整路径（包含文件名和扩展名）</param>
        /// <param name="destinationFilePath">新文件完整路径（包含文件名和扩展名）</param>
        /// <param name="overwrite">如果目标文件已存在，是否覆盖（true=覆盖，false=不覆盖）</param>
        /// <returns>拷贝是否成功</returns>
        public static bool CopyFile(string sourceFilePath, string destinationFilePath, bool overwrite = false)
        {
            try
            {
                if (!File.Exists(sourceFilePath))
                {
                    MessageBox.Show($"错误：原文件不存在 - {sourceFilePath}");
                    return false;
                }

                string destinationDir = Path.GetDirectoryName(destinationFilePath);
                if (!Directory.Exists(destinationDir))
                {
                    Directory.CreateDirectory(destinationDir);

                }

                if (File.Exists(destinationFilePath) && !overwrite)
                {
                    Console.WriteLine($"错误：目标文件已存在，且不允许覆盖 - {destinationFilePath}");
                    return false;
                }

                File.Copy(sourceFilePath, destinationFilePath, overwrite);
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show($"错误：没有权限操作文件，请检查读写权限。");
                return false;
            }
            catch (IOException ex)
            {
                MessageBox.Show($"错误：文件操作失败 - {ex.Message}（可能文件被占用或路径无效）");
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"错误：拷贝文件时发生意外 - {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 重命名文件（支持同一目录下重命名或移动到其他目录并改名）
        /// </summary>
        /// <param name="oldFilePath">原文件完整路径（包含目录、文件名和扩展名）</param>
        /// <param name="newFilePath">新文件完整路径（包含目录、新文件名和扩展名）</param>
        /// <returns>重命名是否成功</returns>
        public static bool RenameFile(string oldFilePath, string newFilePath)
        {
            try
            {
                if (!File.Exists(oldFilePath))
                {
                    MessageBox.Show($"错误：原文件不存在 - {oldFilePath}");
                    return false;
                }

                if (File.Exists(newFilePath))
                {
                    MessageBox.Show($"错误：新文件已存在，无法重命名 - {newFilePath}");
                    return false;
                }

                string newDirectory = Path.GetDirectoryName(newFilePath);
                if (!Directory.Exists(newDirectory))
                {
                    Directory.CreateDirectory(newDirectory);
                    Console.WriteLine($"已自动创建目标目录：{newDirectory}");
                }

                File.Move(oldFilePath, newFilePath);
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("错误：没有权限操作文件，请检查读写权限");
                return false;
            }
            catch (IOException ex)
            {
                MessageBox.Show($"错误：文件操作失败 - {ex.Message}（可能文件被占用或路径无效）");
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"错误：重命名文件时发生意外 - {ex.Message}");
                return false;
            }
        }
    }
}
