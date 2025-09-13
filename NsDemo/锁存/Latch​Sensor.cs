using csLTDMC;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static NsDemo.锁存.PDO_Data;

namespace NsDemo.锁存
{
    public class PDO_Data
    {
        public void SetAddr(ushort addr)
        {
            Addr = addr;
        }
        public PDO_Data(string name, ushort addr, ushort len, DataType type )
        {
            Addr = addr;
            Name = name;
            Len =  len;
            Datatype = type;
        }
        public enum DataType
        {
            Sign,
            UnSign
        }

        public ushort Addr { get; set; }
        public ushort Len { get; set; }
        public string Name { get; set; }
        public DataType Datatype { get; set; }   
        
          
        public short  WritePDO(int value)
        {
            if(Datatype == DataType.UnSign)
            {
                return LTDMC.nmc_write_rxpdo_extra_uint(0, 2, Addr, Len,(uint)value);
            }
            else  
            {
                return LTDMC.nmc_write_rxpdo_extra(0, 2, Addr, Len,  value);
            }            
        }
        public short  ReadPDO(ref int value)
        {
            if (Datatype == DataType.UnSign)
            {
                uint val = (uint)value;
                short ret = LTDMC.nmc_read_rxpdo_extra_uint(0, 2, Addr, Len, ref val);
                value =(int)val;
                return ret;
            }
            else
            {
                return LTDMC.nmc_read_rxpdo_extra(0, 2, Addr, Len, ref value);
            }
 

        }
    }
 

    
    /// <summary>
    /// PDO的锁存工作模式
    /// </summary>
    public class Latch​Sensor_PDO
    {
        /// <summary>
        /// 类的使用方法
        /// </summary>
       /* private void demo()
        {
            Latch​Sensor_PDO trydemo = new LatchSensor_PDO("前梭车");
            trydemo.SetCurEncoderValue(12345);//设置当前点位数据
            trydemo.StartRun();  //清除所有锁存数据
            //电机运动
            List<int> v1 = new List<int>();
            List<int> v2 = new List<int>();
            int type = 0;
            switch (type)
            {
                case 0:
                    {
                        trydemo.ReadValue_AllEdge(0, ref v1, ref v2); // 读锁存器0数据
                        trydemo.ReadValue_AllEdge(1, ref v1, ref v2); // 读锁存器1数据
                        trydemo.ReadValue_AllEdge(2, ref v1, ref v2); // 读锁存器2数据
                        trydemo.ReadValue_AllEdge(3, ref v1, ref v2); // 读锁存器3数据
                        break;
                    }
                case 1:
                    {
                        trydemo.ReadValue_RiseEdge(0, ref v1); // 读锁存器0数据
                        trydemo.ReadValue_RiseEdge(1, ref v1); // 读锁存器1数据
                        trydemo.ReadValue_RiseEdge(2, ref v1); // 读锁存器2数据
                        trydemo.ReadValue_RiseEdge(3, ref v1); // 读锁存器3数据
                        break;
                    }
                case 2:
                    {
                        trydemo.ReadValue_FallEdge(0, ref v2); // 读锁存器0数据
                        trydemo.ReadValue_FallEdge(1, ref v2); // 读锁存器1数据
                        trydemo.ReadValue_FallEdge(2, ref v2); // 读锁存器2数据
                        trydemo.ReadValue_FallEdge(3, ref v2); // 读锁存器3数据
                        break;
                    }
            }
        } 
       */


        #region  
        //写入数据使用
        //编码器0对应  锁存器0 和 锁存器1
        //编码器1对应  锁存器2 和 锁存器3

        public PDO_Data Counter0Cmd     = new PDO_Data("编码器0模式", 19, 2, PDO_Data.DataType.UnSign);    //设置编码器0模式
        public PDO_Data Counter1Cmd     = new PDO_Data("编码器1模式", 19, 2, PDO_Data.DataType.UnSign);    //设置编码器1模式

