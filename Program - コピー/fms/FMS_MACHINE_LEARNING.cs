using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Threading;

namespace fms
{
    public class FMS_MACHINE_LEARNING : LAN
    {
        public Random rand;

        public FMS_MACHINE_LEARNING(GANTT_FORM form) : base(form)
        {
            simulator = new SIM(gcf);
            hostComputer = new HOST_COMPUTER(gcf,simulator);
            simulator.CanDrawGantt = false;

            BASE.SELECT_RULE = BASE.NN;
        }

        /// <summary>
        /// 誤差逆伝播法による機械学習
        /// </summary>
        public void StartMACHINE_LEARNING()
        {
            UTIL.ResetDirectory(file.FILENAME_NN_INFO + "Weight");
        }
    }
}