using System;
using System.IO;
using System.Text;

namespace fms
{
    public class INTEGER_PROGRAMMING
    {
        int big_my = BASE.big_number; //●ビッグＭ法の変数Ｍの値。ここで入力する

        JOB job_root_ptr;
        FILE file = new FILE();
        JOB[] jobs;

        int machine_max = 0;
        int job_max = 0;
        int process_max = 0;
        int[] machine_repeat_num; //その機械を使う工程の数
        int[,,] same_machine_ij; //同じ機械で処理されるジョブ番号(0)と工程番号(1)を順に格納している。


        /// <summary>
        /// LPファイルを作成する（作業者考慮なし）
        /// </summary>
        internal void make_lp_file()
        {
            int file_num = 0;
            int file_max;
            StreamWriter fout;
            string fileName = file.FILENAME_LP_FILE_PARTS;

            file_max = BASE.FILE_MAX;

            for (file_num = 0; file_num < file_max; file_num++)
            {
                fileName = file.FILENAME_LP_FILE_PARTS;
                //●ジョブ情報の読み込み
                set_up_job(file_num);

                fileName += file_num + ".lp";
                fout = new StreamWriter(fileName, false);

                write_MINIMAIZE_WHEIGHTED_TIME(fout);

                Console.WriteLine("LPファイル{0}を作成完了", file_num);
            }
        }

        //*****************************************************************************************
        /// <summary>
        /// 重み付き納期遅れ時間最小化
        /// </summary>
        /// <param name="fout"></param>
        /// <param name="mode"></param>
        /// ***************************************************************************************
        private void write_MINIMAIZE_WHEIGHTED_TIME(StreamWriter fout)
        {
            /******************目的関数******************/
            //●目的関数の書き出し
            write_minimaize_wheighted_time_function(fout);

            /******************制約条件******************/
            fout.WriteLine("subject to");

            //●投入時刻制約の書き出し
            write_arrival(fout);

            //●処理順序の制約の書き出し
            write_process_sequence(fout);

            //●納期遅れの書き出し
            write_tardiness(fout);

            //●納期遵守制約の書き出し
            //write_keep_up_duedate(fout);

            //●機械制約の書き出し
            write_machine_constraint(fout);

            /******************変数宣言******************/
            fout.WriteLine("binary");

            //●変数の入力
            //write_variable_x(fout);
            write_variable_y(fout);
            //write_variable_z(fout, operator_max);

            /******************終了宣言******************/
            fout.WriteLine("end");
            fout.Close();
            destruct();
        }


        //**************************************************************************
        /// <summary>
        /// 納期遅れを書き出す。
        /// </summary>
        /// <param name="fout"></param>
        /// ************************************************************************
        private void write_tardiness(StreamWriter fout)
        {//各ジョブの納期遅れは0以上
            JOB jtmp_ptr = job_root_ptr;
            while (jtmp_ptr != null)
            {
                fout.WriteLine("TD({0}) >= 0", jtmp_ptr.JobNum);
                jtmp_ptr = jtmp_ptr.right;
            }

            jtmp_ptr = job_root_ptr;
            PROCESS ptmp_ptr = null;
            while (jtmp_ptr != null)
            {
                ptmp_ptr = jtmp_ptr.GetProcess(jtmp_ptr.TotalProcessNum);
                fout.WriteLine("c({0},{1},{2},{3}) - TD({0}) <= {4}",
                    jtmp_ptr.JobNum, jtmp_ptr.TotalProcessNum,
                    ptmp_ptr.ProcessMachineNum, ptmp_ptr.ProcessTime, jtmp_ptr.DueDate);
                jtmp_ptr = jtmp_ptr.right;
            }
        }

        //*******************************************************************************
        /// <summary>
        /// 重み付き納期遅れ時間最小化の目的関数をファイルに書き出す。
        /// </summary>
        /// <param name="fout"></param>
        /// *****************************************************************************
        private void write_minimaize_wheighted_time_function(StreamWriter fout)
        {
            JOB jtmp_ptr = job_root_ptr;
            int i, j;
            fout.WriteLine("minimize");

            for (i = 0; i < job_max; i++)
            {
                for (j = 1; j < jtmp_ptr.TotalProcessNum + 1; j++)
                {
                    fout.Write("c({0},{1},{2},{3}) + ", i, j,
                        jtmp_ptr.GetProcess(j).ProcessMachineNum, jtmp_ptr.GetProcess(j).ProcessTime);
                }
                jtmp_ptr = jtmp_ptr.right;
            }
            jtmp_ptr = job_root_ptr;
            for (i = 0; i < job_max - 1; i++)//重み付き納期遅れ時間
            {
                fout.Write(jtmp_ptr.DuePenalty + "000000 TD({0}) + ", i);
                jtmp_ptr = jtmp_ptr.right;
            }
            fout.WriteLine(jtmp_ptr.DuePenalty + "000000 TD({0}) ", i);

        }

