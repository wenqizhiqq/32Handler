using IniParser;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Hanlder.Common.Configs
{
    public class IniConfigHelper
    {
        private static readonly Lazy<IniConfigHelper> _instance = new Lazy<IniConfigHelper>(() => new IniConfigHelper());
        private readonly ConcurrentDictionary<string, FileIniDataParser> _parserCache = new ConcurrentDictionary<string, FileIniDataParser>();
        private readonly object _lockObj = new object();

        public static IniConfigHelper Instance => _instance.Value;

        private IniConfigHelper() { }


        /// <summary>
        /// 确保INI文件存在
        /// </summary>
        /// <param name="filePath">INI文件完整路径</param>
        public void EnsureFileExists(string filePath = "")
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                filePath = ConfigsManager.pointFilePath;
            }

            lock (_lockObj)
            {
                if (!File.Exists(filePath))
                {
                    // 如果目录不存在则创建
                    var directory = Path.GetDirectoryName(filePath);
                    if (!string.IsNullOrEmpty(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }
                    // 创建空文件
                    File.WriteAllText(filePath, "");
                }
            }
        }

        /// <summary>
        /// 读取配置值
        /// </summary>
        /// <param name="filePath">INI文件路径</param>
        /// <param name="section">节名称</param>
        /// <param name="key">键名称</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>配置值</returns>
        public string ReadValue(string filePath, string section, string key, string defaultValue = "")
        {
            EnsureFileExists(filePath);

            lock (_lockObj)
            {
                try
                {
                    var parser = GetParser(filePath);
                    var data = parser.ReadFile(filePath);
                    return data[section][key] ?? defaultValue;
                }
                catch (Exception ex)
                {
                    return defaultValue;
                }
            }
        }

        /// <summary>
        /// 写入配置值
        /// </summary>
        /// <param name="filePath">INI文件路径</param>
        /// <param name="section">节名称</param>
        /// <param name="key">键名称</param>
        /// <param name="value">值</param>
        public void WriteValue(string filePath, string section, string key, string value)
        {
            EnsureFileExists(filePath);

            lock (_lockObj)
            {
                var parser = GetParser(filePath);
                var data = parser.ReadFile(filePath);

                if (!data.Sections.ContainsSection(section))
                {
                    data.Sections.AddSection(section);
                }

                data[section][key] = value;
                parser.WriteFile(filePath, data);
            }
        }

        /// <summary>
        /// 删除节
        /// </summary>
        /// <param name="filePath">INI文件路径</param>
        /// <param name="section">节名称</param>
        public void DeleteSection(string filePath, string section)
        {
            EnsureFileExists(filePath);

            lock (_lockObj)
            {
                var parser = GetParser(filePath);
                var data = parser.ReadFile(filePath);
                data.Sections.RemoveSection(section);
                parser.WriteFile(filePath, data);
            }
        }

        /// <summary>
        /// 删除键
        /// </summary>
        /// <param name="filePath">INI文件路径</param>
        /// <param name="section">节名称</param>
        /// <param name="key">键名称</param>
        public void DeleteKey(string filePath, string section, string key)
        {
            EnsureFileExists(filePath);

            lock (_lockObj)
            {
                var parser = GetParser(filePath);
                var data = parser.ReadFile(filePath);
                if (data.Sections.ContainsSection(section))
                {
                    data[section].RemoveKey(key);
                    parser.WriteFile(filePath, data);
                }
            }
        }

        /// <summary>
        /// 检查节是否存在
        /// </summary>
        /// <param name="filePath">INI文件路径</param>
        /// <param name="section">节名称</param>
        /// <returns>是否存在</returns>
        public bool SectionExists(string filePath, string section)
        {
            EnsureFileExists(filePath);

            lock (_lockObj)
            {
                var parser = GetParser(filePath);
                var data = parser.ReadFile(filePath);
                return data.Sections.ContainsSection(section);
            }
        }

        /// <summary>
        /// 检查键是否存在
        /// </summary>
        /// <param name="filePath">INI文件路径</param>
        /// <param name="section">节名称</param>
        /// <param name="key">键名称</param>
        /// <returns>是否存在</returns>
        public bool KeyExists(string filePath, string section, string key)
        {
            EnsureFileExists(filePath);

            lock (_lockObj)
            {
                var parser = GetParser(filePath);
                var data = parser.ReadFile(filePath);
                return data.Sections.ContainsSection(section) && data[section].ContainsKey(key);
            }
        }

        /// <summary>
        /// 获取所有节名称
        /// </summary>
        /// <param name="filePath">INI文件路径</param>
        /// <returns>节名称集合</returns>
        public IEnumerable<string> GetSections(string filePath)
        {
            EnsureFileExists(filePath);

            lock (_lockObj)
            {
                var parser = GetParser(filePath);
                var data = parser.ReadFile(filePath);
                // 返回节名称字符串集合
                return data.Sections.Select(s => s.SectionName);
            }
        }

        /// <summary>
        /// 获取节下所有键名称
        /// </summary>
        /// <param name="filePath">INI文件路径</param>
        /// <param name="section">节名称</param>
        /// <returns>键名称集合</returns>
        public IEnumerable<string> GetKeys(string filePath, string section)
        {
            EnsureFileExists(filePath);

            lock (_lockObj)
            {
                var parser = GetParser(filePath);
                var data = parser.ReadFile(filePath);
                if (data.Sections.ContainsSection(section))
                {
                    // 直接返回Keys集合（如果它已经是IEnumerable<string>）
                    return data[section].Select(k => k.KeyName);
                }
                return Array.Empty<string>();
            }
        }

        /// <summary>
        /// 获取节下所有键值对
        /// </summary>
        /// <param name="filePath">INI文件路径</param>
        /// <param name="section">节名称</param>
        /// <returns>键值对字典</returns>
        public IDictionary<string, string> GetKeyValues(string filePath, string section)
        {
            EnsureFileExists(filePath);

            lock (_lockObj)
            {
                var parser = GetParser(filePath);
                var data = parser.ReadFile(filePath);
                if (data.Sections.ContainsSection(section))
                {
                    // 返回键值对字典
                    return data[section].ToDictionary(k => k.KeyName, k => k.Value);
                }
                return new System.Collections.Generic.Dictionary<string, string>();
            }
        }

        private FileIniDataParser GetParser(string filePath)
        {
            return _parserCache.GetOrAdd(filePath, _ => new FileIniDataParser());
        }

        /// <summary>
        /// 分页读取配置文件
        /// </summary>
        /// <typeparam name="T">配置项类型</typeparam>
        /// <param name="filePath">文件路径</param>
        /// <param name="pageIndex">页码（从1开始）</param>
        /// <param name="pageSize">每页条数</param>
        /// <param name="totalCount">总条数（输出参数）</param>
        /// <returns>当前页的配置列表</returns> 
        public List<T> ReadConfigsByPage<T>(int pageIndex, int pageSize, out int totalCount, string filePath = "")
        {
            totalCount = 0;
            var currentPageConfigs = new List<T>();

            if (string.IsNullOrWhiteSpace(filePath))
            {
                filePath = ConfigsManager.pointFilePath;
            }

            if (!File.Exists(filePath))
            {
                Console.WriteLine("File does not exist: " + filePath);
                return currentPageConfigs;
            }
            lock (_lockObj)
            {
                try
                {
                    // 读取所有行并过滤空行
                    var allLines = File.ReadLines(filePath)
                                      .Where(line => !string.IsNullOrWhiteSpace(line))
                                      .ToList();

                    totalCount = allLines.Count;
                    Console.WriteLine($"Total lines: {totalCount}"); // 调试日志

                    // 验证分页参数
                    if (pageIndex < 1) pageIndex = 1;
                    if (pageSize < 1) pageSize = 10;

                    // 计算跳过的行数和实际读取行数
                    int skipCount = (pageIndex - 1) * pageSize;
                    Console.WriteLine($"Skip count: {skipCount}"); // 调试日志

                    if (skipCount >= totalCount)
                    {
                        Console.WriteLine("Skip count exceeds total count"); // 调试日志
                        return currentPageConfigs; // 超出范围返回空列表
                    }

                    int takeCount = Math.Min(pageSize, totalCount - skipCount);
                    Console.WriteLine($"Take count: {takeCount}"); // 调试日志

                    // 计算总记录数 
                    // string keyWord = txt_keyword.Text.Trim();

                    // 处理分页数据
                    var paginatedLines = allLines.Skip(skipCount).Take(takeCount).ToList();
                    Console.WriteLine($"Paginated lines count: {paginatedLines.Count}"); // 调试日志

                    foreach (var line in paginatedLines)
                    {
                        int equalSignIndex = line.IndexOf('=');
                        if (equalSignIndex <= 0) continue;

                        string jsonPart = line.Substring(equalSignIndex + 1);

                        try
                        {
                            var config = JsonConvert.DeserializeObject<T>(jsonPart);
                            if (config != null)
                            {
                                currentPageConfigs.Add(config);
                            }
                        }
                        catch (JsonException)
                        {
                            Console.WriteLine($"Invalid JSON in line: {line}"); // 调试日志
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}"); // 调试日志
                    throw;
                }
            }
            return currentPageConfigs;
        }

        public List<T> ReadLargeConfigByPage<T>(int pageIndex, int pageSize, string filePath = "")
        {
            var pageData = new List<T>();
            if (string.IsNullOrWhiteSpace(filePath))
            {
                filePath = ConfigsManager.pointFilePath;
            }
            if (!File.Exists(filePath))
            {
                return pageData;
            }

            int skipCount = (pageIndex - 1) * pageSize;
            int takeCount = pageSize;
            int currentLine = 0;
            int addedCount = 0;
            lock (_lockObj)
            {
                using (var reader = new StreamReader(filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null && addedCount < takeCount)
                    {
                        currentLine++;

                        if (string.IsNullOrWhiteSpace(line)) continue;

                        int equalSignIndex = line.IndexOf('=');
                        if (equalSignIndex <= 0) continue;

                        // 只有当当前行号 > 跳过的数量时才开始处理
                        if (currentLine > skipCount)
                        {
                            string jsonPart = line.Substring(equalSignIndex + 1);

                            try
                            {
                                var config = JsonConvert.DeserializeObject<T>(jsonPart);
                                pageData.Add(config);
                                addedCount++;
                            }
                            catch
                            {
                                // 忽略解析错误
                            }
                        }
                    }
                }
            }
            return pageData;
        }
         

        /// <summary>
        /// 读取ini配置中点位信息返回list集合
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public List<T> ReadPointConfigs<T>(string filePath = "")
        {
            var pointConfigs = new List<T>();

            if (string.IsNullOrWhiteSpace(filePath))
            {
                filePath = ConfigsManager.pointFilePath;
            }
            if (!File.Exists(filePath))
            {
                return pointConfigs;
            }
            lock (_lockObj)
            {
                try
                {
                    string[] lines = File.ReadAllLines(filePath);

                    foreach (string line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        int equalSignIndex = line.IndexOf('=');
                        if (equalSignIndex <= 0)
                            continue;

                        string jsonPart = line.Substring(equalSignIndex + 1);

                        try
                        {
                            var config = JsonConvert.DeserializeObject<T>(jsonPart);
                            pointConfigs.Add(config);
                        }
                        catch
                        {
                            // 忽略解析错误的行
                            continue;
                        }
                    }

                }
                catch (Exception ex)
                {

                }
            }
            return pointConfigs;
        }


        /// <summary>
        /// 以文件流方式写入
        /// </summary>
        public void WriteAllText(string data, string filePath = "")
        {
            try
            {
                lock (_lockObj)
                {
                    if (string.IsNullOrWhiteSpace(filePath))
                    {
                        filePath = ConfigsManager.pointFilePath;
                    }

                    if (!File.Exists(filePath))
                    {
                        // 如果目录不存在则创建
                        var directory = Path.GetDirectoryName(filePath);
                        if (!string.IsNullOrEmpty(directory))
                        {
                            Directory.CreateDirectory(directory);
                        }
                        // 创建空文件
                        File.WriteAllText(filePath, "");
                    }
                    File.WriteAllText(filePath, data);
                }
            }
            catch (Exception ex)
            {
                throw new IOException($"写入文件失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 从文件读取文本内容
        /// </summary>
        public string ReadAllText(string filePath = "")
        {
            try
            {
                lock (_lockObj)
                {
                    if (string.IsNullOrWhiteSpace(filePath))
                    {
                        filePath = ConfigsManager.pointFilePath;
                    }

                    if (!File.Exists(filePath))
                    {
                        throw new FileNotFoundException($"文件不存在: {filePath}");
                    }

                    return File.ReadAllText(filePath);
                }
            }
            catch (Exception ex)
            {
                throw new IOException($"读取文件失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 读取excel转换list集合对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemsList"></param>
        /// <param name="creator"></param>
        /// <returns></returns>
        public List<T> ConvertToPointConfigList<T>(List<Dictionary<string, object>> itemsList, Func<Dictionary<string, object>, T> creator)
        {
            return itemsList.Select(creator).ToList();
        }
    }
}
