using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace fms
{
    public class ATC : LAN
    {
        Stopwatch ATCStopWatch = new Stopwatch();
        Stopwatch ProspectStopWatch = new Stopwatch();
        TimeSpan NowTimeSpan;
        int count = 0;

        public ATC(GANTT_FORM form, SIM sim, HOST_COMPUTER host) : base(form, sim, host) { }

        /// <summary>
        /// ATC規則のパラメータを調整する
        /// </summary>
        public void StartATCAllTrial()
        {
            double remainTrial = Math.Round(BASE_ATC.GAMMA_TRIAL * BASE_ATC.ATC_K_TRIAL * BASE_ATC.ATC_B_TRIAL, 0);
            double bestGamma = 0;
            double bestK = 0;
            double bestB = 0;
            double bestResult = double.MaxValue;
            double aveResult, totalResult;

            /********計算時間の測定を開始する************/
            UTIL.RestartCalTime(ATCStopWatch);
            /********************************************/

            /********計算時間の測定を開始する************/
            UTIL.RestartCalTime(ProspectStopWatch);
            /********************************************/

            /********パラメータを変えながらGT法を用いてシミュレーションを行う************/
            for (double gamma = BASE_ATC.ATC_TRIAL_GAMMAMIN; Math.Round(gamma, 1) <= BASE_ATC.ATC_TRIAL_GAMMAMAX; gamma += BASE_ATC.ATC_TRIAL_GAMMARANGE)
            {
                for (double k = BASE_ATC.ATC_TRIAL_KMIN; Math.Round(k, 1) <= BASE_ATC.ATC_TRIAL_KMAX; k += BASE_ATC.ATC_TRIAL_KRANGE)
                {
                    for (double b = BASE_ATC.ATC_TRIAL_BMIN; Math.Round(b, 1) <= BASE_ATC.ATC_TRIAL_BMAX; b += BASE_ATC.ATC_TRIAL_BRANGE)
                    {
                        totalResult = 0;

                        /********ファイルを変えてGT法を用いてシミュレーションを行う************/
                        for (int fNum = 0; fNum < BASE.FILE_MAX; fNum++)
                        {
                            //ジョブ情報の読取，連結リストの作成
                            hostComputer.ReadJobInfo(fNum);

                            //パラメータを設定
                            BASE.LP_GAMMA = gamma;
                            BASE_ATC.ATC_K = k;
                            BASE_ATC.ATC_B = b;

                            //GT法でシミュレーション
                            simulator.StartGT(fNum, 0);

                            //結果を取得
                            totalResult += hostComputer.EvaFunctions[0];

                            //ジョブの情報を消す
                            hostComputer.DeleteJob();
                        }

                        //平均値を計算
                        aveResult = totalResult * BASE.RECIPROCAL_FILE_MAX;
                        /***********************************************************************/

                        //現在の結果が最良値より良ければ更新
                        if (aveResult < bestResult)
                        {
                            bestGamma = gamma;
                            bestK = k;
                            bestB = b;
                            bestResult = aveResult;
                        }

                        //パラメータとその結果を保存（すべてのパラメータについて保存）
                        fileWriter = new StreamWriter(file.FILENAME_ATC_TRIAL_ALLPARA, true);
                        fileWriter.Write(gamma + "\t");
                        fileWriter.Write(k + "\t");
                        fileWriter.Write(b + "\t");
                        fileWriter.WriteLine(aveResult);
                        fileWriter.Close();

                        //途中経過を書く
                        remainTrial--;
                        Console.WriteLine("残り試行回数：" + Math.Round(remainTrial, 0));

                        //計算見込用
                        count++;

                        /********計算時間の測定を終了し予測する************/
                        if (count % 10 == 0)
                        {
                            NowTimeSpan = UTIL.ReturnCalTime(ProspectStopWatch);
                            Console.WriteLine("\n終了時間の予想 => " + DateTime.Now.AddSeconds(NowTimeSpan.TotalSeconds / count * remainTrial) + "\n");
                        }
                        /********************************************/
                    }
                }
            }
            /***********************************************************************/

            //最良値とその時のパラメータを保存（最良値のみ記録）
            fileWriter = new StreamWriter(file.FILENAME_ATC_TRIAL_BESTPARA, true);
            fileWriter.Write(bestGamma + "\t");
            fileWriter.Write(bestK + "\t");
            fileWriter.Write(bestB + "\t");
            fileWriter.WriteLine(bestResult);
            fileWriter.Close();

            //探索に使うパラメータを設定
            BASE.LP_GAMMA = bestGamma;
            BASE_ATC.ATC_K = bestK;
            BASE_ATC.ATC_B = bestB;

            /********計算時間の測定を終了する************/
            UTIL.StopCalTime(ATCStopWatch);
            /********************************************/
        }

        /// <summary>
        /// preATCのパラメータを決定する
        /// </summary>
        /// <param name="fNum"></param>
        public void StartPreATC(int fNum)
        {
            double bestK = 0, bestB = 0;
            double bestResult = double.MaxValue;
            double bestResult2 = double.MaxValue;
            double bestResult3 = double.MaxValue;
            double result1, result2, result3;

            //最適なパラメータを問題ごとで探す
            for (int i = 0; i < BASE_ATC.GI_KCOUNT; i++)
            {
                double k = BASE_ATC.PRE_ATC_KMIN + i * BASE_ATC.PRE_ATC_KRANGE;

                for (int j = 0; j < BASE_ATC.GI_BCOUNT; j++)
                {
                    double b = BASE_ATC.PRE_ATC_BMIN + j * BASE_ATC.PRE_ATC_BRANGE;

                    BASE_ATC.ATC_B = b;
                    BASE_ATC.ATC_K = k;

                    //GT法でシミュレーション
                    simulator.StartGT(fNum, 0);

                    //GTrunのなかのresultで計算した第一評価関数の値を持ってくる
                    result1 = hostComputer.EvaFunctions[0];
                    result2 = hostComputer.EvaFunctions[1];
                    result3 = hostComputer.EvaFunctions[2];
                    //現在の結果が最良値より良ければ更新
                    if (result1 <= bestResult)
                    {
                        if (result1 == bestResult)
                        {
                            if (result2 < bestResult2)
                            {
                                bestResult = result1;
                                bestResult2 = result2;
                                bestK = k;
                                bestB = b;
                            }
                        }
                        else
                        {
                            bestResult = result1;
                            bestResult2 = result2;
                            bestK = k;
                            bestB = b;
                        }

                    }

                    //パラメータとその結果を保存（すべてのKとBについて保存）
                    fileWriter = new StreamWriter(file.FILENAME_PREATC_ALLPARA + fNum + ".dat", true);
                    fileWriter.Write(k + "\t");
                    fileWriter.Write(b + "\t");
                    fileWriter.Write(result1 + "\t");
                    fileWriter.Write(result2 + "\t");
                    fileWriter.WriteLine(result3);
                    fileWriter.Close();
                }
            }

            //最良値とその時のパラメータを保存（最良値のみ記録）
            fileWriter = new StreamWriter(file.FILENAME_PREATC_BESTPARA, true);
            fileWriter.Write(fNum + "\t");
            fileWriter.Write(bestK + "\t");
            fileWriter.Write(bestB + "\t");
            fileWriter.WriteLine(bestResult);
            fileWriter.Close();

            //探索に使うパラメータを設定
            BASE_ATC.ATC_K = bestK;
            BASE_ATC.ATC_B = bestB;
        }

        public void StartPreATC_OTRATIO(int fNum)
        {
            double bestK = 0, bestB = 0;
            int bestC = 0;
            double bestResult = double.MaxValue;
            double bestResult2 = double.MaxValue;
            double bestResult3 = double.MaxValue;
            double result1, result2, result3;

            //最適なパラメータを問題ごとで探す
            for (int i = 0; i < BASE_ATC.GI_KCOUNT; i++)
            {
                double k = BASE_ATC.PRE_ATC_KMIN + i * BASE_ATC.PRE_ATC_KRANGE;

                for (int j = 0; j < BASE_ATC.GI_BCOUNT; j++)
                {
                    double b = BASE_ATC.PRE_ATC_BMIN + j * BASE_ATC.PRE_ATC_BRANGE;

                    for (int m = 0; m < BASE_OT.PER_OTRATIO_CHANGENUM; m++)
                    {
                        int c = BASE_OT.PER_OTRATIO_RANGE * m;


                        BASE_ATC.ATC_B = b;
                        BASE_ATC.ATC_K = k;
                        BASE_OT.PER_OTRATIO = BASE_OT.PER_OTRATIO_MIN + c;

                        //GT法でシミュレーション
                        simulator.StartGT(fNum, 0);

                        //GTrunのなかのresultで計算した第一評価関数の値を持ってくる
                        result1 = hostComputer.EvaFunctions[0];
                        result2 = hostComputer.EvaFunctions[1];
                        result3 = hostComputer.EvaFunctions[2];
                        //現在の結果が最良値より良ければ更新
                        if (result1 <= bestResult)
                        {
                            if (result1 == bestResult)
                            {
                                if (result2 < bestResult2)
                                {
                                    bestResult = result1;
                                    bestResult2 = result2;
                                    bestK = k;
                                    bestB = b;
                                    bestC = c;

                                }
                            }
                            else
                            {
                                bestResult = result1;
                                bestResult2 = result2;
                                bestK = k;
                                bestB = b;
                                bestC = c;
                            }

                        }

                        //パラメータとその結果を保存（すべてのKとBについて保存）
                        fileWriter = new StreamWriter(file.FILENAME_PREATC_ALLPARA + fNum + ".dat", true);
                        fileWriter.Write(k + "\t");
                        fileWriter.Write(b + "\t");
                        fileWriter.Write(result1 + "\t");
                        fileWriter.Write(result2 + "\t");
                        fileWriter.WriteLine(result3);
                        fileWriter.Close();
                    }
                }
            }

            //最良値とその時のパラメータを保存（最良値のみ記録）
            fileWriter = new StreamWriter(file.FILENAME_PREATC_BESTPARA, true);
            fileWriter.Write(fNum + "\t");
            fileWriter.Write(bestK + "\t");
            fileWriter.Write(bestB + "\t");
            fileWriter.WriteLine(bestResult);
            fileWriter.Close();

            //探索に使うパラメータを設定
            BASE_ATC.ATC_K = bestK;
            BASE_ATC.ATC_B = bestB;
            BASE_OT.PER_OTRATIO = BASE_OT.PER_OTRATIO_MIN + bestC;
        }





    }
}