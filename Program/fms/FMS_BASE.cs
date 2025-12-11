using MathNet.Numerics.Integration;
using System.IO;
using System.Linq.Expressions;

namespace fms
{
    public class BASE
    {
        //問題条件
        public static int FILE_MAX = 300; /*Directory.GetFiles("Priority\\TestParts").Length*///問題例数の設定（変更したい場合には入力すること）
        public static int MACHINE_MAX = 8;//機械台数（読取る形式にしてもよいが予期せぬ問題条件である場合にエラーを発生させたい）
        public static int JOB_MAX = 1000;//ジョブ数（読取る形式にしてもよいが予期せぬ問題条件である場合にエラーを発生させたい）
        public static int PROCESS_MAX = 8;//工程数の最大値（一様分布）
        public const int PROCESS_MIN = 1;//工程の最小値
        public const int PROCESS_TIME_MAX = 30;//処理時間の最大値（一様分布）
        public const int PROCESS_TIME_MIN = 1;//処理時間の最小値
        public const double ARRIVAL_INTERVAL = 8.0;//投入時間間隔（実際のショップに近づけるため，指数分布により決定していることに注意）
        public const int INITIAL_NUM = 24;//時刻ゼロでショップに入るジョブ数
        public const double DUE_MAX = 3.5;//納期係数... 納期＝投入時刻＋納期係数×総処理時間
        public const double DUE_MIN = 2.0;//納期係数の最小値
        public const double DUE_PENALTY_MAX = 1;//納期遅れコストの最大値
        public const double DUE_PENALTY_MIN = 1;//納期遅れコストの最小値
        public static double RECIPROCAL_FILE_MAX = 1.0 / FILE_MAX;//問題例数の逆数
        public static double RECIPROCAL_MACHINEMAX = 1.0 / MACHINE_MAX;//機械台数の逆数
        public static double RECIPROCAL_JOB_MAX = 1.0 / JOB_MAX;//ジョブ数の逆数
        public static double RECIPROCAL_PROCESS_MAX = 1.0 / PROCESS_MAX;//工程数の逆数
        public static double RECIPROCAL_PROCESS_TIME_MAX = 1.0 / PROCESS_TIME_MAX;//工程時間の逆数
        public static double RECIPROCAL_DUE_MAX = 1.0 / DUE_MAX;
        public static double RECIPROCAL_DUE_PENALTY_MAX = 1.0 / DUE_PENALTY_MAX;//重みの逆数

        //問題解法
        public static bool CAN_DRAW_GANTT_CHART = false;//Ganttchartを書くか（書かなければ時間の節約になる）
        public static int SELECT_RULE = -1;//プログラムが立ち上がって以降変更を加えたいのであれば-1を設定しなければならない
        public static double LP_GAMMA = 1.0;//LP法のガンマ(0から1の値)，0なら遅れなしスケジュール，0でないならアクティブスケジュール
        public static bool NN_ESTIMATION_MODE = false;
        public static bool LC_ESTIMATION_MODE = false;
        public static int SCHEDULING_ESTIMATION = OVERTIME;//スケジューリングの評価関数の設定
        public const double GA_RATIO = 0.5;//DISP+GAとして問題を解いていく場合のGAの混合比率

        //パレート解
        public static int PARETO_MODE = OFF;//使うならONにする
        public static int PARETO_AVE_TARDINESS = OFF;//1位個体が平均納期遅れ
        public static int PARETO_MAX_TARDINESS = OFF;//1位個体が最大納期遅れ
        public static int PARETO_TARDY_JOBNUM = OFF;//1位個体が納期遅れ個数
        public static int PARETO_FUNCMAX = 3;//パレートで見る評価関数の数
        public static bool CAN_MIDDLE_PARETO = true;//真ん中番目のところの教師データをとるならここを変える！

        //NNのSAによる重み探索用
        public static int SA_SEARCH_NUM = 2000; //2000; //探索回数
        public static double T_MAX = 1500;         //初期温度
        public static double T_MIN = 0.02;      //最終温度
        public static double CHANGE_RATE = 0.95; //0.95 //冷却率
        public static double NOISE_MAX = 0.1;  //ノイズの最大値

        //GAによる重み探索用
        public static int GA_SEARCH_MODE = OFF;

        //ソルバー
        public const int big_number = 10000;//ソルバーのBの値

        //----------不変要素----------//
        //ON,OFF切り替え
        public const int ON = 0;
        public const int OFF = 1;

        //GA用
        //ランク付け用
        public const int DICTIONARY_SORT = 0;//辞書式
        public const int NSGA2_SORT = 1;//NSGA2
        //交叉の方法
        public const int RANDOM_CROSSOVER = 0;//ランダム交叉
        public const int RANKING_CROSSOVER = 1;//ランキング交叉

        //ルール番号
        //処理時間関係
        public const int MAKE_SOL_SCH = 0;
        public const int SPT = 1;
        public const int LPT = 2;
        public const int FIFO = 3;
        //納期関係
        public const int SLACK = 50;
        public const int EDD = 51;
        //納期コスト関連
        public const int remainSPTEDDATC = 100;
        public const int W_CR_SPT = 102;
        public const int GA = -5;//遺伝的アルゴリズム
        public const int NN = 1000;//NN
        public const int DISP_GI = 101;//DISP_GI
        public const int ROLLING_SCHEDULING = 10;//ローリングスケジューリング
        public const int SBH = 777;

        //スケジュール評価
        public const int AVE_LEADTIME_DA = 0;//リードタイム(Arrival～DueDate)
        public const int AVE_LEADTIME_CDA = 1;//リードタイム(Arrival～DueDate～CompletionTime)
        public const int AVE_LEADTIME_CS = 2;//リードタイム(Start～CompletionTime)
        public const int MAKESPAN = 3;//総生産時間
        public const int AVE_UTILIZATION = 4;//平均稼働率
        public const int TARDY_JOB_NUM = 5;//遅れジョブ数
        public const int AVE_FLOW_TIME = 6;//平均滞留時間
        public const int MAX_FLOWTIME = 7;//最大滞留時間
        public const int AVE_TARDINESS_TIME = 8;//平均納期遅れ時間
        public const int TOTAL_TARDINESS = 9;//納期遅れ最小化      
        public const int MAX_TARDINESS_TIME = 10;//最大納期遅れ時間
        public const int AVE_DUEDATE_SHIFT = 11;//平均納期ずれ時間
        public const int MAX_DUEDATE_SHIFT = 12;//最大納期ずれ時間
        public const int AVE_DUE_PENALTY_COST = 13;//平均納期遅れコスト
        public const int TOTAL_DUE_PENALTY_COST = 14;//総納期遅れコスト
        public const int MAX_DUE_PENALTY_COST = 15;//最大納期遅れコスト
        public const int PARETO_SOLUTION = 16;//パレート解
        public const int MULTI_OBJECT = 17;//多目的用
        public const int NN_FUNC = 18;//NNによる評価関数
        public const int AVE_DUE_PENALTY_COST_DELTAT = 19;//NNによる評価関数
        public const int GS_FUNC = 20;//線形結合による評価関数
        public const int TARDINSS_TIME_OCCUPANCY_MARGIN = 21;//山内ローリング考察用
        public const int OVERTIME = 22;//1,平均納期遅れ時間　２,残業時間
        

        //多目的重みづけ
        public const double AveMiddle = 1;
        public const double MaxMiddle = 0.9;
        public const double TJNMiddle = 0;
        //-----------------------------//

    }
}
