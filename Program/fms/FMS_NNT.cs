using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using Microsoft.VisualBasic.FileIO;
using MathNet.Numerics.Statistics;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics.Eventing.Reader;

namespace fms
{
    public class NNT : LAN
    {
        public Random rand;
        public RandomBoxMuller random_box_muller;

        private double[,,] BPWeight = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

        //ドロップアウト使用時に使用：0で残す，1で隠すユニット
        private double[,] DropOutUnit = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1];


        //全教師データ管理用リスト
        private List<TEA_SAMPLE_MAIN> MainTeaSampleList = new List<TEA_SAMPLE_MAIN>();

        //バッチ番号一致教師データについて，MiniBatchListに移動するためのリスト
        private List<TEA_SAMPLE_MAIN> TmpMiniBatchList = new List<TEA_SAMPLE_MAIN>();

        //バッチ内データ管理リスト
        private List<TEA_SAMPLE> MiniBatchList = new List<TEA_SAMPLE>();

        //テストデータ管理
        private List<TEA_SAMPLE_MAIN> test_list = new List<TEA_SAMPLE_MAIN>();


        //バッチ内平均勾配保存用
        private double[,,] GradientAve = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

        //１ステップ前の更新サイズの保管（モーメンタム法用）
        private double[,,] MoveAveM = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

        //１ステップ前の更新サイズの保管（RMSprop法用）
        private double[,,] MoveAveV = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

        //教師データ統合用配列
        private double[] TargetResults = new double[BASE_NN.EACH_FILE_TEA_NUM];
        private double[,,] AllResults = new double[BASE_NN.INTEGRATE_MAX, BASE_NN.EACH_FILE_TEA_NUM, 16];
        private RESULT[] Results = new RESULT[BASE_NN.INTEGRATE_MAX];
        private RESULT Result;
        public double MainResult;

        public NNT(GANTT_FORM form) : base(form)
        {
            /********使用するルールはNN************/
            //BASE.SELECT_RULE = BASE.NN;//今はジョブ選択にNNを使っていない．
            /**************************************/

            /********オブジェクト生成とオブジェクトの共通化************/
            simulator = new SIM(gcf);
            hostComputer = simulator.hostComputer;
            /**********************************************************/

        }

        /// <summary>
        /// NNを開始する
        /// </summary>
        public void StartNN()
        {
            switch (BASE_NN.NNT_METHOD)
            {
                //BPを利用した勾配降下法によるNNの学習
                case BASE_NN.NNT_LEARN:
                    Learn_TEA();
                    break;

                //ベストな教師データの選択
                case BASE_NN.NNT_INTEGRATE:
                    IntegrateTeaData();
                    break;

                //SAによる結合重み探策
                case BASE_NN.NNT_SA:
                    Learn_SA_2LA();
                    //Learn_SA();
                    break;

                case BASE_NN.NNT_GA:
                    Learn_GA();
                    break;
            }
        }

        /// <summary>
        /// BPを利用した勾配降下法によるNNの学習
        /// </summary>
        public void Learn_TEA()
        {
            LayorMax = simulator.LayorMax;
            NNStructure = simulator.NNStructure;
            int i, unitNum2, t, BPTrialNum;
            int MiniBatchNum, ElementMax;
            double gosa, Result, BestResult, abs_weight = 0, e = Math.Pow(10, -30);
            double[] TrainingError = new double[BASE_NN.OUT_UNIT];
            double[] test_gosa = new double[BASE_NN.OUT_UNIT];
            string NNInfoFileName = file.FILENAME_NN_INFO;

            //ガントチャート表示なし
            simulator.CanDrawGantt = false;

            //NNInfoのWeightディレクトリの初期化
            UTIL.ResetDirectory(NNInfoFileName + "Weight");

            //教師データの読み込み
            ReadTeaData();

            //初期値を変えて学習
            for (BPTrialNum = 0; BPTrialNum < BASE_NN.BP_TRIAL; BPTrialNum++)
            {
                t = 1;

                //大きい数を設定する．
                Result = 100000;
                BestResult = 1000000;

                //NNINfoのトライアル回数番目のディレクトリの初期化
                UTIL.ResetDirectory(NNInfoFileName + "トライアル" + (BPTrialNum + 1) + "回目");
                StreamWriter fout;

                //NN構成を読み取る
                SetStructureOfNN();

                //初期重みの作成
                CreateWeightOfNN(BPTrialNum);

                //勾配降下法で重みを更新する回数
                for (int EpochNum = 0; EpochNum < BASE_NN.EPOCH; EpochNum++)
                {
                    //バッチノーマライゼーションにおける平均分散を削除
                    for (int LayorNum = 1; LayorNum < LayorMax; LayorNum++)
                    {
                        for (int UnitNum = 0; UnitNum < NNStructure[LayorNum]; UnitNum++)
                        {
                            simulator.BatchNormalDis[LayorNum, UnitNum] = 0;
                            simulator.BatchNormalAve[LayorNum, UnitNum] = 0;
                        }
                    }

                    //エポック数によってシード値を決定する
                    rand = new Random(EpochNum);

                    //この後のエポック番号割り当てに必要な一時的なリストを生成する（教師データ分だけLISTに追加する
                    List<int> TempIntList = new List<int>();
                    for (int tNum = 0; tNum <= MainTeaSampleList.Count; tNum++)
                    {
                        TempIntList.Add(tNum);
                    }

                    //先ほどのLISTを利用して同じ番号は選ばずに，バッチ番号を割り当てている
                    MainTeaSampleList.ForEach(MainTeaSample =>
                    {
                        int Index = rand.Next(0, TempIntList.Count);//選ばれてない番号から適当に一つ抜き出す
                        MainTeaSample.BatchNum = TempIntList[Index] % BASE_NN.BATCH;//それぞれのLIST要素にバッチ番号を決定している
                        TempIntList.RemoveAt(Index);//Index番を削除することで同じ教師事例番号をとってこないようにしている
                    });

                    //ミニバッチ方式によるBP法を行うため，バッチ数分繰り返す
                    for (MiniBatchNum = 0; MiniBatchNum < BASE_NN.BATCH; MiniBatchNum++)
                    {
                        //ミニバッチの作成
                        MakeMiniBatch(MiniBatchNum);

                        //ミニバッチ内要素数のカウント
                        ElementMax = MiniBatchList.Count(obj => obj.BatchNum == MiniBatchNum);

                        //ドロップアウトユニットの選定
                        DropOut();

                        //バッチ内にデータがあるときのみ以下を行う
                        if (ElementMax != 0)
                        {
                            Console.Write(".");

                            for (int LayorNum = 1; LayorNum < BASE_NN.LAYOR_MAX; LayorNum++)
                            {
                                //中間層から出力層のときのみバッチノーマライゼーションを行う/
                                if (LayorNum != 1)
                                    BatchNormalize(LayorNum - 1);

                                //バッチの要素を並列で処理する
                                Parallel.For(0, ElementMax, ElementNum =>
                                {
                                    //バッチデータ内要素それぞれの出力値を計算
                                    CalOutputValueOfElement(ElementNum, LayorNum);
                                });
                            }

                            Parallel.For(0, ElementMax, ElementNum =>
                            {
                                //バッチデータ内におけるδの算出
                                CalDelta(ElementNum);

                                //バッチデータ内における勾配を算出
                                CalGradient(ElementNum);
                            });

                            //バッチ内平均勾配
                            CalGradientAve();

                            //NNの重みの更新
                            switch (BASE_NN.UPDATE_WEIGHT_MODE)
                            {
                                case 1:
                                    UpdateWeight(BASE_NN.LEARNING_RATE, t);
                                    break;

                                case 2:
                                    UpdateWeightByAdam(BASE_NN.LEARNING_RATE, t);
                                    break;
                            }

                        }

                        //ミニバッチのデータをすべてMainTeaSampleListに返す
                        RetrunMiniBatch();
                    }

                    //adam用
                    t++;

                    //バッチノーマライゼーションにおける分散を計算
                    for (int LayorNum = 1; LayorNum < LayorMax; LayorNum++)
                    {
                        for (int UnitNum = 0; UnitNum < NNStructure[LayorNum]; UnitNum++)
                        {
                            simulator.BatchNormalDis[LayorNum, UnitNum] = Math.Sqrt(simulator.BatchNormalDis[LayorNum, UnitNum] / MainTeaSampleList.Count());
                            simulator.BatchNormalAve[LayorNum, UnitNum] = simulator.BatchNormalAve[LayorNum, UnitNum] / BASE_NN.BATCH;
                        }
                    }

                    switch (BASE_NN.ERROR_FUNC)
                    {
                        case 1:
                            //訓練誤差（二乗誤差平均）
                            for (int OutUnitNum = 0; OutUnitNum < BASE_NN.OUT_UNIT; OutUnitNum++)
                                TrainingError[OutUnitNum] = MainTeaSampleList.AsParallel().Average(obj => Math.Pow(obj.TargetOutputValue[OutUnitNum] - obj.OutputValue[OutUnitNum], 2));

                            gosa = 0;
                            //テスト誤差
                            if (BASE_NN.TEST_RATE > 0)
                            {
                                move_test_data();
                                Parallel.For(0, MiniBatchList.Count(), iii => nn_run_2(iii));
                                for (i = 0; i < BASE_NN.OUT_UNIT; i++)
                                {
                                    test_gosa[i] = MiniBatchList.AsParallel().Average(obj => Math.Pow((obj.UnitInfo[BASE_NN.LAYOR_MAX - 1, i] - obj.TargetOutputValue[i]), 2));
                                    gosa += test_gosa[i];
                                }
                                MiniBatchList.Clear();
                            }
                            break;

                        case 2:
                            //訓練誤差
                            for (i = 0; i < BASE_NN.OUT_UNIT; i++)
                            {
                                TrainingError[i] = -MainTeaSampleList.AsParallel().Average(obj =>
                                    (obj.TargetOutputValue[i] * Math.Log(obj.OutputValue[i] + e))
                                    + ((1 - obj.TargetOutputValue[i]) * Math.Log(1 - obj.OutputValue[i] + e))
                                );
                                //tr_gosa[i]=main_list.Count(obj => Math.Abs(obj.output[i] - obj.target[i]) < 0.5);
                            }

                            gosa = 0;
                            //テスト誤差
                            if (BASE_NN.TEST_RATE > 0)
                            {
                                move_test_data();
                                Parallel.For(0, MiniBatchList.Count(), iii => nn_run_2(iii));

                                for (i = 0; i < BASE_NN.OUT_UNIT; i++)
                                {
                                    test_gosa[i] = MiniBatchList.Count(obj => Math.Abs(obj.UnitInfo[BASE_NN.LAYOR_MAX - 1, i] - obj.TargetOutputValue[i]) < 0.5);
                                    //test_gosa[i] = min_list.Count(obj => -0.5<(obj.output[FMS_NN.LAYOR_MAX - 1, i] - obj.target[i]) && (obj.output[FMS_NN.LAYOR_MAX - 1, i] - obj.target[i])<0);
                                }

                                /*
                                for (i = 0; i < FMS_NN.OUT_UNIT; i++)
                                {
                                    test_gosa[i] = min_list.AsParallel().Sum(obj =>
                                        obj.target[i] * Math.Log(obj.output[FMS_NN.LAYOR_MAX - 1, i])
                                    + (1 - obj.target[i]) * Math.Log(1 - obj.output[FMS_NN.LAYOR_MAX - 1, i])
                                    );
                                    gosa += test_gosa[i];
                                }
                                */
                                MiniBatchList.Clear();
                            }
                            break;

                    }

                    unitNum2 = 0;

                    /*
                    conf_num = main_list.Max(obj => obj.conf_gr);
                    double[] ddd = new double[conf_num + 1];
                    for (i = 1; i <= conf_num; i++)
                    {
                        IEnumerable<TEA_SAMPLE_MAIN> element = main_list.Where(obj => obj.conf_gr == i);
                        max = element.Max(obj => obj.output[0]);
                        IEnumerable<TEA_SAMPLE_MAIN> element2 = element.Where(obj => obj.output[0] == max);
                        if (element2.Average(obj => obj.target[0]) == 1)
                        {
                            k++;
                            ddd[i] = 1;
                        }
                        else
                        {
                            ddd[i] = 0;
                        }
                    }
                    correct = k;
                    Console.WriteLine("正解ジョブ選択率は" + correct + "/" + conf_num);
                    //最小値が更新される場合のみ重みを保存
                    if (epoch == 0 || best_gosa < k)
                    {
                        SaveBestWeight();
                        best_gosa = conf_num;
                    }
                    abs_weight = cal_nn_weight_abs_ave();
                    */

                    Console.WriteLine("\n現在の初期重み変更回数は" + (BPTrialNum + 1) + "回です．\n現在の更新回数は" + EpochNum + "回です．");
                    //教師事例と出力の誤差の平均
                    for (int OutUnitNum = 0; OutUnitNum < BASE_NN.OUT_UNIT; OutUnitNum++)
                    {
                        Console.WriteLine("現在の訓練誤差は" + TrainingError[OutUnitNum] + "です．");
                        //Console.WriteLine("訓練問題正解数は" + tr_gosa[i] + "/" + main_list.Count() + "です．");
                        if (BASE_NN.TEST_RATE > 0)
                        {
                            Console.WriteLine("更新回数" + OutUnitNum + "回目のテスト誤差は" + test_gosa[OutUnitNum] + "です．");
                            //Console.WriteLine("テスト問題正解数は" + test_gosa[i] +"/"+test_list.Count() + "です．");
                        }
                    }

                    //評価値を保存
                    if (EpochNum == 0 || EpochNum % BASE_NN.SPAN == 0)
                        //すべてのデータの誤差を出力する
                        //write_out_noize(update_result_file, 0);

                        /*
                        //優先度のばらつきを観察する用
                        string path;

                        path = Application.StartupPath;
                        if (!path.EndsWith("\\"))
                        {
                            path += "\\";
                        }
                        path = "priority";
                        string result_file = path + "\\result.dat";
                        File.Delete(result_file);
                        */

                        //学習の進行状況を確認するためシミュレーション
                        simulator.SetNNStructure();  //NNの構造の読み取り

                    if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                    {
                        BASE_SBH.NNweight = (double[,,])BPWeight.Clone();
                        BASE_SBH.BatchNormalDis = (double[,])simulator.BatchNormalDis.Clone();
                        BASE_SBH.BatchNormalAve = (double[,])simulator.BatchNormalAve.Clone();

                    }
                    else
                    {
                        //重みの格納
                        for (int LayorNum = 1; LayorNum < BASE_NN.LAYOR_MAX; LayorNum++)
                        {
                            for (int UnitNum = 0; UnitNum < BASE_NN.UNIT_MAX + 1; UnitNum++)
                            {
                                for (unitNum2 = 0; unitNum2 < BASE_NN.UNIT_MAX + 1; unitNum2++)
                                {
                                    simulator.NNWeights[LayorNum, UnitNum, unitNum2] = BPWeight[LayorNum, UnitNum, unitNum2];
                                }
                            }
                        }

                    }

                    //all_input_rec = true;
                    //if (epoch == 0)
                    //    all_input_rec = true;

                    ///評価用問題を解く
                    simulator.SolProblem_NN();

                    //data_normalize_for_apply();

                    //適用対象の問題に対して正規化，白色化を行う
                    //if (epoch == 0)
                    //{
                    //    //data_normalize();
                    //    data_normalize_for_apply();
                    //    //data_white_for_apply();
                    //    all_input_rec = false;
                    //    all_input_data.Clear();
                    //}

                    if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                    {
                        if (BASE.FILE_MAX == 1)
                        {
                            Result = simulator.gcf.hostComputer.EvaFunctions[0];
                        }
                        else
                        {
                            Result = simulator.gcf.hostComputer.MainResult;
                        }
                    }
                    else
                    {
                        if (BASE.FILE_MAX == 1)
                        {
                            Result = hostComputer.EvaFunctions[0];
                        }
                        else
                        {
                            Result = hostComputer.MainResult;
                        }
                    }

                    //最小値が更新される場合のみ重みを保存
                    if (EpochNum == 0 || Result < BestResult)
                    {
                        SaveBestWeight();
                        BestResult = Result;
                    }

                    //評価値を保存
                    //string update_result_file = file.FILENAME_NN_SA_UPDATE_RESULT;
                    //update_result_file = update_result_file + ".dat";

                    //訓練誤差と，結果以外は常に０である
                    fout = new StreamWriter(file.FILENAME_NN_INFO_WEIGHT_EPOCHRESULT, true, Encoding.GetEncoding("SHIFT_JIS"));
                    for (int OutUnitNum = 0; OutUnitNum < BASE_NN.OUT_UNIT; OutUnitNum++)
                    {
                        fout.Write(TrainingError[OutUnitNum] + "\t");
                        fout.Write(test_gosa[OutUnitNum] + "\t");
                    }
                    fout.Write(abs_weight + "\t");
                    //fout.Write(correct + "\t");
                    //fout.Write(conf_num + "\t");
                    fout.WriteLine(Result);
                    fout.Close();


                    if (EpochNum == 0 || EpochNum % BASE_NN.SPAN == 0)
                        //すべてのデータの誤差を出力する
                        RecordErrorData();

                    Console.WriteLine();
                }

                //新しくファイルを作成しコピー
                DirectoryInfo NNInfoFolda = new DirectoryInfo(NNInfoFileName + "weight");
                foreach (FileInfo file in NNInfoFolda.GetFiles())
                {
                    file.MoveTo(NNInfoFileName + "トライアル" + (BPTrialNum + 1) + "回目" + "\\" + file.Name);
                }
            }
        }

