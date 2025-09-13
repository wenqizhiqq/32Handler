using csLTDMC;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MachineSensor.锁存
{
    //public class PDO_Data
    //{
    //    public PDO_Data(int ID,string Name) {
    //        id = ID; 
    //        name = Name;          
    //    }

    //   public int id { get; set; }
    //   public string name { get; set; }
    //}

    //public class Latch​Sensor
    //{
    //    //public PDO_Data pdo_Data = new PDO_Data()


    //    public Latch​Sensor()
    //    {
    //        SetEncoder(0);
    //        SetEncoder(1);
    //    }

    //    /// <summary>
    //    /// 设置编码器  编码器有两个
    //    /// </summary>
    //    /// <param name="ID"></param>
    //    public void SetEncoder(int ID)
    //    {
    //        int value = GetCmd_SetEncoder();
    //        if (ID == 0)
    //        {//设置编码器0
    //            LTDMC.nmc_write_rxpdo_extra(0, 2, 1, 16, value);
    //        }

    //        else if (ID == 1)
    //        {//设置编码器1
    //            LTDMC.nmc_write_rxpdo_extra(0, 2, 2, 16, value);
    //        }
    //    }
    //    /// <summary>
    //    /// 设置锁存器 
    //    /// </summary>
    //    public void SetLatch()
    //    {
    //        int value = GetCmd_SetLatch();
    //        LTDMC.nmc_write_rxpdo_extra(0, 2, 3, 16, value);
    //    }


    //    public void SetCurEncoderValue(int curpos)
    //    {
    //        LTDMC.nmc_write_rxpdo_extra(0, 2, 4, 32, curpos);
    //    }

    //    public void StartRun()
    //    {
    //        SetLatch();
    //    }

    //    /// <summary>
    //    /// 读取锁存器结果
    //    /// </summary>
    //    public List<int> ReadValue(int ID)
    //    {
    //        int num = 0;
    //        if (ID == 0)
    //        {
    //            LTDMC.nmc_read_rxpdo_extra(0, 2, 4, 16,ref num);
    //        }
    //        else if (ID == 1)
    //        {
    //            LTDMC.nmc_read_rxpdo_extra(0, 2, 4, 16, ref num);
    //        }
    //        else if (ID == 2)
    //        {
    //            LTDMC.nmc_read_txpdo_extra_uint(0, 2, 4, 16, ref num);
    //        }
    //        else if (ID == 3)
    //        {
    //            LTDMC.nmc_read_txpdo_extra_uint(0, 2, 4, 16, ref num);
    //        }
    //        List<int> result=new List<int>();
    //        for (int index=0; index< num; index++)
    //        {
    //            int ret =0;
    //           if( 0==LTDMC.nmc_read_rxpdo_extra(0, 2, 4, 16, ref ret))
    //            {
    //                result.Add(ret);
    //            }
    //        }
    //    }


    //    public int GetCmd_SetEncoder()
    //    {
    //        bool bit0 = true;    //  BIT0：编码器 0 内部预置触发  0->1 触发一次
    //        bool bit1 = false;   //  BIT1：编码器 0 清零 0->1 清零一次
    //        bool bit2 = true;    //  BIT2：编码器 0 计数使能  0：无效  1：使能
    //        bool bit3 = false;   //  BIT3-4：外部预置逻辑 0：上升沿 1：下降沿 2：任意沿
    //        bool bit4 = false;   //  BIT3-4：外部预置逻辑 0：上升沿 1：下降沿 2：任意沿
    //        bool bit5 = false;   //  BIT5：Z 相预置使能 0：不使能 1：使能
    //        bool bit6 = false;
    //        bool bit7 = false;
    //        bool bit8 = false;
    //        bool bit9 = false;
    //        bool bit10 = false;
    //        bool bit11 = false;
    //        bool bit12 = false;
    //        bool bit13 = false;
    //        bool bit14 = false;
    //        bool bit15 = false;

    //        // 组合成 16 位（ushort）
    //        ushort combined = 0;

    //        if (bit0) combined |= (ushort)(1 << 0);  // Bit 0
    //        if (bit1) combined |= (ushort)(1 << 1);  // Bit 1
    //        if (bit2) combined |= (ushort)(1 << 2);  // Bit 2
    //        if (bit3) combined |= (ushort)(1 << 3);  // Bit 3
    //        if (bit4) combined |= (ushort)(1 << 4);  // Bit 4
    //        if (bit5) combined |= (ushort)(1 << 5);  // Bit 5
    //        if (bit6) combined |= (ushort)(1 << 6);  // Bit 6
    //        if (bit7) combined |= (ushort)(1 << 7);  // Bit 7
    //        if (bit8) combined |= (ushort)(1 << 8);  // Bit 8
    //        if (bit9) combined |= (ushort)(1 << 9);  // Bit 9
    //        if (bit10) combined |= (ushort)(1 << 10); // Bit 10
    //        if (bit11) combined |= (ushort)(1 << 11); // Bit 11
    //        if (bit12) combined |= (ushort)(1 << 12); // Bit 12
    //        if (bit13) combined |= (ushort)(1 << 13); // Bit 13
    //        if (bit14) combined |= (ushort)(1 << 14); // Bit 14
    //        if (bit15) combined |= (ushort)(1 << 15); // Bit 15

    //        return combined;
    //    }

    //    public int GetCmd_SetLatch()
    //    {
    //        bool bit0 = true;    //  BIT0：锁存器 0 模式  0：单次锁存  1：锁存连续锁存
    //        bool bit1 = false;   //  BIT1-2：锁存器 0 锁存逻辑 0：上升沿 IN0 状态 FALSE->TRUE  1：下降沿 IN0 状态 TRUE ->FALSE  2：任意沿锁存
    //        bool bit2 = false;   //  BIT1-2：锁存器 0 锁存逻辑 0：上升沿 IN0 状态 FALSE->TRUE  1：下降沿 IN0 状态 TRUE ->FALSE  2：任意沿锁存
    //        bool bit3 = true;   //  BIT3：锁存器 0 清零  0->1 清除
    //        bool bit4 = true;   //  BIT4：锁存器 0 使能  0：不使能 1：使能
    //        bool bit5 = true;    //  BIT5： 锁存器 1 模式  0：单次锁存  1：锁存连续锁存 
    //        bool bit6 = false;   //  BIT6-7：锁存器 1 锁存逻辑   0：上升沿 IN1 状态 FALSE->TRUE   1：下降沿 IN1 状态 TRUE ->FALSE  2：任意沿锁存
    //        bool bit7 = false;   //  BIT6-7：锁存器 1 锁存逻辑   0：上升沿 IN1 状态 FALSE->TRUE   1：下降沿 IN1 状态 TRUE ->FALSE  2：任意沿锁存
    //        bool bit8 = true;   //  BIT8：锁存器 1 清零   0->1 清除
    //        bool bit9 = true;   //  BIT9：锁存器 1 使能  0：不使能  1：使能
    //        // 组合成 9 位（ushort）
    //        ushort combined = 0;

    //        if (bit0) combined |= (ushort)(1 << 0);  // Bit 0
    //        if (bit1) combined |= (ushort)(1 << 1);  // Bit 1
    //        if (bit2) combined |= (ushort)(1 << 2);  // Bit 2
    //        if (bit3) combined |= (ushort)(1 << 3);  // Bit 3
    //        if (bit4) combined |= (ushort)(1 << 4);  // Bit 4
    //        if (bit5) combined |= (ushort)(1 << 5);  // Bit 5
    //        if (bit6) combined |= (ushort)(1 << 6);  // Bit 6
    //        if (bit7) combined |= (ushort)(1 << 7);  // Bit 7
    //        if (bit8) combined |= (ushort)(1 << 8);  // Bit 8
    //        if (bit9) combined |= (ushort)(1 << 9);  // Bit 9

    //        return combined;
    //    }

    //}


    public class Latch​Sensor
    {
        public Latch​Sensor(ushort slaveid)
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
