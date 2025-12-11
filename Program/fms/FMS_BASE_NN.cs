using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace fms
{
    public class BASE_NN
    {
        //基本情報
        //学習用問題の条件(機械台数，最大工程数，納期遅れコスト係数が異なる場合はSift F12を押しその前後でそれらの情報を変更する必要がある)
        public const int TEA_FILE_MAX = 30;
        public const int TEA_JOB_MAX = 500;
        public const int TEA_MACHINE_MAX = 8;
        //テスト用問題の条件(機械台数，最大工程数，納期遅れコスト係数が異なる場合はSift F12を押しその前後でそれらの情報を変更する必要がある)
        public const int TEST_FILE_MAX = 300;
        public const int TEST_JOB_MAX = 1000;
        public const int TEST_MACHINE_MAX = 8;

        //NNの構成
        public static int LAYOR_MAX = 3;//層の数
        public static int JOB_INPUT = 0;//入力情報可変数
        public static int SCHDULING_INPUT = 0;//スケジュール全体の入力情報数
        public static int MACHINE_INPUT = 0;//機械の入力情報数
        public static int PARAMETER_INPUT = 80;//入力情報固定数
        public static int INPUT_UNIT = JOB_INPUT + SCHDULING_INPUT + MACHINE_INPUT + PARAMETER_INPUT;//入力情報数
        public static int INTERMIDIATE_UNIT = 8;//中間ユニット数
        public static int OUT_UNIT = 8;//出力ユニット数
        public static int UNIT_MAX = Math.Max(INPUT_UNIT, INTERMIDIATE_UNIT);//入力層の最大数
        public static int[] NN_STRUCTURE = GenerateNNStructure();
        
        //ユニット数配列（構造読取）
        private static int[] GenerateNNStructure()
        {
            int[] structure = new int[LAYOR_MAX];

            // 最初の層（入力層）
            structure[0] = INPUT_UNIT;

            // 中間層
            for (int i = 1; i < LAYOR_MAX - 1; i++)
            {
                structure[i] = INTERMIDIATE_UNIT;
            }

            // 最後の層（出力層）
            structure[LAYOR_MAX - 1] = OUT_UNIT;

            return structure;
        }


        public static int LINEAR_MODE = 0; //NNを線形関数とするとき

        //NNの学習方法
        public static bool CAN_SAVE_TEA_DATA = false;//教師データを取得するか
        public static int NNT_METHOD = 0;//自動で切り替わる
        public const int NNT_LEARN = 1;
        public const int NNT_INTEGRATE = 2;
        public const int NNT_SA = 3;
        public const double NNT_SA_WEIGHT = 0.9;//SA法をウェイトを付けて学ぶときの重み
        public const int NNT_GA = 4;


        //テスト用問題を解いているときかどうかのモード
        public static int SOL_MODE = BASE.OFF;
        public static int SOL_PROBLEM_MODE = SELECT_JOB;
        public const int SELECT_JOB = 0;
        public const int FUNCTION = 1;


        //NN評価関数用
        public const double para_T = 3000.0;//正規化定数のパラメータ
        public static bool DIVISION_MODE = true;　　　　　　　　　　　　//★★★注意
        public static int INITIAL_WEIGHT_MODE = RANDOM;
        public const int FIXED = 0;
        public const int RANDOM = 1;

        //falseならSA学習をスキップして評価用問題を解く
        public static bool SA_serchmode = true;

        //第2評価関数を学習するときの第一評価関数の目標値
        public const  double SA_FIRST_GOAL = 15;

        //SA評価関数NN学習中にΔFΔTを変化させるモード
        public static bool DELTA_CHANGEMODE = false;
        public static int[] DELTA_T_RANGE = new int[] { 250 };//変化させる種類
        public static int[] DELTA_F_RANGE = new int[] { 500, 1000, 1500, 2000, 2500, 3000 };


        //重み格納用
        public static double[,,] NNweight;

        //使用する入力情報
        public static int[] JOB_INFO = new int[]
        {
            NEXT_PROCESS_TIME ,
            REMAIN_PROCESS_NUM ,
            REMAIN_PROCESS_TIME ,
            SLACK ,
            MARGIN ,
            DUE_PENALTY_GT ,
            EARLIEST_START ,
            EARLIEST_FINISH,
        };
        public static int[] SCHDULING_INFO = new int[]
        {
            ALL_PROCESS_TIME ,
            ALL_PROCESS_NUM ,
            All_REMAIN_PROCESS_TIME ,
            All_REMAIN_PROCESS_NUM,
        };
        public static int[] MACHINE_INFO = new int[]
        {
            FUTURE_MACHINE_BUSY_TIME,
            FUTURE_MACHINE_BUSY_NUM,
            NOW_MACHINE_BUSY_TIME,
            NOW_MACHINE_BUSY_NUM,
            MACHINE_PROCESS_TIME,
            MACHINE_PROCESS_NUM ,
            MACHINE_REMAIN_PROCESS_TIME ,
            MACHINE_REMAIN_PROCESS_NUM,
        };

        public static int[] SBH_JOB_INFO = new int[]
        {
            EAR_START_TIME,
            TOTAL_LATEST_FINISH_TIME,
            LATEST_FINISH_JOB_NUM,
            PROCESS_NUM,
            DUE_PENALTY_SBH,
            PLUS_DIFFER_TIME,
            MINUS_DIFFER_TIME,
        };
        public static int[] SBH_SCHDULING_INFO = new int[]
        {
            CONFLICT_NUM,
            TARDINESS_JOB_NUM,
            AVE_PROCESS_TIME,
        };
        public static int[] SBH_MACHINE_INFO = new int[]
        {
            NOT_DECIDE_MACHINE_NUM,
            BOTTLENECK_RATE,
        };


        //出力情報のmode
        public const int TEA_OUTPUT_VALUE_MODE = OUTPUT_10;

        //初期重み設定方法
        int InitialWeight = 0;
        int Distribution = 0;

        //NNの出力値を選択
        public const int WEIGHT_MODE = PRIORITY;

        //BPに関する変数
        public static int UPDATE_WEIGHT_MODE = 2;//1:最急降下法（単純な勾配降下法），2:Adam
        public static int ERROR_FUNC = 1;//誤差関数（二乗誤差：１，交叉エントロピー：２）
        public static double MAX_DATA = 1000;//ファイル当たりの学習データ数を指定の数まで削減する
        public static int TEST_RATE = 0;//テストデータの割合（基本的に3）
        public static int BP_TRIAL = 1;//★★★初期重みを変化させて学習する回数
        public static int EPOCH = 100;//重みを何回更新するか
        public static int SPAN = 1;//全誤差出力周期
        public static int POPULATION_TYPE_BP = 1;//1:一様分布,2:正規分布,3:Heの初期値
        public static int BATCH = 1000;//教師データの分割数（１以上でミニバッチを適用する:バッチ当たりのデータが多いとメモリ不足になる）
        public static double LEARNING_RATE = 0.1;//学習率
        public static double MOMENT = 0.95;//モーメンタム法で使用
        public static bool CAN_DROP_OUT = false;
        public static double RAMDA = 0;
        public static double W_INIT = 0.1;//初期重み作成に使用


        //教師データの統合
        public static int INTEGRATE_MAX = 2;
        public static int EACH_FILE_TEA_NUM = 1000;


        //----------不変要素----------//
        //GT法
        //スケジューリングの入力情報
        public const int ALL_PROCESS_TIME = 0;
        public const int ALL_PROCESS_NUM = 1;
        public const int All_REMAIN_PROCESS_TIME = 2;
        public const int All_REMAIN_PROCESS_NUM = 3;

        //機械の情報
        public const int MACHINE_PROCESS_TIME = 0;
        public const int MACHINE_PROCESS_NUM = 1;
        public const int MACHINE_REMAIN_PROCESS_TIME = 2;
        public const int MACHINE_REMAIN_PROCESS_NUM = 3;
        public const int FUTURE_MACHINE_BUSY_TIME = 4;
        public const int FUTURE_MACHINE_BUSY_NUM = 5;
        public const int NOW_MACHINE_BUSY_TIME = 6;
        public const int NOW_MACHINE_BUSY_NUM = 7;

        //ジョブ，競合内の情報
        public const int NEXT_PROCESS_TIME = 0;
        public const int REMAIN_PROCESS_NUM = 1;
        public const int REMAIN_PROCESS_TIME = 2;
        public const int SLACK = 3;
        public const int MARGIN = 4;
        public const int DUE_PENALTY_GT = 5;
        public const int EARLIEST_START = 6;
        public const int EARLIEST_FINISH = 7;

        //SBH法
        //スケジューリングの入力情報
        public const int CONFLICT_NUM = 0;
        public const int TARDINESS_JOB_NUM = 1;
        public const int AVE_PROCESS_TIME = 2;
        //機械の情報
        public const int NOT_DECIDE_MACHINE_NUM = 0;
        public const int BOTTLENECK_RATE = 1;
        //ジョブ，競合内の情報
        public const int EAR_START_TIME = 0;
        public const int TOTAL_LATEST_FINISH_TIME = 1;
        public const int LATEST_FINISH_JOB_NUM = 2;
        public const int PROCESS_NUM = 3;
        public const int DUE_PENALTY_SBH = 4;
        public const int PLUS_DIFFER_TIME = 5;
        public const int MINUS_DIFFER_TIME = 6;



        //出力目標値
        public const int OUTPUT_10 = 0;//0,1
        public const int OUTPUT_PRI = 1;//優先度

        //NN-教師データ設定用
        public const int PRIORITY = 1;
        //-------------------------------//
    }

    public class CONFJOB_DATA
    {
        public int JobNum;
        public int ProcessNum;
        public double[] InputUnits;
        public double GAPrioritiy;
        public double Priority;
        public JOB ConfJob;
    }
}
