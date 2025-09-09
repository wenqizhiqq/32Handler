using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ew.Data.Models.TestCategorys
{
    public class SitBinSummary
    {
        public int SitID { get; set; }
        public int SuckerID { get; set; }
        public int Bin { get; set; }
        public int Count { get; set; }
        public List<ProductData> Details { get; set; } = new List<ProductData>();

        public double Percentage { get; set; }

        public int TotalCount { get; set; }
    }

    public abstract class EntityBase
    { 
        public Guid OnlyId { get; set; } = Guid.NewGuid();
         
        
        protected EntityBase()
        { 
        }
    }

    public class ProductData : EntityBase
    {

        public double DurationSec { get; set; }


        public int Index { get; set; }
        public string SN { get; set; }                               //物料SN
        public int TestTimes { get; set; } = 1;                      //测试次数      
        public string Retest { get; set; }                           //重测结果
        public int Result { get; set; }                              //测试结果
        public int Bin { get; set; }                                 //bin
        public int Sit { get; set; }                                 //穴位
        public int SitID { get; set; }                               //左边128穴位中的ID
        public int FixtureID { get; set; }                           //治具ID，0-8
        public int EquipmentID { get; set; } = 0;                      //设备ID
        public string LotId { get; set; }                            //批次号
        public DateTime? CreatTime { get; set; } = DateTime.Now;      //投产时间
        public DateTime? EntTestTime { get; set; } = DateTime.Now;    //产出时间
        public int SuckerGroup { get; set; } = 0;                    //吸嘴组数，0，1
        public int SuckerID { get; set; }                             //1、2跟site相同，3、4跟site是镜像
        public string SuckerName { get; set; }                        //吸嘴名称，R1_0,治具编号+穴位

        public string Process { get; set; }
        public float indexTime { get; set; }                        //设备测试间隔时间，即测完到下一次开始测试的时间
        public ProductData()
            : base()
        {
            Index = 0;
        }

        public void Copy(ProductData other)
        {
            Index = other.Index;
            SN = other.SN;
            TestTimes = other.TestTimes;
            Result = other.Result;
            Bin = other.Bin;
            Sit = other.Sit;
            SitID = other.SitID;
            FixtureID = other.FixtureID;
            EquipmentID = other.EquipmentID;
            LotId = other.LotId;
            CreatTime = other.CreatTime;
            EntTestTime = other.EntTestTime;
            SuckerGroup = other.SuckerGroup;
            SuckerID = other.SuckerID;
            SuckerName = other.SuckerName;
            indexTime = other.indexTime;
            DurationSec = other.DurationSec;
            Process = other.Process; 
            OnlyId = other.OnlyId;
        }
    }


    /// <summary>
    /// 定义行列结构
    /// </summary>
    public class GridPosition
    {
        public int Row { get; set; }
        public int Column { get; set; }

        public GridPosition(int row, int col)
        {
            Row = row;
            Column = col;
        }
    }
}
