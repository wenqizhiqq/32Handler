using System;
using System.IO;
using System.Data.SQLite;
using System.Collections.Generic;

namespace HandlerDB
{
    public class HDBHelper
    {
        public static HDBHelper Instance { get { return _instance; } }
        private static readonly HDBHelper _instance = new HDBHelper();

        private readonly string _DatabasePath ;
        private readonly string _ConnectionString;
        private const string _BaseTableName = "MaterialCarryInfo";

        private HDBHelper()
        {
            _DatabasePath = $@"D:\HandlerData\Handler.db";
            _ConnectionString = $"Data Source={_DatabasePath}";
            InitDatabase();
        }
        /// <summary>
        /// 初始化数据库（创建文件和当天的表）
        /// </summary>
        private void InitDatabase()
        {
            try
            {
                EnsureDirectoryExists();
                CreateDatabaseFile();

                // 确保当天的表存在
                EnsureTableExistsForDate(DateTime.Now);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"数据库初始化失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 确保数据库所在目录存在
        /// </summary>
        private void EnsureDirectoryExists()
        {
            string directory = Path.GetDirectoryName(_DatabasePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                Console.WriteLine($"已创建目录: {directory}");
            }
        }

        /// <summary>
        /// 创建数据库文件（如果不存在）
        /// </summary>
        private void CreateDatabaseFile()
        {
            if (!File.Exists(_DatabasePath))
            {
                SQLiteConnection.CreateFile(_DatabasePath);
                Console.WriteLine($"已创建数据库文件: {_DatabasePath}");
            }
            else
            {
                Console.WriteLine($"数据库文件已存在: {_DatabasePath}");
            }
        }

        /// <summary>
        /// 根据日期获取表名，格式：MaterialCarryInfo_yyyyMMdd
        /// </summary>
        private string GetDailyTableName(DateTime date)
        {
            return $"{_BaseTableName}_{date:yyyyMMdd}";
        }

        /// <summary>
        /// 确保指定日期的表存在
        /// </summary>
        private void EnsureTableExistsForDate(DateTime date)
        {
            string tableName = GetDailyTableName(date);

            using (SQLiteConnection connection = new SQLiteConnection(_ConnectionString))
            {
                try
                {
                    connection.Open();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
                CreateMaterialCarryInfoTable(connection, tableName);
                connection.Close();
            }
        }

        /// <summary>
        /// 创建物料携带信息表，添加SN字段的唯一约束
        /// </summary>
        private void CreateMaterialCarryInfoTable(SQLiteConnection connection, string tableName)
        {
            string createTableSql = $@"
            CREATE TABLE IF NOT EXISTS {tableName} (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT UNIQUE,
            InLoadTrayId INTEGER,
            BatchNumber TEXT,
            SubBatchNumber TEXT,
            Customer TEXT,
            TempTrayName TEXT,
            StartTime_Temp TEXT,
            EndTime_Temp TEXT,
            Sn TEXT,
            TestResult TEXT,
            TestChannel TEXT,
            StartTime_Test TEXT,
            EndTime_Test TEXT,
            UloadTrayName TEXT 
            )";
            using (SQLiteCommand command = new SQLiteCommand(createTableSql, connection))
            {
                command.ExecuteNonQuery();
                //Console.WriteLine($"{tableName} 表已创建或已存在");
            }
        }

        /// <summary>
        /// 插入或更新物料携带信息到指定日期的表
        /// </summary>
        public void InsertOrUpdateMaterialCarryInfo(MaterialCarryInfo info)
        {
            if (info == null)
                throw new ArgumentNullException(nameof(info));
            DateTime date = DateTime.Now;
            EnsureTableExistsForDate(date);
            string tableName = GetDailyTableName(date);
            string upsertSql = $@"
            INSERT OR REPLACE INTO {tableName} (
            id, Name, InLoadTrayId, BatchNumber, SubBatchNumber, Customer, 
            TempTrayName, StartTime_Temp, EndTime_Temp, Sn,
            TestResult, TestChannel, StartTime_Test, EndTime_Test, UloadTrayName
            ) VALUES (
            (SELECT id FROM {tableName} WHERE Name = @Name),
            @Name, @InLoadTrayId, @BatchNumber, @SubBatchNumber, @Customer,
            @TempTrayName, @StartTime_Temp, @EndTime_Temp, @Sn,
            @TestResult, @TestChannel, @StartTime_Test, @EndTime_Test, @UloadTrayName
            )";
            using (SQLiteConnection connection = new SQLiteConnection(_ConnectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(upsertSql, connection))
                {
                    command.Parameters.AddWithValue("@Name", info._Name);
                    command.Parameters.AddWithValue("@InLoadTrayId", info._InLoadTrayId);
                    command.Parameters.AddWithValue("@BatchNumber", info._BatchNumber);
                    command.Parameters.AddWithValue("@SubBatchNumber", info._SubBatchNumber);
                    command.Parameters.AddWithValue("@Customer", info._Customer);
                    command.Parameters.AddWithValue("@TempTrayName", info._TempTrayName);
                    command.Parameters.AddWithValue("@StartTime_Temp", info._StartTime_Temp == DateTime.MinValue ? DBNull.Value : (object)info._StartTime_Temp.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    command.Parameters.AddWithValue("@EndTime_Temp", info._EndTime_Temp == DateTime.MinValue ? DBNull.Value : (object)info._EndTime_Temp.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    command.Parameters.AddWithValue("@Sn", info._Sn);
                    command.Parameters.AddWithValue("@TestResult", info._TestResult);
                    command.Parameters.AddWithValue("@TestChannel", info._TestChannel);
                    command.Parameters.AddWithValue("@StartTime_Test", info._StartTime_Test == DateTime.MinValue ? DBNull.Value : (object)info._StartTime_Test.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    command.Parameters.AddWithValue("@EndTime_Test", info._EndTime_Test == DateTime.MinValue ? DBNull.Value : (object)info._EndTime_Test.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    command.Parameters.AddWithValue("@UloadTrayName", info._UloadTrayName);

                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
        }


        /// <summary>
        /// 根据日期和SN查询物料携带信息
        /// </summary>
        public MaterialCarryInfo GetMaterialCarryInfoBySn(string sn, DateTime date)
        {
            string tableName = GetDailyTableName(date);

            string selectSql = $"SELECT * FROM {tableName} WHERE Sn = @Sn";

            using (SQLiteConnection connection = new SQLiteConnection(_ConnectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(selectSql, connection))
                {
                    command.Parameters.AddWithValue("@Sn", sn);

                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new MaterialCarryInfo
                            {
                                _InLoadTrayId = reader.GetInt16(reader.GetOrdinal("InLoadTrayId")),
                                _BatchNumber = reader.GetString(reader.GetOrdinal("BatchNumber")),
                                _SubBatchNumber = reader.GetString(reader.GetOrdinal("SubBatchNumber")),
                                _Customer = reader.IsDBNull(reader.GetOrdinal("Customer")) ? null : reader.GetString(reader.GetOrdinal("Customer")),
                                _TempTrayName = reader.GetString(reader.GetOrdinal("TempTrayName")),
                                _StartTime_Temp = reader.IsDBNull(reader.GetOrdinal("StartTime_Temp")) ? DateTime.MinValue : DateTime.Parse(reader.GetString(reader.GetOrdinal("StartTime_Temp"))),
                                _EndTime_Temp = reader.IsDBNull(reader.GetOrdinal("EndTime_Temp")) ? DateTime.MinValue : DateTime.Parse(reader.GetString(reader.GetOrdinal("EndTime_Temp"))),
                                _Sn = reader.GetString(reader.GetOrdinal("Sn")),
                                _TestResult = reader.GetString(reader.GetOrdinal("TestResult")),
                                _TestChannel = reader.GetString(reader.GetOrdinal("TestChannel")),
                                _StartTime_Test = reader.IsDBNull(reader.GetOrdinal("StartTime_Test")) ? DateTime.MinValue : DateTime.Parse(reader.GetString(reader.GetOrdinal("StartTime_Test"))),
                                _EndTime_Test = reader.IsDBNull(reader.GetOrdinal("EndTime_Test")) ? DateTime.MinValue : DateTime.Parse(reader.GetString(reader.GetOrdinal("EndTime_Test"))),
                                _UloadTrayName = reader.GetString(reader.GetOrdinal("UloadTrayName"))

                            };
                        }
                    }
                }
                connection.Close();
            }

            return null;
        }

        /// <summary>
        /// 根据日期查询物料携带信息
        /// </summary>
        public List<MaterialCarryInfo> GetMaterialCarryInfoByDate(DateTime date)
        {
            string tableName = GetDailyTableName(date);
            var result = new List<MaterialCarryInfo>();

            string selectSql = $"SELECT * FROM {tableName}";

            using (SQLiteConnection connection = new SQLiteConnection(_ConnectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(selectSql, connection))
                {
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var info = new MaterialCarryInfo
                            {
                                _InLoadTrayId = reader.GetInt16(reader.GetOrdinal("InLoadTrayId")),
                                _BatchNumber = reader.GetString(reader.GetOrdinal("BatchNumber")),
                                _SubBatchNumber = reader.GetString(reader.GetOrdinal("SubBatchNumber")),
                                _Customer = reader.IsDBNull(reader.GetOrdinal("Customer")) ? null : reader.GetString(reader.GetOrdinal("Customer")),
                                _TempTrayName = reader.GetString(reader.GetOrdinal("TempTrayName")),
                                _StartTime_Temp = reader.IsDBNull(reader.GetOrdinal("StartTime_Temp")) ? DateTime.MinValue : DateTime.Parse(reader.GetString(reader.GetOrdinal("StartTime_Temp"))),
                                _EndTime_Temp = reader.IsDBNull(reader.GetOrdinal("EndTime_Temp")) ? DateTime.MinValue : DateTime.Parse(reader.GetString(reader.GetOrdinal("EndTime_Temp"))),
                                _Sn = reader.GetString(reader.GetOrdinal("Sn")),
                                _TestResult = reader.GetString(reader.GetOrdinal("TestResult")),
                                _TestChannel = reader.GetString(reader.GetOrdinal("TestChannel")),
                                _StartTime_Test = reader.IsDBNull(reader.GetOrdinal("StartTime_Test")) ? DateTime.MinValue : DateTime.Parse(reader.GetString(reader.GetOrdinal("StartTime_Test"))),
                                _EndTime_Test = reader.IsDBNull(reader.GetOrdinal("EndTime_Test")) ? DateTime.MinValue : DateTime.Parse(reader.GetString(reader.GetOrdinal("EndTime_Test"))),
                                _UloadTrayName = reader.GetString(reader.GetOrdinal("UloadTrayName"))
                            };
                            result.Add(info);
                        }
                    }
                }
                connection.Close();
            }

            return result;
        }

        /// <summary>
        /// 执行SQL命令（通用方法）
        /// </summary>
        public void ExecuteNonQuery(string sql)
        {
            using (SQLiteConnection connection = new SQLiteConnection(_ConnectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
        }
    }
}
