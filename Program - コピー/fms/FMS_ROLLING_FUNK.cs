using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace fms
{
    public class ROLLING_FUNC : LAN
    {
        //ストップウォッチを作成する
        Stopwatch Stopwatch = new Stopwatch();
        TimeSpan CalTime;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="form"></param>
        public ROLLING_FUNC(GANTT_FORM form) : base(form) { }//基本クラスの関数でオブジェクトの共通化を行う

        /// <summary>
        /// 自動でローリングスケジュールのパラメータを決定する
        /// </summary>
        public void StartAutoParameter()
        {
            //出力するために結果ファイルを空にする
            UTIL.ResetDirectoryRollingFunc(file);

            //結果ファイル
            fileWriter = new StreamWriter(file.FILENAME_ROLLING_RESULT, true, Encoding.GetEncoding("SHIFT_JIS"));
            RecordFileFormat(fileWriter);//ファイルにフォーマットを出力する

            //計算時間ファイル
            fileWriter = new StreamWriter(file.FILENAME_ROLLING_CALTIME, true, Encoding.GetEncoding("SHIFT_JIS"));
            RecordFileFormat(fileWriter);//ファイルにフォーマットを出力する

            //平均ジョブ数ファイル
            fileWriter = new StreamWriter(file.FILENAME_ROLLING_JOBNUM, true, Encoding.GetEncoding("SHIFT_JIS"));
            RecordFileFormat(fileWriter);//ファイルにフォーマットを出力する

            //分割ファイル数
            fileWriter = new StreamWriter(file.FILENAME_ROLLING_FILENUM, true, Encoding.GetEncoding("SHIFT_JIS"));
            RecordFileFormat(fileWriter);//ファイルにフォーマットを出力する


            //パラメータを変えてシミュレーションを行う．
            for (int deltaF = BASE_ROLLING.DELTA_F_MIN; deltaF <= BASE_ROLLING.DELTA_F_MAX; deltaF += BASE_ROLLING.DELTA_F_RANGE)
            {
                //Δfの値を結果ファイルに出力する
                fileWriter = new StreamWriter(file.FILENAME_ROLLING_RESULT, true, Encoding.GetEncoding("SHIFT_JIS"));
                fileWriter.Write("\n" + deltaF + "\t");
                fileWriter.Close();

                //Δfの値を計算結果ファイルに出力する
                fileWriter = new StreamWriter(file.FILENAME_ROLLING_CALTIME, true, Encoding.GetEncoding("SHIFT_JIS"));
                fileWriter.Write("\n" + deltaF + "\t");
                fileWriter.Close();

                //Δfの値を平均ジョブ数ファイルに出力する
                fileWriter = new StreamWriter(file.FILENAME_ROLLING_JOBNUM, true, Encoding.GetEncoding("SHIFT_JIS"));
                fileWriter.Write("\n" + deltaF + "\t");
                fileWriter.Close();

                //Δfの値を分割ファイル数ファイルに出力する
                fileWriter = new StreamWriter(file.FILENAME_ROLLING_FILENUM, true, Encoding.GetEncoding("SHIFT_JIS"));
                fileWriter.Write("\n" + deltaF + "\t");
                fileWriter.Close();

                //Δtを変更しながら行う
                for (int deltaT = BASE_ROLLING.DELTA_T_MIN; deltaT <= deltaF; deltaT += BASE_ROLLING.DELTA_T_RANGE)
                {
                    Console.WriteLine("deltaF：" + deltaF + "\tdeltaT：" + deltaT);

                    //ローリングスケジューリングのファイル数とジョブをリセットする
                    BASE_ROLLING.ROLLING_FILE_NUM = 0;
                    BASE_ROLLING.SUM_TOTAL_JOB = 0;

                    //計算時間を測定する
                    UTIL.RestartCalTime(Stopwatch);

                    //パラメータを設定
                    BASE_ROLLING.DELTA_F = deltaF;
                    BASE_ROLLING.DELTA_T = deltaT;

                    //ディスパッチングルール（ローリングスケジューリングで結果をとる）
                    gcf.StartDISP();

                    //結果を結果ファイルに出力する
                    fileWriter = new StreamWriter(file.FILENAME_ROLLING_RESULT, true, Encoding.GetEncoding("SHIFT_JIS"));
                    fileWriter.Write(Math.Round(gcf.simulator.hostComputer.MainResult, 2).ToString() + "\t");
                    fileWriter.Close();

                    //計算時間を出力する
                    CalTime = UTIL.ReturnCalTime(Stopwatch);
                    fileWriter = new StreamWriter(file.FILENAME_ROLLING_CALTIME, true, Encoding.GetEncoding("SHIFT_JIS"));
                    fileWriter.Write(CalTime.Hours + "時間" + CalTime.Minutes + "分" + CalTime.Seconds + "秒\t");
                    fileWriter.Close();

                    //Δfの値を平均ジョブ数ファイルに出力する
                    fileWriter = new StreamWriter(file.FILENAME_ROLLING_JOBNUM, true, Encoding.GetEncoding("SHIFT_JIS"));
                    fileWriter.Write(Math.Round(BASE_ROLLING.SUM_TOTAL_JOB / BASE_ROLLING.ROLLING_FILE_NUM, 2) + "\t");
                    fileWriter.Close();

                    //Δfの値を分割ファイル数ファイルに出力する
                    fileWriter = new StreamWriter(file.FILENAME_ROLLING_FILENUM, true, Encoding.GetEncoding("SHIFT_JIS"));
                    fileWriter.Write(BASE_ROLLING.ROLLING_FILE_NUM + "\t");
                    fileWriter.Close();
                }
            }
        }

        /// <summary>
        /// ファイルのフォーマットに従ってファイルに出力する
        /// </summary>
        /// <param name="fileWriter"></param>
        private void RecordFileFormat(StreamWriter fileWriter)
        {
            //ΔtとΔfを書く
            fileWriter.WriteLine("\tΔt");
            fileWriter.Write("Δf\t");

            //Δtの値を記述する
            for (int deltaT = BASE_ROLLING.DELTA_T_MIN; deltaT <= BASE_ROLLING.DELTA_F_MAX; deltaT += BASE_ROLLING.DELTA_T_RANGE)
            {
                fileWriter.Write(deltaT + "\t");
            }
            fileWriter.Close();
        }
    }
}
