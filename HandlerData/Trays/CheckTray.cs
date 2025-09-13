using HandlerData.Materials;
using HandlerData.Nozzles;
using System;

namespace HandlerData.Trays
{
    /// <summary>
    /// 检测模组类 看需要继承
    /// </summary>
    public class CheckTray : AbstractTray
    {
        public CheckTray()
        {
        }
        public void SetMaterialTestTime(bool isStart)
        {
            for (int row = 0; row < _Row; row++)
            {
                for (int col = 0; col < _Col; col++)
                {
                    if (_Materials[row, col] != null) 
                    {
                        if (isStart == true)
                        {
                            _Materials[row, col]._MaterialInfo._StartTime_Test = DateTime.Now;
                        }
                        else
                        {
                            _Materials[row, col]._MaterialInfo._EndTime_Test = DateTime.Now;
                        }
                    }
                }
            }
        }
      

        public override bool TakeMaterial(NozzleArray nozzleArray)
        {
            return false;
        }

        public override bool PutMaterial(NozzleArray nozzleArray)
        {
            return false;
        }

        protected override void InitPointParam()
        {
        }
        public void SetTestStartTime()
        {
            foreach (var item in _Materials)
            {
                if (item != null)
                {
                    item._MaterialInfo._StartTime_Test = DateTime.Now;
                }
            }
        }

        public void SetTestEndTime()
        {
            foreach (var item in _Materials)
            {
                if (item != null)
                {
                    item._MaterialInfo._EndTime_Test = DateTime.Now;
                }
            }
        }



        /// <summary>
        /// 判断物料是否测试过
        /// </summary>
        /// <returns>false 未测试  true 已测试</returns>
        public bool MaterialIsChecked()
        {
            for (int row = 0; row < _Row; row++)
            {
                for (int col = 0; col < _Col; col++)
                {
                    if (_Materials[row,col]._MaterialInfo._TestResult  == "Unknown")
                    {
                        return false;
                    }
                }

            }
            return true;
        }
    }
}
