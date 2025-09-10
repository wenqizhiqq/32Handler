using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Hanlder.Common.EventHands
{
    public  class EventHandHelper
    {
        private static readonly Lazy<EventHandHelper> _instance = new Lazy<EventHandHelper>(() => new EventHandHelper());
        public static EventHandHelper Instance => _instance.Value;

        public EventHandHelper() { }

        #region 文件路径
        //private event Action<string > _FileChanged;

        //public event Action<string> FileChanged
        //{
        //    add { _FileChanged += value; }
        //    remove { _FileChanged -= value; }
        //}

        //public void SetFilePath(string  obj)
        //{
        //    _FileChanged?.Invoke(obj);
        //}
        #endregion
    }
}
