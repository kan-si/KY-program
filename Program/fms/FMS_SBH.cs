using System;
using System.Windows.Forms;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography.X509Certificates;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using MathNet.Numerics.Distributions;
using System.Linq;
using System.Reflection;
using System.Net.Mail;

namespace fms
{
    public class SBH : LAN
    {

        public static int CalCrowdedTimeNum = 0;
        public static int DIVISION_PREATC_MODE = BASE.OFF;
        public static bool NARROW_CONFLICT_MODE = false;                    //競合を狭めかどうか
        public static int DIVISION_NUM = 8;                                 //分割グループ数
        public int DivisionID;                                              //現在考えている分割グループ番号
        private const double ParameterK = 0.3;                              //評価値のパラメータ
        public static double K = 0.7;                                       //ルールのパラメータ
        public static double B = 4.0;                                       //ルールのパラメータ
        public static int RULE_MODE = 5;
        private static int JOBMAX=BASE.JOB_MAX;
        public int TOTAL_PROCESS_NUM;
        private static int MACHINE_MAX = BASE.MACHINE_MAX;

        //VA[i][j][0]：処理機械，VA[i][j][1]：処理時間，VA[i][j][2]：最早開始時刻，VA[i][j][3]：機械での処理順序，VA[i][j][4]：分割グループ番号
        private int[][][] VA;                                        //機械で一番最初に処理される番号は1としている．
        private int[][][] VAcopy;
        private int[][][] LFT;                                 //最遅終了時刻
        private int[] ProcessNum, JobArrivalTime, DueDate;                  //ProcessNum：工程数, ArrivalTime：ジョブ投入時刻, DueDate：納期
        private double[] DuePenalty;                                        //納期係数
        private int[][] ProcessArrivalTime;                                 //工程の到着時刻
        private int[] MinEarMachineTime;

        public int[] DivisionProcessNum = new int[DIVISION_NUM + 1];        //分割グループに含まれるジョブ数
        public double[,] DivisionFunc = new double[DIVISION_NUM + 1,2];    //分割グループごとの評価値
        public double Func1;
        public double Func2;
        public double[] MachineFitness;
        public double MaxFitness;
        public List<List<int>> DivisionMachine = new List<List<int>>();
        public List<List<int>> DivisionMachineCopy = new List<List<int>>();


        private List<int> DecidedGroupID;                                   //処理順序が確定したグループ
        private int[][][] DivisionGroupAndMachineEachOrder;                 //分割グループかつ機械ごとの順番
        private int[] DivisionRanking;

        //SBHで使用する配列
        public bool[] ProcessCheck;//加工されたジョブをチェックするリスト
        public int[][][][] VAPerIndividual;
        public int[][][][] LFTPerIndividual;
        public double[] AveProceTime;

        public double[] CompletionTimeCurrent;

        protected POINTER[] DivisionJobData, JobData, JobProcessOrder, LastProcessOrder;
        public POINTER NewPtr;
        private POINTER LastPtr;
        private Random rand;                //乱数発生用
        private NOMAL_GA sbhga;

        //計算時間用
        Stopwatch stopWatchSBH = new Stopwatch();
        Stopwatch stopWatchSBHOfFile = new Stopwatch();

        //NN用
        public double[,] UnitInfo;
        private int[] MachineProcessNum; //各機械で処理される工程数
        private double[] MachineProcessTime; //各機械で処理される総処理時間
        private double CurrentMaxProcessTime;

        public SBH(GANTT_FORM form) : base(form)
        {
            simulator = new SIM(form, this);
            rand = new Random(10);  //乱数のseedを指定します.
            hostComputer = simulator.hostComputer;
            UnitInfo = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX];
        }

        /// <summary>
        /// SBH法開始のメソッド
        /// </summary>
        public void StartSBH()
        {
            if (BASE_SBH.NN_SBH_MODE == BASE.ON)
            {
                simulator.SetNNSBH();
            }
            int FileNum;
            UTIL.RestartCalTime(stopWatchSBH);
            for (FileNum = 0; FileNum < BASE.FILE_MAX; FileNum++)
            {
                //1門あたりの計算量の測定
                UTIL.RestartCalTime(stopWatchSBHOfFile);

                simulator.InitiallizeSBHGA();
                hostComputer.ReadJobInfo(FileNum);

                //初期情報の格納
                SetInitialInfo();

                if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                {
                    BASE_DISP_GI.GI_MODE = BASE.OFF;
                    simulator.CanRecordResult=true;
                    BASE_SBH.NN_SBH_MODE = BASE.OFF;
                    //分割グループの決定
                    DecideDevisionGroup();
                    BASE_SBH.NN_SBH_MODE = BASE.ON;
                }
                else
                {
                    DecideDevisionGroup();
                }

                //全ての処理順序が決まった場合にスケジューリング終了．
                if (BASE_DISP_GI.GI_MODE == BASE.ON)
                {
                    SBHpreATC();
                }
                else
                {
                    NomalSBH();
                }

                ////セミアクティブスケジュールの場合アクティブスケジュールに変える．
                //MakeActiveSchedule();

                // 結果の収集
                Result(FileNum);

                //ガントチャートを書くかどうか
                simulator.CanDrawGantt = BASE.CAN_DRAW_GANTT_CHART;
                gcf.StartGanttChart(FileNum, simulator.CanDrawGantt);
                // ガントチャート用にジョブの情報を記録しておく
                if (simulator.CanDrawGantt)
                {
                    gcf.SaveFirstJobs(FileNum);
                }

                if (BASE_SBH.NN_SBH_MODE == BASE.OFF)
                {
                    Console.Write("問題例{0}完了", FileNum);
                }
                UTIL.StopCalTime(stopWatchSBHOfFile);
                hostComputer.DeleteJob();
                simulator.CanRecordResult = false;
            }
            UTIL.StopCalTime(stopWatchSBH);
        }

        /// <summary>
        /// ローリングスケジューリングでのSBH法開始のメソッド
        /// </summary>
        //public void RollingModeSBH()
        //{
        //    int FileNum = 1;
        //    simulator.InitiallizeSBHGA();
        //    hostComputer.ReadJobInfo(FileNum);
        //    //初期情報の格納
        //    SetInitialInfo();

        //    //分割グループの決定
        //    DecideDevisionGroup();

        //    //全ての処理順序が決まった場合にスケジューリング終了．
        //    if (BASE_ROLLING.GI_MODE == BASE.ON)
        //    {
        //        SBHpreATC();
        //    }
        //    else
        //    {
        //        NomalSBH();
        //    }

        //    //アクティブ化
        //    MakeActiveSchedule();

        //    hostComputer.DeleteJob();
        //    SaveOderInfo();
        //}


