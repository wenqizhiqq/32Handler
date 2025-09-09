using Dapper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Ew.Data.DB.Enums;
using Ew.Data.DB;
using Ew.Data.DB.Factorys;
using Ew.Data.DB.Propertys;
using MySql.Data.MySqlClient;

namespace Ew.Data.DbHelpers
{
    /// <summary>
    /// 数据库辅助类
    /// </summary>
    public class MySqlHelpers
    {
        private static Lazy<MySqlHelpers> _instance = new Lazy<MySqlHelpers>(() => new MySqlHelpers());

        public static MySqlHelpers Instance => _instance.Value;

        public MySqlHelpers()
        {

        }

        /// <summary>
        /// 存储拼接sql参数实例参数
        /// </summary>
        private const string ParamtersPrefix = "@";

        /// <summary>
        /// 插入实体带返回主键编号
        /// </summary>
        /// <typeparam name="T">插入实体对象-封装的方法的参数类型.</typeparam>
        /// <param name="t">实体对象实例</param> 
        /// <param name="dataProvider">连接数据库类型</param> 
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int ExecuteScalarIdentity<T>(T t, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                Type proInfo = t.GetType();
                var colums = proInfo.GetProperties();
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return Convert.ToInt32(con.ExecuteScalar(PropertysCombineSql.CombineSql(proInfo.Name, colums, 1), t) ?? "0");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }

        #region 同步执行插入数据操作

        /// <summary>
        /// 直接插入实体操作
        /// </summary>
        /// <typeparam name="T">插入实体对象-封装的方法的参数类型.</typeparam>
        /// <param name="t">实体对象实例</param>
        /// <returns></returns>
        public int InsertAdd<T>(T t, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                Type proInfo = t.GetType();
                var colums = proInfo.GetProperties();
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return con.Execute(PropertysCombineSql.CombineSql(proInfo.Name, colums, 2), t);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }

        /// <summary>
        /// 多个实体对象执行插入
        /// </summary>
        /// <typeparam name="T">封装的方法的参数类型</typeparam>
        /// <param name="t">封装的方法的参数类型</param>
        /// <returns></returns>
        public int InsertBatchAdd<T>(IList<T> t, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                Type proInfo = t.FirstOrDefault().GetType();
                var colums = proInfo.GetProperties();
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return con.Execute(PropertysCombineSql.CombineSql(proInfo.Name, colums, 2), t);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }
        #endregion

        #region 异步执行插入数据操作

