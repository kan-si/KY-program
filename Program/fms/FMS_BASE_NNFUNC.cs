namespace fms
{
    public class BASE_NNFUNC
    {
        //NN自動用
        public static int UPDATE_MAX = 7;//重みの更新を何回するか
        public static int[] JOB_MAX = { 100, 1000 };//繰り返す中で，個体数を可変にするため
        public static int[] POPULATION_MAX = { 300, 100 };//繰り返す中で，個体数を可変にするため
        public static int[] GENERATION_MAX = { 300, 100 };//繰り返す中で，世代数を可変にするため
        public static bool TEA_DATA_EXIST = false;//教師事例が存在するならそれを利用する

        //固定値入力情報追加用
        public static int[] ADD_FILE_MAX = { 20, 5, 5 };//追加したい固定情報のファイル数
        public static string[] ADD_INFO = { "1\t0\t0\t", "0\t1\t0\t", "0\t0\t1\t" };//追加したい情報（上の回数分だけ繰り返される）

        //教師事例の番号を通し番号にする
        public const int SERIAL_FOLDA_MAX = 3;//通し番号にしたいディレクトリが何個あるか


        //----------不変要素----------//
        //教師データ統合用フォルダ
        public const int INTEGRATED_FOLDA = 0;//統合された後のフォルダ
        public const int INTEGRATE_FOLDA = 1;//統合される前のフォルダ

        //現在のモード（自動繰返し用）
        public static string[] NOW_MODE = { "Tea", "Integrate", "Test", "Eva1", "Eva2" };
        public const int TEA_MODE = 0;
        public const int INTEGRATE_MODE = 1;
        public const int LEARN_MODE = 2;
        public const int TEST_MODE = 3;
        public const int EVA1_MODE = 4;
        public const int EVA2_MODE = 5;
    }
}
