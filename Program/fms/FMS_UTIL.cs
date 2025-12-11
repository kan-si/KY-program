using MathNet.Numerics.Statistics;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace fms
{
    public struct UTIL
    {
        private static Random random = new Random();

        /// <summary>
        /// Boltzmann分布にしたがって0または1を出力する
        /// </summary>
        /// <param name="sum_u"></param>
        /// <param name="temp"></param>
        /// <returns></returns>
        public static double BoltzmannFunc(double sum_u, double temp)
        {
            double p, r, rand_num, double_rand;

            p = 1.0 / (1.0 + Math.Exp(-1.0 * sum_u / temp));

            double_rand = random.Next();    //０以上でint型の上限未満の整数の乱数を返す
            r = random.Next((int)double_rand);

            rand_num = r / double_rand;

            if (rand_num <= p)
            {
                return (double)1.0;
            }
            else
            {
                return (double)0.0;
            }
        }

        /// <summary>
        /// シグモイド関数
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        public static double SigmoidFunction(double x)
        {
            return (double)(1.0 / (1.0 + Math.Exp(-1 * x)));
        }

        /// <summary>
        /// 活性化関数
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        public static double ReLUFunction(double x)
        {
            if (x > 0)
            {
                return x;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// 平均ｎのポアソン分布乱数を発生させる
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        public static int Poisson(double n)
        {
            int k = 0;
            double m;

            m = Math.Exp(n) * random.Next();
            while (m > 1.0)
            {
                m *= random.Next();
                k++;
            }
            return k;
        }

        /// <summary>
        /// 平均ｎの指数分布乱数を発生させる
        /// </summary>
        /// <param name="ramuda"></param>
        /// <returns></returns>
        public static int expo(double ramuda)
        {
            double Timeseed, a;

            Timeseed = random.NextDouble();//０から１までの一様乱数
            a = -Math.Log(1 - Timeseed, Math.E);

            return (int)(a / ramuda);
        }

        /// <summary>
        /// 計算時間の測定をリスタート
        /// </summary>
        /// <param name="stopWatch"></param>
        public static void RestartCalTime(Stopwatch stopWatch)
        {
            stopWatch.Restart();
        }

        /// <summary>
        /// 計算時間の測定終了
        /// </summary>
        /// <param name="stopWatch"></param>
        /// <param name="fileName"></param>
        public static void StopCalTime(Stopwatch stopWatch)
        {
            stopWatch.Stop();
            TimeSpan CalTime = stopWatch.Elapsed;
            ShowCalTime(CalTime);
        }

        /// <summary>
        /// 計算時間の測定終了
        /// </summary>
        /// <param name="stopWatch"></param>
        /// <param name="fileName"></param>
        public static void StopCalTime(Stopwatch stopWatch, string fileName)
        {
            //ローリングスケジューリングで部分最適化中ならば記録しない
            if (BASE_ROLLING.SOL_MODE == BASE.ON || BASE_SBH.SOLVE_NN_MODE == BASE.ON)
            {
                return;
            }

            stopWatch.Stop();
            TimeSpan CalTime = stopWatch.Elapsed;
            ShowCalTime(CalTime, fileName);
        }

        /// <summary>
        /// 計算時間の測定終了
        /// </summary>
        /// <param name="stopWatch"></param>
        /// <param name="fileName"></param>
        public static TimeSpan ReturnStopCalTime(Stopwatch stopWatch)
        {
            stopWatch.Stop();
            TimeSpan CalTime = stopWatch.Elapsed;
            return CalTime;
        }

        /// <summary>
        /// 計算時間の測定終了
        /// </summary>
        /// <param name="stopWatch"></param>
        /// <param name="fileName"></param>
        public static TimeSpan ReturnCalTime(Stopwatch stopWatch)
        {
            TimeSpan CalTime = stopWatch.Elapsed;
            return CalTime;
        }

        /// <summary>
        /// 計測する
        /// </summary>
        /// <param name="totalSecounds"></param>
        public static void ShowCalTime(TimeSpan calTime)
        {
            Console.WriteLine();
            Console.Write("計算時間 ＞＞　");
            Console.Write(calTime.Days + "日" + "\t");
            Console.Write(calTime.Hours + "時間" + "\t");
            Console.Write(calTime.Minutes + "分" + "\t");
            Console.WriteLine(calTime.Seconds + "秒" + "\t");
        }

        /// <summary>
        /// 計測して任意のファイルに出力する
        /// </summary>
        /// <param name="totalSecounds"></param>
        public static void ShowCalTime(TimeSpan calTime, string fileName)
        {
            Console.WriteLine();
            Console.Write("計算時間 ＞＞　");
            Console.Write(calTime.Days + "日" + "\t");
            Console.Write(calTime.Hours + "時間" + "\t");
            Console.Write(calTime.Minutes + "分" + "\t");
            Console.WriteLine(calTime.Seconds + "秒" + "\t");

            StreamWriter fileWriter = new StreamWriter(fileName, true, Encoding.GetEncoding("Shift_JIS"));
            fileWriter.Write(calTime.Days + "日");
            fileWriter.Write(calTime.Hours + "時間");
            fileWriter.Write(calTime.Minutes + "分");
            fileWriter.WriteLine(calTime.Seconds + "秒");
            fileWriter.Close();
        }

        /// <summary>
        /// ローリングスケジューリングのパラメータを自動調整する時にリセットするフォルダを指定
        /// </summary>
        /// <param name="file"></param>
        public static void ResetDirectoryRollingFunc(FILE file)
        {
            UTIL.ResetDirectory(file.FOLDANAME_ROLLING_RESULT);
            UTIL.ResetDirectory(file.FOLDANAME_ROLLING_CALTIME);
            UTIL.ResetDirectory(file.FOLDANAME_ROLLING_JOBNUM);
            UTIL.ResetDirectory(file.FLODANAME_ROLLING_FILENUM);
        }

        /// <summary>
        /// 選ばれたディレクトリがなければ作成．あれば初期化
        /// </summary>
        /// <param name="folda"></param>
        public static void ResetDirectory(string folda)
        {
            if (!Directory.Exists(folda))
            {
                Directory.CreateDirectory(folda);
            }

            else
            {
                DirectoryInfo resetDirectory = new DirectoryInfo(folda);
                foreach (FileInfo file in resetDirectory.GetFiles())
                {
                    file.Delete();
                }
            }
        }

        /// <summary>
        /// 確認画面を表示する
        /// </summary>
        /// <param name="message"></param>
        public static void Confirm(string message)
        {
            if (MessageBox.Show(message, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.No)
            {
                Environment.Exit(0x8020);
            }
        }

        /// <summary>
        /// エラーが起きていることを表示する
        /// </summary>
        /// <param name="message"></param>
        public static void Error(string message)
        {
            if (DialogResult.OK == MessageBox.Show(message, "異常事態", MessageBoxButtons.OK, MessageBoxIcon.Error))
            {
                Environment.Exit(0x8020);
            }
        }
        /// <summary>
        /// エラーが起きていることを表示して強制終了
        /// </summary>
        /// <param name="message"></param>
        public static void Error(string message, string methodName)
        {
            //エラーが起きていることを表示して強制終了
            if (DialogResult.OK == MessageBox.Show(message + "\n関数名：" + methodName, "異常事態", MessageBoxButtons.OK, MessageBoxIcon.Error))
            {
                Environment.Exit(0x8020);
            }
        }

        /// <summary>
        /// 通知することがあれば表示する
        /// </summary>
        /// <param name="message"></param>
        public static void Notice(string message)
        {
            MessageBox.Show(message, "通知", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }


        /// <summary>
        /// パーツファイルにどの部分にどれを書いているかを記述する
        /// </summary>
        /// <param name="fileWriter"></param>
        public static void RecordPartsInfo(StreamWriter fileWriter)
        {

            fileWriter.WriteLine("ジョブ番号" + "\t" + "ID番号" + "\t" + "部品名" + "\t" + "総工程数" + "\t" +
                "到着時間" + "\t" + "納期" + "\t" + "ロット" + "\t" + "コスト");
            fileWriter.WriteLine("処理可能機械台数" + "\t" + "工程納期" + "\t" + "タスクパターン");
            fileWriter.WriteLine("\t" + "処理機械" + "\t" + "処理時間");
        }


        /// <summary>
        /// 結果ファイルの一行目に評価値の名前を記述する
        /// </summary>
        /// <param name="fileWriter"></param>
        public static void RecordEvaName(StreamWriter fileWriter)
        {
            fileWriter.Write("AveLeadTimesDA" + "\t");//0
            fileWriter.Write("AveLeadTimesCDA" + "\t");//1
            fileWriter.Write("AveLeadTimesCS" + "\t");//2
            fileWriter.Write("MakeSpans" + "\t");//3
            fileWriter.Write("AveUtilizations" + "\t");//4
            fileWriter.Write("TardyJobNums" + "\t");//5
            fileWriter.Write("AveFlowTimes" + "\t");//6
            fileWriter.Write("MaxFlowTimes" + "\t");//7
            fileWriter.Write("AveTardinessTimes" + "\t");//8
            fileWriter.Write("TotalTardinessTimes" + "\t");//9
            fileWriter.Write("MaxTardinessTimes" + "\t");//10
            fileWriter.Write("AveDueDateShifts" + "\t");//11
            fileWriter.Write("MaxDueDateShifts" + "\t");//12
            fileWriter.Write("AveTardinessCosts" + "\t");//13
            fileWriter.Write("TotalTardinessCosts" + "\t");//14
            fileWriter.WriteLine("MaxTardinessCosts" + "\t");//15
        }

        /// <summary>
        /// 一問の結果を出力する
        /// </summary>
        /// <param name="fileWriter"></param>
        /// <param name="result"></param>
        public static void RecordResultOfEachFile(StreamWriter fileWriter, RESULT result)
        {
            //実際に一問一問の結果を出力する
            for (int fNum = 0; fNum < BASE.FILE_MAX; fNum++)
            {
                fileWriter.Write(result.AveLeadTimesDA[fNum] + "\t");
                fileWriter.Write(result.AveLeadTimesCDA[fNum] + "\t");
                fileWriter.Write(result.AveLeadTimesCS[fNum] + "\t");
                fileWriter.Write(result.MakeSpans[fNum] + "\t");
                fileWriter.Write(result.AveUtilizations[fNum] + "\t");
                fileWriter.Write(result.TardyJobNums[fNum] + "\t");
                fileWriter.Write(result.AveFlowTimes[fNum] + "\t");
                fileWriter.Write(result.MaxFlowTimes[fNum] + "\t");
                fileWriter.Write(result.AveTardinessTimes[fNum] + "\t");
                fileWriter.Write(result.TotalTardinessTimes[fNum] + "\t");
                fileWriter.Write(result.MaxTardinessTimes[fNum] + "\t");
                fileWriter.Write(result.AveDueDateShifts[fNum] + "\t");
                fileWriter.Write(result.MaxDueDateShifts[fNum] + "\t");
                fileWriter.Write(result.AveDuePenaltyCosts[fNum] + "\t");
                fileWriter.Write(result.TotalDuePenaltyCosts[fNum] + "\t");
                fileWriter.Write(result.MaxDuePenaltyCosts[fNum] + "\t");
                fileWriter.Write(result.TotalOverTime[fNum] + "\t");             
                fileWriter.Write(result.F_EarillinessCosts[fNum] + "\t");
                fileWriter.WriteLine(result.T_EarillinessCosts[fNum] + "\t");
            }
        }

        /// <summary>
        /// 全問の平均した結果を出力する
        /// </summary>
        /// <param name="fileWriter"></param>
        /// <param name="Result"></param>
        public static void RecordResultOfAveResult(StreamWriter fileWriter, RESULT Result)
        {
            Console.WriteLine("データ数" + BASE.FILE_MAX + "個\t\t\t" + "平均値\t\t標準偏差\t変動係数\t\t\t");
            fileWriter.WriteLine("データ数" + BASE.FILE_MAX + "個\t" + "平均値\t標準偏差\t変動係数");
            RecordResult(fileWriter, "総生産時間            ", Result.MakeSpans);
            RecordResult(fileWriter, "平均リードタイムDA    ", Result.AveLeadTimesDA);
            RecordResult(fileWriter, "平均リードタイムCDA   ", Result.AveLeadTimesCDA);
            RecordResult(fileWriter, "平均リードタイムCS    ", Result.AveLeadTimesCS);
            RecordResult(fileWriter, "平均稼働率            ", Result.AveUtilizations);
            RecordResult(fileWriter, "納期遅れ個数(個)      ", Result.TardyJobNums);
            RecordResult(fileWriter, "最大納期遅れ時間      ", Result.MaxTardinessTimes);
            RecordResult(fileWriter, "総納期遅れ時間      　", Result.TotalTardinessTimes);
            RecordResult(fileWriter, "平均納期遅れ時間      ", Result.AveTardinessTimes);
            RecordResult(fileWriter, "最大納期遅れコスト    ", Result.MaxDuePenaltyCosts);
            RecordResult(fileWriter, "平均納期遅れコスト    ", Result.AveDuePenaltyCosts);
            RecordResult(fileWriter, "総残業時間    　　　　", Result.TotalOverTime);
            RecordResult(fileWriter, "DELTA_T余裕コスト     ", Result.F_EarillinessCosts);
            RecordResult(fileWriter, "DELTA_T余裕コスト     ", Result.T_EarillinessCosts);
        }

        /// <summary>
        /// 画面出力とファイル出力を行う
        /// </summary>
        /// <param name="outPut"></param>
        /// <param name="doubles"></param>
        public static void RecordResult(StreamWriter fileWriter, string outPut, double[] doubles)
        {
            double aveValue = doubles.Average();
            double devValue = doubles.StandardDeviation();
            double cvValue = CalCV(devValue, aveValue);
            Console.WriteLine(outPut + "\t\t" + "{0:10}\t\t{1:10}\t\t{2:10}", aveValue.ToString("f2"), devValue.ToString("f2"), cvValue.ToString("f4"));
            fileWriter.WriteLine(outPut + "\t" + aveValue.ToString("f2") + "\t" + devValue.ToString("f4") + "\t" + cvValue.ToString("f4"));
        }

        /// <summary>
        /// 関係変数
        /// </summary>
        /// <param name="DevValue"></param>
        /// <param name="AveValue"></param>
        /// <returns></returns>
        private static double CalCV(double DevValue, double AveValue)
        {
            if (AveValue == 0.0)
                return -1.0;

            return DevValue / AveValue;
        }

        /// <summary>
        /// 評価値ごとに分けて評価を決定する
        /// </summary>
        /// <param name="result"></param>
        /// <param name="evaFunction"></param>
        public static double SetEvaFunctions(RESULT result, double[] evaFunction, int fNum)
        {
            switch (BASE.SCHEDULING_ESTIMATION)
            {
                case BASE.MAKESPAN://総生産時間
                    evaFunction[0] = result.MakeSpans[fNum];
                    evaFunction[1] = result.AveFlowTimes[fNum];
                    evaFunction[2] = -result.AveUtilizations[fNum];
                    evaFunction[3] = result.AveDuePenaltyCosts[fNum];
                    break;

                case BASE.AVE_UTILIZATION://平均稼働率
                    evaFunction[0] = -result.AveUtilizations[fNum];
                    evaFunction[1] = result.MakeSpans[fNum];
                    evaFunction[2] = result.AveFlowTimes[fNum];
                    evaFunction[3] = result.AveDuePenaltyCosts[fNum];
                    break;

                case BASE.TARDY_JOB_NUM://遅れジョブ数
                    evaFunction[0] = result.TardyJobNums[fNum];
                    evaFunction[1] = result.AveTardinessTimes[fNum];
                    evaFunction[2] = result.MaxTardinessTimes[fNum];
                    evaFunction[2] = result.AveDuePenaltyCosts[fNum];
                    break;

                case BASE.AVE_FLOW_TIME://平均滞留時間
                    evaFunction[0] = result.AveFlowTimes[fNum];
                    evaFunction[1] = result.MaxFlowTimes[fNum];
                    evaFunction[2] = result.AveTardinessTimes[fNum];
                    evaFunction[2] = result.MaxTardinessTimes[fNum];
                    break;

                case BASE.MAX_FLOWTIME://最大滞留時間
                    evaFunction[0] = result.MaxFlowTimes[fNum];
                    evaFunction[1] = result.AveFlowTimes[fNum];
                    evaFunction[2] = result.AveTardinessTimes[fNum];
                    evaFunction[3] = result.MaxTardinessTimes[fNum];
                    break;

                case BASE.TOTAL_TARDINESS://納期遅れ最小化                                                
                    evaFunction[0] = result.TotalTardinessTimes[fNum];
                    evaFunction[1] = result.TardyJobNums[fNum];
                    evaFunction[2] = result.AveTardinessTimes[fNum];
                    evaFunction[3] = result.MaxTardinessTimes[fNum];
                    break;

                case BASE.AVE_TARDINESS_TIME://平均納期遅れ時間
                    evaFunction[0] = result.AveTardinessTimes[fNum];
                    evaFunction[1] = -result.AveUtilizations[fNum];
                    evaFunction[2] = result.AveEarilinessTimes[fNum];
                    evaFunction[3] = result.AveDuePenaltyCosts[fNum];
                    break;

                case BASE.MAX_TARDINESS_TIME://最大納期遅れ時間
                    evaFunction[0] = result.MaxTardinessTimes[fNum];
                    evaFunction[1] = result.AveTardinessTimes[fNum];
                    evaFunction[2] = result.TardyJobNums[fNum];
                    evaFunction[3] = result.AveDuePenaltyCosts[fNum];
                    break;

                case BASE.AVE_DUEDATE_SHIFT://平均納期ずれ時間
                    evaFunction[0] = result.AveDueDateShifts[fNum];
                    evaFunction[1] = result.MaxDueDateShifts[fNum];
                    evaFunction[2] = result.TardyJobNums[fNum];
                    evaFunction[3] = result.AveFlowTimes[fNum];
                    break;

                case BASE.MAX_DUEDATE_SHIFT://最大納期ずれ時間
                    evaFunction[0] = result.MaxDueDateShifts[fNum];
                    evaFunction[1] = result.AveDueDateShifts[fNum];
                    evaFunction[2] = result.MaxFlowTimes[fNum];
                    evaFunction[3] = result.AveFlowTimes[fNum];
                    break;

                case BASE.AVE_DUE_PENALTY_COST://★★★平均納期遅れコスト
                    evaFunction[0] = result.AveDuePenaltyCosts[fNum];
                    evaFunction[1] =  result.MakeSpans[fNum];
                    //evaFunction[1] = result.AveUtilizations[fNum];
                    evaFunction[2] = -result.AveEarilinessCosts[fNum];
                    evaFunction[3] = result.TardyJobNums[fNum];
                    break;

                case BASE.AVE_DUE_PENALTY_COST_DELTAT:
                    evaFunction[0] = result.AveDuePenaltyCosts[fNum];
                    evaFunction[1] = -result.F_EarillinessCosts[fNum]; //このresult.F_EarillinessCostsは総和を最適化する部分問題のジョブ数で割った平均値
                    evaFunction[2] = result.AveUtilizations[fNum];
                    //evaFunction[3] = result.T_EarillinessCosts[fNum];  //このresult.T_EarillinessCostsは総和を最適化する部分問題のジョブ数で割った平均値
                    evaFunction[3] = result.TardyJobNums[fNum];

                    break;

                case BASE.TOTAL_DUE_PENALTY_COST://総納期遅れコスト
                    evaFunction[0] = result.TotalDuePenaltyCosts[fNum];
                    evaFunction[1] = result.MaxDuePenaltyCosts[fNum];
                    evaFunction[2] = result.AveTardinessTimes[fNum];
                    evaFunction[3] = result.MaxTardinessTimes[fNum];
                    break;

                case BASE.MAX_DUE_PENALTY_COST://最大納期遅れコスト
                    evaFunction[0] = result.MaxDuePenaltyCosts[fNum];
                    evaFunction[1] = result.AveDuePenaltyCosts[fNum];
                    evaFunction[2] = result.AveTardinessTimes[fNum];
                    evaFunction[3] = result.AveDuePenaltyCosts[fNum];
                    break;

                case BASE.PARETO_SOLUTION://パレート解用

                    //平均納期遅れ時間が小さい個体を残すとする
                    if (BASE.PARETO_AVE_TARDINESS == BASE.ON)
                    {
                        evaFunction[0] = result.AveTardinessTimes[fNum];
                        evaFunction[1] = result.MaxTardinessTimes[fNum];
                        evaFunction[2] = result.TardyJobNums[fNum];
                    }

                    //最大納期遅れ時間が小さい個体を残すとする
                    else if (BASE.PARETO_MAX_TARDINESS == BASE.ON)
                    {
                        evaFunction[0] = result.MaxTardinessTimes[fNum];
                        evaFunction[1] = result.AveTardinessTimes[fNum];
                        evaFunction[2] = result.TardyJobNums[fNum];
                    }

                    //納期遅れ個数が小さい個体を残すとする
                    else if (BASE.PARETO_TARDY_JOBNUM == BASE.ON)
                    {
                        evaFunction[0] = result.TardyJobNums[fNum];
                        evaFunction[1] = result.AveTardinessTimes[fNum];
                        evaFunction[2] = result.MaxTardinessTimes[fNum];
                    }

                    //特に選択されていないときはここを通る
                    else
                    {
                        evaFunction[0] = result.AveTardinessTimes[fNum];
                        evaFunction[1] = result.MaxTardinessTimes[fNum];
                        evaFunction[2] = result.TardyJobNums[fNum];
                    }

                    evaFunction[3] = result.AveTardinessTimes[fNum];
                    break;

                case BASE.MULTI_OBJECT://多目的に重みづけしているものならば
                    evaFunction[0] =
                        BASE.AveMiddle * result.AveTardinessTimes[fNum] +
                        BASE.MaxMiddle * result.MakeSpans[fNum] +
                        BASE.TJNMiddle * result.TardyJobNums[fNum];
                    break;

                case BASE.NN_FUNC://NNによる評価関数                 
                    evaFunction[0] = result.AveTardinessTimes[fNum];
                    evaFunction[1] = result.NNFunction[fNum];
                    //evaFunction[1] = result.AveUtilizations[fNum];
                    evaFunction[2] = -result.AveEarilinessCosts[fNum];
                    evaFunction[3] = result.F_EarillinessCosts[fNum];
                    //evaFunction[2] = result.MaxDuePenaltyCosts[fNum];
                    evaFunction[4] = result.TardyJobNums[fNum];
                    break;

                case BASE.GS_FUNC://GSよる評価関数
                    evaFunction[0] = result.AveTardinessTimes[fNum];
                    evaFunction[1] = result.GSFunction[fNum];
                    evaFunction[2] = -result.AveEarilinessCosts[fNum];
                    evaFunction[3] = result.F_EarillinessCosts[fNum];
                    //evaFunction[2] = result.MaxDuePenaltyCosts[fNum];
                    break;

                case BASE.TARDINSS_TIME_OCCUPANCY_MARGIN://ローリング考察用
                    evaFunction[0] = result.AveTardinessTimes[fNum];
                    evaFunction[1] = result.TotalOverTime[fNum];
                    evaFunction[2] = result.AveUtilizations[fNum];
                    evaFunction[3] = result.AveEarilinessCosts[fNum];                   
                    //evaFunction[2] = result.MaxDuePenaltyCosts[fNum];
                    evaFunction[4] = result.TardyJobNums[fNum];
                    break;

                case BASE.OVERTIME:                  
                    evaFunction[1] = result.TotalTardinessTimes[fNum];
                    evaFunction[0] = result.TotalOverTime[fNum];
                    evaFunction[2] = result.AveUtilizations[fNum];
                    //evaFunction[2] = result.MaxDuePenaltyCosts[fNum];
                    evaFunction[3] = result.TardyJobNums[fNum];
                    break;

                default:
                    Console.WriteLine("現在選択している評価関数はまだ定義していません．");
                    Console.WriteLine("評価関数を変更するか、新たな関数を作成して下さい．in cal_result(HOST_COMPUTER)");
                    break;
            }

            //4,5,6はＧＡのデータ出力用
            evaFunction[4] = result.AveTardinessTimes[fNum];
            evaFunction[5] = result.MaxTardinessTimes[fNum];
            evaFunction[6] = result.TardyJobNums[fNum];

            return evaFunction[0];
        }
    }
}
