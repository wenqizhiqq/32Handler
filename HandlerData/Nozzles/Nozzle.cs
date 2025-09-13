using System;
using HandlerData.Materials;
using NVarConfig;
using HandlerDB;
using System.IO;

namespace HandlerData.Nozzles
{
    /// <summary>
    /// 吸嘴模组 
    /// </summary>
    public class NozzleArray
    {
        /// <summary>
        /// 吸嘴物料改变事件  行，列 true 有料
        /// </summary>
        private event Action NozzleMaterialsChanged;
        /// <summary>
        /// 吸嘴组名字   上料吸嘴组 || 下料吸嘴组
        /// </summary>
        public string _Name { get; private set; }
        /// <summary>
        /// 吸嘴组行数 
        /// </summary>
        public short _Row { get; private set; }
        /// <summary>
        /// 吸嘴组列数
        /// </summary>
        public short _Col { get; private set; }
        /// <summary>
        /// 单个吸嘴
        /// </summary>
        public Nozzle[,] _Nozzles { get; set; }
        /// <summary>
        /// 取放料算法信息
        /// </summary>
        public TakePutMaterialsInfo _TakePutMaterialsInfo { get; set; }

        private SafeMaterialStorage _Storage { get; set; }

        private readonly string _StorageDirectory  = "D:\\MaterialTrayData\\";

        public bool _IsLoad { get; private set; }

        #region 功能参数
        /// <summary>
        /// 失败跳过次数
        /// </summary>
        public short _TakeFailSkipNum { get; set; }
        /// <summary>
        /// 失败重试次数
        /// </summary>
        public short _TakeTrayNum { get; set; }
        #endregion
       

