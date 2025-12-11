using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security;

namespace fms
{
    public class SCHEDULING_GA : LAN
    {
        //ファイル出力のモード（基本使わない）
        private static int PARETO_CHANGE_WRITE_MODE = BASE.OFF;//個体の解をファイルに出力（パレート解のとき）
        private static int SINGLE_CHANGE_WRITE_MODE = BASE.OFF;//個体の解をファイルに出力（単目的解のとき）

        //GA条件
        public const int TRIAL = 1;//初期集団の変更回数
        private static int NG = 80;//自然淘汰される個体の割合％（１－エリート保存）
        public static int POPULATION = 50;//個体数
        public static int GENERATION_MAX = 50;//世代数
        private const double MUTATION_RATE = 0.5;//突然変異率％
        private const int INITIAL_PRIORITY_MAX = 1000;//乱数で発生させる優先度の最大値
        private static double RECIPROCAL_INITIAL_PRIORITY_MAX = 1.0 / INITIAL_PRIORITY_MAX;//逆数

        //分割探索用
        private static int DIVISION_NUM = 1;
        private static int DIVISION_SARCH_MODE = BASE.OFF;
        private int DivisionID;
        private int[] MakeSpans;
        private int TotalGeneNum;
        private double[,,] BestPriority;
        private int[] DivisionGeneNum;
        private int[,] DivisionGroupNum;
        private int DivisionGenerationNum;
        private int RemainGeneration;
        private double AveStd;
        private static int CalTimingNum = 10;
        private static int Count;
        public static int[,,] StartTime;

        //交叉用
        private int RankingNum;
        private const int CO = 7;//交叉される個体の割合
        public const int FUNC_MAX = 7;//ランキングの際、考慮する評価関数の数，最後３つはデータ出力用
        private const int CROSSOVER_MODE = BASE.RANKING_CROSSOVER;//どの交叉方法を用いるか
        public static int RANKING_SORT_MODE = BASE.DICTIONARY_SORT;//順序付けの方法
        private const double RANK_RATE = 0.7;//ランキングのときに用いる  
        private double[,,] SaveGAPriorities;
        private double[,,] SaveGAMachineOT;

        //適合度用
        private double FitnessAve;
        private double[] Fitnesses;//第一適合度保存用
        private bool[] DidSim;
        private bool[] DidRanking;//適合度データのソートの際に使うチェック変数
        private int[] IndividualNumOfRanks;//個体番号を適合度の順番を引数として配列に保存する
        private double[,] EvaFunctions;//適合度保存用

        //乱数用
        private Random rand;

        //最後のシミュレーションであることと特徴を書くかどうかを決定
        public static int BEST_SIMULATION_MODE = BASE.OFF;

        // ガントチャート用
        public static int NowGenerationNum;

        //初期集団変更用
        private int BestTrial;
        private double[,] BestFitnessOfTrial;
        private double[,,] TrialGAPriorities;

        //計算時間用
        Stopwatch stopWatchGA = new Stopwatch();
        Stopwatch stopWatchGAOfFile = new Stopwatch();

        //pareto用
        private List<int> ParetoSolutionPopNum = new List<int>();

        //スケジュールのジョブ順序保存用
        public static int SaveJobOrderMode = BASE.OFF;
        public static List<List<int>> JobOrder;

        //残業最適化開始フラグ
        private bool OT_CROSOVER;

        /// <summary>
        /// GAの配列の初期化と乱数や参照の共通化
        /// </summary>
        /// <param name="form"></param>
        public SCHEDULING_GA(GANTT_FORM form) : base(form)
        {
            /********GAのフィールド配列変数を初期化する************/
            InitializeGA();
            /******************************************************/

            /********オブジェクト生成とオブジェクトの共通化************/
            rand = new Random(10);
            simulator = new SIM(gcf);
            hostComputer = simulator.hostComputer;
            /**********************************************************/
        }

        /// <summary>
        /// GAのフィールド配列変数を初期化する
        /// </summary>
        private void InitializeGA()
        {
            Fitnesses = new double[POPULATION];
            EvaFunctions = new double[POPULATION, FUNC_MAX];
            IndividualNumOfRanks = new int[POPULATION];
            TrialGAPriorities = new double[TRIAL, BASE.JOB_MAX, BASE.PROCESS_MAX + 1];
            BestFitnessOfTrial = new double[TRIAL, FUNC_MAX];
            DivisionGroupNum = new int[BASE.JOB_MAX, BASE.PROCESS_MAX + 1];
            MakeSpans = new int[POPULATION];
            StartTime = new int[POPULATION, BASE.JOB_MAX, BASE.PROCESS_MAX + 1];
            BestPriority = new double[POPULATION, BASE.JOB_MAX, BASE.PROCESS_MAX + 1];
            OT_CROSOVER = false;
        }

