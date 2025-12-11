using System.Collections.Generic;
using System.IO;

namespace fms
{
    public class LAN
    {
        /// <summary>
        /// クラス変数，プロパティ
        /// </summary>
        public MACHINE[] Machines;

        /// <summary>
        /// インスタンスのために宣言
        /// </summary>
        public HOST_COMPUTER hostComputer;
        public GANTT_FORM gcf;
        public SIM simulator;
        public DISP_GI DISP_GI;
        public StreamReader fileReader;
        public StreamWriter fileWriter;
        public FileNextReader nextReader;
        public FILE file;
        public List<CONFJOB_DATA> ConfJobDatum;

        /// <summary>
        /// NN用
        /// </summary>
        /// <param name="form"></param>
        public int LayorMax;
        public int[] NNStructure;
        public double[,,] NNWeights;
        public double[] LCweights;

        //コンストラクタ
        protected LAN(GANTT_FORM form)
        {
            gcf = form;
            file = new FILE();
        }

        //コンストラクタ
        protected LAN(GANTT_FORM form, SIM sim)
        {
            gcf = form;
            simulator = sim;
            file = new FILE();
        }

        //コンストラクタ
        protected LAN(GANTT_FORM form, SIM sim, HOST_COMPUTER host)
        {
            gcf = form;
            simulator = sim;
            hostComputer = host;
            file = new FILE();
        }

        /*******************************************************/
        //各機械の情報
        /********************************************************/
        //ソルバー⇒ガントチャート用
        protected static double[,,] arrival_time = new double[BASE.JOB_MAX, BASE.PROCESS_MAX + 1, BASE.PROCESS_MAX + 1];
    }
}
