using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using Microsoft.VisualBasic.FileIO;
using System;

namespace fms
{
    public class NN_FUNC : LAN
    {
        //保存用
        private TimeSpan[,] SaveTimeSpans = new TimeSpan[BASE_NNFUNC.UPDATE_MAX, 4];
        private TimeSpan AutoCalTime;
        public static double[,] SaveResults = new double[BASE_NNFUNC.UPDATE_MAX, 4];

        //計算時間測定用
        Stopwatch stopWatchAuto = new Stopwatch();
        Stopwatch stopWatchSeparate = new Stopwatch();

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="form"></param>
        public NN_FUNC(GANTT_FORM form) : base(form) { }

        /// <summary>
        /// 自動で繰返し
        /// </summary>
        public void AutoNNStart()
        {
            /********AutoNNで使用するディレクトリのリセット************/
            ResetDirectoryAutoNN();
            /********************************************************/

            /********計算時間の測定を開始する************/
            UTIL.RestartCalTime(stopWatchAuto);
            /********************************************/

            //教師事例作成と学習を任意の数だけ繰り返す
            for (int updateNum = 0; updateNum < BASE_NNFUNC.UPDATE_MAX; updateNum++)
            {
                /********教師事例作成スタート************/
                //計算時間の測定を開始する
                UTIL.RestartCalTime(stopWatchSeparate);

                //最適化を行う
                CreateTeaData(updateNum);

                //教師データの統合を行う
                IntegrateTeaData(updateNum);

                //計算時間の測定を終了する
                SaveTimeSpans[updateNum, 0] = UTIL.ReturnStopCalTime(stopWatchSeparate);
                /****************************************/

                /********BPによる学習スタート************/
                //計算時間の測定を開始する
                UTIL.RestartCalTime(stopWatchSeparate);

                //学習を行う
                StartLearn(updateNum);

                //計算時間の測定を終了する
                SaveTimeSpans[updateNum, 1] = UTIL.ReturnStopCalTime(stopWatchSeparate);
                /****************************************/

                /********評価用問題１スタート************/
                //計算時間の測定を開始する
                UTIL.RestartCalTime(stopWatchSeparate);

                //問題を解く
                SolEva(updateNum, 1);

                //評価用問題１を解く
                MoveSaveFolda(BASE_NNFUNC.EVA1_MODE, updateNum);

                //計算時間の測定を終了する
                SaveTimeSpans[updateNum, 2] = UTIL.ReturnStopCalTime(stopWatchSeparate);
                /****************************************/

                /********評価用問題２スタート************/
                //計算時間の測定を開始する
                UTIL.RestartCalTime(stopWatchSeparate);

                //問題を解く
                SolEva(updateNum, 2);

                //評価用問題２を解く
                MoveSaveFolda(BASE_NNFUNC.EVA2_MODE, updateNum);

                //計算時間の測定を終了する
                SaveTimeSpans[updateNum, 3] = UTIL.ReturnStopCalTime(stopWatchSeparate);
                /****************************************/
            }

            /********計算時間の測定を終了する************/
            AutoCalTime = UTIL.ReturnStopCalTime(stopWatchAuto);
            /********************************************/

            /********結果出力スタート************/
            //結果を保存する
            RecordResults();

            //計算時間を保存する
            RecordCaltime();
            /************************************/
        }

        /// <summary>
        /// AutoNNで使用するディレクトリのリセット
        /// </summary>
        private void ResetDirectoryAutoNN()
        {
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
            UTIL.ResetDirectory(file.FOLDANAME_SAVE_ZEMI);
            UTIL.ResetDirectory(file.FOLDANAME_NN_INTEGRATE_BPTEA + "0");
            UTIL.ResetDirectory(file.FOLDANAME_NN_INTEGRATE_BPTEA + "1");
        }

