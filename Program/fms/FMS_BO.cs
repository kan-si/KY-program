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
using MathNet.Numerics.Random;

namespace fms
{
    public class BO : LAN
    {
        public BO(GANTT_FORM form) : base(form)
        {

            /********オブジェクト生成とオブジェクトの共通化************/
            simulator = new SIM(gcf);
            hostComputer = simulator.hostComputer;
            /**********************************************************/

        }

        //評価用問題を解いているかどうか
        public static bool sol_problem = false;

        Random random = new Random();
        Stopwatch stopwatch = new Stopwatch();
        TimeSpan CalTime;

        public void Learn_BO()  //★線形結合の重みをベイズ最適化で探索
        {
            //ガントチャート表示なし
            simulator.CanDrawGantt = false;

            //最良の重み
            int paramCount = BASE_LC.WEIGHT_BOUNDS.Count;
            double[] BestBayesPara = new double[paramCount];

            //最良の結果
            double Bestresult = double.MaxValue;

            //最良結果の探索回数
            int Bestnum = 0;

            UTIL.ResetDirectory(file.FOLDANAME_BO_RESULT);

            //学習ファイルの初期化
            DeleteFile("C:\\Users\\user\\Desktop\\KY_program\\Program\\fms\\study.pkl");
            DeleteFile("C:\\Users\\user\\Desktop\\KY_program\\Program\\fms\\last_trial.pkl");

            //学習用問題の設定
            BASE.FILE_MAX = BASE_LC.TEA_FILE_MAX;
            BASE.JOB_MAX = BASE_LC.TEA_JOB_MAX;
            BASE.MACHINE_MAX = BASE_LC.TEA_MACHINE_MAX;
            BASE.PROCESS_MAX = BASE_LC.TEA_MACHINE_MAX;

            //Console.WriteLine("正規化定数を決定します");

            Console.WriteLine("ベイズ最適化スタート！");

            int MaxIterations = BASE_LC.BO_SEARCHNUM; // 何回サーチするか
            for (int i = 0; i < MaxIterations; i++)
            {
                double searchResult;
                Console.WriteLine($"\n=== {i + 1}回目のサーチ ===");

                double[] BayesPara = GetNextParameters();

                // パラメータを代入
                for (int j = 0; j < paramCount; j++)
                    BASE_LC.BO_PARA[j] = BayesPara[j];

                //パラメータを使用する変数に代入
               　BASE_LC.SET_PARA();


                //パラメータ表示
                Console.Write("提案されたパラメータ: ");
                for (int j = 0; j < paramCount; j++)
                {
                    Console.Write($"searchPara{j + 1} = {BayesPara[j]}");
                    if (j < paramCount - 1)
                        Console.Write(", ");
                }
                Console.WriteLine();



                // C#でシミュレーション）
                //**************** 学習用問題を解く ********************//
                FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEA, file.FOLDANAME_TESTPARTS, true);
                simulator.SolProblem_LC();
                //*************** 学習用問題のシミュレーション終了 ***************//

                if (BASE.FILE_MAX == 1)
                {
                    searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                }
                else
                {
                    //ファイルに出力
                    searchResult = simulator.gcf.hostComputer.MainResult;
                    fileWriter = new StreamWriter(file.FILENAME_BO_TEA_RESULT, true, Encoding.GetEncoding("SHIFT_JIS"));
                    fileWriter.Write(searchResult + "\t");
                    for (int j = 0; j < BASE_LC.BO_PARA.Length; j++)
                    {
                        fileWriter.Write(BASE_LC.BO_PARA[j] + "\t");
                    }                 
                    fileWriter.WriteLine();
                    fileWriter.Close();
                }

                Console.WriteLine($"得られた結果: searchResult = {searchResult}");
                if (searchResult < Bestresult)
                {
                    Bestresult = searchResult;
                    for (int j = 0; j < paramCount; j++)
                        BestBayesPara[j] = BASE_LC.BO_PARA[j];
                    Bestnum = i + 1;
                }

                //最適パラメータ表示
                Console.Write($"最良結果: BestResult = {Bestresult}, ");
                for (int j = 0; j < paramCount; j++)
                {
                    Console.Write($"パラメータ{j + 1} = {BestBayesPara[j]}");
                    if (j < paramCount - 1)
                        Console.Write(", ");
                }
                Console.WriteLine($", 探索回数：{Bestnum}回目");

                //Pythonに結果を渡して学習
                SendResultToPython(searchResult);

            }