        //*************************************************************************
        /// <summary>
        /// 変数yの書き出し
        /// </summary>
        /// <param name="fout"></param>
        /// ***********************************************************************
        private void write_variable_y(StreamWriter fout)
        {
            int i1, j1, i2, j2;
            for (int m = 1; m <= machine_max; m++)
            {
                for (int r1 = 1; r1 <= machine_repeat_num[m] - 1; r1++)
                {
                    for (int r2 = r1 + 1; r2 <= machine_repeat_num[m]; r2++)
                    {
                        i1 = same_machine_ij[r1, m, 0];
                        i2 = same_machine_ij[r2, m, 0];
                        if (i1 != i2)  //i1とi2(ジョブ番号)が同じならば、r2を次の同じ機械の工程を持ってくる。
                        {//ジョブ選択の決定変数y(i1j1,i2j2)の入力
                            j1 = same_machine_ij[r1, m, 1];
                            j2 = same_machine_ij[r2, m, 1];
                            fout.WriteLine("y({0}{1},{2}{3})", i1, j1, i2, j2);
                        }
                    }
                }
            }
        }

        //*************************************************************************
        /// <summary>
        /// 機械制約の書き出し
        /// </summary>
        /// <param name="fout"></param>
        /// ***********************************************************************
        private void write_machine_constraint(StreamWriter fout)
        {
            JOB jtmp_ptr;
            PROCESS ptmp_ptr = null;
            JOB jtmp_ptr1, jtmp_ptr2;
            PROCESS ptmp_ptr1, ptmp_ptr2;
            int i1, j1, i2, j2;

            machine_repeat_num = new int[machine_max + 1];
            same_machine_ij = new int[job_max * process_max + 10, machine_max + 1, 2];

            for (int m = 1; m <= machine_max; m++)
            {
                jtmp_ptr = job_root_ptr;
                machine_repeat_num[m] = 0;
                while (jtmp_ptr != null)
                {
                    for (int p = 1; p <= jtmp_ptr.TotalProcessNum; p++)
                    {
                        ptmp_ptr = jtmp_ptr.GetProcess(p);
                        if (ptmp_ptr.ProcessMachineNum == m)
                        {
                            machine_repeat_num[m]++;
                            same_machine_ij[machine_repeat_num[m], m, 0] = jtmp_ptr.JobNum;
                            same_machine_ij[machine_repeat_num[m], m, 1] = p;
                        }
                    }
                    jtmp_ptr = jtmp_ptr.right;
                }
            }

            for (int m = 1; m <= machine_max; m++)
            {
                for (int r1 = 1; r1 <= machine_repeat_num[m] - 1; r1++)
                {
                    for (int r2 = r1 + 1; r2 <= machine_repeat_num[m]; r2++)
                    {
                        i1 = same_machine_ij[r1, m, 0];
                        i2 = same_machine_ij[r2, m, 0];
                        jtmp_ptr1 = jobs[i1];
                        jtmp_ptr2 = jobs[i2];

                        if (i1 != i2)  //i1とi2(ジョブ番号)が同じならば、r2を次の同じ機械の工程を持ってくる。
                        {
                            j1 = same_machine_ij[r1, m, 1];
                            j2 = same_machine_ij[r2, m, 1];
                            ptmp_ptr1 = jtmp_ptr1.GetProcess(j1);
                            ptmp_ptr2 = jtmp_ptr2.GetProcess(j2);
                            fout.WriteLine("{9} y({0}{1},{4}{5}) + c({0},{1},{2},{3}) - c({4},{5},{6},{7}) >= {8}", 
                                i1, j1, ptmp_ptr1.ProcessMachineNum, ptmp_ptr1.ProcessTime, 
                                i2, j2, ptmp_ptr2.ProcessMachineNum, ptmp_ptr2.ProcessTime, ptmp_ptr1.ProcessTime, big_my);
                            fout.WriteLine("- {9} y({0}{1},{4}{5}) + c({4},{5},{6},{7}) - c({0},{1},{2},{3}) >= {8}", 
                                i1, j1, ptmp_ptr1.ProcessMachineNum, ptmp_ptr1.ProcessTime,
                                i2, j2, ptmp_ptr2.ProcessMachineNum, ptmp_ptr2.ProcessTime, ptmp_ptr2.ProcessTime - big_my, big_my);

                        }
                    }
                }
            }
        }

