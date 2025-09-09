 

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ew.Data.DB.Attributes
{
    /// <summary>
    /// 属性过滤=》 过滤实体对象属性=》【刷选出实体对象与数据库表实体不对应的字段属性】
    /// </summary>
    public class FiltrationPropertys
    {
        /// <summary>
        /// 过滤实体对象属性=》【刷选出实体对象与数据库表实体不对应的字段属性】
        /// </summary>
        /// <param name="property">实体属性</param>
        /// <returns></returns>
        public static bool FiltrationIngonrate(PropertyInfo property)
        {
            foreach (Attribute attr in property.GetCustomAttributes())
            {
                if (attr.GetType() == typeof(CommandAttribute))
                {
                    if (attr != null && ((CommandAttribute)attr).Name == "Ingonrate")
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