            Console.WriteLine("\n最適化完了！");

            //最適パラメータを代入
            if (BASE_LC.BO_SEARCHNUM == 0)
            {
                double[] BayesPara = GetNextParameters();
                for (int j = 0; j < paramCount; j++)
                    BASE_LC.BO_PARA[j] = BayesPara[j];
                BASE_LC.SET_PARA();
            }
            else
            {
                BASE_LC.BO_PARA = BestBayesPara;
                BASE_LC.SET_PARA();
            }

            ///評価用問題を解く
            string weightsInfo = string.Join(", ", BASE_LC.BO_PARA
            .Select((w, i) => $"PARA{i + 1} = {w}"));
            Console.WriteLine($"{weightsInfo}, ΔT = {BASE_ROLLING.DELTA_T}, ΔF = {BASE_ROLLING.DELTA_F} で評価用問題を解きます．");

            FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEST, file.FOLDANAME_TESTPARTS, true);
            BASE.FILE_MAX = BASE_LC.TEST_FILE_MAX;
            BASE.JOB_MAX = BASE_LC.TEST_JOB_MAX;
            BASE.MACHINE_MAX = BASE_LC.TEST_MACHINE_MAX;
            BASE.PROCESS_MAX = BASE_LC.TEST_MACHINE_MAX;
            BASE_ROLLING.ORIGINAL_JOB_MAX = BASE.JOB_MAX;
            BASE_LC.SOL_PROBLEM = true;
            simulator.SolProblem_LC();

            //評価用問題の結果を保存