        public PDO_Data CH0LatchCmd01   = new PDO_Data("锁存01模式", 19, 2, PDO_Data.DataType.UnSign);   //设置编码器0  锁存器0和1模式
        public PDO_Data CH1LatchCmd23   = new PDO_Data("锁存23模式", 19, 2, PDO_Data.DataType.UnSign);   //设置编码器1  锁存器2和3模式

        public PDO_Data Encoder0PresetVal = new PDO_Data("编码器0预置值", 19, 2, PDO_Data.DataType.Sign);
        public PDO_Data Encoder1PresetVal = new PDO_Data("编码器1预置值", 19, 2, PDO_Data.DataType.Sign);

        //读取数据使用
        public PDO_Data CH0_Latch0_Val_RiseEdge = new PDO_Data("锁存器0锁存上升沿编码器0值", 19, 2, PDO_Data.DataType.Sign);
        public PDO_Data CH0_Latch0_Val_FallEdge = new PDO_Data("锁存器0锁存下降沿编码器0值", 19, 2, PDO_Data.DataType.Sign);
        public PDO_Data CH0_Latch0_FIFO_Num     = new PDO_Data("锁存器0锁存数据量", 19, 2, PDO_Data.DataType.UnSign);

        public PDO_Data CH0_Latch1_Val_RiseEdge = new PDO_Data("锁存器1锁存上升沿编码器0值", 19, 2, PDO_Data.DataType.Sign);
        public PDO_Data CH0_Latch1_Val_FallEdge = new PDO_Data("锁存器1锁存下降沿编码器0值", 19, 2, PDO_Data.DataType.Sign);
        public PDO_Data CH0_Latch1_FIFO_Num     = new PDO_Data("锁存器1锁存数据量", 19, 2, PDO_Data.DataType.UnSign);

        public PDO_Data CH1_Latch2_Val_RiseEdge = new PDO_Data("锁存器2锁存上升沿编码器1值", 19, 2, PDO_Data.DataType.Sign);
        public PDO_Data CH1_Latch2_Val_FallEdge = new PDO_Data("锁存器2锁存下降沿编码器1值", 19, 2, PDO_Data.DataType.Sign);
        public PDO_Data CH1_Latch2_FIFO_Num     = new PDO_Data("锁存器2锁存数据量", 19, 2, PDO_Data.DataType.UnSign);

        public PDO_Data CH1_Latch3_Val_RiseEdge = new PDO_Data("锁存器3锁存上升沿编码器1值", 19, 2, PDO_Data.DataType.Sign);
        public PDO_Data CH1_Latch3_Val_FallEdge = new PDO_Data("锁存器3锁存下降沿编码器1值", 19, 2, PDO_Data.DataType.Sign);
        public PDO_Data CH1_Latch3_FIFO_Num     = new PDO_Data("锁存器2锁存数据量", 19, 2, PDO_Data.DataType.UnSign);

        #endregion
 