        /// <summary>
        /// GAによる最適化
        /// </summary>
        public void StartGA()
        {
            /********全ファイル計算時間の測定を開始する************/
            UTIL.RestartCalTime(stopWatchGA);
            /******************************************************/

            /********問題ごとでかわらないものはここで設定************/
            //ローリングスケジュールの場合LP_GANMAを選択しない
            simulator.SetForAllFile();
            /********************************************************/

            /********ファイルを変えてGAにGT法を用いてシミュレーションを行う************/
            for (int fNum = 0; fNum < BASE.FILE_MAX; fNum++)
            {
                /********１問あたりの計算時間の測定を開始する************/
                UTIL.RestartCalTime(stopWatchGAOfFile);
                /********************************************************/

                //ジョブ情報を読み込み，連結リストを作成
                hostComputer.ReadJobInfo(fNum);

                /********初期集団をTRIAL回変えて最も良い解を選ぶ************/
                for (int nowTrial = 0; nowTrial < TRIAL; nowTrial++)
                {
                    //初期集団の作成（個体番号０は優先度一定，ほかの優先度は０～１．０の乱数決定
                    CreateFirstPopulation();

                    /********問題ごとで変わるものはここで設定************/
                    simulator.SetForOneFile(fNum);
                    /****************************************************/

                    /********世代交代させる************/
                    for (int genelationNum = 0; genelationNum < GENERATION_MAX; genelationNum++)
                    {
                        //個体数の数だけシミュレーションして，第一適合度と評価関数の評価を保存
                        IndividualSimulate(fNum);

                        //ランキング付け
                        Sort(fNum, genelationNum);

                        //残業最適化を行うか判断し、もし行うなら初期集団作成
                        CreataPerOT();


                        //適合度を表示
                        DisplayFitness(fNum, genelationNum, nowTrial);


                        //分割最適化用
                        if (BASE_ROLLING.SOL_MODE != BASE.ON)
                        {
                            DecideDivisionGroup(genelationNum);
                        }

                        //交叉を行う
                        CrossOver();

                        //突然変異
                        Mutation();

                        //世代交代による適合度の進化情報を記録
                        RecordAllGenelationResult(fNum, genelationNum, nowTrial);
                    }
                    //Trial変更用に優先度を保存
                    SaveTrialData(nowTrial);
                    /******************************/
                }
                /**************************************************/
                //TRIAL回の初期集団による結果から適合度の最小値を選ぶ
                SelectBestTrial();

                //最良スケジューリング結果RESULTファイルへのの保存，さらには教師データも作成する
                RecordReultByGA(fNum, BestTrial);

                /********計算時間の測定を終了する************/
                //計算時間の測定を終了する（逐次最適化中ならば表示する必要ない）
                if (BASE_ROLLING.SOL_MODE != BASE.ON)
                {
                    UTIL.StopCalTime(stopWatchGAOfFile);
                }
                /********************************************/
            }
            /********************************************************************/

            /********計算時間の測定を終了する************/
            //計算時間の測定を終了する（逐次最適化中ならば表示する必要ない）
            if (BASE_ROLLING.SOL_MODE != BASE.ON)
            {
                UTIL.StopCalTime(stopWatchGA, file.FILENAME_CALTIME);
            }
            /********************************************/

            /********ファイルの統計を出力する************/
            hostComputer.StatisticsGA();
            hostComputer.StatisticsResult();
            /********************************************/
        }

        /// <summary>
        /// 初期集団の発生
        /// </summary>
        private void CreateFirstPopulation()
        {
            //分割最適化用
            DivisionID = 0;
            TotalGeneNum = 0;
            DivisionGenerationNum = 0;
            Count = 0;
            DivisionGeneNum = new int[DIVISION_NUM + 1];
            DIVISION_SARCH_MODE = BASE.OFF;

            JOB curJob;
            //優先度データの作成  一つの部品群に対し集団の中の個体数だけつくる
            for (int popNum = 0; popNum < POPULATION; popNum++)
            {
                curJob = hostComputer.FirstJob;
                do
                {
                    for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                    {
                        if (popNum == 0)
                        {
                            simulator.GAPriorities[popNum, curJob.JobNum, pNum] = 0.5;

                            //分割最適化用
                            TotalGeneNum++;
                        }
                        else
                        {
                            do
                            {
                                simulator.GAPriorities[popNum, curJob.JobNum, pNum]
                                    = rand.Next(0, INITIAL_PRIORITY_MAX + 1) * RECIPROCAL_INITIAL_PRIORITY_MAX;
                            } while (simulator.GAPriorities[popNum, curJob.JobNum, pNum] == 0);
                        }
                    }
                    curJob = curJob.right;
                } while (curJob != null);
            }

            //残業遺伝子の作成、一つの個体に対して幅を持たせた日程と機械台数分つくる

            int dim0 = simulator.GAMachineOT.GetLength(0);
            int dim1 = simulator.GAMachineOT.GetLength(1);
            int dim2 = simulator.GAMachineOT.GetLength(2);

            // 3重ループで全要素に遺伝子の最大値を代入
            for (int i = 0; i < dim0; i++)
            {
                for (int j = 1; j < dim1; j++)
                {
                    for (int k = 0; k < dim2; k++)
                    {
                        simulator.GAMachineOT[i, j, k] = 1.0;
                    }
                }
            }

            //シミュレーションはまだしていないので初期化する
            DidSim = new bool[POPULATION];
        }

        /// <summary>
        /// 個体のシミュレーション
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="popNum"></param>
        /// <param name="genelationNum"></param>
        private void IndividualSimulate(int fNum)
        {
            //個体を変えてシミュレーションを行う
            for (int popNum = 0; popNum < POPULATION; popNum++)
            {
                //変更（進化or退化）した個体だけシミュレーションする
                if (!DidSim[popNum])
                {
                    //GT法でシミュレーション
                    simulator.StartGT(fNum, popNum);

                    //GT法で計算した評価関数の値をとってくる
                    for (int funcNum = 0; funcNum < FUNC_MAX; funcNum++)
                    {
                        EvaFunctions[popNum, funcNum] = hostComputer.EvaFunctions[funcNum];
                        
                        MakeSpans[popNum] = (int)hostComputer.Result.MakeSpans[fNum];
                    }

                    //個体番号の適合度（第一評価関数）
                    Fitnesses[popNum] = EvaFunctions[popNum, 0];

                    //シミュレーション完了した
                    DidSim[popNum] = true;
                }
            }
        }

