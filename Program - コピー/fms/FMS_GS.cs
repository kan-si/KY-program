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
    public class GS : LAN
    {
        public GS(GANTT_FORM form) : base(form)
        {

            /********オブジェクト生成とオブジェクトの共通化************/
            simulator = new SIM(gcf);
            hostComputer = simulator.hostComputer;
            /**********************************************************/

        }


        public class WeightResult
        {
            public double Weight1;
            public double Weight2;
            public int DeltaT;
            public int DeltaF;
            public double Result;
        }
        
        Random random = new Random();
        Stopwatch stopwatch = new Stopwatch();
        TimeSpan CalTime;

        public void Learn_GS()  //★線形結合の重みをグリッドサーチで探索
        {
            double searchResult, currentResult, BestResult, avepreserchResult;


            //初期値に大きい数を設定する．
            searchResult = double.MaxValue;
            currentResult = double.MaxValue;
            BestResult = double.MaxValue;


            //ガントチャート表示なし
            simulator.CanDrawGantt = false;

            //最良の重み
            double[] BestBayesPara = new double[2];

            //結果を保存するリスト
            List<WeightResult> tearesults = new List<WeightResult>();

            //ディレクトリの初期化
            UTIL.ResetDirectory(file.FOLDANAME_GS_TEA_RESULT);



            BASE.FILE_MAX = BASE_LC.TEA_FILE_MAX;
            BASE.JOB_MAX = BASE_LC.TEA_JOB_MAX;
            BASE.MACHINE_MAX = BASE_LC.TEA_MACHINE_MAX;
            BASE.PROCESS_MAX = BASE_LC.TEA_MACHINE_MAX;

            double SearBestResult = double.MaxValue;

            //探索の中で一番良い結果を出した重みのコピー
            double[] SearBestBayesPara = new double[2];

            BASE_LC.LCWEIGHT[0] = BASE_LC.WEIGHT1_MIN;
            BASE_LC.LCWEIGHT[1] = BASE_LC.WEIGHT2_MIN;

            //探索で一番良いΔＴΔFのコピー

            int SearBestDeltaT = 0;
            int SearBestDeltaF = 0;

            BASE_ROLLING.DELTA_T = BASE_LC.DELTA_T_MIN;
            BASE_ROLLING.DELTA_F = BASE_LC.DELTA_F_MIN;

            if (BASE_LC.LC_SERCHMODE)
            {

                Console.WriteLine("線形結合関数をグリッドサーチします.");

                //グリッドサーチ開始(評価関数とローリングΔFΔTを変更する）

                for (int searchNum1 = 0; searchNum1 <= BASE_LC.WEIGHT1_CHANGENUM; searchNum1++)
                {
                    for (int searchNum2 = 0; searchNum2 <= BASE_LC.WEIGHT2_CHANGENUM; searchNum2++)
                    {
                        for (int deltaT_changenum = 0; deltaT_changenum <= BASE_LC.DELTA_T_CHANGENUM; deltaT_changenum++)
                        {
                            for (int deltaF_changenum = 0; deltaF_changenum <= BASE_LC.DELTA_F_CHANGENUM; deltaF_changenum++)
                            {

                                Console.WriteLine("\n■■■ 線形結合の重みをグリッドサーチ  変更回数　重み１({0})-重み２({1})-ΔT({2})-ΔF({3})回目", searchNum1, searchNum2, deltaT_changenum, deltaF_changenum);
                                //---------------訓練用問題のシミュレーション開始---------------//               　　
                                //Console.WriteLine("---------------訓練用問題のシミュレーション開始---------------");                    
                                //訓練用問題に変更             
                                FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEA, file.FOLDANAME_TESTPARTS, true);
                                //計算時間計測開始
                                UTIL.RestartCalTime(stopwatch);

                                //**********  重みの更新 *************//
                                NewSerchWeights(searchNum1, searchNum2);
                                //********** ΔTΔFの更新　**********//
                                NewSerchdelta(deltaT_changenum, deltaF_changenum);

                                //**************** 訓練用問題を解く ********************//
                                simulator.SolProblem_LC();
                                //*************** 訓練用問題のシミュレーション終了 ***************//
                                Console.WriteLine("---------------訓練用問題のシミュレーション終了---------------");
                                //計算時間計測終了
                                CalTime = UTIL.ReturnCalTime(stopwatch);
                                //---------------探索状況の確認---------------//

                                if (BASE.FILE_MAX == 1)
                                {
                                    searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
                                }
                                else
                                {
                                    //ファイルに出力
                                    searchResult = simulator.gcf.hostComputer.MainResult;

                                    fileWriter = new StreamWriter(file.FILENAME_GS_TEA_RESULT, true, Encoding.GetEncoding("SHIFT_JIS"));
                                    fileWriter.Write(BASE_LC.LCWEIGHT[0] + "\t");
                                    fileWriter.Write(BASE_LC.LCWEIGHT[1] + "\t");
                                    fileWriter.Write(BASE_ROLLING.DELTA_T + "\t");
                                    fileWriter.Write(BASE_ROLLING.DELTA_F + "\t");
                                    fileWriter.Write(searchResult + "\t");
                                    fileWriter.Write(CalTime.Minutes + "\t" + "分" + "\t" + CalTime.Seconds + "\t" + "秒");
                                    fileWriter.WriteLine();
                                    fileWriter.Close();

                                    tearesults.Add(new WeightResult
                                    {
                                        Weight1 = BASE_LC.LCWEIGHT[0],
                                        Weight2 = BASE_LC.LCWEIGHT[1],
                                        DeltaT = BASE_ROLLING.DELTA_T,
                                        DeltaF = BASE_ROLLING.DELTA_F,
                                        Result = searchResult,
                                    });
                                }


                                //最小値が更新された場合のみ重みを保存
                                if (searchResult < SearBestResult)
                                {
                                    Console.WriteLine("{0} < {1} ◎ 解が改善し，ベストを更新しました．", searchResult, SearBestResult);
                                    currentResult = searchResult;
                                    SearBestBayesPara = (double[])BASE_LC.LCWEIGHT.Clone();
                                    SearBestDeltaT = BASE_ROLLING.DELTA_T;
                                    SearBestDeltaF = BASE_ROLLING.DELTA_F;
                                    SearBestResult = searchResult;

                                }



                                //***************探索状況の確認終了***************//
                                Console.WriteLine("この結果の重みは 1 = {0}, 2 = {1},ΔT　={2},ΔF = {3} です", BASE_LC.LCWEIGHT[0], BASE_LC.LCWEIGHT[1], BASE_ROLLING.DELTA_T, BASE_ROLLING.DELTA_F);
                                Console.WriteLine("\n★ BestResult = {0},1 = {1},2 ={2}", SearBestResult, SearBestBayesPara[0], SearBestBayesPara[1]);
                            }
                        }
                    }
                }

                //最適な重みとΔTΔFの格納
                BASE_LC.LCWEIGHT = SearBestBayesPara;
                BASE_ROLLING.DELTA_T = SearBestDeltaT;
                BASE_ROLLING.DELTA_F = SearBestDeltaF;

                Console.WriteLine("最適な重みは1 = {0},2 = {1},ΔT　={2},ΔF = {3}でした．\n\n", BASE_LC.LCWEIGHT[0], BASE_LC.LCWEIGHT[1], BASE_ROLLING.DELTA_T, BASE_ROLLING.DELTA_F);
            }


            ///評価用問題を解く
            Console.WriteLine("重み,1 = {0},2 = {1},ΔT　={2},ΔF = {3}で評価用問題を解きます．", BASE_LC.LCWEIGHT[0], BASE_LC.LCWEIGHT[1], BASE_ROLLING.DELTA_T, BASE_ROLLING.DELTA_F);
            FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEST, file.FOLDANAME_TESTPARTS, true);
            BASE.FILE_MAX = BASE_LC.TEST_FILE_MAX;
            BASE.JOB_MAX = BASE_LC.TEST_JOB_MAX;
            BASE.MACHINE_MAX = BASE_LC.TEST_MACHINE_MAX;
            BASE.PROCESS_MAX = BASE_LC.TEST_MACHINE_MAX;
            BASE_ROLLING.ORIGINAL_JOB_MAX = BASE.JOB_MAX;
            BASE_LC.SOL_PROBLEM = true;
            simulator.SolProblem_LC();

            if (BASE.FILE_MAX == 1)
            {
                searchResult = simulator.gcf.hostComputer.EvaFunctions[0];
            }
            else
            {
                searchResult = simulator.gcf.hostComputer.MainResult;
            }

            BASE_LC.LCWEIGHT = (double[])BestBayesPara.Clone();
            BestResult = searchResult;

            //使用した問題を削除
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
        }



        public void NewSerchWeights(int SearchNum1, int SearchNum2)
        {
            if(BASE_LC.RANDAM_SERCH)//ランダムサーチ
            {
                BASE_LC.LCWEIGHT[0] = BASE_LC.WEIGHT1_MIN + (BASE_LC.WEIGHT1_MAX - BASE_LC.WEIGHT1_MIN) * random.NextDouble();
                BASE_LC.LCWEIGHT[1] = BASE_LC.WEIGHT2_MIN + (BASE_LC.WEIGHT2_MAX - BASE_LC.WEIGHT2_MIN) * random.NextDouble();
            }
            else
            {
                //グリッドサーチ
                BASE_LC.LCWEIGHT[0] = BASE_LC.WEIGHT1_MIN + BASE_LC.WEIGHT1_RANGE * SearchNum1;
                BASE_LC.LCWEIGHT[1] = BASE_LC.WEIGHT2_MIN + BASE_LC.WEIGHT2_RANGE * SearchNum2;
            }            

        }


        public void NewSerchdelta(int DELTA_T_CHANGENUM, int DELTA_F_CHANGENUM)
        {

            BASE_ROLLING.DELTA_T = BASE_LC.DELTA_T_MIN + BASE_LC.DELTA_T_RANGE * DELTA_T_CHANGENUM;
            BASE_ROLLING.DELTA_F = BASE_LC.DELTA_F_MIN + BASE_LC.DELTA_F_RANGE * DELTA_F_CHANGENUM;


        }




    }
}