        public NozzleArray(bool isLoad) 
        {
            _IsLoad  = isLoad;
        }
        ~NozzleArray()
        {
            _Storage.Dispose();
        }
        public void SetParameter(string name, short row, short col)
        {
            _Row = row;
            _Col = col;
            _Name = name;
            _Nozzles = new Nozzle[row, col];
            _LoadCarUse_EnableNozzle = new bool[row, col];
            _TakePutMaterialsInfo = new TakePutMaterialsInfo(row, col);
            InitNozzle();
        }
        /// <summary>
        /// 初始化吸嘴
        /// </summary>
        private void InitNozzle()
        {
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    _Nozzles[row, col] = new Nozzle($"第 {row}行_{col}列",row,col);
                }
            }
        }

        public void ResetAll()
        {
            _TakeFailSkipNum = 0;
            _TakeTrayNum = 0;
            _TakePutMaterialsInfo.ResetAll(_IsLoad);
        }

        public void RegisterNozzleMaterialsChanged(Action register)
        {
            NozzleMaterialsChanged += register;
        }
        /// <summary>
        /// 取料
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="material"></param>
        public void PickMaterial(short row,short col,Material material)
        {
            _Nozzles[row, col].PickMaterial(material);
            NozzleMaterialsChanged?.Invoke();
            _Storage.UpdateMaterial(row, col, material);

        }
        /// <summary>
        /// 放料
        /// </summary>
        /// <returns></returns>
        public Material PlaceMaterial(short row, short col)
        {
            _Storage.UpdateMaterial(row, col, null);
            Material material =  _Nozzles[row, col].PlaceMaterial();
            NozzleMaterialsChanged?.Invoke();
            return material;
        }
        /// <summary>
        /// 编号转为行列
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
        /// 寻找第一个空的吸嘴
        /// </summary>
        /// <returns></returns>
        public (short row, short col)? FindFirstEmptyNozzle()
        {
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    if (_Nozzles[row, col]._Material == null && _Nozzles[row, col]._IsDisabled == false)
                    {
                        return (row, col);
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// 寻找第一个有料的吸嘴
        /// </summary>
        /// <returns></returns>
        public (short row, short col)? FindFirstHaveMaterialNozzle()
        {
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    if (_Nozzles[row, col]._Material != null)
                    {
                        return (row, col);
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// 根据检测结果 寻找第一个有料的吸嘴 
        /// </summary>
        /// <returns></returns>
        public (short row, short col)? FindFirstHaveMaterialNozzle_ByTestResult(string testResult)
        {
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    if (_Nozzles[row, col]._Material != null && IsContainsTestResult(testResult, _Nozzles[row, col]._Material._MaterialInfo._TestResult)) 
                    {
                        return (row, col);
                    }
                }
            }
            return null;
        }
        public bool IsContainsTestResult(string TrayTestResults,string MaterialTestResult)
        {
            string[] strings = TrayTestResults.Split(',');
            foreach (var item in strings)
            {
                if (item.Equals(MaterialTestResult))
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 吸嘴是否满料
        /// </summary>
        /// <returns></returns>
        public bool NozzleArrIsFull()
        {
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    if (_Nozzles[row, col]._Material == null && _Nozzles[row, col]._IsDisabled == false)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        /// <summary>
        /// 吸嘴是否为空
        /// </summary>
        /// <returns></returns>
        public bool NozzleArrIsEmpty()
        {
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    if (_Nozzles[row, col]._Material != null && _Nozzles[row, col]._IsDisabled == false)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        /// <summary>
        /// 重置所有吸嘴物料
        /// </summary>
        public void ResetAllNozzleMaterial()
        {
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    _Nozzles[row, col].PlaceMaterial();
                }
            }
        }

        public void InitializeStorage()
        {
            try
            {
                if (!Directory.Exists(_StorageDirectory))
                {
                    Directory.CreateDirectory(_StorageDirectory);
                    File.SetAttributes(_StorageDirectory,  File.GetAttributes(_StorageDirectory) | FileAttributes.System);
                }
                string name = _IsLoad == true ? "上料" : "下料";
                string safeFileName = $"{name}吸嘴组_data.dat";
                string fullPath = Path.Combine(_StorageDirectory, safeFileName);
                _Storage = new SafeMaterialStorage(fullPath, _Row, _Col);
                Material[,] _Materials = _Storage.GetMemoryCache();
                if (_Materials != null)
                {
                    for (short row = 0; row < _Materials.GetLength(0); row++)
                    {
                        for (short col = 0; col < _Materials.GetLength(1); col++)
                        {
                            if (row < 0 || row > _Row || col < 0 || col > _Col) continue;
                            _Nozzles[row, col].PickMaterial(_Materials[row, col]);
                        }
                    }
                }
                NozzleMaterialsChanged?.Invoke();
            }
            catch (Exception)
            {

            }
        }

        public Material[,] GetNozzleMaterials()
        {
            Material[,] materials = new Material[_Row,_Col];
            for (int row = 0; row < _Row; row++)
            {
                for (int col = 0; col < _Col; col++)
                {
                    materials[row, col] = _Nozzles[row, col]._Material;
                }
            }
            return (Material[,])materials.Clone();
        }

        public short GetNozzleMaterialCount()
        {
            short count = 0;
            for (int row = 0; row < _Row; row++)
            {
                for (int col = 0; col < _Col; col++)
                {
                    if (_Nozzles[row,col]._Material != null)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        #region 小车放料专用

        #region  用于记录吸嘴禁用前状态 小车放料专用，存在干涉
        private bool[,] _LoadCarUse_EnableNozzle { get; set; }
        #endregion
        /// <summary>
        /// 给小车放料时使用   小车放料专用，存在干涉
        /// </summary>
        /// <param name="colNum"></param>
        public void EnableNozzlesByCol(short colNum)
        {
            for (int row = 0; row < _Row; row++)
            {
                for (int col = 0; col < _Col; col++)
                {
                    _LoadCarUse_EnableNozzle[row, col] = _Nozzles[row, col]._IsDisabled;
                }
            }
            for (int row = 0; row < _Row; row++)
            {
                _Nozzles[row, colNum]._IsDisabled = true;
                if (row == 1 && MaterialCarryInfo._LoadMaterialDestination == LoadMaterialDestination.FrontLoadCart)
                {
                    for (int col = 0; col < _Col; col++)
                    {
                        _Nozzles[row, colNum]._IsDisabled = true;
                    }
                }
            }
        }

        public void RestoreNozzleDisabledStatus()
        {
            for (int row = 0; row < _Row; row++)
            {
                for (int col = 0; col < _Col; col++)
                {
                    _Nozzles[row, col]._IsDisabled = _LoadCarUse_EnableNozzle[row, col];
                }
            }
        }

        #endregion
    }
    /// <summary>
    /// 吸嘴类
    /// </summary>
    public class Nozzle
    {
        /// <summary>
        /// 吸嘴名字
        /// </summary>
        public string _Name { get; private set; }
        /// <summary>
        /// 吸嘴所在行
        /// </summary>
        public short _Row { get; set; }
        /// <summary>
        /// 吸嘴所在列
        /// </summary>
        public short _Col { get; set; }
        /// <summary>
        /// 吸嘴携带物料
        /// </summary>
        public Material _Material { get; private set; } = null;
        /// <summary>
        /// true 禁用
        /// </summary>
        public bool _IsDisabled { get; set; } = false;

        public Nozzle(string name,short row,short col) 
        {
            _Name = name;
            _Row = row;
            _Col = col;
        }

        /// <summary>
        /// 取料
        /// </summary>
        /// <param name="material"></param>
        public void PickMaterial(Material material)
        {
            _Material = material;
        }
        /// <summary>
        /// 放料
        /// </summary>
        /// <returns></returns>
        public Material PlaceMaterial()
        {
            var material = _Material;
            _Material = null;
            return material;
        }
    }

    public class TakePutMaterialsInfo
    {
        /*
         * row col 对应第一个吸嘴要去的位置
         */
        public short _Row { get; set; } = -1;//取料行号
        public short _Col { get; set; } = -1;//取料列号
        /// <summary>
        /// //操作个数
        /// </summary>
        public short _OperationCount { get; set; } = 0;
        /// <summary>
        /// 标记操作那些吸嘴取放料  true 操作，false 不操作
        /// </summary>
        public bool[,] _OperationNozzleMark { get; set; }
        /// <summary>
        /// 要取物料的个数  -1不参加判断
        /// </summary>
        public short _MaxTakeNum { get; set; }
       
        public TakePutMaterialsInfo(short row, short col)
        {
            _MaxTakeNum = -1;
            _OperationNozzleMark = new bool[row, col];
        }
        /// <summary>
        /// 重置所有取放料状态
        /// </summary>
        public void ResetAll(bool isLoadNozzleArray)
        {
            _Row = -1;
            _Col = -1;
            _OperationCount = 0;
            if (isLoadNozzleArray)
            {
                VarInteface.GetInstance().SetDValue("上料取料Y方向补偿", 0);
                VarInteface.GetInstance().SetDValue("上料取料X方向补偿", 0);
            }
            else
            {
                VarInteface.GetInstance().SetDValue("下料取料Y方向补偿", 0);
                VarInteface.GetInstance().SetDValue("下料取料X方向补偿", 0);
            }
            for (int row = 0; row < _OperationNozzleMark.GetLength(0); row++)
            {
                for (int col = 0; col < _OperationNozzleMark.GetLength(1); col++)
                {
                    _OperationNozzleMark[row,col] = false;
                }
            }
        }

    }
}
