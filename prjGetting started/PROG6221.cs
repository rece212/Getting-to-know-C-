using System;
using System.Collections.Generic;
using System.Text;

namespace prjGetting_started
{
    public class PROG6221
    {
        private string strClassName;
        private string strClassCode;
        private string strClassTime;

        public PROG6221(string strClassName, string strClassCode, string strClassTime)
        {
            this.strClassName = strClassName;
            this.strClassCode = strClassCode;
            this.strClassTime = strClassTime;
        }

        public string StrClassName { get => strClassName; }
        public string StrClassCode { get => strClassCode;  }
        public string StrClassTime { get => strClassTime;  }
    }
}
