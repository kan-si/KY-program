using System;
using System.IO;
using System.Windows.Forms;
using System.Collections;
using System.Collections.Generic;

namespace fms
{
    /// <summary>
    /// FMS_SBHGA の概要の説明です。
    /// </summary>
    public class NOMAL_GA
    {
        public static int CordingMode = 0;   //0がランダムキーコーディング

        //GAの条件
        public const int Tryal = 1;                                          //初期集団を変えて実行する回数，未完成
        public static int GENERATION = 50;                                   //世代数
        public static int POPULATION = 50;                                   //個体数
        public static int MODE;
        public const int SBH = 0;
        public const int LEARNING = 1;

        public int GeneNum;                                                  //遺伝子数
        public List<double[]> GeneticValues;                                 //遺伝操作する遺伝子の値
        public List<double[]> GeneticValuesCurrent;                          //遺伝操作前の遺伝子の値

        public const int NG = 80;                                            //  自然淘汰率
        public int ElitePopulation =
            POPULATION - (int)Math.Floor((double)POPULATION * NG / 100.0);   //エリート個体数
        public const double MutationRate = 0.5;                              //突然変異率
        public const int CO = 7;                                             //交叉混合率
        public const int PRIORITY_MAX = 1000;                                //乱数で発生させる優先度の最大値
        public double BestFitness1;
        public double BestFitness2;
        public int BestIndividual;
        public List<double> BestPriority;
        public List<List<double>> ElitePriority;

        private int[] IndividualNumOfRanking = new int[POPULATION];           //個体番号を評価値順に引数として配列に格納
        private double[,] Func = new double[POPULATION,2];                    //個体番号ごとの評価値

        private int[] CopyCheck = new int[POPULATION];                        //優先度が変わった個体にチェックをつける

        private Random Rand;                                                  //乱数発生用
        private SBH Sbh;                                                      //FMS_SBHのメソッドを使う用.
        private NNT nnt;                                                      //FMS_SBHのメソッドを使う用.


        public NOMAL_GA(SBH Sbh)
        {
            this.Sbh = Sbh;
            Rand = new Random(10);  //乱数のseedを指定します.
        }
        public NOMAL_GA(int seed,NNT nnt)
        {
            Rand = new Random(seed);  //乱数のseedを指定します.
            this.nnt=nnt;
        }

        //GAのメソッド
        public void StartNomalGA(int geneNum)
        {
            GeneNum = geneNum;
            int NowTrial;
            for (NowTrial = 0; NowTrial < Tryal; NowTrial++)
            {
                int generation;
                CreateFirstPoplation();
                for (generation = 0; generation < GENERATION; generation++)
                {
                    //個体のシミュレーション
                    IndividualSimulate();

                    //個体のランク付け
                    SortByEvaFunc();

                    //交叉の実行
                    CrossOver();

                    //突然変異の実行
                    Mutation();

                    //世代交代に伴う各情報の更新を行う．
                    UpdateInformation();
                }
            }
            EndTryal();
        }

        //
        //初期個体生成メソッド
        //
        public void CreateFirstPoplation()
        {
            int pNum, gNum;
            GeneticValues = new List<double[]>();
            GeneticValuesCurrent = new List<double[]>();
            for (pNum = 0; pNum < POPULATION; pNum++)
            {
                double[] genevalue = new double[GeneNum];
                for (gNum = 0; gNum < GeneNum; gNum++)
                {
                    if (pNum == 0)
                    {
                        if (BestPriority != null)
                        {
                            genevalue[gNum] = BestPriority[gNum];
                        }
                        else
                        {
                            genevalue[gNum] = 0.5;
                        }
                    }
                    else
                    {
                        switch (MODE) 
                        {
                            case SBH:
                                genevalue[gNum] = (double)Rand.Next(0, PRIORITY_MAX) / (double)PRIORITY_MAX;
                                break;
                            case LEARNING:
                                genevalue[gNum] = (double)Rand.Next(-5* PRIORITY_MAX, 5*PRIORITY_MAX) / (double)PRIORITY_MAX;
                                break;
                        }
                    }
                }
                GeneticValues.Add(genevalue);
                double[] tmpgenevalue = (double[])genevalue.Clone();
                GeneticValuesCurrent.Add(tmpgenevalue);
                CopyCheck[pNum] = 1;
            }
        }

