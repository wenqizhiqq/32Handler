using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ew.Data.Models.TestCategorys
{
    /// <summary>
    /// Bin数据汇总类
    /// </summary>
    public class BinSummary
    {
        public int Count { get; set; }
        public List<ProductData> Products { get; set; } = new List<ProductData>();
    }
}
