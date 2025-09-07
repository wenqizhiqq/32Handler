using NMotionCtrl;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;

namespace HandlerData.GRR
{
    /// <summary>
    /// 物料
    /// </summary>
    public class Material_GRR
    {
        public int  Id { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public bool[,] IsChecked { get; set; }

        public string curChekcId = "";
        private short CheckRow;
        private short CheckCol;

        private VarInteface m_reg = VarInteface.GetInstance();

        public Material_GRR(int row, int column)
        {
            Row = row;
            Column = column;
            CheckRow = (short)m_reg.GetDValue("检测模组行数");
            CheckCol = (short)m_reg.GetDValue("检测模组列数");
            IsChecked = new bool[CheckRow, CheckCol];

        }
      
        public (short row ,short col) ? IsAllChecked()
        {
            for (short i = 0; i < CheckRow; i++)
            {
                for (short j = 0; j < CheckCol; j++)
                {
                    if (IsChecked[i,j] == false)
                    {
                        return (i, j);
                    }
                }
            }
            return null;
        }


        public bool isCheck_byID(short id)
        {
            short row = -1, Col = -1;
            if (NumToRowCol(id,ref row,ref Col))
            {
                return IsChecked[row, Col];
            }
            return true;
        }

        public bool NumToRowCol(short num, ref short row,  ref short col)
        {
            if (num < CheckRow * CheckCol)
            {
                row = (short)(num / CheckCol);
                col = (short)(num % CheckCol);
                if (row < 0 || row > CheckRow || col < 0 || col > CheckCol)
                    return false;
                return true;
            }
            else
                return false;
        }

        public void setCkecked(short row,short col)
        {
            short num = -1;
            RowColToNum(row,col ,ref num);
            Console.WriteLine($"物料{Id}  第 {num}通道已经检测");
            IsChecked[row, col] = true;
        }
        public bool RowColToNum(short row, short col, ref short num)
        {
            if (row < 0 || row >= CheckRow || col < 0 || col > CheckCol) return false;
            num = (short)(row * (CheckCol - 1) + col + row);
            if (num < 0 || num >= (CheckRow * CheckCol))
            {
                num = -1;
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// 吸嘴
    /// </summary>
    public class Nozzle_GRR
    {
        public string Id { get; set; }

        public Material_GRR HeldMaterial { get; set; } = null;

        public bool IsDisabled { get; set; } = false;

        public bool MaterialIsEmpty => HeldMaterial == null;
        public Nozzle_GRR() { }
        /// <summary>
        /// 取料
        /// </summary>
        /// <param name="material"></param>
        public void PickMaterial(Material_GRR material)
        {
           // Console.WriteLine($"吸嘴 {Id} 拾取物料 {material.Id}");
            HeldMaterial = material;
        }

        public Material_GRR PlaceMaterial()
        {
            var material = HeldMaterial;
            //Console.WriteLine($"吸嘴 {Id} 放置物料 {material.Id}");
            HeldMaterial = null;
            Thread.Sleep(200);
            return material;
        }
      
    }

    /// <summary>
    /// 吸嘴组
    /// </summary>
    public class NozzleArray_GRR
    {
        public short Rows { get; }
        public short Columns { get; }

        public Nozzle_GRR[,] nozzles;
        public TakeInfo_GRR takeInfo_GRR { get; set; }
        public NozzleArray_GRR(short rows, short columns)
        {
            Rows = rows;
            Columns = columns;
            nozzles = new Nozzle_GRR[rows, columns];
            takeInfo_GRR = new TakeInfo_GRR(rows, columns);
            InitializeNozzles();
        }
        private void InitializeNozzles()
        {
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    nozzles[row, col] = new Nozzle_GRR { Id = $"吸嘴_{row}_{col}" };
                }
            }
        }

        public (short row,short col)? findFirstEmptyNozzle()
        {
            for (short row = 0; row < Rows; row++) 
            {
                for (short col = 0; col < Columns; col++)
                {
                    if (nozzles[row,col].MaterialIsEmpty == true)
                    {
                        return (row, col);
                    }
                }
            }
            return null;
        }
        public (short row, short col)? findFirstHaveMaterialNozzle()
        {
            for (short row = 0; row < Rows; row++)
            {
                for (short col = 0; col < Columns; col++)
                {
                    if (nozzles[row, col].MaterialIsEmpty == false)
                    {
                        return (row, col);
                    }
                }
            }
            return null;
        }

        public short getNozzleMaterialCount()
        {
            short count = 0;
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    if (nozzles[i,j].HeldMaterial != null)
                    {
                        count++;
                    }
                }
            }
            return count;
        }
    } 