        /// <summary>
        /// 適合度を表示
        /// </summary>
        private void DisplayFitness(int fNum, int genelationNum, int nowTrial)
        {
            //逐次最適化中ならば競合ファイル数を表示する
            if (BASE_ROLLING.SOL_MODE == BASE.ON)
            {
                //Console.WriteLine("\nファイル番号：" + BASE_ROLLING.REAL_FILE_NUM);
                //Console.WriteLine("現在の競合ファイル数：" + BASE_ROLLING.ROLLING_FILE_NUM);
                return;
            }

            //適合度の平均値の計算
            FitnessAve = Fitnesses.Average();

            //GAの結果を画面に出力する
            Console.WriteLine();
            Console.WriteLine("ファイル番号：" + fNum + "問目，試行回数：" + nowTrial + "回目，世代数：" + genelationNum + "世代"
                + "\n最適個体：" + IndividualNumOfRanks[0]
                + "\n第一適合度：" + Math.Round(Fitnesses[IndividualNumOfRanks[0]], 2)
                + "\n第二適合度：" + Math.Round(EvaFunctions[IndividualNumOfRanks[0], 1], 2)
                + "\n平均適合度" + Math.Round(FitnessAve, 2));
        }

        /// <summary>
        /// 個体のシミュレーション
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="popNum"></param>
        /// <param name="genelationNum"></param>
        private void CrossOver()
        {
            int father = 0;
            int mother = 0;

            //現世代の遺伝子を保管し交叉で使用可能にする
            SaveGAPriorities = (double[,,])simulator.GAPriorities.Clone();
            SaveGAMachineOT = (double[,,])simulator.GAMachineOT.Clone();
            //再生・交叉
            switch (CROSSOVER_MODE)
            {
                case BASE.RANDOM_CROSSOVER://ランダム交叉，自然淘汰されない個体の数分だけ回す
                    for (int populationNum = POPULATION - 1; populationNum > POPULATION - (int)Math.Floor((double)POPULATION * NG / 100.0) - 1; populationNum--)
                    {
                        do
                        {
                            father = rand.Next(0, POPULATION);
                            mother = rand.Next(0, POPULATION);
                        } while (father == mother);

                        CrossOver(father, mother, IndividualNumOfRanks[populationNum], IndividualNumOfRanks[populationNum - 1]);
                        DidSim[IndividualNumOfRanks[populationNum]] = false;
                    }
                    break;

                case BASE.RANKING_CROSSOVER://ランキング交叉
                    RankingNum = (int)(POPULATION * RANK_RATE);

                    //自然淘汰されない個体の数分だけ回す          
                    for (int popNum = POPULATION - 1; popNum > POPULATION - (int)Math.Floor((double)POPULATION * NG / 100.0) - 1; popNum--)
                    {
                        switch (RANKING_SORT_MODE)
                        {
                            case BASE.DICTIONARY_SORT:
                                do
                                {
                                    father = rand.Next(0, RankingNum);
                                    mother = rand.Next(0, RankingNum);
                                } while (father == mother);
                                break;

                            case BASE.NSGA2_SORT:
                                if (!ParetoSolutionPopNum.Contains(IndividualNumOfRanks[popNum]))
                                {
                                    do
                                    {
                                        father = rand.Next(0, RankingNum);
                                        mother = rand.Next(0, RankingNum);
                                    } while (father == mother);
                                }
                                break;
                        }

                        CrossOver(IndividualNumOfRanks[father], IndividualNumOfRanks[mother], IndividualNumOfRanks[popNum], IndividualNumOfRanks[popNum - 1]);
                        DidSim[IndividualNumOfRanks[popNum]] = false;
                    }
                    break;
            }
        }

        /// <summary>
        /// 交叉させる
        /// </summary>
        /// <param name="father"></param>
        /// <param name="mother"></param>
        /// <param name="child1"></param>
        /// <param name="child2"></param>
        private void CrossOver(int father, int mother, int child1, int child2)
        {
            //部品の優先度を交換
            JOB curJob = hostComputer.FirstJob;
            do
            {
                for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    //確率CO以下なら
                    if (rand.Next(0, 10) < CO)
                    {
                        //各工程の父親個体の優先度を子供個体に
                        simulator.GAPriorities[child1, curJob.JobNum, pNum] = SaveGAPriorities[father, curJob.JobNum, pNum];
                    }
                    else
                    {
                        //各工程の母親個体の優先度を子供個体に
                        simulator.GAPriorities[child1, curJob.JobNum, pNum] = SaveGAPriorities[mother, curJob.JobNum, pNum];
                    }
                }
                curJob = curJob.right;
            } while (curJob != null);

            //残業最適化を行うなら
            if(OT_CROSOVER)
            {
                int machineMax = simulator.GAMachineOT.GetLength(1);
                int dayMax = simulator.GAMachineOT.GetLength(2);
                for (int machineNum = 1; machineNum < machineMax; machineNum++)
                {
                    for (int day = 0; day < dayMax; day++)
                    {

                        //確率CO以下なら
                        if (rand.Next(0, 10) < CO)
                        {                         
                            simulator.GAMachineOT[child1, machineNum, day] = SaveGAMachineOT[father, machineNum, day];
                        }
                        else
                        {                          
                            simulator.GAMachineOT[child1, machineNum, day] = SaveGAMachineOT[mother, machineNum, day];
                        }
                    }
                }

            }

        }