        //*************************************************************************
        /// <summary>
        /// 工程の処理順序制約の書き出し
        /// </summary>
        /// <param name="fout"></param>
        /// ***********************************************************************
        private void write_process_sequence(StreamWriter fout)
        {
            JOB jtmp_ptr = job_root_ptr;
            PROCESS ptmp_ptr1 = null;
            PROCESS ptmp_ptr2 = null;

            while (jtmp_ptr != null)
            {
                for (int p = 2; p <= jtmp_ptr.TotalProcessNum; p++)
                {
                    ptmp_ptr1 = jtmp_ptr.GetProcess(p - 1);
                    ptmp_ptr2 = jtmp_ptr.GetProcess(p);
                    fout.WriteLine("c({0},{1},{2},{3}) - c({0},{4},{5},{6}) >= {7}",
                        jtmp_ptr.JobNum, p, ptmp_ptr2.ProcessMachineNum, ptmp_ptr2.ProcessTime, p - 1,
                        ptmp_ptr1.ProcessMachineNum, ptmp_ptr1.ProcessTime, ptmp_ptr2.ProcessTime);
                }
                jtmp_ptr = jtmp_ptr.right;
            }
        }

        //*************************************************************************
        /// <summary>
        /// 投入時刻制約の書き出し
        /// </summary>
        /// <param name="fout"></param>
        /// ***********************************************************************
        private void write_arrival(StreamWriter fout)
        {
            JOB jtmp_ptr = job_root_ptr;
            PROCESS ptmp_ptr = null;
            while (jtmp_ptr != null)
            {
                ptmp_ptr = jtmp_ptr.GetProcess(1);
                fout.WriteLine("c({0},1,{1},{2}) >= {3}", 
                    jtmp_ptr.JobNum, ptmp_ptr.ProcessMachineNum, ptmp_ptr.ProcessTime,
                    jtmp_ptr.ArrivalTime + ptmp_ptr.ProcessTime);
                jtmp_ptr = jtmp_ptr.right;
            }
        }

        //**********************************************************
        /// <summary>
        /// ジョブの初期化
        /// </summary>
        /// ********************************************************
        private void destruct()
        {
            job_root_ptr = null;
            machine_max = 0;
        }

        //**********************************************************
        /// <summary>
        /// パーツファイルの読み込み
        /// </summary>
        /// <param name="file_num"></param>
        /// ********************************************************
        private void set_up_job(int file_num)
        {
            string PartsFileName;
            string num;
            int i, ProcessNum, k;
            int due_max = 0;


            int arrival, alter_num;
            int MachineNum, ProcessTime, time2;

            JOB new_ptr, cur_ptr = null;

            StreamReader fileReader;
            PartsFileName = file.FILENAME_TESTPARTS;
            num = file_num.ToString();
            PartsFileName += num + ".dat";
            fileReader = new StreamReader(PartsFileName, Encoding.GetEncoding("Shift_JIS"));
            FileNextReader nextReader = new FileNextReader(fileReader);

            //ジョブ数の読み込み
            job_max = Int32.Parse(nextReader.NextRead());

            jobs = new JOB[job_max];

            //ジョブデータを登録する
            for (i = 0; i < job_max; i++)
            {
                //ジョブ用の新規メモリ作成
                new_ptr = new JOB();
                new_ptr.right = null;
                new_ptr.left = null;

                if (job_root_ptr == null) job_root_ptr = new_ptr;
                else
                {
                    cur_ptr.right = new_ptr;
                    new_ptr.left = cur_ptr;
                }
                cur_ptr = new_ptr;

                new_ptr.JobNum = int.Parse(nextReader.NextRead());
                if (i != new_ptr.JobNum)
                {
                    Console.WriteLine("ジョブ番号が不連続です．in setup job(HOST_COMPUTER)");
                }
                // 実際の部品名を使ったりする時は使う
                nextReader.NextRead();
                nextReader.NextRead();
                new_ptr.TotalProcessNum = int.Parse(nextReader.NextRead());//工程数格納
                if (process_max < new_ptr.TotalProcessNum) process_max = new_ptr.TotalProcessNum;
                arrival = Int32.Parse(nextReader.NextRead());

                // 普通の部品
                new_ptr.ArrivalTime = arrival;

                new_ptr.DueDate=int.Parse(nextReader.NextRead());
                nextReader.NextRead();
                new_ptr.DuePenalty = double.Parse(nextReader.NextRead());
                if (due_max < new_ptr.DueDate) due_max = new_ptr.DueDate;


                for (ProcessNum = 1; ProcessNum <= new_ptr.TotalProcessNum; ProcessNum++)
                {
                    alter_num = Int32.Parse(nextReader.NextRead());//処理可能機械数 
                    new_ptr.Processes[ProcessNum].ProcessDueDate = int.Parse(nextReader.NextRead());
                    nextReader.NextRead(); // タスクパターン

                    for (k = 0; k < alter_num; k++)
                    {
                        MachineNum = Int32.Parse(nextReader.NextRead());
                        ProcessTime = Int32.Parse(nextReader.NextRead());
                        time2 = ProcessTime;

                        new_ptr.SetProcessInfo(ProcessNum, MachineNum, ProcessTime);
                        if (machine_max < MachineNum) machine_max = MachineNum;
                    }
                }
                // ジョブ番号からジョブ情報を呼び出せるようにする
                jobs[i] = new_ptr;
            }
            fileReader.Close();
        }
    }
}