        public Latch​Sensor_PDO(string StationName)
        {
            #region======================这里是业务代码=============================
            if (StationName == "前梭车")
            {
                Counter0Cmd.SetAddr(1);
                Counter1Cmd.SetAddr(1);
                CH0LatchCmd01.SetAddr(1);
                CH1LatchCmd23.SetAddr(1);
                Encoder0PresetVal.SetAddr(1);
                Encoder1PresetVal.SetAddr(1);
                CH0_Latch0_Val_RiseEdge.SetAddr(1);
                CH0_Latch0_Val_FallEdge.SetAddr(1);
                CH0_Latch0_FIFO_Num.SetAddr(1);
                CH0_Latch1_Val_RiseEdge.SetAddr(1);
                CH0_Latch1_Val_FallEdge.SetAddr(1);
                CH0_Latch1_FIFO_Num.SetAddr(1);
                CH1_Latch2_Val_RiseEdge.SetAddr(1);
                CH1_Latch2_Val_FallEdge.SetAddr(1);
                CH1_Latch2_FIFO_Num.SetAddr(1);
                CH1_Latch3_Val_RiseEdge.SetAddr(1);
                CH1_Latch3_Val_FallEdge.SetAddr(1);
                CH1_Latch3_FIFO_Num.SetAddr(1);
            }
            else if (StationName == "后梭车")
            {
                Counter0Cmd.SetAddr(1);
                Counter1Cmd.SetAddr(1);
                CH0LatchCmd01.SetAddr(1);
                CH1LatchCmd23.SetAddr(1);
                Encoder0PresetVal.SetAddr(1);
                Encoder1PresetVal.SetAddr(1);
                CH0_Latch0_Val_RiseEdge.SetAddr(1);
                CH0_Latch0_Val_FallEdge.SetAddr(1);
                CH0_Latch0_FIFO_Num.SetAddr(1);
                CH0_Latch1_Val_RiseEdge.SetAddr(1);
                CH0_Latch1_Val_FallEdge.SetAddr(1);
                CH0_Latch1_FIFO_Num.SetAddr(1);
                CH1_Latch2_Val_RiseEdge.SetAddr(1);
                CH1_Latch2_Val_FallEdge.SetAddr(1);
                CH1_Latch2_FIFO_Num.SetAddr(1);
                CH1_Latch3_Val_RiseEdge.SetAddr(1);
                CH1_Latch3_Val_FallEdge.SetAddr(1);
                CH1_Latch3_FIFO_Num.SetAddr(1);
            }
            #endregion
            init();
        }
        private void init()
        {
            //        /*
            //         编码器  设置模式
            //         0：AB 相 1 倍频模式
            //         1：AB 相 2 倍频模式
            //         2：AB 相 4 倍频模式
            //         3：脉冲加方向模式
            //         4：CW/CCW 模式     
            //        */
            //        if (ID == 0)
            //        {
            //            LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3100, 0x01, 8, 2);
            //        }
            //        else if (ID == 1)
            //        {
            //            LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3101, 0x01, 8, 2);
            //        }
            int value = GetCmd_SetEncoder();
            //设置编码器0模式
            Counter0Cmd.WritePDO(value);
            //设置编码器1模式
            Counter1Cmd.WritePDO(value);
        }

        public Latch​Sensor_PDO()
        {
            init();
        }

        /// <summary>
        /// 设置锁存器 
        /// </summary>
        private void SetLatch()
        {
            int value = GetCmd_SetLatch();
            CH0LatchCmd01.WritePDO(value);
            CH1LatchCmd23.WritePDO(value);
        }


        public void SetCurEncoderValue(int curpos)
        {
            Encoder0PresetVal.WritePDO(curpos);
            Encoder1PresetVal.WritePDO(curpos);
        }

