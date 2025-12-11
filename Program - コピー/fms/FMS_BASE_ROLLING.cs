using System.Collections.Generic;

namespace fms
{
    public class BASE_ROLLING
    {
        //ローリングスケジューリングで必要な変数
        public static int DELTA_T = 300;
        public static int DELTA_F = 900;//小規模の問題として作成する際にどこまでの幅をとる
        public static int SOL_MODE = BASE.OFF;//部分最適化を行っている場合には自動でONになる
        public static int ROLLING_FILE_NUM = 0;//作成した小規模問題数
        public static int REAL_FILE_NUM = 0;//実際に解いている問題の問題番号
        public static double SUM_TOTAL_JOB = 0;//小規模問題のジョブ数の平均値を求めるために和をとる
        public static int COUNT;
        public static List<List<int>> SelectJobs = new List<List<int>>();//部分最適化した際に選ばれているジョブの順番を保存する用
        public static int ORIGINAL_JOB_MAX=BASE.JOB_MAX;

        //部分最適化をGAで行う際のパラメータ
        public const int GA_POPULATION=50;//★部分最適化での個体数
        public const int GA_GENEARATION_MAX = 50;//★部分最適化での世代数

        //ローリングスケジューリングでの納期の決定方法
        public const int DUE_DATE_MODE = ORIGINAL_DUE_DATE;//どのモードで納期を決定するか

        //ローリングスケジューリングで使用するルール
        public static int SELECT_RULE = BASE.ATC;//部分最適化する際にGAに組み込むルール
        public static int PRE_ATC_MODE = BASE.ON;//部分最適化する際にpreATCにするかどうか（これを変えるとローリングスケジューリングではATC規則で解こうとしても必ずpreATC規則となる．）
        public static double LP_GAMMA = 0.1;//★部分最適化する際にLP法の値を変更するかどうか

        //自動でパラメータを調整するよう
        public const int DELTA_F_MIN = 100;
        public const int DELTA_F_MAX = 1200;
        public const int DELTA_F_RANGE = 100;
        public const int DELTA_T_MIN = 100;
        public const int DELTA_T_RANGE = 100;

        //----------不変要素----------//
        //納期の決定方法
        public const int ORIGINAL_DUE_DATE = 0;//もともとの納期を使用する場合
        public const int TWK_DUE_DATE = 1;//TWK法により新たに納期を決定しなおす場合
        public const int TIGHT_DUE_DATE = 2;//納期を厳しめに新たに設定する
        public static double REDUCTIONPERCWNTAGE = 5;//TIGHT_DUE_DATEにおいてどれだけ納期をきつく想定するか(%）
        //----------------------------//
    }
}
