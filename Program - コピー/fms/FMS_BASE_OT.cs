using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fms
{
    public class BASE_OT
    {
        public static bool OVERTIME_MODE = false;
        public const int DT1 = 100;//正規の稼働時間(100)
        public const int DT2 = 50;//残業時間(50)
        public const int DT3 = 150;//非稼働時間(150)
        public const int DT = DT1 + DT2 + DT3;
        public static int PER_OTRATIO =100;//残業許可時間割合(%)
        public const int PER_OTRATIO_CHANGENUM = 11;
        public const int PER_OTRATIO_MIN = 0;
        public const int PER_OTRATIO_RANGE = 10;
                                             
    
    }
}