        /// <summary>
        /// 教師データ関連を作る
        /// </summary>
        /// <param name="updateNum"></param>
        private void CreateTeaData(int updateNum)
        {
            //どのフォルダに移動させるのか設定
            int integrateMode;
            if (updateNum == 0)
            {
                integrateMode = BASE_NNFUNC.INTEGRATED_FOLDA;
            }
            else
            {
                integrateMode = BASE_NNFUNC.INTEGRATE_FOLDA;
            }

            //教師事例が存在しているならば
            if (BASE_NNFUNC.TEA_DATA_EXIST && updateNum == 0)
            {
                //確認を行う
                UTIL.Confirm("NN>BPteaとPriority>Resultに格納する必要があります．");

                //教師データ統合フォルダに教師データと結果を移動させる
                MoveIntegrate(integrateMode);
            }

            //存在していないならばGAをスタートする
            else
            {
                //個体数や世代数，ファイル数やジョブ数も設定
                SettingProblem(BASE_NNFUNC.TEA_MODE, updateNum);

                //問題を解き始める
                Start(BASE_NNFUNC.TEA_MODE);

                //教師データ統合フォルダに教師データと結果を移動させる
                MoveIntegrate(integrateMode);

                //使用した問題を削除
                UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);

                //結果を保存
                SaveResults[updateNum, 0] = gcf.ga.hostComputer.MainResult;
            }
        }

        /// <summary>
        /// 教師事例の統合を行う
        /// </summary>
        /// <param name="updateNum"></param>
        private void IntegrateTeaData(int updateNum)
        {
            //最初は教師事例の統合を行うことが出来ない．
            if (updateNum != 0)
            {
                //教師データ統合を行う準備
                SettingProblem(BASE_NNFUNC.INTEGRATE_MODE, updateNum);

                //教師事例の統合を行う
                Start(BASE_NNFUNC.INTEGRATE_MODE);

                //次の教師事例統合のために統合データをIntegrateフォルダの0に保存する
                MoveIntegrate(0);

                //結果を保存
                SaveResults[updateNum, 0] = gcf.nnt.MainResult;
            }

            //データを保存フォルダに移動する
            MoveSaveFolda(BASE_NNFUNC.TEA_MODE, updateNum);
        }

        /// <summary>
        /// BPによる学習をスタート
        /// </summary>
        /// <param name="updateNum"></param>
        private void StartLearn(int updateNum)
        {
            //学習を行う準備
            SettingProblem(BASE_NNFUNC.LEARN_MODE, updateNum);

            //学習を行う
            Start(BASE_NNFUNC.LEARN_MODE);

            //bestな初期重みを選択する
            int bestTrial = CalBestBPTraialNum(updateNum);

            //最も性能が高い初期重みファイルを保存
            MoveWeightFile(bestTrial);

            //データを保存フォルダに移動する
            MoveSaveFolda(BASE_NNFUNC.LEARN_MODE, updateNum, bestTrial);

            //使用した問題を削除
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
        }

        /// <summary>
        /// 評価用問題を解く
        /// </summary>
        /// <param name="updateNum"></param>
        /// <param name="evaMode"></param>
        private void SolEva(int updateNum, int evaMode)
        {
            switch (evaMode)
            {
                case 1:
                    //評価用問題１を解く準備
                    SettingProblem(BASE_NNFUNC.EVA1_MODE, updateNum);

                    //評価用問題１を解く
                    Start(BASE_NNFUNC.EVA1_MODE);

                    //結果を保存
                    SaveResults[updateNum, 2] = gcf.simulator.hostComputer.MainResult;
                    break;

                case 2:
                    //評価用問題１を解く準備
                    SettingProblem(BASE_NNFUNC.EVA2_MODE, updateNum);

                    //評価用問題１を解く
                    Start(BASE_NNFUNC.EVA2_MODE);

                    //結果を保存
                    SaveResults[updateNum, 3] = gcf.simulator.hostComputer.MainResult;
                    break;
            }

            //使用した問題を削除
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
        }

