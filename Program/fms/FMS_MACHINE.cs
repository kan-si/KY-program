using MathNet.Numerics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace fms
{
    // 機械クラスの宣言
    public class MACHINE : LAN
    {
        //各機械の情報（機械はそれぞれSIMクラスでオブジェクト化されている）
        public int MachineNum;//機械番号
        public int PreProcessFinishTimeOfMachine;//機械の加工終了時刻
        public int RollingPreProcessFinishTimeOfMachine;//ローリングスケジュールでも機械の制約条件を設ける
        public int StartTime;//各機械の処理開始した時刻
        public bool IsSetStartTime;//各機械での第一工程を処理したかどうか


        //機械ごとの日にち毎の残業時間
        public List<int> MachineDayOverTime;


        //競合用
        private double ConfTime;

        //NN用
        public double[,] UnitInfo;

        /// <summary>
        /// 配列の初期化と参照の共通化
        /// </summary>
        /// <param name="form"></param>
        /// <param name="sim"></param>
        public MACHINE(GANTT_FORM form, SIM sim, HOST_COMPUTER host) : base(form, sim, host)
        {
            /********MACHINEフィールド配列変数を初期化する************/
            InitializeMachine();
            /**********************************************************/
        }

        /// <summary>
        /// MACHINEフィールド配列変数を初期化する
        /// </summary>
        private void InitializeMachine()
        {
            UnitInfo = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX];
            MachineDayOverTime = new List<int>();
        }

        /// <summary>
        /// GT法で次加工ジョブを選択
        /// </summary>
        /// <returns></returns>
        public JOB SelectJob(int fNum, int popNum)
        {
            int confJobCount = 0;
            double curPriority = 0;
            double maxPriority = double.MinValue;
            JOB curJob;
            JOB selectJob = null;

            /********コンフリクト集合に入る時間を計算************/
            ConfTime = simulator.EarStartTimeOfConfJob + (simulator.EarFinishTimeOfAllJob - simulator.EarStartTimeOfConfJob) * BASE.LP_GAMMA;
            if (BASE.LP_GAMMA == 1)
            {
                ConfTime -= 1;
            }
            /****************************************************/

            /********優先度を算出し，競合ジョブのデータをとる************/
            curJob = hostComputer.FirstJob;
            do
            {
                //ジョブが競合に入るなら
                if (curJob.RemainProcessNum != 0 && MachineNum == curJob.NextMachineNum && curJob.EarStartTime <= ConfTime)
                {
                    //コンフリクトジョブをカウント
                    confJobCount++;

                    //NNではなく，ローリングスケジューリングの準備モードではないならば，GT法における優先度を計算
                    if (BASE.SELECT_RULE != BASE.NN && BASE.SELECT_RULE != BASE.ROLLING_SCHEDULING)
                    {
                        curPriority = CalJobPriority(popNum, curJob);
                    }

                    //いい結果なら更新する（競合数が１のときのために分岐は必要）
                    if (curPriority > maxPriority)
                    {
                        selectJob = curJob;
                        maxPriority = curPriority;
                    }

                    //競合ジョブについてデータを記録する
                    if (simulator.CanSaveTea || BASE.SELECT_RULE == BASE.NN)
                    {
                        simulator.SetConfJobData(curJob, curPriority, MachineNum, popNum);
                    }
                }
                curJob = curJob.right;
            } while (curJob != null);
            /*************************************************************/
            /********ローリングスケジューリングを用いる************/
            //ローリングスケジューリングならば
            if (BASE.SELECT_RULE == BASE.ROLLING_SCHEDULING)
            {
                //競合ジョブが二つ以上あるならば
                if (confJobCount > 1)
                {
                    //ローリングスケジューリングによる最適化を行う．
                    selectJob = StartRollingScheduling(fNum);
                }
                //競合ジョブが一つ かつ 小規模最適化ジョブも存在するならば
                else if (BASE_ROLLING.SelectJobs.Count != 0)
                {
                    //部分最適化の先頭ジョブを消しておく．
                    if (BASE_ROLLING.SelectJobs[MachineNum].Count > 2)
                    {
                        BASE_ROLLING.SelectJobs[MachineNum].RemoveAt(1);
                    }
                }
            }
            /*****************************************************

            /******************************************************/

            /********NNを用いたシミュレーションを行う，教師事例の作成も行う************/
            if (simulator.CanSaveTea || BASE.SELECT_RULE == BASE.NN)
            {
                if (confJobCount > 1)
                {
                    //競合ジョブデータを扱いやすいように参照ごと移し替え
                    ConfJobDatum = simulator.ConfJobDatum;

                    //入力情報の平均値を計算する
                    CalInputUnitsAve();

                    //NNならばNNで優先ジョブを決定する
                    if (BASE.SELECT_RULE == BASE.NN)
                    {
                        selectJob = StartNN(confJobCount);
                    }

                    //競合ジョブ内の各ジョブの情報をファイルに保存
                    if (simulator.CanSaveTea)
                    {
                        RecordTeaData(fNum, selectJob, confJobCount);
                    }
                }

                //競合ジョブをリセットする
                simulator.ConfJobDatum.Clear();
            }
            /**************************************************************************/

            return selectJob;
        }

        /// <summary>
        /// 優先度を計算
        /// </summary>
        /// <param name="curJob"></param>
        /// <param name="GARatio"></param>
        /// <returns></returns>
        private double CalJobPriority(int popNum, JOB curJob)
        {
            double gaPriority, dispPriority, curPriority;

            gaPriority = simulator.GetGAPriority(popNum, curJob.JobNum, curJob.NextProcessNum);

            switch (BASE.SELECT_RULE)
            {
                case BASE.GA:
                    curPriority = gaPriority;
                    break;

                case BASE.SPT:
                    dispPriority = 1 / (double)curJob.NextProcessTime;
                    curPriority = CalCurPriority(dispPriority, gaPriority);
                    break;

                case BASE.LPT:
                    dispPriority = curJob.NextProcessTime;
                    curPriority = CalCurPriority(dispPriority, gaPriority);
                    break;

                case BASE.EDD:
                    dispPriority = 1 / (double)curJob.DueDate;
                    curPriority = CalCurPriority(dispPriority, gaPriority);
                    break;

                case BASE.SLACK:
                    dispPriority = CalSlack(curJob);
                    dispPriority = 1 / (dispPriority + 1);
                    curPriority = CalCurPriority(dispPriority, gaPriority);
                    break;

                case BASE.remainSPTEDDATC:
                    dispPriority = CalremainSPTEDDATC(curJob);
                    curPriority = CalCurPriority(dispPriority, gaPriority);
                    break;

                case BASE.DISP_GI:
                    dispPriority = DISP_GI(curJob);
                    curPriority = CalCurPriority(dispPriority, gaPriority);
                    break;

                case BASE.W_CR_SPT:
                    dispPriority = Cal_W_CR_SPT(curJob);
                    curPriority = CalCurPriority(dispPriority, gaPriority);
                    break;

                case BASE.FIFO:
                    dispPriority = 1 / (double)curJob.PreProcessFinishTimeOfJob;
                    curPriority = CalCurPriority(dispPriority, gaPriority);
                    break;

                case BASE.MAKE_SOL_SCH:
                    //ソルバー⇒ガントチャート用
                    curPriority = 1 / (arrival_time[curJob.JobNum, curJob.NextProcessNum, MachineNum] - curJob.NextProcessTime + 1);
                    break;

                default: // 対応してなければジョブの番号順
                    dispPriority = 1 / (curJob.JobNum + 1);
                    curPriority = CalCurPriority(dispPriority, gaPriority);
                    break;
            }
            return curPriority;
        }

        private double CalCurPriority(double dispPriority, double GAPriority)
        {
            return Math.Pow(GAPriority, BASE.GA_RATIO) * Math.Pow(dispPriority, 1.0 - BASE.GA_RATIO);
        }

        /// <summary>
        /// NNで優先度を計算する
        /// </summary>
        /// <param name="confJobCount"></param>
        /// <returns></returns>
        private JOB StartNN(int confJobCount)
        {
            double curPriority;
            double maxPriority = double.MinValue;
            JOB selectJob = null;

            //競合ジョブデータを扱いやすいように参照ごと移し替え
            ConfJobDatum = simulator.ConfJobDatum;

            //コンフリクトジョブで最もどのジョブが優先度が高いかNNで計算
            for (int confJobNum = 0; confJobNum < confJobCount; confJobNum++)
            {
                //入力情報をセットする
                SetInputUnits(confJobNum);

                //NNによる計算を行う
                curPriority = CalJobNNPri(confJobNum);

                //いい結果なら更新する
                if (curPriority > maxPriority)
                {
                    selectJob = ConfJobDatum[confJobNum].ConfJob;
                    maxPriority = curPriority;
                }
            }

            return selectJob;
        }

        /// <summary>
        /// 教師事例を作成する
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="maxPriJob"></param>
        /// <param name="confJobCount"></param>
        private void RecordTeaData(int fNum, JOB maxPriJob, int confJobCount)
        {
            double[] inputUnits;

            fileWriter = new StreamWriter(file.FILENAME_NN_BPTEA + fNum + ".dat", true);

            //教師データを競合ジョブ毎に出力する
            for (int confJobNum = 0; confJobNum < confJobCount; confJobNum++)
            {
                //扱いやすいように代入
                inputUnits = ConfJobDatum[confJobNum].InputUnits;

                //入力情報を教師データに出力
                for (int uNum = 0; uNum < BASE_NN.INPUT_UNIT; uNum++)
                {
                    fileWriter.Write(inputUnits[uNum] + "\t");
                }

                //出力情報を教師データに出力
                switch (BASE_NN.TEA_OUTPUT_VALUE_MODE)
                {
                    case BASE_NN.OUTPUT_10:
                        if (maxPriJob == ConfJobDatum[confJobNum].ConfJob)
                        {
                            //出力情報の格納
                            fileWriter.WriteLine(1 + "\t");
                        }
                        else
                        {
                            //出力情報の格納
                            fileWriter.WriteLine(0 + "\t");
                        }
                        break;

                    case BASE_NN.OUTPUT_PRI:
                        fileWriter.WriteLine(ConfJobDatum[confJobNum].Priority + "\t");
                        break;
                }
            }
            fileWriter.Close();
        }

        /// <summary>
        /// ローリングスケジューリングを行う
        /// </summary>
        /// <param name="fNum"></param>
        /// <returns></returns>
        private JOB StartRollingScheduling(int fNum)
        {
            /********部分最適化を行う場合************/
            if (BASE_ROLLING.COUNT * BASE_ROLLING.DELTA_T < simulator.EarFinishTimeOfAllJob)
            {
                //カウントを更新
                BASE_ROLLING.COUNT = simulator.EarFinishTimeOfAllJob / BASE_ROLLING.DELTA_T;
                /********実際にジョブを選ぶために部分最適化を行う前の処理************/
                //分割ファイルを作成する
                simulator.PrepareRollingScheduling(fNum);

                //部分最適化を行う．
                BASE_ROLLING.SOL_MODE = BASE.ON;

                //後で戻すように保存しておく
                int saveFileMax = BASE.FILE_MAX;//問題例数
                int saveJobMax = BASE.JOB_MAX;//ジョブ数
                bool saveCanDrawGanttChart = BASE.CAN_DRAW_GANTT_CHART;//Ganttchartを書くかどうか
                double saveLPgamma = BASE.LP_GAMMA;//LP法のガンマ
                int schedulingMode = BASE.SCHEDULING_ESTIMATION;
                /*********************************************************************/

                //新たにオブジェクトを生成することでかぶりがなく進めることが出来る
                GANTT_FORM gantt = new GANTT_FORM();
                switch (BASE_ROLLING.SELECT_RULE)
                {
                    default:
                        /********GA単独ルールによる部分最適化を行う************/

                        //新たなオブジェクトによりGA単独で最適化を行う
                        gantt.SetCurMode(GANTT_BASE.GA_MODE);//GAで最適化
                        BASE_ROLLING.REAL_FILE_NUM = fNum;//問題例番号を設定
                        BASE.CAN_DRAW_GANTT_CHART = false;//Ganttchartは書かない
                        BASE.LP_GAMMA = BASE_ROLLING.LP_GAMMA;//LP法のガンマを設定
                        BASE.SELECT_RULE = BASE_ROLLING.SELECT_RULE;//優先規則を設定
                        SCHEDULING_GA ga = new SCHEDULING_GA(gantt);

                        //ファイル数を設定
                        BASE.FILE_MAX = 1;
                        BASE.RECIPROCAL_FILE_MAX = 1.0 / BASE.FILE_MAX;

                        //NNによる評価関数を使用するなら
                        if (BASE.NN_ESTIMATION_MODE)
                        {
                            BASE.SCHEDULING_ESTIMATION = BASE.NN_FUNC;
                        }

                        //GSによる評価関数を使用するなら
                        if (BASE.LC_ESTIMATION_MODE)
                        {
                            BASE.SCHEDULING_ESTIMATION = BASE.GS_FUNC;
                        }



                        //解く問題は競合場面ごとの１問でGAを開始
                        ga.StartGA();
                        /******************************************************/
                        break;
                    //case BASE.SBH:
                    //    /********GA単独ルールによる部分最適化を行う************/
                    //    //新たなオブジェクトによりSBHで最適化を行う
                    //    gantt.SetCurMode(GANTT_BASE.SBH_MODE);//GAで最適化
                    //    BASE_ROLLING.REAL_FILE_NUM = fNum;//問題例番号を設定
                    //    BASE.CAN_DRAW_GANTT_CHART = false;//Ganttchartは書かない
                    //    SBH sbh = new SBH(gantt);
                    //    //ファイル数を設定
                    //    BASE.FILE_MAX = 1;
                    //    BASE.RECIPROCAL_FILE_MAX = 1.0 / BASE.FILE_MAX;

                    //    //解く問題は競合場面ごとの１問でGAを開始
                    //    sbh.RollingModeSBH();
                    //    /******************************************************/
                    //    break;
                }

                //次の分割へ
                BASE_ROLLING.COUNT++;
                /********部分最適化終わった後の処理************/
                //部分最適化問題を解き終わった
                BASE_ROLLING.SOL_MODE = BASE.OFF;

                //問題条件をもとに戻す(staticのみ)
                //ファイル数
                BASE.FILE_MAX = saveFileMax;
                BASE.RECIPROCAL_FILE_MAX = 1.0 / BASE.FILE_MAX;

                //ジョブ数
                BASE.JOB_MAX = saveJobMax;
                BASE.RECIPROCAL_JOB_MAX = 1.0 / BASE.JOB_MAX;

                //Ganttchart，LP法のγ，優先規則をローリングスケジュールに戻す，preATCMODEを設定
                BASE.CAN_DRAW_GANTT_CHART = saveCanDrawGanttChart;
                BASE.LP_GAMMA = saveLPgamma;
                BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
                BASE_DISP_GI.GI_MODE = BASE.OFF;

                if (BASE.NN_ESTIMATION_MODE || BASE.LC_ESTIMATION_MODE)
                {
                    BASE.SCHEDULING_ESTIMATION = schedulingMode;
                }
                //ファイル番号をインクリメント
                BASE_ROLLING.ROLLING_FILE_NUM++;
                /***********************************************/
            }

            /********競合場面で部分最適化出来たジョブを選択する************/
            JOB selectJob = null;
            JOB curJob = hostComputer.FirstJob;
            do
            {
                if (BASE_ROLLING.SelectJobs[MachineNum][1] == curJob.JobNum)
                {
                    //競合に入っているかどうかを確認する
                    if (MachineNum == curJob.NextMachineNum && curJob.EarStartTime <= ConfTime)
                    {
                        selectJob = curJob;
                    }

                    //競合に入っていないジョブならばエラー画面を表示し強制終了する
                    else
                    {
                        UTIL.Error("小規模問題と競合が異なる可能性があります．", MethodBase.GetCurrentMethod().Name);
                    }
                    break;
                    
                }
                curJob = curJob.right;
            } while (curJob != null);
            BASE_ROLLING.SelectJobs[MachineNum].RemoveAt(1);
            /***************************************************************/

            return selectJob;
        }

        /// <summary>
        /// 入力情報の平均値を計算する
        /// </summary>
        private void CalInputUnitsAve()
        {
            for (int data = 0; data < (BASE_NN.JOB_INPUT / 2); data++)
            {
                //JOB情報のみ競合内平均も入力情報とする
                double inputUnitAve = ConfJobDatum.Average(confJobData => confJobData.InputUnits[data * 2]);
                foreach (var confJobData in ConfJobDatum)
                {
                    confJobData.InputUnits[data * 2 + 1] = inputUnitAve;
                }
            }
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
            NNWeights = simulator.NNWeights;

            //各層の出力値の計算（１からであることに注意）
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
                        unitInfo = (unitInfo - simulator.BatchNormalAve[lNum, nNum]) / simulator.BatchNormalDis[lNum, nNum];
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

            //出力層の出力値が大きいなら（JobData[NN.IN_UNIT]はGAの優先度），ジョブ情報，優先度を更新
            ConfJobDatum[confJobNum].Priority = UnitInfo[LayorMax - 1, 0] * ConfJobDatum[confJobNum].GAPrioritiy;
            return ConfJobDatum[confJobNum].Priority;
        }

        /// <summary>
        /// 選択したジョブを加工する
        /// </summary>
        /// <param name="selectJob"></param>
        public void ProcessJob(JOB selectJob)
        {
            int processStartTime, processFinishTime;
            PROCESS process;

            /********ジョブ情報を更新する前の処理************/
            process = selectJob.GetProcess(selectJob.NextProcessNum);
            processStartTime = selectJob.EarStartTime;
            processFinishTime = processStartTime + selectJob.NextProcessTime;

            //PROCESSクラスに加工開始と終了時刻をセット
            process.ProcessStartTime = processStartTime;
            process.ProcessFinishTime = processFinishTime;

            //MACHINEクラスに加工情報をセット
            PreProcessFinishTimeOfMachine = processFinishTime;

            //NN用に記録しておく
            simulator.AllRemainProcessNum--;
            simulator.AllRemainProcessTime -= selectJob.NextProcessTime;
            simulator.MachineRemainProcessNums[MachineNum]--;
            simulator.MachineRemainProcessTimes[MachineNum] -= selectJob.NextProcessTime;

            //稼動率計算用
            StartTime = Math.Min(StartTime, processStartTime);
            /*************************************************/


            //残業時間記録用
            if (BASE_OT.OVERTIME_MODE)
            {
                // 終了時刻の属する日 (0ベース)
                int day = processFinishTime / BASE_OT.DT;

                // MachineDayOverTime の長さを十分に確保
                while (MachineDayOverTime.Count <= day)
                {
                    MachineDayOverTime.Add(0);
                }

                // その日の基準時刻
                int dayBase = day * BASE_OT.DT;
                int normalEnd = dayBase + BASE_OT.DT1;         // 通常稼働終了時刻
                int overtimeEnd = normalEnd + BASE_OT.DT2;     // 最大全稼働（通常＋残業）

                // 残業区間は「その日の通常稼働終了時刻以降の重なり」
                int overStart = Math.Max(processStartTime, normalEnd);
                int overFinish = Math.Min(processFinishTime, overtimeEnd);

                int processOverTime = 0;
                if (overFinish > overStart)
                {
                    processOverTime = overFinish - overStart;
                }

                // 仕様どおり「当日で最も長い残業時間」を記録（合算ではない）
                if (processOverTime > MachineDayOverTime[day])
                {
                    MachineDayOverTime[day] = processOverTime;
                }
            }

            /********ジョブ情報を更新する際の処理************/
            selectJob.RemainProcessTime -= selectJob.NextProcessTime;
            selectJob.NextProcessNum++;
            selectJob.RemainProcessNum--;
            if (selectJob.RemainProcessNum == -1)
            {
                UTIL.Error("残り工程数がマイナスになりました．ProcessJob()");
            }

            //最終工程でないならば
            if (selectJob.RemainProcessNum != 0)
            {
                process = selectJob.GetProcess(selectJob.NextProcessNum);
                selectJob.NextMachineNum = process.ProcessMachineNum;
                selectJob.NextProcessTime = process.ProcessTime;
            }
            //最終工程ならば
            else
            {
                //完了時刻を設定
                selectJob.CompletionTime = processFinishTime;

                //納期遅れ時間やコストなどを設定
                selectJob.DueDateShift = selectJob.DueDate - selectJob.CompletionTime;

                //納期遅れジョブであれば
                if (selectJob.DueDateShift < 0)
                {
                    selectJob.TardinessTime = Math.Abs(selectJob.DueDateShift);
                    selectJob.DuePenaltyCost = selectJob.TardinessTime * selectJob.DuePenalty;
                    selectJob.IsTardyJob = true;
                    selectJob.EarilinessTime = 0;
                    selectJob.EarilinessCost = 0;
                }
                //遅れジョブでないならば
                else
                {
                    selectJob.TardinessTime = 0;
                    selectJob.DuePenaltyCost = 0;
                    selectJob.IsTardyJob = false;
                    selectJob.EarilinessTime = selectJob.DueDateShift;
                    selectJob.EarilinessCost = selectJob.EarilinessTime * selectJob.DuePenalty;
                }
                selectJob.DueDateShift = Math.Abs(selectJob.DueDateShift);
            }

            //前工程の加工終了時刻を記憶
            selectJob.PreProcessFinishTimeOfJob = processFinishTime;
            /**************************************************/
            return;
        }

        /// <summary>
        /// SBHで選択したジョブを加工する
        /// </summary>
        /// <param name="selectJob"></param>
        public void ProcessJobSBH(JOB selectJob)
        {
            int processStartTime, processFinishTime;
            PROCESS process;

            /********ジョブ情報を更新する前の処理************/
            process = selectJob.GetProcess(selectJob.NextProcessNum);
            processStartTime = selectJob.EarStartTime;
            processFinishTime = processStartTime + selectJob.NextProcessTime;

            //PROCESSクラスに加工開始と終了時刻をセット
            process.ProcessStartTime = processStartTime;
            process.ProcessFinishTime = processFinishTime;

            //MACHINEクラスに加工情報をセット
            PreProcessFinishTimeOfMachine = Math.Max(processFinishTime, PreProcessFinishTimeOfMachine);

            //稼動率計算用
            StartTime = Math.Min(StartTime, processStartTime);
            /*************************************************/

            /********ジョブ情報を更新する際の処理************/
            selectJob.RemainProcessTime -= selectJob.NextProcessTime;
            selectJob.NextProcessNum++;
            selectJob.RemainProcessNum--;
            if (selectJob.RemainProcessNum == -1)
            {
                UTIL.Error("残り工程数がマイナスになりました．ProcessJob()");
            }

            //最終工程でないならば
            if (selectJob.RemainProcessNum != 0)
            {
                process = selectJob.GetProcess(selectJob.NextProcessNum);
                selectJob.NextMachineNum = process.ProcessMachineNum;
                selectJob.NextProcessTime = process.ProcessTime;
            }
            //最終工程ならば
            else
            {
                //完了時刻を設定
                selectJob.CompletionTime = processFinishTime;

                //納期遅れ時間やコストなどを設定
                selectJob.DueDateShift = selectJob.DueDate - selectJob.CompletionTime;

                //納期遅れジョブであれば
                if (selectJob.DueDateShift < 0)
                {
                    selectJob.TardinessTime = Math.Abs(selectJob.DueDateShift);
                    selectJob.DuePenaltyCost = selectJob.TardinessTime * selectJob.DuePenalty;
                    selectJob.IsTardyJob = true;
                    selectJob.EarilinessTime = 0;
                    selectJob.EarilinessCost = 0;
                }
                //遅れジョブでないならば
                else
                {
                    selectJob.TardinessTime = 0;
                    selectJob.DuePenaltyCost = 0;
                    selectJob.IsTardyJob = false;
                    selectJob.EarilinessTime = selectJob.DueDateShift;
                    selectJob.EarilinessCost = selectJob.EarilinessTime * selectJob.DuePenalty;
                }
                selectJob.DueDateShift = Math.Abs(selectJob.DueDateShift);
            }

            //前工程の加工終了時刻を記憶
            selectJob.PreProcessFinishTimeOfJob = processFinishTime;
            /**************************************************/
            return;
        }

        /// <summary>
        /// Slack規則
        /// </summary>
        /// <param name="job"></param>
        /// <returns></returns>
        private int CalSlack(JOB job)
        {
            int slack = job.DueDate - job.EarStartTime - job.RemainProcessTime;

            if (slack < 0)
            {
                slack = 0;
            }
            return slack;
        }

        /// <summary>
        /// Slack規則
        /// </summary>
        /// <param name="job"></param>
        /// <returns></returns>
        private int CalWorkiingTimeSlack(JOB job)
        {
            int dayOfStart = job.EarStartTime / BASE_OT.DT;
            int nonWorkingTime = (job.DueDateDay - dayOfStart) * BASE_OT.DT3;
            int slack = job.DueDate - job.EarStartTime - job.RemainProcessTime - nonWorkingTime;

            if (slack < 0)
            {
                slack = 0;
            }
            return slack;
        }

        /// <summary>
        /// Cal_W_CR_SPT
        /// </summary>
        /// <param name="job"></param>
        /// <returns></returns>
        private double Cal_W_CR_SPT(JOB job)
        {
            double W_CR_SPT;
            double margin;

            margin = ((double)job.DueDate - job.EarStartTime) / job.RemainProcessTime;
            if (margin > 1.0)
            {
                W_CR_SPT = job.DuePenalty / job.NextProcessTime / margin;
            }
            else W_CR_SPT = job.DuePenalty / job.NextProcessTime;

            return W_CR_SPT;
        }


        /// <summary>
        /// DISP_GI規則拡張版
        /// </summary>
        /// <param name="job"></param>
        /// <returns></returns>
        private double CalremainSPTEDDATC(JOB job)
        {
            int aveProcessTime, totalProcessTime = 0, confJobCount = 0;
            double appearTime;
            double appearCost;
            double k, b;
            double marginMin = double.MaxValue;

            //パラメータを設定
            k = BASE_DISP_GI.CONST_K;
            b = BASE_DISP_GI.CONST_B;

            JOB curJob = hostComputer.FirstJob;
            {
                //ジョブが完成している場合は次のジョブへ
                if (curJob.RemainProcessNum != 0)
                {
                    //－にならないために保存
                    marginMin = Math.Min(marginMin, curJob.DueDate - curJob.EarStartTime);

                    //競合ジョブならば
                    if (MachineNum == curJob.NextMachineNum && curJob.EarStartTime <= ConfTime)
                    {
                        totalProcessTime += curJob.NextProcessTime;
                        confJobCount++;
                    }
                }
                curJob = curJob.right;
            } while (curJob != null) ;
            aveProcessTime = totalProcessTime / confJobCount;

            if (CalSlack(job) - b * (job.RemainProcessTime - job.NextProcessTime) > 0)
            {
                appearTime = 1 / Math.Exp((double)(CalSlack(job) - b * (job.RemainProcessTime - job.NextProcessTime)) / (k * aveProcessTime));
            }
            else
            {
                appearTime = 1.0;
            }

            appearCost = job.DuePenalty / (job.NextProcessTime * (job.DueDate - job.EarStartTime - Math.Min(marginMin, 0))) * appearTime;
            return appearCost;
        }

        /// <summary>
        /// DISP_GI規則
        /// </summary>
        /// <param name="job"></param>
        /// <returns></returns>
        private double DISP_GI(JOB job)
        {
            int aveProcessTime = 0, confJobCount = 0;
            double appearTime;
            double appearCost = 0.0;
            double k, b;

            //パラメータを設定
            k = BASE_DISP_GI.CONST_K;
            b = BASE_DISP_GI.CONST_B;

            if (BASE_DISP_GI.ATC_RSPT == BASE_DISP_GI.ATC)
            {
                JOB curJob = hostComputer.FirstJob;
                do
                {
                    //競合ジョブなら
                    if (curJob.RemainProcessNum != 0 && MachineNum == curJob.NextMachineNum && curJob.EarStartTime <= ConfTime)
                    {
                        aveProcessTime += curJob.NextProcessTime;
                        confJobCount++;
                    }
                    curJob = curJob.right;
                } while (curJob != null);
                aveProcessTime /= confJobCount;


                if (CalSlack(job) - b * (job.RemainProcessTime - job.NextProcessTime) > 0)
                {
                    appearTime = 1 / Math.Exp((double)(CalSlack(job) - b * (job.RemainProcessTime - job.NextProcessTime)) / (k * aveProcessTime));
                }
                else
                {
                    appearTime = 1.0;
                }

                appearCost = job.DuePenalty / job.NextProcessTime * appearTime;
            }

            if (BASE_DISP_GI.ATC_RSPT == BASE_DISP_GI.RSPT)
            {
                ////RSPT規則GI化したいからここに追加
                //if (BASE_OT.OVERTIME_MODE)
                //{
                //    int dayOfStart = job.EarStartTime / BASE_OT.DT;
                //    int nonWorkingTime = (job.DueDateDay - dayOfStart) * BASE_OT.DT3; 

                //    if (CalWorkiingTimeSlack(job) > 0)
                //    {
                //        appearCost = Math.Pow((double)job.RemainProcessTime / ((double)job.DueDate - (double)job.EarStartTime - (double)nonWorkingTime), k);
                //    }
                //    else
                //    {
                //        appearCost = b;
                //    }
                //    appearCost /= job.NextProcessTime;
                //}
                //else
                //{

                    if (CalSlack(job) > 0)
                    {
                        appearCost = Math.Pow((double)job.RemainProcessTime / ((double)job.DueDate - (double)job.EarStartTime), k);
                    }
                    else
                    {
                        appearCost = b;
                    }
                    appearCost /= job.NextProcessTime;
                }
           // }
            return appearCost;

        }

        /// <summary>
        /// GT法で競合ジョブ内での最早開始時刻を求める
        /// </summary>
        /// <returns></returns>
        public int CalEarStartTimeOfConfJob()
        {
            int earStartTimeOfConfJob = int.MaxValue;
            JOB curJob = hostComputer.FirstJob;
            do
            {
                //ジョブが完成している場合は次のジョブへ かつ この機械で処理するべきジョブならば候補に入れる。
                if (curJob.RemainProcessNum != 0 && MachineNum == curJob.NextMachineNum)
                {
                    //最早開始可能時刻を更新
                    earStartTimeOfConfJob = Math.Min(earStartTimeOfConfJob, curJob.EarStartTime);
                }
                curJob = curJob.right;
            } while (curJob != null);

            return earStartTimeOfConfJob;
        }
    }
}
