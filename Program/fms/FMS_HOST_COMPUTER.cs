using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace fms
{
    public class HOST_COMPUTER : LAN
    {
        public JOB FirstJob = null;//ジョブのルートポインタ　ここにショップに到着したジョブをリストしておく
        public double[] EvaFunctions;

        //SBHで使う用，楽にプログラム作成するために作っただけでこれなしでも作れる．
        public int[] ProcessNum;
        public int[] ArrivalTime;
        public int[] DueDate;
        public int[] NumOfMachineProcess;
        public double[] DuePenalty;

        //NN用
        public double[,] UnitInfo;
        public SIM sim;

        //結果ファイル
        public RESULT Result;
        public double MainResult;
        public double SubResult;

        /// <summary>
        /// 配列の初期化
        /// </summary>
        /// <param name="form"></param>
        public HOST_COMPUTER(GANTT_FORM form, SIM sim) : base(form, sim)
        {
            //Resultのオブジェクトを作成する
            Result = new RESULT();
            this.sim = sim;
            /********HOSTのフィールド配列変数を初期化する************/
            InitializeHost();
            /********************************************************/
        }

        /// <summary>
        /// HOSTのフィールド配列変数を初期化する
        /// </summary>
        private void InitializeHost()
        {
            //立ち上げ時に初期化する場合には後でサイズの変更をするのが難しくなるため．
            EvaFunctions = new double[SCHEDULING_GA.FUNC_MAX];
            NNStructure = new int[BASE_NN.LAYOR_MAX];
            UnitInfo = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX];
        }

        /// <summary>
        /// ジョブ情報の読取，連結リストの作成
        /// </summary>
        /// <param name="fNum"></param>
        public void ReadJobInfo(int fNum)
        {
            int totalJob;
            int processTime;
            int processMachineNum;
            int intDummy;
            double doubleDummy;
            JOB curJob = null;

            //ローリングスケジューリングで部分最適化を行っている際には違うパーツファイル
            if (BASE_ROLLING.SOL_MODE == BASE.ON)
            {
                //NNフォルダのseparatePartsフォルダから読み取る
                fileReader = new StreamReader(file.FILENAME_NN_SEPARATEPARTS + BASE_ROLLING.ROLLING_FILE_NUM.ToString() + ".dat", Encoding.GetEncoding("Shift_JIS"));
                nextReader = new FileNextReader(fileReader);
                totalJob = int.Parse(nextReader.NextRead());
                //機械の制約条件を設定
                for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
                {
                    simulator.Machines[mNum].RollingPreProcessFinishTimeOfMachine = int.Parse(nextReader.NextRead());
                }
                BASE.JOB_MAX = totalJob;
                BASE.RECIPROCAL_JOB_MAX = 1.0 / BASE.JOB_MAX;
            }
            //通常
            else
            {
                fileReader = new StreamReader(file.FILENAME_TESTPARTS + fNum.ToString() + ".dat", Encoding.GetEncoding("Shift_JIS"));
                nextReader = new FileNextReader(fileReader);

                //全ジョブ数
                totalJob = int.Parse(nextReader.NextRead());
                if (totalJob != BASE.JOB_MAX)
                {
                    UTIL.Error("ジョブ数が一致しません．ReadJobInfo()");
                }
            }
            //各ジョブの工程数を記録する配列ProcessNum[]を初期化
            ProcessNum = new int[BASE_ROLLING.ORIGINAL_JOB_MAX];
            //各ジョブの投入時刻を記録する配列ArrivalTime[]を初期化
            ArrivalTime = new int[BASE_ROLLING.ORIGINAL_JOB_MAX];
            //各ジョブの納期を格納する配列DueDate[]を初期化
            DueDate = new int[BASE_ROLLING.ORIGINAL_JOB_MAX];
            //各ジョブの重みを格納する．
            DuePenalty = new double[BASE_ROLLING.ORIGINAL_JOB_MAX];
            //各機械が処理する工程数
            NumOfMachineProcess = new int[BASE.MACHINE_MAX + 1];


            //読み飛ばし
            fileReader.ReadLine();
            fileReader.ReadLine();
            fileReader.ReadLine();

            //ジョブデータをホストコンピュータに登録する，連結リストの作成
            for (int jNum = 0; jNum < totalJob; jNum++)
            {
                //インスタンス生成
                JOB NewJob = new JOB();

                //NEWJOBを連結リストに追加，連結リストがなければリストの最初に
                if (FirstJob == null)
                    FirstJob = NewJob;
                else
                {
                    curJob.right = NewJob;
                    NewJob.left = curJob;
                }
                curJob = NewJob;

                //いろいろな情報をパーツファイルから読み取ってジョブ情報に追加
                //ジョブ番号
                intDummy = int.Parse(nextReader.NextRead());
                NewJob.JobNum = intDummy;

                //実際の部品名を使ったりする時は使う
                nextReader.NextRead();
                nextReader.NextRead();

                //各ジョブの総工程数
                intDummy = int.Parse(nextReader.NextRead());
                NewJob.TotalProcessNum = intDummy;
                if (NewJob.TotalProcessNum > BASE.PROCESS_MAX || NewJob.TotalProcessNum < 1)
                {
                    if (DialogResult.OK == MessageBox.Show("工程数が異常です．ReadJobInfo()",
                        "異常事態", MessageBoxButtons.OK, MessageBoxIcon.Error))
                        Environment.Exit(0x8020);
                }

                //各ジョブの工程数を配列ProcessNum[]に記録する.
                ProcessNum[NewJob.JobNum] = intDummy;

                //各ジョブの到着時刻
                intDummy = int.Parse(nextReader.NextRead());
                NewJob.ArrivalTime = intDummy;
                if (NewJob.ArrivalTime < 0)
                {
                    if (DialogResult.OK == MessageBox.Show("到着時刻が異常です．ReadJobInfo()",
                        "異常事態", MessageBoxButtons.OK, MessageBoxIcon.Error))
                        Environment.Exit(0x8020);
                }

                //各ジョブの投入時刻を配列ArrivalTime[]に記録する
                ArrivalTime[NewJob.JobNum] = intDummy;

                //納期
                intDummy = int.Parse(nextReader.NextRead());
                NewJob.DueDate = intDummy;
                NewJob.DueDateDay = (NewJob.DueDate - BASE_OT.DT1 - BASE_OT.DT2) / BASE_OT.DT;
                DueDate[NewJob.JobNum] = intDummy;

                //部品の数を使ったりするときは使う
                nextReader.NextRead();

                //納期遅れコスト
                doubleDummy = double.Parse(nextReader.NextRead());
                NewJob.DuePenalty = doubleDummy;
                if (NewJob.DuePenalty > BASE.DUE_PENALTY_MAX || NewJob.DuePenalty < 0)
                {
                    if (DialogResult.OK == MessageBox.Show("納期遅れコストが異常です．ReadJobInfo()",
                        "異常事態", MessageBoxButtons.OK, MessageBoxIcon.Error))
                        Environment.Exit(0x8020);
                }
                DuePenalty[NewJob.JobNum] = doubleDummy;

                for (int pNum = 1; pNum <= NewJob.TotalProcessNum; pNum++)
                {
                    nextReader.NextRead(); //処理可能機械数（１のみ）
                    NewJob.Processes[pNum].ProcessDueDate = int.Parse(nextReader.NextRead());//工程納期
                    nextReader.NextRead(); //タスクパターン（TASK1のみ）

                    processMachineNum = int.Parse(nextReader.NextRead());
                    if (processMachineNum > BASE.MACHINE_MAX || processMachineNum < 1)
                    {
                        if (DialogResult.OK == MessageBox.Show("処理機械が異常です．ReadJobInfo()",
                            "異常事態", MessageBoxButtons.OK, MessageBoxIcon.Error))
                            Environment.Exit(0x8020);
                    }

                    //各機械が処理する工程数
                    NumOfMachineProcess[processMachineNum]++;

                    processTime = int.Parse(nextReader.NextRead());
                    if (processTime > BASE.PROCESS_TIME_MAX || processTime < BASE.PROCESS_TIME_MIN)
                    {
                        if (DialogResult.OK == MessageBox.Show("処理時間が異常です．ReadJobInfo()",
                            "異常事態", MessageBoxButtons.OK, MessageBoxIcon.Error))
                            Environment.Exit(0x8020);
                    }
                    NewJob.SetProcessInfo(pNum, processMachineNum, processTime);//ジョブの工程情報を入力
                }

                NewJob.TotalProcessTime = CalTotalProcessTime(NewJob);
                NewJob.RemainProcessTime = NewJob.TotalProcessTime;//最初は残り処理時間＝総処理時間
                NewJob.RemainProcessNum = NewJob.TotalProcessNum;//最初は残り工程数＝総工程数
            }
            fileReader.Close();
        }

        /// <summary>
        /// JOBの初期化
        /// </summary>
        public void DeleteJob()
        {
            FirstJob = null;
        }

        /// <summary>
        /// 一つのファイルに対するスケジューリング結果の集計と記録
        /// </summary>
        public void CalResultOfFile(int fNum)
        {
            int earStart = int.MaxValue;
            int lateFinish = int.MinValue;
            int flowTime, totalFlowTime = 0, maxFlowTime = 0;
            int leadTime, totalLeadTimeDA = 0;
            int leadTimeCDA, totalLeadTimeCDA = 0;
            int leadTimeCS, totalLeadTimeCS = 0;
            int waitTime, totalWaitTime = 0, maxWaitTime = 0;
            int totalDueDateShift = 0, maxDueDateShift = 0;
            int tardyJobCount = 0;
            int totalTardinessTime = 0, maxTardinessTime = 0;
            int totalEarilinessTime = 0;
            int totalMachiningTime = 0;
            int[] totalMachiningTime_num = new int[BASE.MACHINE_MAX + 1];
            int totalProcessTime = 0;
            int makespan = 0;
            double F_EarillinessCost = 0;
            double totalDuePenaltyCost = 0, maxDuePenaltyCost = 0, totalEarillinessCost = 0, maxDueEarillinessCost = 0;
            double aveUtilization;
            double [] aveUtilization_mnum = new double[BASE.MACHINE_MAX + 1];
            double nn_func = 0;
            double gs_func = 0;
            //入力情報用
            double T_Utilization = 0;
            double T_MachineTime = 0;
            double T_TardinessCost = 0;
            double T_EarillinessCost = 0;
            double T_TotalProcessTime = 0;
            double F_TotalProcessTime = 0;
            int T_TardyJobCount = 0;
            double futureTardinessCost = 0;
            int F_TardyJobCount = 0;
            double[] F_MachineEarlinessTime = new double[BASE.MACHINE_MAX];

            //残業用
            int TotalOverTime = 0;
            int T_OverTime = 0;
            int Schdule_Interval = BASE_ROLLING.DELTA_T / BASE_OT.DT;

            //評価値を計算する
            JOB curJob = FirstJob;

            do
            {
                //全ジョブ最早開始時刻
                earStart = Math.Min(earStart, curJob.GetProcess(1).ProcessStartTime);

                //全ジョブ最遅終了時刻
                lateFinish = Math.Max(lateFinish, curJob.CompletionTime);

                //各ジョブ，全ジョブ，最大の滞留時間
                flowTime = curJob.CompletionTime - curJob.ArrivalTime;
                totalFlowTime += flowTime;
                maxFlowTime = Math.Max(maxFlowTime, flowTime);


                //各ジョブ，全ジョブのリードタイム(投入から納期まで)
                leadTime = curJob.DueDate - curJob.ArrivalTime;
                totalLeadTimeDA += leadTime;

                //各ジョブ，全ジョブのリードタイム1(投入から納期，完成まで)
                if (curJob.CompletionTime < curJob.DueDate)
                {
                    leadTimeCDA = curJob.DueDate - curJob.ArrivalTime;
                }
                else
                {
                    leadTimeCDA = curJob.CompletionTime - curJob.ArrivalTime;
                }
                totalLeadTimeCDA += leadTimeCDA;

                //各ジョブ，全ジョブのリードタイム2(開始から完成まで)
                leadTimeCS = curJob.CompletionTime - curJob.GetProcess(1).ProcessStartTime;
                totalLeadTimeCS += leadTimeCS;

                //各ジョブ，全ジョブ，最大の待ち時間
                waitTime = leadTimeCDA - curJob.TotalProcessTime;
                totalWaitTime += waitTime;
                maxWaitTime = Math.Max(maxWaitTime, waitTime);

                //納期遅れジョブ数
                if (curJob.IsTardyJob)
                {
                    tardyJobCount++;
                }

                //全ジョブ，最大の納期期遅れ時間
                totalTardinessTime += curJob.TardinessTime;
                maxTardinessTime = Math.Max(maxTardinessTime, curJob.TardinessTime);

                //各ジョブ，全ジョブ，最大の納期遅れコスト
                totalDuePenaltyCost += curJob.DuePenaltyCost;
                maxDuePenaltyCost = Math.Max(maxDuePenaltyCost, curJob.DuePenaltyCost);

                //納期余裕時間，納期余裕コスト，最大納期余裕コスト
                totalEarilinessTime += curJob.EarilinessTime;
                totalEarillinessCost += curJob.EarilinessCost;
                maxDueEarillinessCost = Math.Max(maxDueEarillinessCost, curJob.EarilinessTime);

                //全ジョブ，最大の納期ずれ
                totalDueDateShift += curJob.DueDateShift;
                maxDueDateShift = Math.Max(maxDueDateShift, curJob.DueDateShift);

                //全ジョブの総工程時間
                totalProcessTime += curJob.TotalProcessTime;



                //入力情報用
                if ((BASE.SCHEDULING_ESTIMATION == BASE.NN_FUNC || BASE.SCHEDULING_ESTIMATION == BASE.AVE_DUE_PENALTY_COST_DELTAT || BASE.SCHEDULING_ESTIMATION == BASE.GS_FUNC || BASE.SCHEDULING_ESTIMATION == BASE.AVE_DUE_PENALTY_COST))
                {
                    for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                    {
                        if (curJob.Processes[pNum].ProcessFinishTime <= (BASE_ROLLING.COUNT + 1) * BASE_ROLLING.DELTA_T)
                        {
                            T_Utilization += (double)curJob.Processes[pNum].ProcessTime;
                        }
                        else
                        {
                            break;
                        }
                    }
                    if (curJob.CompletionTime <= (BASE_ROLLING.COUNT + 1) * BASE_ROLLING.DELTA_T)
                    {
                        T_TardinessCost += curJob.DuePenaltyCost;
                        T_EarillinessCost += curJob.EarilinessCost;
                        T_TotalProcessTime += curJob.TotalProcessTime;

                        if (curJob.IsTardyJob)
                        {
                            T_TardyJobCount++;
                        }
                    }
                    else
                    {
                        futureTardinessCost += curJob.DuePenaltyCost;
                        F_EarillinessCost += curJob.EarilinessCost;
                

                        if (curJob.IsTardyJob)
                        {
                            F_TardyJobCount++;
                        }
                    }
                }

                //次のジョブを調べる
                curJob = curJob.right;
            } while (curJob != null);

            //メイクスパン
            makespan = lateFinish - earStart;

            //稼動率を求める
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                if (Machines[mNum].PreProcessFinishTimeOfMachine != 0)
                {
                    totalMachiningTime += Machines[mNum].PreProcessFinishTimeOfMachine - Machines[mNum].StartTime;
                    totalMachiningTime_num [mNum] += Machines[mNum].PreProcessFinishTimeOfMachine - Machines[mNum].StartTime;
                    T_MachineTime += (double)(BASE_ROLLING.COUNT + 1) * BASE_ROLLING.DELTA_T - Machines[mNum].StartTime;
                }
            }

            //残業時間の和を求める
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                TotalOverTime += Machines[mNum].MachineDayOverTime.Sum();

            }


            //ΔT内の残業時間を求める
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                for (int TDAY = BASE_ROLLING.COUNT * Schdule_Interval; TDAY <= BASE_ROLLING.COUNT * Schdule_Interval + (Schdule_Interval - 1); TDAY++)
                {
                    while (Machines[mNum].MachineDayOverTime.Count <= BASE_ROLLING.COUNT * Schdule_Interval + (Schdule_Interval - 1))
                    {
                        Machines[mNum].MachineDayOverTime.Add(0);
                    }
                    T_OverTime += Machines[mNum].MachineDayOverTime[TDAY];
                }
            }

            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                for (int i = 0; i < Machines[mNum].MachineDayOverTime.Count; i++)
                {
                    Machines[mNum].MachineDayOverTime[i] = 0;
                }
            }


            aveUtilization = simulator.AllProcessTime / totalMachiningTime * 100;

            //機械ごとの稼働率を求める
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                for (int i = 0; i < Machines[mNum].MachineDayOverTime.Count; i++)
                {
                    aveUtilization_mnum[mNum] = simulator.MachineProcessTimes[mNum] / totalMachiningTime_num[mNum] * 100;
                }
            }


            T_Utilization /= T_MachineTime;

            //平均値や最大値を求める
            Result.AveLeadTimesDA[fNum] = totalLeadTimeDA * BASE.RECIPROCAL_JOB_MAX;
            Result.AveLeadTimesCDA[fNum] = totalLeadTimeCDA * BASE.RECIPROCAL_JOB_MAX;
            Result.AveLeadTimesCS[fNum] = totalLeadTimeCS * BASE.RECIPROCAL_JOB_MAX;
            Result.MakeSpans[fNum] = makespan;
            Result.AveUtilizations[fNum] = aveUtilization;
            Result.TardyJobNums[fNum] = tardyJobCount;
            Result.AveFlowTimes[fNum] = totalFlowTime * BASE.RECIPROCAL_JOB_MAX;
            Result.MaxFlowTimes[fNum] = maxFlowTime;
            Result.AveTardinessTimes[fNum] = totalTardinessTime * BASE.RECIPROCAL_JOB_MAX;
            Result.TotalTardinessTimes[fNum] = totalTardinessTime;
            Result.MaxTardinessTimes[fNum] = maxTardinessTime;
            Result.AveDueDateShifts[fNum] = totalDueDateShift * BASE.RECIPROCAL_JOB_MAX;
            Result.MaxDueDateShifts[fNum] = maxDueDateShift;
            Result.AveDuePenaltyCosts[fNum] = totalDuePenaltyCost * BASE.RECIPROCAL_JOB_MAX;
            Result.TotalDuePenaltyCosts[fNum] = totalDuePenaltyCost;
            Result.MaxDuePenaltyCosts[fNum] = maxDuePenaltyCost;
            Result.AveEarilinessTimes[fNum] = totalEarilinessTime * BASE.RECIPROCAL_JOB_MAX;
            Result.AveEarilinessCosts[fNum] = totalEarillinessCost * BASE.RECIPROCAL_JOB_MAX;
            Result.TotalOverTime[fNum] = TotalOverTime;
            Result.T_OverTime[fNum] = T_OverTime;
            Result.F_EarillinessCosts[fNum] = F_EarillinessCost * BASE.RECIPROCAL_JOB_MAX;
            Result.T_EarillinessCosts[fNum] = T_EarillinessCost * BASE.RECIPROCAL_JOB_MAX;
            Result.T_Utilizations[fNum] = T_Utilization;


            //NN,GSによる評価値の計算
            if (BASE.SCHEDULING_ESTIMATION == BASE.NN_FUNC || BASE.SCHEDULING_ESTIMATION == BASE.GS_FUNC)
            {
                double[] InputInfo = null;

                if (BASE.SCHEDULING_ESTIMATION == BASE.NN_FUNC)
                {
                    InputInfo = new double[BASE_NN.INPUT_UNIT];
                }

                if (BASE.SCHEDULING_ESTIMATION == BASE.GS_FUNC)
                {
                    InputInfo = new double[BASE_LC.INPUT_UNIT];

                    //InputInfo[0]は平均納期遅れ時間に固定
                    //InputInfo[1]が重み1
                    //Inputinfo[2]が重み２に対応している
                }

                ////////////////////////////////////////setInputInfo////////////////////////////////////////
                //重み付き納期遅れ時間
                //InputInfo[0] = totalDuePenaltyCost / (double)BASE.JOB_MAX / 100.0;
                //重み付き納期余裕
                //InputInfo[1] = totalEarillinessCost / (double)BASE.JOB_MAX /100.0;
                //納期遅れ率
                //InputInfo[1] = (double)tardyJobCount * BASE.RECIPROCAL_JOB_MAX;
                //メイクスパン
                //InputInfo[2] = (double)makespan / BASE_NN.para_T;
                //残業時間
                InputInfo[0] = TotalOverTime / (double)BASE.JOB_MAX;
                //稼働率
                InputInfo[1] = aveUtilization / 50.0;

                ////-------------DELTA_T内に含まれるスケジュールの情報-------------//


                ////重み付き納期遅れ時間
                //InputInfo[3] = T_TardinessCost / (double)BASE.JOB_MAX / 100.0;
                ////重み付き納期遅れ余裕
                //T_EarillinessCost / ((double)BASE.DUE_PENALTY_MAX * (simulator.AllDueTime - simulator.AllProcessTime));
                ////納期遅れ率
                //(double)T_TardyJobCount * BASE.RECIPROCAL_JOB_MAX;



                ////-------------DELTA_T外に含まれるスケジュールの情報-------------//


                ////重み付き納期遅れ時間
                //InputInfo[1] = futureTardinessCost / (double)BASE.JOB_MAX / 100.0;
                ////重み付き納期遅れ余裕
                InputInfo[2] = F_EarillinessCost / (double)BASE.JOB_MAX / 100.0; //このF_EarillinessCostは平均値ではなく総和
                ////納期遅れ率
                //InputInfo[1] = (double)F_TardyJobCount * BASE.RECIPROCAL_JOB_MAX;

                ////------------DELTA_TとDELTA＿F----------------------------------//
                //DELTA_T
                //InputInfo[3] = BASE_ROLLING.DELTA_T/500;
                //DELTA_F
                //InputInfo[4] = BASE_ROLLING.DELTA_F/2000;



                ///
                ////////////////////////////////////////setInputInfo////////////////////////////////////////

                if (BASE.SCHEDULING_ESTIMATION == BASE.NN_FUNC)
                {
                    simulator.SetNNStructure();
                    SetInputUnits(InputInfo);
                    nn_func = CalNNFunc();//評価値の統合
                    Result.NNFunction[fNum] = nn_func;

                }
                if (BASE.SCHEDULING_ESTIMATION == BASE.GS_FUNC)
                {

                    gs_func = CalLCFunc(InputInfo);//線形結合した評価関数の計算
                    Result.GSFunction[fNum] = gs_func;
                }


            }

            //評価値ごとに分けて評価を決定する
            UTIL.SetEvaFunctions(Result, EvaFunctions, fNum);

            //記録する内容であれば保存しておく
            if (simulator.CanRecordResult)
            {
                Result.MainResults[fNum] = EvaFunctions[0];
                Result.SubResults[fNum] = EvaFunctions[1];

            }
        }


        /// <summary>
        /// 入力情報のみセットする
        /// </summary>
        /// <param name="confJobNum"></param>
        private void SetInputUnits(double[] InputInfo)
        {
            for (int uNum = 0; uNum < BASE_NN.INPUT_UNIT; uNum++)
            {
                UnitInfo[0, uNum] = InputInfo[uNum];
            }
        }

        public double CalNNFunc()
        {
            int nUnitMax, wUnitMax;
            double unitInfo, boundaryValue;

            //扱いやすいように参照ごと代入
            LayorMax = simulator.LayorMax;
            NNStructure = simulator.NNStructure;
            NNWeights = BASE_NN.NNweight;

            //各層の出力値の計算（１からであることに注意）
            for (int lNum = 1; lNum < LayorMax; lNum++)
            {
                nUnitMax = NNStructure[lNum];
                wUnitMax = NNStructure[lNum - 1];

                //NNの出力値を計算
                for (int nNum = 0; nNum < nUnitMax; nNum++)
                {
                    //i層j番ユニットの出力＝総和(i-1層k番ユニットの出力*i-1層j番ユニットとk番ユニット間の重み)+重み[i,j,0]（SolProblem_LC()）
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
                        if (BASE_NN.INTERMIDIATE_UNIT != 1)
                        {
                            unitInfo = UTIL.ReLUFunction(unitInfo);
                        }
                        else
                        {
                            unitInfo = UTIL.SigmoidFunction(unitInfo);
                        }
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
            return UnitInfo[LayorMax - 1, 0];
        }




        /// <summary>
        /// 線形結合評価関数結果
        /// </summary>
        /// <returns></returns>
        public double CalLCFunc(double[] InputInfo)
        {
            double LC_FUNK;
            LC_FUNK = InputInfo[0] + InputInfo[1] * BASE_LC.LCWEIGHT[0] + InputInfo[2] * BASE_LC.LCWEIGHT[1];
            return LC_FUNK;
        }


        /// <summary>
        /// シミュレーション結果の統計処理
        /// </summary>
        /// <returns></returns>
        public void StatisticsResult()
        {
            //ファイル数が１の場合
            if (BASE_ROLLING.SOL_MODE == BASE.ON)
            {
                //最も重要なものを保存
                MainResult = Result.MainResults.Average();
                SubResult = Result.SubResults.Average();
                return;
            }

            //結果を出力していく
            fileWriter = new StreamWriter(file.FILENAME_RESULT, false, Encoding.GetEncoding("SHIFT_JIS"));

            //まずは上に評価関数を書いてあげる
            UTIL.RecordEvaName(fileWriter);

            //一問一問の結果を出力する
            UTIL.RecordResultOfEachFile(fileWriter, Result);

            //全問の平均した結果を出力する
            UTIL.RecordResultOfAveResult(fileWriter, Result);

            //最も重要なものを保存
            MainResult = Result.MainResults.Average();
            SubResult = Result.SubResults.Average();

            //ローリングスケジュールの場合は小規模問題のジョブ数の平均値を算出する
            if (BASE.SELECT_RULE == BASE.ROLLING_SCHEDULING)
            {
                double aveTotalJob = BASE_ROLLING.SUM_TOTAL_JOB / BASE_ROLLING.ROLLING_FILE_NUM;
                Console.WriteLine("ジョブ数の平均は" + Math.Round(aveTotalJob, 2) + "個でした");
                fileWriter.WriteLine("ジョブ数の平均は" + Math.Round(aveTotalJob, 2) + "個でした");
            }

            //ファイルを閉じる
            fileWriter.Close();
        }



        /// <summary>
        /// GAの世代数推移等の統計処理
        /// </summary>
        public void StatisticsGA()
        {
            //ローリングスケジューリングならばいちいち計算する必要はない
            if (BASE_ROLLING.SOL_MODE == BASE.ON) return;

            double[,] bestFitnesses = new double[SCHEDULING_GA.GENERATION_MAX, SCHEDULING_GA.TRIAL];
            double[,] aveFitnesses = new double[SCHEDULING_GA.GENERATION_MAX, SCHEDULING_GA.TRIAL];
            double[,] aveTardinessTimes = new double[SCHEDULING_GA.GENERATION_MAX, SCHEDULING_GA.TRIAL];
            double[,] maxTardinessTimes = new double[SCHEDULING_GA.GENERATION_MAX, SCHEDULING_GA.TRIAL];
            double[,] tardyJobNums = new double[SCHEDULING_GA.GENERATION_MAX, SCHEDULING_GA.TRIAL];
            double[,] std = new double[SCHEDULING_GA.GENERATION_MAX, SCHEDULING_GA.TRIAL];


            if (BASE.FILE_MAX == 1)
            {
                Console.WriteLine("ファイルが一つなのでGA_STATSTICSは出しません");
                return;
            }

            //まずは日本語を記述する
            fileWriter = new StreamWriter(file.FILENAME_GA_RESULT_STATISTICS, true, Encoding.GetEncoding("SHIFT_JIS"));
            fileWriter.Write("trialNum" + "\t");
            fileWriter.Write("generationNum" + "\t");
            fileWriter.Write("bestFitnesses" + "\t");
            fileWriter.Write("aveFitnesses" + "\t");
            fileWriter.Write("aveTardinessTimes" + "\t");
            fileWriter.Write("maxTardinessTimes" + "\t");
            fileWriter.Write("tardyJobNums" + "\t");
            fileWriter.WriteLine("std" + "\t");

            //問題例毎でファイルをつくる
            for (int trialNum = 0; trialNum < SCHEDULING_GA.TRIAL; trialNum++)
            {
                for (int fNum = 0; fNum < BASE.FILE_MAX; fNum++)
                {
                    fileReader = new StreamReader(file.FILENAME_GA_RESULT_TRIAL + trialNum + "\\File" + fNum + ".dat");
                    nextReader = new FileNextReader(fileReader);

                    //世代間推移を確認する
                    for (int generationNum = 0; generationNum < SCHEDULING_GA.GENERATION_MAX; generationNum++)
                    {
                        nextReader.NextRead();//ファイル番号
                        nextReader.NextRead();//世代数
                        bestFitnesses[generationNum, trialNum] += double.Parse(nextReader.NextRead());
                        aveFitnesses[generationNum, trialNum] += double.Parse(nextReader.NextRead());
                        aveTardinessTimes[generationNum, trialNum] += double.Parse(nextReader.NextRead());
                        maxTardinessTimes[generationNum, trialNum] += double.Parse(nextReader.NextRead());
                        tardyJobNums[generationNum, trialNum] += double.Parse(nextReader.NextRead());
                        std[generationNum, trialNum] += double.Parse(nextReader.NextRead());

                    }
                    fileReader.Close();
                }

                //平均値を算出する
                for (int genelationNum = 0; genelationNum < SCHEDULING_GA.GENERATION_MAX; genelationNum++)
                {
                    bestFitnesses[genelationNum, trialNum] *= BASE.RECIPROCAL_FILE_MAX;
                    aveFitnesses[genelationNum, trialNum] *= BASE.RECIPROCAL_FILE_MAX;
                    aveTardinessTimes[genelationNum, trialNum] *= BASE.RECIPROCAL_FILE_MAX;
                    maxTardinessTimes[genelationNum, trialNum] *= BASE.RECIPROCAL_FILE_MAX;
                    tardyJobNums[genelationNum, trialNum] *= BASE.RECIPROCAL_FILE_MAX;
                    std[genelationNum, trialNum] *= BASE.RECIPROCAL_FILE_MAX;
                }

                //結果を出力していく
                for (int generationNum = 0; generationNum < SCHEDULING_GA.GENERATION_MAX; generationNum++)
                {
                    fileWriter.Write(trialNum + "\t"); ;
                    fileWriter.Write(generationNum + "\t");
                    fileWriter.Write(bestFitnesses[generationNum, trialNum] + "\t");
                    fileWriter.Write(aveFitnesses[generationNum, trialNum] + "\t");
                    fileWriter.Write(aveTardinessTimes[generationNum, trialNum] + "\t");
                    fileWriter.Write(maxTardinessTimes[generationNum, trialNum] + "\t");
                    fileWriter.Write(tardyJobNums[generationNum, trialNum] + "\t");
                    fileWriter.Write(std[generationNum, trialNum] + "\r");
                }
                fileWriter.WriteLine();
            }
            fileWriter.Close();
        }

        /// <summary>
        /// 一つのジョブの前工程の総処理時間を求める
        /// </summary>
        /// <param name="newJob"></param>
        /// <returns></returns>
        private int CalTotalProcessTime(JOB newJob)
        {
            int totalProcessTime = 0;
            PROCESS process;

            for (int pNum = 1; pNum <= newJob.TotalProcessNum; pNum++)
            {
                process = newJob.GetProcess(pNum);
                totalProcessTime += process.ProcessTime;
            }
            return totalProcessTime;
        }
    }

    public class RESULT
    {
        public double[] AveLeadTimesDA;//リードタイム(Arrival～DueDate)
        public double[] AveLeadTimesCDA;//リードタイム(Arrival～DueDate～CompletionTime)
        public double[] AveLeadTimesCS;//リードタイム(Start～CompletionTime)
        public double[] MakeSpans;//メイクスパン
        public double[] AveUtilizations;//平均稼働率
        public double[] TardyJobNums;//遅れジョブ数
        public double[] AveFlowTimes;
        public double[] MaxFlowTimes;
        public double[] AveTardinessTimes;
        public double[] TotalTardinessTimes;
        public double[] MaxTardinessTimes;
        public double[] AveDueDateShifts;
        public double[] MaxDueDateShifts;
        public double[] AveDuePenaltyCosts;
        public double[] TotalDuePenaltyCosts;
        public double[] MaxDuePenaltyCosts;
        public double[] AveEarilinessTimes;
        public double[] AveEarilinessCosts;
        public double[] F_EarillinessCosts;
        public double[] T_EarillinessCosts;
        public double[] T_Utilizations;
        public double[] TotalOverTime;
        public double[] T_OverTime;
        public double[] NNFunction;
        public double[] GSFunction;
        public double[] MainResults;
        public double[] SubResults;

        public RESULT()
        {
            AveLeadTimesDA = new double[BASE.FILE_MAX];//リードタイム(Arrival～DueDate)
            AveLeadTimesCDA = new double[BASE.FILE_MAX];//リードタイム(Arrival～DueDate～CompletionTime)
            AveLeadTimesCS = new double[BASE.FILE_MAX];//リードタイム(Start～CompletionTime)
            MakeSpans = new double[BASE.FILE_MAX];//メイクスパン
            AveUtilizations = new double[BASE.FILE_MAX];//平均稼働率
            TardyJobNums = new double[BASE.FILE_MAX];//遅れジョブ数
            AveFlowTimes = new double[BASE.FILE_MAX];
            MaxFlowTimes = new double[BASE.FILE_MAX];
            AveTardinessTimes = new double[BASE.FILE_MAX];
            TotalTardinessTimes = new double[BASE.FILE_MAX];
            MaxTardinessTimes = new double[BASE.FILE_MAX];
            AveDueDateShifts = new double[BASE.FILE_MAX];
            MaxDueDateShifts = new double[BASE.FILE_MAX];
            AveDuePenaltyCosts = new double[BASE.FILE_MAX];
            TotalDuePenaltyCosts = new double[BASE.FILE_MAX];
            MaxDuePenaltyCosts = new double[BASE.FILE_MAX];
            AveEarilinessTimes = new double[BASE.FILE_MAX];
            AveEarilinessCosts = new double[BASE.FILE_MAX];
            F_EarillinessCosts = new double[BASE.FILE_MAX];
            T_EarillinessCosts = new double[BASE.FILE_MAX];
            T_Utilizations = new double[BASE.FILE_MAX];
            NNFunction = new double[BASE.FILE_MAX];
            GSFunction = new double[BASE.FILE_MAX];
            TotalOverTime = new double[BASE.FILE_MAX];
            T_OverTime = new double[BASE.FILE_MAX];
            MainResults = new double[BASE.FILE_MAX];
            SubResults = new double[BASE.FILE_MAX];
        }
    }
}
