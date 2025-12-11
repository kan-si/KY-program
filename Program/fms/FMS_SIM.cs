using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace fms
{
    public class SIM : LAN
    {
        // ガントチャートを描写するかの変数（GAのためにfalseを初期値に）
        public bool CanDrawGantt = false;

        //結果をファイル書き込みするかの変数（GAのためにfalseを初期値に）
        public bool CanRecordResult = false;

        //教師データを保存するかの変数（GAのためにfalseを初期値に）
        public bool CanSaveTea = false;

        //GT法で使う変数
        public int EarStartTimeOfAllJob;//全ジョブの最早開始時間
        public int EarStartTimeOfConfJob;//競合ジョブの最早開始時間
        public int EarFinishTimeOfAllJob;//全ジョブ最早終了時間
        public int EarFinishJobNum;//全ジョブ最早終了可能時刻のジョブ番号
        public int ConfMachineNum;//コンフリクト機械
        public double[] MachineBusyNums;//機械の混雑度(JOB)
        public double[] MachineBusyTimes;//機械の混雑度(TIME)
        public double[] EarFinishTimeOfMachine;

        //preATCで使用
        public double CONST_K;
        public double CONST_B;

        //バッチノーマライゼーション用平均分散
        public double[,] BatchNormalAve;
        public double[,] BatchNormalDis;

        //現在使用していないもの
        public double[] NormalizationAve;//入力データの正規化に使用
        public double[] NormalizationDis;//入力データの正規化に使用
        public double[,] ProperVector;//白色化データ（固有ベクトル）

        //NNの入力値として用いるスケジューリング情報
        public double AllProcessNum;
        public double AllProcessNumAve;
        public double AllRemainProcessNum;
        public double AllProcessTime;
        public double AllDueTime;
        public double AllProcessTimeAve;
        public double AllRemainProcessTime;

        //NNの入力値として用いる機械情報
        public double[] MachineProcessNums;
        public double[] MachineRemainProcessNums;
        public double[] MachineProcessTimes;
        public double[] MachineRemainProcessTimes;

        //GA用
        public double[,,] GAPriorities;//優先度
        public double[,,] GAMachineOT;//日程毎の機械残業許可時間

        //NN用
        public double[,] UnitInfo;
        public SIM sim;

        //計算時間測定用
        Stopwatch stopWatchDISP = new Stopwatch();

        //ローリングスケジューリングでTWK法を用いて小規模問題を作成する場合
        Random Random = new Random(0);

        //SBH用
        public SBH sbh;
        public NOMAL_GA[] sbhga;


        /// <summary>
        /// 配列初期化やオブジェクトの生成，使用するルールの決定を行う．
        /// </summary>
        /// <param name="form"></param>
        public SIM(GANTT_FORM form) : base(form)
        {
            simulator = this;
            /********SIMのフィールド配列変数を初期化する************/
            InitializeSIM();//立ち上げ時に初期化する場合には後でサイズの変更をするのが難しくなるため．
            /*******************************************************/

            /********オブジェクト生成とオブジェクトの共通化************/
            hostComputer = new HOST_COMPUTER(form, this);//SIMのhostComputerオブジェクトを生成
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                Machines[mNum] = new MACHINE(form, this, hostComputer);//SIMのMachines[]オブジェクトを生成
                Machines[mNum].MachineNum = mNum;//それぞれのオブジェクトに異なる番号を与える（多態性）
            }
            hostComputer.Machines = Machines;//共通化
            DISP_GI = new DISP_GI(form, this, hostComputer);//SIMのDISP_GIオブジェクトを生成
            /**********************************************************/

            /********使用するルールを決定************/
            SelectRule();
            /****************************************/
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="form"></param>
        public SIM(GANTT_FORM form, SBH sbh) : base(form)
        {
            //SIMのフィールド変数を初期化する
            InitializeSIM();

            //オブジェクト生成
            hostComputer = new HOST_COMPUTER(form, this);
            this.sbh = sbh;

            //配列作成とオブジェクト生成し
            //MahineesそれぞれからSIMクラスのHostComputerオブジェクトが見れるようにする
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                Machines[mNum] = new MACHINE(form, this, hostComputer);
                Machines[mNum].MachineNum = mNum;
            }
            for (int sNum = 1; sNum <= SBH.DIVISION_NUM; sNum++)
            {
                sbhga[sNum] = new NOMAL_GA(sbh);
            }

            hostComputer.Machines = Machines;

            //使用するルールを決定
            if (BASE.SELECT_RULE == -1)
            {
                SelectRule();
            }
        }

        /// <summary>
        /// SIMのフィールド配列変数を初期化する
        /// </summary>
        private void InitializeSIM()
        {
            //立ち上げ時に初期化する場合には後でサイズの変更をするのが難しくなるため．
            Machines = new MACHINE[BASE.MACHINE_MAX + 1];
            EarFinishTimeOfMachine = new double[BASE.MACHINE_MAX + 1];
            GAPriorities = new double[SCHEDULING_GA.POPULATION, BASE.JOB_MAX, BASE.PROCESS_MAX + 1];
            GAMachineOT = new double[SCHEDULING_GA.POPULATION, BASE.MACHINE_MAX + 1, (BASE_ROLLING.DELTA_F / BASE_OT.DT) + 5];
            ConfJobDatum = new List<CONFJOB_DATA>();
            NNWeights = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];
            BatchNormalAve = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX + 1];
            BatchNormalDis = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX + 1];
            NormalizationAve = new double[BASE_NN.UNIT_MAX];
            NormalizationDis = new double[BASE_NN.UNIT_MAX];
            ProperVector = new double[BASE_NN.INPUT_UNIT, BASE_NN.INPUT_UNIT];
            sbhga = new NOMAL_GA[SBH.DIVISION_NUM + 1];
        }

        /// <summary>
        /// SBH用
        /// </summary>
        public void InitiallizeSBHGA()
        {
            sbhga = new NOMAL_GA[SBH.DIVISION_NUM + 1];
            for (int sNum = 1; sNum <= SBH.DIVISION_NUM; sNum++)
            {
                sbhga[sNum] = new NOMAL_GA(sbh);
            }
        }

        /// <summary>
        /// 使用するルールを選択
        /// </summary>
        /// <returns></returns>
        public void SelectRule()
        {
            //ルールが決まっているならば選びなおす必要はない
            if (BASE.SELECT_RULE != -1) return;

            //使用するルールを選択
            int Rule = 0;
            SELECT_RULE_FORM srf = new SELECT_RULE_FORM();

            //この部分が表示される
            srf.addListBox();
            srf.addListBox("使用するDISPルールを選択してください");
            srf.addListBox();
            srf.addListBox("-----------------NN関連-------------------");
            srf.addListBox("MAKE_SOL_SCH: 0");
            srf.addListBox("NN: 1000");
            srf.addListBox();
            srf.addListBox("-----------------NN関連-------------------");
            srf.addListBox("SLACK: 50");
            srf.addListBox("EDD: 51");
            srf.addListBox();
            srf.addListBox("--------------良いだろうルール------------");
            srf.addListBox("DISP_GI: 101");
            srf.addListBox();
            srf.addListBox("---------------脱出したいとき-------------");
            srf.addListBox("-1で強制終了");
            srf.addListBox();
            srf.ShowDialog();

            try
            {
                Rule = int.Parse(srf.input);
                if (Rule == -1)
                {
                    UTIL.Error("終了します");
                }
            }

            //エラーがあるならば再帰呼出を行う
            catch
            {
                srf.Dispose();
                SelectRule();
            }
            srf.Dispose();

            //GT方法と混合させるルールを設定する
            BASE.SELECT_RULE = Rule;
        }

        /// <summary>
        /// NNにおいてテスト用問題を解く
        /// </summary>
        public void SolProblem_NN()
        {
            switch (BASE_NN.SOL_PROBLEM_MODE)
            {
                case BASE_NN.SELECT_JOB:
                    if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                    {
                        BASE_NN.SOL_MODE = BASE.ON;
                        gcf.SetCurMode(GANTT_BASE.SBH_MODE);
                        gcf.Start();
                        BASE_NN.SOL_MODE = BASE.OFF;
                    }
                    else
                    {
                        BASE.SELECT_RULE = BASE.NN;
                        BASE_NN.SOL_MODE = BASE.ON;
                        bool saveCanDrawGanttChart = BASE.CAN_DRAW_GANTT_CHART;
                        BASE.CAN_DRAW_GANTT_CHART = false;
                        UTIL.ResetDirectory(file.FOLDANAME_RESULT);
                        StartDISP();
                        BASE_NN.SOL_MODE = BASE.OFF;
                        BASE.CAN_DRAW_GANTT_CHART = saveCanDrawGanttChart;
                    }
                    break;

                case BASE_NN.FUNCTION:
                    BASE_NN.SOL_MODE = BASE.ON;
                    BASE_ROLLING.ROLLING_FILE_NUM = 0;
                    gcf.SetCurMode(GANTT_BASE.DISP_MODE);
                    gcf.Start();
                    BASE_ROLLING.SUM_TOTAL_JOB = 0;
                    break;
            }
        }

        public void SolProblem_LC()
        {
            BASE_ROLLING.ROLLING_FILE_NUM = 0;
            if (BASE_LC.LC_GA_MODE && BASE_LC.SOL_PROBLEM)
            {
                BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
                BASE_DISP_GI.GI_MODE = BASE.OFF;
                SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
                SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;

            }

            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Start();
            BASE_ROLLING.SUM_TOTAL_JOB = 0;
        }



        /// <summary>
        /// DISPでシミュレーション開始
        /// </summary>
        /// <returns></returns>
        public void StartDISP()
        {

            /********問題ごとでかわらないものはここで設定************/
            SetForAllFile();
            /********************************************************/

            /********計算時間の測定を開始する************/
            UTIL.RestartCalTime(stopWatchDISP);
            /********************************************/

            /********ファイルを変えてGT法を用いてシミュレーションを行う************/
            for (int fNum = 0; fNum < BASE.FILE_MAX; fNum++)
            {
                //ジョブ情報を読み込み，連結リストを作成
                hostComputer.ReadJobInfo(fNum);

                //問題ごとでかわるものはここで設定する
                SetForOneFile(fNum);

                //問題を解く直前の処理はここで行う
                SetBeforeSol();

                //GT法でシミュレーション
                StartGT(fNum, 0);

                //ガントチャート用にジョブの情報を記録しておく
                gcf.SaveGanttChartOfFile(fNum, CanDrawGantt);

                //問題を解き終わった直後の処理
                SetAfterSol();
            }
            /***********************************************************************/

            /********計算時間の測定を終了する************/
            UTIL.StopCalTime(stopWatchDISP, file.FILENAME_CALTIME);
            /********************************************/

            /********ファイルの統計を出力する************/
            hostComputer.StatisticsResult();
            /********************************************/
        }

        /// <summary>
        /// GT法によるシミュレーション
        /// </summary>
        /// <param name="fNum"></param>
        public void StartGT(int fNum, int popNum)
        {
            bool isSchedulingFinished = false;
            JOB selectJob;

            /********機械の情報とスケジュール全体の情報************/
            SetNNInfo();
            /******************************************************/

            /********第一工程の情報を入力************/
            SetFirstActionInfo();
            /****************************************/

            /********GT法を用いたスケジューリング************/
            do
            {

                //ジョブ各々の最早開始可能時刻の計算
                CalEarStartTime(ref isSchedulingFinished, popNum);

                //全てのジョブが完成したらシミュレーション終了
                if (isSchedulingFinished) break;

                //すべてのジョブの中での最早終了時刻を計算する
                CalEarFinishTime();

                //競合ジョブ内での最早開始時刻を求める
                EarStartTimeOfConfJob = Machines[ConfMachineNum].CalEarStartTimeOfConfJob();

                //機械の現在の待ち時間を求める
                if (BASE_NN.MACHINE_INPUT != 0 && (CanSaveTea || BASE.SELECT_RULE == BASE.NN))
                {
                    CalMachineBusy();
                }

                //部分最適化再現時以外
                if (!(BASE.SELECT_RULE == BASE.ROLLING_SCHEDULING) || BASE_ROLLING.SOL_MODE == BASE.ON)
                {
                    //GT法で次加工ジョブを選択する
                    selectJob = Machines[ConfMachineNum].SelectJob(fNum, popNum);
                }
                else//ローリングスケジュールで次の加工ジョブを選択する、負荷計画も行う
                {
                    selectJob = StartRollingSchedule(fNum);

                }
                //selectJob = Machines[ConfMachineNum].SelectJob(fNum, popNum);

                //スケジュール保存用
                if (SCHEDULING_GA.SaveJobOrderMode == BASE.ON)
                {
                    SCHEDULING_GA.JobOrder[selectJob.NextMachineNum].Add(selectJob.JobNum);
                }

                //部分最適化時にはローリングスケジューリングの探索用に保存しておく,これを先頭からとりだして再現している
                SetOTRollingJobNum(selectJob);


                //選択されたジョブを加工する
                Machines[selectJob.NextMachineNum].ProcessJob(selectJob);

            } while (true);
            /**********************************************/

            /********Ganttchartを書き始める************/
            gcf.StartGanttChart(fNum, CanDrawGantt);
            /******************************************/

            /********一つのファイルに対する結果の集計と記録************/
            hostComputer.CalResultOfFile(fNum);
            /**********************************************************/
        }



        /// <summary>
        /// ローリングスケジューリングのためのパーツファイルを作成、負荷計画を行う
        /// </summary>
        public void PrepareRollingScheduling(int fNum)
        {
            //ローリングスケジュール、負荷計画のためのデータをセット
            int totalJob = SetRollingSchedulingInfo();


            //負荷計画を行う
            CreateLoadPlanninglist();

            //負荷計画から残業時間の決定
            DetermineOvertime();

            //ローリングスケジューリングのためのファイルを作成
            RecordRollingSchedulingFile(totalJob, fNum);


        }

        /// <summary>
        /// ローリングスケジューリングのための情報をセットする
        /// </summary>
        /// <returns></returns>
        private int SetRollingSchedulingInfo()
        {
            //ローリングスケジューリングのための区切る時間を計算する
            int separateStartime = BASE_ROLLING.COUNT * BASE_ROLLING.DELTA_T;
            int separateFinishTime = separateStartime + BASE_ROLLING.DELTA_F;
            int PlanningFinishiTime = separateStartime + BASE_OT.DELTA_P;


            //ローリングスケジューリング,負荷計画の対象かどうかを求める
            int totalJob = 0;
            JOB curJob = hostComputer.FirstJob;
            do
            {
                //初期化
                curJob.IsRollingJob = false;
                curJob.IsPlanningJob = false;


                //工程数が0ではなく，かつローリングスケジューリングの対象ならば
                if (curJob.RemainProcessNum != 0 && curJob.EarStartTime <= separateFinishTime)
                {
                    //ローリングスケジューリング用の情報をセットする
                    curJob.RollingArrivalTime = curJob.EarStartTime;
                    curJob.RollingTotalProcessNum = curJob.TotalProcessNum - curJob.NextProcessNum + 1;
                    curJob.RollingTotalProcessTime = curJob.RemainProcessTime;
                    curJob.RollingStartProcessNum = curJob.NextProcessNum;

                    //含まれているジョブであるので更新する
                    curJob.IsRollingJob = true;

                    //ローリングに含まれているジョブ合計を計算する
                    totalJob++;
                }

                //工程数が0ではなく，かつ負荷計画の対象ならば
                if (curJob.RemainProcessNum != 0 && curJob.EarStartTime <= PlanningFinishiTime)
                {

                    //負荷計画に含まれているジョブであるので更新する
                    curJob.IsPlanningJob = true;

                }



                curJob = curJob.right;
            } while (curJob != null);
            return totalJob;
        }

        // <summary>
        /// 負荷計画のリストを作成
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="totalJob"></param>
        private void CreateLoadPlanninglist()
        {
            if (!BASE_OT.MAKE_PLANNINGLIST_MODE)
            {
                return;
            }


            int separateStarttime = BASE_ROLLING.COUNT * BASE_ROLLING.DELTA_T;

            int Dt = BASE_OT.DT;
            int Dt1 = BASE_OT.DT1;
            int Dt2 = BASE_OT.DT2;
            int Dt3 = BASE_OT.DT3;

            //前回の負荷計画表を初期化
            Array.Clear(BASE_OT.LIST_OF_LOAD_PLANS, 0, BASE_OT.LIST_OF_LOAD_PLANS.Length);

            JOB curJob = hostComputer.FirstJob;
            do
            {
                //対象ジョブならば
                if (curJob.IsPlanningJob)
                {
                    int planningstarttime = curJob.EarStartTime - separateStarttime;
                    int planningslack = Math.Max((curJob.DueDate - curJob.EarStartTime), 0);

                    int Jobstartbucket;

                    //残っている工程時間を対応する日付に張り付けていく
                    for (int i = curJob.NextProcessNum; i < curJob.RemainProcessNum; i++)
                    {
                        Jobstartbucket = ((planningstarttime) + (i - curJob.NextProcessNum) * ((planningslack) / curJob.RemainProcessNum)) / Dt;
                        BASE_OT.LIST_OF_LOAD_PLANS[curJob.Processes[i].ProcessMachineNum, Jobstartbucket] += curJob.Processes[i].ProcessTime;

                    }

                }
                curJob = curJob.right;
            } while (curJob != null);



            //負荷計画表を表示
            //PrintLoadPlan();

        }

        /// <summary>
        /// 計算された負荷計画をコンソールに表形式で出力
        /// 縦軸が機械、横軸が日付
        /// </summary>
        public void PrintLoadPlan()
        {
            Console.WriteLine("\n--- 負荷計画 (機械別・日別) ---");

            int numMachines = BASE_OT.LIST_OF_LOAD_PLANS.GetLength(0);
            int numDays = BASE_OT.LIST_OF_LOAD_PLANS.GetLength(1);

            // ヘッダー（日付）を出力
            // $"{値,桁数}" は、値を指定した桁数で整形します。マイナスで左寄せ、プラスで右寄せ。
            Console.Write($"{"機械ID",-8} |");
            for (int day = 0; day < numDays; day++)
            {
                Console.Write($" Day {day,-5} |");
            }
            Console.WriteLine();

            // ヘッダーの区切り線
            Console.WriteLine(new string('-', 10 + (11 * numDays)));

            // 各機械の負荷を出力
            for (int machine = 1; machine < numMachines; machine++)
            {
                Console.Write($"Machine {machine,-3} |"); // 機械番号
                for (int day = 0; day < numDays; day++)
                {
                    int load = BASE_OT.LIST_OF_LOAD_PLANS[machine, day];
                    Console.Write($" {load,-8} |"); // 負荷
                }
                Console.WriteLine();
            }
            Console.WriteLine("------------------------------------\n");


        }

        private void DetermineOvertime()
        {

            if (!BASE_OT.MAKE_PLANNINGLIST_MODE)
            {
                BASE_OT.PER_OTRATIO = BASE_OT.DEFAULT_PER_OTRATIO;

                return;
            }


            //配列の0番目の要素を飛ばして一次元変換、機械番号が１から始まるため
            // 2次元配列の次元数を取得
            int numMachines = BASE_OT.LIST_OF_LOAD_PLANS.GetLength(0); // 1次元目の長さ（行数）
            int numDays = BASE_OT.LIST_OF_LOAD_PLANS.GetLength(1);     // 2次元目の長さ（列数）

            // 結果を一時的に格納するリストを作成
            var tempList = new List<double>();

            // 2重ループで配列を走査            
            for (int i = 1; i < numMachines; i++) // i=0 (1次元目のインデックスが0) をスキップ
            {
                for (int j = 0; j < numDays; j++)
                {
                    // 1次元目のインデックスが 1 以上の要素だけを double にキャストしてリストに追加
                    tempList.Add((double)BASE_OT.LIST_OF_LOAD_PLANS[i, j]);
                }
            }


            // 最後にリストを配列に変換
            double[] InputInfo = tempList.ToArray();

            InputInfo = InputInfo.Select(d => d / 100.0).ToArray();

            //機械ごとの残業率を決定
            BASE_OT.MACHINE_PER_OTRATIO = CalNNOTRatio(InputInfo)
                                  .Select(d => (int)(d * 100))
                                  .ToArray();


        }

        /// <summary>
        /// 入力情報のみセットする
        /// </summary>
        /// <param name="confJobNum"></param>




        private double[] CalNNOTRatio(double[] InputInfo)
        {
            int nUnitMax, wUnitMax;
            double unitInfo, boundaryValue;

            //扱いやすいように参照ごと代入
            LayorMax = BASE_NN.LAYOR_MAX;
            NNStructure = BASE_NN.NN_STRUCTURE;
            NNWeights = BASE_NN.NNweight;
            UnitInfo = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX];

            for (int uNum = 0; uNum < BASE_NN.INPUT_UNIT; uNum++)
            {
                UnitInfo[0, uNum] = InputInfo[uNum];
            }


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

            // --- 戻り値の作成部分 --- // ← 変更
            int outputLayerIndex = LayorMax - 1;
            int outputUnitCount = NNStructure[outputLayerIndex]; // ここが8になるはず
            double[] outputValues = new double[outputUnitCount];

            // 最終層の全ユニットの値を配列にコピー
            for (int i = 0; i < outputUnitCount; i++)
            {
                outputValues[i] = UnitInfo[outputLayerIndex, i];
            }

            return outputValues; // 最終層の出力（8ユニット分）を配列で返す
        }



        /// <summary>
        /// ローリングスケジューリングのためのパーツファイルを作成
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="totalJob"></param>
        private void RecordRollingSchedulingFile(int totalJob, int fNum)
        {
            //納期設定用に変数を準備しておく
            double newDueRatio;
            int newDueDate;


            //作成するファイルを決定
            fileWriter = new StreamWriter(file.FILENAME_NN_SEPARATEPARTS + BASE_ROLLING.ROLLING_FILE_NUM + ".dat", true, Encoding.GetEncoding("SHIFT_JIS"));

            //ファイルに書く
            fileWriter.WriteLine(totalJob);
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                fileWriter.Write(Machines[mNum].PreProcessFinishTimeOfMachine + "\t");//機械の制約条件も書き込む
            }
            fileWriter.WriteLine();
            //パーツファイルのどこに何が書いてあるのかを書き込む
            UTIL.RecordPartsInfo(fileWriter);

            //ローリングスケジューリングの対象ジョブ全ての情報を書く
            PROCESS process;
            JOB curJob = hostComputer.FirstJob;
            do
            {
                //対象ジョブならば
                if (curJob.IsRollingJob)
                {
                    //新たな納期を決定する
                    switch (BASE_ROLLING.DUE_DATE_MODE)
                    {
                        case BASE_ROLLING.ORIGINAL_DUE_DATE:
                            newDueDate = curJob.DueDate;
                            break;


                        case BASE_ROLLING.TWK_DUE_DATE:
                            newDueRatio = Random.Next((int)(BASE.DUE_MIN * 10.0), (int)(BASE.DUE_MAX * 10.0 + 1)) / 10.0;
                            newDueDate = (int)newDueRatio * curJob.RollingTotalProcessTime + curJob.EarStartTime;
                            break;
                    }

                    //ファイルに出力し新たな問題を作成する
                    fileWriter.Write(curJob.JobNum + "\t");
                    fileWriter.Write("FMS-ID" + curJob.JobNum + "\t");
                    fileWriter.Write("FMS-Example" + curJob.JobNum + "\t");
                    fileWriter.Write(curJob.RollingTotalProcessNum + "\t");
                    fileWriter.Write(curJob.RollingArrivalTime + "\t");
                    fileWriter.Write(newDueDate + "\t");
                    fileWriter.Write(1 + "\t");
                    fileWriter.WriteLine(curJob.DuePenalty + "\t");

                    for (int pNum = curJob.RollingStartProcessNum; pNum <= curJob.TotalProcessNum; pNum++)
                    {
                        //工程情報
                        process = curJob.GetProcess(pNum);

                        //工程情報を出力
                        fileWriter.Write(1 + "\t");
                        fileWriter.Write(process.ProcessDueDate + "\t");
                        fileWriter.WriteLine("TASK1" + "\t");
                        fileWriter.Write("\t" + process.ProcessMachineNum + "\t");
                        fileWriter.WriteLine(process.ProcessTime + "\t");
                    }
                    fileWriter.WriteLine();
                }
                curJob = curJob.right;
            } while (curJob != null);
            fileWriter.Close();

            //ジョブ数の推移や全小規模ファイルのジョブ数の平均値を算出する
            fileWriter = new StreamWriter(file.FILENAME_NN_SEPARATETOTALJOB + fNum + ".dat", true);
            fileWriter.WriteLine(totalJob);
            fileWriter.Close();
            BASE_ROLLING.SUM_TOTAL_JOB += totalJob;
        }

        public JOB StartRollingSchedule(int fNum)
        {
            /********部分最適化を行う場合************/
            if (BASE_ROLLING.COUNT * BASE_ROLLING.DELTA_T < EarFinishTimeOfAllJob)
            {
                //カウントを更新
                BASE_ROLLING.COUNT = EarFinishTimeOfAllJob / BASE_ROLLING.DELTA_T;
                /********実際にジョブを選ぶために部分最適化を行う前の処理************/
                //分割ファイル,負荷計画表を作成する
                PrepareRollingScheduling(fNum);

                /********************************************************************/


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

                        //LCによる評価関数を使用するなら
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

            /********競合場面で部分最適化出来たジョブ情報を返す************/
            JOB selectJob = null;
            JOB curJob = hostComputer.FirstJob;
            do
            {
                if (BASE_ROLLING.OTSelectJobs[0].Item1 == curJob.JobNum)
                {
                    selectJob = curJob;
                    //競合機械（処理させる機械）を正しくなるように更新
                    ConfMachineNum = BASE_ROLLING.OTSelectJobs[0].Item2;
                    selectJob.EarStartTime = BASE_ROLLING.OTSelectJobs[0].Item3;
                }
                curJob = curJob.right;
            } while (curJob != null);
            BASE_ROLLING.OTSelectJobs.RemoveAt(0);
            /***************************************************************/

            return selectJob;
        }


        /// <summary>
        /// 問題ごとでかわらないものはここで設定
        /// </summary>
        public void SetForAllFile()
        {
            //ローリングスケジュールの場合LP_GANMAを選択しない
            if (BASE_ROLLING.SOL_MODE == BASE.ON)
            {
                //NNを用いるなら
                if ((BASE.NN_ESTIMATION_MODE || BASE_OT.MAKE_PLANNINGLIST_MODE) && BASE_NN.SOL_MODE != BASE.ON)
                {
                    SetNN();
                    BASE_NN.NNweight = (double[,,])NNWeights.Clone();
                }

                return;
            }

            //DISP_GI規則に関するパラメータを自動で調整する場合，LP法のγも探索を行う
            if (BASE_DISP_GI.ATC_ALL_TRIAL_MODE == BASE.ON)
            {
                DISP_GI.StartATCAllTrial();
            }



            //DISP_GI規則のパラメータ以外で全問題共通のものはこれより下で書く
            else
            {
                switch (BASE.SELECT_RULE)
                {
                    //NNならば構造と重みを読取る
                    case BASE.NN:
                        SetNN();
                        break;

                    //DISP_GI規則ならばLP法のガンマを調整する
                    case BASE.DISP_GI:
                        SetLpGanma();
                        break;
                }
            }
        }

        /// <summary>
        /// LpGanmaを決定する
        /// </summary>
        public void SetLpGanma()
        {
            //LP法のパラメータが1ではなければ任意に変更しているものとする
            if (BASE.LP_GAMMA != 1) return;

            //LpGanmaを決定する
            LP_GANMA_FORM lgf = new LP_GANMA_FORM();
            lgf.ShowDialog();
        }

        /// <summary>
        /// NNの構造と重みを設定する
        /// </summary>
        public void SetNN()
        {
            //テスト用問題を解くならば設定済み
            if (BASE_NN.SOL_MODE == BASE.ON) return;

            //NNの構造の読み取り
            SetNNStructure();

            //NNの重みの読み込み
            switch (BASE_NN.WEIGHT_MODE)
            {
                case BASE_NN.PRIORITY:
                    ReadNNWeight();
                    break;
            }
        }

        public void SetNNSBH()
        {
            //NNの構造の読み取り
            SetNNStructure();
            //テスト用問題を解くならば設定済み
            if (BASE_NN.SOL_MODE == BASE.ON) return;
            //NNの重みの読み込み
            switch (BASE_NN.WEIGHT_MODE)
            {
                case BASE_NN.PRIORITY:
                    ReadNNWeight();
                    break;
            }
        }

        /// <summary>
        /// NN構造をセット
        /// </summary>
        public void SetNNStructure()
        {
            LayorMax = BASE_NN.LAYOR_MAX;
            NNStructure = BASE_NN.NN_STRUCTURE;
        }

        /// <summary>
        /// NN重みデータの読取
        /// </summary>
        private void ReadNNWeight()
        {
            //重みファイルからNN実行に使う重みを読み込む
            fileReader = new StreamReader(file.FILENAME_NN_WEIGHT, Encoding.GetEncoding("Shift_JIS"));
            nextReader = new FileNextReader(fileReader);

            //ユニット数が構成と重みファイルで異なっているかどうかを調べる
            for (int lNum = 0; lNum < LayorMax; lNum++)
            {
                if (int.Parse(nextReader.NextRead()) != NNStructure[lNum])
                {
                    UTIL.Error("第" + lNum + "層のユニット数が異なります．ReadNNWeight()");
                }
            }

            //入力データの正規化に使用
            for (int uNum = 0; uNum < BASE_NN.INPUT_UNIT; uNum++)
                NormalizationAve[uNum] = double.Parse(nextReader.NextRead());
            for (int uNum = 0; uNum < BASE_NN.INPUT_UNIT; uNum++)
                NormalizationDis[uNum] = double.Parse(nextReader.NextRead());

            //白色化：固有値ベクトル
            for (int uNum = 0; uNum < BASE_NN.INPUT_UNIT; uNum++)
            {
                for (int uNum2 = 0; uNum2 < BASE_NN.INPUT_UNIT; uNum2++)
                {
                    ProperVector[uNum, uNum2] = double.Parse(nextReader.NextRead());
                }
            }

            //バッチノーマライゼーション：平均・分散（中間層と出力層のみ）
            for (int lNum = 1; lNum < LayorMax; lNum++)
            {
                for (int uNum = 0; uNum < NNStructure[lNum]; uNum++)
                {
                    BatchNormalAve[lNum, uNum] = double.Parse(nextReader.NextRead());
                }
            }
            for (int lNum = 1; lNum < LayorMax; lNum++)
            {
                for (int uNum = 0; uNum < NNStructure[lNum]; uNum++)
                {
                    BatchNormalDis[lNum, uNum] = double.Parse(nextReader.NextRead());
                }
            }

            //重みの格納（＋１していることに注意）
            for (int lNum = 1; lNum < LayorMax; lNum++)
            {
                for (int nUnitNum = 0; nUnitNum < NNStructure[lNum]; nUnitNum++)
                {
                    for (int wUnitNum = 0; wUnitNum < NNStructure[lNum - 1] + 1; wUnitNum++)
                    {
                        NNWeights[lNum, nUnitNum, wUnitNum] = double.Parse(nextReader.NextRead());
                    }
                }
            }

            //ファイルを閉じる
            fileReader.Close();
        }

        /// <summary>
        /// 問題ごとでかわるものはここで設定する
        /// </summary>
        /// <param name="fNum"></param>
        public void SetForOneFile(int fNum)
        {
            switch (BASE.SELECT_RULE)
            {
                //ソルバーならアンサーファイル読取
                case BASE.MAKE_SOL_SCH:
                    ReadSolverAnswer(fNum);
                    break;

                //GIならばGIを始める
                case BASE.DISP_GI:
                    if (BASE_DISP_GI.GI_MODE == BASE.ON || BASE_ROLLING.GI_MODE == BASE.ON)
                    {
                        if (!BASE_OT.OVERTIME_MODE)
                        {
                            DISP_GI.StartPreATC(fNum);
                        }
                        else
                        {
                            //DISP_GI.StartPreATC(fNum);
                            DISP_GI.StartPreATC_OTRATIO(fNum);
                        }

                    }
                    break;
            }
        }

        /// <summary>
        /// 問題を解く直前の処理はここで行う
        /// </summary>
        public void SetBeforeSol()
        {
            //結果をとることとGanttchartを書くかどうか
            CanRecordResult = true;
            CanDrawGantt = BASE.CAN_DRAW_GANTT_CHART;

            //ローリングスケジューリングならば教師データを取得する
            if (BASE.SELECT_RULE == BASE.ROLLING_SCHEDULING)
            {
                CanSaveTea = BASE_NN.CAN_SAVE_TEA_DATA;
            }

            //ローリングスケジューリングで部分最適化を行っているならばモードの設定と教師データは取得しない
            if (BASE_ROLLING.SOL_MODE == BASE.ON)
            {
                CanRecordResult = false;//結果をとるか
                CanSaveTea = false;
                SCHEDULING_GA.BEST_SIMULATION_MODE = BASE.ON;//一番良い個体でシュミレーションするという意味
                BASE_ROLLING.SelectJobs.Clear();//順番を保存する
                BASE_ROLLING.OTSelectJobs.Clear();
                //Listの0次元にダミーリストを作成し，機械ごとの処理順を保存する用
                for (int mNum = 0; mNum <= BASE.MACHINE_MAX; mNum++)
                {
                    List<int> dummy_list = new List<int>();
                    dummy_list.Add(-1);
                    BASE_ROLLING.SelectJobs.Add(dummy_list);
                }
            }

            //GA単独でも教師データを取得する
            else if (gcf.CurMode == GANTT_BASE.GA_MODE)
            {
                CanSaveTea = BASE_NN.CAN_SAVE_TEA_DATA;
                SCHEDULING_GA.BEST_SIMULATION_MODE = BASE.ON;
            }
        }

        /// <summary>
        /// 問題を解き終わった直後の処理
        /// </summary>
        public void SetAfterSol()
        {
            //ジョブの情報を消す
            hostComputer.DeleteJob();

            //結果をとることとGanttchartを書くかどうか
            CanRecordResult = false;
            CanDrawGantt = false;

            if (gcf.CurMode == GANTT_BASE.GA_MODE)
            {
                CanSaveTea = false;
                SCHEDULING_GA.BEST_SIMULATION_MODE = BASE.OFF;
            }
        }

        /// <summary>
        /// NNで用いる機械の情報とスケジュール全体の情報を格納している
        /// </summary>
        private void SetNNInfo()
        {
            PROCESS process;
            JOB curJob;

            //初期化
            AllProcessNum = 0;
            AllProcessTime = 0;
            AllDueTime = 0;
            MachineProcessNums = new double[BASE.MACHINE_MAX + 1];
            MachineProcessTimes = new double[BASE.MACHINE_MAX + 1];

            //各機械の処理時間と処理工程数の総和を計算
            curJob = hostComputer.FirstJob;
            do
            {
                AllProcessNum += curJob.TotalProcessNum;
                AllProcessTime += curJob.TotalProcessTime;
                AllDueTime += curJob.DueDate;
                for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    process = curJob.GetProcess(pNum);
                    MachineProcessNums[process.ProcessMachineNum]++;
                    MachineProcessTimes[process.ProcessMachineNum] += process.ProcessTime;
                }
                curJob = curJob.right;
            } while (curJob != null);

            //残り処理時間や工程数は最大値と同じ
            AllRemainProcessNum = AllProcessNum;
            AllRemainProcessTime = AllProcessTime;
            MachineRemainProcessNums = MachineProcessNums.ToArray();
            MachineRemainProcessTimes = MachineProcessTimes.ToArray();
        }

        /// <summary>
        /// 第一工程の情報を入力
        /// </summary>
        public void SetFirstActionInfo()
        {
            PROCESS process;
            JOB curJob;

            //ジョブそれぞれに情報を設定する
            curJob = hostComputer.FirstJob;
            do
            {
                process = curJob.GetProcess(1);
                curJob.NextMachineNum = process.ProcessMachineNum;
                curJob.NextProcessNum = 1;
                curJob.NextProcessTime = process.ProcessTime;
                curJob.RemainProcessTime = curJob.TotalProcessTime;
                curJob.RemainProcessNum = curJob.TotalProcessNum;
                curJob.CompletionTime = 0;
                curJob.EarStartTime = curJob.ArrivalTime;
                curJob.PreProcessFinishTimeOfJob = curJob.ArrivalTime;
                curJob = curJob.right;
            } while (curJob != null);

            //機械情報の初期化
            //機械情報の初期化
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                //逐次最適化でも機械
                if (BASE_ROLLING.SOL_MODE == BASE.ON)
                {
                    Machines[mNum].PreProcessFinishTimeOfMachine = Machines[mNum].RollingPreProcessFinishTimeOfMachine;
                    Machines[mNum].StartTime = Machines[mNum].RollingPreProcessFinishTimeOfMachine;
                }

                //最終終了時刻を現在時刻に
                else
                {
                    Machines[mNum].PreProcessFinishTimeOfMachine = 0;
                }

                //各機械で第一工程を処理したかどうか
                Machines[mNum].IsSetStartTime = false;
            }            //starttimeの初期化

            //ローリングスケジュールのカウントを初期化
            if (BASE.SELECT_RULE == BASE.ROLLING_SCHEDULING)
            {
                BASE_ROLLING.COUNT = 0;
            }
        }

        /// <summary>
        /// ジョブ各々の最早開始可能時刻の計算
        /// </summary>
        /// <param name="isSchedulingFinished"></param>
        private void CalEarStartTime(ref bool isSchedulingFinished, int popNum)
        {
            int completionJobCount = 0;
            JOB curJob;



            //初期化
            EarStartTimeOfAllJob = int.MaxValue;

            //部分最適化時以外(ローリング用のファイルを作るときは残業をいったん許して作る）
            if (BASE.SELECT_RULE == BASE.ROLLING_SCHEDULING)
            {
                BASE_OT.PER_OTRATIO = 100;
            }


            //全ジョブ各々の最早開始時刻を計算
            curJob = hostComputer.FirstJob;
            do
            {
                //ジョブが完成している場合は次のジョブへ
                if (curJob.RemainProcessNum != 0)
                {
                    //最早開始可能時刻は前工程の終了時刻と次に機械が空く時刻の最大値
                    curJob.EarStartTime =
                        Math.Max(curJob.PreProcessFinishTimeOfJob, Machines[curJob.NextMachineNum].PreProcessFinishTimeOfMachine);

                    //非稼働時間に終了するジョブは最早開始時刻を次の日にする
                    if (BASE_OT.OVERTIME_MODE)
                    {
                        int Dt = BASE_OT.DT;
                        int Dt1 = BASE_OT.DT1;
                        int Dt2 = BASE_OT.DT2;
                        int Dt3 = BASE_OT.DT3;

                        //このジョブの仮の開始日を計算
                        int dayOfStart = curJob.EarStartTime / Dt;

                        // このジョブの仮の終了時刻を計算
                        int tentativeFinishTime = curJob.EarStartTime + curJob.NextProcessTime;

                        //納期までに存在する非稼働時間帯を計算
                        int nonWorkingTime = (curJob.DueDateDay - dayOfStart) * BASE_OT.DT3;

                        //ジョブ毎の残業可能時間を計算
                        int slack = curJob.DueDate - curJob.EarStartTime - curJob.RemainProcessTime - nonWorkingTime;
                        double criticalrate = (double)curJob.RemainProcessTime / ((double)curJob.DueDate - (double)curJob.EarStartTime - (double)nonWorkingTime);
                        //if (slack > 0)
                        //{
                        //    BASE_OT.PER_OTRATIO = (int)(100 * Math.Pow(criticalrate,BASE_OT.CR_K));
                        //}

                        //if (slack < 0)
                        //{
                        //    BASE_OT.PER_OTRATIO = 100;
                        //}


                        // 仮の終了時刻がその日の稼働時間を超えるかチェック
                        // Dt: 1日の総時間, Dt3: 1日の非稼働時間 => Dt - Dt3: 1日の稼働時間


                        //ここを残業遺伝子を使用した式に変更する

                        int operatingHoursPerDay;
                        if (BASE_OT.GA_OT_MODE)
                        {
                            //GAで残業時間を最適化する場合
                            operatingHoursPerDay = Dt1 + (int)(Dt2 * GAMachineOT[popNum, curJob.NextMachineNum, dayOfStart % (BASE_ROLLING.DELTA_F / BASE_ROLLING.DELTA_T)]);//遺伝子追加時変更
                        }
                        else
                        {
                            //グリッドサーチを残業時間で最適化する場合
                            operatingHoursPerDay = Dt1 + (int)(Dt2 * ((double)BASE_OT.PER_OTRATIO/100.0));
                        }

                        //ローリングの再現時には競合をぜんぶ許すため
                        if (BASE.SELECT_RULE == BASE.ROLLING_SCHEDULING)
                        {
                            operatingHoursPerDay = Dt1 + Dt2;
                        }

                        int endOfOperatingDay = dayOfStart * Dt + operatingHoursPerDay; // その日の稼働終了時刻

                        if (tentativeFinishTime > endOfOperatingDay)
                        {
                            // 稼働時間を超えるなら、最早開始時刻を翌日の開始時刻に設定
                            curJob.EarStartTime = (dayOfStart + 1) * Dt;
                        }
                    }


                    EarStartTimeOfAllJob = Math.Min(EarStartTimeOfAllJob, curJob.EarStartTime);
                }
                //完成しているならばその数をカウント
                else
                {
                    completionJobCount++;
                }
                curJob = curJob.right;
            } while (curJob != null);

            //全てのジョブが完成したらシミュレーションを終了する
            if (completionJobCount == BASE.JOB_MAX)
            {
                isSchedulingFinished = true;
            }
        }

        /// <summary>
        /// すべてのジョブの中での最早終了時刻を計算
        /// </summary>
        private void CalEarFinishTime()
        {
            JOB curJob;

            //初期化
            EarFinishTimeOfAllJob = int.MaxValue;
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                EarFinishTimeOfMachine[mNum] = double.MaxValue;
            }

            //全ジョブ最早終了時刻を計算し，そのジョブを処理する機械をコンフリクト機械とする（GT法）
            curJob = hostComputer.FirstJob;
            do
            {
                //ジョブが完成している場合は次のジョブへ
                if (curJob.RemainProcessNum != 0)
                {
                    //最早終了時刻 = 最早開始可能時刻 + 処理時間
                    curJob.EarFinishTime = curJob.EarStartTime + curJob.NextProcessTime;

                    //機械毎の最早終了時刻の更新　更新されるならば全ジョブの最早終了時刻も更新される可能性がある
                    if ((EarFinishTimeOfMachine[curJob.NextMachineNum] =
                        Math.Min(EarFinishTimeOfMachine[curJob.NextMachineNum], curJob.EarFinishTime)) == curJob.EarFinishTime)
                    {
                        //もし更新されるならば競合機械も変わる可能性がある
                        if (curJob.EarFinishTime < EarFinishTimeOfAllJob)
                        {
                            EarFinishTimeOfAllJob = curJob.EarFinishTime;//全ジョブも最早終了時刻を更新
                            ConfMachineNum = curJob.NextMachineNum;//競合機械を更新
                            EarFinishJobNum = curJob.JobNum;//最早終了ジョブを更新
                        }
                    }
                }
                curJob = curJob.right;
            } while (curJob != null);
        }

        /// <summary>
        /// 機械の忙し度合を求める
        /// </summary>
        private void CalMachineBusy()
        {
            JOB curJob;

            //初期化
            MachineBusyNums = new double[BASE.MACHINE_MAX + 1];//機械の混雑度(JOB)
            MachineBusyTimes = new double[BASE.MACHINE_MAX + 1];//機械の混雑度(TIME)

            //機械の混雑度合を配列に代入
            curJob = hostComputer.FirstJob;
            do
            {
                //各機械の競合に入るならば
                if (curJob.RemainProcessNum != 0 && curJob.EarStartTime < EarFinishTimeOfMachine[curJob.NextMachineNum])
                {
                    MachineBusyNums[curJob.NextMachineNum]++;
                    MachineBusyTimes[curJob.NextMachineNum] += curJob.NextProcessTime;
                }
                curJob = curJob.right;
            } while (curJob != null);
        }

        /// <summary>
        /// 部分最適化で選ばれたジョブを保存する
        /// </summary>
        /// <param name="selectJob"></param>
        /// <returns></returns>
        private void SetRollingJobNum(JOB selectJob)
        {
            if (BASE_ROLLING.SOL_MODE == BASE.OFF || SCHEDULING_GA.BEST_SIMULATION_MODE == BASE.OFF) return;

            BASE_ROLLING.SelectJobs[selectJob.NextMachineNum].Add(selectJob.JobNum);
        }

        /// <summary>
        /// 部分最適化で選ばれたジョブを保存する残業考慮用
        /// </summary>
        /// <param name="selectJob"></param>
        /// <returns></returns>
        private void SetOTRollingJobNum(JOB selectJob)
        {
            if (BASE_ROLLING.SOL_MODE == BASE.OFF || SCHEDULING_GA.BEST_SIMULATION_MODE == BASE.OFF) return;

            BASE_ROLLING.OTSelectJobs.Add((selectJob.JobNum, selectJob.NextMachineNum, selectJob.EarStartTime));
        }



        /// <summary>
        /// ソルバーファイルから処理開始時刻の読み込みを行う,未確認のためジョブ工程数が2桁以上の場合周らない可能性あり
        /// </summary>
        /// <param name="file_num"></param>
        public void ReadSolverAnswer(int file_num)
        {
            int jobNum, processNum, processNumber;
            string line_info;
            int job_num, process_num, machine_num;
            double time;
            string num;
            file = new FILE();
            string SOLConvertAnswerFileName = file.FILENAME_SOL_CONVERT_ANSWER;
            string fp_name;

            //投入時刻の初期化
            for (jobNum = 0; jobNum < BASE.JOB_MAX; jobNum++)
            {
                for (processNum = 0; processNum <= BASE.PROCESS_MAX; processNum++)
                {
                    for (processNumber = 0; processNumber <= BASE.PROCESS_MAX; processNumber++)
                    {
                        arrival_time[jobNum, processNum, processNumber] = 0;
                    }
                }
            }

            //answerファイルから投入時刻変数Cを読み込む
            fp_name = SOLConvertAnswerFileName;
            num = file_num.ToString();
            fp_name += num + ".sol";

            fileReader = new StreamReader(fp_name, Encoding.GetEncoding("shift_jis"), true);
            //C(s,t,u,v)wのみ読み込む
            while (fileReader.Peek() != -1)
            {
                line_info = fileReader.ReadLine();//メモから1行
                if (line_info.Substring(0, 1) == "c")
                {
                    //ジョブ番号の読み込み
                    jobNum = 0;
                    while (line_info.Substring(2 + jobNum, 1) != ",")
                    {
                        jobNum++;
                    }
                    job_num = int.Parse(line_info.Substring(2, jobNum));

                    //工程番号の読み込み
                    processNum = 0;
                    while (line_info.Substring(3 + jobNum + processNum, 1) != ",")
                    {
                        processNum++;
                    }
                    process_num = int.Parse(line_info.Substring(3 + jobNum, processNum));

                    //処理機械の読み込み
                    processNumber = 0;
                    while (line_info.Substring(3 + jobNum + processNum + processNumber + 1, 1) != ",")
                    {
                        processNumber++;
                    }
                    machine_num = int.Parse(line_info.Substring(3 + jobNum + processNum + 1, processNumber));

                    //投入時刻の読み込み
                    time = double.Parse(line_info.Substring(line_info.IndexOf(")") + 1));

                    arrival_time[job_num, process_num, machine_num] = time;
                }
            }
            fileReader.Close();
        }

        /// <summary>
        /// 競合ジョブ内のデータを格納
        /// </summary>
        /// <param name="curJob"></param>
        /// <param name="curPriority"></param>
        public void SetConfJobData(JOB curJob, double curPriority, int machineNum, int popNum)
        {
            CONFJOB_DATA confJobData = new CONFJOB_DATA();
            confJobData.InputUnits = new double[BASE_NN.INPUT_UNIT];
            int data = 0;

            //各ジョブの情報
            for (int uNum = 0; uNum < BASE_NN.JOB_INPUT / 2; uNum++)
            {
                switch (BASE_NN.JOB_INFO[uNum])
                {
                    case BASE_NN.NEXT_PROCESS_TIME:
                        confJobData.InputUnits[data] = curJob.NextProcessTime * BASE.RECIPROCAL_PROCESS_TIME_MAX;
                        data += 2;
                        break;

                    case BASE_NN.REMAIN_PROCESS_NUM:
                        confJobData.InputUnits[data] = curJob.RemainProcessNum * BASE.RECIPROCAL_PROCESS_MAX;
                        data += 2;
                        break;

                    case BASE_NN.REMAIN_PROCESS_TIME:
                        confJobData.InputUnits[data] = curJob.RemainProcessTime * BASE.RECIPROCAL_PROCESS_MAX * BASE.RECIPROCAL_PROCESS_TIME_MAX;
                        data += 2;
                        break;

                    case BASE_NN.SLACK:
                        double slack = curJob.DueDate - curJob.EarStartTime - curJob.RemainProcessTime;
                        confJobData.InputUnits[data] = slack * BASE.RECIPROCAL_DUE_MAX * BASE.RECIPROCAL_PROCESS_MAX * BASE.RECIPROCAL_PROCESS_TIME_MAX;
                        data += 2;
                        break;

                    case BASE_NN.MARGIN:
                        double margin = curJob.DueDate - curJob.EarStartTime;
                        confJobData.InputUnits[data] = margin * BASE.RECIPROCAL_DUE_MAX * BASE.RECIPROCAL_PROCESS_MAX * BASE.RECIPROCAL_PROCESS_TIME_MAX;
                        data += 2;
                        break;

                    case BASE_NN.DUE_PENALTY_GT:
                        confJobData.InputUnits[data] = curJob.DuePenalty * BASE.RECIPROCAL_DUE_PENALTY_MAX;
                        data += 2;
                        break;

                    case BASE_NN.EARLIEST_START:
                        confJobData.InputUnits[data] = ((double)curJob.EarStartTime - EarStartTimeOfConfJob) * BASE.RECIPROCAL_PROCESS_TIME_MAX;
                        data += 2;
                        break;

                    case BASE_NN.EARLIEST_FINISH:
                        confJobData.InputUnits[data] = ((double)EarFinishTimeOfAllJob - curJob.EarStartTime) * BASE.RECIPROCAL_PROCESS_TIME_MAX;
                        data += 2;
                        break;
                }
            }

            //スケジュール全体の情報を格納
            for (int uNum = 0; uNum < BASE_NN.SCHDULING_INPUT; uNum++)
            {
                switch (BASE_NN.SCHDULING_INFO[uNum])
                {
                    case BASE_NN.ALL_PROCESS_TIME:
                        confJobData.InputUnits[data] = AllProcessTime * BASE.RECIPROCAL_JOB_MAX * BASE.RECIPROCAL_PROCESS_MAX * BASE.RECIPROCAL_PROCESS_TIME_MAX;
                        data++;
                        break;

                    case BASE_NN.ALL_PROCESS_NUM:
                        confJobData.InputUnits[data] = AllProcessNum * BASE.RECIPROCAL_JOB_MAX * BASE.RECIPROCAL_PROCESS_MAX;
                        data++;
                        break;

                    case BASE_NN.All_REMAIN_PROCESS_TIME:
                        confJobData.InputUnits[data] = AllRemainProcessTime / AllProcessTime;
                        data++;
                        break;

                    case BASE_NN.All_REMAIN_PROCESS_NUM:
                        confJobData.InputUnits[data] = AllRemainProcessNum / AllProcessNum;
                        data++;
                        break;
                }
            }

            //機械の情報を格納
            for (int uNum = 0; uNum < BASE_NN.MACHINE_INPUT; uNum++)
            {
                switch (BASE_NN.MACHINE_INFO[uNum])
                {
                    case BASE_NN.FUTURE_MACHINE_BUSY_TIME:
                        if (curJob.RemainProcessNum == 1)
                        {
                            confJobData.InputUnits[data] = 0;
                        }
                        else
                        {
                            int nextMachine = curJob.GetProcess(curJob.NextProcessNum + 1).ProcessMachineNum;
                            confJobData.InputUnits[data] = MachineBusyTimes[nextMachine] / AllProcessTime;
                        }
                        data++;
                        break;

                    case BASE_NN.FUTURE_MACHINE_BUSY_NUM:
                        if (curJob.RemainProcessNum == 1)
                        {
                            confJobData.InputUnits[data] = 0;
                        }
                        else
                        {
                            int nextMachine = curJob.GetProcess(curJob.NextProcessNum + 1).ProcessMachineNum;
                            confJobData.InputUnits[data] = MachineBusyNums[nextMachine] / AllProcessNum;
                        }
                        data++;
                        break;

                    case BASE_NN.NOW_MACHINE_BUSY_TIME:
                        confJobData.InputUnits[data] = MachineBusyTimes[curJob.NextMachineNum] / AllProcessTime;
                        data++;
                        break;

                    case BASE_NN.NOW_MACHINE_BUSY_NUM:
                        confJobData.InputUnits[data] = MachineBusyNums[curJob.NextMachineNum] / AllProcessNum;
                        data++;
                        break;

                    case BASE_NN.MACHINE_PROCESS_TIME:
                        confJobData.InputUnits[data] = MachineProcessTimes[machineNum] / AllProcessTime;
                        data++;
                        break;

                    case BASE_NN.MACHINE_PROCESS_NUM:
                        confJobData.InputUnits[data] = MachineProcessNums[machineNum] / AllProcessNum;
                        data++;
                        break;

                    case BASE_NN.MACHINE_REMAIN_PROCESS_TIME:
                        confJobData.InputUnits[data] = MachineRemainProcessTimes[machineNum] / AllProcessTime;
                        data++;
                        break;

                    case BASE_NN.MACHINE_REMAIN_PROCESS_NUM:
                        confJobData.InputUnits[data] = MachineRemainProcessNums[machineNum] / AllProcessNum;
                        data++;
                        break;
                }
            }

            //gaのときはTRUE//GAでの優先度]
            confJobData.GAPrioritiy = GetGAPriority(popNum, curJob.JobNum, curJob.NextProcessNum);

            //そのジョブの優先度
            confJobData.Priority = curPriority;

            //そのジョブのジョブ番号
            confJobData.JobNum = curJob.JobNum;

            //ジョブ情報
            confJobData.ConfJob = curJob;

            ConfJobDatum.Add(confJobData);
        }

        /// <summary>
        /// GAの優先度を取得
        /// </summary>
        /// <param name="jNum"></param>
        /// <param name="pNum"></param>
        /// <returns></returns>
        public double GetGAPriority(int popNum, int jNum, int pNum)
        {
            double gaPriority;
            if (gcf.CurMode == GANTT_BASE.GA_MODE)
            {
                gaPriority = GAPriorities[popNum, jNum, pNum];
            }
            else
            {
                gaPriority = 1;
            }
            return gaPriority;
        }

        /// <summary>
        /// GAの機械残業許可時間を取得
        /// </summary>
        /// <param name="jNum"></param>
        /// <param name="pNum"></param>
        /// <returns></returns>
        public double GetMachinePerOT(int popNum, int Machinenum, int day)
        {
            double gaPerOTRatio;
            if (gcf.CurMode == GANTT_BASE.GA_MODE)
            {
                gaPerOTRatio = GAPriorities[popNum, Machinenum, day];
            }
            else
            {
                gaPerOTRatio = 1;
            }
            return gaPerOTRatio;
        }




        ///
        ///局所探索
        ///
        public void LocalSearch()
        {

        }
    }
}
