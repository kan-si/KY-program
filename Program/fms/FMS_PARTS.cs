using System;
using System.IO;
using System.Text;

namespace fms
{
    /// <summary>
    /// class FMS_PARTS
    /// パーツファイル作成クラス
    /// </summary>
    public class PARTS
    {
        /// <summary>
        /// クラス変数
        /// </summary>
        private FILE file;
        private JOB curJob;
        private Random Random;
        private PROCESS[] processes;

        /// <summary>
        /// 工程納期決定法
        /// </summary>
        public int PROCESS_DUE_DATE_MODE;
        public const int BACK_CALCULATION = 1;
        public const int PROPORTIONAL_DISTRIBUTION = 2;

        ///ボトルネック度，工程の中で7割を2機械で処理する問題
        public int BottleNeckRate = 7;

        ///<summary>
        ///問題作成用
        ///<summary>
        public int GeneratePartsMode;
        public const int BottleNeckMachine = 1;
        public const int PassSameMachine = 2;
        public const int NotPassSameMachine = 3;
        public const int BottleNeckMachine1 = 4;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PARTS()
        {
            file = new FILE();
        }

        /// <summary>
        /// 部品ファイルを作成する
        /// </summary>
        public void CreateParts()
        {
            int TimeSeed;            
            int Dt1 = BASE_OT.DT1;
            int Dt2 = BASE_OT.DT2;
            int Dt3 = BASE_OT.DT3;
            int Dt = BASE_OT.DT;


            //シード値を現在時刻とする．（システムクロックに基づいてシード値を決定している）
            Random = new Random();
            TimeSeed = Random.Next();

            //ファイルを作成する
            for (int fNum = 0; fNum < BASE.FILE_MAX; fNum++)
            {
                int ArrivalTime = 0;
                int DAY = 0;
                //書き込みファイルを作成
                StreamWriter fileWriter = new StreamWriter(file.FILENAME_TESTPARTS + fNum + ".dat", false, Encoding.GetEncoding("Shift_JIS"));

                //総ジョブ数
                fileWriter.WriteLine(BASE.JOB_MAX);

                //日本語で情報を残しておく
                fileWriter.WriteLine("ジョブ番号" + "\t" + "ID番号" + "\t" + "部品名" + "\t" + "総工程数" + "\t" +
                    "到着時間" + "\t" + "納期" + "\t" + "ロット" + "\t" + "コスト");
                fileWriter.WriteLine("処理可能機械台数" + "\t" + "工程納期" + "\t" + "タスクパターン");
                fileWriter.WriteLine("\t" + "処理機械" + "\t" + "処理時間");

                //部品ファイルごとにseed値を変化させる
                Random = new Random(TimeSeed + fNum * fNum);

                //ジョブを作成する
                for (int jNum = 0; jNum < BASE.JOB_MAX; jNum++)
                {
                    //オブジェクト生成
                    curJob = new JOB();

                    //ジョブ番号
                    curJob.JobNum = jNum;

                    //総工程数
                    curJob.TotalProcessNum = Random.Next(BASE.PROCESS_MIN, BASE.PROCESS_MAX + 1);

                    //到着時刻
                    processes = curJob.Processes;
                   

                    if (jNum < BASE.INITIAL_NUM)
                    {
                        ArrivalTime = 0;
                    }
                    else
                    {
                        if(BASE_OT.OVERTIME_MODE)//非稼働時間帯にジョブの到着を起こさない
                        {
                            ArrivalTime += UTIL.expo(1.0 / BASE.ARRIVAL_INTERVAL);
                            if (DAY * Dt + Dt1 < ArrivalTime)
                            {
                                DAY++;
                                //はみ出した分を次の日に持ち越し
                                ArrivalTime += Dt2 + Dt3;  
                            }

                        }
                        else
                        {
                            ArrivalTime += UTIL.expo(1.0 / BASE.ARRIVAL_INTERVAL);
                        }
                    }
                    curJob.ArrivalTime = ArrivalTime;
                    processes[0].ProcessDueDate = curJob.ArrivalTime;

                    //各工程の情報を決定する
                    DetermineProcessInfo();

                    //部品の納期決定
                    curJob.DueRatio = Random.Next((int)(BASE.DUE_MIN * 10.0), (int)(BASE.DUE_MAX * 10.0 + 1));
                    // まずは純粋な処理時間を計算
                    int simpleTotalTime = (int)Math.Floor(curJob.TotalProcessTime * curJob.DueRatio / 10.0);

                    if (BASE_OT.OVERTIME_MODE) //非稼働時間を考慮する場合
                    {
                        var result = CalculateDeadlineForEndOfSameDay(curJob.ArrivalTime, simpleTotalTime);
                        curJob.DueDate = result.finalDuedata;                       
                    }
                    else //非稼働時間を考慮しない単純な場合
                    {
                        curJob.DueDate = simpleTotalTime + curJob.ArrivalTime;
                    }


                    //そのジョブの部品の個数　何個まとめて一つのジョブ（ロット）とするか
                    curJob.Amount = 1;

                    //納期遅れに対する単位時間あたりのコスト
                    curJob.DuePenalty = Random.Next((int)BASE.DUE_PENALTY_MIN, (int)BASE.DUE_PENALTY_MAX + 1);

                    //工程納期の情報をジョブにセットしておく
                    DetermineProcessDueDate();

                    RecordPartsFile(fileWriter);
                }

                fileWriter.Close();

                //パーツファイルを保存
                Console.WriteLine(".....ファイル" + fNum + "作成終了.");
            }
        }

