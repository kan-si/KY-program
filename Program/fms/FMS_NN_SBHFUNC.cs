using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using Microsoft.VisualBasic.FileIO;
using System;

namespace fms
{
    public class NN_EXECUTE : LAN
    {
        //保存用
        private TimeSpan[,] SaveTimeSpans = new TimeSpan[BASE_NNFUNC.UPDATE_MAX, 4];
        private TimeSpan AutoCalTime;
        public static double[,] SaveResults = new double[BASE_NNFUNC.UPDATE_MAX, 4];

        //計算時間測定用
        Stopwatch stopWatchAuto = new Stopwatch();
        Stopwatch stopWatchSeparate = new Stopwatch();

        public NN_EXECUTE(GANTT_FORM form) : base(form) { }

        public void AutoNN()
        {
            switch (BASE_NN.SOL_PROBLEM_MODE)
            {
                case BASE_NN.SELECT_JOB:

                    if (BASE_SBH.LEARNING_MODE == BASE.ON)
                    {
                        CreateTeaData();
                        StartLearn();
                    }
                    else
                    {
                        BASE_SBH.SOLVE_NN_MODE = BASE.ON;
                        gcf.SetCurMode(GANTT_BASE.NNT_MODE);
                        gcf.Start();

                        //評価用問題を解く
                        FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_EVA1, file.FOLDANAME_TESTPARTS, true);
                        BASE_NN.SOL_MODE = BASE.OFF;
                        gcf.SetCurMode(GANTT_BASE.SBH_MODE);
                        gcf.Start();
                    }
                    break;

                case BASE_NN.FUNCTION:
                    gcf.SetCurMode(GANTT_BASE.NNT_MODE);
                    gcf.Start();
                    break;
            }
        }

        private void CreateTeaData()
        {
            //訓練用問題に変更
            FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEA, file.FOLDANAME_TESTPARTS, true);
            BASE.SELECT_RULE = BASE.DISP_GI;
            BASE_DISP_GI.GI_MODE = BASE.ON;
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
            gcf.SetCurMode(GANTT_BASE.SBH_MODE);
            gcf.Start();
            BASE_SBH.LEARNING_MODE = BASE.OFF;
            //使用した問題を削除
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
        }

        private void StartLearn()
        {
            BASE_NN.NNT_METHOD = BASE_NN.NNT_LEARN;

            //テスト用問題に変更
            FileSystem.CopyDirectory(file.FOLDANAME_PROBLEM_TEST, file.FOLDANAME_TESTPARTS, true);
            BASE_SBH.SOLVE_NN_MODE = BASE.ON;
            //ファイル数を読取る
            BASE.FILE_MAX = Directory.GetFiles(file.FOLDANAME_TESTPARTS).Length;
            BASE.RECIPROCAL_FILE_MAX = 1.0 / BASE.FILE_MAX;
            gcf.SetCurMode(GANTT_BASE.NNT_MODE);
            gcf.Start();
            //使用した問題を削除
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
        }

        /// <summary>
        /// ベストのBPトライアル
        /// </summary>
        /// <returns></returns>
        private int CalBestBPTraialNum()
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
            return besTrialNum;
        }
    }
}