    public abstract class Tray_GRR
    {
        protected readonly Material_GRR[,] Material;
        public int Rows { get; }
        public int Columns { get; }
        public string Name { get; }

        public double _RowOffset { get; set; }
        public double _ColOffset { get; set; }
        public NPoint[,] nPoints { get; }
        protected VarInteface m_reg = VarInteface.GetInstance();

        public Tray_GRR(string name, int rows, int columns/*, NPoint pt1, NPoint pt2, NPoint pt3*/)
        {
            Name = name;
            Rows = rows;
            Columns = columns;
            Material = new Material_GRR[rows, columns];
            // 初始化所有位置
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    Material[row, col] = null;
                }
            }
        }
        public T TypeCopy<T>(T obj)
        {
            T newObj = Activator.CreateInstance<T>();
            var fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            foreach (var field in fields)
            {
                field.SetValue(newObj, field.GetValue(obj));
            }
            return newObj;
        }
        protected bool RowColToNum( short row, short col, ref short num)
        {
            if (row < 0 || row >= Rows || col < 0 || col > Columns) return false;
            num = (short)(row * (Columns - 1) + col + row);
            if (num < 0 || num >= (Rows * Columns))
            {
                num = -1;
                return false;
            }
            return true;
        }
        protected bool NumToRowCol(short num, ref short row, ref short col)
        {
            if (num < Rows * Columns)
            {
                row = (short)(num / Columns);
                col = (short)(num % Columns);
                if (row < 0 || row > Rows || col < 0 || col > Columns)
                    return false;
                return true;
            }
            else
                return false;
        }
        public virtual bool TrayIsEmpty()
        {
            short count = 0;
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    if (Material[i, j] != null)
                    {
                        count++;
                    }
                }
            }
            return count == 0;
        }
      
        /// <summary>
        /// 找到第一个有料的穴位
        /// </summary>
        /// <returns></returns>
        protected (short row, short col)? FindFirstMaterialPos()
        {
            for (short row = 0; row < Rows; row++)
            {
                for (short col = 0; col < Columns; col++)
                {
                    if (Material[row, col] != null)
                    {
                        return (row, col);
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// 找到第一个无料的穴位
        /// </summary>
        /// <returns></returns>
        protected (short row, short col)? FindFirstEmptylPos()
        {
            for (short row = 0; row < Rows; row++)
            {
                for (short col = 0; col < Columns; col++)
                {
                    if (Material[row, col] == null)
                    {
                        return (row, col);
                    }
                }
            }
            return null;
        }
        protected abstract void InitEnablePos(string enablePos);
        public abstract bool TakeMaterial(NozzleArray_GRR nozzleArray_GRR);

        public abstract bool PutMaterial(NozzleArray_GRR nozzleArray_GRR);
    }
    /// <summary>
    /// 料盘
    /// </summary>
    public class LoadingTray : Tray_GRR
    {
        public short _TrayNozzleOffset = 3;
        public List<short> _IsHavePos  = new List<short>();
        public double MaterialNum { get; set; }
        public LoadingTray(double MaterialNum,string enablePos , int rows, int columns) : base("上料盘", rows, columns)
        {
            this.MaterialNum = MaterialNum;          
            InitMaterialStatus();
            InitEnablePos(enablePos);
        }
        private void InitMaterialStatus()
        {
            short count = 0;
            short row = -1,col = -1;
            for (short  i = 0; i < MaterialNum; i++)
            {
               if( NumToRowCol(i, ref row, ref col))
               {
                    Material[row, col] = new Material_GRR(row, col);
                    Material[row, col].Id = count++;
                }
            }
           
        }
        public override bool TrayIsEmpty()
        {
            return FindFirstMaterialPos(0,0) == null;
        }
        /// <summary>
        /// 初始化物料  设置物料 屏蔽检测的穴位 状态已检测
        /// </summary>
        /// <param name="enablePos"></param>
        protected override void InitEnablePos(string enablePos)
        {
            string str = enablePos;
            string[] strings = str.Split( ',');

            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    if (Material[row,col] != null)
                    {
                        foreach (var item in strings)
                        {
                            short num   = Convert.ToInt16(item);
                            short checkRow = Convert.ToInt16(num / Material[row, col].IsChecked.GetLength(1));
                            short checkCol = Convert.ToInt16(num % Material[row, col].IsChecked.GetLength(1));

                            Material[row, col].IsChecked[checkRow, checkCol] = true;//设置屏蔽的穴位已检测
                        }
                    }
                }
            }

        }
        public override bool TakeMaterial(NozzleArray_GRR nozzleArray_GRR)
        {
            short NozzleTakeRow, NozzleTakeCol; // 第一个空吸嘴位置
            nozzleArray_GRR.takeInfo_GRR.ResetAll();
            var nozzlePos = nozzleArray_GRR.findFirstEmptyNozzle();
            if (nozzlePos.HasValue)
            {
                short row, col; //第一个有料位置
                var productPosition = FindFirstMaterialPos();
                if (productPosition.HasValue)
                {
                    (row, col) = productPosition.Value;
                    productPosition = FindFirstMaterialPos(row, col);
                    if (productPosition.HasValue)
                    {
                        (row, col) = productPosition.Value;
                        (NozzleTakeRow, NozzleTakeCol) = nozzlePos.Value;
                        nozzleArray_GRR.takeInfo_GRR.m_Row = row;
                        for (short trayCol = col, nozzleCol = NozzleTakeCol; trayCol < Columns && nozzleCol < nozzleArray_GRR.Columns; nozzleCol++, trayCol++)
                        {
                            if (nozzleArray_GRR.nozzles[NozzleTakeRow, nozzleCol].IsDisabled == false &&
                                nozzleArray_GRR.nozzles[NozzleTakeRow, nozzleCol].MaterialIsEmpty == true &&
                                Material[row, trayCol] != null &&
                                Material[row, trayCol].IsAllChecked() != null
                                )
                            {
                                // 这里会存在料取不完的情况，就是：假设最后一个料要检测的通道都被前面已经取的物料占了，那这个料就不会取了，没有它的检测位置了 怎么解？
                                // 会不会存在 后面始终最后一个料检测不了，最后单独检测它 ？还要验证
                                for (short a = 0; a < 16; a++) //为什么是16？因为检测盘是16个，对应16个检测通道  
                                {
                                    if (!Material[row, trayCol].isCheck_byID(a) && _IsHavePos.Contains(a) == false)
                                    {

                                        _IsHavePos.Add(a);
                                        if (nozzleArray_GRR.takeInfo_GRR.m_Col == -1)
                                        {
                                            nozzleArray_GRR.takeInfo_GRR.m_Col = trayCol;
                                        }
                                        nozzleArray_GRR.takeInfo_GRR.m_takeStatus[NozzleTakeRow, nozzleCol] = true;
                                        Material[row, trayCol].curChekcId = a.ToString();
                                        Console.WriteLine($"物料 {Material[row, trayCol].Id} 检测 {a}通道  ");
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                nozzleArray_GRR.takeInfo_GRR.m_takeStatus[NozzleTakeRow, nozzleCol] = false;
                            }
                        }
                        double trayRowOffset = m_reg.GetDValue("取料料盘行间距");
                        double trayColOffset = m_reg.GetDValue("取料料盘列间距");
                        m_reg.SetDValue("上料取料Y方向补偿", NozzleTakeCol * trayColOffset);
                        m_reg.SetDValue("上料取料X方向补偿", NozzleTakeRow * _TrayNozzleOffset * trayRowOffset); //正 负 要根据X Y 的方向来定，相对于这个来说，XY只会往一个方向偏移
                        return !nozzleArray_GRR.takeInfo_GRR.IsEmpty();
                    }
                    return false;
                }
               
            }
            return false;//吸嘴满料
        }
        /// <summary>
        /// 找第一个有料的位置
        /// </summary>
        /// <returns></returns>
        private (short row,short col)? FindFirstMaterialPos(short row,short col)
        {
            for (short startRow = row; startRow < Rows; startRow++)
            {
                col = startRow == row ? col : (short)0;
                for (short startCol = col; startCol < Columns; startCol++)
                {
                    if (Material[startRow, startCol] != null)
                    {
                        if ( Material[startRow, startCol].IsAllChecked() != null)
                        {
                            for (short a = 0; a < 16; a++) //为什么是16？因为检测盘是16个，对应16个检测通道  
                            {
                                if (!Material[startRow, startCol].isCheck_byID(a) && _IsHavePos.Contains(a) == false)
                                {
                                    return (startRow, startCol);
                                   
                                }
                            }
                        }
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// 找第一个无料的位置
        /// </summary>
        /// <returns></returns>
        private (short row, short col)? FindFirstEmptyPos()
        {
            for (short i = 0; i < Rows; i++)
            {
                for (short j = 0; j < Columns; j++)
                {
                    if (Material[i, j] == null)
                    {
                        if ( Material[i, j] == null)
                        {
                            return (i, j);
                        }
                    }
                }
            }
            return null;
        }
        public void setMaterialStatus_Take(NozzleArray_GRR nozzleArray_GRR)
        {
            short trayRow = nozzleArray_GRR.takeInfo_GRR.m_Row;
            short nozzleStartRow, nozzleStartCol;
            var nozzlePos = nozzleArray_GRR.takeInfo_GRR.findFirstTruePos();
            if (nozzlePos.HasValue)
            {
                (nozzleStartRow, nozzleStartCol) = nozzlePos.Value;
                short trayCol = nozzleArray_GRR.takeInfo_GRR.m_Col;
                for (short nozzleCol = nozzleStartCol; nozzleCol < nozzleArray_GRR.Columns; nozzleCol++, trayCol++)
                {
                    if (nozzleArray_GRR.takeInfo_GRR.m_takeStatus[nozzleStartRow, nozzleCol] == true) //
                    {
                        //Material[trayRow, trayCol].setCkecked(trayRow, trayCol);//设置物料当前通道已经检测过了
                        nozzleArray_GRR.nozzles[nozzleStartRow, nozzleCol].PickMaterial(Material[trayRow, trayCol]);
                        Console.WriteLine($"{Name} 第{trayRow} 行 第{trayCol}列 物料 {Material[trayRow, trayCol].Id} 被吸嘴 {nozzleArray_GRR.nozzles[nozzleStartRow, nozzleCol].Id} 取走 ");
                        Material[trayRow, trayCol] = null;
                       
                    }
                }
            }

            //try
            //{
            //    for (short nozzleRow = 0; nozzleRow < nozzleArray_GRR.takeInfo_GRR.m_takeStatus.GetLength(0); nozzleRow++)
            //    {
            //        setMaterialStatus_Take_OneRow(nozzleRow,nozzleArray_GRR); //只有一个循环生效，因为是按行取得
            //    }
            //}
            //catch (Exception)
            //{
            //    MessageBox.Show("设置料盘状态出错,请联系开发人员");
            //}
        }
        public override bool PutMaterial(NozzleArray_GRR nozzleArray_GRR)
        {
            return PutMaterial_Row(nozzleArray_GRR);
        }
        public  bool PutMaterial_One(NozzleArray_GRR nozzleArray_GRR)
        {

            nozzleArray_GRR.takeInfo_GRR.ResetAll();
            short nozzleRow, nozzleCol, trayRow, trayCol;
            var nozzlePos = nozzleArray_GRR.findFirstHaveMaterialNozzle();
            var trayPos = FindFirstEmptyPos();
            if (nozzlePos.HasValue && trayPos.HasValue)
            {
                (nozzleRow, nozzleCol) = nozzlePos.Value;
                (trayRow, trayCol) = trayPos.Value;












                nozzleArray_GRR.takeInfo_GRR.m_Row = trayRow;
                nozzleArray_GRR.takeInfo_GRR.m_Col = trayCol;

                for (short trayStartCol = trayCol, nozzleStartCol = nozzleCol; trayStartCol < Columns && nozzleStartCol < nozzleArray_GRR.Columns; nozzleStartCol++, trayStartCol++)
                {
                    if (nozzleArray_GRR.nozzles[nozzleRow, nozzleStartCol].IsDisabled == false &&
                        nozzleArray_GRR.nozzles[nozzleRow, nozzleStartCol].HeldMaterial != null &&
                        Material[trayRow, trayStartCol] == null
                        )
                    {
                        nozzleArray_GRR.takeInfo_GRR.m_takeStatus[nozzleRow, nozzleStartCol] = true;
                    }
                    else
                    {
                        nozzleArray_GRR.takeInfo_GRR.m_takeStatus[nozzleRow, nozzleStartCol] = false;
                    }
                }

                double trayRowOffset = m_reg.GetDValue("取料料盘行间距");
                double trayColOffset = m_reg.GetDValue("取料料盘列间距");
                m_reg.SetDValue("下料取料Y方向补偿", nozzleCol * trayColOffset);
                m_reg.SetDValue("下料取料X方向补偿", nozzleRow * _TrayNozzleOffset * trayRowOffset);//正 负 要根据X Y 的方向来定，相对于这个来说，XY只会往一个方向偏移
                return true;
            }
            return false;
        }
        public bool PutMaterial_Row(NozzleArray_GRR nozzleArray_GRR)
        {
            /*按行取放存在问题：如果是第二行吸嘴取第一行，那第一吸嘴就会超出料盘的范围，现在的方式是：直接在取放的时候计算偏移，让第一个吸嘴取料盘外；并无法记录第一个吸嘴的位置，
             * 导致根据取放料结果设置料盘状态的时候，失败
             * 解决对策：该底层，取放料信息始终记录第一个吸嘴去的位置，哪怕超出料盘范围，走料盘点判断：哪怕超出料盘范围也要计算偏移走点
             * 
             */
            nozzleArray_GRR.takeInfo_GRR.ResetAll();
            short nozzleRow, nozzleCol, trayRow, trayCol;
            var nozzlePos = nozzleArray_GRR.findFirstHaveMaterialNozzle();
            var trayPos = FindFirstEmptyPos();
            if (nozzlePos.HasValue && trayPos.HasValue)
            {
                (nozzleRow, nozzleCol) = nozzlePos.Value;
                (trayRow, trayCol) = trayPos.Value;

                nozzleArray_GRR.takeInfo_GRR.m_Row = trayRow;
                nozzleArray_GRR.takeInfo_GRR.m_Col = trayCol;

                for (short trayStartCol = trayCol, nozzleStartCol = nozzleCol; trayStartCol < Columns && nozzleStartCol < nozzleArray_GRR.Columns; nozzleStartCol++, trayStartCol++)
                {
                    if (nozzleArray_GRR.nozzles[nozzleRow, nozzleStartCol].IsDisabled == false &&
                        nozzleArray_GRR.nozzles[nozzleRow, nozzleStartCol].HeldMaterial != null &&
                        Material[trayRow, trayStartCol] == null
                        )
                    {
                        nozzleArray_GRR.takeInfo_GRR.m_takeStatus[nozzleRow, nozzleStartCol] = true;
                    }
                    else
                    {
                        nozzleArray_GRR.takeInfo_GRR.m_takeStatus[nozzleRow, nozzleStartCol] = false;
                    }
                }

                double trayRowOffset = m_reg.GetDValue("取料料盘行间距");
                double trayColOffset = m_reg.GetDValue("取料料盘列间距");
                m_reg.SetDValue("下料取料Y方向补偿", nozzleCol * trayColOffset);
                m_reg.SetDValue("下料取料X方向补偿", nozzleRow * _TrayNozzleOffset * trayRowOffset);//正 负 要根据X Y 的方向来定，相对于这个来说，XY只会往一个方向偏移
                return true;
            }
            return false;
        }
        public void setMaterialStatus_Put(NozzleArray_GRR nozzleArray_GRR)
        {
            short trayRow = nozzleArray_GRR.takeInfo_GRR.m_Row;
            short nozzleRow = -1, nozzleCol = -1;
            var nozzlePos = nozzleArray_GRR.takeInfo_GRR.findFirstTruePos();
            if (nozzlePos.HasValue)
            {
                (nozzleRow, nozzleCol) = nozzlePos.Value;
                for (short trayCol = nozzleArray_GRR.takeInfo_GRR.m_Col, nozzleStatrCol = nozzleCol; trayCol < Columns && nozzleStatrCol < nozzleArray_GRR.Columns; nozzleStatrCol++, trayCol++)
                {
                    if (nozzleArray_GRR.takeInfo_GRR.m_takeStatus[nozzleRow, nozzleStatrCol] == true &&
                        nozzleArray_GRR.nozzles[nozzleRow, nozzleStatrCol].HeldMaterial != null &&
                        Material[trayRow, trayCol] == null
                        )
                    {
                        Material[trayRow, trayCol] = nozzleArray_GRR.nozzles[nozzleRow, nozzleStatrCol].PlaceMaterial();
                        Console.WriteLine($"{Name} 第{trayRow} 行 第{trayCol}列 吸嘴 {nozzleArray_GRR.nozzles[nozzleRow, nozzleCol].Id} 放下 物料 {Material[trayRow, trayCol].Id}  ");
                    }
                }
            }
         

            /*
            try
            {
                for (short nozzleRow = 0; nozzleRow < nozzleArray_GRR.takeInfo_GRR.m_takeStatus.GetLength(0); nozzleRow++)
                {
                    setMaterialStatus_Put_OneRow(nozzleRow, nozzleArray_GRR); //只有一个循环生效，因为是按行取得
                }
            }
            catch (Exception)
            {
                MessageBox.Show("设置料盘状态出错,请联系开发人员");
            }*/
        }
        public bool MaterialIsAllChecked()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    if (Material[i,j] != null)
                    {
                        for (int a = 0; a < Material[i, j].IsChecked.GetLength(0); a++)
                        {
                            for (int b = 0; b < Material[i, j].IsChecked.GetLength(1); b++)
                            {
                                if(Material[i, j].IsChecked[a, b] == false)
                                {
                                    return false;
                                }
                            }
                        }
                    }

                }
            }

            return true;
        }

    }

    public class TakeInfo_GRR
    {
        public short m_Row { get; set; }//取料行号
        public short m_Col { get; set; }//取料列号

        public bool[,] m_takeStatus;
        public TakeInfo_GRR(short row,short col)
        {
            m_takeStatus = new bool[row, col];
        }

        public void ResetAll()
        {
            m_Row = -1;
            m_Col = -1;
            for (int i = 0; i < m_takeStatus.GetLength(0); i++)
            {
                for(int j = 0; j< m_takeStatus.GetLength(1);j++)
                {
                    m_takeStatus[i,j] = false;
                }
            }
        }
        /// <summary>
        ///  吸嘴是否为空
        /// </summary>
        /// <returns></returns>
        public bool IsEmpty()
        {
            for (int i = 0; i < m_takeStatus.GetLength(0); i++)
            {
                for (int j = 0; j < m_takeStatus.GetLength(1); j++)
                {
                    if (m_takeStatus[i, j] == true) return false;
                }
            }
            return true;
        }
        /// <summary>
        /// 找到一个True的位置
        /// </summary>
        /// <returns></returns>
        public (short row, short col)? findFirstTruePos()
        {
            for (short i = 0; i < m_takeStatus.GetLength(0); i++)
            {
                for (short j = 0; j < m_takeStatus.GetLength(1); j++)
                {
                    if (m_takeStatus[i, j] == true) return (i, j);
                }
            }
            return null;
        }
    }


    /// <summary>
    /// 上料小车
    /// </summary>
    public class CarryTray : Tray_GRR
    {
        private bool[,] _TrayEnablePos;
        public CarryTray(string name, string enablePos, int rows, int columns/*, NPoint pt1, NPoint pt2, NPoint pt3*/) : base(name, rows, columns/*, pt1, pt2, pt3*/)
        {
            _TrayEnablePos  = new bool[rows, columns];
            InitEnablePos(enablePos);
        }
        /// <summary>
        /// 初始化穴位禁用
        /// </summary>
        /// <param name="enablePos"></param>
        protected override void InitEnablePos(string enablePos)
        {
            string[] enablePoss = enablePos.Split(',');

            foreach (var pos in enablePoss)
            {
                short row = -1, col = -1;
                NumToRowCol(Convert.ToInt16(pos),ref row, ref col);
                _TrayEnablePos[row, col] = true;
            }
        }
        /// <summary>
        /// 料盘是否已满
        /// </summary>
        /// <returns></returns>
        public  bool TrayIsFull()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    if (Material[i, j] == null &&  _TrayEnablePos[i,j] == false)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        /// <summary>
        /// 放料接口
        /// </summary>
        /// <param name="nozzleArray_GRR"></param>
        /// <returns></returns>
        public override bool PutMaterial(NozzleArray_GRR nozzleArray_GRR)
        {
            nozzleArray_GRR.takeInfo_GRR.ResetAll();
            var firstMaterialPos = nozzleArray_GRR.findFirstHaveMaterialNozzle();
            if (firstMaterialPos.HasValue)
            {
                (short nozzleRow, short NozzleCol) = firstMaterialPos.Value;
                short trayRow = -1, trayCol = -1;
                if (NumToRowCol(Convert.ToInt16(nozzleArray_GRR.nozzles[nozzleRow, NozzleCol].HeldMaterial.curChekcId), ref trayRow, ref trayCol))
                {
                    if (Material[trayRow, trayCol] == null)
                    {
                        nozzleArray_GRR.takeInfo_GRR.m_Row = trayRow;
                        nozzleArray_GRR.takeInfo_GRR.m_Col = trayCol;
                        nozzleArray_GRR.takeInfo_GRR.m_takeStatus[nozzleRow, NozzleCol] = true;

                        double trayRowOffset = m_reg.GetDValue("取料料盘行间距");
                        double trayColOffset = m_reg.GetDValue("取料料盘列间距");
                        m_reg.SetDValue("上料取料Y方向补偿", NozzleCol * trayColOffset);
                        m_reg.SetDValue("上料取料X方向补偿", nozzleRow * trayRowOffset);
                        return true;
                    }
                }
            }
            return false;
        }
        /// <summary>
        /// 放料设置状态 单方，所以只能有一个 True
        /// </summary>
        /// <param name="nozzleArray"></param>
        public void setTrayMaterialStatus_ByNozzleArray_Put(NozzleArray_GRR nozzleArray)
        {
            for (int i = 0; i< nozzleArray.Rows;i++ )
            {
                for (int j = 0; j < nozzleArray.Columns; j++)
                {
                    if (nozzleArray.takeInfo_GRR.m_takeStatus[i,j] == true) //
                    {
                        Material[nozzleArray.takeInfo_GRR.m_Row, nozzleArray.takeInfo_GRR.m_Col] = nozzleArray.nozzles[i, j].PlaceMaterial();
                        Console.WriteLine($"{Name} 第{nozzleArray.takeInfo_GRR.m_Row} 行 第{nozzleArray.takeInfo_GRR.m_Col}列 吸嘴 {nozzleArray.nozzles[i, j].Id} 放下 物料 {Material[nozzleArray.takeInfo_GRR.m_Row, nozzleArray.takeInfo_GRR.m_Col].Id}  ");


                    }
                }
            }
        }
        /// <summary>
        /// 取料设置状态
        /// </summary>
        /// <param name="nozzleArray"></param>
        public void setTrayMaterialStatus_ByNozzleArray_Take(NozzleArray_GRR nozzleArray)
        {
            short trayRow = nozzleArray.takeInfo_GRR.m_Row;
            short trayCol = nozzleArray.takeInfo_GRR.m_Col;
            for (short nozzleRow = 0; nozzleRow < nozzleArray.Rows; nozzleRow++)
            {
                for (short nozzleCol = 0; nozzleCol < nozzleArray.Columns; nozzleCol++)
                {
                    if (nozzleArray.takeInfo_GRR.m_takeStatus[nozzleRow, nozzleCol] == true) //
                    {
                        Material[trayRow, trayCol].setCkecked(trayRow, trayCol);//设置物料当前通道已经检测过了
                        Material[trayRow, trayCol].curChekcId = "-1";
                        nozzleArray.nozzles[nozzleRow, nozzleCol].PickMaterial(Material[trayRow, trayCol]);
                        Console.WriteLine($"{Name} 第{trayRow} 行 第{trayCol}列 物料 {Material[trayRow, trayCol].Id} 被吸嘴 {nozzleArray.nozzles[nozzleRow, nozzleCol].Id} 取走 ");
                        Material[trayRow, trayCol] = null;

                    }
                }
            }
        }
        /// <summary>
        /// 取料接口
        /// </summary>
        /// <param name="nozzleArray_GRR"></param>
        /// <returns></returns>
        public override bool TakeMaterial(NozzleArray_GRR nozzleArray_GRR)
        {
            nozzleArray_GRR.takeInfo_GRR.ResetAll();
            short NozzleTakeRow, NozzleTakeCol; // 第一个空吸嘴位置
            var nozzlePos = nozzleArray_GRR.findFirstEmptyNozzle();
            if (nozzlePos.HasValue)
            {
                (NozzleTakeRow, NozzleTakeCol) = nozzlePos.Value;
                short trayRow, trayCol;
                var MaterialPos = FindFirstMaterialPos();
                if (MaterialPos.HasValue)
                {
                    (trayRow, trayCol) = MaterialPos.Value;

                    nozzleArray_GRR.takeInfo_GRR.m_Row = trayRow;
                    nozzleArray_GRR.takeInfo_GRR.m_Col = trayCol;
                    nozzleArray_GRR.takeInfo_GRR.m_takeStatus[NozzleTakeRow, NozzleTakeCol] = true;
                    double trayRowOffset = m_reg.GetDValue("取料料盘行间距");
                    double trayColOffset = m_reg.GetDValue("取料料盘列间距");
                    m_reg.SetDValue("上料取料Y方向补偿", NozzleTakeCol * trayColOffset);
                    m_reg.SetDValue("上料取料X方向补偿", NozzleTakeRow * trayRowOffset);
                    return true;
                }
            }
            return false;
        }
    }

}