        public void Learn_SA()  //NNの重みをSAで探索
        {
            LayorMax = simulator.LayorMax;
            NNStructure = simulator.NNStructure;
            int unitNum2, BPTrialNum;
            int BestTrialNum = 0;
            double searchResult, currentResult, BestResult, TeaBestResult, Sum_serchresult;
            string NNInfoFileName = file.FILENAME_NN_INFO;
            double TMax = BASE.T_MAX;
            double N_MAX = BASE.NOISE_MAX;
            int totalDeltaCombi = BASE_NN.DELTA_T_RANGE.Length * BASE_NN.DELTA_F_RANGE.Length;
            int DeltaChangeCount;

            //大きい数を設定する．
            searchResult = 0;
            Sum_serchresult = 0;
            currentResult = double.MaxValue;
            BestResult = double.MaxValue;
            TeaBestResult = double.MaxValue;

            //ガントチャート表示なし
            simulator.CanDrawGantt = false;

            //最良の重み
            double[,,] BestBayesPara = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

            //NN構成を読み取る
            SetStructureOfNN();


            //*************************************************************************************************ここから学習

            if (BASE_NN.SA_serchmode)
            {

                //NNInfoのWeightディレクトリの初期化
                UTIL.ResetDirectory(NNInfoFileName + "Weight");

                //SAにおいて同一温度で何回探索するかを計算
                double Max_T = BASE.T_MAX;
                int ChangeCount = (int)(BASE.SA_SEARCH_NUM * Math.Log(BASE.CHANGE_RATE) / Math.Log(BASE.T_MIN / BASE.T_MAX));
                if (ChangeCount == 0)
                    ChangeCount = 1;
                Console.WriteLine("SA_SEARCH_NUM={0}, CHANGE_RATE={1}, T_MAX={2}, T_MIN={3}, ChangeCount={4}", BASE.SA_SEARCH_NUM, BASE.CHANGE_RATE, BASE.T_MAX, BASE.T_MIN, ChangeCount);


                //初期値を変えて学習開始
                for (BPTrialNum = 1; BPTrialNum <= BASE_NN.BP_TRIAL; BPTrialNum++)
                {
                    BASE.FILE_MAX = BASE_NN.TEA_FILE_MAX;
                    BASE.JOB_MAX = BASE_NN.TEA_JOB_MAX;
                    BASE.MACHINE_MAX = BASE_NN.TEA_MACHINE_MAX;
                    BASE.PROCESS_MAX = BASE_NN.TEA_MACHINE_MAX;
                    double SearBestResult = double.MaxValue;
                    BASE.T_MAX = TMax;
                    BASE.NOISE_MAX = N_MAX;
                    fileWriter = new StreamWriter(file.FOLDANAME_NN_TEA_RESULT + "\\TransResult.dat", false, Encoding.GetEncoding("SHIFT_JIS"));
                    fileWriter.WriteLine("SA探索回数\t温度\tBestResult\tcurrentResult\tsearchResult");


                    //NNINfoのトライアル回数番目のディレクトリの初期化
                    UTIL.ResetDirectory(NNInfoFileName + "トライアル" + (BPTrialNum + 1) + "回目");

                    //探索の中で一番良い結果を出した重みのコピー
                    double[,,] SearBestBayesPara = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];
                    //悪い解を受理した後のベストな重み
                    double[,,] currnetBPWeight = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

                    //NN構成を読み取る
                    //SetStructureOfNN();

                    //初期重みの作成
                    switch (BASE_NN.INITIAL_WEIGHT_MODE)
                    {
                        case BASE_NN.FIXED:
                            ReadNNWeight();
                            rand = new Random(BPTrialNum);   //加えるノイズ作成の乱数の種の変更 
                            break;
                        case BASE_NN.RANDOM:
                            CreateWeightOfNN(BPTrialNum);  //初期重み変更のためのシード値　手動で行う場合は，ここのBPTrialNumを数値に変えればよい．
                            break;
                    }

                    //SAの探索開始
                    for (int searchNum = 1; searchNum <= BASE.SA_SEARCH_NUM; searchNum++)
                    {
                        //Console.WriteLine("searchNum={0}, ChangeCount={1}, 余り={2}", searchNum, ChangeCount, searchNum%ChangeCount);
                        //温度の調整
                        if ((searchNum != 1) && (searchNum % ChangeCount == 0))
                        {
                            BASE.T_MAX = BASE.T_MAX * BASE.CHANGE_RATE;  //ChangeCount回毎に温度を下げる
                        }

                        //×線形結合関数のとき，ノイズの大きさを初期値の0.1倍まで線形的に減少させる ＝> 試したがこれは良くない．
                        //if (BASE_NN.LINEAR_MODE == 1) BASE.NOISE_MAX = N_MAX * (1.0 - 0.9 * (double)(searchNum - 1) / BASE.SA_SEARCH_NUM);


                        Console.WriteLine("\n■■■ 初期値変更{0}回目，SA探索{1}回目  ノイズの最大値{2}　温度{3} In FMS_NNT", BPTrialNum, searchNum, BASE.NOISE_MAX, BASE.T_MAX);


                        //---------------訓練用問題のシミュレーション開始---------------//
                        //Console.WriteLine("---------------訓練用問題のシミュレーション開始---------------");
                        //訓練用問題に変更
                        FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEA, file.FOLDANAME_TESTPARTS, true);
                        BASE_SBH.SOLVE_NN_MODE = BASE.ON;
                        simulator.SetNNStructure();  //NNの構造の読み取り
                                                     //重みの格納
                        switch (BASE_NN.SOL_PROBLEM_MODE)
                        {
                            case BASE_NN.SELECT_JOB:
                                if (BASE_SBH.NN_SBH_MODE == BASE.ON) //シフティングボトルネック法の時
                                {
                                    BASE_SBH.NNweight = (double[,,])BPWeight.Clone();
                                }
                                else
                                {
                                    //重みの格納
                                    for (int LayorNum = 1; LayorNum < BASE_NN.LAYOR_MAX; LayorNum++)
                                    {
                                        for (int UnitNum = 0; UnitNum < BASE_NN.UNIT_MAX + 1; UnitNum++)
                                        {
                                            for (unitNum2 = 0; unitNum2 < BASE_NN.UNIT_MAX + 1; unitNum2++)
                                            {
                                                simulator.NNWeights[LayorNum, UnitNum, unitNum2] = BPWeight[LayorNum, UnitNum, unitNum2];
                                            }
                                        }
                                    }
                                }
                                break;

                            case BASE_NN.FUNCTION:
                                //重みの格納
                                BASE_NN.NNweight = (double[,,])BPWeight.Clone();
                                break;
                        }

                        if (!BASE_NN.DELTA_CHANGEMODE)
                        {
                            simulator.SolProblem_NN();
                            //***************訓練用問題のシミュレーション終了***************//
                            //Console.WriteLine("---------------訓練用問題のシミュレーション終了---------------");

                            //---------------探索状況の確認---------------//
                            switch (BASE_NN.SOL_PROBLEM_MODE)
                            {
                                case BASE_NN.SELECT_JOB:
                                    if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                                    {
                                        if (BASE.FILE_MAX == 1)
                                        {
                                            searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                                        }
                                        else
                                        {
                                            searchResult = simulator.gcf.hostComputer.MainResult;
                                        }
                                    }
                                    else
                                    {
                                        if (BASE.FILE_MAX == 1)
                                        {
                                            searchResult = hostComputer.EvaFunctions[0];
                                        }
                                        else
                                        {
                                            searchResult = hostComputer.MainResult;
                                        }
                                    }

                                    break;

                                case BASE_NN.FUNCTION:
                                    if (BASE.FILE_MAX == 1)
                                    {
                                        searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                                    }
                                    else
                                    {
                                        searchResult = simulator.gcf.hostComputer.MainResult;
                                    }
                                    break;
                            }

                        }
                        else//ΔTとΔFを変えて学習する時
                        {
                            DeltaChangeCount = 0;
                            while (DeltaChangeCount != totalDeltaCombi)
                            {
                                UpdateDelta(DeltaChangeCount, totalDeltaCombi);
                                Console.WriteLine();
                                Console.WriteLine("ΔT = {0},ΔF={1}で解きます", BASE_ROLLING.DELTA_T, BASE_ROLLING.DELTA_F);
                                simulator.SolProblem_NN();
                                //***************訓練用問題のシミュレーション終了***************//
                                //Console.WriteLine("---------------訓練用問題のシミュレーション終了---------------");
                                //---------------探索状況の確認---------------//
                                switch (BASE_NN.SOL_PROBLEM_MODE)
                                {
                                    case BASE_NN.SELECT_JOB:
                                        if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                                        {
                                            if (BASE.FILE_MAX == 1)
                                            {
                                                searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                                            }
                                            else
                                            {
                                                searchResult = simulator.gcf.hostComputer.MainResult;
                                            }
                                        }
                                        else
                                        {
                                            if (BASE.FILE_MAX == 1)
                                            {
                                                searchResult = hostComputer.EvaFunctions[0];
                                            }
                                            else
                                            {
                                                searchResult = hostComputer.MainResult;
                                            }
                                        }

                                        break;

                                    case BASE_NN.FUNCTION:
                                        if (BASE.FILE_MAX == 1)
                                        {
                                            searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                                        }
                                        else
                                        {
                                            searchResult = simulator.gcf.hostComputer.MainResult;
                                            Sum_serchresult += searchResult;
                                        }

                                        DeltaChangeCount++;
                                        break;


                                }
                            }

                            searchResult = Sum_serchresult / totalDeltaCombi;
                            Sum_serchresult = 0;
                        }

                        //最小値が更新された場合のみ重みを保存
                        if (searchNum == 0 || searchResult < SearBestResult)
                        {
                            if (searchNum != 0) Console.WriteLine("{0} < {1} ◎ 解が改善し，ベストを更新しました．", searchResult, SearBestResult);
                            currentResult = searchResult;
                            SearBestBayesPara = (double[,,])BPWeight.Clone();
                            currnetBPWeight = (double[,,])BPWeight.Clone();
                            SearBestResult = searchResult;
                            FileSystem.CopyDirectory(file.FOLDANAME_RESULT, file.FOLDANAME_NN_TEA_RESULT, true);

                        }
                        else
                        {
                            if (searchResult <= currentResult)  //ノイズを加えた性能が改善した時
                            {
                                Console.WriteLine("{0} <= {1}  ◎ 解が同点または改善しました．", searchResult, currentResult);
                                currentResult = searchResult;
                                currnetBPWeight = (double[,,])BPWeight.Clone();

                            }
                            else  //ノイズを加えたNNの性能が悪くなった時
                            {
                                //悪い解の受け入れ確率P
                                double P = Math.Exp(-(searchResult - currentResult) / BASE.T_MAX);
                                double R = (double)rand.Next() / (double)int.MaxValue;
                                if (R < P)
                                {
                                    Console.WriteLine("{0} > {1} ○ 解は改善しませんでしたが受理します．", searchResult, currentResult);
                                    currnetBPWeight = (double[,,])BPWeight.Clone();
                                    currentResult = searchResult;

                                }
                                else
                                {
                                    Console.WriteLine("{0} > {1} × 解は改善せず，受理しません．", searchResult, currentResult);
                                    BPWeight = (double[,,])currnetBPWeight.Clone();

                                }
                            }
                        }
                        //***************探索状況の確認終了***************//
                        fileWriter.WriteLine(searchNum + "\t" + BASE.T_MAX + "\t" + SearBestResult + "\t" + currentResult + "\t" + searchResult);
                        //Console.WriteLine("初期値変更{0}回目，SA探索{1}回目，温度{2} BestResult：{3}，currentResult：{4}，searchResult：{5}", BPTrialNum, searchNum, BASE.T_MAX, SearBestResult, currentResult, searchResult);
                        Console.WriteLine("\n★ BestResult = {0}", SearBestResult);

                        //重みの更新
                        UpdateWeightBySA();


                    }//ある初期重みでの探索終了
                    fileWriter.Close();

                    if (TeaBestResult > SearBestResult) //初期重み変更して得られた最良重み保存
                    {
                        TeaBestResult = SearBestResult;
                        BestTrialNum = BPTrialNum;
                        BestBayesPara = (double[,,])SearBestBayesPara.Clone();
                    }

                    FileSystem.CopyDirectory(file.FOLDANAME_NN_TEA_RESULT, file.FOLDANAME_NN_TRIALRESULT + BPTrialNum.ToString(), true);
                    BPWeight = (double[,,])SearBestBayesPara.Clone();
                    SaveSearBestWeight(BPTrialNum);

                }//初期重み変更しての学習終了

                FileSystem.CopyDirectory(file.FOLDANAME_NN_TRIALRESULT + BestTrialNum.ToString(), file.FOLDANAME_NN_TEA_RESULT, true);
                //学習の進行状況を確認するためシミュレーション
                simulator.SetNNStructure();  //NNの構造の読み取り

