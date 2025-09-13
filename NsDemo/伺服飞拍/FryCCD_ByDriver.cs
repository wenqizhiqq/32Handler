using csLTDMC;
using NsDemo.锁存;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace NsDemo.伺服飞拍
{
    public class FryCCD_ByDriver
    {
        public bool isExiistPoint { get { return posList.Count() > 0; } }
        private bool isUpdate { get; set; }
        /// <summary>
        /// 从站ID
        /// </summary>
        private ushort SlaveID { get; set; }
        private List<FastComplare_Pos> posList { get; set; } = new List<FastComplare_Pos>();

        public bool isContainPoint(int pointPos)
        {
            foreach (var item in posList)
            {
                if (item.Position_Comparison_Target_Value == pointPos)
                {
                    return true;
                }
            }
            return false;
        }
        public void ClearPoint()
        {
            isUpdate = true;
            posList.Clear();
        }
      
        public FryCCD_ByDriver(ushort slaveID)
        {
            isUpdate = true;
            SlaveID = slaveID;
        }
        /// <summary>
        /// 设置基准   这里是清零动作
        /// </summary>
        /// <returns></returns>
        private short SetBenchMark()
        {
            short ret = 0;
            ret += LTDMC.nmc_set_node_od(0, 2, SlaveID, (ushort)(0x2018), 0x05, 16, 0);//
            Thread.Sleep(150);
            ret += LTDMC.nmc_set_node_od(0, 2, SlaveID, (ushort)(0x2018), 0x05, 16, 1);//
            return ret;
        }

        /// <summary>
        /// 设置飞拍点位
        /// </summary>
        /// <returns></returns>
        private int SetFryPoint(int CurPos)
        {
            short res = 0;
            res += SetBenchMark();//设置基准
            if (res > 0) { return res; }
            int pos1 = 0;
            LTDMC.nmc_get_node_od(0, 2, (ushort)SlaveID, (ushort)(0x6091), 0x01, 32, ref pos1);
            int pos2 = 0;
            LTDMC.nmc_get_node_od(0, 2, (ushort)SlaveID, (ushort)(0x6091), 0x02, 32, ref pos2);
            int pos3 = 0;
            LTDMC.nmc_get_node_od(0, 2, (ushort)SlaveID, (ushort)(0x6063), 0x00, 32, ref pos3);
            int i = 0;
            foreach (var item in posList)
            {
                double vv = (double)pos1 * (double)item.Position_Comparison_Target_Value / (double)pos2 - pos3; ;
                item.Position_Comparison_Target_Value = (int)vv;
                ushort odsubindex = (ushort)(i * 3 + 1);
                ushort odsubindex1 = (ushort)(odsubindex + 2);
                //控制卡卡号；EtherCAT 端口号：固定为 2；从站 EtherCAT 地址；对象字典索引；对象字典子索引(1,4,7,10)；数据长度（位）；数据值
                res += LTDMC.nmc_set_node_od(0, 2, (ushort)item.slaveID, (ushort)(0x2019), odsubindex, 32, item.Position_Comparison_Target_Value); //设置比较点位
                res += LTDMC.nmc_set_node_od(0, 2, (ushort)item.slaveID, (ushort)(0x2019), odsubindex1, 16, item.Position_Comparison_Attribute_Value);//设置比较属性
                i++;
            }
            return res;
        }

        /// <summary>
        /// 设置点位
        /// </summary>
        /// <param name="pos"></param>
        /// <param name="pc">比较极性</param>
        /// <param name="pp">比较输出</param>
        public void AddPoint(int pos, PolarityComparison pc, DO pp)
        {
            FastComplare_Pos possition = new FastComplare_Pos();
            possition.slaveID = SlaveID;
            //位置比较
            possition.Position_Comparison_Attribute_Value = (int)pc + ((int)pp << 7);
            possition.Position_Comparison_Target_Value = pos;
            posList.Add(possition);

        }
        /// <summary>
        /// 启动飞拍
        /// </summary>
        /// <param name="CurPos"></param>
        /// <returns> 0 成功</returns>
        public short StartRun(int CurPos)
        {
            if (isUpdate)
            {
                if (SetFryPoint(CurPos) != 0)
                {
                    return 1;
                }
                isUpdate = false;
            }
            short ret = 0;
            ret += LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 8, 16, 1);//配置起点点位//功能吗H18.07
            ret += LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 9, 16, posList.Count); //配置终点点位//功能吗H18.08
            ret += LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 0x06, 16, 255);//配置触发脉冲时间宽度//25.5MS//功能吗H18.05

            ret += LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 1, 16, 1);////配置位置比较输出使能开//功能吗H18.00
            return ret;
        }
        /// <summary>
        /// 飞拍只触发哪些点位
        /// </summary>
        /// <param name="CurPos"></param>
        /// <param name="StartPos"></param>
        /// <param name="StopPos"></param>
        /// <returns></returns>
        public short StartRun(int CurPos, int StartPos, int StopPos)
        {
            if (isUpdate)
            {
                if (SetFryPoint(CurPos) != 0)
                {
                    return 1;
                }
                isUpdate = false;
            }
            short ret = 0;
            ret += LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 8, 16, StartPos);//配置起点点位//功能吗H18.07
            ret += LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 9, 16, StopPos); //配置终点点位//功能吗H18.08
            ret += LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 0x06, 16, 255);//配置触发脉冲时间宽度//25.5MS//功能吗H18.05

            ret += LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 1, 16, 1);////配置位置比较输出使能开//功能吗H18.00
            return ret;
        }
        public int StopRun()
        {
            return LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 1, 16, 0);////配置位置比较输出使能关//功能吗H18.00
        }
    }
    public class FryCCD_ByDriver_PDO
    {
        public FryCCD_ByDriver_PDO()
        {
            isUpdate = true;
 
        }

        public FryCCD_ByDriver_PDO(string stationID)
        {
            isUpdate = true;
            if (stationID == "前梭车")
            {//需要设置PDO点位
                BenchMark.SetAddr(0);
                Data_电机分辨率.SetAddr(0);
                Data_负载轴分辨率.SetAddr(0);
                Data_位置反馈.SetAddr(0);
                Data_起点点位.SetAddr(0);
                Data_终点点位.SetAddr(0);
                Data_脉冲时间宽度.SetAddr(0);
                Data_位置比较输出使能.SetAddr(0);
            }
            else if (stationID == "后梭车")
            {//需要设置PDO点位
                BenchMark.SetAddr(0);
                Data_电机分辨率.SetAddr(0);
                Data_负载轴分辨率.SetAddr(0);
                Data_位置反馈.SetAddr(0);
                Data_起点点位.SetAddr(0);
                Data_终点点位.SetAddr(0);
                Data_脉冲时间宽度.SetAddr(0);
                Data_位置比较输出使能.SetAddr(0);
            }
            else if (stationID == "下相机")
            {//需要设置PDO点位
                BenchMark.SetAddr(0);
                Data_电机分辨率.SetAddr(0);
                Data_负载轴分辨率.SetAddr(0);
                Data_位置反馈.SetAddr(0);
                Data_起点点位.SetAddr(0);
                Data_终点点位.SetAddr(0);
                Data_脉冲时间宽度.SetAddr(0);
                Data_位置比较输出使能.SetAddr(0);
            }
        }









        public PDO_Data BenchMark             = new PDO_Data("以当前位置为零点", 1, 1, PDO_Data.DataType.UnSign);
        public PDO_Data Data_电机分辨率       = new PDO_Data("电机分辨率", 1, 2, PDO_Data.DataType.UnSign);
        public PDO_Data Data_负载轴分辨率     = new PDO_Data("负载轴分辨率", 1, 2, PDO_Data.DataType.UnSign);
        public PDO_Data Data_位置反馈         = new PDO_Data("位置反馈", 1, 2, PDO_Data.DataType.Sign);
        public PDO_Data Data_起点点位         = new PDO_Data("位置比较的起始点", 1, 1, PDO_Data.DataType.UnSign);
        public PDO_Data Data_终点点位         = new PDO_Data("位置比较的终止点", 1, 1, PDO_Data.DataType.UnSign);
        public PDO_Data Data_脉冲时间宽度     = new PDO_Data("位置比较输出宽度", 1, 1, PDO_Data.DataType.UnSign);
        public PDO_Data Data_位置比较输出使能 = new PDO_Data("位置比较输出使能", 1, 1, PDO_Data.DataType.UnSign);


        public bool isExiistPoint { get { return posList.Count() > 0; } }
        private bool isUpdate { get; set; }
        /// <summary>
        /// 从站ID
        /// </summary>
        private ushort SlaveID { get; set; }
        private List<FastComplare_Pos> posList { get; set; } = new List<FastComplare_Pos>();

        public bool isContainPoint(int pointPos)
        {
            foreach (var item in posList)
            {
                if (item.Position_Comparison_Target_Value == pointPos)
                {
                    return true;
                }
            }
            return false;
        }
        public void ClearPoint()
        {
            isUpdate = true;
            posList.Clear();
        }




    

        /// <summary>
        /// 设置基准   这里是清零动作
        /// </summary>
        /// <returns></returns>
        private short SetBenchMark()
        {
            short ret = 0;
            BenchMark.WritePDO(0);    
            Thread.Sleep(150);
            BenchMark.WritePDO(1);
            return ret;
        }





     
     
        /// <summary>
        /// 设置飞拍点位
        /// </summary>
        /// <returns></returns>
        private int SetFryPoint(int CurPos)
        {
            short res = 0;
            res += SetBenchMark();//设置基准
            if (res > 0) { return res; }
            int pos1 = 0;
            Data_电机分辨率.ReadPDO(ref pos1);
     
            int pos2 = 0;
            Data_负载轴分辨率.ReadPDO(ref pos2);
 
            int pos3 = 0;
            Data_位置反馈.ReadPDO(ref pos3);
 
            int i = 0;

            PDO_Data op_pos = new PDO_Data("点位数据", 1, 2,PDO_Data.DataType.Sign);
            PDO_Data op_Parmeter = new PDO_Data("点位数据参数", 1, 1, PDO_Data.DataType.UnSign);
            foreach (var item in posList)
            {
                double vv = (double)pos1 * (double)item.Position_Comparison_Target_Value / (double)pos2 - pos3; ;
                item.Position_Comparison_Target_Value = (int)vv;
                ushort odsubindex = (ushort)(i * 3 + 1);
                ushort odsubindex1 = (ushort)(odsubindex + 2);
                op_pos.SetAddr(odsubindex1);
                res += op_pos.WritePDO(item.Position_Comparison_Target_Value);
                op_Parmeter.SetAddr(odsubindex1);
                res += op_Parmeter.WritePDO(item.Position_Comparison_Attribute_Value);

                //控制卡卡号；EtherCAT 端口号：固定为 2；从站 EtherCAT 地址；对象字典索引；对象字典子索引(1,4,7,10)；数据长度（位）；数据值
               // res += LTDMC.nmc_set_node_od(0, 2, (ushort)item.slaveID, (ushort)(0x2019), odsubindex, 32, item.Position_Comparison_Target_Value); //设置比较点位
               //  res += LTDMC.nmc_set_node_od(0, 2, (ushort)item.slaveID, (ushort)(0x2019), odsubindex1, 16, item.Position_Comparison_Attribute_Value);//设置比较属性
                i++;
            }
            return res;
        }

        /// <summary>
        /// 设置点位
        /// </summary>
        /// <param name="pos"></param>
        /// <param name="pc">比较极性</param>
        /// <param name="pp">比较输出</param>
        public void AddPoint(int pos, PolarityComparison pc, DO pp)
        {
            FastComplare_Pos possition = new FastComplare_Pos();
            possition.slaveID = SlaveID;
            //位置比较
            possition.Position_Comparison_Attribute_Value = (int)pc + ((int)pp << 7);
            possition.Position_Comparison_Target_Value = pos;
            posList.Add(possition);

        }



        //
        /// <summary>
        /// 启动飞拍
        /// </summary>
        /// <param name="CurPos"></param>
        /// <returns> 0 成功</returns>
        public short StartRun(int CurPos)
        {
            if (isUpdate)
            {
                if (SetFryPoint(CurPos) != 0)
                {
                    return 1;
                }
                isUpdate = false;
            }
            short ret = 0;

            ret += Data_起点点位.WritePDO(1);
            //LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 8, 16, 1);//配置起点点位//功能吗H18.07
            ret += Data_终点点位.WritePDO(posList.Count);
            //LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 9, 16, posList.Count); //配置终点点位//功能吗H18.08
            ret += Data_脉冲时间宽度.WritePDO(255);
            //LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 0x06, 16, 255);//配置触发脉冲时间宽度//25.5MS//功能吗H18.05

            ret += Data_位置比较输出使能.WritePDO(1);
            //LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 1, 16, 1);////配置位置比较输出使能开//功能吗H18.00
            return ret;
        }
        /// <summary>
        /// 飞拍只触发哪些点位
        /// </summary>
        /// <param name="CurPos"></param>
        /// <param name="StartPos"></param>
        /// <param name="StopPos"></param>
        /// <returns></returns>
        public short StartRun(int CurPos, int StartPos, int StopPos)
        {
            if (isUpdate)
            {
                if (SetFryPoint(CurPos) != 0)
                {
                    return 1;
                }
                isUpdate = false;
            }
            short ret = 0;
            ret += Data_起点点位.WritePDO(StartPos);//LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 8, 16, StartPos);//配置起点点位//功能吗H18.07
            ret += Data_终点点位.WritePDO(StopPos); //LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 9, 16, StopPos); //配置终点点位//功能吗H18.08
            ret += Data_脉冲时间宽度.WritePDO(255);//LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 0x06, 16, 255);//配置触发脉冲时间宽度//25.5MS//功能吗H18.05

            ret += Data_位置比较输出使能.WritePDO(1);//LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 1, 16, 1);////配置位置比较输出使能开//功能吗H18.00
            return ret;
        }
        public int StopRun()
        {
            return Data_位置比较输出使能.WritePDO(0); //LTDMC.nmc_set_node_od(0, 2, (ushort)SlaveID, (ushort)(0x2018), 1, 16, 0);////配置位置比较输出使能关//功能吗H18.00
        }
    }
}