        public void StartRun()
        {
            SetLatch();
        }
        /// <summary>
        /// 读取锁存器结果  
        /// </summary>
        public void ReadValue_AllEdge(int ID, ref List<int> RiseEdgeList,  ref List<int> FallEdgeList) 
        {
            int num = 0;
            if (ID == 0)
            {
                CH0_Latch0_FIFO_Num.ReadPDO(ref num);
            }
            else if (ID == 1)
            {
                CH0_Latch1_FIFO_Num.ReadPDO(ref num);
            }
            else if (ID == 2)
            {
                CH1_Latch2_FIFO_Num.ReadPDO(ref num);
            }
            else if (ID == 3)
            {
                CH1_Latch3_FIFO_Num.ReadPDO(ref num);
            }

            List<int> result = new List<int>();
            for (int index = 0; index < num; index++)
            {
                int value = 0;
                if (ID == 0)
                {       
                   if(CH0_Latch0_Val_RiseEdge.ReadPDO(ref value)==0)
                    {
                        RiseEdgeList.Add(value);
                    }
                    if (CH0_Latch0_Val_FallEdge.ReadPDO(ref value) == 0)
                    {
                        FallEdgeList.Add(value);
                    }
                }
                else if (ID == 1)
                {
                    if (CH0_Latch1_Val_RiseEdge.ReadPDO(ref value) == 0)
                    {
                        RiseEdgeList.Add(value);
                    }
                    if (CH0_Latch1_Val_FallEdge.ReadPDO(ref value) == 0)
                    {
                        FallEdgeList.Add(value);
                    }
                }
                else if (ID == 2)
                {
                    if (CH1_Latch2_Val_RiseEdge.ReadPDO(ref value) == 0)
                    {
                        RiseEdgeList.Add(value);
                    }
                    if (CH1_Latch2_Val_FallEdge.ReadPDO(ref value) == 0)
                    {
                        FallEdgeList.Add(value);
                    }
                }
                else if (ID == 3)
                {
                    if (CH1_Latch3_Val_RiseEdge.ReadPDO(ref value) == 0)
                    {
                        RiseEdgeList.Add(value);
                    }
                    if (CH1_Latch3_Val_FallEdge.ReadPDO(ref value) == 0)
                    {
                        FallEdgeList.Add(value);
                    }
                }   
            }
        }
        public void ReadValue_RiseEdge(int ID, ref List<int> RiseEdgeList )
        {
            int num = 0;
            if (ID == 0)
            {
                CH0_Latch0_FIFO_Num.ReadPDO(ref num);
            }
            else if (ID == 1)
            {
                CH0_Latch1_FIFO_Num.ReadPDO(ref num);
            }
            else if (ID == 2)
            {
                CH1_Latch2_FIFO_Num.ReadPDO(ref num);
            }
            else if (ID == 3)
            {
                CH1_Latch3_FIFO_Num.ReadPDO(ref num);
            }

            List<int> result = new List<int>();
            for (int index = 0; index < num; index++)
            {
                int value = 0;
                if (ID == 0)
                {
                    if (CH0_Latch0_Val_RiseEdge.ReadPDO(ref value) == 0)
                    {
                        RiseEdgeList.Add(value);
                    }
        
                }
                else if (ID == 1)
                {
                    if (CH0_Latch1_Val_RiseEdge.ReadPDO(ref value) == 0)
                    {
                        RiseEdgeList.Add(value);
                    }
          
                }
                else if (ID == 2)
                {
                    if (CH1_Latch2_Val_RiseEdge.ReadPDO(ref value) == 0)
                    {
                        RiseEdgeList.Add(value);
                    }
              
                }
                else if (ID == 3)
                {
                    if (CH1_Latch3_Val_RiseEdge.ReadPDO(ref value) == 0)
                    {
                        RiseEdgeList.Add(value);
                    }
         
                }
            }
        }
        public void ReadValue_FallEdge(int ID , ref List<int> FallEdgeList)
        {
            int num = 0;
            if (ID == 0)
            {
                CH0_Latch0_FIFO_Num.ReadPDO(ref num);
            }
            else if (ID == 1)
            {
                CH0_Latch1_FIFO_Num.ReadPDO(ref num);
            }
            else if (ID == 2)
            {
                CH1_Latch2_FIFO_Num.ReadPDO(ref num);
            }
            else if (ID == 3)
            {
                CH1_Latch3_FIFO_Num.ReadPDO(ref num);
            }

            List<int> result = new List<int>();
            for (int index = 0; index < num; index++)
            {
                int value = 0;
                if (ID == 0)
                {
 
                    if (CH0_Latch0_Val_FallEdge.ReadPDO(ref value) == 0)
                    {
                        FallEdgeList.Add(value);
                    }
                }
                else if (ID == 1)
                {
   
                    if (CH0_Latch1_Val_FallEdge.ReadPDO(ref value) == 0)
                    {
                        FallEdgeList.Add(value);
                    }
                }
                else if (ID == 2)
                {
    
                    if (CH1_Latch2_Val_FallEdge.ReadPDO(ref value) == 0)
                    {
                        FallEdgeList.Add(value);
                    }
                }
                else if (ID == 3)
                {
                    if (CH1_Latch3_Val_FallEdge.ReadPDO(ref value) == 0)
                    {
                        FallEdgeList.Add(value);
                    }
                }
            }
        }