            //使用した問題を削除
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);

        }

        public void Learn_BO_Deltachange()
        {
            // ループで使用するΔTとΔFのパターン定義
            int[] DELTA_T_Ptn = BASE_LC.DELTA_T_Ptn;
            int[] DELTA_F_Ptn = BASE_LC.DELTA_F_Ptn;

            UTIL.ResetDirectory(file.FOLDANAME_BO_RESULT);


            foreach (int delta_t in DELTA_T_Ptn)
            {
                foreach (int delta_f in DELTA_F_Ptn)
                {
                    // 現在のΔTとΔFの値をシミュレーション用の変数に設定
                    BASE_ROLLING.DELTA_T = delta_t;
                    BASE_ROLLING.DELTA_F = delta_f;

                    // どのパターンで実行中かコンソールに表示
                    Console.WriteLine("\n========================================================================");
                    Console.WriteLine($"    ΔT = {delta_t}, ΔF = {delta_f} のパターンで探索を開始します。");
                    Console.WriteLine("========================================================================\n");

                    //ガントチャート表示なし
                    simulator.CanDrawGantt = false;

                    //最良の重み
                    int paramCount = BASE_LC.WEIGHT_BOUNDS.Count;
                    double[] BestBayesPara = new double[paramCount];

                  
                    //探索結果
                    double searchResult= double.MaxValue;

                    //最良の結果
                    double Bestresult = double.MaxValue;

                    //最良結果の探索回数
                    int Bestnum = 0;

                    //学習ファイルの初期化
                    DeleteFile("C:\\Users\\user\\Desktop\\KY_program\\Program\\fms\\study.pkl");
                    DeleteFile("C:\\Users\\user\\Desktop\\KY_program\\Program\\fms\\last_trial.pkl");

                    //学習用問題の設定
                    BASE.FILE_MAX = BASE_LC.TEA_FILE_MAX;
                    BASE.JOB_MAX = BASE_LC.TEA_JOB_MAX;
                    BASE.MACHINE_MAX = BASE_LC.TEA_MACHINE_MAX;
                    BASE.PROCESS_MAX = BASE_LC.TEA_MACHINE_MAX;

                    Console.WriteLine("ベイズ最適化スタート！");

                    int MaxIterations = BASE_LC.BO_SEARCHNUM; // 何回サーチするか
                    for (int i = 0; i < MaxIterations; i++)
                    {
                        Console.WriteLine($"\n=== {i + 1}回目のサーチ ===");

                        double[] BayesPara = GetNextParameters();

                        // パラメータを代入
                        for (int j = 0; j < paramCount; j++)
                            BASE_LC.BO_PARA[j] = BayesPara[j];

                        //パラメータを使用する変数に代入
                        BASE_LC.SET_PARA();

                        //パラメータ表示
                        Console.Write("提案されたパラメータ: ");
                        for (int j = 0; j < paramCount; j++)
                        {
                            Console.Write($"searchPara{j + 1} = {BayesPara[j]}");
                            if (j < paramCount - 1)
                                Console.Write(", ");
                        }
                        Console.WriteLine();

                        // C#でシミュレーション）
                        //**************** 学習用問題を解く ********************//
                        FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEA, file.FOLDANAME_TESTPARTS, true);
                        simulator.SolProblem_LC();
                        //*************** 学習用問題のシミュレーション終了 ***************//

                        if (BASE.FILE_MAX == 1)
                        {
                            searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                        }
                        else
                        {
                            //ファイルに出力
                            searchResult = simulator.gcf.hostComputer.MainResult;
                            fileWriter = new StreamWriter(file.FILENAME_BO_TEA_RESULT, true, Encoding.GetEncoding("SHIFT_JIS"));
                            fileWriter.Write(searchResult + "\t");
                            fileWriter.Write(delta_t + "\t");
                            fileWriter.Write(delta_f + "\t");
                            for (int j = 0; j < BASE_LC.BO_PARA.Length; j++)
                            {
                                fileWriter.Write(BASE_LC.BO_PARA[j] + "\t");
                            }                          
                            fileWriter.WriteLine();
                            fileWriter.Close();
                        }

                        Console.WriteLine($"得られた結果: searchResult = {searchResult}");
                        if (searchResult < Bestresult)
                        {
                            Bestresult = searchResult;
                            for (int j = 0; j < paramCount; j++)
                                BestBayesPara[j] = BASE_LC.BO_PARA[j];
                            Bestnum = i + 1;
                        }

                        //最適パラメータ表示
                        Console.Write($"最良結果: BestResult = {Bestresult}, ");
                        for (int j = 0; j < paramCount; j++)
                        {
                            Console.Write($"パラメータ{j + 1} = {BestBayesPara[j]}");
                            if (j < paramCount - 1)
                                Console.Write(", ");
                        }
                        Console.WriteLine($", 探索回数：{Bestnum}回目");

                        //Pythonに結果を渡して学習
                        SendResultToPython(searchResult);
                    }

                    Console.WriteLine("\n最適化完了！");

                    //最適結果パラメータを格納
                    BASE_LC.BO_PARA = BestBayesPara;
                    BASE_LC.SET_PARA();

                    ///評価用問題を解く
                    string weightsInfo = string.Join(", ", BASE_LC.BO_PARA
                    .Select((w, i) => $"PARA{i + 1} = {w}"));
                    Console.WriteLine($"{weightsInfo}, ΔT = {BASE_ROLLING.DELTA_T}, ΔF = {BASE_ROLLING.DELTA_F} で評価用問題を解きます．");

                    FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEST, file.FOLDANAME_TESTPARTS, true);
                    BASE.FILE_MAX = BASE_LC.TEST_FILE_MAX;
                    BASE.JOB_MAX = BASE_LC.TEST_JOB_MAX;
                    BASE.MACHINE_MAX = BASE_LC.TEST_MACHINE_MAX;
                    BASE.PROCESS_MAX = BASE_LC.TEST_MACHINE_MAX;
                    BASE_ROLLING.ORIGINAL_JOB_MAX = BASE.JOB_MAX;
                    BASE_LC.SOL_PROBLEM = true;
                    simulator.SolProblem_LC();

                    //評価用問題の結果を保存
                    //ファイルに出力
                    searchResult = simulator.gcf.hostComputer.MainResult;
                    fileWriter = new StreamWriter(file.FILENAME_BO_EVA_RESULT, true, Encoding.GetEncoding("SHIFT_JIS"));
                    fileWriter.Write(searchResult + "\t");
                    fileWriter.Write(delta_t + "\t");
                    fileWriter.Write(delta_f + "\t");
                    for (int j = 0; j < BASE_LC.BO_PARA.Length; j++)
                    {
                        fileWriter.Write(BASE_LC.BO_PARA[j] + "\t");
                    }
                    fileWriter.WriteLine();
                    fileWriter.Close();

                    //使用した問題を削除
                    UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);

                } 
            }        
        }



        static double[] GetNextParameters()
        {

            List<double> paramBounds = new List<double>();

            foreach (var bound in BASE_LC.WEIGHT_BOUNDS) // 例：{ (0.0, 1.0), (0.5, 2.0), ... }
            {
                paramBounds.Add(bound.Item1); // min
                paramBounds.Add(bound.Item2); // max
            }

            string args = string.Join(" ", paramBounds.Select(p => p.ToString()));


            //環境変わったらパス名書き換える必要あり
            var psi = new ProcessStartInfo();
            psi.FileName = "C:\\Users\\user\\AppData\\Local\\Programs\\Python\\Python313\\python.exe";
            psi.Arguments = $"C:\\Users\\user\\Desktop\\KY_program\\Program\\fms\\Bayes.py {args}"; // パラメータリクエストモード
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;

            using (var process = Process.Start(psi))
            {
                double[] weights = new double[BASE_LC.WEIGHT_BOUNDS.Count];
                if (process == null)
                {
                    Console.WriteLine("Pythonプロセスが開始できませんでした。");
                    return weights;
                }

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (!string.IsNullOrEmpty(error))
                {
                    Console.WriteLine($"Pythonスクリプト実行中にエラーが発生しました: {error}");
                }
                else
                {
                    //Console.WriteLine("Pythonスクリプトからの出力:");
                    //Console.WriteLine(output);

                    var tokens = output.Trim().Split(',');
                    if (tokens.Length == BASE_LC.WEIGHT_BOUNDS.Count)
                    {
                        for (int i = 0; i < tokens.Length; i++)
                        {
                            weights[i] = double.Parse(tokens[i].Trim());
                        }
                    }
                    else
                    {
                        Console.WriteLine("Error: Invalid output format.");
                    }
                }

                if (process.ExitCode != 0)
                {
                    Console.WriteLine($"Pythonスクリプトが異常終了しました。ExitCode: {process.ExitCode}");
                }

                return weights;
            }
        }

        static void SendResultToPython(double result)
        {
            var psi = new ProcessStartInfo();
            psi.FileName = "C:\\Users\\user\\AppData\\Local\\Programs\\Python\\Python313\\python.exe";
            psi.Arguments = $"C:\\Users\\user\\Desktop\\KY_program\\Program\\fms\\Bayes.py {result}";
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true; // ← Pythonのエラー出力も確認したい場合
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;

            using (var process = Process.Start(psi))
            {
                string output = process.StandardOutput.ReadToEnd();     // 標準出力を読み取る
                string error = process.StandardError.ReadToEnd();       // エラー出力も読み取る（必要なら）

                process.WaitForExit();

                Console.WriteLine("Python出力:");
                Console.WriteLine(output);

                if (!string.IsNullOrWhiteSpace(error))
                {
                    Console.WriteLine("Pythonエラー:");
                    Console.WriteLine(error);
                }
            }
        }

        static void DeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    //Console.WriteLine("ファイルを削除しました。");
                }
                else
                {
                    Console.WriteLine("ファイルが存在しません。");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ファイルの削除中にエラーが発生しました: {ex.Message}");
            }
        }


    }


}







