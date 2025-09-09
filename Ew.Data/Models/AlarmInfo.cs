using Ew.Data.Models.TestCategorys; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ew.Data.Models.Models
{
    public class AlarmInfo : EntityBase
    {    /// <summary>
         /// 操作
         /// </summary>
        public string RecOver { get; set; }
        public int Index { get; set; }
        public string LotId { get; set; }
        public string Tag { get; set; }
        public string ModModlule { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string Duration { get; set; }
        public string OperatorId { get; set; }
        public AlarmInfo()
            : base()
        {
            Index = 0;
        }

        public void Copy(AlarmInfo other)
        {
            RecOver = other.RecOver;
            OperatorId = other.OperatorId;
            Index = other.Index;
            LotId = other.LotId;
            Tag = other.Tag;
            ModModlule = other.ModModlule;
            Code = other.Code;
            Message = other.Message;
            StartTime = other.StartTime;
            EndTime = other.EndTime;
            Duration = other.Duration;
        }
    }

    // 统计结果DTO
    public class AlarmStats
    {
        public int Index { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string Area { get; set; } // 分组键（LotId/ModModlule/组合）
        public int JamCount { get; set; }   // Jam报警次数
        public int TotalCount { get; set; } // 总报警次数
        public DateTime FirstOccurrence { get; set; } // 首次发生时间
        public DateTime LastOccurrence { get; set; }  // 最后发生时间

        public string Percent { get; set; }
    }

    // 查询参数类
    public class ProductQueryParams
    {
        public string SortField { get; set; }
        public bool SortDesc { get; set; }
    }
}
