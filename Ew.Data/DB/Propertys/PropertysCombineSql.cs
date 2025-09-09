
using Ew.Data.DB.Attributes;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ew.Data.DB.Propertys
{
    /// <summary>
    /// 实体属性过滤字段拼接SQL
    /// </summary>
    public class PropertysCombineSql
    {

        /// <summary>
        /// 存储拼接sql参数实例参数
        /// </summary>
        private const string ParamtersPrefix = "@";

        #region  同步执行创建sql语句操作

        /// <summary>
        ///创建拼接SQL语句，无返回主键 
        /// </summary>
        /// <param name="tableName">实体对象=对应数据库表</param>
        /// <param name="colums">数据属性字段</param>
        /// <param name="type">验证插入是否返回主键 1-返回 2-不返回</param>
        /// <returns></returns>
        public static string CombineSql(string tableName, PropertyInfo[] colums, int type = 1)
        {
            //区分
            //int num = 0;
            //去除实体对象后缀 Entity
            if (!string.IsNullOrWhiteSpace(tableName))
            {
                tableName = tableName.Replace("Entity", "");
            }
            StringBuilder sbdSql = new StringBuilder();
            sbdSql.Append(string.Format("insert into {0}(", tableName));
            if (colums.Length > 0)
            {
                for (int i = 0; i < colums.Length; i++)
                {
                    //忽略属性
                    if (FiltrationPropertys.FiltrationIngonrate(colums[i]))
                    {
                        continue;
                    }

                    if (i == 0)
                    {
                        sbdSql.Append(colums[i].Name);
                    }
                    else
                    {
                        sbdSql.Append(string.Format(",{0}", colums[i].Name));
                    }
                }
            }
            sbdSql.Append(") values (");
            if (colums.Length > 0)
            {
                for (int i = 0; i < colums.Length; i++)
                {
                    //忽略属性
                    if (FiltrationPropertys.FiltrationIngonrate(colums[i]))
                    {
                        continue;
                    }
                    if (i == 0)
                    {
                        sbdSql.Append(string.Format("{0}{1}", ParamtersPrefix, colums[i].Name));
                    }
                    else
                    {
                        sbdSql.Append(string.Format(",{0}{1}", ParamtersPrefix, colums[i].Name));
                    }
                }
            }

            //验证插入是否返回主键 1-返回 2-不返回
            switch (type)
            {
                case 1:
                    sbdSql.Append(");select LAST_INSERT_ID();");
                    break;
                default:
                    sbdSql.Append(");");
                    break;
            }
             

            return sbdSql.ToString();
        }

        /// <summary>
        /// 通过反射=获取实体对象属性字段，拼接成sql
        /// </summary>
        /// <param name="item">实体对象</param> 
        /// <returns></returns>
        public static string CreatePrimaryKeySql(object item)
        {
            Type type = item.GetType();//获取属性表实体
            PropertyInfo[] ps = type.GetProperties();//获取属性名称字段
            List<string> @colms = new List<string>();
            List<string> @params = new List<string>();
            foreach (var p in ps)
            {
                if (FiltrationPropertys.FiltrationIngonrate(p))
                {
                    continue;
                }
                @colms.Add(string.Format("`{0}`", p.Name));
                @params.Add(string.Format("@{0}", p.Name));
            }

            //拼接sql
            return string.Format("INSERT INTO `{0}` ({1}) VALUES({2});select LAST_INSERT_ID();",
                   !string.IsNullOrWhiteSpace(type.Name) ? type.Name.Replace("Entity", "") : "", string.Join(", ", @colms), string.Join(", ", @params));
        }

        #endregion 
    }
}