        //
        //各個体をシミュレーションするメソッド
        //
        public void IndividualSimulate()
        {
            int popNum;
            for (popNum = 0; popNum < POPULATION; popNum++)
            {
                if (CopyCheck[popNum] == 1)
                {
                    CopyCheck[popNum] = 0;
                    switch (MODE)
                    {
                        case SBH:
                            Sbh.SbhRun(popNum, GeneticValues[popNum]);
                            Func[popNum, 0] = Sbh.Func1;
                            Func[popNum, 1] = Sbh.Func2;
                            break;
                        case LEARNING:
                            BASE_NN.SOL_MODE = BASE.ON;
                            int population = POPULATION;
                            int generation = GENERATION;
                            POPULATION = 1;
                            GENERATION = 1;
                            int i, j, k;
                            int count = 0;
                            //重みの格納
                            for (i = 1; i < nnt.LayorMax; i++)
                            {
                                for (j = 0; j < nnt.NNStructure[i]; j++)
                                {
                                    for (k = 0; k < nnt.NNStructure[i - 1]+1; k++)
                                    {
                                        BASE_SBH.NNweight[i, j, k] = GeneticValues[popNum][count];
                                        count++;
                                    }
                                }
                            }
                            nnt.simulator.gcf.SetCurMode(GANTT_BASE.SBH_MODE);
                            nnt.simulator.gcf.Start();
                            MODE = LEARNING;
                            BASE_NN.SOL_MODE = BASE.OFF;
                            if (BASE.FILE_MAX == 1)
                            {
                                Func[popNum, 0] = nnt.simulator.gcf.hostComputer.EvaFunctions[0];
                            }
                            else
                            {
                                Func[popNum, 0] = nnt.simulator.gcf.hostComputer.MainResult;
                            }
                            POPULATION = population;
                            GENERATION = generation;
                            break;
                    }
                }
            }
        }

        //
        //個体にランク付けするメソッド
        //
        public void SortByEvaFunc()
        {
            int popNum,gNum;
            bool[] DidRanking = new bool[POPULATION];
            double Fitnesses;
            double min1, min2;

            for (int rankingNum = 0; rankingNum < POPULATION; rankingNum++)
            {
                min1 = double.MaxValue;
                min2 = double.MinValue;
                //最良個体の計算かつランキングつけ
                for (popNum = 0; popNum < POPULATION; popNum++)
                {
                    Fitnesses = Func[popNum, 0];
                    if (!DidRanking[popNum] && Fitnesses <= min1)
                    {
                        if (Fitnesses < min1)
                        {
                            min2 = double.MinValue;
                        }
                        min1 = Fitnesses;

                        if (Func[popNum, 1] > min2)
                        {
                            min2 = Func[popNum, 1];
                            IndividualNumOfRanking[rankingNum] = popNum;
                        }
                    }
                }
                DidRanking[IndividualNumOfRanking[rankingNum]] = true;
            }
            //情報保存
            BestIndividual = IndividualNumOfRanking[0];
            BestFitness1 = Func[IndividualNumOfRanking[0],0];
            BestFitness2= Func[IndividualNumOfRanking[0], 1];
            BestPriority = new List<double>();
            ElitePriority = new List<List<double>>();

            for (popNum = 0; popNum < ElitePopulation; popNum++)
            {
                List<double> TmpValue = new List<double>();
                for (gNum = 0; gNum < GeneNum; gNum++)
                {
                    if (popNum == 0)
                    {
                        BestPriority.Add(GeneticValues[IndividualNumOfRanking[popNum]][gNum]);
                    }
                    TmpValue.Add(GeneticValues[IndividualNumOfRanking[popNum]][gNum]);
                }
                ElitePriority.Add(TmpValue);
            }
        }

        //
        //交叉を実行するメソッド
        //
        public void CrossOver()
        {
            int pNum, gNum, Mother, Father;
            double TmpValue;

            for (pNum = ElitePopulation; pNum < POPULATION; pNum++)
            {
                do
                {
                    Father = Rand.Next(0, POPULATION);
                    Mother = Rand.Next(0, POPULATION);
                } while (Father == Mother);
                for (gNum = 0; gNum < GeneNum; gNum++)
                {
                    if (Rand.Next(0, 10) < CO)
                    {
                        TmpValue = GeneticValuesCurrent[Father][gNum];
                        GeneticValues[IndividualNumOfRanking[pNum]][gNum] = TmpValue;
                    }
                    else
                    {
                        TmpValue = GeneticValuesCurrent[Mother][gNum];
                        GeneticValues[IndividualNumOfRanking[pNum]][gNum] = TmpValue;
                    }
                }
                CopyCheck[IndividualNumOfRanking[pNum]] = 1;
            }
        }

        //
        //突然変異を実行するメソッド
        //
        public void Mutation()
        {
            int pNum, gNum;
            double TmpPriority;
            for (pNum = 1; pNum < POPULATION; pNum++)
            {
                for (gNum = 0; gNum < GeneNum; gNum++)
                {
                    int a = (int)(MutationRate * 10);
                    if (Rand.Next(0, 1000) < a)
                    {
                        TmpPriority = (double)Rand.Next(0, PRIORITY_MAX) / (double)PRIORITY_MAX;
                        GeneticValues[IndividualNumOfRanking[pNum]][gNum] = TmpPriority;
                        CopyCheck[IndividualNumOfRanking[pNum]] = 1;
                    }
                }
            }
        }

        //
        //世代交代に伴い情報を更新するメソッド
        //
        public void UpdateInformation()
        {
            int popNum, gNum;
            double TmpPriority;
            for (popNum = 1; popNum < POPULATION; popNum++)
            {
                for (gNum = 0; gNum < GeneNum; gNum++)
                {
                    TmpPriority = GeneticValues[IndividualNumOfRanking[popNum]][gNum];
                    GeneticValuesCurrent[IndividualNumOfRanking[popNum]][gNum] = TmpPriority;
                }
            }
        }
        public void EndTryal()
        {
            int i;
            for (i = 0; i < POPULATION; i++)
            {
                Func[i, 0] = 0;
                Func[i, 1] = 0;
            }
        }
    }
}