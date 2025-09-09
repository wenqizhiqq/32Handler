using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;
using HandlerDB;
using HandlerLog;
using IMC100APIDLL_2;
using NMotionCtrl;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace HandlerData.Trays
{

   /// <summary>
   /// 所有料盘基类  
   /// </summary>
    public abstract class AbstractTray
    {
        /// <summary>
        /// 监控物料状态/个数 改变订阅事件
        /// </summary>
        public event Action _MaterialsChanged;
        /// <summary>
        /// 料盘名称
        /// </summary>
        public string _TrayName { get; private set; }
        /// <summary>
        /// 行数
        /// </summary>
        public short _Row { get; private set; }
        /// <summary>
        /// 列数
        /// </summary>
        public short _Col { get; private set; }
        /// <summary>
        /// 行间距
        /// </summary>
        public double _RowOffset { get; protected set; }
        /// <summary>
        /// 列间距
        /// </summary>
        public double _ColOffset { get; protected set; }
        /// <summary>
        /// 物料
        /// </summary>
        public Material[,] _Materials { get; private set; }
        /// <summary>
        /// 与吸嘴行偏差
        /// </summary>
        protected short _TrayNozzleRowOffset { get; set; }
        /// <summary>
        /// 与吸嘴行偏差
        /// </summary>
        protected short _TrayNozzleColOffset { get;  set; }
        /// <summary>
        /// 取放料类型
        /// </summary>
        protected TakeMaterialsType _CurTakePutMaterialType { get; set; }
        /// <summary>
        /// 盘穴位禁用情况 禁用为 true
        /// 
        /// </summary>
        public bool[,] _TrayDisabledStatus { get; protected set; }
        /// <summary>
        /// 变量
        /// </summary>
        protected VarInteface m_reg = VarInteface.GetInstance();
        /// <summary>
        /// 工站
        /// </summary>
        protected MotionCtrl _Motion = MotionCtrl.GetInstance();
        /// <summary>
        /// 保存物料信息
        /// </summary>
        private SafeMaterialStorage _Storage;
        private readonly string _StorageDirectory ="D:\\MaterialTrayData\\";
        public AbstractTray() { }
        ~AbstractTray()
        {
            _Storage?.Dispose();
        }
        public void SetParameter(string TrayName, short row, short col, short TrayNozzleRowOffset = 1)
        {
            _Row = row;
            _Col = col;
            _TrayName = TrayName;
            _TrayNozzleRowOffset = TrayNozzleRowOffset;
            _Materials = new Material[_Row, _Col];
            _TrayDisabledStatus = new bool[row, col];
            InitTrayDisabledStatus();
            InitPointParam();
        }
        /// <summary>
        /// 初始化点位函数
        /// 思路：所有料盘有五个点，一个基点  其他四个点为四个角点：根据用户设置的：起点xy偏移和基准点计算
        /// 料盘左上第一个点位，再根据行间距 列间距 行数 列数 算出四个角点，用于上层走料盘点;
        /// 命名：_TrayName_基点 _TrayName_左上 ...
        /// </summary>
        protected abstract void InitPointParam();
       
        /// <summary>
        /// 初始化穴位禁用情况 需要初始化穴位禁用情况的，重写此函数
        /// </summary>
        protected virtual void InitTrayDisabledStatus()
        {
        }
        /// <summary>
        /// 取料
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        public abstract bool TakeMaterial(NozzleArray nozzleArray);
        /// <summary>
        /// 自动切换其他取料方法
        /// </summary>
        /// <param name="type"></param>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected bool AutoSwitchTakeMaterials(TakeMaterialsType type, NozzleArray nozzleArray)
        {
            TakeMaterialsType initialType = type;
            _CurTakePutMaterialType = type;
            if (TryTakeMaterial(type, nozzleArray))
            {
                return true;
            }
            HLog.Instance.WriteLog_MaterialInfo("原有取料方法失败，自动切换取料方法");
            List<TakeMaterialsType> alternativeTypes = Enum.GetValues(typeof(TakeMaterialsType)).Cast<TakeMaterialsType>().ToList();
            foreach (var item in alternativeTypes)
            {
                if (item == initialType) continue;
                if (TryTakeMaterial(item, nozzleArray))
                {
                    _CurTakePutMaterialType = item;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 根据取料类型获取取料数据
        /// </summary>
        /// <param name="type"></param>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        private bool TryTakeMaterial(TakeMaterialsType type, NozzleArray nozzleArray)
        {
            nozzleArray.ResetAll();
            switch (type)
            {
                case TakeMaterialsType.Optimal:
                    return TakeMaterials_Optimal(nozzleArray);
                case TakeMaterialsType.Row:
                    return TakeMaterials_Row(nozzleArray);
                case TakeMaterialsType.Single:
                    return TakeMaterials_One(nozzleArray);
                default:
                    return false;
            }
        }

        /// <summary>
        /// 放料
        /// </summary>
        /// <param name="nozzleArray_GRR"></param>
        /// <returns></returns>
        public abstract bool PutMaterial(NozzleArray nozzleArray);
        /// <summary>
        /// 自动切换其他放料方法
        /// </summary>
        /// <param name="type"></param>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected bool AutoSwitchPutMaterials(TakeMaterialsType type, NozzleArray nozzleArray)
        {
            TakeMaterialsType initialType = type;
            _CurTakePutMaterialType = type;
            if (TryPutMaterial(type, nozzleArray))
            {
                return true;
            }
            HLog.Instance.WriteLog_MaterialInfo("原有放料方法失败，自动切换取料方法");
            List<TakeMaterialsType> alternativeTypes = Enum.GetValues(typeof(TakeMaterialsType)).Cast<TakeMaterialsType>().ToList();
            foreach (var item in alternativeTypes)
            {
                if (item == initialType) continue;
                if (TryPutMaterial(item, nozzleArray)) 
                {
                    _CurTakePutMaterialType = item;
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 根据放料类型获取放料数据
        /// </summary>
        /// <param name="type"></param>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        private bool TryPutMaterial(TakeMaterialsType type, NozzleArray nozzleArray)
        {
            nozzleArray.ResetAll();
            switch (type)
            {
                case TakeMaterialsType.Optimal:
                    return PutMaterials_Optimal(nozzleArray);
                case TakeMaterialsType.Row:
                    return PutMaterials_Row(nozzleArray);
                case TakeMaterialsType.Single:
                    return PutMaterials_One(nozzleArray);
                default:
                    return false;
            }
        }
        /// <summary>
        /// 要设置取放料物料携带信息的，和更新数据到数据库的 重写这个函数
        /// </summary>
        /// <param name="material"></param>
        /// <param name="isTake"></param>
        protected virtual void SetMaterialCarryInfo(Material material, bool isTake)
        {
            return;
        }
        /// <summary>
        /// 行号 列号 转编号
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <returns></returns>
        public short RowColToNum(short row, short col)
        {
            short num;
            if (row < 0 || row >= _Row || col < 0 || col > _Col) return -1;
            num = (short)(row * (_Col - 1) + col + row);
            if (num < 0 || num >= (_Row * _Col))
            {
                return -1;
            }
            return num;
        }
        /// <summary>
        /// 编号转行号列号
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public (short row, short col)? NumToRowCol(short num)
        {
            short row, col;
            if (num < _Row * _Col)
            {
                row = (short)(num / _Col);
                col = (short)(num % _Col);
                if (row < 0 || row > _Row || col < 0 || col > _Row) 
                    return null;
                return (row, col);
            }
            else
                return null;
        }
       /// <summary>
       /// 物料信息传递
       /// </summary>
       /// <param name="materials"></param>
        public void MaterialConvey(Material[,] materials)
        {
            Material[,] info = (Material[,])materials.Clone();
            for (short row = 0; row < materials.GetLength(0); row++)
            {
                for (short col = 0; col < materials.GetLength(1); col++)
                {
                    SetTrayMaterialStatus(row, col, info[row, col]);
                }
            }
        }
        /// <summary>
        /// 第一个产品位置
        /// </summary>
        /// <returns></returns>
        protected virtual (short row, short col)? FindFirstMaterialPos()
        {
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    if (_Materials[row, col] != null)
                    {
                        return (row, col);
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// 第一个空穴位置
        /// </summary>
        /// <returns></returns>
        protected (short row, short col)? FindFirstEmptyPos()
        {
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    if (_Materials[row, col] == null && _TrayDisabledStatus[row,col]  == false)
                    {
                        return (row, col);
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// 是否满料 
        /// </summary>
        /// <returns>满 true</returns>
        public bool TrayIsFull()
        {
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    if(_Materials[row, col] == null && _TrayDisabledStatus[row,col] == false)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        /// <summary>
        /// 料盘是否为空
        /// </summary>
        /// <returns> 空 true</returns>
        public bool TrayIsEmpty()
        {
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    if (_Materials[row, col] != null)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        /// <summary>
        /// 设置料盘所有物料状态  true有物料
        /// </summary>
        /// <param name="status"></param>
        public void SetTryAllMaterialStatus(bool status)
        {
            if (status == false)
            {
                _Materials = new Material[_Row, _Col];
                _Storage.UpdateAllMaterials(_Materials);
                OnMaterialsChanged();
            }
            else
            {
                for (short row = 0; row < _Row; row++)
                {
                    for (short col = 0; col < _Col; col++)
                    {
                        SetTrayMaterialStatus(row, col, status);
                    }
                }
            }
        }
        /// <summary>
        /// 设置料盘穴位有无产品 true有产品
        /// </summary>
        /// <param name="row">行号</param>
        /// <param name="col">列好</param>
        /// <param name="status">true有产品，false 无产品</param>
        /// <param name="NoticeUI">是否通知刷新UI</param>
        /// <returns></returns>
        public bool SetTrayMaterialStatus(short row, short col, bool status,bool NoticeUI = true)
        {
            if (row < 0 || row >= _Row || col < 0 || col >= _Col)  return false;
            if (status)
            {
                Material material = new Material();
                material._MaterialInfo._InLoadTrayId = RowColToNum(row, col);
                SetTrayMaterialStatus(row, col, material, NoticeUI);
            }
            else
            {
                SetTrayMaterialStatus(row, col, null, NoticeUI);
            }
            return true;
        }
        /// <summary>
        /// 所有设置物料都用这个接口 便于控制UI刷新
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="material"></param>
        /// <param name="NoticeUI">是否通知刷新UI</param>
        /// <returns></returns>
        protected bool SetTrayMaterialStatus(short row, short col, Material material, bool NoticeUI = true)
        {
            if (row < 0 || row >= _Row || col < 0 || col >= _Col) return false;
            _Materials[row, col] = material;
            _Storage.UpdateMaterial(row, col, material);
            if (NoticeUI == true)
            {
                OnMaterialsChanged();
            }
            return true;
        }
     
        /// <summary>
        /// 单放
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected virtual bool PutMaterials_One(NozzleArray nozzleArray)
        {
            try
            {
                short NozzleRow, NozzleCol, trayRow, trayCol;
                var nozzlePos = nozzleArray.FindFirstHaveMaterialNozzle();
                var MaterialPos = FindFirstEmptyPos();
                if (nozzlePos.HasValue && MaterialPos.HasValue)
                {
                    (NozzleRow, NozzleCol) = nozzlePos.Value;
                    (trayRow, trayCol) = MaterialPos.Value;
                    nozzleArray._TakePutMaterialsInfo._Row = trayRow;
                    nozzleArray._TakePutMaterialsInfo._Col = trayCol;
                    nozzleArray._TakePutMaterialsInfo._OperationCount++;
                    nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleRow, NozzleCol] = true;
                    CalculateRowColumnOffset(nozzleArray._IsLoad, NozzleRow, NozzleCol);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  PutMaterials_One 异常", ex);
                return false;
            }
        }
        /// <summary>
        /// 按行放
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected virtual bool PutMaterials_Row(NozzleArray nozzleArray)
        {
            try
            {
                short NozzleStartRow, NozzleStartCol, trayStartRow, TrayStartCol;
                var nozzlePos = nozzleArray.FindFirstHaveMaterialNozzle();
                var MaterialPos = FindFirstEmptyPos();
                if (nozzlePos.HasValue && MaterialPos.HasValue)
                {
                    (NozzleStartRow, NozzleStartCol) = nozzlePos.Value;
                    (trayStartRow, TrayStartCol) = MaterialPos.Value;
                    nozzleArray._TakePutMaterialsInfo._Row = trayStartRow;
                    nozzleArray._TakePutMaterialsInfo._Col = TrayStartCol;
                    for (short trayCol = TrayStartCol, nozzleCol = NozzleStartCol; trayCol < _Col && nozzleCol < nozzleArray._Col; nozzleCol++, trayCol++)
                    {
                        if ((nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._IsDisabled == false) &&
                            (nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._Material != null) &&
                            (_Materials[trayStartRow, trayCol] == null)) 
                        {
                            nozzleArray._TakePutMaterialsInfo._OperationCount++;
                            nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleStartRow, nozzleCol] = true;
                        }
                        else
                        {
                            nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleStartRow, nozzleCol] = false;
                        }
                    }
                    CalculateRowColumnOffset(nozzleArray._IsLoad, NozzleStartRow, NozzleStartCol);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  PutMaterials_Row 异常", ex);
                return false;
            }
        }
        /// <summary>
        /// 最优放
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected virtual bool PutMaterials_Optimal(NozzleArray nozzleArray)
        {
            try
            {
                short count = 0;
                bool[,] nozzleTakeStatus = (bool[,])nozzleArray._TakePutMaterialsInfo._OperationNozzleMark.Clone();
                for (short row = 0; row < _Row; row++)
                {
                    for (short col = 0; col < _Col - nozzleArray._Nozzles.GetLength(1)+1; col++) 
                    {
                        short num = FindMaxMaterialsPut(row, col, nozzleArray, ref nozzleTakeStatus);
                        if (num > count)
                        {
                            count = num;
                            nozzleArray._TakePutMaterialsInfo._Row = row;
                            nozzleArray._TakePutMaterialsInfo._Col = col;
                            nozzleArray._TakePutMaterialsInfo._OperationCount = num;
                            nozzleArray._TakePutMaterialsInfo._OperationNozzleMark = (bool[,])nozzleTakeStatus.Clone();
                        }
                    }
                }
                return count != 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  PutMaterials_Optimal 异常", ex);
                return false;
            }
        }
        /// <summary>
        /// 单取
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected virtual bool TakeMaterials_One(NozzleArray nozzleArray)
        {
            try
            {
                short NozzleRow, NozzleCol, trayRow, trayCol;
                var nozzlePos = nozzleArray.FindFirstEmptyNozzle();//第一个空吸嘴
                var MaterialPos = FindFirstMaterialPos();
                if (nozzlePos.HasValue && MaterialPos.HasValue)
                {
                    (NozzleRow, NozzleCol) = nozzlePos.Value;
                    (trayRow, trayCol) = MaterialPos.Value;
                    nozzleArray._TakePutMaterialsInfo._Row = trayRow;
                    nozzleArray._TakePutMaterialsInfo._Col = trayCol;
                    nozzleArray._TakePutMaterialsInfo._OperationCount++;
                    nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleRow, NozzleCol] = true;
                    CalculateRowColumnOffset(nozzleArray._IsLoad, NozzleRow, NozzleCol);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  TakeMaterials_One 异常", ex);
                return false;
            }
        }
        /// <summary>
        /// 按行取
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected virtual bool TakeMaterials_Row(NozzleArray nozzleArray)
        {
            try
            {
                short NozzleStartRow, NozzleStartCol, trayStartRow, TrayStartCol;
                var nozzlePos = nozzleArray.FindFirstEmptyNozzle();//第一个空吸嘴
                var MaterialPos = FindFirstMaterialPos();
                if (nozzlePos.HasValue && MaterialPos.HasValue)
                {
                    (NozzleStartRow, NozzleStartCol) = nozzlePos.Value;
                    (trayStartRow, TrayStartCol) = MaterialPos.Value;
                    nozzleArray._TakePutMaterialsInfo._Row = trayStartRow;

                    for (short trayCol = TrayStartCol, nozzleCol = NozzleStartCol; trayCol < _Col && nozzleCol < nozzleArray._Col; nozzleCol++, trayCol++)
                    {
                        if ((nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._IsDisabled == false) && // 吸嘴启用
                            (nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._Material == null) && // 吸嘴启用
                            (_Materials[trayStartRow, trayCol] != null)) //料盘有料
                        {
                            nozzleArray._TakePutMaterialsInfo._Col = nozzleArray._TakePutMaterialsInfo._Col == -1 ? trayCol : nozzleArray._TakePutMaterialsInfo._Col;
                            nozzleArray._TakePutMaterialsInfo._OperationCount++;
                            nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleStartRow, nozzleCol] = true;
                        }
                        else
                        {
                            nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleStartRow, nozzleCol] = false;
                        }
                    }
                    CalculateRowColumnOffset(nozzleArray._IsLoad, NozzleStartRow, NozzleStartCol);
                    CheckTakeCount(nozzleArray);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  TakeMaterials_Row 异常", ex);
                return false;
            }
        }
        /// <summary>
        /// 最优放料
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected virtual bool TakeMaterials_Optimal(NozzleArray nozzleArray)
        {
            try
            {
                short count = 0;
                bool[,] nozzleTakeStatus = (bool[,])nozzleArray._TakePutMaterialsInfo._OperationNozzleMark.Clone();
                for (short row = 0; row < _Row; row++)
                {
                    for (short col = 0; col < _Col - nozzleArray._Nozzles.GetLength(1)+1; col++) 
                    {
                        short num;
                        num = FindMaxMaterialsTake(row, col, nozzleArray, ref nozzleTakeStatus);
                        if (num > count)
                        {
                            count = num;
                            nozzleArray._TakePutMaterialsInfo._Row = row;
                            nozzleArray._TakePutMaterialsInfo._Col = col;
                            nozzleArray._TakePutMaterialsInfo._OperationCount = num;
                            nozzleArray._TakePutMaterialsInfo._OperationNozzleMark = (bool[,])nozzleTakeStatus.Clone();
                        }
                    }
                }
                CheckTakeCount(nozzleArray);
                return count != 0;
            }
            catch (Exception ex) 
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  TakeMaterials_Optimal 异常", ex); 
                return false;
            }
        }
        /// <summary>
        /// 根据吸嘴数据 设置放料状态
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        public virtual bool SetTrayMaterialStatus_Put(NozzleArray nozzleArray)
        {
            switch (_CurTakePutMaterialType)
            {
                case TakeMaterialsType.Optimal: return SetTrayMaterialStatus_Put_Optimal(nozzleArray);
                case TakeMaterialsType.Row: return SetTrayMaterialStatus_Put_Row(nozzleArray);
                case TakeMaterialsType.Single: return SetTrayMaterialStatus_Put_One(nozzleArray);
            }
            return false;
        }

        protected virtual bool SetTrayMaterialStatus_Put_One(NozzleArray nozzleArray)
        {
            try
            {
                short NozzleRow, NozzleCol, trayRow, trayCol;
                var nozzlePos = nozzleArray.FindFirstHaveMaterialNozzle();
                if (nozzlePos.HasValue)
                {
                    (NozzleRow, NozzleCol) = nozzlePos.Value;
                    trayRow = nozzleArray._TakePutMaterialsInfo._Row;
                    trayCol = nozzleArray._TakePutMaterialsInfo._Col;
                    Material material = nozzleArray.PlaceMaterial(NozzleRow, NozzleCol);
                    SetMaterialCarryInfo(material, false);
                    SetTrayMaterialStatus(trayRow, trayCol, material);
                    HLog.Instance.WriteLog_MaterialInfo($"{_TrayName}  物料 {_Materials[trayRow, trayCol]._MaterialInfo._InLoadTrayId} Sn:{_Materials[trayRow, trayCol]._MaterialInfo._Sn} 被吸嘴 {nozzleArray._Nozzles[NozzleRow, NozzleCol]._Name} 放在 第{trayRow} 行 第{trayCol}列 ");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  SetTrayMaterialStatus_Put_One 出现异常", ex);
                return false;
            }
        }

        protected virtual bool SetTrayMaterialStatus_Put_Row(NozzleArray nozzleArray)
        {
            try
            {
                short NozzleStartRow, NozzleStartCol, trayStartRow, TrayStartCol;
                trayStartRow = nozzleArray._TakePutMaterialsInfo._Row;
                TrayStartCol = nozzleArray._TakePutMaterialsInfo._Col;
                var nozzlePos = nozzleArray.FindFirstHaveMaterialNozzle();//第一个空吸嘴
                if (nozzlePos.HasValue)
                {
                    (NozzleStartRow, NozzleStartCol) = nozzlePos.Value;
                    for (short nozzleCol = NozzleStartCol; nozzleCol < nozzleArray._Col && TrayStartCol < _Col; nozzleCol++, TrayStartCol++) 
                    {
                        if (nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleStartRow, nozzleCol] == true)
                        {
                            Material material = nozzleArray.PlaceMaterial(NozzleStartRow, nozzleCol);
                            SetMaterialCarryInfo(material, false);
                            SetTrayMaterialStatus(trayStartRow, TrayStartCol, material);
                            HLog.Instance.WriteLog_MaterialInfo($"{_TrayName}   物料 {_Materials[trayStartRow, TrayStartCol]._MaterialInfo._InLoadTrayId} " +
                                                                $"Sn:{_Materials[trayStartRow, TrayStartCol]._MaterialInfo._Sn} " +
                                                                $"被吸嘴 {nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._Name} " +
                                                                $"放在 第{trayStartRow} 行 第{TrayStartCol}列 ");
                            return true;
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  SetTrayMaterialStatus_Put_Row 设置料盘状态出错,请联系开发人员", ex);
                return false;
            }
        }

        private bool SetTrayMaterialStatus_Put_Optimal(NozzleArray nozzleArray)
        {
            try
            {
                string name = _TrayName;
                short trayRow, trayCol;
                trayRow = nozzleArray._TakePutMaterialsInfo._Row;
                for (short nozzleRow = 0; nozzleRow < nozzleArray._TakePutMaterialsInfo._OperationNozzleMark.GetLength(0) && trayRow < _Row; nozzleRow++, trayRow += _TrayNozzleRowOffset) 
                {
                    trayCol = nozzleArray._TakePutMaterialsInfo._Col;
                    for (short nozzleCol = 0; nozzleCol < nozzleArray._TakePutMaterialsInfo._OperationNozzleMark.GetLength(1) && trayCol < _Col; nozzleCol++, trayCol += _TrayNozzleColOffset) 
                    {
                        if (nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[nozzleRow, nozzleCol] == true)
                        {
                            Material material = nozzleArray.PlaceMaterial(nozzleRow, nozzleCol);
                            SetMaterialCarryInfo(material, false);
                            SetTrayMaterialStatus(trayRow, trayCol, material);
                            HLog.Instance.WriteLog_MaterialInfo($"{_TrayName}  物料 {_Materials[trayRow, trayCol]._MaterialInfo._InLoadTrayId} " +
                                                                $"Sn:{_Materials[trayRow, trayCol]._MaterialInfo._Sn} " +
                                                                $"被吸嘴 {nozzleArray._Nozzles[nozzleRow, nozzleCol]._Name} " +
                                                                $"放在 第{trayRow} 行 第{trayCol}列 ");
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  SetTrayMaterialStatus_Put_Optimal 设置料盘状态出错,请联系开发人员", ex);
                return false;
            }
        }

        /// <summary>
        /// 根据吸嘴数据 设置取料状态
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        public bool SetTrayMaterialStatus_Take(NozzleArray nozzleArray, bool[,] sensorCheckStatus)
        {
            switch (_CurTakePutMaterialType)
            {
                case TakeMaterialsType.Optimal: return SetTrayMaterialStatus_Take_Optimal(nozzleArray, sensorCheckStatus);
                case TakeMaterialsType.Row: return SetTrayMaterialStatus_Take_Row(nozzleArray, sensorCheckStatus);
                case TakeMaterialsType.Single: return SetTrayMaterialStatus_Take_One(nozzleArray, sensorCheckStatus);
            }
            return false;
        }
        /// <summary>
        /// 单个取料设置状态
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected virtual bool SetTrayMaterialStatus_Take_One(NozzleArray nozzleArray, bool[,] sensorCheckStatus)
        {
            try
            {
                short NozzleRow, NozzleCol, trayRow, trayCol;
                bool hasSensorCheck = sensorCheckStatus != null;
                var nozzlePos = nozzleArray.FindFirstEmptyNozzle();//第一个空吸嘴
                if (nozzlePos.HasValue)
                {
                    (NozzleRow, NozzleCol) = nozzlePos.Value;
                    trayRow = nozzleArray._TakePutMaterialsInfo._Row;
                    trayCol = nozzleArray._TakePutMaterialsInfo._Col;
                    if (nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleRow, NozzleCol] == false)
                        return false;

                    if (hasSensorCheck == true)
                    {
                        if (sensorCheckStatus[NozzleRow, NozzleCol] == true)
                        {
                            SetMaterialCarryInfo(_Materials[trayRow, trayCol], true);
                            nozzleArray.PickMaterial(NozzleRow, NozzleCol, _Materials[trayRow, trayCol]);
                            HLog.Instance.WriteLog_MaterialInfo($"{_TrayName} 第{trayRow} 行 第{trayCol}列 " +
                                                                $"物料 {_Materials[trayRow, trayCol]._MaterialInfo._InLoadTrayId} " +
                                                                $"Sn:{_Materials[trayRow, trayCol]._MaterialInfo._Sn} " +
                                                                $"被吸嘴 {nozzleArray._Nozzles[NozzleRow, NozzleCol]._Name} 取走 ");
                        }
                        else
                        {
                            HLog.Instance.WriteLog_MaterialInfo($"{_TrayName} 第{trayRow} 行 第{trayCol}列 " +
                                                                $"物料 {_Materials[trayRow, trayCol]._MaterialInfo._InLoadTrayId} " +
                                                                $"Sn:{_Materials[trayRow, trayCol]._MaterialInfo._Sn} " +
                                                                $"被吸嘴 {nozzleArray._Nozzles[NozzleRow, NozzleCol]._Name} 取料失败，设置为无料 ");
                        }
                    }
                    else
                    {
                        SetMaterialCarryInfo(_Materials[trayRow, trayCol], true);
                        nozzleArray.PickMaterial(NozzleRow, NozzleCol, _Materials[trayRow, trayCol]);
                        HLog.Instance.WriteLog_MaterialInfo($"{_TrayName} 第{trayRow} 行 第{trayCol}列 " +
                                                            $"物料 {_Materials[trayRow, trayCol]._MaterialInfo._InLoadTrayId} " +
                                                            $"Sn:{_Materials[trayRow, trayCol]._MaterialInfo._Sn} " +
                                                            $"被吸嘴 {nozzleArray._Nozzles[NozzleRow, NozzleCol]._Name} 取走 ");
                        SetTrayMaterialStatus(trayRow, trayCol, null);
                    }
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  SetTrayMaterialStatus_Take_One 设置料盘状态出错,请联系开发人员", ex);
                return false;
            }
        }
        /// <summary>
        /// 按行取料设置状态
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected virtual bool SetTrayMaterialStatus_Take_Row(NozzleArray nozzleArray, bool[,] sensorCheckStatus)
        {
            try
            {
                short NozzleStartRow, NozzleStartCol, trayStartRow, TrayStartCol;
                bool hasSensorCheck = sensorCheckStatus != null;
                trayStartRow = nozzleArray._TakePutMaterialsInfo._Row;
                TrayStartCol = nozzleArray._TakePutMaterialsInfo._Col;
                var nozzlePos = nozzleArray.FindFirstEmptyNozzle();
                if (nozzlePos.HasValue)
                {
                    (NozzleStartRow, NozzleStartCol) = nozzlePos.Value;
                    for (short nozzleCol = NozzleStartCol; nozzleCol < nozzleArray._Col && TrayStartCol < _Col; nozzleCol++, TrayStartCol++) 
                    {
                        if (nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleStartRow, nozzleCol] == false)
                            continue;
                        if (hasSensorCheck == true)
                        {
                            if (sensorCheckStatus[NozzleStartRow, nozzleCol] == true)
                            {
                                SetMaterialCarryInfo(_Materials[trayStartRow, TrayStartCol], true);
                                nozzleArray.PickMaterial(NozzleStartRow, nozzleCol, _Materials[trayStartRow, TrayStartCol]);
                                HLog.Instance.WriteLog_MaterialInfo($"{_TrayName} 第{trayStartRow} 行 " +
                                                                    $"第{TrayStartCol}列 物料 {_Materials[trayStartRow, TrayStartCol]._MaterialInfo._InLoadTrayId} " +
                                                                    $"Sn:{_Materials[trayStartRow, TrayStartCol]._MaterialInfo._Sn} " +
                                                                    $"被吸嘴 {nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._Name} 取走 ");
                            }
                            else
                            {
                                HLog.Instance.WriteLog_MaterialInfo($"{_TrayName} 第{trayStartRow} 行 " +
                                                                    $"第{TrayStartCol}列 物料 {_Materials[trayStartRow, TrayStartCol]._MaterialInfo._InLoadTrayId} " +
                                                                    $"Sn:{_Materials[trayStartRow, TrayStartCol]._MaterialInfo._Sn} " +
                                                                    $"被吸嘴 {nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._Name} 取料失败，设置为无料");
                            }
                        }
                        else
                        {
                            SetMaterialCarryInfo(_Materials[trayStartRow, TrayStartCol], true);
                            nozzleArray.PickMaterial(NozzleStartRow, nozzleCol, _Materials[trayStartRow, TrayStartCol]);
                            HLog.Instance.WriteLog_MaterialInfo($"{_TrayName} 第{trayStartRow} 行 " +
                                                                $"第{TrayStartCol}列 物料 {_Materials[trayStartRow, TrayStartCol]._MaterialInfo._InLoadTrayId} " +
                                                                $"Sn:{_Materials[trayStartRow, TrayStartCol]._MaterialInfo._Sn} " +
                                                                $"被吸嘴 {nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._Name} 取走 ");
                        }
                        SetTrayMaterialStatus(trayStartRow, TrayStartCol, null);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  SetTrayMaterialStatus_Take_Row 设置料盘状态出错,请联系开发人员", ex);
                return false;
            }
        }
        /// <summary>
        /// 最优取料设置状态
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected virtual bool SetTrayMaterialStatus_Take_Optimal(NozzleArray nozzleArray, bool[,] sensorCheckStatus)
        {
            try
            {
                short trayRow, trayCol;
                bool hasSensorCheck = sensorCheckStatus != null;
                trayRow = nozzleArray._TakePutMaterialsInfo._Row;
                for (short nozzleRow = 0; nozzleRow < nozzleArray._TakePutMaterialsInfo._OperationNozzleMark.GetLength(0)&& trayRow<_Row; nozzleRow++, trayRow += _TrayNozzleRowOffset)
                {
                    trayCol = nozzleArray._TakePutMaterialsInfo._Col;
                    for (short nozzleCol = 0; nozzleCol < nozzleArray._TakePutMaterialsInfo._OperationNozzleMark.GetLength(1) && trayCol < _Col; nozzleCol++, trayCol += _TrayNozzleColOffset) 
                    {
                        if (nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[nozzleRow, nozzleCol] == false) 
                            continue;

                        if (hasSensorCheck == true)
                        {
                            if (sensorCheckStatus[nozzleRow, nozzleCol] == true)
                            {
                                SetMaterialCarryInfo(_Materials[trayRow, trayCol], true);
                                nozzleArray.PickMaterial(nozzleRow, nozzleCol, _Materials[trayRow, trayCol]);
                                HLog.Instance.WriteLog_MaterialInfo($"{_TrayName} 第{trayRow} 行 第{trayCol}列 " +
                                                                    $"物料 {_Materials[trayRow, trayCol]._MaterialInfo._InLoadTrayId} " +
                                                                    $"Sn:{_Materials[trayRow, trayCol]._MaterialInfo._Sn} " +
                                                                    $"被吸嘴 {nozzleArray._Nozzles[nozzleRow, nozzleCol]._Name} 取走 ");
                            }
                            else
                            {
                                //吸嘴取料失败的，直接设置料盘无料
                                HLog.Instance.WriteLog_MaterialInfo($"{_TrayName} 第{trayRow} 行 第{trayCol}列 " +
                                                                    $"物料 {_Materials[trayRow, trayCol]._MaterialInfo._InLoadTrayId} " +
                                                                    $"Sn:{_Materials[trayRow, trayCol]._MaterialInfo._Sn} " +
                                                                    $"被吸嘴 {nozzleArray._Nozzles[nozzleRow, nozzleCol]._Name} 取料失败，设置为无料 ");
                            }
                        }
                        else
                        {
                            SetMaterialCarryInfo(_Materials[trayRow, trayCol], true);
                            nozzleArray.PickMaterial(nozzleRow, nozzleCol, _Materials[trayRow, trayCol]);
                            HLog.Instance.WriteLog_MaterialInfo($"{_TrayName} 第{trayRow} 行 第{trayCol}列 " +
                                                                $"物料 {_Materials[trayRow, trayCol]._MaterialInfo._InLoadTrayId} " +
                                                                $"Sn:{_Materials[trayRow, trayCol]._MaterialInfo._Sn} " +
                                                                $"被吸嘴 {nozzleArray._Nozzles[nozzleRow, nozzleCol]._Name} 取走 ");
                        }
                        SetTrayMaterialStatus(trayRow, trayCol, null);
                    }
                }
                return false;
            }
            catch (Exception ex )
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  SetTrayMaterialStatus_Take_Optimal 设置料盘状态出错,请联系开发人员", ex);
                return false;
            }
        }
        /// <summary>
        /// 寻找最大取料个数
        /// </summary>
        /// <param name="trayStartRow"></param>
        /// <param name="trayStartCol"></param>
        /// <param name="nozzleArray"></param>
        /// <param name="NozzleTakeStatus"></param>
        /// <returns></returns>
        protected virtual short FindMaxMaterialsTake(short trayStartRow, short trayStartCol, NozzleArray nozzleArray, ref bool[,] NozzleTakeStatus)
        {
            short count = 0;
            try
            {

                for (int trayRow = trayStartRow, nozzleRow = 0; nozzleRow < nozzleArray._Row && trayRow < _Row; trayRow += _TrayNozzleRowOffset, nozzleRow++) 
                {
                    if (trayRow >= _Row) return count;
                    for (int trayCol = trayStartCol, nozzleCol = 0; nozzleCol < nozzleArray._Col && trayCol < _Col; trayCol+= _TrayNozzleColOffset, nozzleCol++) 
                    {
                        if (trayCol >= _Col) break;
                        if ((nozzleArray._Nozzles[nozzleRow, nozzleCol]._IsDisabled == true) || (nozzleArray._Nozzles[nozzleRow, nozzleCol]._Material != null)) //禁用 有产品 跳过
                        {
                            continue;
                        }
                        if (_Materials[trayRow, trayCol] != null && _TrayDisabledStatus[trayRow, trayCol] == false)  //寻找有料穴位  都有料了，肯定不禁用，还是写上吧
                        {
                            count += 1;
                            NozzleTakeStatus[nozzleRow, nozzleCol] = true;
                        }
                        else
                        {
                            NozzleTakeStatus[nozzleRow, nozzleCol] = false;
                        }
                    }
                }
                return count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  FindMaxMaterialsTake 取放料算法出错,请联系开发人员", ex);
                return count;
            }
        }
        /// <summary>
        /// 寻找最大放料个数
        /// </summary>
        /// <param name="trayStartRow"></param>
        /// <param name="trayStartCol"></param>
        /// <param name="nozzleArray"></param>
        /// <param name="NozzleTakeStatus"></param>
        /// <returns></returns>
        protected  virtual  short FindMaxMaterialsPut(short trayStartRow, short trayStartCol, NozzleArray nozzleArray, ref bool[,] NozzleTakeStatus)
        {
            short count = 0;
            try
            {
                for (int trayRow = trayStartRow, nozzleRow = 0; nozzleRow < nozzleArray._Row && trayRow < _Row; trayRow += _TrayNozzleRowOffset, nozzleRow++) 
                {
                    if (trayRow >= _Row) return count;
                    for (int trayCol = trayStartCol, nozzleCol = 0; nozzleCol < nozzleArray._Col && trayCol < _Col; trayCol += _TrayNozzleColOffset, nozzleCol++) 
                    {
                        if (trayCol >= _Col) break;
                        if ((nozzleArray._Nozzles[nozzleRow, nozzleCol]._IsDisabled == true) || (nozzleArray._Nozzles[nozzleRow, nozzleCol]._Material == null)) //禁用 有产品 跳过
                        {
                            continue;
                        }
                        if (_Materials[trayRow, trayCol] == null && _TrayDisabledStatus[trayRow, trayCol] == false)  //寻找无料穴位
                        {
                            count += 1;
                            NozzleTakeStatus[nozzleRow, nozzleCol] = true;
                        }
                        else
                        {
                            NozzleTakeStatus[nozzleRow, nozzleCol] = false;
                        }
                    }
                }
                return count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  FindMaxMaterialsPut 取放料算法出错,请联系开发人员", ex);
                return count;
            }
        }

        /// <summary>
        /// 获取进料飞拍视觉指令
        /// </summary>
        /// <returns></returns>
        public string getVisionCmd_In()
        {
            string cmd = _TrayName;
            for (short i = 0; i < _Row; i++)
            {
                for (short j = 0; j < _Col; j++)
                {
                    if (_Materials[i, j] != null)
                    {
                        short num = RowColToNum(i, j);
                        cmd += $",{num}";
                    }
                }
            }
            return cmd;
        }
        /// <summary>
        /// 获取视觉出料指令
        /// </summary>
        /// <returns></returns>
        public string getVisionCmd_Out()
        {
            string cmd = _TrayName;
            for (short i = 0; i < _Row; i++)
            {
                for (short j = 0; j < _Col; j++)
                {
                    short num = RowColToNum(i, j);
                    cmd += $",{num}";
                }
            }
            return cmd;
        }

        /// <summary>
        /// 某一行是否有料
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool OneRowIsEnable(int rowNum)
        {
            if (rowNum > _Row) return false;
            bool iseEnable = true;
            for (int col = 0; col < _Col; col++)
            {
                if (_TrayDisabledStatus[rowNum, col] == true || _Materials[rowNum, col] == null)
                    iseEnable = false;
            }
            return iseEnable;
        }
        /// <summary>
        /// 物料变更发送事件
        /// </summary>
        /// <param name="Value"></param>
        protected void OnMaterialsChanged()
        {
            _MaterialsChanged?.Invoke();
        }
        public void RegisterMaterialsChanged(Action Register)
        {
            _MaterialsChanged += Register;
        }
        public void OnMaterialsDeleteOrInsert(List<short> Poss, bool status)
        {
            foreach (var item in Poss)
            {
                short row, col;
                var Pos = NumToRowCol(item);
                if (Pos.HasValue)
                {
                    (row, col) = Pos.Value;
                    SetTrayMaterialStatus(row, col, status, false);
                }
            }
        }
        /// <summary>
        /// 根据第一个要去取料的吸嘴  计算  第一个吸嘴的偏差
        /// </summary>
        /// <param name="NozzleStartRow"> 第一个取料吸嘴的行号 从0开始 </param>
        /// <param name="NozzleStartCol"> 第一个取料吸嘴的列号 从0开始 </param>
        protected void CalculateRowColumnOffset(bool isLoadNozzleArray,short NozzleStartRow, short NozzleStartCol)
        {
            if (isLoadNozzleArray)
            {
                m_reg.SetDValue("上料取料Y方向补偿", -NozzleStartRow * _ColOffset * _TrayNozzleRowOffset); //方向根据实际情况调整
                m_reg.SetDValue("上料取料X方向补偿", -NozzleStartCol * _RowOffset);//方向根据实际情况调整
            }
            else 
            {
                m_reg.SetDValue("下料取料Y方向补偿", -NozzleStartRow * _ColOffset * _TrayNozzleRowOffset); //方向根据实际情况调整
                m_reg.SetDValue("下料取料X方向补偿", -NozzleStartCol * _RowOffset);//方向根据实际情况调整
            }
        }
        /// <summary>
        /// 料盘还有多少空穴
        /// </summary>
        /// <returns></returns>
        public short GetEmptyCount()
        {
            short count = 0;
            for (int row = 0; row < _Row; row++)
            {
                for (int col = 0; col < _Col; col++)
                {
                    if (_Materials[row,col] == null && _TrayDisabledStatus[row,col] == false)
                    {
                        count++;
                    }
                }
            }
            return count;
        }
        /// <summary>
        /// 获取不禁用穴位个数
        /// </summary>
        /// <returns></returns>
        public short GetCanBeLoadCount()
        {
            short count = 0;
            for (int row = 0; row < _Row; row++)
            {
                for (int col = 0; col < _Col; col++)
                {
                    if (_TrayDisabledStatus[row, col] == false)
                    {
                        count++;
                    }
                }
            }
            return count;
        }
        /// <summary>
        /// 获取物料个数
        /// </summary>
        /// <returns></returns>
        public short GetMaterialsCount()
        {
            short count = 0;
            for (int row = 0; row < _Row; row++)
            {
                for (int col = 0; col < _Col; col++)
                {
                    if (_Materials[row, col] != null)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        /// <summary>
        /// 检查取料个数  是否能全部放下  上料部分使用  因为设计到高温低温，吸嘴不能带料，也不可能放不完再回来下
        /// </summary>
        protected void CheckTakeCount(NozzleArray nozzleArray)
        {
            int curTakeNum = nozzleArray.GetNozzleMaterialCount() + nozzleArray._TakePutMaterialsInfo._OperationCount;
            if (curTakeNum <= nozzleArray._TakePutMaterialsInfo._MaxTakeNum || nozzleArray._TakePutMaterialsInfo._MaxTakeNum == -1)  return;
            for (int row = nozzleArray._TakePutMaterialsInfo._OperationNozzleMark.GetLength(0) - 1; row >= 0; row--) 
            {
                for (int col = nozzleArray._TakePutMaterialsInfo._OperationNozzleMark.GetLength(1) - 1; col >= 0; col--) 
                {
                    if (nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[row, col] == true)
                    {
                        nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[row, col] = false;
                        nozzleArray._TakePutMaterialsInfo._OperationCount--;
                        curTakeNum--;
                        if (curTakeNum == nozzleArray._TakePutMaterialsInfo._MaxTakeNum)
                            return;
                    }
                }
            }

            //if (Info._OperationCount <= Info._MaxTakeNum || Info._MaxTakeNum == -1)  return;
            //for (int row = Info._OperationNozzleMark.GetLength(0)-1; row >=0 ; row--)
            //{
            //    for (int col = Info._OperationNozzleMark.GetLength(1)-1; col >=0 ; col--)
            //    {
            //        if (Info._OperationNozzleMark[row,col] == true)
            //        {
            //            Info._OperationNozzleMark[row, col] = false;
            //            Info._OperationCount--;
            //            if (Info._OperationCount == Info._MaxTakeNum)
            //                return;
            //        }
            //    }
            //}
        }
        /// <summary>
        /// 设置料盘点位
        /// </summary>
        /// <param name="stationId"></param>
        /// <param name="startRowOffset"></param>
        /// <param name="startColOffset"></param>
        protected void SetTryPoint(short stationId, double startRowOffset, double startColOffset)
        {
            try
            {
                NPoint standardPt = new NPoint();//基准点
                NPoint LeftUpPt = new NPoint();// 左上
                NPoint RightUpPt = new NPoint();//右上
                NPoint LeftDownPt = new NPoint();//左下
                NPoint RightDownPt = new NPoint();//右下
                standardPt.name = _TrayName + "_基准点";
                LeftUpPt.name = _TrayName + "_左上";
                RightUpPt.name = _TrayName + "_右上";
                LeftDownPt.name = _TrayName + "_左下";
                RightDownPt.name = _TrayName + "_右下";
                _Motion.GetPoint(stationId, ref standardPt);
                _Motion.GetPoint(stationId, ref LeftUpPt);
                _Motion.GetPoint(stationId, ref RightUpPt);
                _Motion.GetPoint(stationId, ref LeftDownPt);
                _Motion.GetPoint(stationId, ref RightDownPt);
                //左上
                LeftUpPt.pos[0] = standardPt.pos[0] + startRowOffset;
                LeftUpPt.pos[1] = standardPt.pos[1] + startColOffset;
                //右上
                RightUpPt.pos[0] = LeftUpPt.pos[0] + _RowOffset * (_Row - 1);
                RightUpPt.pos[1] = LeftUpPt.pos[1];
                //左下
                LeftDownPt.pos[0] = LeftUpPt.pos[0];
                LeftDownPt.pos[1] = LeftUpPt.pos[1] + _ColOffset * (_Col - 1);
                //右下
                RightDownPt.pos[0] = LeftUpPt.pos[0] + _RowOffset * (_Row - 1);
                RightDownPt.pos[1] = LeftUpPt.pos[1] + _ColOffset * (_Col - 1);

                _Motion.SetPoint(stationId, LeftUpPt);
                _Motion.SetPoint(stationId, RightUpPt);
                _Motion.SetPoint(stationId, LeftDownPt);
                _Motion.SetPoint(stationId, RightDownPt);
            }
            catch (Exception ex)
            {
                HLog.Instance.WriteLog_MaterialInfoError($"初始化{_TrayName}点位失败", ex);
            }
        }

        public void InitializeStorage()
        {
            try
            {
                if (!Directory.Exists(_StorageDirectory))
                {
                    Directory.CreateDirectory(_StorageDirectory);
                    File.SetAttributes(_StorageDirectory, File.GetAttributes(_StorageDirectory) | FileAttributes.System);
                }
                string safeFileName = $"{SanitizeFileName(_TrayName)}_data.dat";
                string fullPath = Path.Combine(_StorageDirectory, safeFileName);
                _Storage = new SafeMaterialStorage(fullPath, _Row, _Col);
                //if (SafeMaterialStorage._IsHaveMaterials)
                //{
                //    if (SafeMaterialStorage._IsInitFromFile == false) 
                //    {
                //        DialogResult result = MessageBox.Show("检测到上次关闭软件时有物料存在，是否继续初始化上次状态？", "请确认", MessageBoxButtons.OKCancel);
                //        if (result == DialogResult.Cancel)
                //        {
                //            SafeMaterialStorage._IsInitFromFile = true;
                //            return;
                //        }
                //        SafeMaterialStorage._IsInitFromFile = true;
                //    }
                //    _Materials = _Storage.GetMemoryCache();
                //    OnMaterialsChanged(_Materials);
                //}
                _Materials = _Storage.GetMemoryCache();
                OnMaterialsChanged();
            }
            catch (Exception ex)
            {
                _Materials = new Material[_Row, _Col];
                HLog.Instance.WriteLog_MaterialInfoError("物料文件初始化失败", ex);
            }
        }

        /// <summary>
        /// 清理文件名中的非法字符
        /// </summary>
        private string SanitizeFileName(string fileName)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(c, '_');
            }
            return fileName.Length > 60 ? fileName.Substring(0, 60) : fileName;
        }
    }

}