        /// <summary>
        /// SBHによる処理順決定
        /// </summary>
        public void NomalSBH()
        {
            if (BASE_SBH.NN_SBH_MODE == BASE.ON)
            {
                for (int sNum = 1; sNum <= DIVISION_NUM; sNum++)
                {
                    if (!DecidedGroupID.Contains(sNum))
                    {
                        DivisionID = sNum;
                        Search();
                        if (BASE_SBH.SOLVE_NN_MODE == BASE.ON)
                        {
                            //再最適化の実行
                            if (DecidedGroupID.Count > 1)
                            {
                                ReScheduling();
                            }
                        }
                    }
                }
            }
            else
            {
                if (DIVISION_PREATC_MODE == BASE.ON)
                {
                    for (int sNum = 1; sNum <= CalCrowdedTimeNum; sNum++)
                    {
                        if (!DecidedGroupID.Contains(sNum))
                        {
                            DivisionID = sNum;
                            Search();
                            if (DecidedGroupID.Count > 1)
                            {
                                ReScheduling();
                            }
                        }
                    }
                }
                else
                {
                    while (DecidedGroupID.Count != CalCrowdedTimeNum)
                    {
                        //GAによる探索
                        SearchByGA();
                        //再最適化の実行
                        if (DecidedGroupID.Count > 1)
                        {
                            
                            ReScheduling();
                        }
                    }
                    for (int sNum = 1; sNum <= DIVISION_NUM; sNum++)
                    {
                        if (!DecidedGroupID.Contains(sNum))
                        {
                            DivisionID = sNum;
                            Search();
                            if (DecidedGroupID.Count > 1)
                            {
                                ReScheduling();
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// hostComputerへ結果保存メソッド
        /// </summary>
        /// <param name="file_num"></param>
        public void Result(int file_num)    //ジョブの情報をhostcomputerに保存し，スケジュールの評価を算出するメソッド．
        {
            int count;
            simulator.SetFirstActionInfo();
            do
            {
                count = 0;
                JOB jtmp = hostComputer.FirstJob;
                do
                {
                    if (jtmp.RemainProcessNum != 0)
                    {
                        jtmp.EarStartTime = VA[jtmp.JobNum][jtmp.NextProcessNum][2];
                        simulator.Machines[VA[jtmp.JobNum][jtmp.NextProcessNum][0]].ProcessJobSBH(jtmp);
                    }
                    else
                    {
                        count++;
                    }
                    jtmp = jtmp.right;
                } while (jtmp != null);
            } while (count != BASE.JOB_MAX);
            hostComputer.CalResultOfFile(file_num);
        }

        /// <summary>
        /// 初期情報の格納
        /// </summary>
        public void SetInitialInfo()
        {
            JOBMAX = BASE_ROLLING.ORIGINAL_JOB_MAX;
            TOTAL_PROCESS_NUM = 0;
            MACHINE_MAX = BASE.MACHINE_MAX;
            simulator.AllProcessTime = 0;
            simulator.AllDueTime = 0;
            //hostComputerから情報を引き継ぐ．こうしなくても使える．
            JobArrivalTime = hostComputer.ArrivalTime;
            ProcessNum = hostComputer.ProcessNum;
            DueDate = hostComputer.DueDate;
            MachineProcessNum = hostComputer.NumOfMachineProcess;
            DuePenalty = hostComputer.DuePenalty;
            JOB curJob, curJob2;
            int jNum, pNum, mNum;
            //配列の大きさを決める
            VA = new int[JOBMAX][][];
            LFT = new int[JOBMAX][][];
            DivisionProcessNum = new int[DIVISION_NUM + 1];
            JobData = new POINTER[MACHINE_MAX + 1];
            DivisionJobData = new POINTER[DIVISION_NUM + 1];
            JobProcessOrder = new POINTER[MACHINE_MAX + 1];
            LastProcessOrder = new POINTER[MACHINE_MAX + 1];
            AveProceTime = new double[MACHINE_MAX + 1];
            ProcessArrivalTime = new int[JOBMAX][];
            MinEarMachineTime = new int[MACHINE_MAX + 1];
            MachineProcessTime=new double [MACHINE_MAX+1];
            curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                jNum = curJob.JobNum;
                ProcessArrivalTime[jNum] = new int[curJob.TotalProcessNum + 1];
                VA[jNum] = new int[curJob.TotalProcessNum + 1][];
                LFT[jNum] = new int[curJob.TotalProcessNum + 1][];
                for (pNum = 0; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    LFT[jNum][pNum] = new int[JOBMAX];
                    VA[jNum][pNum] = new int[5];
                }
                curJob = curJob.right;
            }

            //基本情報の格納
            curJob = hostComputer.FirstJob;
            do
            {
                for (pNum = 1; pNum <= ProcessNum[curJob.JobNum]; pNum++)
                {
                    VA[curJob.JobNum][pNum][0] = curJob.Processes[pNum].ProcessMachineNum;   //機械番号
                    VA[curJob.JobNum][pNum][1] = curJob.Processes[pNum].ProcessTime;         //処理時間
                    AveProceTime[curJob.Processes[pNum].ProcessMachineNum] += curJob.Processes[pNum].ProcessTime;    //機械ごとの平均処理時間
                    MachineProcessTime[curJob.Processes[pNum].ProcessMachineNum] += (double)curJob.Processes[pNum].ProcessTime;
                    simulator.AllProcessTime += (double)VA[curJob.JobNum][pNum][1];//稼働率の計算で使う．

                    //初期の最早開始時刻
                    if (pNum == 1)
                    {
                        VA[curJob.JobNum][pNum][2] = JobArrivalTime[curJob.JobNum]; //投入時刻
                        ProcessArrivalTime[curJob.JobNum][pNum] = JobArrivalTime[curJob.JobNum];
                    }
                    else
                    {
                        VA[curJob.JobNum][pNum][2] = VA[curJob.JobNum][pNum - 1][2] + VA[curJob.JobNum][pNum - 1][1];  //前工程の最早開始時刻＋前工程の処理時間
                        if (BASE_ROLLING.SOL_MODE == BASE.ON)
                        {
                            MinEarMachineTime[curJob.Processes[pNum].ProcessMachineNum] = hostComputer.simulator.Machines[curJob.Processes[pNum].ProcessMachineNum].RollingPreProcessFinishTimeOfMachine;
                            ProcessArrivalTime[curJob.JobNum][pNum] = Math.Max(MinEarMachineTime[curJob.Processes[pNum].ProcessMachineNum], VA[curJob.JobNum][pNum - 1][2] + VA[curJob.JobNum][pNum - 1][1]);
                        }
                        else
                        {
                            ProcessArrivalTime[curJob.JobNum][pNum] = VA[curJob.JobNum][pNum - 1][2] + VA[curJob.JobNum][pNum - 1][1];
                        }
                    }

                    //初期の最遅終了時刻
                    curJob2 = hostComputer.FirstJob;
                    while (curJob2 != null)
                    {
                        if (curJob.JobNum == curJob2.JobNum)
                        {
                            LFT[curJob.JobNum][pNum][curJob2.JobNum] = curJob.Processes[pNum].ProcessDueDate;    //納期
                        }
                        else
                        {
                            LFT[curJob.JobNum][pNum][curJob2.JobNum] = int.MaxValue;     //前工程の最遅終了時刻-前工程の処理時間
                        }
                        curJob2 = curJob2.right;
                    }
                    TOTAL_PROCESS_NUM++;
                }
                curJob = curJob.right;
            } while (curJob != null);

            //各ジョブで処理されるジョブの情報を機械ごとに書き出しておく
            POINTER NewPtr, LastPtr;
            for (mNum = 1; mNum <= MACHINE_MAX; mNum++)
            {
                NewPtr = new POINTER();
                NewPtr.right = null;
                JobData[mNum] = NewPtr;
                LastPtr = NewPtr;
                NewPtr.left = null;

                curJob = hostComputer.FirstJob;
                while (curJob != null)
                {
                    for (pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                    {
                        if (VA[curJob.JobNum][pNum][0] == mNum)
                        {
                            if (LastPtr.JobID < 0)
                            {
                                LastPtr.JobID = curJob.JobNum;
                                LastPtr.ProcessID = pNum;
                                LastPtr.ProcessTime = VA[curJob.JobNum][pNum][1];
                                LastPtr.MachineID = mNum;
                                LastPtr.ArrivalTime = VA[curJob.JobNum][pNum][2];
                            }
                            else
                            {
                                NewPtr = new POINTER();
                                NewPtr.right = null;
                                LastPtr.right = NewPtr;
                                NewPtr.left = LastPtr;
                                LastPtr = NewPtr;

                                LastPtr.JobID = curJob.JobNum;
                                LastPtr.ProcessID = pNum;
                                LastPtr.ProcessTime = VA[curJob.JobNum][pNum][1];
                                LastPtr.MachineID = mNum;
                                LastPtr.ArrivalTime = VA[curJob.JobNum][pNum][2];
                            }
                        }
                    }
                    curJob = curJob.right;
                }
                if (JobData[mNum].JobID < 0)
                {
                    JobData[mNum] = null;
                }
                AveProceTime[mNum] /= (double)MachineProcessNum[mNum];
            }
            //処理順序が確定した分割グループを記録する用
            DecidedGroupID = new List<int>();
        }

        /// <summary>
        /// 分割グループを決定するメソッド
        /// </summary>
        public void DecideDevisionGroup()
        {

            int jNum, pNum, sNum, mNum;
            CalBottleneckRate();
            sNum = 1;
            foreach (List<int> list in DivisionMachine)
            {
                NewPtr = new POINTER();
                NewPtr.right = null;
                DivisionJobData[sNum] = NewPtr;
                LastPtr = NewPtr;
                NewPtr.left = null;
                foreach (int m in list)
                {
                    POINTER TmpPtr = JobData[m];
                    while (TmpPtr != null)
                    {
                        VA[TmpPtr.JobID][TmpPtr.ProcessID][4] = sNum;
                        DivisionProcessNum[sNum]++;
                        if (LastPtr.JobID < 0)
                        {
                            LastPtr.JobID = TmpPtr.JobID;
                            LastPtr.ProcessID = TmpPtr.ProcessID;
                            LastPtr.ProcessTime = VA[TmpPtr.JobID][TmpPtr.ProcessID][1];
                            LastPtr.MachineID = VA[TmpPtr.JobID][TmpPtr.ProcessID][0];
                            LastPtr.ArrivalTime = VA[TmpPtr.JobID][TmpPtr.ProcessID][2];
                        }
                        else
                        {
                            NewPtr = new POINTER();
                            NewPtr.right = null;
                            LastPtr.right = NewPtr;
                            NewPtr.left = LastPtr;
                            LastPtr = NewPtr;

                            LastPtr.JobID = TmpPtr.JobID;
                            LastPtr.ProcessID = TmpPtr.ProcessID;
                            LastPtr.ProcessTime = VA[TmpPtr.JobID][TmpPtr.ProcessID][1];
                            LastPtr.MachineID = VA[TmpPtr.JobID][TmpPtr.ProcessID][0];
                            LastPtr.ArrivalTime = VA[TmpPtr.JobID][TmpPtr.ProcessID][2];
                        }
                        TmpPtr = TmpPtr.right;
                    }
                }
                if (DivisionJobData[sNum].JobID < 0)
                {
                    DivisionJobData[sNum] = null;
                }
                sNum++;
            }

            //DivisionGroupAndMachineEachOrderに最適化可能な順序を保存する．
            DivisionGroupAndMachineEachOrder = new int[DIVISION_NUM + 1][][];
            for (sNum = 1; sNum <= DIVISION_NUM; sNum++)
            {
                DivisionGroupAndMachineEachOrder[sNum] = new int[MACHINE_MAX + 1][];
                for (mNum = 1; mNum <= MACHINE_MAX; mNum++)
                {
                    DivisionGroupAndMachineEachOrder[sNum][mNum] = new int[MachineProcessNum[mNum] + 1];
                }
            }
            for (sNum = 1; sNum <= DIVISION_NUM; sNum++)
            {
                int[] ProcessCount = new int[MACHINE_MAX + 1];
                POINTER TmpPtr = DivisionJobData[sNum];
                while (TmpPtr != null)
                {
                    ProcessCount[TmpPtr.MachineID]++;
                    DivisionGroupAndMachineEachOrder[sNum][TmpPtr.MachineID][ProcessCount[TmpPtr.MachineID]] = ProcessCount[TmpPtr.MachineID];
                    TmpPtr = TmpPtr.right;
                }
            }
        }

        /// <summary>
        /// 初期状態のボトルネック度計算用メソッド
        /// </summary>
        public void CalBottleneckRate()
        {
            int pNum, sNum, mNum, copy;
            JOB curJob;
            copy = DIVISION_NUM;
            if (DIVISION_NUM != BASE.MACHINE_MAX ||DIVISION_PREATC_MODE==BASE.ON|| BASE.MACHINE_MAX!= CalCrowdedTimeNum)
            {
                DIVISION_NUM = BASE.MACHINE_MAX;
                DivisionJobData = new POINTER[DIVISION_NUM + 1];
                DivisionProcessNum = new int[DIVISION_NUM + 1];
                DivisionMachine = new List<List<int>>();
                for (mNum = 1; mNum <= MACHINE_MAX; mNum++)
                {
                    List<int> Tmp = new List<int>();
                    Tmp.Add(mNum);
                    DivisionMachine.Add(Tmp);

                    POINTER TmpPtr = JobData[mNum];
                    while (TmpPtr != null)
                    {
                        VA[TmpPtr.JobID][TmpPtr.ProcessID][4] = mNum;
                        TmpPtr = TmpPtr.right;
                    }
                }
                //DevisionJobData[]に情報格納
                POINTER NewPtr, LastPtr;
                for (sNum = 1; sNum <= DIVISION_NUM; sNum++)
                {
                    NewPtr = new POINTER();
                    NewPtr.right = null;
                    DivisionJobData[sNum] = NewPtr;
                    LastPtr = NewPtr;
                    NewPtr.left = null;
                    curJob = hostComputer.FirstJob;
                    while (curJob != null)
                    {
                        for (pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                        {
                            if (sNum == VA[curJob.JobNum][pNum][4])
                            {
                                DivisionProcessNum[sNum]++;
                                if (LastPtr.JobID < 0)
                                {
                                    LastPtr.JobID = curJob.JobNum;
                                    LastPtr.ProcessID = pNum;
                                    LastPtr.ProcessTime = VA[curJob.JobNum][pNum][1];
                                    LastPtr.MachineID = VA[curJob.JobNum][pNum][0];
                                }
                                else
                                {
                                    NewPtr = new POINTER();
                                    NewPtr.right = null;
                                    LastPtr.right = NewPtr;
                                    NewPtr.left = LastPtr;
                                    LastPtr = NewPtr;

                                    LastPtr.JobID = curJob.JobNum;
                                    LastPtr.ProcessID = pNum;
                                    LastPtr.ProcessTime = VA[curJob.JobNum][pNum][1];
                                    LastPtr.MachineID = VA[curJob.JobNum][pNum][0];
                                }
                            }
                        }
                        curJob = curJob.right;
                    }
                    if (DivisionJobData[sNum].JobID < 0)
                    {
                        DivisionJobData[sNum] = null;
                    }
                }

                //DivisionGroupAndMachineEachOrderに最適化可能な順序を保存する．
                DivisionGroupAndMachineEachOrder = new int[DIVISION_NUM + 1][][];
                for (sNum = 1; sNum <= DIVISION_NUM; sNum++)
                {
                    DivisionGroupAndMachineEachOrder[sNum] = new int[MACHINE_MAX + 1][];
                    for (mNum = 1; mNum <= MACHINE_MAX; mNum++)
                    {
                        DivisionGroupAndMachineEachOrder[sNum][mNum] = new int[MachineProcessNum[mNum] + 1];
                    }
                }
                for (sNum = 1; sNum <= DIVISION_NUM; sNum++)
                {
                    int[] ProcessCount = new int[MACHINE_MAX + 1];
                    POINTER TmpPtr = DivisionJobData[sNum];
                    while (TmpPtr != null)
                    {
                        ProcessCount[TmpPtr.MachineID]++;
                        DivisionGroupAndMachineEachOrder[sNum][TmpPtr.MachineID][ProcessCount[TmpPtr.MachineID]] = ProcessCount[TmpPtr.MachineID];
                        TmpPtr = TmpPtr.right;
                    }
                }

                VAPerIndividual = new int[1][][][];
                LFTPerIndividual = new int[1][][][];
                CompletionTimeCurrent = new double[JOBMAX];

                //現在の離接グラフにおける全ジョブの処理完了時刻を記録しておく．
                curJob = hostComputer.FirstJob;
                while (curJob != null)
                {
                    CompletionTimeCurrent[curJob.JobNum] = VA[curJob.JobNum][curJob.TotalProcessNum][2] + VA[curJob.JobNum][curJob.TotalProcessNum][1];
                    curJob = curJob.right;
                }

                double[] Fitness = new double[MACHINE_MAX + 1];
                double[] Priority = new double[TOTAL_PROCESS_NUM];
                for (pNum = 0; pNum < TOTAL_PROCESS_NUM; pNum++)
                {
                    Priority[pNum] = 0.5;
                }
                for (mNum = 1; mNum <= MACHINE_MAX; mNum++)
                {
                    DivisionID = mNum;
                    SbhRun(0, Priority);
                    Fitness[mNum] = Func1;
                }

                //評価値が一番高い分割グループを特定する．
                double[] TmpFitness = (double[])Fitness.Clone();
                int[] TmpMachineRank = new int[MACHINE_MAX + 1];
                MachineFitness = (double[])Fitness.Clone();
                Array.Sort(TmpFitness);
                MaxFitness = TmpFitness[MACHINE_MAX];
                for (sNum = MACHINE_MAX; sNum >= 1; sNum--)
                {
                    for (int ssNum = 1; ssNum <= MACHINE_MAX; ssNum++)
                    {
                        if (!DecidedGroupID.Contains(ssNum) && Fitness[ssNum] == TmpFitness[sNum])
                        {

                            TmpMachineRank[MACHINE_MAX + 1 - sNum] = ssNum;
                            DecidedGroupID.Add(ssNum);
                            break;
                        }
                    }
                }
                DIVISION_NUM = copy;
                DecidedGroupID.Clear();
                DivisionJobData = new POINTER[DIVISION_NUM + 1];
                DivisionProcessNum = new int[DIVISION_NUM + 1];
                DivisionMachine = new List<List<int>>();
                for (sNum = 1; sNum <= DIVISION_NUM; sNum++)
                {
                    List<int> list = new List<int>();
                    for (mNum = 1; mNum <= MACHINE_MAX; mNum++)
                    {
                        if (Math.Ceiling((double)mNum * (double)DIVISION_NUM / (double)MACHINE_MAX) == (double)sNum)
                        {
                            list.Add(TmpMachineRank[mNum]);
                        }
                    }
                    DivisionMachine.Add(list);
                }
            }
            else
            {
                DivisionJobData = new POINTER[DIVISION_NUM + 1];
                DivisionProcessNum = new int[DIVISION_NUM + 1];
                DivisionMachine = new List<List<int>>();
                for (mNum = 1; mNum <= MACHINE_MAX; mNum++)
                {
                    List<int> list = new List<int> { mNum };
                    DivisionMachine.Add(list);
                }
            }
        }

        ///
        ///初期のボトルネックランキング順に処理順序を決定するメソッド
        ///
        public void Search()
        {
            int pNum, jjNum;
            JOB curJob;
            int[][][][] BestVA = new int[DIVISION_NUM + 1][][][];
            int[][][][] BestLFT = new int[DIVISION_NUM + 1][][][];
            VAPerIndividual = new int[NOMAL_GA.POPULATION][][][];
            LFTPerIndividual = new int[NOMAL_GA.POPULATION][][][];
            CompletionTimeCurrent = new double[JOBMAX];

            //現在の離接グラフにおける全ジョブの処理完了時刻を記録しておく．
            curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                CompletionTimeCurrent[curJob.JobNum] = VA[curJob.JobNum][curJob.TotalProcessNum][2] + VA[curJob.JobNum][curJob.TotalProcessNum][1];
                curJob = curJob.right;
            }

            //NN用
            CurrentMaxProcessTime = 0;
            foreach (int mNum in DivisionMachine[DivisionID-1])
            {
                CurrentMaxProcessTime += MachineProcessTime[mNum];
            }
            if (DecidedGroupID.Count != 0)
            {
                foreach (int dNum in DecidedGroupID)
                {
                    foreach (int mNum in DivisionMachine[dNum-1])
                    {
                        CurrentMaxProcessTime += MachineProcessTime[mNum];
                    }
                }
            }

            simulator.sbhga[DivisionID].StartNomalGA(DivisionProcessNum[DivisionID]);
            //情報を保存する．
            curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                for (pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    VA[curJob.JobNum][pNum][2] = VAPerIndividual[simulator.sbhga[DivisionID].BestIndividual][curJob.JobNum][pNum][2];
                    VA[curJob.JobNum][pNum][3] = VAPerIndividual[simulator.sbhga[DivisionID].BestIndividual][curJob.JobNum][pNum][3];
                    for (jjNum = 0; jjNum < JOBMAX; jjNum++)
                    {
                        LFT[curJob.JobNum][pNum][jjNum] = LFTPerIndividual[simulator.sbhga[DivisionID].BestIndividual][curJob.JobNum][pNum][jjNum];
                    }
                }
                curJob = curJob.right;
            }
            SetJobOrder(DivisionID - 1);

            //処理順序が決まった分割グループを記録する．
            DecidedGroupID.Add(DivisionID);
        }

        /// <summary>
        /// 機械ごとに処理順を決定しボトルネック機械を特定する．
        /// </summary>
        public void SearchByGA()
        {
            int sNum, pNum, jjNum;
            JOB curJob;
            int[][][][] BestVA = new int[DIVISION_NUM + 1][][][];
            int[][][][] BestLFT = new int[DIVISION_NUM + 1][][][];
            VAPerIndividual = new int[NOMAL_GA.POPULATION][][][];
            LFTPerIndividual = new int[NOMAL_GA.POPULATION][][][];
            CompletionTimeCurrent = new double[JOBMAX];

            //現在の離接グラフにおける全ジョブの処理完了時刻を記録しておく．
            curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                CompletionTimeCurrent[curJob.JobNum] = VA[curJob.JobNum][curJob.TotalProcessNum][2] + VA[curJob.JobNum][curJob.TotalProcessNum][1];
                curJob = curJob.right;
            }

            //SBHをGAで行い，各分割グループごとの評価値を算出する．
            for (sNum = 1; sNum <= DIVISION_NUM; sNum++)
            {
                if (!DecidedGroupID.Contains(sNum))
                {
                    DivisionID = sNum;
                    simulator.sbhga[DivisionID].StartNomalGA(DivisionProcessNum[DivisionID]);
                    DivisionFunc[sNum,0] = simulator.sbhga[DivisionID].BestFitness1;
                    DivisionFunc[sNum,1] = simulator.sbhga[DivisionID].BestFitness2;
                    BestVA[sNum] = new int[JOBMAX][][];
                    BestLFT[sNum] = new int[JOBMAX][][];
                    curJob = hostComputer.FirstJob;
                    while (curJob != null)
                    {
                        BestVA[sNum][curJob.JobNum] = new int[curJob.TotalProcessNum + 1][];
                        BestLFT[sNum][curJob.JobNum] = new int[curJob.TotalProcessNum + 1][];
                        for (pNum = 0; pNum <= curJob.TotalProcessNum; pNum++)
                        {
                            BestVA[sNum][curJob.JobNum][pNum] = (int[])VAPerIndividual[simulator.sbhga[DivisionID].BestIndividual][curJob.JobNum][pNum].Clone();
                            BestLFT[sNum][curJob.JobNum][pNum] = (int[])LFTPerIndividual[simulator.sbhga[DivisionID].BestIndividual][curJob.JobNum][pNum].Clone();
                        }
                        curJob = curJob.right;
                    }
                }
            }
            //評価値が一番高い分割グループを特定する．
            SelectGroup();
            DivisionID = DivisionRanking[1];
            //情報を保存する．
            curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                for (pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    VA[curJob.JobNum][pNum][2] = BestVA[DivisionID][curJob.JobNum][pNum][2];
                    VA[curJob.JobNum][pNum][3] = BestVA[DivisionID][curJob.JobNum][pNum][3];
                    for (jjNum = 0; jjNum < JOBMAX; jjNum++)
                    {
                        LFT[curJob.JobNum][pNum][jjNum] = BestLFT[DivisionID][curJob.JobNum][pNum][jjNum];
                    }
                }
                curJob = curJob.right;
            }
            SetJobOrder(DivisionID - 1);

            //処理順序が決まった分割グループを記録する．
            DecidedGroupID.Add(DivisionID);
            DivisionFunc[DivisionID,0] = 0;
            DivisionFunc[DivisionID,1] = 0;
        }

        /// <summary>
        /// ボトルネック機械選定用メソッド
        /// </summary>
        public void SelectGroup()
        {
            int dNum, gNum;
            DivisionRanking = new int[DIVISION_NUM + 1];
            bool[] DidRanking = new bool[DIVISION_NUM+1];
            double Fitnesses;
            double min1, min2;

            for (int rankingNum = 1; rankingNum <= DIVISION_NUM; rankingNum++)
            {
                min1 = double.MinValue;
                min2 = double.MaxValue;
                //最良個体の計算かつランキングつけ
                for (dNum = 1; dNum <= DIVISION_NUM; dNum++)
                {
                    if (!DecidedGroupID.Contains(dNum))
                    {
                        Fitnesses = DivisionFunc[dNum, 0];
                        if (!DidRanking[dNum] && Fitnesses >= min1)
                        {
                            if (Fitnesses > min1)
                            {
                                min2 = double.MaxValue;
                            }
                            min1 = Fitnesses;

                            if (DivisionFunc[dNum, 1] < min2)
                            {
                                min2 = DivisionFunc[dNum, 1];
                                DivisionRanking[rankingNum] = dNum;
                            }
                        }
                    }
                }
                DidRanking[DivisionRanking[rankingNum]] = true;
            }
        }

        /// <summary>
        /// 処理順をJobProcessPtrに記録するメソッド
        /// </summary>
        public void SetJobOrder(int sNum)
        {
            POINTER NewPtr;

            foreach (int mNum in DivisionMachine[sNum])
            {
                if (JobProcessOrder[mNum] != null)
                {
                    JobProcessOrder[mNum] = null;
                    LastProcessOrder[mNum] = null;
                }
                NewPtr = new POINTER();
                JobProcessOrder[mNum] = NewPtr;
                LastProcessOrder[mNum] = NewPtr;

                POINTER Tmpptr;
                int ProcessCount = 1;
                bool LoopCheck = true;
                while (LoopCheck)
                {
                    Tmpptr = JobData[mNum];
                    while (Tmpptr != null)
                    {
                        if (VA[Tmpptr.JobID][Tmpptr.ProcessID][3] == ProcessCount)
                        {
                            if (LastProcessOrder[mNum].JobID < 0)
                            {
                                LastProcessOrder[mNum].JobID = Tmpptr.JobID; ;//ジョブ番号
                                LastProcessOrder[mNum].ProcessID = Tmpptr.ProcessID;//工程番号
                                LastProcessOrder[mNum].MachineID = VA[Tmpptr.JobID][Tmpptr.ProcessID][0];
                                LastProcessOrder[mNum].ProcessTime = VA[Tmpptr.JobID][Tmpptr.ProcessID][1];
                                LastProcessOrder[mNum].ProcessingOrder = ProcessCount;
                            }
                            else
                            {
                                NewPtr = new POINTER();
                                NewPtr.right = null;
                                LastProcessOrder[mNum].right = NewPtr;
                                NewPtr.left = LastProcessOrder[mNum];
                                LastProcessOrder[mNum] = NewPtr;

                                LastProcessOrder[mNum].JobID = Tmpptr.JobID; ;//ジョブ番号
                                LastProcessOrder[mNum].ProcessID = Tmpptr.ProcessID;//工程番号
                                LastProcessOrder[mNum].MachineID = VA[Tmpptr.JobID][Tmpptr.ProcessID][0];
                                LastProcessOrder[mNum].ProcessTime = VA[Tmpptr.JobID][Tmpptr.ProcessID][1];
                                LastProcessOrder[mNum].ProcessingOrder = ProcessCount;
                            }
                            ProcessCount++;
                            break;
                        }
                        Tmpptr = Tmpptr.right;
                    }
                    if (Tmpptr == null)
                    {
                        LoopCheck = false;
                    }
                }
                if (JobProcessOrder[mNum].JobID < 0)
                {
                    JobProcessOrder[mNum] = null;
                    LastProcessOrder[mNum] = null;
                }
            }
        }


        /// <summary>
        /// 最早開始時刻計算用メソッド
        /// </summary>
        /// <param name="popNum"></param>
        /// <param name="MachineNum"></param>
        public void CalEarliestStartTime(int[][][] VA, int MachineNum)
        {
            int i, pNum, JobData, ProcessData, checkCount, jobid, processid;
            JOB curJob;
            JobData = 0;
            ProcessData = 0;
            bool check_loop, cyclecheck, decidetime;
            int[] tmp_process_num = new int[MACHINE_MAX + 1];
            int[] tmp_job_num = new int[MACHINE_MAX + 1];
            int tmp_earliest_time = -1;
            List<int> EndMachineCheck = new List<int>();
            List<int> BottleneckMachineNum = new List<int>();
            bool[][] check;
            check = new bool[JOBMAX][];
            POINTER[] jtmp = new POINTER[MACHINE_MAX + 1];
            for (i = 1; i <= MACHINE_MAX; i++)
            {
                jtmp[i] = JobProcessOrder[i];
                if (JobProcessOrder[i] != null)
                {
                    BottleneckMachineNum.Add(i);
                }
                tmp_process_num[i] = -1;
                tmp_job_num[i] = -1;
            }
            //初期化，ボトルネック機械に含まれていないならこれが最早開始時刻である．
            curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                check[curJob.JobNum] = new bool[curJob.TotalProcessNum + 1];
                VA[curJob.JobNum][1][2] = JobArrivalTime[curJob.JobNum];
                if (VA[curJob.JobNum][1][3] == 0)
                {
                    check[curJob.JobNum][1] = true;
                }
                //第二工程以降
                for (pNum = 2; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    check[curJob.JobNum][pNum] = false;
                    VA[curJob.JobNum][pNum][2] = ProcessArrivalTime[curJob.JobNum][pNum];
                    if (check[curJob.JobNum][pNum - 1] && VA[curJob.JobNum][pNum][3] == 0)
                    {
                        check[curJob.JobNum][pNum] = true;
                    }
                }
                curJob = curJob.right;
            }

            //処理されるジョブを前から順番に最早開始時刻を求められるジョブから求めていく．
            do
            {
                checkCount = 0;
                check_loop = false;
                cyclecheck = true;
                foreach (int mNum in BottleneckMachineNum)
                {
                    tmp_earliest_time = -1;
                    if (!EndMachineCheck.Contains(mNum))//まだ最早開始時刻が未決定のジョブが存在する機械が入る．
                    {
                        while (jtmp[mNum] != null)
                        {
                            decidetime = false;
                            jobid = jtmp[mNum].JobID;
                            processid = jtmp[mNum].ProcessID;
                            check_loop = true;
                            if (processid != 1 && check[jobid][processid - 1])
                            {
                                cyclecheck = false;
                                check[jobid][processid] = true;
                                if (jtmp[mNum].left != null)
                                {
                                    tmp_earliest_time = VA[tmp_job_num[mNum]][tmp_process_num[mNum]][2] + VA[tmp_job_num[mNum]][tmp_process_num[mNum]][1];
                                }
                                if (tmp_earliest_time > VA[jobid][processid][2])
                                {
                                    VA[jobid][processid][2] = tmp_earliest_time;
                                }
                                if (processid != ProcessNum[jobid])
                                {
                                    for (pNum = processid + 1; pNum <= ProcessNum[jobid]; pNum++)
                                    {
                                        VA[jobid][pNum][2] = Math.Max(VA[jobid][pNum][2], VA[jobid][pNum - 1][2] + VA[jobid][pNum - 1][1]);
                                        if (check[jobid][pNum - 1] && VA[jobid][pNum][3] == 0)
                                        {
                                            check[jobid][pNum] = true;
                                        }
                                        else { break; }
                                    }
                                }
                                decidetime = true;
                            }
                            else if (processid == 1 && jtmp[mNum].left != null)
                            {
                                cyclecheck = false;
                                check[jobid][processid] = true;
                                tmp_earliest_time = VA[tmp_job_num[mNum]][tmp_process_num[mNum]][2] + VA[tmp_job_num[mNum]][tmp_process_num[mNum]][1];
                                if (tmp_earliest_time > VA[jobid][processid][2])
                                {
                                    VA[jobid][processid][2] = tmp_earliest_time;
                                }
                                if (processid != ProcessNum[jobid])
                                {
                                    for (pNum = processid + 1; pNum <= ProcessNum[jobid]; pNum++)
                                    {
                                        VA[jobid][pNum][2] = Math.Max(VA[jobid][pNum][2], VA    [jobid][pNum - 1][2] + VA[jobid][pNum - 1][1]);
                                        if (check[jobid][pNum - 1] && VA[jobid][pNum][3] == 0)
                                        {
                                            check[jobid][pNum] = true;
                                        }
                                        else { break; }
                                    }
                                }
                                decidetime = true;
                            }
                            else if (processid == 1 && jtmp[mNum].left == null)
                            {
                                cyclecheck = false;
                                check[jobid][processid] = true;
                                for (pNum = processid + 1; pNum <= ProcessNum[jobid]; pNum++)
                                {
                                    VA[jobid][pNum][2] = Math.Max(VA[jobid][pNum][2], VA[jobid][pNum - 1][2] + VA [jobid][pNum - 1][1]);
                                    if (check[jobid][pNum - 1] && VA[jobid][pNum][3] == 0)
                                    {
                                        check[jobid][pNum] = true;
                                    }
                                    else { break; }
                                }
                                decidetime = true;
                            }
                            else
                            {
                                if (cyclecheck)
                                {
                                    if (mNum == MachineNum)
                                    {
                                        JobData = jobid;
                                        ProcessData = processid;
                                    }
                                    checkCount++;
                                }
                                break;
                            }
                            if (decidetime)
                            {
                                tmp_job_num[mNum] = jobid;
                                tmp_process_num[mNum] = processid;
                                jtmp[mNum] = jtmp[mNum].right;
                            }
                        }
                        if (jtmp[mNum] == null)
                        {
                            EndMachineCheck.Add(mNum);
                        }
                    }
                }
                //サイクルチェック用，サイクルが検出されたらifの中に入る．
                if (check_loop && checkCount == BottleneckMachineNum.Count - EndMachineCheck.Count && checkCount != 0 && cyclecheck)
                {
                    if (BASE_SBH.CUR_LOCAL_SEARCH_MODE == BASE.ON)
                    {
                        BASE_SBH.CycleCheckMode = BASE.ON;
                        break;
                    }
                    CycleRelease(VA, JobData, ProcessData);
                    jtmp[MachineNum] = jtmp[MachineNum].left;
                }
            } while (check_loop);
        }

        /// <summary>
        /// サイクル解消用メソッド
        /// </summary>
        public void CycleRelease(int[][][]VA, int JobID, int ProcessID)
        {
            POINTER TmpPtr1, TmpPtr2, Lptr;
            POINTER NewPtr = new POINTER();
            int MachineID = VA[JobID][ProcessID][0];
            TmpPtr1 = JobProcessOrder[MachineID];
            while (TmpPtr1 != null)
            {
                if (TmpPtr1.JobID == JobID && TmpPtr1.ProcessID == ProcessID)
                {
                    break;
                }
                TmpPtr1 = TmpPtr1.right;
            }
            TmpPtr2 = LastProcessOrder[MachineID];
            //最後に追加した工程をサイクルのジョブの前に入れる．
            if (TmpPtr1.left == null)
            {
                JobProcessOrder[MachineID].left = NewPtr;
                NewPtr.right = JobProcessOrder[MachineID];
                JobProcessOrder[MachineID] = NewPtr;
            }
            else
            {
                Lptr = TmpPtr1.left;
                Lptr.right = NewPtr;
                TmpPtr1.left = NewPtr;
                NewPtr.left = Lptr;
                NewPtr.right = TmpPtr1;
            }

            NewPtr.JobID = TmpPtr2.JobID;
            NewPtr.ProcessID = TmpPtr2.ProcessID;
            NewPtr.ProcessTime = TmpPtr2.ProcessTime;
            NewPtr.MachineID = TmpPtr2.MachineID;

            LastProcessOrder[MachineID] = TmpPtr2.left;
            LastProcessOrder[MachineID].right = null;

            int ProcessCount = 1;
            POINTER TmpPtr3 = JobProcessOrder[MachineID];
            while (TmpPtr3 != null)
            {
                VA[TmpPtr3.JobID][TmpPtr3.ProcessID][3] = ProcessCount;
                ProcessCount++;
                TmpPtr3 = TmpPtr3.right;
            }
        }

        /// <summary>
        /// 最遅終了時刻を計算するメソッド
        /// </summary>
        public void CalLatestFinishTime(int popNum)
        {
            List<int> BottleneckMachineNum = new List<int>();
            int i, pNum, jobid, processid;
            JOB curJob, curJob2;
            bool check_loop;            //全ての工程の最遅終了時刻が求まったかどうかの判定
            int[] tmp_process_num = new int[MACHINE_MAX + 1];//現在考慮しているジョブの一つ手前のジョブ番号を保存しておく用
            int[] tmp_job_num = new int[MACHINE_MAX + 1];//現在考慮しているジョブの一つ手前の工程番号を保存しておく用
            POINTER[] jtmp = new POINTER[MACHINE_MAX + 1];
            bool[][] check;              //最遅終了時刻が求まっている工程を1とする．
            check = new bool[JOBMAX][];

            //初期化
            for (i = 1; i <= MACHINE_MAX; i++)
            {
                jtmp[i] = LastProcessOrder[i];
                if (JobProcessOrder[i] != null)
                {
                    BottleneckMachineNum.Add(i);
                }
                tmp_process_num[i] = -1;
                tmp_job_num[i] = -1;
            }

            curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                check[curJob.JobNum] = new bool[curJob.TotalProcessNum + 1];
                for (pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    check[curJob.JobNum][pNum] = false;
                    curJob2 = hostComputer.FirstJob;
                    while (curJob2 != null)
                    {
                        LFTPerIndividual[popNum][curJob.JobNum][pNum][curJob2.JobNum] = int.MaxValue;        //最遅終了時刻は小さいものをとるため初期に最大値を入れている．
                        curJob2 = curJob2.right;
                    }
                }

                LFTPerIndividual[popNum][curJob.JobNum][curJob.TotalProcessNum][curJob.JobNum] = Math.Max(DueDate[curJob.JobNum], VAPerIndividual[popNum][curJob.JobNum][curJob.TotalProcessNum][2] + VAPerIndividual[popNum][curJob.JobNum][curJob.TotalProcessNum][1]);//最終工程の最遅終了時刻は納期より大きければ最早終了時刻をとる．

                if (VAPerIndividual[popNum][curJob.JobNum][curJob.TotalProcessNum][3] == 0)
                {
                    check[curJob.JobNum][curJob.TotalProcessNum] = true;
                }
                for (pNum = curJob.TotalProcessNum - 1; pNum >= 1; pNum--)
                {
                    LFTPerIndividual[popNum][curJob.JobNum][pNum][curJob.JobNum] = LFTPerIndividual[popNum][curJob.JobNum][pNum + 1][curJob.JobNum] - VAPerIndividual[popNum][curJob.JobNum][pNum + 1][1];
                    if (check[curJob.JobNum][pNum + 1] && VAPerIndividual[popNum][curJob.JobNum][pNum][3] == 0)
                    {
                        check[curJob.JobNum][pNum] = true;
                    }
                }
                curJob = curJob.right;
            }

            //最終工程の最遅終了時刻から求めていく．
            if (BottleneckMachineNum.Count != 0) //ボトルネック機械とした機械があるかどうかの判定．ボトルネック機械としたならば機械の処理順にノードが繋がっているため調べる必要がある．
            {
                do
                {
                    check_loop = false;
                    List<List<List<int>>> JOBID = new List<List<List<int>>>();
                    foreach (int mNum in BottleneckMachineNum)
                    {
                        while (jtmp[mNum] != null)
                        {
                            jobid = jtmp[mNum].JobID;
                            processid = jtmp[mNum].ProcessID;
                            if (!check[jobid][processid]) //最遅終了時刻が求まっていない場合
                            {
                                check_loop = true;
                                if (jtmp[mNum].right == null)     //機械上で最後に処理されるジョブ工程
                                {
                                    if (processid != ProcessNum[jobid])      //最終工程ではない場合
                                    {
                                        if (check[jobid][processid + 1]) //同じジョブで次の工程の最遅終了時刻が求まっている場合
                                        {
                                            check[jobid][processid] = true;
                                            curJob2 = hostComputer.FirstJob;
                                            while (curJob2 != null)
                                            {
                                                if (LFTPerIndividual[popNum][jobid][processid + 1][curJob2.JobNum] != int.MaxValue)
                                                {
                                                    LFTPerIndividual[popNum][jobid][processid][curJob2.JobNum] = Math.Min(LFTPerIndividual[popNum][jobid][processid][curJob2.JobNum], LFTPerIndividual[popNum][jobid][processid + 1][curJob2.JobNum] - VAPerIndividual[popNum][jobid][processid + 1][1]);
                                                    for (pNum = processid - 1; pNum >= 1; pNum--)
                                                    {
                                                        LFTPerIndividual[popNum][jobid][pNum][curJob2.JobNum] = Math.Min(LFTPerIndividual[popNum][jobid][pNum + 1][curJob2.JobNum] - VAPerIndividual[popNum][jobid][pNum + 1][1], LFTPerIndividual[popNum][jobid][pNum][curJob2.JobNum]);
                                                        if (check[jobid][pNum + 1] && VAPerIndividual[popNum][jobid][pNum][3] == 0)
                                                        {
                                                            check[jobid][pNum] = true;
                                                        }
                                                        else { break; }
                                                    }
                                                }
                                                curJob2 = curJob2.right;
                                            }
                                        }
                                        else//同じジョブで次の工程の最遅終了時刻が求まっていない場合，このジョブ工程の最遅終了時刻を求めることができない．
                                        {
                                            break;
                                        }
                                    }
                                    else//最終工程ならば初期値と同じ
                                    {
                                        check[jobid][processid] = true;
                                        curJob2 = hostComputer.FirstJob;
                                        while (curJob2 != null)
                                        {
                                            if (LFTPerIndividual[popNum][jobid][processid][curJob2.JobNum] != int.MaxValue)
                                            {
                                                for (pNum = processid - 1; pNum >= 1; pNum--)
                                                {
                                                    LFTPerIndividual[popNum][jobid][pNum][curJob2.JobNum] = Math.Min(LFTPerIndividual[popNum][jobid][pNum + 1][curJob2.JobNum] - VAPerIndividual[popNum][jobid][pNum + 1][1], LFTPerIndividual[popNum][jobid][pNum][curJob2.JobNum]);
                                                    if (check[jobid][pNum + 1] && VAPerIndividual[popNum][jobid][pNum][3] == 0)
                                                    {
                                                        check[jobid][pNum] = true;
                                                    }
                                                    else { break; }
                                                }
                                            }
                                            curJob2 = curJob2.right;
                                        }
                                    }
                                }
                                else////機械上で最後に処理されるジョブ工程ではない
                                {
                                    if (processid == ProcessNum[jobid])//最終工程ならば
                                    {
                                        check[jobid][processid] = true;
                                        curJob2 = hostComputer.FirstJob;
                                        while (curJob2 != null)
                                        {
                                            if (LFTPerIndividual[popNum][tmp_job_num[mNum]][tmp_process_num[mNum]][curJob2.JobNum] != int.MaxValue)
                                            {
                                                LFTPerIndividual[popNum][jobid][processid][curJob2.JobNum] = LFTPerIndividual[popNum][tmp_job_num[mNum]][tmp_process_num[mNum]][curJob2.JobNum] - VAPerIndividual[popNum][tmp_job_num[mNum]][tmp_process_num[mNum]][1];
                                                for (pNum = processid - 1; pNum >= 1; pNum--)
                                                {
                                                    LFTPerIndividual[popNum][jobid][pNum][curJob2.JobNum] = Math.Min(LFTPerIndividual[popNum][jobid][pNum + 1][curJob2.JobNum] - VAPerIndividual[popNum][jobid][pNum + 1][1], LFTPerIndividual[popNum][jobid][pNum][curJob2.JobNum]);
                                                    if (check[jobid][pNum + 1] && VAPerIndividual[popNum][jobid][pNum][3] == 0)
                                                    {
                                                        check[jobid][pNum] = true;
                                                    }
                                                    else { break; }
                                                }
                                            }
                                            curJob2 = curJob2.right;
                                        }
                                    }
                                    else//最終工程じゃないならば
                                    {
                                        if (check[jobid][processid + 1])
                                        {
                                            check[jobid][processid] = true;
                                            curJob2 = hostComputer.FirstJob;
                                            while (curJob2 != null)
                                            {
                                                if (LFTPerIndividual[popNum][tmp_job_num[mNum]][tmp_process_num[mNum]][curJob2.JobNum] != int.MaxValue || LFTPerIndividual[popNum][jobid][processid + 1][curJob2.JobNum] != int.MaxValue)
                                                {
                                                    LFTPerIndividual[popNum][jobid][processid][curJob2.JobNum] = Math.Min(LFTPerIndividual[popNum][jobid][processid][curJob2.JobNum], LFTPerIndividual[popNum][tmp_job_num[mNum]][tmp_process_num[mNum]][curJob2.JobNum] - VAPerIndividual[popNum][tmp_job_num[mNum]][tmp_process_num[mNum]][1]);
                                                    LFTPerIndividual[popNum][jobid][processid][curJob2.JobNum] = Math.Min(LFTPerIndividual[popNum][jobid][processid][curJob2.JobNum], LFTPerIndividual[popNum][jobid][processid + 1][curJob2.JobNum] - VAPerIndividual[popNum][jobid][processid + 1][1]);
                                                    for (pNum = processid - 1; pNum >= 1; pNum--)
                                                    {
                                                        LFTPerIndividual[popNum][jobid][pNum][curJob2.JobNum] = Math.Min(LFTPerIndividual[popNum][jobid][pNum + 1][curJob2.JobNum] - VAPerIndividual[popNum][jobid][pNum + 1][1], LFTPerIndividual[popNum][jobid][pNum][curJob2.JobNum]);
                                                        if (check[jobid][pNum + 1] && VAPerIndividual[popNum][jobid][pNum][3] == 0)
                                                        {
                                                            check[jobid][pNum] = true;
                                                        }
                                                        else { break; }
                                                    }
                                                }
                                                curJob2 = curJob2.right;
                                            }
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                            if (check[jobid][processid])
                            {
                                tmp_job_num[mNum] = jtmp[mNum].JobID;
                                tmp_process_num[mNum] = jtmp[mNum].ProcessID;
                                jtmp[mNum] = jtmp[mNum].left;
                            }
                        }
                    }
                } while (check_loop);
            }
        }

        /// <summary>
        /// GAの優先度を使ってスケジューリングを行うメソッド．
        /// </summary>
        public void SbhRun(int popNum, double[] GAPriority)
        {
            //探索における必要配列の初期化
            ProcessCheck = new bool[DivisionProcessNum[DivisionID]];
            JOB curJob;
            VAPerIndividual[popNum] = new int[JOBMAX][][];
            LFTPerIndividual[popNum] = new int[JOBMAX][][];
            curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                VAPerIndividual[popNum][curJob.JobNum] = new int[curJob.TotalProcessNum + 1][];
                LFTPerIndividual[popNum][curJob.JobNum] = new int[curJob.TotalProcessNum + 1][];
                for (int pNum = 0; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    VAPerIndividual[popNum][curJob.JobNum][pNum] = (int[])VA[curJob.JobNum][pNum].Clone();
                    LFTPerIndividual[popNum][curJob.JobNum][pNum] = (int[])LFT[curJob.JobNum][pNum].Clone();
                }
                curJob = curJob.right;
            }
            int MachineID, ProcessJobID, ProcessProcessID;
            //スケジュール開始
            int[] ProcessCount = new int[MACHINE_MAX + 1];
            int FinishJobNum = 0;
            POINTER NewPtr;
            MachineID = 0;
            while (FinishJobNum != DivisionProcessNum[DivisionID])
            {
                CalEarliestStartTime(VAPerIndividual[popNum], MachineID);
                CalLatestFinishTime(popNum);
                MachineID = SelctMachine(VAPerIndividual[popNum]);
                ProcessCount[MachineID]++;
                int[] ID = SelectJob(MachineID, GAPriority, popNum);
                ProcessJobID = ID[0];
                ProcessProcessID = ID[1];
                //rocessJobIDは-1を返したら処理順序が決定している．                
                if (LastProcessOrder[MachineID] == null)
                {
                    NewPtr = new POINTER();
                    JobProcessOrder[MachineID] = NewPtr;
                    LastProcessOrder[MachineID] = NewPtr;
                    LastProcessOrder[MachineID].JobID = ProcessJobID;//ジョブ番号
                    LastProcessOrder[MachineID].ProcessID = ProcessProcessID;//工程番号
                    LastProcessOrder[MachineID].MachineID = VA[ProcessJobID][ProcessProcessID][0];
                    LastProcessOrder[MachineID].ProcessTime = VA[ProcessJobID][ProcessProcessID][1];
                    LastProcessOrder[MachineID].ProcessingOrder = DivisionGroupAndMachineEachOrder[DivisionID][MachineID][ProcessCount[MachineID]];
                }
                else
                {
                    NewPtr = new POINTER();
                    NewPtr.right = null;
                    LastProcessOrder[MachineID].right = NewPtr;
                    NewPtr.left = LastProcessOrder[MachineID];
                    LastProcessOrder[MachineID] = NewPtr;

                    LastProcessOrder[MachineID].JobID = ProcessJobID; ;//ジョブ番号
                    LastProcessOrder[MachineID].ProcessID = ProcessProcessID;//工程番号
                    LastProcessOrder[MachineID].MachineID = VA[ProcessJobID][ProcessProcessID][0];
                    LastProcessOrder[MachineID].ProcessTime = VA[ProcessJobID][ProcessProcessID][1];
                    LastProcessOrder[MachineID].ProcessingOrder = DivisionGroupAndMachineEachOrder[DivisionID][MachineID][ProcessCount[MachineID]];
                }
                VAPerIndividual[popNum][ProcessJobID][ProcessProcessID][3] = DivisionGroupAndMachineEachOrder[DivisionID][MachineID][ProcessCount[MachineID]];
                FinishJobNum++;
            }
            CalEarliestStartTime(VAPerIndividual[popNum], MachineID);
            CalLatestFinishTime(popNum);
            foreach (int mNum in DivisionMachine[DivisionID - 1])
            {
                JobProcessOrder[mNum] = null;
                LastProcessOrder[mNum] = null;
            }
            //スケジュール終了
            Func1=CalFitness(VAPerIndividual[popNum])[0];
            Func2 = CalFitness(VAPerIndividual[popNum])[1];
        }

        /// <summary>
        /// スケジューリングを行う機械選定用メソッド
        /// </summary>
        /// <param name="VA"></param>
        /// <returns></returns>
        public int SelctMachine(int[][][] VA)
        {
            int MachineID = 0;
            int MinFinishTime = int.MaxValue;
            int JobID = 0;
            int ProcessID = 0;
            int Count = 0;
            int[] t = new int[MACHINE_MAX + 1];
            for (int mNum = 1; mNum <= MACHINE_MAX; mNum++)
            {
                if (LastProcessOrder[mNum] != null)
                {
                    t[mNum] = VA[LastProcessOrder[mNum].JobID][LastProcessOrder[mNum].ProcessID][2] + LastProcessOrder[mNum].ProcessTime;
                }
            }
            int EST;
            POINTER jtmp = DivisionJobData[DivisionID];
            while (jtmp != null)
            {
                if (!ProcessCheck[Count])
                {
                    EST = VA[jtmp.JobID][jtmp.ProcessID][2];
                    if (EST + jtmp.ProcessTime < MinFinishTime)
                    {
                        MinFinishTime = EST + jtmp.ProcessTime;
                        JobID = jtmp.JobID;
                        ProcessID = jtmp.ProcessID;
                    }
                }
                Count++;
                jtmp = jtmp.right;
            }
            MachineID = VA[JobID][ProcessID][0];
            return MachineID;
        }

        /// <summary>
        /// 処理するジョブを決定するメソッド
        /// </summary>
        /// <param name="MachineID"></param>
        /// <param name="GAPriority"></param>
        /// <param name="popNum"></param>
        /// <returns></returns>
        public int[] SelectJob(int MachineID, double[] GAPriority, int popNum)
        {
            int ProcessJobID = -1;
            int ProcessProcessID = -1;
            int MaxEarTime = int.MinValue;
            double Iij;
            double Priority = double.MinValue;
            double AveProcessTime = 0;
            int ConfJobNum = 0;
            bool CheckRemainJob = false;
            int MachineStartTime = 0;

            if (BASE_SBH.NN_SBH_MODE == BASE.ON)
            {
                double[] JobData = new double[BASE_NN.JOB_INPUT];
                double[] ScheduleData = new double[BASE_NN.SCHDULING_INPUT];
                double[]MachineData=new double[BASE_NN.MACHINE_INPUT];
                JOB curJob;
                int CountCheck=0;
                int TardinessJobNum = 0;
                int MaxDifferTime = int.MinValue;
                int MinDifferTime = int.MaxValue;
                int MaxLatestFinishTime=int.MinValue;
                int[]ConfLFT=new int [DivisionProcessNum[DivisionID]];
                int[]LFTFinishJobNum=new int[DivisionProcessNum[DivisionID]];

                if (LastProcessOrder[MachineID] != null)
                {
                    MachineStartTime = VAPerIndividual[popNum][LastProcessOrder[MachineID].JobID][LastProcessOrder[MachineID].ProcessID][2] + LastProcessOrder[MachineID].ProcessTime;
                }
                //同じジョブが競合にならないようにするためのリスト
                List<int> jobnum = new List<int>();
                List<int> tmpjobnum = new List<int>();

                //ジョブデータの計算
                int Count = 0;
                POINTER Jtmp = DivisionJobData[DivisionID];
                POINTER ProcessJobData = new POINTER() ;
                while (Jtmp != null)
                {
                    if (!ProcessCheck[Count])
                    {
                        CheckRemainJob = true;
                        if (Jtmp.MachineID == MachineID)
                        {
                            if (jobnum.Contains(Jtmp.JobID))
                            {
                                tmpjobnum.Add(Count);
                            }
                            else
                            {
                                jobnum.Add(Jtmp.JobID);
                                ConfJobNum++;
                                MaxEarTime = Math.Max(MaxEarTime, VAPerIndividual[popNum][Jtmp.JobID][Jtmp.ProcessID][2]);
                                MaxDifferTime = Math.Max(MaxDifferTime, VAPerIndividual[popNum][Jtmp.JobID][Jtmp.ProcessID][2] - MachineStartTime);
                                MinDifferTime = Math.Min(MinDifferTime, VAPerIndividual[popNum][Jtmp.JobID][Jtmp.ProcessID][2] - MachineStartTime);
                                curJob = hostComputer.FirstJob;

                                while (curJob != null)
                                {
                                    if (LFTPerIndividual[popNum][Jtmp.JobID][Jtmp.ProcessID][curJob.JobNum] != int.MaxValue)
                                    {
                                        ConfLFT[Count] += LFTPerIndividual[popNum][Jtmp.JobID][Jtmp.ProcessID][curJob.JobNum];
                                        LFTFinishJobNum[Count]++;
                                    }
                                    curJob = curJob.right;
                                }
                                MaxLatestFinishTime = Math.Max(MaxLatestFinishTime, ConfLFT[Count]);
                                AveProcessTime += Jtmp.ProcessTime;

                                if (BASE_SBH.LEARNING_MODE == BASE.ON)
                                {
                                    if (Jtmp.JobID == JobList[MachineID - 1][0])
                                    {
                                        ProcessJobData = Jtmp;
                                        CountCheck = Count;
                                    }
                                }
                            }
                        }
                    }
                    Count++;
                    Jtmp = Jtmp.right;
                }

                //スケジュールデータの計算
                curJob=hostComputer.FirstJob;
                while (curJob != null)
                {
                    if (VAPerIndividual[popNum][curJob.JobNum][curJob.TotalProcessNum][2] + VAPerIndividual[popNum][curJob.JobNum][curJob.TotalProcessNum][1] - DueDate[curJob.JobNum] > 0)
                    {
                        TardinessJobNum++;
                    }
                    curJob = curJob.right;
                }


                ///優先度を計算し，処理するジョブを決定する．
                if (CheckRemainJob)
                {
                    Count = 0;
                    Jtmp = DivisionJobData[DivisionID];
                    while (Jtmp != null)
                    {
                        if (!tmpjobnum.Contains(Count) && !ProcessCheck[Count] && Jtmp.MachineID == MachineID)
                        {
                            int JobID = Jtmp.JobID;
                            int ProcessID=Jtmp.ProcessID;
                            int JobEarStartTime = VAPerIndividual[popNum][JobID][ProcessID][2];

                            ////////////////////ジョブの入力情報の格納////////////////////
                            //最早開始時刻
                            JobData[BASE_NN.EAR_START_TIME] = (double)JobEarStartTime / CurrentMaxProcessTime;

                            //最遅終了時刻とその個数
                            JobData[BASE_NN.TOTAL_LATEST_FINISH_TIME] = (double)ConfLFT[Count] / (double)(BASE.JOB_MAX*BASE.PROCESS_TIME_MAX*BASE.DUE_MAX);
                            JobData[BASE_NN.LATEST_FINISH_JOB_NUM] = (double)LFTFinishJobNum[Count] / (double)MachineProcessNum[MachineID];

                            //工程番号
                            JobData[BASE_NN.PROCESS_NUM] = (double)ProcessID / (double)ProcessNum[JobID];

                            //納期係数
                            //JobData[BASE_NN.DUE_PENALTY_SBH] = DuePenalty[JobID] / BASE.DUE_PENALTY_MAX;

                            //機械の処理開始時刻と最早開始時刻の差
                            //int differtime = JobEarStartTime - MachineStartTime;
                            //if (differtime > 0)
                            //{
                            //    JobData[BASE_NN.PLUS_DIFFER_TIME] = (double)differtime / (double)MaxDifferTime;
                            //    JobData[BASE_NN.MINUS_DIFFER_TIME] = 0;
                            //}
                            //else if (differtime == 0)
                            //{
                            //    JobData[BASE_NN.PLUS_DIFFER_TIME] = 0;
                            //    JobData[BASE_NN.MINUS_DIFFER_TIME] = 0;
                            //}
                            //else
                            //{
                            //    JobData[BASE_NN.PLUS_DIFFER_TIME] = 0;
                            //    JobData[BASE_NN.MINUS_DIFFER_TIME] = (double)differtime / (double)MinDifferTime;
                            //}
                            ////////////////////ジョブの入力情報の格納////////////////////

                            ////////////////////スケジュールの入力情報の格納////////////////////
                            ScheduleData[BASE_NN.CONFLICT_NUM] = (double)ConfJobNum / (double)MachineProcessNum[MachineID];
                            ScheduleData[BASE_NN.TARDINESS_JOB_NUM] = (double)TardinessJobNum / (double)BASE.JOB_MAX;
                            ScheduleData[BASE_NN.AVE_PROCESS_TIME] = (double)AveProceTime[MachineID] / (double)BASE.PROCESS_TIME_MAX;
                            ////////////////////スケジュールの入力情報の格納////////////////////

                            ////////////////////機械の入力情報の格納////////////////////
                            MachineData[BASE_NN.NOT_DECIDE_MACHINE_NUM] = (double)(DIVISION_NUM - DecidedGroupID.Count) / (double)DIVISION_NUM;
                            MachineData[BASE_NN.BOTTLENECK_RATE] = MachineFitness[MachineID] / MaxFitness;
                            ////////////////////機械の入力情報の格納////////////////////

                            ////////////////////出力計算////////////////////
                            if (BASE_SBH.LEARNING_MODE == BASE.ON)
                            {
                                if (Jtmp.JobID == JobList[MachineID - 1][0])
                                {
                                    Priority = 1.0;
                                }
                                else
                                {
                                    double ESTGap = Math.Max(1.0,(double)(VAPerIndividual[popNum][Jtmp.JobID][Jtmp.ProcessID][2]- VAPerIndividual[popNum][Jtmp.JobID][Jtmp.ProcessID][2]));
                                    double LFTGap = Math.Max(1.0, (double)(ConfLFT[Count] - ConfLFT[CountCheck]));
                                    Priority = 0.8/ESTGap/LFTGap;
                                }
                            }
                            ////////////////////出力計算////////////////////
                            SetConfJobData(JobData, ScheduleData, MachineData,Jtmp,Priority);

                            if(BASE_SBH.LEARNING_MODE == BASE.ON)
                            {
                                if (Jtmp.JobID == JobList[MachineID - 1][0])
                                {
                                    ProcessJobID = Jtmp.JobID;
                                    ProcessProcessID = Jtmp.ProcessID;
                                    CountCheck = Count;
                                }
                            }
                        }
                        Count++;
                        Jtmp = Jtmp.right;
                    }
                    if(BASE_SBH.LEARNING_MODE == BASE.ON)
                    {
                        RecordTeaData(ConfJobNum, MachineID);
                        JobList[MachineID - 1].RemoveAt(0);
                    }
                    if (BASE_SBH.SOLVE_NN_MODE == BASE.ON)
                    {
                        double curPriority;
                        double maxPriority = double.MinValue;
                        //競合ジョブデータを扱いやすいように参照ごと移し替え
                        ConfJobDatum = simulator.ConfJobDatum;

                        //コンフリクトジョブで最もどのジョブが優先度が高いかNNで計算
                        Count = 0;
                        int confJobNum = 0;
                        Jtmp = DivisionJobData[DivisionID];
                        while (Jtmp != null)
                        {
                            if (!tmpjobnum.Contains(Count) && !ProcessCheck[Count] && Jtmp.MachineID == MachineID)
                            {
                                //入力情報をセットする
                                SetInputUnits(confJobNum);

                                //NNによる計算を行う
                                curPriority = CalJobNNPri(confJobNum);

                                //いい結果なら更新する
                                if (curPriority > maxPriority)
                                {
                                    ProcessJobID = ConfJobDatum[confJobNum].JobNum;
                                    ProcessProcessID = ConfJobDatum[confJobNum].ProcessNum;
                                    maxPriority = curPriority;
                                    CountCheck = Count;
                                }
                                confJobNum++;
                            }
                            Count++;
                            Jtmp = Jtmp.right;
                        }
                        ConfJobDatum.Clear();
                    }
                    ProcessCheck[CountCheck] = true;
                }
            }
            else
            {
                if (LastProcessOrder[MachineID] != null)
                {
                    MachineStartTime = VAPerIndividual[popNum][LastProcessOrder[MachineID].JobID][LastProcessOrder[MachineID].ProcessID][2] + LastProcessOrder[MachineID].ProcessTime;
                }
                //同じジョブが競合にならないようにするためのリスト
                List<int> jobnum = new List<int>();
                List<int> tmpjobnum = new List<int>();
                int Count = 0;
                POINTER Jtmp = DivisionJobData[DivisionID];
                //競合を絞る用
                List<int> ArrivalJobID = new List<int>();
                List<int> NotArrivalJobID = new List<int>();
                while (Jtmp != null)
                {
                    if (!ProcessCheck[Count])
                    {
                        CheckRemainJob = true;
                        if (Jtmp.MachineID == MachineID)
                        {
                            if (jobnum.Contains(Jtmp.JobID))
                            {
                                tmpjobnum.Add(Count);
                            }
                            else
                            {
                                if (NARROW_CONFLICT_MODE)
                                {
                                    if (ProcessArrivalTime[Jtmp.JobID][Jtmp.ProcessID] > MachineStartTime)
                                    {
                                        NotArrivalJobID.Add(Jtmp.JobID);
                                    }
                                    else
                                    {
                                        ArrivalJobID.Add(Jtmp.JobID);
                                    }
                                }
                                jobnum.Add(Jtmp.JobID);
                                MaxEarTime = Math.Min(MaxEarTime, VAPerIndividual[popNum][Jtmp.JobID][Jtmp.ProcessID][2] + Jtmp.ProcessTime);
                                AveProcessTime += Jtmp.ProcessTime;
                                ConfJobNum++;
                            }
                        }
                    }
                    Count++;
                    Jtmp = Jtmp.right;
                }
                if (ArrivalJobID.Count == 0)
                {
                    NotArrivalJobID.Clear();
                }
                ///優先度を計算し，処理するジョブを決定する．
                if (CheckRemainJob)
                {
                    AveProcessTime /= (double)ConfJobNum;
                    Count = 0;
                    int CountCheck = 0;
                    Jtmp = DivisionJobData[DivisionID];
                    while (Jtmp != null)
                    {
                        if (!tmpjobnum.Contains(Count) && !ProcessCheck[Count] && Jtmp.MachineID == MachineID && !NotArrivalJobID.Contains(Jtmp.JobID))
                        {
                            Iij = CalPriority(popNum, GAPriority[Count], AveProcessTime, MachineStartTime, Jtmp.JobID, Jtmp.ProcessID);
                            if (Iij > Priority)
                            {
                                Priority = Iij;
                                ProcessJobID = Jtmp.JobID;
                                ProcessProcessID = Jtmp.ProcessID;
                                CountCheck = Count;
                            }
                        }
                        Count++;
                        Jtmp = Jtmp.right;
                    }
                    ProcessCheck[CountCheck] = true;
                }
            }
            int[] ID = new int[2];
            ID[0] = ProcessJobID;
            ID[1] = ProcessProcessID;
            return ID;
        }

        /// <summary>
        /// ジョブ選択ルールのメソッド
        /// </summary>
        /// <param name="popNum"></param>
        /// <param name="w"></param>
        /// <param name="AveProcessTime"></param>
        /// <param name="min_r"></param>
        /// <param name="JobID"></param>
        /// <param name="ProcessID"></param>
        /// <returns></returns>
        public double CalPriority(int popNum, double w, double AveProcessTime, int min_r, int JobID, int ProcessID) //優先度の算出
        {
            double I = 0;
            int jNum;
            int MachineID = VAPerIndividual[popNum][JobID][ProcessID][0];
            JOB curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                jNum = curJob.JobNum;
                if (LFTPerIndividual[popNum][JobID][ProcessID][jNum] != int.MaxValue)//各ジョブに対する工程納期がある時
                {
                    switch (RULE_MODE)
                    {
                        case 0://初期のルール
                            I += Math.Exp(-Math.Max(0, ((double)LFTPerIndividual[popNum][JobID][ProcessID][jNum] - (double)VAPerIndividual[popNum][JobID][ProcessID][1] + B * ((double)(VAPerIndividual[popNum][JobID][ProcessID][2] - min_r)))) / K / AveProceTime[MachineID]) / (double)VAPerIndividual[popNum][JobID][ProcessID][1];
                            break;
                        case 1://ATCstd
                            I += Math.Exp(-((double)LFTPerIndividual[popNum][JobID][ProcessID][jNum] - (double)VAPerIndividual[popNum][JobID][ProcessID][1] - (double)min_r) / K / AveProceTime[MachineID]) / (double)VAPerIndividual[popNum][JobID][ProcessID][1];
                            break;
                        case 2://X-RM
                            I += (Math.Exp(-((double)LFTPerIndividual[popNum][JobID][ProcessID][jNum] - (double)VAPerIndividual[popNum][JobID][ProcessID][1] - (double)min_r) / K / AveProceTime[MachineID]) / (double)VAPerIndividual[popNum][JobID][ProcessID][1]) * (1.0 - B * Math.Max(0, (double)(VAPerIndividual[popNum][JobID][ProcessID][2] - min_r)) / AveProcessTime);
                            Console.WriteLine(1.0 - B * Math.Max(0, (double)(VAPerIndividual[popNum][JobID][ProcessID][2] - min_r)) / AveProcessTime);
                            break;
                        case 3://COVERT
                            I += Math.Max(0, 1.0 - ((double)LFTPerIndividual[popNum][JobID][ProcessID][jNum] - (double)VAPerIndividual[popNum][JobID][ProcessID][1] - (double)min_r) / K / AveProceTime[MachineID]) / (double)VAPerIndividual[popNum][JobID][ProcessID][1];
                            break;
                        case 4://EDD
                            I = Math.Max(I, 1.0 / (double)LFTPerIndividual[popNum][JobID][ProcessID][jNum]);
                            break;
                        case 5://ATCp&s
                            I += Math.Exp(-((double)LFTPerIndividual[popNum][JobID][ProcessID][jNum] - (double)VAPerIndividual[popNum][JobID][ProcessID][1] + B * Math.Max(0, (double)(VAPerIndividual[popNum][JobID][ProcessID][2] - min_r))) / K / AveProceTime[MachineID]) / (double)VAPerIndividual[popNum][JobID][ProcessID][1];
                            break;
                    }
                }
                curJob = curJob.right;
            }
            I = Math.Pow(w, BASE.GA_RATIO) * Math.Pow(I, 1.0 - BASE.GA_RATIO);
            return I;
        }

        /// <summary>
        /// 入力情報のみセットする
        /// </summary>
        /// <param name="confJobNum"></param>
        private void SetInputUnits(int confJobNum)
        {
            double[] inputUnits = ConfJobDatum[confJobNum].InputUnits;
            for (int uNum = 0; uNum < BASE_NN.INPUT_UNIT; uNum++)
            {
                UnitInfo[0, uNum] = inputUnits[uNum];
            }
        }

        /// <summary>
        /// NNによる計算を行う
        /// </summary>
        /// <param name="confJNum"></param>
        private double CalJobNNPri(int confJobNum)
        {
            int nUnitMax, wUnitMax;
            double unitInfo, boundaryValue;

            //扱いやすいように参照ごと代入
            LayorMax = simulator.LayorMax;
            NNStructure = simulator.NNStructure;
            double[,] BatchNormalDis=BASE_SBH.BatchNormalDis;
            double[,] BatchNormalAve=BASE_SBH.BatchNormalAve;
            
            if (BASE_NN.SOL_MODE == BASE.ON)
            {
                NNWeights = BASE_SBH.NNweight;
            }
            else
            {
                NNWeights = simulator.NNWeights;
            }

            //各層の出力値の計算（１からであることに注意）
            if (BASE_NN.NNT_METHOD == BASE_NN.NNT_SA|| BASE_NN.NNT_METHOD == BASE_NN.NNT_GA)
            {
                for (int lNum = 1; lNum < LayorMax; lNum++)
                {
                    nUnitMax = NNStructure[lNum];
                    wUnitMax = NNStructure[lNum - 1];

                    //NNの出力値を計算
                    for (int nNum = 0; nNum < nUnitMax; nNum++)
                    {
                        //i層j番ユニットの出力＝総和(i-1層k番ユニットの出力*i-1層j番ユニットとk番ユニット間の重み)+重み[i,j,0]（バイアス）
                        boundaryValue = NNWeights[lNum, nNum, 0];
                        unitInfo = boundaryValue;

                        //まずは中間層ユニット各々のの出力値，そのあとに出力層，ユニットデータは以下で更新している
                        for (int wNum = 0; wNum < wUnitMax; wNum++)
                        {
                            unitInfo += UnitInfo[lNum - 1, wNum] * NNWeights[lNum, nNum, wNum + 1];
                        }

                        //dropout使用時
                        if (BASE_NN.CAN_DROP_OUT)
                        {
                            if (lNum == 1)
                            {
                                unitInfo = (double)(unitInfo * 0.8);
                            }
                            else
                            {
                                unitInfo = (double)(unitInfo * 0.5);
                            }
                        }

                        //活性化関数に入れる，ただし出力はシグモイド
                        if (lNum != LayorMax - 1)
                        {
                            unitInfo = UTIL.ReLUFunction(unitInfo);
                        }

                        //出力層であるならばシグモイド関数
                        if (lNum == LayorMax - 1)
                        {
                            unitInfo = UTIL.SigmoidFunction(unitInfo);
                        }

                        //出力値＝次の層のユニット情報とする
                        UnitInfo[lNum, nNum] = unitInfo;
                    }
                }
            }
            else
            {
                for (int lNum = 1; lNum < LayorMax; lNum++)
                {
                    nUnitMax = NNStructure[lNum];
                    wUnitMax = NNStructure[lNum - 1];

                    //NNの出力値を計算
                    for (int nNum = 0; nNum < nUnitMax; nNum++)
                    {
                        //i層j番ユニットの出力＝総和(i-1層k番ユニットの出力*i-1層j番ユニットとk番ユニット間の重み)+重み[i,j,0]（バイアス）
                        boundaryValue = NNWeights[lNum, nNum, 0];
                        unitInfo = boundaryValue;

                        //まずは中間層ユニット各々のの出力値，そのあとに出力層，ユニットデータは以下で更新している
                        for (int wNum = 0; wNum < wUnitMax; wNum++)
                        {
                            unitInfo += UnitInfo[lNum - 1, wNum] * NNWeights[lNum, nNum, wNum + 1];
                        }

                        //dropout使用時
                        if (BASE_NN.CAN_DROP_OUT)
                        {
                            if (lNum == 1)
                            {
                                unitInfo = (double)(unitInfo * 0.8);
                            }
                            else
                            {
                                unitInfo = (double)(unitInfo * 0.5);
                            }
                        }

                        //活性化関数に入れる，ただし出力はシグモイド
                        if (lNum != LayorMax - 1)
                        {
                            unitInfo = UTIL.ReLUFunction(unitInfo);

                            //バッチノーマライゼーション（正規化のこと）
                            unitInfo = (unitInfo - BatchNormalAve[lNum, nNum]) / BatchNormalDis[lNum, nNum];
                        }

                        //出力層であるならばシグモイド関数
                        if (lNum == LayorMax - 1)
                        {
                            unitInfo = UTIL.SigmoidFunction(unitInfo);
                        }

                        //出力値＝次の層のユニット情報とする
                        UnitInfo[lNum, nNum] = unitInfo;
                    }
                }
            }

            //出力層の出力値が大きいなら（JobData[NN.IN_UNIT]はGAの優先度），ジョブ情報，優先度を更新
            ConfJobDatum[confJobNum].Priority = UnitInfo[LayorMax - 1, 0];
            return ConfJobDatum[confJobNum].Priority;
        }


        /// <summary>
        /// 離接グラフを評価するメソッド
        /// </summary>
        /// <param name="popNum"></param>
        /// <returns></returns>
        public double[] CalFitness(int[][][] VA)
        {
            double[] Fitness = new double[2];
            double CompletionTime;
            JOB curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                CompletionTime = (double)(VA[curJob.JobNum][curJob.TotalProcessNum][2] + VA[curJob.JobNum][curJob.TotalProcessNum][1]);
                Fitness[0] += DuePenalty[curJob.JobNum] * (CompletionTime - (double)CompletionTimeCurrent[curJob.JobNum]) * Math.Exp(-Math.Max(0, ((double)DueDate[curJob.JobNum] - CompletionTime) / ParameterK));
                Fitness[1] += DuePenalty[curJob.JobNum] * Math.Max(0,((double)DueDate[curJob.JobNum] - CompletionTime));
                curJob = curJob.right;
            }
            return Fitness;
        }

        /// <summary>
        /// 既に最適化され処理順が決まっている機械を再度最適化するメソッド
        /// </summary>
        public void ReScheduling()//一度決めた処理順を再度決めなおす処理
        {
            int pNum, DecidedGroupNum;
            int[,] tmpVaryArray = new int[JOBMAX, BASE.PROCESS_MAX + 1];
            int sNum = 0;
            DecidedGroupNum = DecidedGroupID.Count;
            while (sNum != DecidedGroupNum)
            {
                DivisionID = DecidedGroupID[sNum];
                foreach (int m in DivisionMachine[DivisionID - 1])
                {
                    JobProcessOrder[m] = null;
                    LastProcessOrder[m] = null;
                }
                POINTER Jtmp = DivisionJobData[DivisionID];
                while (Jtmp != null)
                {
                    tmpVaryArray[Jtmp.JobID, Jtmp.ProcessID] = VA[Jtmp.JobID][Jtmp.ProcessID][3];
                    VA[Jtmp.JobID][Jtmp.ProcessID][3] = 0;
                    Jtmp = Jtmp.right;
                }

                //現在の離接グラフにおける全ジョブの処理完了時刻を記録しておく．
                JOB curJob = hostComputer.FirstJob;
                while (curJob != null)
                {
                    CompletionTimeCurrent[curJob.JobNum] = VA[curJob.JobNum][curJob.TotalProcessNum][2] + VA[curJob.JobNum][curJob.TotalProcessNum][1];

                    curJob = curJob.right;
                }

                //GAで探索する．
                simulator.sbhga[DivisionID].StartNomalGA(DivisionProcessNum[DivisionID]);

                //評価値がプラスだったら処理順はそのまま，マイナスだったら探索した処理順に更新する．
                if (simulator.sbhga[DivisionID].BestFitness1 > 0)
                {
                    Jtmp = DivisionJobData[DivisionID];
                    while (Jtmp != null)
                    {
                        VA[Jtmp.JobID][Jtmp.ProcessID][3] = tmpVaryArray[Jtmp.JobID, Jtmp.ProcessID];
                        Jtmp = Jtmp.right;
                    }
                }
                else
                {
                    curJob = hostComputer.FirstJob;
                    while (curJob != null)
                    {
                        for (pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                        {
                            VA[curJob.JobNum][pNum][2] = VAPerIndividual[simulator.sbhga[DivisionID].BestIndividual][curJob.JobNum][pNum][2];
                            VA[curJob.JobNum][pNum][3] = VAPerIndividual[simulator.sbhga[DivisionID].BestIndividual][curJob.JobNum][pNum][3];
                            JOB curJob2 = hostComputer.FirstJob;
                            while (curJob2 != null)
                            {
                                LFT[curJob.JobNum][pNum][curJob2.JobNum] = LFTPerIndividual[simulator.sbhga[DivisionID].BestIndividual][curJob.JobNum][pNum][curJob2.JobNum];
                                curJob2 = curJob2.right;
                            }
                        }
                        curJob = curJob.right;
                    }
                }
                SetJobOrder(DivisionID - 1);

                //LOCAL_SEARCH
                if (BASE_SBH.LOCAL_SEARCH_MODE == BASE.ON) 
                {
                    LocalSearch();
                }
                sNum++;
            }
        }
            /// <summary>
            /// セミアクティブスケジュールのをアクティブスケジュールにするメソッド
            /// </summary>
            public void MakeActiveSchedule()
        {
            int count, m, IdolTime, IdolStartTime, IdolEndTime, EarliestEndTimeOfJob;
            //機械を1台ずつ見ていき，遊休時間で処理できるジョブがあった場合にはジョブの処理順を変えて再度最早開始時刻と最遅終了時刻を計算しなおす．
            bool LoopCheck;
            do
            {
                LoopCheck = false;
                for (m = 1; m <= MACHINE_MAX; m++)
                {
                    if (JobProcessOrder[m] != null)
                    {
                        count = 1;
                        POINTER jtmp = JobProcessOrder[m];
                        if (jtmp.right != null)
                        {
                            do
                            {
                                if (jtmp.left != null)
                                {
                                    IdolStartTime = VA[jtmp.left.JobID][jtmp.left.ProcessID][2] + jtmp.left.ProcessTime;
                                    IdolEndTime = VA[jtmp.JobID][jtmp.ProcessID][2];
                                }
                                else
                                {
                                    IdolStartTime = MinEarMachineTime[m];
                                    IdolEndTime = VA[jtmp.JobID][jtmp.ProcessID][2];
                                }
                                IdolTime = IdolEndTime - IdolStartTime;
                                POINTER JtmpCheck = JobProcessOrder[m];
                                while (JtmpCheck != null)
                                {
                                    if (VA[JtmpCheck.JobID][JtmpCheck.ProcessID][3] > count)
                                    {
                                        if (JtmpCheck.ProcessID != 1)
                                        {
                                            EarliestEndTimeOfJob = VA[JtmpCheck.JobID][JtmpCheck.ProcessID - 1][2]
                                            + VA[JtmpCheck.JobID][JtmpCheck.ProcessID - 1][1]
                                            + JtmpCheck.ProcessTime;
                                        }
                                        else
                                        {
                                            EarliestEndTimeOfJob = JobArrivalTime[JtmpCheck.JobID] + JtmpCheck.ProcessTime;
                                        }

                                        if (EarliestEndTimeOfJob <= IdolEndTime && JtmpCheck.ProcessTime <= IdolTime)
                                        {
                                            LoopCheck = true;
                                            ReplaceList(m, jtmp, JtmpCheck);
                                            CalProcessStartTime();
                                            goto end;
                                        }
                                    }
                                    JtmpCheck = JtmpCheck.right;
                                }
                                count++;
                                jtmp = jtmp.right;
                            } while (jtmp.right != null);
                        }
                    }
                }
            end:;
            } while (LoopCheck);
        }

        /// <summary>
        /// 全ジョブの処理開始時刻を求めるメソッド
        /// </summary>
        public void CalProcessStartTime()
        {
            int i, j, jobid, processid;
            bool check_loop, decidetime;
            int[] tmp_process_num = new int[MACHINE_MAX + 1];
            int[] tmp_job_num = new int[MACHINE_MAX + 1];
            int tmp_earliest_time = -1;
            List<int> EndMachineCheck = new List<int>();
            bool[][] Check;
            Check = new bool[JOBMAX][];
            POINTER[] jtmp = new POINTER[MACHINE_MAX + 1];
            for (i = 1; i <= MACHINE_MAX; i++)
            {
                jtmp[i] = JobProcessOrder[i];
                tmp_process_num[i] = -1;
                tmp_job_num[i] = -1;
            }

            //初期化，ジョブのみを考慮した最早開始時刻を求める．
            JOB curJob;
            curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                Check[curJob.JobNum] = new bool[curJob.TotalProcessNum + 1];
                for (j = 1; j <= curJob.TotalProcessNum; j++)
                {
                    VA[curJob.JobNum][j][2] = 0;
                    Check[curJob.JobNum][j] = false;
                }
                VA[curJob.JobNum][1][2] = JobArrivalTime[curJob.JobNum];
                if (VA[curJob.JobNum][1][3] == 0)
                {
                    Check[curJob.JobNum][1] = true;
                }
                for (j = 2; j <= curJob.TotalProcessNum; j++)
                {
                    VA[curJob.JobNum][j][2] = ProcessArrivalTime[curJob.JobNum][j];
                    if (Check[curJob.JobNum][j - 1] && VA[curJob.JobNum][j][3] == 0)
                    {
                        Check[curJob.JobNum][j] = true;
                    }
                }
                curJob = curJob.right;
            }
            //機械ごとに判定を行う．第一工程から見ていく．最早開始時刻が確定したらチェックを付ける．すべてのジョブ工程にチェックを付け終えたら終了，
            //処理されるジョブを前から順番に最早開始時刻を求められるジョブから求めていく．
            do
            {
                check_loop = false;
                for (int mNum = 1; mNum <= MACHINE_MAX; mNum++)
                {
                    tmp_earliest_time = -1;
                    if (!EndMachineCheck.Contains(mNum))//まだ最早開始時刻が未決定のジョブが存在する機械が入る．
                    {
                        while (jtmp[mNum] != null)
                        {
                            decidetime = false;
                            jobid = jtmp[mNum].JobID;
                            processid = jtmp[mNum].ProcessID;
                            if (!Check[jobid][processid])
                            {
                                check_loop = true;
                                if (processid != 1 && Check[jobid][processid - 1])
                                {
                                    Check[jobid][processid] = true;
                                    if (jtmp[mNum].left != null)
                                    {
                                        tmp_earliest_time = VA[tmp_job_num[mNum]][tmp_process_num[mNum]][2] + VA[tmp_job_num[mNum]][tmp_process_num[mNum]][1];
                                    }
                                    if (tmp_earliest_time > VA[jobid][processid][2])
                                    {
                                        VA[jobid][processid][2] = tmp_earliest_time;
                                    }
                                    if (processid != ProcessNum[jobid])
                                    {
                                        for (j = processid + 1; j <= ProcessNum[jobid]; j++)
                                        {
                                            VA[jobid][j][2] = Math.Max(VA[jobid][j][2], VA[jobid][j - 1][2] + VA[jobid][j - 1][1]);
                                            if (Check[jobid][j - 1] && VA[jobid][j][3] == 0)
                                            {
                                                Check[jobid][j] = true;
                                            }
                                            else { break; }
                                        }
                                    }
                                    decidetime = true;
                                }
                                else if (processid == 1 && jtmp[mNum].left != null)
                                {
                                    Check[jobid][processid] = true;
                                    tmp_earliest_time = VA[tmp_job_num[mNum]][tmp_process_num[mNum]][2] + VA[tmp_job_num[mNum]][tmp_process_num[mNum]][1];
                                    if (tmp_earliest_time > VA[jobid][processid][2])
                                    {
                                        VA[jobid][processid][2] = tmp_earliest_time;
                                    }
                                    if (processid != ProcessNum[jobid])
                                    {
                                        for (j = processid + 1; j <= ProcessNum[jobid]; j++)
                                        {
                                            VA[jobid][j][2] = Math.Max(VA[jobid][j][2], VA[jobid][j - 1][2] + VA[jobid][j - 1][1]);
                                            if (Check[jobid][j - 1] && VA[jobid][j][3] == 0)
                                            {
                                                Check[jobid][j] = true;
                                            }
                                            else { break; }
                                        }
                                    }
                                    decidetime = true;
                                }
                                else if (processid == 1 && jtmp[mNum].left == null)
                                {
                                    Check[jobid][processid] = true;
                                    for (j = processid + 1; j <= ProcessNum[jobid]; j++)
                                    {
                                        VA[jobid][j][2] = Math.Max(VA[jobid][j][2], VA[jobid][j - 1][2] + VA[jobid][j - 1][1]);
                                        if (Check[jobid][j - 1] && VA[jobid][j][3] == 0)
                                        {
                                            Check[jobid][j] = true;
                                        }
                                        else { break; }
                                    }
                                    decidetime = true;
                                }
                                else
                                {
                                    break;
                                }
                                if (decidetime)
                                {
                                    tmp_job_num[mNum] = jobid;
                                    tmp_process_num[mNum] = processid;
                                    jtmp[mNum] = jtmp[mNum].right;
                                }
                            }
                        }
                        if (jtmp[mNum] == null)
                        {
                            EndMachineCheck.Add(mNum);
                        }
                    }
                }
            } while (check_loop);
        }

        /// <summary>
        /// 遊休時刻に入れられるジョブの順序を入れ替えるメソッド
        /// </summary>
        /// <param name="Machine"></param>
        /// <param name="jtmp"></param>
        /// <param name="JtmpCheck"></param>
        public void ReplaceList(int Machine, POINTER jtmp, POINTER JtmpCheck)
        {
            POINTER Lptr, Rptr;
            POINTER NewPtr = new POINTER();
            if (jtmp.left == null)
            {
                JobProcessOrder[Machine].left = NewPtr;
                NewPtr.right = JobProcessOrder[Machine];
                JobProcessOrder[Machine] = NewPtr;
            }
            else
            {
                Lptr = jtmp.left;
                Lptr.right = NewPtr;
                jtmp.left = NewPtr;
                NewPtr.left = Lptr;
                NewPtr.right = jtmp;
            }
            int JobID = JtmpCheck.JobID;
            int ProcessID = JtmpCheck.ProcessID;

            NewPtr.JobID = JobID;
            NewPtr.ProcessID = ProcessID;
            NewPtr.MachineID = VA[JobID][ProcessID][0];
            NewPtr.ProcessTime = VA[JobID][ProcessID][1];

            if (JtmpCheck.right == null)
            {
                LastProcessOrder[Machine] = JtmpCheck.left;
                LastProcessOrder[Machine].right = null;
            }
            else
            {
                Lptr = JtmpCheck.left;
                Rptr = JtmpCheck.right;
                Rptr.left = JtmpCheck.left;
                Lptr.right = JtmpCheck.right;
            }
            int count = 1;
            POINTER tmp3 = JobProcessOrder[Machine];
            while (tmp3 != null)
            {
                VA[tmp3.JobID][tmp3.ProcessID][3] = count;
                count++;
                tmp3 = tmp3.right;
            }
        }

        /// <summary>
        /// RollingScheduling用に処理順序を保存するメソッド
        /// </summary>
        //public void SaveOderInfo()
        //{
        //    BASE_ROLLING.SelectJobs.Clear();//順番を保存する
        //                                    //Listの0次元にダミーリストを作成し，機械ごとの処理順を保存する用
        //    for (int mNum = 0; mNum <= BASE.MACHINE_MAX; mNum++)
        //    {
        //        List<int> dummy_list = new List<int>();
        //        dummy_list.Add(-1);
        //        BASE_ROLLING.SelectJobs.Add(dummy_list);
        //    }
        //    for (int mNum = 1; mNum <= MACHINE_MAX; mNum++)
        //    {
        //        POINTER TmpPtr = JobProcessOrder[mNum];
        //        while (TmpPtr != null)
        //        {
        //            BASE_ROLLING.SelectJobs[mNum].Add(TmpPtr.JobID);
        //            TmpPtr = TmpPtr.right;
        //        }
        //    }
        //}

        /// <summary>
        /// preATCを行うメソッド
        /// </summary>
        public void SBHpreATC()
        {
            JOB curJob;
            int sNum;
            double BEST_B = B;
            double BEST_K = K;
            int Fitness1 = int.MaxValue;
            int Fitness2 = int.MinValue;
            int TmpFitness1 = 0;
            int TmpFitness2 = int.MinValue;
            for (double k = BASE_DISP_GI.PRE_SIF_ATC_KMIN; k <= BASE_DISP_GI.PRE_SIF_ATC_KMAX; k += BASE_DISP_GI.PRE_SIF_ATC_KRANGE)
            {
                K = k;
                for (double b = BASE_DISP_GI.PRE_SIF_ATC_BMIN; b <= BASE_DISP_GI.PRE_SIF_ATC_BMAX; b += BASE_DISP_GI.PRE_SIF_ATC_BRANGE)
                {
                    TmpFitness1 = 0;
                    TmpFitness2 = 0;
                    B = b;
                    NomalSBH();
                    MakeActiveSchedule();
                    curJob = hostComputer.FirstJob;
                    while (curJob != null)
                    {
                        int jNum = curJob.JobNum;
                        TmpFitness1 += Math.Max(0, (int)DuePenalty[jNum] * (VA[jNum][ProcessNum[jNum]][2] + VA[jNum][ProcessNum[jNum]][1] - DueDate[jNum]));
                        TmpFitness2 += Math.Max(0, (int)DuePenalty[jNum] * (DueDate[jNum] - VA[jNum][ProcessNum[jNum]][2] - VA[jNum][ProcessNum[jNum]][1]));
                        curJob = curJob.right;
                    }

                    if (Fitness1 > TmpFitness1)
                    {
                        Fitness1 = TmpFitness1;
                        Fitness2 = TmpFitness2;
                        BEST_B = b;
                        BEST_K = k;
                        Copy();
                    }
                    else if (Fitness1 == TmpFitness1)
                    {
                        if (Fitness2 < TmpFitness2)
                        {
                            BEST_B = b;
                            BEST_K = k;
                            Fitness2 = TmpFitness2;
                            Copy();
                        }
                    }
                    curJob = hostComputer.FirstJob;
                    while (curJob != null)
                    {
                        int jNum = curJob.JobNum;
                        for (int pNum = 1; pNum <= ProcessNum[jNum]; pNum++)
                        {
                            VA[jNum][pNum][3] = 0;
                            if (pNum == 1)
                            {
                                VA[jNum][pNum][2] = JobArrivalTime[jNum];
                            }
                            else
                            {
                                VA[jNum][pNum][2] = ProcessArrivalTime[jNum][pNum];
                            }
                        }
                        curJob = curJob.right;
                    }

                    DecidedGroupID.Clear();
                    for (int mNum = 1; mNum <= MACHINE_MAX; mNum++)
                    {
                        JobProcessOrder[mNum] = null;
                        LastProcessOrder[mNum] = null;
                    }
                }
            }
            curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    VA[curJob.JobNum][pNum] = (int[])VAcopy[curJob.JobNum][pNum].Clone();
                }
                curJob = curJob.right;
            }
            for (sNum = 1; sNum <= DIVISION_NUM; sNum++)
            {
                SetJobOrder(sNum-1);
            }
            if (DIVISION_PREATC_MODE == BASE.ON)
            {
                B = BEST_B;
                K = BEST_K;
                for (sNum = 1; sNum <= DIVISION_NUM; sNum++)
                {
                    if (sNum <= CalCrowdedTimeNum)
                    {
                        DecidedGroupID.Add(sNum);
                    }
                    else
                    {
                        DivisionID = sNum;
                        Search();
                        if (DecidedGroupID.Count != 1)
                        {
                            ReScheduling();
                        }
                    }
                }
                MakeActiveSchedule();
            }
        }

