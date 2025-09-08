using Ew.Data.DB.Enums;
using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Ew.Data.Configs;
using MySql.Data.MySqlClient;
using System.Diagnostics;

namespace Ew.Data.DB.Factorys
{
    /// <summary>
    /// 数据库工厂模式
    /// </summary>
    public class DbManagerFactory
    {
        public static readonly string iv = "nndrobot";
        public static readonly string key = ".key.com";

        /// <summary>
        ///  返回连接对象  IDbConnection-default
        /// </summary>
        /// <param name="dataProvider">数据库类型</param>
        /// <returns>返回连接对象</returns>
        public static IDbConnection GetConnection(DataProvider dataProvider = DataProvider.SqlServer)
        {
            IDbConnection iDbConnection = null;

            try
            {
                //获取数据库配置-基础库
                string connectionStr = ConfigUtils.ConnectionStrings["MySqlConnection"]; 

                switch (dataProvider)
                {
                    //case DataProvider.Oracle:
                    //    iDbConnection = new OracleConnection(connectionStr);
                    //    break;
                    case DataProvider.SqlServer:
                        iDbConnection = new SqlConnection(connectionStr);
                        break;
                    case DataProvider.OleDb:
                        iDbConnection = new OleDbConnection(connectionStr);
                        break;
                    case DataProvider.Odbc:
                        iDbConnection = new OdbcConnection(connectionStr);
                        break;
                    case DataProvider.MySql:
                        iDbConnection = new MySqlConnection(connectionStr);
                        break;
                    default:
                        iDbConnection = new SqlConnection(connectionStr);
                        break;
                }

                if (iDbConnection.State != ConnectionState.Open)
                {
                    iDbConnection.Open();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + MethodBase.GetCurrentMethod().Name + ex.Message + ex.StackTrace);
            }
            return iDbConnection;
        }

        
        /// <summary>
        /// 关闭数据连接
        /// </summary>
        public static void DisposeConnection()
        {
            try
            {
                IDbConnection connection = DbManagerFactory.GetConnection(DataProvider.SqlServer);
                if (connection != null)
                {
                    // 关闭数据库连接
                    connection.Close();
                    connection.Dispose();
                }
            }
            catch (Exception ex)
            {
                throw ex; 
            }

        }
    }
}