                //重みの格納
                switch (BASE_NN.SOL_PROBLEM_MODE)
                {
                    case BASE_NN.SELECT_JOB:
                        if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                        {
                            BASE_SBH.NNweight = (double[,,])BestBayesPara.Clone();
                        }
                        else
                        {
                            //重みの格納
                            for (int LayorNum = 1; LayorNum < BASE_NN.LAYOR_MAX; LayorNum++)
                            {
                                for (int UnitNum = 0; UnitNum < BASE_NN.UNIT_MAX + 1; UnitNum++)
                                {
                                    for (unitNum2 = 0; unitNum2 < BASE_NN.UNIT_MAX + 1; unitNum2++)
                                    {
                                        simulator.NNWeights[LayorNum, UnitNum, unitNum2] = BestBayesPara[LayorNum, UnitNum, unitNum2];
                                    }
                                }
                            }
                        }
                        break;

                    case BASE_NN.FUNCTION:
                        //重みの格納
                        BASE_NN.NNweight = (double[,,])BestBayesPara.Clone();
                        break;
                }
            }
            //***************************************************************************学習終了


            if (!BASE_NN.DELTA_CHANGEMODE)
            {
                ///評価用問題を解く
                Console.WriteLine("\n\n評価用問題を解きます．");
                FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEST, file.FOLDANAME_TESTPARTS, true);
                BASE_SBH.SOLVE_NN_MODE = BASE.ON;
                BASE.FILE_MAX = BASE_NN.TEST_FILE_MAX;
                BASE.JOB_MAX = BASE_NN.TEST_JOB_MAX;
                BASE.MACHINE_MAX = BASE_NN.TEST_MACHINE_MAX;
                BASE.PROCESS_MAX = BASE_NN.TEST_MACHINE_MAX;
                BASE_ROLLING.ORIGINAL_JOB_MAX = BASE.JOB_MAX;

                if (!BASE_NN.SA_serchmode)
                {
                    ReadNNWeight();
                    BASE_NN.NNweight = (double[,,])BPWeight.Clone();
                }

                simulator.SolProblem_NN();
                switch (BASE_NN.SOL_PROBLEM_MODE)
                {
                    case BASE_NN.SELECT_JOB:
                        if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                        {
                            if (BASE.FILE_MAX == 1)
                            {
                                searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                            }
                            else
                            {
                                searchResult = simulator.gcf.hostComputer.MainResult;
                            }
                        }
                        else
                        {
                            if (BASE.FILE_MAX == 1)
                            {
                                searchResult = hostComputer.EvaFunctions[0];
                            }
                            else
                            {
                                searchResult = hostComputer.MainResult;
                            }
                        }

                        break;

                    case BASE_NN.FUNCTION:
                        if (BASE.FILE_MAX == 1)
                        {
                            searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                        }
                        else
                        {
                            searchResult = simulator.gcf.hostComputer.MainResult;
                        }
                        break;
                }
                BPWeight = (double[,,])BestBayesPara.Clone();
                SaveBestWeight();
                BestResult = searchResult;

                //使用した問題を削除
                UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
                //***************探索状況の確認終了***************//
                //使用した問題を削除
                UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
                //新しくファイルを作成しコピー
                FileSystem.CopyDirectory(file.FILENAME_NN_INFO + "Weight", file.FOLDANAME_NN_WEIGHT, true);
                Console.WriteLine("BestTrial{0}回目，TestBestResult：{1}，TeaBestResult：{2}", BestTrialNum, BestResult, TeaBestResult);
            }
            else//問題によってΔTΔFを変えるとき
            {
                Console.WriteLine("\n\n評価用問題をΔTΔFを変えて解きます．");
                BASE_SBH.SOLVE_NN_MODE = BASE.ON;
                BASE.FILE_MAX = BASE_NN.TEST_FILE_MAX;
                BASE.JOB_MAX = BASE_NN.TEST_JOB_MAX;
                BASE.MACHINE_MAX = BASE_NN.TEST_MACHINE_MAX;
                BASE.PROCESS_MAX = BASE_NN.TEST_MACHINE_MAX;
                BASE_ROLLING.ORIGINAL_JOB_MAX = BASE.JOB_MAX;

                if (!BASE_NN.SA_serchmode)
                {
                    ReadNNWeight();
                    BASE_NN.NNweight = (double[,,])BPWeight.Clone();
                }

                for (int foldaNum = 0; foldaNum < totalDeltaCombi; foldaNum++)
                {
                    UpdateDelta(foldaNum, totalDeltaCombi);
                    Console.WriteLine("ΔTは{0},ΔFは{1}で評価用問題を解きます", BASE_ROLLING.DELTA_T, BASE_ROLLING.DELTA_F);
                    FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEST + (foldaNum + 1).ToString(), file.FOLDANAME_TESTPARTS, true);
                    simulator.SolProblem_NN();

                    if (BASE.FILE_MAX == 1)
                    {
                        searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                    }
                    else
                    {
                        searchResult = simulator.gcf.hostComputer.MainResult;
                        Sum_serchresult += searchResult;
                    }

                    if (BASE_NN.SA_serchmode)
                    {
                        BPWeight = (double[,,])BestBayesPara.Clone();
                        SaveBestWeight();
                        BestResult = searchResult;
                    }


                    //使用した問題を削除
                    UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
                    //***************探索状況の確認終了***************//
                    //使用した問題を削除
                    UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
                }

                searchResult = Sum_serchresult / totalDeltaCombi;
                Console.WriteLine();
                Console.WriteLine("評価用問題の平均納期遅れ時間は　{0}  でした", searchResult);
                //新しくファイルを作成しコピー
                FileSystem.CopyDirectory(file.FILENAME_NN_INFO + "Weight", file.FOLDANAME_NN_WEIGHT, true);
                Console.WriteLine("BestTrial{0}回目，TestBestResult：{1}，TeaBestResult：{2}", BestTrialNum, BestResult, TeaBestResult);
            }
        }




        public void Learn_SA_2EVA()  //NNの重みをSAで探索(2目的、第一目標を達成してから学習）
        {
            LayorMax = simulator.LayorMax;
            NNStructure = simulator.NNStructure;
            int unitNum2, BPTrialNum;
            int BestTrialNum = 0;
            double searchResult, searchResultGoal, currentResult, BestResult, TeaBestResult, Sum_serchresult;
            double searchResult2, currentResult2, BestResult2, TeaBestResult2;
            string NNInfoFileName = file.FILENAME_NN_INFO;
            double TMax = BASE.T_MAX;
            double N_MAX = BASE.NOISE_MAX;
            int totalDeltaCombi = BASE_NN.DELTA_T_RANGE.Length * BASE_NN.DELTA_F_RANGE.Length;
            int DeltaChangeCount;

            //大きい数を設定する．
            searchResult = 0;//第一評価関数
            searchResultGoal = BASE_NN.SA_FIRST_GOAL;
            searchResult2 = 0;//第二評価関数
            Sum_serchresult = 0;
            currentResult = double.MaxValue;
            currentResult2 = double.MaxValue;
            BestResult = double.MaxValue;
            BestResult2 = double.MaxValue;
            TeaBestResult = double.MaxValue;
            TeaBestResult2 = double.MaxValue;

            //ガントチャート表示なし
            simulator.CanDrawGantt = false;

            //最良の重み
            double[,,] BestBayesPara = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

            //NN構成を読み取る
            SetStructureOfNN();


            //*************************************************************************************************ここから学習

            if (BASE_NN.SA_serchmode)
            {

                //NNInfoのWeightディレクトリの初期化
                UTIL.ResetDirectory(NNInfoFileName + "Weight");

                //SAにおいて同一温度で何回探索するかを計算
                double Max_T = BASE.T_MAX;
                int ChangeCount = (int)(BASE.SA_SEARCH_NUM * Math.Log(BASE.CHANGE_RATE) / Math.Log(BASE.T_MIN / BASE.T_MAX));
                if (ChangeCount == 0)
                    ChangeCount = 1;
                Console.WriteLine("SA_SEARCH_NUM={0}, CHANGE_RATE={1}, T_MAX={2}, T_MIN={3}, ChangeCount={4}", BASE.SA_SEARCH_NUM, BASE.CHANGE_RATE, BASE.T_MAX, BASE.T_MIN, ChangeCount);


                //初期値を変えて学習開始
                for (BPTrialNum = 1; BPTrialNum <= BASE_NN.BP_TRIAL; BPTrialNum++)
                {
                    BASE.FILE_MAX = BASE_NN.TEA_FILE_MAX;
                    BASE.JOB_MAX = BASE_NN.TEA_JOB_MAX;
                    BASE.MACHINE_MAX = BASE_NN.TEA_MACHINE_MAX;
                    BASE.PROCESS_MAX = BASE_NN.TEA_MACHINE_MAX;
                    double SearBestResult = double.MaxValue;
                    double SearBestResult2 = double.MaxValue;
                    BASE.T_MAX = TMax;
                    BASE.NOISE_MAX = N_MAX;
                    fileWriter = new StreamWriter(file.FOLDANAME_NN_TEA_RESULT + "\\TransResult.dat", false, Encoding.GetEncoding("SHIFT_JIS"));
                    fileWriter.WriteLine("SA探索回数\t温度\tBestResult\tcurrentResult\tsearchResult");


                    //NNINfoのトライアル回数番目のディレクトリの初期化
                    UTIL.ResetDirectory(NNInfoFileName + "トライアル" + (BPTrialNum + 1) + "回目");

                    //探索の中で一番良い結果を出した重みのコピー
                    double[,,] SearBestBayesPara = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];
                    //悪い解を受理した後のベストな重み
                    double[,,] currnetBPWeight = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

                    //NN構成を読み取る
                    //SetStructureOfNN();

                    //初期重みの作成
                    switch (BASE_NN.INITIAL_WEIGHT_MODE)
                    {
                        case BASE_NN.FIXED:
                            ReadNNWeight();
                            rand = new Random(BPTrialNum);   //加えるノイズ作成の乱数の種の変更 
                            break;
                        case BASE_NN.RANDOM:
                            CreateWeightOfNN(BPTrialNum);  //初期重み変更のためのシード値　手動で行う場合は，ここのBPTrialNumを数値に変えればよい．
                            break;
                    }

                    //SAの探索開始
                    for (int searchNum = 1; searchNum <= BASE.SA_SEARCH_NUM; searchNum++)
                    {
                        //Console.WriteLine("searchNum={0}, ChangeCount={1}, 余り={2}", searchNum, ChangeCount, searchNum%ChangeCount);
                        //温度の調整
                        if ((searchNum != 1) && (searchNum % ChangeCount == 0))
                        {
                            BASE.T_MAX = BASE.T_MAX * BASE.CHANGE_RATE;  //ChangeCount回毎に温度を下げる
                        }

                        //×線形結合関数のとき，ノイズの大きさを初期値の0.1倍まで線形的に減少させる ＝> 試したがこれは良くない．
                        //if (BASE_NN.LINEAR_MODE == 1) BASE.NOISE_MAX = N_MAX * (1.0 - 0.9 * (double)(searchNum - 1) / BASE.SA_SEARCH_NUM);


                        Console.WriteLine("\n■■■ 初期値変更{0}回目，SA探索{1}回目  ノイズの最大値{2}　温度{3} In FMS_NNT", BPTrialNum, searchNum, BASE.NOISE_MAX, BASE.T_MAX);


                        //---------------訓練用問題のシミュレーション開始---------------//
                        //Console.WriteLine("---------------訓練用問題のシミュレーション開始---------------");
                        //訓練用問題に変更
                        FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEA, file.FOLDANAME_TESTPARTS, true);
                        BASE_SBH.SOLVE_NN_MODE = BASE.ON;
                        simulator.SetNNStructure();  //NNの構造の読み取り
                                                     //重みの格納
                        switch (BASE_NN.SOL_PROBLEM_MODE)
                        {
                            case BASE_NN.SELECT_JOB:
                                if (BASE_SBH.NN_SBH_MODE == BASE.ON) //シフティングボトルネック法の時
                                {
                                    BASE_SBH.NNweight = (double[,,])BPWeight.Clone();
                                }
                                else
                                {
                                    //重みの格納
                                    for (int LayorNum = 1; LayorNum < BASE_NN.LAYOR_MAX; LayorNum++)
                                    {
                                        for (int UnitNum = 0; UnitNum < BASE_NN.UNIT_MAX + 1; UnitNum++)
                                        {
                                            for (unitNum2 = 0; unitNum2 < BASE_NN.UNIT_MAX + 1; unitNum2++)
                                            {
                                                simulator.NNWeights[LayorNum, UnitNum, unitNum2] = BPWeight[LayorNum, UnitNum, unitNum2];
                                            }
                                        }
                                    }
                                }
                                break;

                            case BASE_NN.FUNCTION:
                                //重みの格納
                                BASE_NN.NNweight = (double[,,])BPWeight.Clone();
                                break;
                        }

                        if (!BASE_NN.DELTA_CHANGEMODE)
                        {
                            simulator.SolProblem_NN();
                            //***************訓練用問題のシミュレーション終了***************//
                            //Console.WriteLine("---------------訓練用問題のシミュレーション終了---------------");

                            //---------------探索状況の確認---------------//
                            switch (BASE_NN.SOL_PROBLEM_MODE)
                            {
                                case BASE_NN.SELECT_JOB:
                                    if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                                    {
                                        if (BASE.FILE_MAX == 1)
                                        {
                                            searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                                            searchResult2 = simulator.gcf.hostComputer.EvaFunctions[1];
                                        }
                                        else
                                        {
                                            searchResult = simulator.gcf.hostComputer.MainResult;
                                            searchResult2 = simulator.gcf.hostComputer.SubResult;
                                        }
                                    }
                                    else
                                    {
                                        if (BASE.FILE_MAX == 1)
                                        {
                                            searchResult = hostComputer.EvaFunctions[0];
                                            searchResult2 = simulator.gcf.hostComputer.EvaFunctions[1];
                                        }
                                        else
                                        {
                                            searchResult = hostComputer.MainResult;
                                            searchResult2 = simulator.gcf.hostComputer.SubResult;
                                        }
                                    }

                                    break;

                                case BASE_NN.FUNCTION:
                                    if (BASE.FILE_MAX == 1)
                                    {
                                        searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                                        searchResult2 = simulator.gcf.hostComputer.EvaFunctions[1];
                                    }
                                    else
                                    {
                                        searchResult = simulator.gcf.hostComputer.MainResult;
                                        searchResult2 = simulator.gcf.hostComputer.SubResult;
                                    }
                                    break;
                            }

                        }
                        else//ΔTとΔFを変えて学習する時
                        {
                            DeltaChangeCount = 0;
                            while (DeltaChangeCount != totalDeltaCombi)
                            {
                                UpdateDelta(DeltaChangeCount, totalDeltaCombi);
                                Console.WriteLine();
                                Console.WriteLine("ΔT = {0},ΔF={1}で解きます", BASE_ROLLING.DELTA_T, BASE_ROLLING.DELTA_F);
                                simulator.SolProblem_NN();
                                //***************訓練用問題のシミュレーション終了***************//
                                //Console.WriteLine("---------------訓練用問題のシミュレーション終了---------------");
                                //---------------探索状況の確認---------------//
                                switch (BASE_NN.SOL_PROBLEM_MODE)
                                {
                                    case BASE_NN.SELECT_JOB:
                                        if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                                        {
                                            if (BASE.FILE_MAX == 1)
                                            {
                                                searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                                            }
                                            else
                                            {
                                                searchResult = simulator.gcf.hostComputer.MainResult;
                                            }
                                        }
                                        else
                                        {
                                            if (BASE.FILE_MAX == 1)
                                            {
                                                searchResult = hostComputer.EvaFunctions[0];
                                            }
                                            else
                                            {
                                                searchResult = hostComputer.MainResult;
                                            }
                                        }

                                        break;

                                    case BASE_NN.FUNCTION:
                                        if (BASE.FILE_MAX == 1)
                                        {
                                            searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                                        }
                                        else
                                        {
                                            searchResult = simulator.gcf.hostComputer.MainResult;
                                            Sum_serchresult += searchResult;
                                        }

                                        DeltaChangeCount++;
                                        break;


                                }
                            }

                            searchResult = Sum_serchresult / totalDeltaCombi;
                            Sum_serchresult = 0;
                        }

                        if (searchResult > searchResultGoal)//第一評価関数が基準に達していない場合
                        {
                            //最小値が更新された場合のみ重みを保存
                            if (searchNum == 0 || searchResult < SearBestResult)
                            {
                                if (searchNum != 0) Console.WriteLine("{0} < {1} ◎ 解が改善し，ベストを更新しました．", searchResult, SearBestResult);
                                currentResult = searchResult;
                                SearBestBayesPara = (double[,,])BPWeight.Clone();
                                currnetBPWeight = (double[,,])BPWeight.Clone();
                                SearBestResult = searchResult;
                                FileSystem.CopyDirectory(file.FOLDANAME_RESULT, file.FOLDANAME_NN_TEA_RESULT, true);

                            }
                            else
                            {
                                if (searchResult <= currentResult)  //ノイズを加えた性能が改善した時
                                {
                                    Console.WriteLine("{0} <= {1}  ◎ 解が同点または改善しました．", searchResult, currentResult);
                                    currentResult = searchResult;
                                    currnetBPWeight = (double[,,])BPWeight.Clone();

                                }
                                else  //ノイズを加えたNNの性能が悪くなった時
                                {
                                    //悪い解の受け入れ確率P
                                    double P = Math.Exp(-(searchResult - currentResult) / BASE.T_MAX);
                                    double R = (double)rand.Next() / (double)int.MaxValue;
                                    if (R < P)
                                    {
                                        Console.WriteLine("{0} > {1} ○ 解は改善しませんでしたが受理します．", searchResult, currentResult);
                                        currnetBPWeight = (double[,,])BPWeight.Clone();
                                        currentResult = searchResult;

                                    }
                                    else
                                    {
                                        Console.WriteLine("{0} > {1} × 解は改善せず，受理しません．", searchResult, currentResult);
                                        BPWeight = (double[,,])currnetBPWeight.Clone();

                                    }
                                }
                            }
                        }
                        else//第一目標が達成できているとき
                        {
                            Console.WriteLine("第一目標が達成できています,{0}", searchResult);
                            //最小値が更新された場合のみ重みを保存
                            if (searchNum == 0 || searchResult2 < SearBestResult2)
                            {
                                if (searchNum != 0) Console.WriteLine("{0} < {1} ◎ 解が改善し，ベストを更新しました．", searchResult2, SearBestResult2);
                                currentResult = searchResult;
                                currentResult2 = searchResult2;
                                SearBestBayesPara = (double[,,])BPWeight.Clone();
                                currnetBPWeight = (double[,,])BPWeight.Clone();
                                SearBestResult = searchResult;
                                SearBestResult2 = searchResult2;
                                FileSystem.CopyDirectory(file.FOLDANAME_RESULT, file.FOLDANAME_NN_TEA_RESULT, true);

                            }
                            else
                            {
                                if (searchResult2 <= currentResult2)  //ノイズを加えた性能が改善した時
                                {
                                    Console.WriteLine("{0} <= {1}  ◎ 解が同点または改善しました．", searchResult2, currentResult2);
                                    currentResult = searchResult;
                                    currentResult2 = searchResult2;
                                    currnetBPWeight = (double[,,])BPWeight.Clone();

                                }
                                else  //ノイズを加えたNNの性能が悪くなった時
                                {
                                    //悪い解の受け入れ確率P
                                    double P = Math.Exp(-(searchResult2 - currentResult2) / BASE.T_MAX);
                                    double R = (double)rand.Next() / (double)int.MaxValue;
                                    if (R < P)
                                    {
                                        Console.WriteLine("{0} > {1} ○ 解は改善しませんでしたが受理します．", searchResult2, currentResult2);
                                        currnetBPWeight = (double[,,])BPWeight.Clone();
                                        currentResult = searchResult;
                                        currentResult2 = searchResult2;

                                    }
                                    else
                                    {
                                        Console.WriteLine("{0} > {1} × 解は改善せず，受理しません．", searchResult2, currentResult2);
                                        BPWeight = (double[,,])currnetBPWeight.Clone();

                                    }
                                }
                            }




                        }
                        //***************探索状況の確認終了***************//
                        fileWriter.WriteLine(searchNum + "\t" + BASE.T_MAX + "\t" + SearBestResult + "\t" + currentResult + "\t" + searchResult);
                        //Console.WriteLine("初期値変更{0}回目，SA探索{1}回目，温度{2} BestResult：{3}，currentResult：{4}，searchResult：{5}", BPTrialNum, searchNum, BASE.T_MAX, SearBestResult, currentResult, searchResult);
                        Console.WriteLine("\n★ BestResult = {0},{1}", SearBestResult, SearBestResult2);

                        //重みの更新
                        UpdateWeightBySA();


                    }//ある初期重みでの探索終了
                    fileWriter.Close();

                    if (TeaBestResult > SearBestResult) //初期重み変更して得られた最良重み保存
                    {
                        TeaBestResult = SearBestResult;
                        BestTrialNum = BPTrialNum;
                        BestBayesPara = (double[,,])SearBestBayesPara.Clone();
                    }

                    FileSystem.CopyDirectory(file.FOLDANAME_NN_TEA_RESULT, file.FOLDANAME_NN_TRIALRESULT + BPTrialNum.ToString(), true);
                    BPWeight = (double[,,])SearBestBayesPara.Clone();
                    SaveSearBestWeight(BPTrialNum);

                }//初期重み変更しての学習終了

                FileSystem.CopyDirectory(file.FOLDANAME_NN_TRIALRESULT + BestTrialNum.ToString(), file.FOLDANAME_NN_TEA_RESULT, true);
                //学習の進行状況を確認するためシミュレーション
                simulator.SetNNStructure();  //NNの構造の読み取り

                //重みの格納
                switch (BASE_NN.SOL_PROBLEM_MODE)
                {
                    case BASE_NN.SELECT_JOB:
                        if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                        {
                            BASE_SBH.NNweight = (double[,,])BestBayesPara.Clone();
                        }
                        else
                        {
                            //重みの格納
                            for (int LayorNum = 1; LayorNum < BASE_NN.LAYOR_MAX; LayorNum++)
                            {
                                for (int UnitNum = 0; UnitNum < BASE_NN.UNIT_MAX + 1; UnitNum++)
                                {
                                    for (unitNum2 = 0; unitNum2 < BASE_NN.UNIT_MAX + 1; unitNum2++)
                                    {
                                        simulator.NNWeights[LayorNum, UnitNum, unitNum2] = BestBayesPara[LayorNum, UnitNum, unitNum2];
                                    }
                                }
                            }
                        }
                        break;

                    case BASE_NN.FUNCTION:
                        //重みの格納
                        BASE_NN.NNweight = (double[,,])BestBayesPara.Clone();
                        break;
                }
            }
            //***************************************************************************学習終了


            if (!BASE_NN.DELTA_CHANGEMODE)
            {
                ///評価用問題を解く
                Console.WriteLine("\n\n評価用問題を解きます．");
                FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEST, file.FOLDANAME_TESTPARTS, true);
                BASE_SBH.SOLVE_NN_MODE = BASE.ON;
                BASE.FILE_MAX = BASE_NN.TEST_FILE_MAX;
                BASE.JOB_MAX = BASE_NN.TEST_JOB_MAX;
                BASE.MACHINE_MAX = BASE_NN.TEST_MACHINE_MAX;
                BASE.PROCESS_MAX = BASE_NN.TEST_MACHINE_MAX;
                BASE_ROLLING.ORIGINAL_JOB_MAX = BASE.JOB_MAX;

                if (!BASE_NN.SA_serchmode)
                {
                    ReadNNWeight();
                    BASE_NN.NNweight = (double[,,])BPWeight.Clone();
                }

                simulator.SolProblem_NN();
                switch (BASE_NN.SOL_PROBLEM_MODE)
                {
                    case BASE_NN.SELECT_JOB:
                        if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                        {
                            if (BASE.FILE_MAX == 1)
                            {
                                searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                            }
                            else
                            {
                                searchResult = simulator.gcf.hostComputer.MainResult;
                            }
                        }
                        else
                        {
                            if (BASE.FILE_MAX == 1)
                            {
                                searchResult = hostComputer.EvaFunctions[0];
                            }
                            else
                            {
                                searchResult = hostComputer.MainResult;
                            }
                        }

                        break;

                    case BASE_NN.FUNCTION:
                        if (BASE.FILE_MAX == 1)
                        {
                            searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                        }
                        else
                        {
                            searchResult = simulator.gcf.hostComputer.MainResult;
                        }
                        break;
                }
                BPWeight = (double[,,])BestBayesPara.Clone();
                SaveBestWeight();
                BestResult = searchResult;
                BestResult2 = searchResult2;

                //使用した問題を削除
                UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
                //***************探索状況の確認終了***************//
                //使用した問題を削除
                UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
                //新しくファイルを作成しコピー
                FileSystem.CopyDirectory(file.FILENAME_NN_INFO + "Weight", file.FOLDANAME_NN_WEIGHT, true);
                Console.WriteLine("BestTrial{0}回目，TestBestResult：{1}，TeaBestResult：{2}", BestTrialNum, BestResult, TeaBestResult);
            }
            else//問題によってΔTΔFを変えるとき
            {
                Console.WriteLine("\n\n評価用問題をΔTΔFを変えて解きます．");
                BASE_SBH.SOLVE_NN_MODE = BASE.ON;
                BASE.FILE_MAX = BASE_NN.TEST_FILE_MAX;
                BASE.JOB_MAX = BASE_NN.TEST_JOB_MAX;
                BASE.MACHINE_MAX = BASE_NN.TEST_MACHINE_MAX;
                BASE.PROCESS_MAX = BASE_NN.TEST_MACHINE_MAX;
                BASE_ROLLING.ORIGINAL_JOB_MAX = BASE.JOB_MAX;

                if (!BASE_NN.SA_serchmode)
                {
                    ReadNNWeight();
                    BASE_NN.NNweight = (double[,,])BPWeight.Clone();
                }

                for (int foldaNum = 0; foldaNum < totalDeltaCombi; foldaNum++)
                {
                    UpdateDelta(foldaNum, totalDeltaCombi);
                    Console.WriteLine("ΔTは{0},ΔFは{1}で評価用問題を解きます", BASE_ROLLING.DELTA_T, BASE_ROLLING.DELTA_F);
                    FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEST + (foldaNum + 1).ToString(), file.FOLDANAME_TESTPARTS, true);
                    simulator.SolProblem_NN();

                    if (BASE.FILE_MAX == 1)
                    {
                        searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                    }
                    else
                    {
                        searchResult = simulator.gcf.hostComputer.MainResult;
                        Sum_serchresult += searchResult;
                    }

                    if (BASE_NN.SA_serchmode)
                    {
                        BPWeight = (double[,,])BestBayesPara.Clone();
                        SaveBestWeight();
                        BestResult = searchResult;
                    }


                    //使用した問題を削除
                    UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
                    //***************探索状況の確認終了***************//
                    //使用した問題を削除
                    UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
                }

                searchResult = Sum_serchresult / totalDeltaCombi;
                Console.WriteLine();
                Console.WriteLine("評価用問題の平均納期遅れ時間は　{0}  でした", searchResult);
                //新しくファイルを作成しコピー
                FileSystem.CopyDirectory(file.FILENAME_NN_INFO + "Weight", file.FOLDANAME_NN_WEIGHT, true);
                Console.WriteLine("BestTrial{0}回目，TestBestResult：{1}，TeaBestResult：{2}", BestTrialNum, BestResult, TeaBestResult);
            }
        }


        public void Learn_SA_2LA()  //NNの重みをSAで探索(2目的二つの評価関数を線形結合して学習）
        {
            LayorMax = simulator.LayorMax;
            NNStructure = simulator.NNStructure;
            int unitNum2, BPTrialNum;
            int BestTrialNum = 0;
            double searchResult, searchResultGoal, currentResult, BestResult, TeaBestResult, LA_serchresult,evaWeight;
            double searchResult2, currentResult2, BestResult2, TeaBestResult2;
            string NNInfoFileName = file.FILENAME_NN_INFO;
            double TMax = BASE.T_MAX;
            double N_MAX = BASE.NOISE_MAX;
            int totalDeltaCombi = BASE_NN.DELTA_T_RANGE.Length * BASE_NN.DELTA_F_RANGE.Length;
            int DeltaChangeCount;
      

            //大きい数を設定する．
            searchResult = 0;//第一評価関数
            searchResultGoal = BASE_NN.SA_FIRST_GOAL;
            searchResult2 = 0;//第二評価関数
            LA_serchresult = 0;
            currentResult = double.MaxValue;
            currentResult2 = double.MaxValue;
            BestResult = double.MaxValue;
            BestResult2 = double.MaxValue;
            TeaBestResult = double.MaxValue;
            TeaBestResult2 = double.MaxValue;

            //評価関数の重み
            evaWeight = BASE_NN.NNT_SA_WEIGHT;

            //ガントチャート表示なし
            simulator.CanDrawGantt = false;

            //最良の重み
            double[,,] BestBayesPara = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

            //NN構成を読み取る
            SetStructureOfNN();


            //*************************************************************************************************ここから学習

            if (BASE_NN.SA_serchmode)
            {

                //NNInfoのWeightディレクトリの初期化
                UTIL.ResetDirectory(NNInfoFileName + "Weight");

                //SAにおいて同一温度で何回探索するかを計算
                double Max_T = BASE.T_MAX;
                int ChangeCount = (int)(BASE.SA_SEARCH_NUM * Math.Log(BASE.CHANGE_RATE) / Math.Log(BASE.T_MIN / BASE.T_MAX));
                if (ChangeCount == 0)
                    ChangeCount = 1;
                Console.WriteLine("SA_SEARCH_NUM={0}, CHANGE_RATE={1}, T_MAX={2}, T_MIN={3}, ChangeCount={4}", BASE.SA_SEARCH_NUM, BASE.CHANGE_RATE, BASE.T_MAX, BASE.T_MIN, ChangeCount);


                //初期値を変えて学習開始
                for (BPTrialNum = 1; BPTrialNum <= BASE_NN.BP_TRIAL; BPTrialNum++)
                {
                    BASE.FILE_MAX = BASE_NN.TEA_FILE_MAX;
                    BASE.JOB_MAX = BASE_NN.TEA_JOB_MAX;
                    BASE.MACHINE_MAX = BASE_NN.TEA_MACHINE_MAX;
                    BASE.PROCESS_MAX = BASE_NN.TEA_MACHINE_MAX;
                    double SearBestResult = double.MaxValue;
                    double SearBestResult_1 = double.MaxValue;
                    double SearBestResult_2 = double.MaxValue;
                    BASE.T_MAX = TMax;
                    BASE.NOISE_MAX = N_MAX;
                    fileWriter = new StreamWriter(file.FOLDANAME_NN_TEA_RESULT + "\\TransResult.dat", false, Encoding.GetEncoding("SHIFT_JIS"));
                    fileWriter.WriteLine("SA探索回数\t温度\tBestResult\tcurrentResult\tsearchResult");


                    //NNINfoのトライアル回数番目のディレクトリの初期化
                    UTIL.ResetDirectory(NNInfoFileName + "トライアル" + (BPTrialNum + 1) + "回目");

                    //探索の中で一番良い結果を出した重みのコピー
                    double[,,] SearBestBayesPara = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];
                    //悪い解を受理した後のベストな重み
                    double[,,] currnetBPWeight = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

                    //NN構成を読み取る
                    //SetStructureOfNN();

                    //初期重みの作成
                    switch (BASE_NN.INITIAL_WEIGHT_MODE)
                    {
                        case BASE_NN.FIXED:
                            ReadNNWeight();
                            rand = new Random(BPTrialNum);   //加えるノイズ作成の乱数の種の変更 
                            break;
                        case BASE_NN.RANDOM:
                            CreateWeightOfNN(BPTrialNum);  //初期重み変更のためのシード値　手動で行う場合は，ここのBPTrialNumを数値に変えればよい．
                            break;
                    }

                    //SAの探索開始
                    for (int searchNum = 1; searchNum <= BASE.SA_SEARCH_NUM; searchNum++)
                    {
                        //Console.WriteLine("searchNum={0}, ChangeCount={1}, 余り={2}", searchNum, ChangeCount, searchNum%ChangeCount);
                        //温度の調整
                        if ((searchNum != 1) && (searchNum % ChangeCount == 0))
                        {
                            BASE.T_MAX = BASE.T_MAX * BASE.CHANGE_RATE;  //ChangeCount回毎に温度を下げる
                        }

                        //×線形結合関数のとき，ノイズの大きさを初期値の0.1倍まで線形的に減少させる ＝> 試したがこれは良くない．
                        //if (BASE_NN.LINEAR_MODE == 1) BASE.NOISE_MAX = N_MAX * (1.0 - 0.9 * (double)(searchNum - 1) / BASE.SA_SEARCH_NUM);


                        Console.WriteLine("\n■■■ 初期値変更{0}回目，SA探索{1}回目  ノイズの最大値{2}　温度{3} In FMS_NNT", BPTrialNum, searchNum, BASE.NOISE_MAX, BASE.T_MAX);


                        //---------------訓練用問題のシミュレーション開始---------------//
                        //Console.WriteLine("---------------訓練用問題のシミュレーション開始---------------");
                        //訓練用問題に変更
                        FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEA, file.FOLDANAME_TESTPARTS, true);
                        BASE_SBH.SOLVE_NN_MODE = BASE.ON;
                        simulator.SetNNStructure();  //NNの構造の読み取り
                                                     //重みの格納
                        switch (BASE_NN.SOL_PROBLEM_MODE)
                        {
                            case BASE_NN.SELECT_JOB:
                                if (BASE_SBH.NN_SBH_MODE == BASE.ON) //シフティングボトルネック法の時
                                {
                                    BASE_SBH.NNweight = (double[,,])BPWeight.Clone();
                                }
                                else
                                {
                                    //重みの格納
                                    for (int LayorNum = 1; LayorNum < BASE_NN.LAYOR_MAX; LayorNum++)
                                    {
                                        for (int UnitNum = 0; UnitNum < BASE_NN.UNIT_MAX + 1; UnitNum++)
                                        {
                                            for (unitNum2 = 0; unitNum2 < BASE_NN.UNIT_MAX + 1; unitNum2++)
                                            {
                                                simulator.NNWeights[LayorNum, UnitNum, unitNum2] = BPWeight[LayorNum, UnitNum, unitNum2];
                                            }
                                        }
                                    }
                                }
                                break;

                            case BASE_NN.FUNCTION:
                                //重みの格納
                                BASE_NN.NNweight = (double[,,])BPWeight.Clone();
                                break;
                        }


                        simulator.SolProblem_NN();
                        //***************訓練用問題のシミュレーション終了***************//
                        //Console.WriteLine("---------------訓練用問題のシミュレーション終了---------------");

                        //---------------探索状況の確認---------------//
                        switch (BASE_NN.SOL_PROBLEM_MODE)
                        {
                            case BASE_NN.SELECT_JOB:
                                if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                                {
                                    if (BASE.FILE_MAX == 1)
                                    {
                                        searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                                        searchResult2 = simulator.gcf.hostComputer.EvaFunctions[1];
                                    }
                                    else
                                    {
                                        searchResult = simulator.gcf.hostComputer.MainResult;
                                        searchResult2 = simulator.gcf.hostComputer.SubResult;
                                    }
                                }
                                else
                                {
                                    if (BASE.FILE_MAX == 1)
                                    {
                                        searchResult = hostComputer.EvaFunctions[0];
                                        searchResult2 = simulator.gcf.hostComputer.EvaFunctions[1];
                                    }
                                    else
                                    {
                                        searchResult = hostComputer.MainResult;
                                        searchResult2 = simulator.gcf.hostComputer.SubResult;
                                    }
                                }

                                break;

                            case BASE_NN.FUNCTION:
                                if (BASE.FILE_MAX == 1)
                                {
                                    searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                                    searchResult2 = simulator.gcf.hostComputer.EvaFunctions[1];
                                }
                                else
                                {
                                    searchResult = simulator.gcf.hostComputer.MainResult;
                                    searchResult2 = simulator.gcf.hostComputer.SubResult;
                                }
                                break;
                        }

                        LA_serchresult = searchResult * evaWeight + searchResult2 * (1 - evaWeight);
                        Console.WriteLine("searchResult1={0},searchResult2={1},LA_searchresult ={2}",searchResult,searchResult2,LA_serchresult);


                        //最小値が更新された場合のみ重みを保存
                        if (searchNum == 0 || LA_serchresult < SearBestResult)
                        {
                            if (searchNum != 0) Console.WriteLine("{0} < {1} ◎ 解が改善し，ベストを更新しました.", LA_serchresult, SearBestResult);
                            currentResult = LA_serchresult;
                            SearBestBayesPara = (double[,,])BPWeight.Clone();
                            currnetBPWeight = (double[,,])BPWeight.Clone();
                            SearBestResult = LA_serchresult;
                            SearBestResult_1 = searchResult;
                            SearBestResult_2 = searchResult2;

                            FileSystem.CopyDirectory(file.FOLDANAME_RESULT, file.FOLDANAME_NN_TEA_RESULT, true);

                        }
                        else
                        {
                            if (LA_serchresult <= currentResult)  //ノイズを加えた性能が改善した時
                            {
                                Console.WriteLine("{0} <= {1}  ◎ 解が同点または改善しました．", LA_serchresult, currentResult);
                                currentResult = LA_serchresult;
                                currnetBPWeight = (double[,,])BPWeight.Clone();

                            }
                            else  //ノイズを加えたNNの性能が悪くなった時
                            {
                                //悪い解の受け入れ確率P
                                double P = Math.Exp(-(LA_serchresult - currentResult) / BASE.T_MAX);
                                double R = (double)rand.Next() / (double)int.MaxValue;
                                if (R < P)
                                {
                                    Console.WriteLine("{0} > {1} ○ 解は改善しませんでしたが受理します．", LA_serchresult, currentResult);
                                    currnetBPWeight = (double[,,])BPWeight.Clone();
                                    currentResult = LA_serchresult;

                                }
                                else
                                {
                                    Console.WriteLine("{0} > {1} × 解は改善せず，受理しません．", LA_serchresult, currentResult);
                                    BPWeight = (double[,,])currnetBPWeight.Clone();

                                }
                            }
                        }


                        //***************探索状況の確認終了***************//
                        fileWriter.WriteLine(searchNum + "\t" + BASE.T_MAX + "\t" + SearBestResult + "\t" + currentResult + "\t" + searchResult);
                        //Console.WriteLine("初期値変更{0}回目，SA探索{1}回目，温度{2} BestResult：{3}，currentResult：{4}，searchResult：{5}", BPTrialNum, searchNum, BASE.T_MAX, SearBestResult, currentResult, searchResult);
                        Console.WriteLine("\n★ BestResult = {0},{1},{2}", SearBestResult, SearBestResult_1,SearBestResult_2);

                        //重みの更新
                        UpdateWeightBySA();


                    }//ある初期重みでの探索終了
                    fileWriter.Close();

                    if (TeaBestResult > SearBestResult) //初期重み変更して得られた最良重み保存
                    {
                        TeaBestResult = SearBestResult;
                        BestTrialNum = BPTrialNum;
                        BestBayesPara = (double[,,])SearBestBayesPara.Clone();
                    }

                    FileSystem.CopyDirectory(file.FOLDANAME_NN_TEA_RESULT, file.FOLDANAME_NN_TRIALRESULT + BPTrialNum.ToString(), true);
                    BPWeight = (double[,,])SearBestBayesPara.Clone();
                    SaveSearBestWeight(BPTrialNum);

                }//初期重み変更しての学習終了

                FileSystem.CopyDirectory(file.FOLDANAME_NN_TRIALRESULT + BestTrialNum.ToString(), file.FOLDANAME_NN_TEA_RESULT, true);
                //学習の進行状況を確認するためシミュレーション
                simulator.SetNNStructure();  //NNの構造の読み取り

                //重みの格納
                switch (BASE_NN.SOL_PROBLEM_MODE)
                {
                    case BASE_NN.SELECT_JOB:
                        if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                        {
                            BASE_SBH.NNweight = (double[,,])BestBayesPara.Clone();
                        }
                        else
                        {
                            //重みの格納
                            for (int LayorNum = 1; LayorNum < BASE_NN.LAYOR_MAX; LayorNum++)
                            {
                                for (int UnitNum = 0; UnitNum < BASE_NN.UNIT_MAX + 1; UnitNum++)
                                {
                                    for (unitNum2 = 0; unitNum2 < BASE_NN.UNIT_MAX + 1; unitNum2++)
                                    {
                                        simulator.NNWeights[LayorNum, UnitNum, unitNum2] = BestBayesPara[LayorNum, UnitNum, unitNum2];
                                    }
                                }
                            }
                        }
                        break;

                    case BASE_NN.FUNCTION:
                        //重みの格納
                        BASE_NN.NNweight = (double[,,])BestBayesPara.Clone();
                        break;
                }
            }
            //***************************************************************************学習終了



            ///評価用問題を解く
            Console.WriteLine("\n\n評価用問題を解きます．");
            FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEST, file.FOLDANAME_TESTPARTS, true);
            BASE_SBH.SOLVE_NN_MODE = BASE.ON;
            BASE.FILE_MAX = BASE_NN.TEST_FILE_MAX;
            BASE.JOB_MAX = BASE_NN.TEST_JOB_MAX;
            BASE.MACHINE_MAX = BASE_NN.TEST_MACHINE_MAX;
            BASE.PROCESS_MAX = BASE_NN.TEST_MACHINE_MAX;
            BASE_ROLLING.ORIGINAL_JOB_MAX = BASE.JOB_MAX;

            if (!BASE_NN.SA_serchmode)
            {
                ReadNNWeight();
                BASE_NN.NNweight = (double[,,])BPWeight.Clone();
            }

            simulator.SolProblem_NN();
            switch (BASE_NN.SOL_PROBLEM_MODE)
            {
                case BASE_NN.SELECT_JOB:
                    if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                    {
                        if (BASE.FILE_MAX == 1)
                        {
                            searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                        }
                        else
                        {
                            searchResult = simulator.gcf.hostComputer.MainResult;
                        }
                    }
                    else
                    {
                        if (BASE.FILE_MAX == 1)
                        {
                            searchResult = hostComputer.EvaFunctions[0];
                        }
                        else
                        {
                            searchResult = hostComputer.MainResult;
                        }
                    }

                    break;

                case BASE_NN.FUNCTION:
                    if (BASE.FILE_MAX == 1)
                    {
                        searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                    }
                    else
                    {
                        searchResult = simulator.gcf.hostComputer.MainResult;
                    }
                    break;
            }
            BPWeight = (double[,,])BestBayesPara.Clone();
            SaveBestWeight();
            BestResult = searchResult;
            BestResult2 = searchResult2;

            //使用した問題を削除
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
            //***************探索状況の確認終了***************//
            //使用した問題を削除
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
            //新しくファイルを作成しコピー
            FileSystem.CopyDirectory(file.FILENAME_NN_INFO + "Weight", file.FOLDANAME_NN_WEIGHT, true);
            Console.WriteLine("BestTrial{0}回目，TestBestResult：{1}，TeaBestResult：{2}", BestTrialNum, BestResult, TeaBestResult);


        }




        /// <summary>
        /// NN重みデータの読取
        /// </summary>
        private void ReadNNWeight()
        {
            //重みファイルからNN実行に使う重みを読み込む
            double dummy;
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
                dummy = double.Parse(nextReader.NextRead());
            for (int uNum = 0; uNum < BASE_NN.INPUT_UNIT; uNum++)
                dummy = double.Parse(nextReader.NextRead());

            //白色化：固有値ベクトル
            for (int uNum = 0; uNum < BASE_NN.INPUT_UNIT; uNum++)
            {
                for (int uNum2 = 0; uNum2 < BASE_NN.INPUT_UNIT; uNum2++)
                {
                    dummy = double.Parse(nextReader.NextRead());
                }
            }

            //バッチノーマライゼーション：平均・分散（中間層と出力層のみ）
            for (int lNum = 1; lNum < LayorMax; lNum++)
            {
                for (int uNum = 0; uNum < NNStructure[lNum]; uNum++)
                {
                    dummy = double.Parse(nextReader.NextRead());
                }
            }
            for (int lNum = 1; lNum < LayorMax; lNum++)
            {
                for (int uNum = 0; uNum < NNStructure[lNum]; uNum++)
                {
                    dummy = double.Parse(nextReader.NextRead());
                }
            }

            //重みの格納（＋１していることに注意）
            for (int lNum = 1; lNum < LayorMax; lNum++)
            {
                for (int nUnitNum = 0; nUnitNum < NNStructure[lNum]; nUnitNum++)
                {
                    for (int wUnitNum = 0; wUnitNum < NNStructure[lNum - 1] + 1; wUnitNum++)
                    {
                        BPWeight[lNum, nUnitNum, wUnitNum] = double.Parse(nextReader.NextRead());
                    }
                }
            }

            //ファイルを閉じる
            fileReader.Close();
        }

        public void Learn_GA()
        {
            LayorMax = simulator.LayorMax;
            NNStructure = simulator.NNStructure;
            BASE_SBH.NNweight = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];
            int BPTrialNum;
            int BestTrialNum = 0;
            double Result, BestResult, TeaBestResult;
            string NNInfoFileName = file.FILENAME_NN_INFO;
            int geneNum = BASE_NN.INPUT_UNIT * (BASE_NN.INTERMIDIATE_UNIT + 1) + BASE_NN.INTERMIDIATE_UNIT * (BASE_NN.OUT_UNIT + 1);
            //大きい数を設定する．
            BestResult = double.MaxValue;
            TeaBestResult = 0;
            //ガントチャート表示なし
            simulator.CanDrawGantt = false;

            //NNInfoのWeightディレクトリの初期化
            UTIL.ResetDirectory(NNInfoFileName + "Weight");

            //初期値を変えて学習
            for (BPTrialNum = 0; BPTrialNum < BASE_NN.BP_TRIAL; BPTrialNum++)
            {
                //一番良い結果を出した重みのコピー
                double[,,] BestBayesPara = new double[BASE_NN.LAYOR_MAX + 1, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

                //NNINfoのトライアル回数番目のディレクトリの初期化
                UTIL.ResetDirectory(NNInfoFileName + "トライアル" + (BPTrialNum + 1) + "回目");

                //NN構成を読み取る
                SetStructureOfNN();

                //GAによる重みの探索
                //訓練用問題に変更
                FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEA, file.FOLDANAME_TESTPARTS, true);
                NOMAL_GA.MODE = NOMAL_GA.LEARNING;
                NOMAL_GA sbhga = new NOMAL_GA(BPTrialNum, this);
                sbhga.StartNomalGA(geneNum);
                TeaBestResult = sbhga.BestFitness1;
                Console.WriteLine("TeaBestResult：{0}", TeaBestResult);
                int i, j, k;
                int count = 0;
                //GAで探索した重みをセット
                for (i = 1; i < LayorMax; i++)
                {
                    for (j = 0; j < NNStructure[i]; j++)
                    {
                        for (k = 0; k < NNStructure[i - 1] + 1; k++)
                        {
                            BASE_SBH.NNweight[i, j, k] = sbhga.BestPriority[count];
                            count++;
                        }
                    }
                }
                ///評価用問題を解く
                int poplation = NOMAL_GA.POPULATION;
                int generation = NOMAL_GA.GENERATION;
                NOMAL_GA.POPULATION = 1;
                NOMAL_GA.GENERATION = 1;
                FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEST, file.FOLDANAME_TESTPARTS, true);
                BASE_SBH.SOLVE_NN_MODE = BASE.ON;
                simulator.SolProblem_NN();
                NOMAL_GA.POPULATION = poplation;
                NOMAL_GA.GENERATION = generation;

                if (BASE_SBH.NN_SBH_MODE == BASE.ON)
                {
                    if (BASE.FILE_MAX == 1)
                    {
                        Result = simulator.gcf.hostComputer.EvaFunctions[0];
                    }
                    else
                    {
                        Result = simulator.gcf.hostComputer.MainResult;
                    }
                }
                else
                {
                    if (BASE.FILE_MAX == 1)
                    {
                        Result = hostComputer.EvaFunctions[0];
                    }
                    else
                    {
                        Result = hostComputer.MainResult;
                    }
                }
                //最小値が更新される場合のみ重みを保存
                if (BPTrialNum == 0 || Result < BestResult)
                {
                    BPWeight = (double[,,])BASE_SBH.NNweight.Clone();
                    SaveBestWeight();
                    BestResult = Result;
                    BestTrialNum = BPTrialNum;
                }
                //使用した問題を削除
                UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
                //新しくファイルを作成しコピー
                DirectoryInfo NNInfoFolda = new DirectoryInfo(NNInfoFileName + "weight");
                foreach (FileInfo file in NNInfoFolda.GetFiles())
                {
                    file.MoveTo(NNInfoFileName + "トライアル" + (BPTrialNum + 1) + "回目" + "\\" + file.Name);
                }
            }
            //***************探索状況の確認終了***************//
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            Console.WriteLine("BestTrial{0}回目，TestBestResult：{1}，TeaBestResult：{2}", BestTrialNum, BestResult, TeaBestResult);
            //新しくファイルを作成しコピー
            string fromFileName = file.FILENAME_NN_INFO + "トライアル" + (BestTrialNum + 1) + "回目" + "\\" + "WeightOfNN.dat";
            string toFoldaName = file.FOLDANAME_NN_WEIGHT;
            UTIL.ResetDirectory(toFoldaName);
            File.Move(fromFileName, toFoldaName + "\\" + Path.GetFileName(fromFileName));
        }

        /// <summary>
        /// NN構造をセット
        /// </summary>
        public void SetStructureOfNN()
        {
            //層数のセット
            LayorMax = BASE_NN.LAYOR_MAX;

            //各層のユニット数のセット
            NNStructure = BASE_NN.NN_STRUCTURE;
        }

        /// <summary>
        /// NNTでの初期重み集団を作成
        /// </summary>
        /// <param name="BPTrialNum"></param>
        private void CreateWeightOfNN(int BPTrialNum)
        {
            int he_d;
            double WeightMax, he, WideUnitMax, he_num;
            rand = new Random(BPTrialNum);     //初期重み変更毎にシード値を変えてやる
            random_box_muller = new RandomBoxMuller(BPTrialNum);

            //重みを作成する
            for (int LayorNum = 1; LayorNum < LayorMax; LayorNum++)
            {
                for (int NarrowUnitNum = 0; NarrowUnitNum < NNStructure[LayorNum]; NarrowUnitNum++)
                {
                    //heの初期値を使用する場合のみ使用
                    WideUnitMax = (NNStructure[LayorNum - 1]);
                    he = (Math.Sqrt(6 / WideUnitMax)) * 10000;
                    he_d = (int)he;

                    //k = ？はすべてバイアス
                    for (int WideUnitNum = 0; WideUnitNum < NNStructure[LayorNum - 1] + 1; WideUnitNum++)
                    {
                        //一様乱数
                        if (BASE_NN.POPULATION_TYPE_BP == 1)
                        {
                            //乱数が奇数ならば正の数にする
                            if (rand.Next() % 2 == 1)
                            {
                                WeightMax = (double)(1.0 * BASE_NN.W_INIT);
                            }
                            //乱数が偶数ならば負の数にする
                            else
                            {
                                WeightMax = (double)(-1.0 * BASE_NN.W_INIT);
                            }

                            //重み＝WeightMax(-1.0～1.0)×(0～1.0)=-0.1～0.1
                            BPWeight[LayorNum, NarrowUnitNum, WideUnitNum] = WeightMax * (double)rand.Next() / ((double)int.MaxValue + 1);

                        }

                        //正規分布
                        else if (BASE_NN.POPULATION_TYPE_BP == 2)
                        {
                            BPWeight[LayorNum, NarrowUnitNum, WideUnitNum] = random_box_muller.next(BPTrialNum);

                        }

                        //heの初期値
                        else if (BASE_NN.POPULATION_TYPE_BP == 3)
                        {
                            he_num = rand.Next(-he_d, he_d);
                            BPWeight[LayorNum, NarrowUnitNum, WideUnitNum] = he_num / 10000;
                        }
                        else
                        {
                            Console.WriteLine("しっかりせい");
                        }
                    }
                }
            }

            if (BASE_NN.LINEAR_MODE == 1) //NNで線形関数を表現する場合．
            {
                Console.WriteLine("線形結合関数としての初期重みを設定します.");
                BPWeight[1, 0, 0] = 0.0; //出力ユニットバイアスを強制的に0
                BPWeight[1, 0, 1] = 1.0; //最初の入力情報から出力ユニットへの重みを強制的に1
            }
        }

        /// <summary>
        /// ニューラルネットワークシステム実行:各ユニットの出力値を計算
        /// </summary>
        /// <param name="num"></param>
        private void nn_run_2(int num)
        {
            TEA_SAMPLE s = MiniBatchList[num];
            TEA_SAMPLE_MAIN d = test_list[num];

            //各層の出力値の計算
            for (s.i = 1; s.i < LayorMax; s.i++)
            {
                for (s.NarrowUnitNum = 0; s.NarrowUnitNum < NNStructure[s.i]; s.NarrowUnitNum++)
                {
                    //i層j番ユニットの出力＝総和(i-1層k番ユニットの出力*i-1層j番ユニットとk番ユニット間の重み)+重み[i,j,0]（バイアス）
                    s.UnitInfo[s.i, s.NarrowUnitNum] = BPWeight[s.i, s.NarrowUnitNum, 0];

                    for (s.WideUnitNum = 0; s.WideUnitNum < NNStructure[s.i - 1]; s.WideUnitNum++)
                    {
                        s.UnitInfo[s.i, s.NarrowUnitNum] += s.UnitInfo[s.i - 1, s.WideUnitNum] * BPWeight[s.i, s.NarrowUnitNum, s.WideUnitNum + 1];
                    }
                    //活性化関数に入れる（retified_linear_functionで正規化線形関数を使用,logistic_funcでシグモイドを使用）,ただし出力は線形
                    if (s.i != LayorMax - 1)
                    {
                        s.UnitInfo[s.i, s.NarrowUnitNum] = UTIL.ReLUFunction(s.UnitInfo[s.i, s.NarrowUnitNum]);
                        //バッチノーマライゼーション
                        s.UnitInfo[s.i, s.NarrowUnitNum] =
                            (s.UnitInfo[s.i, s.NarrowUnitNum] - simulator.BatchNormalAve[s.i, s.NarrowUnitNum]) / simulator.BatchNormalDis[s.i, s.NarrowUnitNum];
                    }
                    if (s.i == LayorMax - 1)
                    {
                        s.UnitInfo[s.i, s.NarrowUnitNum] = UTIL.SigmoidFunction(s.UnitInfo[s.i, s.NarrowUnitNum]);
                        d.OutputValue[0] = s.UnitInfo[s.i, s.NarrowUnitNum];
                    }
                }
            }
            return;
        }

        /// <summary>
        /// ニューラルネットワークシステム実行:各ユニットの出力値を計算
        /// </summary>
        /// <param name="ElementNum"></param>
        /// <param name="LayorNum"></param>
        private void CalOutputValueOfElement(int ElementNum, int LayorNum)
        {
            //要素番号のデータを持つ変数を宣言
            TEA_SAMPLE TeaSample = MiniBatchList[ElementNum];

            //次の層ユニット情報＝Σ(重み×今の層ユニット情報)＋バイアス→活性化関数
            for (TeaSample.NarrowUnitNum = 0; TeaSample.NarrowUnitNum < NNStructure[LayorNum]; TeaSample.NarrowUnitNum++)
            {
                //ドロップアウト判定：0でなければドロップアウト
                if (DropOutUnit[LayorNum, TeaSample.NarrowUnitNum] == 0)
                {
                    //バイアスの代入
                    TeaSample.UnitInfo[LayorNum, TeaSample.NarrowUnitNum] = BPWeight[LayorNum, TeaSample.NarrowUnitNum, 0];

                    //バイアスは除いて（＋１して）ユニット情報を更新する（バイアスは上で代入済み）
                    for (TeaSample.WideUnitNum = 0; TeaSample.WideUnitNum < NNStructure[LayorNum - 1]; TeaSample.WideUnitNum++)
                    {
                        TeaSample.UnitInfo[LayorNum, TeaSample.NarrowUnitNum]
                            += TeaSample.UnitInfo[LayorNum - 1, TeaSample.WideUnitNum] * BPWeight[LayorNum, TeaSample.NarrowUnitNum, TeaSample.WideUnitNum + 1];
                    }

                    //出力層以外（中間層のみ），活性化関数に入れる．出力層のみシグモイド関数
                    if (LayorNum != LayorMax - 1)
                        TeaSample.UnitInfo[LayorNum, TeaSample.NarrowUnitNum] = UTIL.ReLUFunction(TeaSample.UnitInfo[LayorNum, TeaSample.NarrowUnitNum]);
                    if (LayorNum == LayorMax - 1)
                        TeaSample.UnitInfo[LayorNum, TeaSample.NarrowUnitNum] = UTIL.SigmoidFunction(TeaSample.UnitInfo[LayorNum, TeaSample.NarrowUnitNum]);
                }
                //ドロップアウト
                else
                {
                    TeaSample.UnitInfo[LayorNum, TeaSample.NarrowUnitNum] = 0;
                }
            }
        }

        /// <summary>
        /// 各ユニットのdeltaを計算する
        /// </summary>
        /// <param name="ElementNum"></param>
        private void CalDelta(int ElementNum)
        {
            TEA_SAMPLE TeaSample = MiniBatchList[ElementNum];

            //ここではδ＝出力値ー出力目標値としている．(δ[出力層，出力層ユニット])
            for (TeaSample.OutputUnitNum = 0; TeaSample.OutputUnitNum < NNStructure[LayorMax - 1]; TeaSample.OutputUnitNum++)
                TeaSample.Delta[LayorMax - 1, TeaSample.OutputUnitNum]
                    = TeaSample.UnitInfo[LayorMax - 1, TeaSample.OutputUnitNum] - TeaSample.TargetOutputValue[TeaSample.OutputUnitNum];

            //各層のδの計算
            for (TeaSample.LayorNum = LayorMax - 2; TeaSample.LayorNum > 0; TeaSample.LayorNum--)
            {
                //ドロップアウト判定
                if (DropOutUnit[TeaSample.LayorNum, TeaSample.NarrowUnitNum] == 0)
                {
                    for (TeaSample.WideUnitNum = 0; TeaSample.WideUnitNum < NNStructure[TeaSample.LayorNum]; TeaSample.WideUnitNum++)
                    {
                        //ReLの場合（正規化しているので負の値をとる可能性もある
                        if (TeaSample.UnitInfo[TeaSample.LayorNum, TeaSample.WideUnitNum] >= 0)
                        {
                            TeaSample.Delta[TeaSample.LayorNum, TeaSample.WideUnitNum] = 0;

                            for (TeaSample.NarrowUnitNum = 0; TeaSample.NarrowUnitNum < NNStructure[TeaSample.LayorNum + 1]; TeaSample.NarrowUnitNum++)
                            {
                                //ここではδ＝Σ次の層でのδ×それに関連する重みとしている．
                                TeaSample.Delta[TeaSample.LayorNum, TeaSample.WideUnitNum]
                                    += TeaSample.Delta[TeaSample.LayorNum + 1, TeaSample.NarrowUnitNum] * BPWeight[TeaSample.LayorNum + 1, TeaSample.NarrowUnitNum, TeaSample.WideUnitNum + 1];
                            }
                        }
                        else
                        {
                            TeaSample.Delta[TeaSample.LayorNum, TeaSample.WideUnitNum] = 0;
                        }
                    }
                }

                else
                {
                    TeaSample.Delta[TeaSample.LayorNum, TeaSample.WideUnitNum] = 0;
                }
            }
        }

        /// <summary>
        /// 各ユニット間に存在する誤差関数の勾配を計算する
        /// </summary>
        /// <param name="ElementNum"></param>
        private void CalGradient(int ElementNum)
        {
            TEA_SAMPLE TeaSample = MiniBatchList[ElementNum];

            //ユニット間の勾配を計算する
            for (TeaSample.LayorNum = 1; TeaSample.LayorNum < LayorMax; TeaSample.LayorNum++)
            {
                for (TeaSample.NarrowUnitNum = 0; TeaSample.NarrowUnitNum < NNStructure[TeaSample.LayorNum]; TeaSample.NarrowUnitNum++)
                {
                    //バイアスの勾配
                    TeaSample.Gradient[TeaSample.LayorNum, TeaSample.NarrowUnitNum, 0] = 1.0 * TeaSample.Delta[TeaSample.LayorNum, TeaSample.NarrowUnitNum];

                    for (TeaSample.WideUnitNum = 0; TeaSample.WideUnitNum < NNStructure[TeaSample.LayorNum - 1]; TeaSample.WideUnitNum++)
                    {
                        TeaSample.Gradient[TeaSample.LayorNum, TeaSample.NarrowUnitNum, TeaSample.WideUnitNum + 1]
                            = TeaSample.UnitInfo[TeaSample.LayorNum - 1, TeaSample.WideUnitNum] * TeaSample.Delta[TeaSample.LayorNum, TeaSample.NarrowUnitNum];
                    }
                }
            }
        }

        /// <summary>
        /// 現バッチにおける各勾配の平均を算出
        /// </summary>
        private void CalGradientAve()
        {
            for (int LayorNum = 1; LayorNum < LayorMax; LayorNum++)
            {
                for (int WideUnitNum = 0; WideUnitNum < NNStructure[LayorNum]; WideUnitNum++)
                {
                    for (int NarrowUnitNum = 0; NarrowUnitNum < NNStructure[LayorNum - 1] + 1; NarrowUnitNum++)
                    {
                        //バッチ内のすべての勾配の平均を計算
                        GradientAve[LayorNum, WideUnitNum, NarrowUnitNum] = MiniBatchList.Average(obj => obj.Gradient[LayorNum, WideUnitNum, NarrowUnitNum]);
                    }
                }
            }

        }

        /// <summary>
        /// 平均勾配を使用した重みの更新を行う(ベーシック）
        /// </summary>
        /// <param name="eps"></param>
        /// <param name="t"></param>
        private void UpdateWeight(double eps, int t)
        {
            int i, j, k;

            //ユニットの重みを更新する
            for (i = LayorMax - 1; i > 0; i--)
            {
                for (j = 0; j < NNStructure[i]; j++)
                {
                    for (k = 0; k < NNStructure[i - 1] + 1; k++)
                    {
                        BPWeight[i, j, k] = BPWeight[i, j, k] - eps * GradientAve[i, j, k];
                    }
                }
            }
        }

        /// <summary>
        /// 平均勾配を使用した重みの更新を行う(Adam）
        /// </summary>
        /// <param name="LearningRate"></param>
        /// <param name="t"></param>
        private void UpdateWeightByAdam(double LearningRate, int t)
        {

            double P1, P2, E;
            double MomentEstimateV, MomentEstimateM, DeltaWeight;

            //論文での推奨値（P1＝ρ1，P2＝ρ2，E=ε
            P1 = 0.9;
            P2 = 0.999;
            E = Math.Pow(10, -8);

            //ユニットの重みを更新する
            for (int LayorNum = 1; LayorNum < LayorMax; LayorNum++)
            {
                for (int NarrowUnitNum = 0; NarrowUnitNum < NNStructure[LayorNum]; NarrowUnitNum++)
                {
                    //ドロップアウトユニットであれば更新しない
                    if (DropOutUnit[LayorNum, NarrowUnitNum] == 0)
                    {
                        for (int WideUnitNum = 0; WideUnitNum < NNStructure[LayorNum - 1] + 1; WideUnitNum++)
                        {
                            //m_i,t＝P1×m_i,t-1＋(1-P1)×ΔE
                            //モーメントの推定値＝m_i,t/(1-(P1)^t)
                            MomentEstimateM = P1 * MoveAveM[LayorNum, NarrowUnitNum, WideUnitNum] + (1 - P1) * GradientAve[LayorNum, NarrowUnitNum, WideUnitNum];
                            MoveAveM[LayorNum, NarrowUnitNum, WideUnitNum] = MomentEstimateM;
                            MomentEstimateM = MomentEstimateM / (1 - Math.Pow(P1, t));

                            //v_i,t＝P2×v_i,t-1＋(1-P2)×(ΔE)^2
                            //モーメントの推定値＝v_i,t/(1-(P2)^t)
                            MomentEstimateV = P2 * MoveAveV[LayorNum, NarrowUnitNum, WideUnitNum] + (1 - P2) * Math.Pow(GradientAve[LayorNum, NarrowUnitNum, WideUnitNum], 2);
                            MoveAveV[LayorNum, NarrowUnitNum, WideUnitNum] = MomentEstimateV;
                            MomentEstimateV = MomentEstimateV / (1 - Math.Pow(P2, t));

                            //Δw＝-η×モーメント推定値m_i,t/√（モーメントの推定値v_i,t+E)
                            DeltaWeight = -LearningRate * MomentEstimateM / (Math.Sqrt(MomentEstimateV + E));

                            //RAMDA*BP_weight_data[i, j, k]:L1正則化
                            //BPWeight[LayorNum, NarrowUnitNum, WideUnitNum] 
                            //    = BPWeight[LayorNum, NarrowUnitNum, WideUnitNum] + DeltaWeight - LearningRate * FMS_NN.RAMDA * BPWeight[LayorNum, NarrowUnitNum, WideUnitNum];
                            BPWeight[LayorNum, NarrowUnitNum, WideUnitNum] = BPWeight[LayorNum, NarrowUnitNum, WideUnitNum] + DeltaWeight;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// SAによる重みの更新
        /// </summary>
        public void UpdateWeightBySA()
        {
            int i, j, k;
            //Console.WriteLine("ノイズの最大値={0}", BASE.NOISE_MAX);

            //ユニットの重みを更新する
            for (i = LayorMax - 1; i > 0; i--)
            {
                for (j = 0; j < NNStructure[i]; j++)
                {
                    for (k = 0; k < NNStructure[i - 1] + 1; k++)
                    {
                        if (BASE_NN.LINEAR_MODE == 1) //★★線形関数とする場合
                        {

                            Console.WriteLine("BPWeight[{0},{1},{2}]={3}", i, j, k, BPWeight[i, j, k]);
                            if (i == 1 && j == 0 && k == 0) BPWeight[i, j, k] = 0.0; //出力ユニットバイアスを強制的に0
                            else if (i == 1 && j == 0 && k == 1) BPWeight[i, j, k] = 1.0; //一番目の入力ユニットから出力ユニットへの重みを強制的に1

                            else  //その他の重みをSAで探索
                            {
                                int noiseMax = (int)(10000.0 * BASE.NOISE_MAX);
                                BPWeight[i, j, k] = BPWeight[i, j, k] + (double)rand.Next(-1 * noiseMax, noiseMax + 1) / 10000.0;
                            }
                        }
                        else //通常のNNの場合
                        {
                            //Console.WriteLine("通常NNです.");　//全ての重みをSAで探索．
                            int noiseMax = (int)(10000.0 * BASE.NOISE_MAX);
                            BPWeight[i, j, k] = BPWeight[i, j, k] + (double)rand.Next(-1 * noiseMax, noiseMax + 1) / 10000.0;
                        }

                    }
                }
            }
        }

        public void UpdateDelta(int serchnum, int totalCombinations)
        {
            // serchnum を全組み合わせの数で割った余りを取る
            int combinationIndex = serchnum % totalCombinations;

            // DELTA_T_NUM と DELTA_F_NUM を計算
            int DELTA_T_NUM = combinationIndex / BASE_NN.DELTA_F_RANGE.Length;
            int DELTA_F_NUM = combinationIndex % BASE_NN.DELTA_F_RANGE.Length;

            // 値を更新
            BASE_ROLLING.DELTA_T = BASE_NN.DELTA_T_RANGE[DELTA_T_NUM];
            BASE_ROLLING.DELTA_F = BASE_NN.DELTA_F_RANGE[DELTA_F_NUM];
        }

        /// <summary>
        /// すべての問題の誤差を出力する
        /// </summary>
        public void RecordErrorData()
        {
            string BPGosaResultFileName = file.FILENAME_NN_INFO_WEIGHT_GOSARESULT;
            fileWriter = new StreamWriter(BPGosaResultFileName, false, Encoding.GetEncoding("SHIFT_JIS"));

            //出力目標値
            MainTeaSampleList.ForEach(MainTeaSample =>
            {
                fileWriter.Write(MainTeaSample.TargetOutputValue[0] + "\t");
            });
            fileWriter.WriteLine();

            //実際の出力値
            MainTeaSampleList.ForEach(MainTeaSample =>
            {
                fileWriter.Write(MainTeaSample.OutputValue[0] + "\t");
            });
            fileWriter.WriteLine();

            fileWriter.Close();
        }

        /// <summary>
        /// 教師データを読み込む
        /// </summary>
        private void ReadTeaData()
        {
            int teaFileNum = 0, teaDataNum = 0;
            string BPTeaFileName;
            TEA_SAMPLE_MAIN MainTeaSample;

            BPTeaFileName = file.FILENAME_NN_BPTEA + teaFileNum + ".dat";

            //ファイルが存在する限り読み込む
            do
            {
                //教師データを開く
                fileReader = new StreamReader(BPTeaFileName, Encoding.GetEncoding("shift_jis"), true);
                nextReader = new FileNextReader(fileReader);

                //ファイルの末尾まで読みこむ
                while (fileReader.Peek() != -1)
                {
                    MainTeaSample = new TEA_SAMPLE_MAIN();//インスタンス生成

                    MainTeaSample.TeaFileNum = teaFileNum;//教師ファイル番号をセット

                    //入力情報の格納と保存
                    for (int inUnitNum = 0; inUnitNum < BASE_NN.INPUT_UNIT; inUnitNum++)
                    {
                        MainTeaSample.InputInfo[inUnitNum] = double.Parse(nextReader.NextRead());//入力情報の格納
                        MainTeaSample.SaveInputInfo[inUnitNum] = MainTeaSample.InputInfo[inUnitNum];//入力情報の保存
                    }

                    //出力目標値の格納
                    for (int outUnitNum = 0; outUnitNum < BASE_NN.OUT_UNIT; outUnitNum++)
                    {
                        MainTeaSample.TargetOutputValue[outUnitNum] = double.Parse(nextReader.NextRead());//出力目標値の格納
                    }

                    //教師データひとつひとつをリストに追加
                    MainTeaSampleList.Add(MainTeaSample);

                    //教師事例の個数はTEAファイルの行数
                    teaDataNum++;
                }

                fileReader.Close();

                //次のファイルに
                teaFileNum++;
                BPTeaFileName = file.FILENAME_NN_BPTEA + teaFileNum + ".dat";
            } while (File.Exists(BPTeaFileName));

            Console.WriteLine("総データ数は" + teaDataNum);
            return;
        }

        /// <summary>
        /// 全教師データから一定数のデータを抜き取りミニバッチとする
        /// </summary>
        /// <param name="MiniBatchNum"></param>
        private void MakeMiniBatch(int MiniBatchNum)
        {
            TEA_SAMPLE TeaSample;

            //batch番号一致教師データを抜き出す（クエリを実行），抜き出したデータをTmpMiniBatchListに追加する
            IEnumerable<TEA_SAMPLE_MAIN> MainTeaSampleElement = MainTeaSampleList.Where(obj => obj.BatchNum == MiniBatchNum);
            TmpMiniBatchList.AddRange(MainTeaSampleElement);

            //抜き出したバッチ番号一致教師データについて，TeaSample型リストのMiniBatchListに移動する．
            TmpMiniBatchList.ForEach(MainTeaSample =>
            {
                TeaSample = new TEA_SAMPLE();
                TeaSample.FileNum = MainTeaSample.TeaFileNum;
                TeaSample.BatchNum = MainTeaSample.BatchNum;

                for (int InUnitNum = 0; InUnitNum < BASE_NN.INPUT_UNIT; InUnitNum++)
                    TeaSample.UnitInfo[0, InUnitNum] = MainTeaSample.InputInfo[InUnitNum];

                for (int OutUnitNum = 0; OutUnitNum < BASE_NN.OUT_UNIT; OutUnitNum++)
                    TeaSample.TargetOutputValue[OutUnitNum] = MainTeaSample.TargetOutputValue[OutUnitNum];

                MiniBatchList.Add(TeaSample);
            });

            //移動用リストを削除する
            TmpMiniBatchList.Clear();

            //抜き出したデータは削除する
            MainTeaSampleList.RemoveAll(obj => obj.BatchNum == MiniBatchNum);
        }

        /// <summary>
        /// テストデータを計算用にリストに移動させる
        /// </summary>
        private void move_test_data()
        {
            int i;
            TEA_SAMPLE s;

            test_list.ForEach(d =>
            {
                s = new TEA_SAMPLE();

                s.FileNum = d.TeaFileNum;
                s.BatchNum = d.BatchNum;

                for (i = 0; i < BASE_NN.INPUT_UNIT; i++)
                    s.UnitInfo[0, i] = d.InputInfo[i];

                for (i = 0; i < BASE_NN.OUT_UNIT; i++)
                    s.TargetOutputValue[i] = d.TargetOutputValue[i];

                MiniBatchList.Add(s);
            });

        }

        /// <summary>
        /// NNから外すユニットを決定する．そのユニットの出力とそのユニットへの逆伝搬を0とする
        /// </summary>
        private void DropOut()
        {
            int LayorNum, UnitNum;
            double p;

            //隠すユニットの選定
            for (LayorNum = 0; LayorNum < LayorMax - 1; LayorNum++)
            {
                for (UnitNum = 0; UnitNum < NNStructure[LayorNum]; UnitNum++)
                {
                    //0:使用するユニット，1：使用しないユニット
                    DropOutUnit[LayorNum, UnitNum] = 0;
                    p = rand.Next(1, 10);
                    //dropout使用時のみ
                    if (BASE_NN.CAN_DROP_OUT == true)
                    {
                        //入力層は20％の確率で隠す
                        if (LayorNum == 0 && p > 8)
                        {
                            DropOutUnit[LayorNum, UnitNum] = 1;
                        }
                        //中間層は50％の確率で隠す
                        else if (LayorNum > 1 && p > 5)
                        {
                            DropOutUnit[LayorNum, UnitNum] = 1;
                        }
                    }

                }
            }
        }

        /// <summary>
        /// ミニバッチのデータをすべてMainTeaSampleListに返す
        /// </summary>
        private void RetrunMiniBatch()
        {
            TEA_SAMPLE_MAIN MainTeaSample;

            MiniBatchList.ForEach(TeaSample =>
            {
                MainTeaSample = new TEA_SAMPLE_MAIN();

                MainTeaSample.TeaFileNum = TeaSample.FileNum;
                MainTeaSample.BatchNum = TeaSample.BatchNum;

                for (int InUnitNum = 0; InUnitNum < BASE_NN.INPUT_UNIT; InUnitNum++)
                    MainTeaSample.InputInfo[InUnitNum] = TeaSample.UnitInfo[0, InUnitNum];

                for (int OutUnitNum = 0; OutUnitNum < BASE_NN.OUT_UNIT; OutUnitNum++)
                {
                    MainTeaSample.TargetOutputValue[OutUnitNum] = TeaSample.TargetOutputValue[OutUnitNum];
                    MainTeaSample.OutputValue[OutUnitNum] = TeaSample.UnitInfo[BASE_NN.LAYOR_MAX - 1, OutUnitNum];
                }

                MainTeaSampleList.Add(MainTeaSample);
            });

            MiniBatchList.Clear();
        }

        /// <summary>
        /// バッチごとの各ユニットの出力値を平均0分散１に正規化
        /// これをいれることで学習が効率よく進むといわれている
        /// layornumは１（中間層）
        /// </summary>
        /// <param name="LayorNum"></param>
        private void BatchNormalize(int LayorNum)
        {
            double[] Ave = new double[BASE_NN.UNIT_MAX];
            double[] Dis = new double[BASE_NN.UNIT_MAX];
            double[] SquareSum = new double[BASE_NN.UNIT_MAX];
            double e = Math.Pow(10, -10);
            double E = Math.Pow(10, -16);

            SquareSum[0] = 0;

            //３層NN構成の場合，中間層ユニット分，ループする（以下のコメントは３層で解説している）
            for (int UnitNum = 0; UnitNum < NNStructure[LayorNum]; UnitNum++)
            {
                //中間層の平均を算出
                Ave[UnitNum] = MiniBatchList.Average(obj => obj.UnitInfo[LayorNum, UnitNum]);

                //分子の部分（中間層のユニット値(Z)ー中間層ユニット値平均(U)）の算出，または出力層の出力値(Z)０
                MiniBatchList.ForEach(TeaSample =>
                {
                    TeaSample.UnitInfo[LayorNum, UnitNum] = TeaSample.UnitInfo[LayorNum, UnitNum] - Ave[UnitNum];
                });

                //分子の２乗合計を計算
                SquareSum[UnitNum] = MiniBatchList.Sum(obj => Math.Pow(obj.UnitInfo[LayorNum, UnitNum], 2));

                //分母を計算（（Σ(Z(出力値))-U(平均))^2/要素数+ε）
                Dis[UnitNum] = Math.Sqrt((SquareSum[UnitNum] + e) / MiniBatchList.Count());

                //正規化されたユニット情報を保存
                MiniBatchList.ForEach(TeaSample =>
                {
                    TeaSample.UnitInfo[LayorNum, UnitNum] = TeaSample.UnitInfo[LayorNum, UnitNum] / Dis[UnitNum];
                });

                //未学習問題用に平均分散を記録
                simulator.BatchNormalAve[LayorNum, UnitNum] += Ave[UnitNum];
                simulator.BatchNormalDis[LayorNum, UnitNum] += SquareSum[UnitNum] + E;
            }
        }

        /// <summary>
        /// NNTでの最良値を算出した重みを退避しておく
        /// </summary>
        public void SaveBestWeight()
        {
            string BestWeightFileName;

            BestWeightFileName = file.FILENAME_NN_INFO + "Weight\\WeightOfNN.dat";
            fileWriter = new StreamWriter(BestWeightFileName, false, Encoding.GetEncoding("SHIFT_JIS"));

            for (int LayorNum = 0; LayorNum < LayorMax; LayorNum++)
            {
                fileWriter.Write(NNStructure[LayorNum] + "\t");
            }
            fileWriter.WriteLine();

            //正規化処理で用いる各平均・分散（使っていない）
            for (int InUnitNum = 0; InUnitNum < BASE_NN.INPUT_UNIT; InUnitNum++)
                fileWriter.Write(simulator.NormalizationAve[InUnitNum] + "\t");
            fileWriter.WriteLine();
            for (int InUnitNum = 0; InUnitNum < BASE_NN.INPUT_UNIT; InUnitNum++)
                fileWriter.Write(simulator.NormalizationDis[InUnitNum] + "\t");
            fileWriter.WriteLine();

            //白色化：固有値ベクトル（使っていない）
            for (int InUnitNum = 0; InUnitNum < BASE_NN.INPUT_UNIT; InUnitNum++)
            {
                fileWriter.WriteLine();
                for (int InUnitNum2 = 0; InUnitNum2 < BASE_NN.INPUT_UNIT; InUnitNum2++)
                {
                    fileWriter.Write(simulator.ProperVector[InUnitNum, InUnitNum2] + "\t");
                }
            }

            //バッチノーマライゼーションにおける各出力の平均・分散
            for (int LayorNum = 1; LayorNum < LayorMax; LayorNum++)
            {
                fileWriter.WriteLine();

                for (int UnitNum = 0; UnitNum < NNStructure[LayorNum]; UnitNum++)
                {
                    fileWriter.Write(simulator.BatchNormalAve[LayorNum, UnitNum] + "\t");
                }
            }

            for (int LayorNum = 1; LayorNum < LayorMax; LayorNum++)
            {
                fileWriter.WriteLine();

                for (int UnitNum = 0; UnitNum < NNStructure[LayorNum]; UnitNum++)
                {
                    fileWriter.Write(simulator.BatchNormalDis[LayorNum, UnitNum] + "\t");
                }
            }

            //重み
            for (int LayorNum = 1; LayorNum < LayorMax; LayorNum++)
            {
                fileWriter.WriteLine();

                for (int NarrowUnitNum = 0; NarrowUnitNum < NNStructure[LayorNum]; NarrowUnitNum++)
                {
                    for (int WideUnitNum = 0; WideUnitNum < NNStructure[LayorNum - 1] + 1; WideUnitNum++)
                    {
                        if (WideUnitNum == NNStructure[LayorNum - 1])
                        {
                            fileWriter.WriteLine(BPWeight[LayorNum, NarrowUnitNum, WideUnitNum]);
                        }
                        else
                        {
                            fileWriter.Write(BPWeight[LayorNum, NarrowUnitNum, WideUnitNum] + "\t");
                        }
                    }
                }
            }
            fileWriter.Close();
        }

        /// <summary>
        /// 探索での最良値を算出した重みを退避しておく
        /// </summary>
        public void SaveSearBestWeight(int BPTrialNum)
        {
            string BestWeightFileName;

            BestWeightFileName = file.FOLDANAME_NN_TRIALRESULT + BPTrialNum.ToString() + "\\WeightOfNN.dat";
            fileWriter = new StreamWriter(BestWeightFileName, false, Encoding.GetEncoding("SHIFT_JIS"));

            for (int LayorNum = 0; LayorNum < LayorMax; LayorNum++)
            {
                fileWriter.Write(NNStructure[LayorNum] + "\t");
            }
            fileWriter.WriteLine();

            //正規化処理で用いる各平均・分散（使っていない）
            for (int InUnitNum = 0; InUnitNum < BASE_NN.INPUT_UNIT; InUnitNum++)
                fileWriter.Write(simulator.NormalizationAve[InUnitNum] + "\t");
            fileWriter.WriteLine();
            for (int InUnitNum = 0; InUnitNum < BASE_NN.INPUT_UNIT; InUnitNum++)
                fileWriter.Write(simulator.NormalizationDis[InUnitNum] + "\t");
            fileWriter.WriteLine();

            //白色化：固有値ベクトル（使っていない）
            for (int InUnitNum = 0; InUnitNum < BASE_NN.INPUT_UNIT; InUnitNum++)
            {
                fileWriter.WriteLine();
                for (int InUnitNum2 = 0; InUnitNum2 < BASE_NN.INPUT_UNIT; InUnitNum2++)
                {
                    fileWriter.Write(simulator.ProperVector[InUnitNum, InUnitNum2] + "\t");
                }
            }

            //バッチノーマライゼーションにおける各出力の平均・分散
            for (int LayorNum = 1; LayorNum < LayorMax; LayorNum++)
            {
                fileWriter.WriteLine();

                for (int UnitNum = 0; UnitNum < NNStructure[LayorNum]; UnitNum++)
                {
                    fileWriter.Write(simulator.BatchNormalAve[LayorNum, UnitNum] + "\t");
                }
            }

            for (int LayorNum = 1; LayorNum < LayorMax; LayorNum++)
            {
                fileWriter.WriteLine();

                for (int UnitNum = 0; UnitNum < NNStructure[LayorNum]; UnitNum++)
                {
                    fileWriter.Write(simulator.BatchNormalDis[LayorNum, UnitNum] + "\t");
                }
            }

            //重み
            for (int LayorNum = 1; LayorNum < LayorMax; LayorNum++)
            {
                fileWriter.WriteLine();

                for (int NarrowUnitNum = 0; NarrowUnitNum < NNStructure[LayorNum]; NarrowUnitNum++)
                {
                    for (int WideUnitNum = 0; WideUnitNum < NNStructure[LayorNum - 1] + 1; WideUnitNum++)
                    {
                        if (WideUnitNum == NNStructure[LayorNum - 1])
                        {
                            fileWriter.WriteLine(BPWeight[LayorNum, NarrowUnitNum, WideUnitNum]);
                        }
                        else
                        {
                            fileWriter.Write(BPWeight[LayorNum, NarrowUnitNum, WideUnitNum] + "\t");
                        }
                    }
                }
            }
            fileWriter.Close();
        }
        /// <summary>
        /// ベストな教師データの選択
        /// </summary>
        public void IntegrateTeaData()
        {
            int[] bestIntegrateions;

            //一問一問比較を行い，結果が良くなるものを保存する
            bestIntegrateions = ReadResult();

            //結果ファイルと教師データ統合ファイルをリセットしておく
            UTIL.ResetDirectory(file.FOLDANAME_NN_BPTEA);
            UTIL.ResetDirectory(file.FOLDANAME_RESULT);

            //教師データと結果ファイルの書き出し
            RecordIntegratedResult();
            RecordIntegratedTeaData(bestIntegrateions);
        }

        /// <summary>
        /// 一問一問比較を行い，結果が良くなるものを保存する
        /// </summary>
        /// <param name="integrateNum"></param>
        public int[] ReadResult()
        {
            int[] bestIntegrateions = new int[BASE_NN.EACH_FILE_TEA_NUM];
            double[] bestResults = new double[BASE_NN.EACH_FILE_TEA_NUM];
            double[] evaFunc = new double[SCHEDULING_GA.FUNC_MAX];

            for (int integrationNum = 0; integrationNum < BASE_NN.INTEGRATE_MAX; integrationNum++)
            {
                // 結果ファイルを開く
                fileReader = new StreamReader(file.FILENAME_NN_INTEGRATE_RESULT + integrationNum + "\\" + "Result.dat", Encoding.GetEncoding("Shift_JIS"));
                nextReader = new FileNextReader(fileReader);

                Results[integrationNum] = new RESULT();

                //１行目は評価値の名前を出力しているので読み飛ばす
                fileReader.ReadLine();

                //ファイル数分だけ結果を読取比較する
                for (int fNum = 0; fNum < BASE_NN.EACH_FILE_TEA_NUM; fNum++)
                {
                    //結果の読取
                    Results[integrationNum].AveLeadTimesDA[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].AveLeadTimesCDA[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].AveLeadTimesCS[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].MakeSpans[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].AveUtilizations[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].TardyJobNums[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].AveFlowTimes[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].MaxFlowTimes[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].AveTardinessTimes[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].TotalTardinessTimes[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].MaxTardinessTimes[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].AveDueDateShifts[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].MaxDueDateShifts[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].AveDuePenaltyCosts[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].TotalDuePenaltyCosts[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].MaxDuePenaltyCosts[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].F_EarillinessCosts[fNum] = double.Parse(nextReader.NextRead());
                    Results[integrationNum].T_EarillinessCosts[fNum] = double.Parse(nextReader.NextRead());

                    //比較したい結果のみ別で保存する
                    TargetResults[fNum] = UTIL.SetEvaFunctions(Results[integrationNum], evaFunc, fNum);

                    //最初でなければ比較を行い，ベストな結果とベストな教師データ番号を保存
                    if (integrationNum != 0 && TargetResults[fNum] < bestResults[fNum])
                    {
                        bestResults[fNum] = TargetResults[fNum];
                        bestIntegrateions[fNum] = integrationNum;
                        Result.AveLeadTimesDA[fNum] = Results[integrationNum].AveLeadTimesDA[fNum];
                        Result.AveLeadTimesCDA[fNum] = Results[integrationNum].AveLeadTimesCDA[fNum];
                        Result.AveLeadTimesCS[fNum] = Results[integrationNum].AveLeadTimesCS[fNum];
                        Result.AveUtilizations[fNum] = Results[integrationNum].AveUtilizations[fNum];
                        Result.MakeSpans[fNum] = Results[integrationNum].MakeSpans[fNum];
                        Result.TardyJobNums[fNum] = Results[integrationNum].TardyJobNums[fNum];
                        Result.AveFlowTimes[fNum] = Results[integrationNum].AveFlowTimes[fNum];
                        Result.MaxFlowTimes[fNum] = Results[integrationNum].MaxFlowTimes[fNum];
                        Result.AveTardinessTimes[fNum] = Results[integrationNum].AveTardinessTimes[fNum];
                        Result.TotalTardinessTimes[fNum] = Results[integrationNum].TotalTardinessTimes[fNum];
                        Result.MaxTardinessTimes[fNum] = Results[integrationNum].MaxTardinessTimes[fNum];
                        Result.AveDueDateShifts[fNum] = Results[integrationNum].AveDueDateShifts[fNum];
                        Result.MaxDueDateShifts[fNum] = Results[integrationNum].MaxDueDateShifts[fNum];
                        Result.AveDuePenaltyCosts[fNum] = Results[integrationNum].AveDuePenaltyCosts[fNum];
                        Result.TotalDuePenaltyCosts[fNum] = Results[integrationNum].TotalDuePenaltyCosts[fNum];
                        Result.MaxDuePenaltyCosts[fNum] = Results[integrationNum].MaxDuePenaltyCosts[fNum];
                        Result.F_EarillinessCosts[fNum] = Results[integrationNum].F_EarillinessCosts[fNum];
                        Result.T_EarillinessCosts[fNum] = Results[integrationNum].T_EarillinessCosts[fNum];
                    }
                }

                //最初であればそれを初期値として後で変更を加えていく
                if (integrationNum == 0)
                {
                    bestResults = TargetResults.ToArray();
                    Result = Results[0];
                }
                fileReader.Close();
            }

            MainResult = bestResults.Average();

            return bestIntegrateions;
        }

        /// <summary>
        /// 統合した結果ファイルを記録
        /// </summary>
        private void RecordIntegratedResult()
        {
            fileWriter = new StreamWriter(file.FILENAME_RESULT, false, System.Text.Encoding.GetEncoding("SHIFT_JIS"));

            //まずは上に評価関数を書いてあげる
            UTIL.RecordEvaName(fileWriter);

            //一問一問の結果を出力する
            UTIL.RecordResultOfEachFile(fileWriter, Result);

            //全問の平均した結果を出力する
            UTIL.RecordResultOfAveResult(fileWriter, Result);

            //ファイルを閉じる
            fileWriter.Close();
        }

        /// <summary>
        /// 統合したデータを記録
        /// </summary>
        /// <param name="bests"></param>
        private void RecordIntegratedTeaData(int[] bests)
        {
            for (int fNum = 0; fNum < BASE_NN.EACH_FILE_TEA_NUM; fNum++)
            {
                File.Copy(file.FOLDANAME_NN_INTEGRATE_BPTEA + bests[fNum] + "\\Tea" + fNum + ".dat", file.FILENAME_NN_BPTEA + fNum + ".dat");
            }
        }
    }

    public class TEA_SAMPLE     //教師データに対する出力，勾配，δの管理
    {
        //教師ファイル番号
        public int FileNum { get; set; }

        //教師データのバッチ番号
        public int BatchNum { get; set; }

        //入力データ列
        public double[] InputInfo = new double[BASE_NN.UNIT_MAX];

        //出力データ配列
        public double[,] UnitInfo = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX + 1];

        //誤差データ配列
        public double[,] Delta = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX + 1];

        //勾配データ配列
        public double[,,] Gradient = new double[BASE_NN.LAYOR_MAX, BASE_NN.UNIT_MAX + 1, BASE_NN.UNIT_MAX + 1];

        //出力目標値
        //public double target { get; set; }

        //出力目標値
        public double[] TargetOutputValue = new double[BASE_NN.OUT_UNIT];

        //カウンター:並列処理用
        public int i { get; set; }
        public int NarrowUnitNum { get; set; }
        public int WideUnitNum { get; set; }
        public int InputUnitNum { get; set; }
        public int IntermediateUnitNum { get; set; }
        public int OutputUnitNum { get; set; }
        public int LayorNum { get; set; }

    }

    public class TEA_SAMPLE_MAIN     //教師データに対する出力，勾配，δの管理
    {
        //データセット番号
        public int BestIntegrateNum { get; set; }

        //教師ファイル番号
        public int TeaFileNum { get; set; }

        //教師データのバッチ番号
        public int BatchNum { get; set; }

        //入力データ列
        public double[] InputInfo = new double[BASE_NN.INPUT_UNIT];

        //入力データ列
        public double[] SaveInputInfo = new double[BASE_NN.INPUT_UNIT];

        //出力値
        public double[] OutputValue = new double[BASE_NN.OUT_UNIT];

        //出力目標値
        public double[] TargetOutputValue = new double[BASE_NN.OUT_UNIT];

    }



}