        /// <summary>
        /// 直接插入实体操作
        /// </summary>
        /// <typeparam name="T">插入实体对象-封装的方法的参数类型</typeparam>
        /// <param name="t">实体对象实例-封装的方法的参数类型</param>
        /// <returns></returns>
        public async Task<int> InsertAddAsync<T>(T t, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                Type proInfo = t.GetType();
                var colums = proInfo.GetProperties();
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return await Task.Run(() =>
                    {
                        return con.ExecuteAsync(PropertysCombineSql.CombineSql(proInfo.Name, colums, 2), t);
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }

        /// <summary>
        /// 插入实体对象-带主键返回
        /// </summary>
        /// <typeparam name="T">插入实体对象-封装的方法的参数类型</typeparam>
        /// <param name="t">实体对象实例-封装的方法的参数类型</param>
        /// <returns></returns>
        public async Task<int> InsertAddScalarPrimaryKeyAsync<T>(T t, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                Type proInfo = t.GetType();
                var colums = proInfo.GetProperties();
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return await Task.Run(() =>
                    {
                        return con.ExecuteAsync(PropertysCombineSql.CombineSql(proInfo.Name, colums, 1), t);
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }

        /// <summary>
        /// 多个实体对象执行插入
        /// </summary>
        /// <typeparam name="T">封装的方法的参数类型</typeparam>
        /// <param name="t">封装的方法的参数类型</param>
        /// <returns></returns>
        public async Task<int> InsertBatchAddAsync<T>(IList<T> t, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                Type proInfo = t.FirstOrDefault().GetType();
                var colums = proInfo.GetProperties();
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return await Task.Run(() =>
                    {
                        return con.ExecuteAsync(PropertysCombineSql.CombineSql(proInfo.Name, colums, 2), t);
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }
        #endregion

        #region  同步执行修改操作
        /// <summary>
        /// 执行修改操作
        /// </summary>
        /// <param name="commandText">sql语句</param>
        /// <param name="paramaters">动态构造参数实例</param>
        /// <returns></returns>
        public int ExecuteOrUpdate(string commandText, DynamicParameters paramaters, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return con.Execute(commandText, paramaters);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }
         

        /// <summary>
        /// 执行修改操作
        /// </summary>
        /// <param name="commandText">sql语句</param>
        /// <param name="paramaters">动态构造参数实例</param>
        /// <returns></returns>
        public int ExecuteOrUpdate(string commandText, DynamicParameters paramaters, int type, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return con.Execute(commandText, paramaters);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }

        #endregion

        #region  异步执行修改操作
        /// <summary>
        /// 执行修改操作
        /// </summary>
        /// <param name="commandText">sql语句</param>
        /// <param name="paramaters">动态构造参数实例</param>
        /// <returns></returns>
        public async Task<int> ExecuteOrUpdateAsync(string commandText, DynamicParameters paramaters, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return await Task.Run(() =>
                    {
                        return con.ExecuteAsync(commandText, paramaters);
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }
        #endregion

        #region  同步删除操作
        /// <summary>
        /// 执行删除操作- 单个删除
        /// </summary>
        /// <param name="commandText">SQL语句</param>
        /// <param name="parameters">动态构造实例参数</param>
        /// <returns></returns>
        public int Delete(string commandText, DynamicParameters parameters, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return con.Execute(commandText, parameters);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }

        /// <summary>
        ///批量删除- FIND_IN_SET(ID,@ID) 多个字符字段删除 字符串
        /// </summary>
        /// <param name="commandText">执行sql语句</param>
        /// <param name="parameters">动态构造实例参数</param>
        /// <returns></returns>
        public int BatchDelete(string commandText, DynamicParameters parameters, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return con.Execute(commandText, parameters);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }

        #endregion

        #region  异步删除操作
        /// <summary>
        /// 执行删除操作- 单个删除
        /// </summary>
        /// <param name="commandText">SQL语句</param>
        /// <param name="parameters">动态构造实例参数</param>
        /// <returns></returns>
        public async Task<int> DeleteAsync(string commandText, DynamicParameters parameters, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return await Task.Run(() =>
                    {
                        return con.ExecuteAsync(commandText, parameters);
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }

        /// <summary>
        ///批量删除- FIND_IN_SET(ID,@ID) 多个字符字段删除 字符串
        /// </summary>
        /// <param name="commandText">执行sql语句</param>
        /// <param name="parameters">动态构造实例参数</param>
        /// <returns></returns>
        public async Task<int> BatchDeleteAsync(string commandText, DynamicParameters parameters, DataProvider dataProvider = DataProvider.SqlServer)
        {
            try
            {
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    return await Task.Run(() =>
                    {
                        return con.ExecuteAsync(commandText, parameters);
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
        }

        #endregion

        #region  同步执行查询
        /// <summary>
        /// 查询单个实体对象 
        /// </summary>
        /// <typeparam name="T">实体对象实例-封装的方法的参数类型</typeparam>
        /// <param name="commandText">sql语句</param>
        /// <param name="parameters">动态实例化参数对象</param>
        /// <returns>单个实体</returns>
        public T GetSingleResult<T>(string commandText, DynamicParameters parameters, DataProvider dataProvider = DataProvider.SqlServer) where T : class, new()
        {
            T t = new T();
            try
            {
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    t = con.QuerySingleOrDefault<T>(commandText, parameters, commandType: CommandType.Text);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
            return t;
        }

        /// <summary>
        /// 查询集合实体对象-执行存储过程函数 
        /// </summary>
        /// <typeparam name="T">实体对象实例-封装的方法的参数类型</typeparam>
        /// <param name="commandText">sql语句</param>
        /// <param name="parameters">动态实例化参数对象</param>
        /// <param name="commandType">是否执行存储过程逻辑判断 commandType-1 执行sql语句 commandType-4执行存储过程：默认执行存储过程</param>
        /// <param name="conStrType">连接数据库类型</param>
        /// <returns>List结果</returns>
        public List<T> GetDataListResult<T>(string commandText, DynamicParameters parameters,
            DataProvider dataProvider = DataProvider.SqlServer, int commandType = 1)
        {
            List<T> dataList = null;
            try
            {
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    dataList = con.Query<T>(commandText, parameters, commandType: commandType == 4 ? CommandType.StoredProcedure : CommandType.Text).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
            return dataList;
        }

        #endregion

        #region  异步执行查询
        /// <summary>
        /// 查询单个实体对象 
        /// </summary>
        /// <typeparam name="T">实体对象实例-封装的方法的参数类型</typeparam>
        /// <param name="commandText">sql语句</param>
        /// <param name="parameters">动态实例化参数对象</param>
        /// <returns>单个实体</returns>
        public async Task<T> GetSingleResultAsync<T, TResult>(string commandText, DynamicParameters parameters,
            DataProvider dataProvider = DataProvider.SqlServer) where T : class, new()
        {
            T t = new T();

            try
            {
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    t = await con.QueryFirstAsync<T>(commandText, parameters, commandType: CommandType.Text);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
            return t;
        }

        /// <summary>
        /// 查询集合实体对象-执行存储过程函数 
        /// </summary>
        /// <typeparam name="T">实体对象实例-封装的方法的参数类型</typeparam>
        /// <param name="commandText">sql语句</param>
        /// <param name="parameters">动态实例化参数对象</param>
        /// <param name="commandType">是否执行存储过程逻辑判断 commandType-1 执行sql语句 commandType-4执行存储过程：默认执行存储过程</param>
        /// <returns>List结果</returns>
        public async Task<IEnumerable<T>> GetDataListResultAsync<T>(string commandText,
            DynamicParameters parameters, DataProvider dataProvider = DataProvider.SqlServer, int commandType = 4)
        {
            IEnumerable<T> dataList = null;
            try
            {
                using (IDbConnection con = DbManagerFactory.GetConnection(dataProvider))
                {
                    dataList = await con.QueryAsync<T>(commandText, parameters, commandType: commandType == 4 ? CommandType.StoredProcedure : CommandType.Text);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodBase.GetCurrentMethod().DeclaringType + ex.Message + ex.StackTrace);
            }
            return dataList;
        }
        #endregion




    }
}
