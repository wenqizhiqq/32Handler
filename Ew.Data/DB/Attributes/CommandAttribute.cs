 

using System;
using System.Collections.Generic;
using System.Text;

namespace Ew.Data.DB.Attributes
{
    /// <summary>
    /// 特性属性过滤(实体对象入库时，需把主键ID放置最后)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Field | AttributeTargets.Property
    , AllowMultiple = true)]
    public class CommandAttribute : Attribute
    {
        /// <summary>
        /// 标注特性名称
        /// </summary>
        public string Name { get; set; }

       
        /// <summary>
        /// 无参构造
        /// </summary>
        public CommandAttribute() { }

        /// <summary>
        /// 单个实体属性过滤
        /// </summary>
        /// <param name="name"></param>
        public CommandAttribute(string name)
        {
            this.Name = name;
        }

         
    }
}