        /// <summary>
        /// 工程の情報を決定する
        /// </summary>
        public void DetermineProcessInfo()
        {
            bool EqualCheck;

            for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
            {
                processes[pNum].ProcessTime = Random.Next(BASE.PROCESS_TIME_MIN, BASE.PROCESS_TIME_MAX + 1);
                curJob.TotalProcessTime += processes[pNum].ProcessTime;

                do
                {
                    //チェックを初期化（同一機械チェック）
                    EqualCheck = false;

                    switch (GeneratePartsMode)
                    {
                        case BottleNeckMachine:
                            //処理機械を決定
                            if (Random.Next(1, 11) <= BottleNeckRate)
                            {
                                processes[pNum].ProcessMachineNum = Random.Next(1, BASE.MACHINE_MAX / 2 + 1);
                            }
                            else
                            {
                                processes[pNum].ProcessMachineNum = Random.Next(BASE.MACHINE_MAX / 2 + 1, BASE.MACHINE_MAX + 1);
                            }
                            break;
                        case PassSameMachine:
                            //処理機械を決定
                            processes[pNum].ProcessMachineNum = Random.Next(1, BASE.MACHINE_MAX + 1);
                            break;
                        case NotPassSameMachine:
                            //処理機械を決定
                            processes[pNum].ProcessMachineNum = Random.Next(1, BASE.MACHINE_MAX + 1);
                            for (int checkProcessNum = 1; checkProcessNum < pNum; checkProcessNum++)
                            {
                                if (processes[pNum].ProcessMachineNum == processes[checkProcessNum].ProcessMachineNum)
                                {
                                    EqualCheck = true;
                                }
                            }
                            break;
                        case BottleNeckMachine1:
                            int rand = Random.Next(1, 11);
                            if (rand <= 4)
                            {
                                processes[pNum].ProcessMachineNum = Random.Next(1, 3);
                            }
                            else if (4 < rand && rand <= 7)
                            {
                                processes[pNum].ProcessMachineNum = Random.Next(3, 5);
                            }
                            else if (7 < rand && rand <= 9)
                            {
                                processes[pNum].ProcessMachineNum = Random.Next(5, 7);
                            }
                            else
                            {
                                processes[pNum].ProcessMachineNum = Random.Next(7, 9);
                            }
                            break;
                    }
                } while (EqualCheck);
            }
        }

        /// <summary>
        /// 工程納期を決定する
        /// </summary>
        public void DetermineProcessDueDate()
        {
            switch (PROCESS_DUE_DATE_MODE)
            {
                //逆算決定法
                case BACK_CALCULATION:
                    for (int pNum = curJob.TotalProcessNum; pNum > 0; pNum--)
                    {
                        //最終工程なら，ジョブの納期を工程納期にする
                        if (pNum == curJob.TotalProcessNum)
                        {
                            processes[pNum].ProcessDueDate = curJob.DueDate;
                        }
                        //最終工程でなければ，ジョブの納期から逆算して工程納期を決定する
                        else
                        {
                            processes[pNum].ProcessDueDate =
                                processes[pNum + 1].ProcessDueDate - processes[pNum + 1].ProcessTime;
                        }
                    }
                    break;

                //比例分配決定法
                case PROPORTIONAL_DISTRIBUTION:
                    double Margin = curJob.DueDate - curJob.ArrivalTime;
                    for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
                    {
                        //最終工程なら，ジョブの納期を工程納期にする
                        if (pNum == curJob.TotalProcessNum)
                        {
                            processes[pNum].ProcessDueDate = curJob.DueDate;
                        }

                        //工程納期＝納期までの時間×ある工程の処理時間の割合
                        else
                        {
                            processes[pNum].ProcessDueDate =
                                (int)(Margin * processes[pNum].ProcessTime / curJob.TotalProcessTime + processes[pNum - 1].ProcessDueDate);
                        }
                    }
                    break;
            }

        }