        /// <summary>
        /// 突然変異
        /// </summary>
        private void Mutation()
        {
            JOB curJob;

            for (int popNum = 0; popNum < POPULATION; popNum++)
            {
                if (popNum != IndividualNumOfRanks[0])
                {
                    curJob = hostComputer.FirstJob;
                    do
                    {
                        for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                        {
                            //突然変異させることになった場合，0-1の乱数で発生させる
                            if (rand.Next(0, 1000) < (MUTATION_RATE * 10))
                            {
                                if (DIVISION_SARCH_MODE == BASE.ON)
                                {
                                    if (DivisionGroupNum[curJob.JobNum, pNum] == DivisionID)
                                    {
                                        simulator.GAPriorities[popNum, curJob.JobNum, pNum] = (double)rand.Next(0, INITIAL_PRIORITY_MAX + 1) / INITIAL_PRIORITY_MAX;
                                        DidSim[popNum] = false;
                                    }
                                    else
                                    {
                                        rand.Next(0, INITIAL_PRIORITY_MAX + 1);
                                    }
                                }
                                else
                                {
                                    simulator.GAPriorities[popNum, curJob.JobNum, pNum] = (double)rand.Next(0, INITIAL_PRIORITY_MAX + 1) / INITIAL_PRIORITY_MAX;
                                    DidSim[popNum] = false;
                                }
                            }
                        }
                        curJob = curJob.right;
                    } while (curJob != null);

                    if (OT_CROSOVER)
                    {
                        int machineMax = simulator.GAMachineOT.GetLength(1);
                        int dayMax = simulator.GAMachineOT.GetLength(2);
                        for (int machineNum = 1; machineNum < machineMax; machineNum++)
                        {
                            for (int day = 0; day < dayMax; day++)
                            {
                                //確率CO以下なら
                                if (rand.Next(0, 1000) < (MUTATION_RATE * 10))
                                {
                                    simulator.GAMachineOT[popNum, machineNum, day] = (double)rand.Next(0, INITIAL_PRIORITY_MAX + 1) / INITIAL_PRIORITY_MAX;
                                }
                            }
                        }

                    }

                }
            }
        }

        /// <summary>
        /// TRIAL回の初期集団による結果から適合度の最小値を選ぶ
        /// </summary>
        private void SelectBestTrial()
        {
            BestTrial = 0;//いったん最初のトライアル回数のやつにする
            for (int trialNum = 1; trialNum < TRIAL; trialNum++)
            {
                if (BestFitnessOfTrial[BestTrial, 0] > BestFitnessOfTrial[trialNum, 0])
                {
                    BestTrial = trialNum;
                }
                else if (BestFitnessOfTrial[BestTrial, 0] == BestFitnessOfTrial[trialNum, 0])
                {
                    if (BestFitnessOfTrial[BestTrial, 1] > BestFitnessOfTrial[trialNum, 1])
                    {
                        BestTrial = trialNum;
                    }
                }
            }
        }

        /// <summary>
        /// trialへんこうようにほぞんしておく
        /// </summary>
        /// <param name="nowTrial"></param>
        private void SaveTrialData(int nowTrial)
        {
            JOB curJob = hostComputer.FirstJob;
            do
            {
                for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    TrialGAPriorities[nowTrial, curJob.JobNum, pNum] = simulator.GAPriorities[IndividualNumOfRanks[0], curJob.JobNum, pNum];
                }
                curJob = curJob.right;
            } while (curJob != null);

