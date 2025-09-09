using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ew.Data.DB.Enums
{
    /// <summary>
    /// 数据库类型枚举-DbManager
    /// </summary>
    public enum DataProvider
    {
        /// <summary>
        /// Oracle数据库
        /// </summary>
        Oracle = 0,

        /// <summary>
        /// SqlServer 数据库
        /// </summary>
        SqlServer = 1,

        /// <summary>
        /// OleDb 数据库
        /// </summary>
        OleDb = 2,

        /// <summary>
        /// Odbc 数据库
        /// </summary>
        Odbc = 3,

        /// <summary>
        /// MySql 数据库
        /// </summary>
        MySql = 4
    }
}