        /// <summary>
        /// 探索で得られた処理順などの情報をコピーに保存しておくメソッド
        /// </summary>
        public void Copy()
        {
            VAcopy = new int[JOBMAX][][];
            JOB curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                VAcopy[curJob.JobNum] = new int[curJob.TotalProcessNum + 1][];
                for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    VAcopy[curJob.JobNum][pNum] = (int[])VA[curJob.JobNum][pNum].Clone();
                }
                curJob = curJob.right;
            }
        }


        public List<List<int>> JobList;
        /// <summary>
        /// 教師事例作成
        /// </summary>
        public void CreateTeaData()
        {
            int FileNum;
            UTIL.ResetDirectory(file.FOLDANAME_NN_BPTEA);
            UTIL.RestartCalTime(stopWatchSBH);
            for (FileNum = 0; FileNum < BASE.FILE_MAX; FileNum++)
            {
                BASE_SBH.fileNum = FileNum;
                //1門あたりの計算量の測定
                UTIL.RestartCalTime(stopWatchSBHOfFile);

                simulator.InitiallizeSBHGA();
                hostComputer.ReadJobInfo(FileNum);

                //初期情報の格納
                SetInitialInfo();

                BASE_SBH.NN_SBH_MODE = BASE.OFF;
                BASE_SBH.LEARNING_MODE = BASE.OFF;
                //分割グループの決定
                DecideDevisionGroup();
                BASE_SBH.NN_SBH_MODE = BASE.ON;
                BASE_SBH.LEARNING_MODE = BASE.ON;

                //スケジュールの情報格納
                ReadScheduleData(FileNum);

                //Scheduling
                NomalSBH();
                Console.Write("問題例{0}完了", FileNum);
                UTIL.StopCalTime(stopWatchSBHOfFile);
                hostComputer.DeleteJob();
            }
            UTIL.StopCalTime(stopWatchSBH);

        }

        /// <summary>
        /// スケジュール読み取り
        /// </summary>
        public void ReadScheduleData(int fNum)
        {
            JobList=new List<List<int>>();
            fileReader = new StreamReader(file.FILENAME_SCHEDULE_RESULT + fNum.ToString() + ".dat", Encoding.GetEncoding("Shift_JIS"));
            nextReader = new FileNextReader(fileReader);
            for(int mNum=1;mNum<=BASE.MACHINE_MAX;mNum++)
            {
                List<int> list = new List<int>();
                for(int pNum = 1; pNum <= MachineProcessNum[mNum]; pNum++)
                {
                    list.Add(int.Parse(nextReader.NextRead()));
                }
                JobList.Add(list);
            }
        }

        /// <summary>
        /// 競合ジョブ内のデータを格納
        /// </summary>
        /// <param name="curJob"></param>
        /// <param name="curPriority"></param>
        public void SetConfJobData(double[] JobData, double[] ScheduleData, double[]MachineData,POINTER jtmp,double Priority)
        {
            CONFJOB_DATA confJobData = new CONFJOB_DATA();
            confJobData.InputUnits = new double[BASE_NN.INPUT_UNIT];
            int data = 0;

            //各ジョブの情報
            for (int uNum = 0; uNum < BASE_NN.JOB_INPUT; uNum++)
            {
                confJobData.InputUnits[data] = JobData[uNum];
                data++;
            }

            //スケジュール全体の情報を格納
            for (int uNum = 0; uNum < BASE_NN.SCHDULING_INPUT; uNum++)
            {
                confJobData.InputUnits[data] = ScheduleData[uNum];
                data++;
            }

            //機械の情報を格納
            for (int uNum = 0; uNum < BASE_NN.MACHINE_INPUT; uNum++)
            {
                confJobData.InputUnits[data] = MachineData[uNum];
                data++;
            }
            //そのジョブのジョブ番号
            confJobData.JobNum = jtmp.JobID;
            confJobData.ProcessNum = jtmp.ProcessID;
            confJobData.Priority = Priority;
            simulator.ConfJobDatum.Add(confJobData);
        }

        private void RecordTeaData(int confJobCount,int MachineID)
        {
            double[] inputUnits;

            fileWriter = new StreamWriter(file.FILENAME_NN_BPTEA + BASE_SBH.fileNum + ".dat", true);

            //教師データを競合ジョブ毎に出力する
            for (int confJobNum = 0; confJobNum < confJobCount; confJobNum++)
            {
                //扱いやすいように代入
                inputUnits = simulator.ConfJobDatum[confJobNum].InputUnits;

                //入力情報を教師データに出力
                for (int uNum = 0; uNum < BASE_NN.INPUT_UNIT; uNum++)
                {
                    fileWriter.Write(inputUnits[uNum] + "\t");
                }

                    //出力情報の格納
                    fileWriter.WriteLine(simulator.ConfJobDatum[confJobNum].Priority + "\t");
            }
            fileWriter.Close();
            simulator.ConfJobDatum.Clear();
        }

        private void LocalSearch()
        {
            BASE_SBH.CUR_LOCAL_SEARCH_MODE = BASE.ON;
            for(int searchNum=1; searchNum <= BASE_SBH.SEARCH_NUM;searchNum++)
            {
                foreach (int mNum in DivisionMachine[DivisionID-1])
                {
                    if (MachineProcessNum[mNum] - 1 > 0)
                    {
                        switch (BASE_SBH.LOCAL_SEARCH_METHOD)
                        {
                            case BASE_SBH.RandomSwaps:
                                RandomSwaps(mNum);
                                break;
                            case BASE_SBH.NearestNeighborSearch:
                                NearestNeighborSearch(mNum);
                                break;
                            case BASE_SBH.RandomXchIns:
                                RandomXchIns(mNum);
                                break;
                        }
                    }
                }
            }
            BASE_SBH.CUR_LOCAL_SEARCH_MODE = BASE.OFF;
        }
        /// <summary>
        /// 山登り法
        /// </summary>
        /// <param name="MachineID"></param>
        private void RandomSwaps(int MachineID)
        {
            bool[,]Check=new bool[MachineProcessNum[MachineID], MachineProcessNum[MachineID]];
            int index1,index2;
            int Fitness = 0;
            JOB curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                int jNum = curJob.JobNum;
                Fitness += Math.Max(0, (int)DuePenalty[jNum] * (VA[jNum][ProcessNum[jNum]][2] + VA[jNum][ProcessNum[jNum]][1] - DueDate[jNum]));
                curJob = curJob.right;
            }

            for (int searchNum = 1; searchNum <= BASE_SBH.LOCAL_SEARCH_NUM; searchNum++)
            {
                if (MachineProcessNum[MachineID] - 1 <= 0)
                {
                    break;
                }
                    int TmpFitness = 0;
                do
                {
                    index1 = rand.Next(0, MachineProcessNum[MachineID]);
                    index2 = rand.Next(0, MachineProcessNum[MachineID]);
                } while (/*Check[index1, index2] ||*/ index1 == index2);
                int index11,index22;
                if (index1 < index2)
                {
                    index11 = index1;
                    index22 = index2;
                }
                else
                {
                    index11 = index2;
                    index22 = index1;
                }
                SwapJobs(MachineID, index11, index22);
                CalEarliestStartTime(VA,MachineID);
                curJob = hostComputer.FirstJob;
                while (curJob != null)
                {
                    int jNum = curJob.JobNum;
                    TmpFitness += Math.Max(0, (int)DuePenalty[jNum] * (VA[jNum][ProcessNum[jNum]][2] + VA[jNum][ProcessNum[jNum]][1] - DueDate[jNum]));
                    curJob = curJob.right;
                }
                if (BASE_SBH.CycleCheckMode == BASE.ON||TmpFitness>Fitness)
                {
                    SwapJobs(MachineID, index11, index22);
                    CalEarliestStartTime(VA, MachineID);
                    Check[index1, index2] =true;
                    Check[index2, index1] =true;
                    BASE_SBH.CycleCheckMode = BASE.OFF;
                }
                else
                {
                    Fitness = TmpFitness;
                }
            }
        }

        private void RandomXchIns(int MachineID)
        {
            bool[,] Check = new bool[MachineProcessNum[MachineID], MachineProcessNum[MachineID]];
            int index1, index2;
            int Fitness = 0;
            JOB curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                int jNum = curJob.JobNum;
                Fitness += Math.Max(0, (int)DuePenalty[jNum] * (VA[jNum][ProcessNum[jNum]][2] + VA[jNum][ProcessNum[jNum]][1] - DueDate[jNum]));
                curJob = curJob.right;
            }

            for (int searchNum = 1; searchNum <= BASE_SBH.LOCAL_SEARCH_NUM; searchNum++)
            {
                if (MachineProcessNum[MachineID] - 1 <= 0)
                {
                    break;
                }
                int TmpFitness = 0;
                do
                {
                    index1 = rand.Next(0, MachineProcessNum[MachineID]-1);
                    index2 = rand.Next(index1, MachineProcessNum[MachineID]);
                } while (/*Check[index1, index2] ||*/ index1 == index2);
                int index11, index22;
                if (index1 < index2)
                {
                    index11 = index1;
                    index22 = index2;
                }
                else
                {
                    index11 = index2;
                    index22 = index1;
                }
                XchIns(MachineID, index11, index22);
                CalEarliestStartTime(VA, MachineID);
                curJob = hostComputer.FirstJob;
                while (curJob != null)
                {
                    int jNum = curJob.JobNum;
                    TmpFitness += Math.Max(0, (int)DuePenalty[jNum] * (VA[jNum][ProcessNum[jNum]][2] + VA[jNum][ProcessNum[jNum]][1] - DueDate[jNum]));
                    curJob = curJob.right;
                }
                if (BASE_SBH.CycleCheckMode == BASE.ON || TmpFitness > Fitness)
                {
                    XchIns2(MachineID, index11, index22);
                    CalEarliestStartTime(VA, MachineID);
                    Check[index1, index2] = true;
                    Check[index2, index1] = true;
                    BASE_SBH.CycleCheckMode = BASE.OFF;
                }
                else
                {
                    Fitness = TmpFitness;
                }
            }
        }


        /// <summary>
        /// 近傍探索
        /// </summary>
        /// <param name="MachineID"></param>
        /// <param name="index1"></param>
        /// <param name="index2"></param>
        private void NearestNeighborSearch(int MachineID)
        {
            int Fitness = 0;
            JOB curJob = hostComputer.FirstJob;
            while (curJob != null)
            {
                int jNum = curJob.JobNum;
                Fitness += Math.Max(0, (int)DuePenalty[jNum] * (VA[jNum][ProcessNum[jNum]][2] + VA[jNum][ProcessNum[jNum]][1] - DueDate[jNum]));
                curJob = curJob.right;
            }

            int ProcessCount = 0;
            while (ProcessCount != MachineProcessNum[MachineID]-1)
            {
                int TmpFitness = 0;
                XchIns(MachineID, ProcessCount, ProcessCount+1);
                CalEarliestStartTime(VA, MachineID);
                curJob = hostComputer.FirstJob;
                while (curJob != null)
                {
                    int jNum = curJob.JobNum;
                    TmpFitness += Math.Max(0, (int)DuePenalty[jNum] * (VA[jNum][ProcessNum[jNum]][2] + VA[jNum][ProcessNum[jNum]][1] - DueDate[jNum]));
                    curJob = curJob.right;
                }
                if (BASE_SBH.CycleCheckMode == BASE.ON || TmpFitness > Fitness)
                {
                    XchIns(MachineID, ProcessCount, ProcessCount + 1);
                    CalEarliestStartTime(VA, MachineID);
                    BASE_SBH.CycleCheckMode = BASE.OFF;
                }
                else
                {
                    Fitness = TmpFitness;
                }
                ProcessCount++;
            }
        }

        private void SwapJobs(int MachineID, int index1, int index2)
        {
            int idx1, idx2;
            //入れ替えるリストの特定
            POINTER jtmp, JtmpCheck;
            jtmp = JobProcessOrder[MachineID];
            JtmpCheck = JobProcessOrder[MachineID];

            idx1 = 0;
            idx2 = 0;
            while (idx1 != index1)
            {
                jtmp = jtmp.right;
                idx1++;
            }
            while (idx2 != index2)
            {
                JtmpCheck = JtmpCheck.right;
                idx2++;
            }
            //後ろのリストを前のリストの直前に入れる処理
            POINTER Lptr, Rptr;
            POINTER NewPtr = new POINTER();
            if (jtmp.left == null)
            {
                JobProcessOrder[MachineID].left = NewPtr;
                NewPtr.right = JobProcessOrder[MachineID];
                JobProcessOrder[MachineID] = NewPtr;
            }
            else
            {
                Lptr = jtmp.left;
                Lptr.right = NewPtr;
                jtmp.left = NewPtr;
                NewPtr.left = Lptr;
                NewPtr.right = jtmp;
            }
            int JobID = JtmpCheck.JobID;
            int ProcessID = JtmpCheck.ProcessID;

            NewPtr.JobID = JobID;
            NewPtr.ProcessID = ProcessID;
            NewPtr.MachineID = VA[JobID][ProcessID][0];
            NewPtr.ProcessTime = VA[JobID][ProcessID][1];

            if (JtmpCheck.right == null)
            {
                LastProcessOrder[MachineID] = JtmpCheck.left;
                LastProcessOrder[MachineID].right = null;
            }
            else
            {
                Lptr = JtmpCheck.left;
                Rptr = JtmpCheck.right;
                Rptr.left = JtmpCheck.left;
                Lptr.right = JtmpCheck.right;
            }

            //前のリストを後ろのリストのインデックス番号に入れる処理
            jtmp = JobProcessOrder[MachineID];
            JtmpCheck = JobProcessOrder[MachineID];
            idx1 = 0;
            idx2 = 0;
            while (idx1 != index1+1)
            {
                JtmpCheck = JtmpCheck.right;
                idx1++;
            }
            while (idx2 != index2)
            {
                jtmp = jtmp.right;
                idx2++;
            }

            NewPtr = new POINTER();
            if (jtmp.right == null)
            {
                LastProcessOrder[MachineID].right = NewPtr;
                NewPtr.left = LastProcessOrder[MachineID];
                LastProcessOrder[MachineID] = NewPtr;
            }
            else
            {
                Rptr = jtmp.right;
                Rptr.left = NewPtr;
                jtmp.right = NewPtr;
                NewPtr.right = Rptr;
                NewPtr.left = jtmp;
            }
            JobID = JtmpCheck.JobID;
            ProcessID = JtmpCheck.ProcessID;

            NewPtr.JobID = JobID;
            NewPtr.ProcessID = ProcessID;
            NewPtr.MachineID = VA[JobID][ProcessID][0];
            NewPtr.ProcessTime = VA[JobID][ProcessID][1];

            if (JtmpCheck.left == null)
            {
                JobProcessOrder[MachineID] = JtmpCheck.right;
                JobProcessOrder[MachineID].left = null;
            }
            else
            {
                Lptr = JtmpCheck.left;
                Rptr = JtmpCheck.right;
                Rptr.left = JtmpCheck.left;
                Lptr.right = JtmpCheck.right;
            }

            int count = 1;
            POINTER tmp3 = JobProcessOrder[MachineID];
            while (tmp3 != null)
            {
                VA[tmp3.JobID][tmp3.ProcessID][3] = count;
                count++;
                tmp3 = tmp3.right;
            }
        }

        /// <summary>
        /// index2をindex1に入れ込むメソッド
        /// </summary>
        /// <param name="MachineID"></param>
        /// <param name="index1"></param>
        /// <param name="index2"></param>
        private void XchIns(int MachineID, int index1, int index2)
        {
            int idx1, idx2;
            //入れ替えるリストの特定
            POINTER jtmp, JtmpCheck;
            jtmp = JobProcessOrder[MachineID];
            JtmpCheck = JobProcessOrder[MachineID];

            idx1 = 0;
            idx2 = 0;
            while (idx1 != index1)
            {
                jtmp = jtmp.right;
                idx1++;
            }
            while (idx2 != index2)
            {
                JtmpCheck = JtmpCheck.right;
                idx2++;
            }
            //後ろのリストを前のリストの直前に入れる処理
            POINTER Lptr, Rptr;
            POINTER NewPtr = new POINTER();
            if (jtmp.left == null)
            {
                JobProcessOrder[MachineID].left = NewPtr;
                NewPtr.right = JobProcessOrder[MachineID];
                JobProcessOrder[MachineID] = NewPtr;
            }
            else
            {
                Lptr = jtmp.left;
                Lptr.right = NewPtr;
                jtmp.left = NewPtr;
                NewPtr.left = Lptr;
                NewPtr.right = jtmp;
            }
            int JobID = JtmpCheck.JobID;
            int ProcessID = JtmpCheck.ProcessID;

            NewPtr.JobID = JobID;
            NewPtr.ProcessID = ProcessID;
            NewPtr.MachineID = VA[JobID][ProcessID][0];
            NewPtr.ProcessTime = VA[JobID][ProcessID][1];

            if (JtmpCheck.right == null)
            {
                LastProcessOrder[MachineID] = JtmpCheck.left;
                LastProcessOrder[MachineID].right = null;
            }
            else
            {
                Lptr = JtmpCheck.left;
                Rptr = JtmpCheck.right;
                Rptr.left = JtmpCheck.left;
                Lptr.right = JtmpCheck.right;
            }

            int count = 1;
            POINTER tmp3 = JobProcessOrder[MachineID];
            while (tmp3 != null)
            {
                VA[tmp3.JobID][tmp3.ProcessID][3] = count;
                count++;
                tmp3 = tmp3.right;
            }
        }

        private void XchIns2(int MachineID, int index1, int index2)
        {
            int idx1, idx2;
            //入れ替えるリストの特定
            POINTER jtmp, JtmpCheck;
            POINTER Lptr, Rptr;
            //前のリストを後ろのリストのインデックス番号に入れる処理
            jtmp = JobProcessOrder[MachineID];
            JtmpCheck = JobProcessOrder[MachineID];
            idx1 = 0;
            idx2 = 0;
            while (idx1 != index1)
            {
                JtmpCheck = JtmpCheck.right;
                idx1++;
            }
            while (idx2 != index2)
            {
                jtmp = jtmp.right;
                idx2++;
            }

            NewPtr = new POINTER();
            if (jtmp.right == null)
            {
                LastProcessOrder[MachineID].right = NewPtr;
                NewPtr.left = LastProcessOrder[MachineID];
                LastProcessOrder[MachineID] = NewPtr;
            }
            else
            {
                Rptr = jtmp.right;
                Rptr.left = NewPtr;
                jtmp.right = NewPtr;
                NewPtr.right = Rptr;
                NewPtr.left = jtmp;
            }
            int JobID = JtmpCheck.JobID;
            int ProcessID = JtmpCheck.ProcessID;

            NewPtr.JobID = JobID;
            NewPtr.ProcessID = ProcessID;
            NewPtr.MachineID = VA[JobID][ProcessID][0];
            NewPtr.ProcessTime = VA[JobID][ProcessID][1];

            if (JtmpCheck.left == null)
            {
                JobProcessOrder[MachineID] = JtmpCheck.right;
                JobProcessOrder[MachineID].left = null;
            }
            else
            {
                Lptr = JtmpCheck.left;
                Rptr = JtmpCheck.right;
                Rptr.left = JtmpCheck.left;
                Lptr.right = JtmpCheck.right;
            }


            int count = 1;
            POINTER tmp3 = JobProcessOrder[MachineID];
            while (tmp3 != null)
            {
                VA[tmp3.JobID][tmp3.ProcessID][3] = count;
                count++;
                tmp3 = tmp3.right;
            }
        }

    }
    public class POINTER
    {
        public int JobID { get; set; }//コンストラクタで初期値入れなければ自動的に0が入るようだ
        public int ProcessID { get; set; }//工程番号
        public int ProcessTime { get; set; }//処理時間
        public int MachineID { get; set; }//機械番号
        public int ArrivalTime { get; set; }//最早開始時刻
        public int LastStartTime { get; set; }//最遅終了時刻
        public int ProcessingOrder { get; set; }//処理順序

        public POINTER left;
        public POINTER right;
        public POINTER()//コンストラクタ
        {
            left = null;
            right = null;
            JobID = -1;
            ProcessID = -1;
            ProcessTime = -1;
            MachineID = -1;
            ArrivalTime = -1;
            LastStartTime = -1;
            ProcessingOrder = -1;
        }
    }
}


