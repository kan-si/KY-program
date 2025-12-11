namespace fms
{
    public class PROCESS
    {
        public int ProcessStartTime;//処理開始時間
        public int ProcessFinishTime;//処理終了時間
        public int ProcessDueDate;
        public int ProcessMachineNum;
        public int ProcessTime;

        //Ganttchart用
        public int X;
        public int Y;
        public int Width;
        public int Height;
    }
    public class JOB
    {
        public int JobNum;
        public int TotalProcessNum;
        public int TotalProcessTime;
        public int NextProcessNum;
        public int NextProcessTime;
        public int NextMachineNum;
        public int RemainProcessTime;
        public int RemainProcessNum;
        public int Amount;
        public int ArrivalTime;
        public int CompletionTime;
        public int DueDate;
        public int EarStartTime;
        public int EarFinishTime;
        public int PreProcessFinishTimeOfJob;
        public int DueDateShift;
        public int TardinessTime;
        public int EarilinessTime;
        public int DueDateDay;
        public int OverTime;
        public double DuePenaltyCost;
        public double EarilinessCost;
        public double DuePenalty;
        public double DueRatio;
        public bool IsTardyJob;
        public JOB left = null;
        public JOB right = null;
        public PROCESS[] Processes;

        /// <summary>
        /// Rolling用
        /// </summary>
        public int RollingTotalProcessNum;
        public int RollingTotalProcessTime;
        public int RollingStartProcessNum;
        public int RollingArrivalTime;
        public bool IsRollingJob;


        /// <summary>
        /// 負荷計画用
        /// </summary>
        public bool IsPlanningJob;



        /// <summary>
        /// GanttChart用
        /// </summary>
        public int LateMode;
        public const int OK = 0;//遅れていない状態
        public const int NEARLY_LATE = 1;//遅れそうな状態
        public const int LATE = 2;//遅れた状態

        /// <summary>
        /// Ganttchart用にコピーを返す
        /// </summary>
        /// <returns></returns>
        public JOB FirstJobCopy()
        {
            return (JOB)MemberwiseClone();
        }

        /// <summary>
        /// GanttchartのためにLateModeを設定
        /// </summary>
        public void SetLimitTime(int limitTime)
        {
            if (DueDate < CompletionTime)
            {
                LateMode = LATE;
            }
            else if (DueDate - limitTime < CompletionTime)
            {
                LateMode = NEARLY_LATE;
            }
            else
            {
                LateMode = OK;
            }
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public JOB()
        {
            Processes = new PROCESS[BASE.PROCESS_MAX + 1];
            for (int pNum = 0; pNum < BASE.PROCESS_MAX + 1; pNum++)
            {
                Processes[pNum] = new PROCESS();
            }
        }

        /// <summary>
        /// 指定した工程の作業内容を返す．
        /// JOBクラスのインスタンス
        /// </summary>
        /// <param name="pNum"></param>
        /// <returns></returns>
        public PROCESS GetProcess(int pNum)
        {
            return Processes[pNum];
        }

        /// <summary>
        /// 各工程で使用する機械の情報の格納 (処理可能機械情報)
        /// </summary>
        /// <param name="pNum"></param>
        /// <param name="pMachineNum"></param>
        /// <param name="pTime"></param>
        public void SetProcessInfo(int pNum, int pMachineNum, int pTime)
        {
            Processes[pNum].ProcessMachineNum = pMachineNum;
            Processes[pNum].ProcessTime = pTime;
        }
    }
}