        public int GetCmd_SetEncoder()
        {
            bool bit0 =  true;    //  BIT0：编码器 0 内部预置触发  0->1 触发一次
            bool bit1 =  false;   //  BIT1：编码器 0 清零 0->1 清零一次
            bool bit2 =  true;    //  BIT2：编码器 0 计数使能  0：无效  1：使能
            bool bit3 =  false;   //  BIT3-4：外部预置逻辑 0：上升沿 1：下降沿 2：任意沿
            bool bit4 =  false;   //  BIT3-4：外部预置逻辑 0：上升沿 1：下降沿 2：任意沿
            bool bit5 =  false;   //  BIT5：Z 相预置使能 0：不使能 1：使能
            bool bit6 =  false;
            bool bit7 =  false;
            bool bit8 =  false;
            bool bit9 =  false;
            bool bit10 = false;
            bool bit11 = false;
            bool bit12 = false;
            bool bit13 = false;
            bool bit14 = false;
            bool bit15 = false;

            // 组合成 16 位（ushort）
            ushort combined = 0;

            if (bit0) combined |= (ushort)(1 << 0);  // Bit 0
            if (bit1) combined |= (ushort)(1 << 1);  // Bit 1
            if (bit2) combined |= (ushort)(1 << 2);  // Bit 2
            if (bit3) combined |= (ushort)(1 << 3);  // Bit 3
            if (bit4) combined |= (ushort)(1 << 4);  // Bit 4
            if (bit5) combined |= (ushort)(1 << 5);  // Bit 5
            if (bit6) combined |= (ushort)(1 << 6);  // Bit 6
            if (bit7) combined |= (ushort)(1 << 7);  // Bit 7
            if (bit8) combined |= (ushort)(1 << 8);  // Bit 8
            if (bit9) combined |= (ushort)(1 << 9);  // Bit 9
            if (bit10) combined |= (ushort)(1 << 10); // Bit 10
            if (bit11) combined |= (ushort)(1 << 11); // Bit 11
            if (bit12) combined |= (ushort)(1 << 12); // Bit 12
            if (bit13) combined |= (ushort)(1 << 13); // Bit 13
            if (bit14) combined |= (ushort)(1 << 14); // Bit 14
            if (bit15) combined |= (ushort)(1 << 15); // Bit 15

            return combined;
        }

        public int GetCmd_SetLatch()
        {
            bool bit0 = true;    // BIT0：    锁存器 0 模式  0：单次锁存  1：锁存连续锁存
            bool bit1 = false;   // BIT1-2：  锁存器 0 锁存逻辑 0：上升沿 IN0 状态 FALSE->TRUE  1：下降沿 IN0 状态 TRUE ->FALSE  2：任意沿锁存
            bool bit2 = false;   // BIT1-2：  锁存器 0 锁存逻辑 0：上升沿 IN0 状态 FALSE->TRUE  1：下降沿 IN0 状态 TRUE ->FALSE  2：任意沿锁存
            bool bit3 = true;   //  BIT3：    锁存器 0 清零  0->1 清除
            bool bit4 = true;   //  BIT4：    锁存器 0 使能  0：不使能 1：使能
            bool bit5 = true;    // BIT5：    锁存器 1 模式  0：单次锁存  1：锁存连续锁存 
            bool bit6 = false;   // BIT6-7：  锁存器 1 锁存逻辑   0：上升沿 IN1 状态 FALSE->TRUE   1：下降沿 IN1 状态 TRUE ->FALSE  2：任意沿锁存
            bool bit7 = false;   // BIT6-7：  锁存器 1 锁存逻辑   0：上升沿 IN1 状态 FALSE->TRUE   1：下降沿 IN1 状态 TRUE ->FALSE  2：任意沿锁存
            bool bit8 = true;   //  BIT8：    锁存器 1 清零   0->1 清除
            bool bit9 = true;   //  BIT9：    锁存器 1 使能  0：不使能  1：使能
            // 组合成 9 位（ushort）
            ushort combined = 0;

            if (bit0) combined |= (ushort)(1 << 0);  // Bit 0
            if (bit1) combined |= (ushort)(1 << 1);  // Bit 1
            if (bit2) combined |= (ushort)(1 << 2);  // Bit 2
            if (bit3) combined |= (ushort)(1 << 3);  // Bit 3
            if (bit4) combined |= (ushort)(1 << 4);  // Bit 4
            if (bit5) combined |= (ushort)(1 << 5);  // Bit 5
            if (bit6) combined |= (ushort)(1 << 6);  // Bit 6
            if (bit7) combined |= (ushort)(1 << 7);  // Bit 7
            if (bit8) combined |= (ushort)(1 << 8);  // Bit 8
            if (bit9) combined |= (ushort)(1 << 9);  // Bit 9

            return combined;
        }

    }