        /// <summary>
        /// 教師データ統合フォルダに教師データと結果を移動させる
        /// </summary>
        private void MoveIntegrate(int integrateMode)
        {
            switch (integrateMode)
            {
                //０に保存（教師データ統合後，または更新０回目）
                case BASE_NNFUNC.INTEGRATED_FOLDA:
                    FileSystem.CopyDirectory(file.FOLDANAME_NN_BPTEA, file.FOLDANAME_NN_INTEGRATE_BPTEA + 0, true);
                    File.Copy(file.FILENAME_RESULT, file.FILENAME_NN_INTEGRATE_RESULT + 0 + "\\Result.dat", true);
                    break;

                //GA解き終わった後は１に保存
                case BASE_NNFUNC.INTEGRATE_FOLDA:
                    FileSystem.CopyDirectory(file.FOLDANAME_NN_BPTEA, file.FOLDANAME_NN_INTEGRATE_BPTEA + 1, true);
                    File.Copy(file.FILENAME_RESULT, file.FILENAME_NN_INTEGRATE_RESULT + 1 + "\\Result.dat", true);
                    break;
            }
        }

        /// <summary>
        /// ベストのBPトライアル
        /// </summary>
        /// <returns></returns>
        private int CalBestBPTraialNum(int updateNum)
        {
            double testResult;
            double bestResult = double.MaxValue;
            int besTrialNum = 0;

            //ファイルを読取り，最も性能が高くなった初期重みを読取る
            FileNextReader nextReader;
            StreamReader fileReader;
            for (int trialNum = 1; trialNum <= BASE_NN.BP_TRIAL; trialNum++)
            {
                //ファイルの読取
                fileReader = new StreamReader(file.FILENAME_NN_INFO + "トライアル" + trialNum + "回目\\" + "EpochResult.dat");
                nextReader = new FileNextReader(fileReader);

                while (fileReader.Peek() != -1)
                {
                    //関係ないところは飛ばす
                    for (int pass = 0; pass < 3; pass++)
                    {
                        nextReader.NextRead();
                    }

                    //テスト問題の結果
                    testResult = double.Parse(nextReader.NextRead());

                    if (testResult < bestResult)
                    {
                        bestResult = testResult;
                        besTrialNum = trialNum;
                    }
                }
            }

            //保存用
            SaveResults[updateNum, 1] = bestResult;
            return besTrialNum;
        }

        /// <summary>
        /// 最も性能が高い初期重みファイルを保存
        /// </summary>
        private void MoveWeightFile(int bestBPTrialNum)
        {
            string fromFileName = file.FILENAME_NN_INFO + "トライアル" + bestBPTrialNum + "回目" + "\\" + "WeightOfNN.dat";
            string toFoldaName = file.FOLDANAME_NN_WEIGHT;
            UTIL.ResetDirectory(toFoldaName);
            File.Move(fromFileName, toFoldaName + "\\" + Path.GetFileName(fromFileName));
        }

        /// <summary>
        /// 問題を解く前に設定することがあるならば設定
        /// </summary>
        /// <param name="mode"></param>
        private void SettingProblem(int mode, int updateNum)
        {
            switch (mode)
            {
                case BASE_NNFUNC.TEA_MODE:
                    BASE.JOB_MAX = BASE_NNFUNC.JOB_MAX[0];
                    BASE.RECIPROCAL_JOB_MAX = 1.0 / BASE.JOB_MAX;

                    //訓練用問題に変更
                    FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEA, file.FOLDANAME_TESTPARTS, true);

                    //更新0回目の教師事例作成のためのGAの世代数，個体数を設定
                    if (updateNum == 0)
                    {
                        SCHEDULING_GA.POPULATION = BASE_NNFUNC.POPULATION_MAX[0];
                        SCHEDULING_GA.GENERATION_MAX = BASE_NNFUNC.GENERATION_MAX[0];
                        BASE.SELECT_RULE = BASE.GA;
                    }
                    //更新が0回目でない場合のGAの世代数，個体数を設定．GA+NNで最適化
                    else
                    {
                        SCHEDULING_GA.POPULATION = BASE_NNFUNC.POPULATION_MAX[1];
                        SCHEDULING_GA.GENERATION_MAX = BASE_NNFUNC.GENERATION_MAX[1];
                        BASE.SELECT_RULE = BASE.NN;
                    }

                    //ファイル数を読取る
                    BASE.FILE_MAX = Directory.GetFiles(file.FOLDANAME_TESTPARTS).Length;
                    BASE.RECIPROCAL_FILE_MAX = 1.0 / BASE.FILE_MAX;
                    break;

                case BASE_NNFUNC.INTEGRATE_MODE:
                    BASE_NN.EACH_FILE_TEA_NUM = BASE.FILE_MAX;
                    BASE_NN.NNT_METHOD = BASE_NN.NNT_INTEGRATE;
                    break;

                case BASE_NNFUNC.LEARN_MODE:
                    BASE_NN.NNT_METHOD = BASE_NN.NNT_LEARN;

                    //テスト用問題に変更
                    FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEST, file.FOLDANAME_TESTPARTS, true);