            for (int funcNum = 0; funcNum < FUNC_MAX; funcNum++)
            {
                BestFitnessOfTrial[nowTrial, funcNum] = EvaFunctions[IndividualNumOfRanks[0], funcNum];
            }
        }

        /// <summary>
        /// GAによる結果の保存
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="bestTrialNum"></param>
        private void RecordReultByGA(int fNum, int bestTrialNum)
        {
            //trialを個体番号として保存
            JOB curJob = hostComputer.FirstJob;
            do
            {
                for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    simulator.GAPriorities[0, curJob.JobNum, pNum] = TrialGAPriorities[bestTrialNum, curJob.JobNum, pNum];
                }
                curJob = curJob.right;
            } while (curJob != null);

            //GanttchartにGAの情報を渡す
            gcf.SetGAInfo(fNum, bestTrialNum, GENERATION_MAX - 1,
                IndividualNumOfRanks[0], BestFitnessOfTrial[bestTrialNum, 0], FitnessAve);

            //問題を解く直前の処理はここで行う
            simulator.SetBeforeSol();

            SaveJobOrderMode = BASE.ON;
            if (SaveJobOrderMode == BASE.ON)
            {
                JobOrder = new List<List<int>>();
                for (int mNum = 0; mNum <= BASE.MACHINE_MAX; mNum++)
                {
                    List<int> list = new List<int>();
                    JobOrder.Add(list);
                }
                //教師事例の作成，ガントチャート，結果ファイルに出力
                simulator.StartGT(fNum, 0);//0は一番良い個体といういみ
                SaveScheduling(fNum);
                SaveJobOrderMode = BASE.OFF;
            }
            else
            {
                //教師事例の作成，ガントチャート，結果ファイルに出力
                simulator.StartGT(fNum, 0);//0は一番良い個体といういみ
            }

            //ガントチャート用にジョブの情報を記録しておく
            gcf.SaveGanttChartOfFile(fNum, simulator.CanDrawGantt);

            //問題を解き終わった直後の処理
            simulator.SetAfterSol();
        }

        /// <summary>
        /// 統計用にファイルに出力しておく
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="genelationNum"></param>
        /// <param name="nowTrial"></param>
        private void RecordAllGenelationResult(int fNum, int genelationNum, int nowTrial)
        {
            //ローリングスケジューリング中ならば記録するのは時間の無駄
            if (BASE_ROLLING.SOL_MODE == BASE.ON) return;

            //ファイルに結果を出力する
            string fileName = file.FILENAME_GA_RESULT_TRIAL + nowTrial + "\\File" + fNum + ".dat";

            fileWriter = new StreamWriter(fileName, true, Encoding.GetEncoding("SHIFT_JIS"));
            fileWriter.Write(fNum + "\t");
            fileWriter.Write(genelationNum + "\t");
            fileWriter.Write(Fitnesses[IndividualNumOfRanks[0]] + "\t");
            fileWriter.Write(FitnessAve + "\t");
            fileWriter.Write(EvaFunctions[IndividualNumOfRanks[0], 4] + "\t");
            fileWriter.Write(EvaFunctions[IndividualNumOfRanks[0], 5] + "\t");
            fileWriter.Write(EvaFunctions[IndividualNumOfRanks[0], 6] + "\t");
            fileWriter.WriteLine(AveStd);
            fileWriter.Close();
        }

        /// <summary>
        /// ランキング付けを行う
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="genelationNum"></param>
        private void Sort(int fNum, int genelationNum)
        {
            //ランキングしたかどうかの配列を初期化
            DidRanking = new bool[POPULATION];

            //ランキング付け
            switch (RANKING_SORT_MODE)
            {
                //辞書式によるランキング付け
                case BASE.DICTIONARY_SORT:
                    SortByEvaFunc(fNum, genelationNum);
                    break;

                //NSGA２によるランキング付け
                case BASE.NSGA2_SORT:
                    SortByPareto(fNum, genelationNum);
                    break;
            }
        }

        /// <summary>
        /// Paretoによる並び替え
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="generationNum"></param>
        private void SortByPareto(int fNum, int generationNum)
        {
            /********各個体の支配関係と最大値を保存************/
            int solutionEqualCount;
            int[] dominationCounts = new int[POPULATION];
            double[] evaFuncMax = new double[BASE.PARETO_FUNCMAX];
            bool[,] isDominated = new bool[POPULATION, POPULATION];

            //各個体の支配個体数を調べる，また最大値を保存
            for (int targetPop = 0; targetPop < POPULATION; targetPop++)
            {
                for (int comparePop = 0; comparePop < POPULATION; comparePop++)
                {
                    //同じ個体は飛ばす
                    if (targetPop != comparePop)
                    {
                        //同一解判定初期化
                        solutionEqualCount = 0;

                        //各評価関数で対象解が比較解を支配しているか判定
                        for (int funcNum = 0; funcNum < BASE.PARETO_FUNCMAX; funcNum++)
                        {
                            //対象解が比較解に対して，一つの評価関数だけでも性能が勝っている場合，その解を支配しているとはいえない．
                            if (EvaFunctions[targetPop, funcNum] < EvaFunctions[comparePop, funcNum]) break;

                            //引き分けの場合，各評価関数について一致した数をカウント
                            if (EvaFunctions[targetPop, funcNum] == EvaFunctions[comparePop, funcNum]) solutionEqualCount++;

                            //全ての評価関数で比較解より劣っている かつ 同一解ではない場合，その解を支配しているといえる
                            if (solutionEqualCount != BASE.PARETO_FUNCMAX)
                            {
                                dominationCounts[targetPop]++;
                                isDominated[comparePop, targetPop] = true;
                            }
                        }
                    }
                }

                //正規化のため，それぞれの評価関数における最大値を保存
                for (int funcNum = 0; funcNum < BASE.PARETO_FUNCMAX; funcNum++)
                {
                    evaFuncMax[funcNum] = Math.Max(evaFuncMax[funcNum], EvaFunctions[targetPop, funcNum]);
                }
            }
            /**************************************************/

            /********ランク付けを行う（パレート解から順番に）************/
            int rankCheckCount = 0;
            int maxRank = 0;
            int[] soutionsOfRank = new int[POPULATION];
            int[] countOfRank = new int[POPULATION];
            bool[] isNewSolution = new bool[POPULATION];
            List<double> paretoSolution = new List<double>();

            ParetoSolutionPopNum.Clear();
            paretoSolution.Add(0);

            for (int rank = 0; rank < POPULATION; rank++)
            {
                for (int targetPop = 0; targetPop < POPULATION; targetPop++)
                {
                    //まだランク付けしていない かつ 支配解がない個体からランク付け
                    if (!DidRanking[targetPop] && dominationCounts[targetPop] == 0)
                    {
                        //新規解かどうかのチェック初期化
                        isNewSolution[targetPop] = true;

                        //個体のランクと，同ランクの個体の数をカウント
                        EvaFunctions[targetPop, BASE.PARETO_FUNCMAX] = rank;
                        countOfRank[rank]++;

                        //チェック終了解を増やす
                        DidRanking[targetPop] = true;
                        rankCheckCount++;

                        //新規解の数をカウントする
                        for (int comparePop = 0; comparePop < targetPop; comparePop++)
                        {
                            if (targetPop != comparePop)
                            {
                                for (int funcNum = 0; funcNum < BASE.PARETO_FUNCMAX; funcNum++)
                                {
                                    //一つでも違うならば同一解ではない
                                    if (EvaFunctions[targetPop, funcNum] != EvaFunctions[comparePop, funcNum]) break;

                                    //同一解ならば，新規解ではない
                                    if (funcNum == BASE.PARETO_FUNCMAX - 1) isNewSolution[targetPop] = false;
                                }
                            }

                            if (!isNewSolution[targetPop]) break;
                        }

                        //新規解ならば
                        if (isNewSolution[targetPop])
                        {
                            //ランクごとの解の個数をカウント
                            soutionsOfRank[rank]++;

                            //パレート解ならば記録しておく
                            if (rank == 0)
                            {
                                paretoSolution.Add(EvaFunctions[targetPop, 0]);
                                ParetoSolutionPopNum.Add(targetPop);
                            }
                        }
                    }
                }

                //ランク付けした個体をいったんなくして考える
                for (int rankedPop = 0; rankedPop < POPULATION; rankedPop++)
                {
                    //ランク付け終わった解
                    if (DidRanking[rankedPop])
                    {
                        for (int targetPop = 0; targetPop < POPULATION; targetPop++)
                        {
                            //同じ解でない かつ 個体がランク付けした個体を支配しているならば，ランク付けした個体をいったんなくして考える．
                            if (rankedPop != targetPop && isDominated[rankedPop, targetPop])
                            {
                                dominationCounts[targetPop]--;
                                isDominated[rankedPop, targetPop] = false;
                            }
                        }
                    }
                }

                //全てランク付け終わったら抜ける  
                if (rankCheckCount == POPULATION)
                {
                    maxRank = rank + 1;
                    break;
                }
            }
            /************************************************************/

            /********ランク内で距離計算を行う************/
            double[] distance = new double[POPULATION];
            double[] nearLess = new double[BASE.PARETO_FUNCMAX];
            double[] nearMore = new double[BASE.PARETO_FUNCMAX];

            //パレートフロント解を並び替えて，真ん中の解の数をとる
            paretoSolution.Sort();
            int middleSolutionNum = soutionsOfRank[0] / 2;

            //ランク内で距離計算
            for (int rank = 0; rank < maxRank; rank++)
            {
                for (int targetPop = 0; targetPop < POPULATION; targetPop++)
                {
                    //初期化
                    for (int funcNum = 0; funcNum < BASE.PARETO_FUNCMAX; funcNum++)
                    {
                        nearLess[funcNum] = 0;
                        nearMore[funcNum] = double.MaxValue;
                    }

                    //ランク順に距離を付けていく
                    if (EvaFunctions[targetPop, BASE.PARETO_FUNCMAX] == rank)
                    {
                        for (int comparePop = 0; comparePop < POPULATION; comparePop++)
                        {
                            //同じ解でない かつ 同じランクで比較
                            if (targetPop != comparePop && EvaFunctions[comparePop, BASE.PARETO_FUNCMAX] == rank)
                            {
                                //新規解じゃなければ距離は0
                                if (!isNewSolution[targetPop])
                                    break;

                                for (int funcNum = 0; funcNum < BASE.PARETO_FUNCMAX; funcNum++)
                                {
                                    //重複なしパレート解ならば
                                    //比較解の評価関数が対象解の値より小さい かつ 現在の近傍（NearLess）より大きい場合
                                    if (EvaFunctions[comparePop, funcNum] < EvaFunctions[targetPop, funcNum] && EvaFunctions[comparePop, funcNum] > nearLess[funcNum])
                                        nearLess[funcNum] = EvaFunctions[comparePop, funcNum];

                                    //比較解の評価関数が対象解の値より大きい かつ 現在の近傍（NearMore）より小さい場合
                                    if (EvaFunctions[comparePop, funcNum] > EvaFunctions[targetPop, funcNum] && EvaFunctions[comparePop, funcNum] < nearMore[funcNum])
                                        nearMore[funcNum] = EvaFunctions[comparePop, funcNum];
                                }
                            }
                        }

                        //重複解なしパレート解ならば対象解の各評価関数における両隣の解の正規化した値を加算する
                        if (isNewSolution[targetPop])
                        {
                            for (int funcNum = 0; funcNum < BASE.PARETO_FUNCMAX; funcNum++)
                                distance[targetPop] += (nearMore[funcNum] - nearLess[funcNum]) / evaFuncMax[funcNum];
                        }

                        //同一解があるならば混雑度は距離は0
                        else
                            distance[targetPop] = 0;
                    }
                }
            }
            /********************************************/

            /********ランキング付けを行う************/
            int rankingNum = 0;
            int curPopNum;
            double curDistance;
            double bestEvaFunc0;
            double bestEvaFunc1;
            double bestEvaFunc2;
            string fineName;

            //順位決定した解のチェック用の初期化
            DidRanking = new bool[POPULATION];

            for (int rank = 0; rank < maxRank; rank++)
            {
                for (int i = 0; i < countOfRank[rank]; i++)
                {
                    curPopNum = -1;
                    curDistance = -1;
                    bestEvaFunc0 = double.MaxValue;
                    bestEvaFunc1 = double.MaxValue;
                    bestEvaFunc2 = double.MaxValue;

                    for (int targetPop = 0; targetPop < POPULATION; targetPop++)
                    {
                        //順位未決定 かつ 同ランク
                        if (!DidRanking[targetPop] && EvaFunctions[targetPop, BASE.PARETO_FUNCMAX] == rank)
                        {
                            //パレート解中の1位個体のみ自在に決める
                            if (rankingNum == 0)
                            {
                                //パレート解中の1位個体のみ中間個体で決める
                                if (BASE.CAN_MIDDLE_PARETO && middleSolutionNum != 0)
                                {
                                    for (int topPop = 0; topPop < POPULATION; topPop++)
                                    {
                                        if (EvaFunctions[topPop, BASE.PARETO_FUNCMAX] == 0 && paretoSolution[middleSolutionNum] == EvaFunctions[topPop, 0])
                                        {
                                            curPopNum = topPop;
                                        }
                                    }
                                }

                                //パレート解中の1位個体のみ辞書式で決める
                                else
                                {
                                    //第１評価関数が更新されていた場合，その個体とする
                                    if (bestEvaFunc0 > EvaFunctions[targetPop, 0])
                                    {
                                        curPopNum = targetPop;
                                        bestEvaFunc0 = EvaFunctions[targetPop, 0];
                                        bestEvaFunc1 = EvaFunctions[targetPop, 1];
                                        bestEvaFunc2 = EvaFunctions[targetPop, 2];
                                    }

                                    //第１評価関数が同じならば第２評価関数で比較
                                    else if (bestEvaFunc0 == EvaFunctions[targetPop, 0])
                                    {
                                        if (bestEvaFunc1 > EvaFunctions[targetPop, 1])
                                        {
                                            curPopNum = targetPop;
                                            bestEvaFunc0 = EvaFunctions[targetPop, 0];
                                            bestEvaFunc1 = EvaFunctions[targetPop, 1];
                                            bestEvaFunc2 = EvaFunctions[targetPop, 2];
                                        }

                                        //第２評価関数が同じならば第３評価関数で比較
                                        else if (bestEvaFunc1 == EvaFunctions[targetPop, 1])
                                        {
                                            if (bestEvaFunc2 > EvaFunctions[targetPop, 2])
                                            {
                                                curPopNum = targetPop;
                                                bestEvaFunc0 = EvaFunctions[targetPop, 0];
                                                bestEvaFunc1 = EvaFunctions[targetPop, 1];
                                                bestEvaFunc2 = EvaFunctions[targetPop, 2];
                                            }
                                        }
                                    }
                                }
                            }

                            //1位個体以外は混雑度で決定
                            else
                            {
                                if (distance[targetPop] > curDistance)
                                {
                                    curPopNum = targetPop;
                                    curDistance = distance[targetPop];
                                }
                            }
                        }
                    }

                    //順位決定，完了チェック，ランキングインクリメント，ランク内で調べた解の個数をカウント
                    IndividualNumOfRanks[rankingNum] = curPopNum;
                    DidRanking[curPopNum] = true;
                    rankingNum++;
                }
            }
            /****************************************/

            /********情報をファイルに出力する************/
            if (PARETO_CHANGE_WRITE_MODE == BASE.ON)
            {
                if (generationNum == 0 || generationNum == GENERATION_MAX - 1)
                {
                    fineName = file.FILENAME_GA_PARETO_CHANGE;

                    //パレート解保存ファイル
                    fineName += fNum + "_" + generationNum + ".dat";
                    File.Delete(fineName);
                    fileWriter = new StreamWriter(fineName);

                    for (int popNum = 0; popNum < SCHEDULING_GA.POPULATION; popNum++)
                    {
                        for (int funcNum = 0; funcNum <= BASE.PARETO_FUNCMAX; funcNum++)
                        {
                            fileWriter.Write(EvaFunctions[popNum, funcNum] + "\t");
                        }
                        fileWriter.WriteLine();
                    }
                    fileWriter.Write(countOfRank[0] + "\t" + soutionsOfRank[0]);
                    fileWriter.Close();
                }
            }

            if (generationNum == GENERATION_MAX - 1)
            {
                fileWriter = new StreamWriter(file.FILENAME_GA_PARETO_FRONT, true);
                fileWriter.WriteLine(countOfRank[0] + "\t" + soutionsOfRank[0]);
                fileWriter.Close();
            }
            /********************************************/
        }

        /// <summary>
        /// 辞書式による並び替え
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="generationNum"></param>
        public void SortByEvaFunc(int fNum, int generationNum)
        {
            double min1, min2, min3, min4;
            string fineName;

            for (int rankingNum = 0; rankingNum < POPULATION; rankingNum++)
            {
                min1 = min2 = min3 = min4 = double.MaxValue;

                //最良個体の計算かつランキングつけ
                for (int popNum = 0; popNum < POPULATION; popNum++)
                {
                    if (!DidRanking[popNum] && Fitnesses[popNum] <= min1)
                    {
                        if (Fitnesses[popNum] < min1)
                        {
                            min2 = min3 = min4 = double.MaxValue;
                        }
                        min1 = Fitnesses[popNum];

                        if (EvaFunctions[popNum, 1] <= min2)
                        {
                            if (EvaFunctions[popNum, 1] < min2)
                            {
                                min3 = min4 = double.MaxValue;
                            }
                            min2 = EvaFunctions[popNum, 1];

                            if (EvaFunctions[popNum, 2] <= min3)
                            {
                                if (EvaFunctions[popNum, 2] < min3)
                                {
                                    min4 = double.MaxValue;
                                }
                                min3 = EvaFunctions[popNum, 2];

                                if (EvaFunctions[popNum, 3] < min4)
                                {
                                    min4 = EvaFunctions[popNum, 3];

                                    IndividualNumOfRanks[rankingNum] = popNum;
                                }
                            }
                        }
                    }
                }
                DidRanking[IndividualNumOfRanks[rankingNum]] = true;
            }

            if (SINGLE_CHANGE_WRITE_MODE == BASE.ON)
            {
                if (generationNum == 0 || generationNum == GENERATION_MAX - 1)
                {
                    fineName = file.FILENAME_GA_SINGLE_CHANGE;

                    //単目的解保存ファイル
                    fineName += fNum + "_" + generationNum + ".dat";
                    File.Delete(fineName);
                    fileWriter = new StreamWriter(fineName);

                    for (int popNum = 0; popNum < SCHEDULING_GA.POPULATION; popNum++)
                    {
                        for (int funcNum = 0; funcNum <= BASE.PARETO_FUNCMAX; funcNum++)
                        {
                            fileWriter.Write(EvaFunctions[popNum, funcNum] + "\t");
                        }
                        fileWriter.WriteLine();
                    }
                    fileWriter.Close();
                }
            }
        }

        /// <summary>
        /// 分割グループの決定
        /// </summary>
        /// <param name="generation"></param>
        private void DecideDivisionGroup(int generation)
        {
            if (generation == Count * CalTimingNum)
            {
                CalGeneStd();
                Count++;
                if (AveStd < 0.10267497 && DivisionID == 0)
                {
                    BestPriority = (double[,,])simulator.GAPriorities.Clone();
                    RemainGeneration = GENERATION_MAX - generation + 1;
                    DIVISION_SARCH_MODE = BASE.ON;
                    JOB curJob = hostComputer.FirstJob;
                    do
                    {
                        for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                        {
                            for (int dNum = 1; dNum <= DIVISION_NUM; dNum++)
                            {
                                if (StartTime[IndividualNumOfRanks[0], curJob.JobNum, pNum] >= (int)((double)(dNum - 1) / (double)DIVISION_NUM * (double)MakeSpans[IndividualNumOfRanks[0]])
                                    && StartTime[IndividualNumOfRanks[0], curJob.JobNum, pNum] < (int)((double)dNum / (double)DIVISION_NUM * (double)MakeSpans[IndividualNumOfRanks[0]]))
                                {
                                    DivisionGroupNum[curJob.JobNum, pNum] = dNum;
                                    DivisionGeneNum[dNum]++;
                                    break;
                                }
                            }
                        }
                        curJob = curJob.right;
                    } while (curJob != null);
                }
            }

            if (DIVISION_SARCH_MODE == BASE.ON)
            {
                if (DivisionGenerationNum <= generation)
                {
                    DivisionID++;
                    ReplacePriority();
                    if (DivisionID == DIVISION_NUM)
                    {
                        DivisionGenerationNum = GENERATION_MAX;
                    }
                    else
                    {
                        DivisionGenerationNum = (int)((double)DivisionGeneNum[DivisionID] / (double)TotalGeneNum * (double)RemainGeneration) + generation;
                    }
                }
            }
        }

        /// <summary>
        /// 残業遺伝子の初期集団の作成．
        /// </summary>
        private void CreataPerOT()
        {
            int machineMax = simulator.GAMachineOT.GetLength(1);
            int dayMax = simulator.GAMachineOT.GetLength(2);
            if (Fitnesses[IndividualNumOfRanks[0]] == 0 && OT_CROSOVER == false)
            {
                for (int popNum = 0; popNum < POPULATION; popNum++)
                {
                    if (popNum != IndividualNumOfRanks[0])
                    {
                        for (int machineNum = 1; machineNum < machineMax; machineNum++)
                        {
                            for (int day = 0; day < dayMax; day++)
                            {
                                simulator.GAMachineOT[popNum,machineNum,day] = rand.Next(0, INITIAL_PRIORITY_MAX + 1) * RECIPROCAL_INITIAL_PRIORITY_MAX;
                            }
                        }

                    }
                }
                OT_CROSOVER = true;
            }
            else
            {
                return;
            }

        }



        /// <summary>
        /// 遺伝子を変える．
        /// </summary>
        private void ReplacePriority()
        {
            for (int popNum = 0; popNum < POPULATION; popNum++)
            {
                JOB curJob = hostComputer.FirstJob;
                do
                {
                    for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                    {
                        if (DivisionGroupNum[curJob.JobNum, pNum] == DivisionID)
                        {
                            simulator.GAPriorities[popNum, curJob.JobNum, pNum] = BestPriority[popNum, curJob.JobNum, pNum];
                        }
                        else
                        {
                            simulator.GAPriorities[popNum, curJob.JobNum, pNum] = simulator.GAPriorities[IndividualNumOfRanks[0], curJob.JobNum, pNum];
                        }
                    }
                    curJob = curJob.right;
                } while (curJob != null);

            }
        }

        /// <summary>
        /// 遺伝子座の平均標準偏差を求める．
        /// </summary>
        private void CalGeneStd()
        {
            JOB curJob;
            double[,] AverageX = new double[BASE.JOB_MAX, BASE.PROCESS_MAX + 1];
            double[,] Std = new double[BASE.JOB_MAX, BASE.PROCESS_MAX + 1];
            for (int popNum = 0; popNum < POPULATION; popNum++)
            {
                curJob = hostComputer.FirstJob;
                do
                {
                    for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                    {
                        double aveX = simulator.GAPriorities[popNum, curJob.JobNum, pNum] / (double)POPULATION;
                        AverageX[curJob.JobNum, pNum] += aveX;
                    }
                    curJob = curJob.right;
                } while (curJob != null);
            }

            for (int popNum = 0; popNum < POPULATION; popNum++)
            {
                curJob = hostComputer.FirstJob;
                do
                {
                    for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                    {
                        double std = Math.Pow(simulator.GAPriorities[popNum, curJob.JobNum, pNum] - AverageX[curJob.JobNum, pNum], 2.0) / (double)POPULATION;
                        Std[curJob.JobNum, pNum] += std;
                    }
                    curJob = curJob.right;
                } while (curJob != null);
            }

            curJob = hostComputer.FirstJob;
            do
            {
                for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    Std[curJob.JobNum, pNum] = Math.Sqrt(Std[curJob.JobNum, pNum]);
                }
                curJob = curJob.right;
            } while (curJob != null);

            AveStd = 0;
            curJob = hostComputer.FirstJob;
            do
            {
                for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                {
                    AveStd += Std[curJob.JobNum, pNum];
                }
                curJob = curJob.right;
            } while (curJob != null);

            AveStd /= (double)TotalGeneNum;
        }

        /// <summary>
        /// 探索で得られたスケジュールの情報をファイルに保存する．
        /// </summary>
        private void SaveScheduling(int fNum)
        {
            string fileName = file.FILENAME_SCHEDULE_RESULT + fNum.ToString() + ".dat";
            StreamWriter fileWriter = new StreamWriter(fileName, true, Encoding.GetEncoding("Shift_JIS"));
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                foreach (int jNum in JobOrder[mNum])
                {
                    fileWriter.Write(jNum.ToString() + "\t");
                }
                fileWriter.WriteLine();
            }
            fileWriter.Close();
        }

        private double CalStd(double[] X, int N)
        {
            double std = 0;
            double AverageX = 0;
            //標本平均
            for (int n = 0; n < N; n++)
            {
                AverageX += X[n];
            }
            AverageX /= (double)N;

            //二乗和の計算
            for (int n = 0; n < N; n++)
            {
                std += Math.Pow(X[n] - AverageX, 2.0);
            }

            //分散
            std /= (double)N;

            //標準偏差
            std = Math.Sqrt(std);

            return std;
        }
    }
}