        /// <summary>
        /// 非稼働時間を考慮して、正確な納期を計算
        /// </summary>
        /// <param name="arrivalTime">ジョブの到着時刻</param>
        /// <param name="requiredTime">ジョブに必要な正味の処理時間</param>
        /// <returns>全ての非稼働時間を考慮した、正確な完了時刻</returns>
        public int CalculateCorrectDueDate(int arrivalTime, int requiredTime)
        {
            int Dt = BASE_OT.DT;      // 1日の総時間
            int Dt1 = BASE_OT.DT1;    // 1日の稼働時間
            int Dt2 = BASE_OT.DT2;    // 残業時間 (このロジックでは未使用)
            int Dt3 = BASE_OT.DT3;    // 非稼働時間
            int nonWorkTime = Dt - Dt1; // 稼働時間以外の全ての時間

            int currentTime = arrivalTime;
            int remainingProcessTime = requiredTime;

            // 必要な処理時間がなくなるまでループ
            while (remainingProcessTime > 0)
            {
                int currentDay = currentTime / Dt;
                int timeInDay = currentTime % Dt;

                // もし現在時刻が非稼働時間帯にあれば、次の日の稼働開始時刻まで時間を進める
                if (timeInDay >= Dt1)
                {
                    currentTime = (currentDay + 1) * Dt;
                    continue; // ループの先頭に戻って再評価
                }

                // 今日の稼働終了時刻までに処理できる時間
                int availableTimeToday = (currentDay * Dt + Dt1) - currentTime;

                // もし今日の稼働時間内で処理が終わる場合
                if (remainingProcessTime <= availableTimeToday)
                {
                    currentTime += remainingProcessTime; // 必要な時間だけ進めて完了
                    remainingProcessTime = 0; // ループを抜ける
                }
                // 今日の稼働時間内では終わらない場合
                else
                {
                    remainingProcessTime -= availableTimeToday; // 今日の稼働時間を全て消費
                                                                // 次の日の稼働開始時刻まで時間を進める
                    currentTime = (currentDay + 1) * Dt;
                }
            }

            return currentTime; // 計算された最終的な納期
        }

        /// <summary>
        /// ジョブが完了した日と"同じ日"の稼働終了時刻を、最終的な納期として計算します。
        /// </summary>
        /// <param name="arrivalTime">ジョブの到着時刻</param>
        /// <param name="requiredTime">ジョブに必要な正味の処理時間</param>
        /// <returns>完了日と同じ日の稼働終了時刻</returns>
        public (int finalDuedata,int completionday) CalculateDeadlineForEndOfSameDay(int arrivalTime, int requiredTime)
        {
            // ジョブが実際にいつ完了するのかを計算
            
            int completionTime = CalculateCorrectDueDate(arrivalTime, requiredTime);

            // 時間の単位を取得
            int Dt = BASE_OT.DT;      // 1日の総時間
            int Dt1 = BASE_OT.DT1;    // 1日の稼働時間
            int Dt2 = BASE_OT.DT2;

            // 完了時刻から「完了した日」を特定
            int completionDay = completionTime / Dt;

            // 完了日 (completionDay) の稼働終了時刻を計算
            int finalDueDate = completionDay * Dt + Dt1 + Dt2;

            return (finalDueDate,completionDay);
        }




        /// <summary>
        /// パーツファイルに記述する
        /// </summary>
        /// <param name="fileWriter"></param>
        public void RecordPartsFile(StreamWriter fileWriter)
        {
            //ここからファイルに書き始める
            //ジョブ番号（０から）
            fileWriter.Write(curJob.JobNum + "\t");

            //ID番号
            fileWriter.Write("FMS-ID" + curJob.JobNum.ToString() + "\t");

            //部品名
            fileWriter.Write("FMS-Example" + curJob.JobNum.ToString() + "\t");

            //総工程数
            fileWriter.Write(curJob.TotalProcessNum + "\t");

            //部品のショップへの投入時間
            fileWriter.Write(curJob.ArrivalTime + "\t");

            //部品の納期
            fileWriter.Write(curJob.DueDate + "\t");

            //そのジョブの部品の個数　何個まとめて一つのジョブ（ロット）とするか
            fileWriter.Write(curJob.Amount + "\t");

            //納期遅れに対する単位時間あたりのコスト
            fileWriter.WriteLine(curJob.DuePenalty + "\t");

            //工程情報をファイルに出力
            for (int pNum = 1; pNum <= curJob.TotalProcessNum; pNum++)
            {
                //処理可能機械数
                fileWriter.Write(1 + "\t");

                //工程納期
                fileWriter.Write(processes[pNum].ProcessDueDate + "\t");

                //タスクパターン
                fileWriter.WriteLine("TASK1");

                //処理機械
                fileWriter.Write("\t" + processes[pNum].ProcessMachineNum + "\t");

                //処理時間
                fileWriter.Write(processes[pNum].ProcessTime + "\n");
            }

            fileWriter.WriteLine();
            fileWriter.WriteLine();
        }
    }
}