                    //ファイル数を読取る
                    BASE.FILE_MAX = Directory.GetFiles(file.FOLDANAME_TESTPARTS).Length;
                    BASE.RECIPROCAL_FILE_MAX = 1.0 / BASE.FILE_MAX;
                    break;

                case BASE_NNFUNC.EVA1_MODE:
                    BASE.JOB_MAX = BASE_NNFUNC.JOB_MAX[0];
                    BASE.RECIPROCAL_JOB_MAX = 1.0 / BASE.JOB_MAX;
                    BASE.SELECT_RULE = BASE.NN;

                    //テスト用問題に変更
                    FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_EVA1, file.FOLDANAME_TESTPARTS, true);

                    //ファイル数を読取る
                    BASE.FILE_MAX = Directory.GetFiles(file.FOLDANAME_TESTPARTS).Length;
                    BASE.RECIPROCAL_FILE_MAX = 1.0 / BASE.FILE_MAX;
                    break;

                case BASE_NNFUNC.EVA2_MODE:
                    BASE.JOB_MAX = BASE_NNFUNC.JOB_MAX[1];
                    BASE.RECIPROCAL_JOB_MAX = 1.0 / BASE.JOB_MAX;
                    BASE.SELECT_RULE = BASE.NN;

                    //テスト用問題に変更
                    FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_EVA2, file.FOLDANAME_TESTPARTS, true);
                    BASE.RECIPROCAL_FILE_MAX = 1.0 / BASE.FILE_MAX;

                    //ファイル数を読取る
                    BASE.FILE_MAX = Directory.GetFiles(file.FOLDANAME_TESTPARTS).Length;
                    BASE.RECIPROCAL_FILE_MAX = 1.0 / BASE.FILE_MAX;
                    break;
            }
        }

        /// <summary>
        /// それぞれのモードでスタートする
        /// </summary>
        /// <param name="mode"></param>
        private void Start(int mode)
        {
            switch (mode)
            {
                case BASE_NNFUNC.TEA_MODE:
                    gcf.SetCurMode(GANTT_BASE.GA_MODE);
                    break;

                case BASE_NNFUNC.INTEGRATE_MODE:
                    gcf.SetCurMode(GANTT_BASE.NNT_MODE);
                    break;

                case BASE_NNFUNC.LEARN_MODE:
                    gcf.SetCurMode(GANTT_BASE.NNT_MODE);
                    break;

                case BASE_NNFUNC.EVA1_MODE:
                    gcf.SetCurMode(GANTT_BASE.DISP_MODE);
                    break;

                case BASE_NNFUNC.EVA2_MODE:
                    gcf.SetCurMode(GANTT_BASE.DISP_MODE);
                    break;
            }

            //実際にスタートする
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// データを保存フォルダに移動する
        /// </summary>
        private void MoveSaveFolda(int mode, int updateNum)
        {
            switch (mode)
            {
                case BASE_NNFUNC.TEA_MODE:

                    FileSystem.CopyDirectory(file.FOLDANAME_NN_BPTEA, file.FOLDANAME_SAVE_BPTEA + updateNum, true);
                    FileSystem.CopyDirectory(file.FOLDANAME_RESULT, file.FOLDANAME_SAVE_TEARESULT + updateNum, true);
                    break;

                case BASE_NNFUNC.EVA1_MODE:
                    FileSystem.CopyDirectory(file.FOLDANAME_RESULT, file.FOLDANAME_SAVE_EVA1RESULT + updateNum, true);
                    break;

                case BASE_NNFUNC.EVA2_MODE:
                    FileSystem.CopyDirectory(file.FOLDANAME_RESULT, file.FOLDANAME_SAVE_EVA2RESULT + updateNum, true);
                    break;
            }
        }

        /// <summary>
        /// データを保存フォルダに移動する
        /// </summary>
        private void MoveSaveFolda(int mode, int updateNum, int bestTrial)
        {
            switch (mode)
            {
                case BASE_NNFUNC.LEARN_MODE:
                    FileSystem.CopyDirectory(file.FOLDANAME_NN_INFO + "\\トライアル" + bestTrial + "回目", file.FOLDANAME_SAVE_NN_INFO + updateNum, true);
                    break;
            }
        }

        /// <summary>
        /// 結果を表示させる
        /// </summary>
        private void RecordResults()
        {
            //表示用配列
            string[] problemKinds = { "学習用問題", "テスト用問題", "評価用問題（小規模）", "評価用問題（大規模）" };

            //ファイルに書き込み，コンソール画面にも表示を行う
            StreamWriter fileWriter = new StreamWriter(file.FILENAME_SAVE_ZEMI, false, System.Text.Encoding.GetEncoding("SHIFT_JIS"));
            for (int updateNum = 0; updateNum < BASE_NNFUNC.UPDATE_MAX; updateNum++)
            {
                Console.WriteLine("\n更新" + updateNum + "回目の結果を出力します => ");
                for (int pKind = 0; pKind < 4; pKind++)
                {
                    //ファイルへの書き込み
                    fileWriter.Write("更新" + updateNum + "\t");
                    fileWriter.WriteLine(Math.Round(SaveResults[updateNum, pKind], 2));

                    //コンソールへの表示
                    Console.WriteLine(problemKinds[pKind] + "の結果は " + Math.Round(SaveResults[updateNum, pKind], 2));
                }
                fileWriter.WriteLine();
            }
            fileWriter.Close();
        }

        /// <summary>
        /// 計算時間を保存する
        /// </summary>
        private void RecordCaltime()
        {
            //表示用配列
            string[] problemKinds = { "学習用問題", "テスト用問題", "評価用問題（小規模）", "評価用問題（大規模）" };

            //ファイルに書き込み，コンソール画面にも表示を行う
            fileWriter = new StreamWriter(file.FILENAME_SAVE_CALTIME, false, System.Text.Encoding.GetEncoding("SHIFT_JIS"));
            for (int updateNum = 0; updateNum < BASE_NNFUNC.UPDATE_MAX; updateNum++)
            {
                Console.WriteLine("\n更新" + updateNum + "回目の計算時間を出力します => ");
                for (int pKind = 0; pKind < 4; pKind++)
                {
                    //ファイルへの書き込み
                    fileWriter.Write("更新" + updateNum + "\t");
                    fileWriter.WriteLine(
                        SaveTimeSpans[updateNum, pKind].Days + "日" +
                        SaveTimeSpans[updateNum, pKind].Hours + "時間" +
                        SaveTimeSpans[updateNum, pKind].Minutes + "分" +
                        SaveTimeSpans[updateNum, pKind].Seconds + "秒");

                    //コンソールへの表示
                    Console.Write(problemKinds[pKind] + "の計算時間は　");
                    Console.WriteLine(
                        SaveTimeSpans[updateNum, pKind].Days + "日" +
                        SaveTimeSpans[updateNum, pKind].Hours + "時間" +
                        SaveTimeSpans[updateNum, pKind].Minutes + "分" +
                        SaveTimeSpans[updateNum, pKind].Seconds + "秒");
                }
                fileWriter.WriteLine();
            }

            //全ての計算時間をファイルに書き込み，コンソール画面にも表示を行う
            fileWriter.Write("全ての計算時間");
            Console.WriteLine("\n全ての計算時間を出力します => ");

            //ファイルへの書き込み
            fileWriter.WriteLine(
                AutoCalTime.Days + "日" +
                AutoCalTime.Hours + "時間" +
                AutoCalTime.Minutes + "分" +
                AutoCalTime.Seconds + "秒");

            //コンソール画面への表示
            Console.WriteLine(
                AutoCalTime.Days + "日" +
                AutoCalTime.Hours + "時間" +
                AutoCalTime.Minutes + "分" +
                AutoCalTime.Seconds + "秒");
            fileWriter.Close();
        }

        /// <summary>
        /// 教師データを通し番号にする
        /// </summary>
        public void StartSerialTea()
        {
            //通し番号
            int serialTeaNum = 0;

            //出力するために教師事例を空にしておく
            UTIL.ResetDirectory(file.FOLDANAME_NN_BPTEA);

            //指定したディレクトリ数分，ファイルを通し番号とする
            for (int directoryNum = 0; directoryNum < BASE_NNFUNC.SERIAL_FOLDA_MAX; directoryNum++)
            {
                DirectoryInfo serialFolda = new DirectoryInfo(file.FOLDANAME_NN_TEADATA + directoryNum);
                foreach (FileInfo fileInfo in serialFolda.GetFiles())
                {
                    fileInfo.CopyTo(file.FOLDANAME_NN_BPTEA + "\\Tea" + serialTeaNum + ".dat");
                    serialTeaNum++;
                }
            }

            UTIL.Notice("全ファイル終了しました");
        }

        /// <summary>
        /// 教師データに入力情報を追加する
        /// </summary>
        public void AddInputInfo()
        {
            int serialTeaNum = 0;
            string fileName;
            List<string> fileOneLines;
            List<string> fileAllLines;

            //入力情報を付け加える
            for (int infoKind = 0; infoKind < BASE_NNFUNC.ADD_INFO.Length; infoKind++)
            {
                //それぞれの追加情報毎に繰返し回数を決定できるようにする
                for (int fileRepeat = 0; fileRepeat < BASE_NNFUNC.ADD_FILE_MAX[infoKind]; fileRepeat++)
                {
                    //一度ファイルの情報を全て読み込む
                    fileName = file.FILENAME_NN_BPTEA + serialTeaNum + ".dat";
                    fileAllLines = File.ReadAllLines(fileName).ToList();

                    //書き込むファイルを指定する
                    fileWriter = new StreamWriter(fileName, false);

                    //それぞれの読み込んだ情報に入力情報を追加する
                    for (int lineNum = 0; lineNum < fileAllLines.Count; lineNum++)
                    {
                        //１行ごとに配列にして格納する
                        fileOneLines = fileAllLines[lineNum].Split().ToList();

                        //最後の１列は空行で２列目は出力情報なのでそれ以外をファイルに書き込む
                        for (int oldInput = 0; oldInput < fileOneLines.Count - 2; oldInput++)
                        {
                            fileWriter.Write(fileOneLines[oldInput] + "\t");
                        }

                        //追加する入力情報をファイルに書き込む
                        fileWriter.Write(BASE_NNFUNC.ADD_INFO[infoKind]);

                        //出力情報をファイルに書き込む
                        fileWriter.WriteLine(fileOneLines[fileOneLines.Count - 2]);
                    }
                    fileWriter.Close();
                    serialTeaNum++;
                }
            }

            //終了を通知
            UTIL.Notice("全ファイル終了しました");
        }
    }
}