    /// <summary>
    /// SDO的锁存工作模式
    /// </summary>
     public class Latch​Sensor_SDO
     {
         public Latch​Sensor_SDO(ushort slaveid)
         {
             slaveID = slaveid;
             init();
         }
         /*
          编码器 0 预置逻辑
          0：上升沿
          1：下降沿
          2：任意沿
          */
     
         public enum TriggerType
         {
             RisingEdge,
             FallingEdge,
             BothEdges
         }
         public ushort slaveID { get; set; }
     
         public TriggerType triggerType { get; set; } = TriggerType.RisingEdge;
     
         /// <summary>
         /// 设置编码器  编码器有两个
         /// </summary>
         /// <param name="ID"></param>
         public void SetEncoder(int ID)
         {
             /*
              编码器  设置模式
              0：AB 相 1 倍频模式
              1：AB 相 2 倍频模式
              2：AB 相 4 倍频模式
              3：脉冲加方向模式
              4：CW/CCW 模式     
             */
             if (ID == 0)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3100, 0x01, 8, 2);
             }
             else if (ID == 1)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3101, 0x01, 8, 2);
             }
             /*
             编码器 使能
             0：不使能
             1：使能
             */
     
             if (ID == 0)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3100, 0x0A, 8, 1);
             }
             else if (ID == 1)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3101, 0x0A, 8, 1);
             }
             SetEncoder_TriggerType(ID, triggerType);
         }
     
     
         /// <summary>
         /// 锁存器有4个  
         /// </summary>
         /// <param name="ID">0 1 2 3</param>
         public void SetLatch(int ID)
         {
             //锁存器  设置连续锁存 ：0：单次锁存 1：连续锁存      
             if (ID == 0)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3102, 0x02, 8, 1);
             }
             else if (ID == 1)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3103, 0x02, 8, 1);
             }
             else if (ID == 2)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3104, 0x02, 8, 1);
             }
             else if (ID == 3)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3105, 0x02, 8, 1);
             }
     
     
             SetLatch_TriggerType(ID, triggerType);
     
     
     
     
         }
         /// <summary>
         /// 设置编码器上下升沿
         /// </summary>
         /// <param name="ID"></param>
         /// <param name="Type"></param>
         public void SetEncoder_TriggerType(int ID, TriggerType Type)
         {
             //设置上升沿下降沿
             /*
              编码器 0 预置逻辑
              0：上升沿
              1：下降沿
              2：任意沿
              */
             if (ID == 0)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3100, 0x0B, 8, (int)Type);
             }
             else if (ID == 1)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3101, 0x0B, 8, (int)Type);
             }
         }
     
         /// <summary>
         /// 设置锁存器上下升沿
         /// </summary>
         /// <param name="ID"></param>
         /// <param name="Type"></param>
         public void SetLatch_TriggerType(int ID, TriggerType Type)
         {
             /*
                        设置锁存器  锁存逻辑
                                  0：上升沿 IN0 状态 FALSE->TRUE
                                  1：下降沿 IN0 状态 TRUE ->FALSE
                                  2：任意沿锁存
            */
             if (ID == 0)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3102, 0x03, 8, (int)triggerType);
             }
             else if (ID == 1)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3103, 0x03, 8, (int)triggerType);
             }
             else if (ID == 2)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3104, 0x03, 8, (int)triggerType);
             }
             else if (ID == 3)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3105, 0x03, 8, (int)triggerType);
             }
         }
     
         /// <summary>
         /// 锁存清零
         /// </summary>
         /// <param name="ID"></param>
         public void ClearLatch(int ID)
         {
             //锁存器  设置清零
             if (ID == 0)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3102, 0x01, 8, 1);
                 Thread.Sleep(150);
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3102, 0x01, 8, 0);
             }
             else if (ID == 1)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3103, 0x01, 8, 1);
                 Thread.Sleep(150);
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3103, 0x01, 8, 0);
             }
             else if (ID == 2)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3104, 0x01, 8, 1);
                 Thread.Sleep(150);
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3104, 0x01, 8, 0);
             }
             else if (ID == 3)
             {
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3105, 0x01, 8, 1);
                 Thread.Sleep(150);
                 LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3105, 0x01, 8, 0);
             }
         }
     
         public void SetCurEncoderValue(int curpos)
         {
             int readValue = 0;
             if (0 == LTDMC.nmc_get_node_od(0, 2, slaveID, 0x3100, 0x0C, 32, ref readValue))
             {
                 if (readValue != curpos)
                 {//设置当前位置
                  //设置编码器0
                     LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3100, 0x0C, 32, curpos);
                     //设置编码器1
                     LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3101, 0x0C, 32, curpos);
     
                     LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3100, 0x03, 32, 1);
                     LTDMC.nmc_set_node_od(0, 2, slaveID, 0x3101, 0x03, 32, 1);
                 }
             }
         }
     
         public void init()
         {
             SetEncoder(0);
             SetEncoder(1);
             SetLatch(0);
             SetLatch(1);
             SetLatch(2);
             SetLatch(3);
     
         }
     
         public void StartRun()
         {
             ClearLatch(0);
             ClearLatch(1);
             ClearLatch(2);
             ClearLatch(3);
         }
     
         /// <summary>
         /// 读取锁存器结果
         /// </summary>
         public List<int> ReadValue(int ID)
         {
             //获取数据总数
             int num = 0;
             if (ID == 0)
             {
                 LTDMC.nmc_get_node_od(0, 2, slaveID, 0x6001, 0x05, 32, ref num);
             }
             else if (ID == 1)
             {
                 LTDMC.nmc_get_node_od(0, 2, slaveID, 0x6001, 0x0A, 32, ref num);
             }
             else if (ID == 2)
             {
                 LTDMC.nmc_get_node_od(0, 2, slaveID, 0x6002, 0x05, 32, ref num);
             }
             else if (ID == 3)
             {
                 LTDMC.nmc_get_node_od(0, 2, slaveID, 0x6002, 0x0A, 32, ref num);
             }
             List<int> RisingEdge_Value = new List<int>();
             List<int> FallingEdge_Value = new List<int>();
             List<int> BothEdge_Value = new List<int>();
     
             ushort[] readaddr = { 0x3102, 0x3103, 0x3104, 0x3105 };
             int data = 0;
             for (int p = 0; p < num; p++)
             {
                 if (triggerType == TriggerType.RisingEdge)
                 {
                     LTDMC.nmc_get_node_od(0, 2, slaveID, readaddr[ID], 0x04, 32, ref data);
                     RisingEdge_Value.Add(data);
                 }
                 else if (triggerType == TriggerType.FallingEdge)
                 {
                     LTDMC.nmc_get_node_od(0, 2, slaveID, readaddr[ID], 0x05, 32, ref data);
                     FallingEdge_Value.Add(data);
                 }
                 else if (triggerType == TriggerType.BothEdges)
                 {
                     LTDMC.nmc_get_node_od(0, 2, slaveID, readaddr[ID], 0x04, 32, ref data);
                     BothEdge_Value.Add(data);
                     LTDMC.nmc_get_node_od(0, 2, slaveID, readaddr[ID], 0x05, 32, ref data);
                     BothEdge_Value.Add(data);
                 }
             }
             if (triggerType == TriggerType.RisingEdge)
             {
                 return RisingEdge_Value;
             }
             else if (triggerType == TriggerType.FallingEdge)
             {
                 return FallingEdge_Value;
             }
             else if (triggerType == TriggerType.BothEdges)
             {
                 return BothEdge_Value;
             }
             else
             {
                 return new List<int>();
             }
     
         }
     
     
     
     
     }
}    
