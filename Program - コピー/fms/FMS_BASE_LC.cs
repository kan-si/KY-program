using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fms
{
    public class BASE_LC//評価関数線形結合
    {
        //基本情報
        //学習用問題の条件(機械台数，最大工程数，納期遅れコスト係数が異なる場合はSift F12を押しその前後でそれらの情報を変更する必要がある)
        public const int TEA_FILE_MAX = 30;
        public const int TEA_JOB_MAX = 1000;
        public const int TEA_MACHINE_MAX = 8;
        //テスト用問題の条件(機械台数，最大工程数，納期遅れコスト係数が異なる場合はSift F12を押しその前後でそれらの情報を変更する必要がある)
        public const int TEST_FILE_MAX = 300;
        public const int TEST_JOB_MAX = 1000;
        public const int TEST_MACHINE_MAX = 8;

        //入力情報数
        public const int INPUT_UNIT = 4;

        //重み格納用,入力情報はHOST_COMPUTERできめる
        public static double[] LCWEIGHT = new double[INPUT_UNIT];

        //評価用問題だけを解きたいときfalseに変更，最小値で解かれる
        public static bool LC_SERCHMODE = true;

        //評価用問題を解いているかどうか
        public static bool SOL_PROBLEM = false;

        //評価用問題をGAを使って解く場合(ATCルール）
        public static bool LC_GA_MODE = false;


        //重み最小値,解くだけならこれで解かれる
        public const double WEIGHT1_MIN = -2.301;

        public const double WEIGHT2_MIN = -0.376;


        //重み最大値
        public const double WEIGHT1_MAX = 0;
        public const double WEIGHT2_MAX = 0;

        //正規化定数




        //*************　　　ベイズ最適化　　　***************************************************//

        //探索回数
        public static int BO_SEARCHNUM = 100;
   
        //ベイズ最適化の重み個数と探索範囲 （パラメータ数増減可能）
        public static List<(double Min, double Max)> WEIGHT_BOUNDS = new List<(double, double)>
        {
           (-3.0, 0.0), // 重み1の範囲
           (-1.0, 0.0), // 重み2の範囲
           (0.1,0.1), // LPガンマの範囲
           (0.25, 0.25),//RSPTのk最小値
           (0.25,0.25),//kの刻み幅
           (0.8,0.8),//bの最小値
           (0.1,0.1),//bの刻み幅
           
           //(-10,10),//ローリングの納期を変更
           //(0, 0), // 重み1の範囲
           //(0, 0), // 重み2の範囲
           //(0.1,0.1), // LPガンマの範囲
           //(0.357, 0.357),//RSPTのk最小値
           //(0.186,0.186),//kの刻み幅
           //(0.640,0.640),//bの最小値
           //(0.133,0.133),//bの刻み幅
        };

        public static double[] BO_PARA = new double[WEIGHT_BOUNDS.Count];

        //パラメータの使用場所の設定
        public static void SET_PARA()
        {
            LCWEIGHT[0] = BO_PARA[0]; //評価関数重み１
            LCWEIGHT[1] = BO_PARA[1]; //評価関数重み２　
            BASE_ROLLING.LP_GAMMA = BO_PARA[2];//LPガンマ           
            BASE_ATC.PRE_ATC_KMIN = BO_PARA[3];
            BASE_ATC.PRE_ATC_KRANGE = BO_PARA[4];
            BASE_ATC.PRE_ATC_BMIN = BO_PARA[5];
            BASE_ATC.PRE_ATC_BRANGE = BO_PARA[6];

            //最大値をGIが50通りになるように調整
            BASE_ATC.PRE_ATC_KMAX = BASE_ATC.PRE_ATC_KMIN + BASE_ATC.PRE_ATC_KRANGE * 9;
            BASE_ATC.PRE_ATC_BMAX = BASE_ATC.PRE_ATC_BMIN + BASE_ATC.PRE_ATC_BRANGE * 4;
        }

        //ΔTΔFを変更して線形結合の重みを探索する
        public static bool BO_DELTA_CHANGE_MODE = false;
        public static int[] DELTA_T_Ptn = new int[] { 100,200,300,400,500,600,700,800 };//変化させる種類
        public static int[] DELTA_F_Ptn = new int[] {1000};

        //*************　　　グリッドサーチ　　***************************************************//

        //ランダムサーチ
        public static bool RANDAM_SERCH = true;

        //GS重み変更幅（加算）
        public const double WEIGHT1_RANGE = 0.03;
        public const double WEIGHT2_RANGE = 0.05;
        //GS重み変更回数
        public static int WEIGHT1_CHANGENUM = 10;//(int)Math.Round(((WEIGHT1_MAX - WEIGHT1_MIN) / WEIGHT1_RANGE)) + 1;
        public static int WEIGHT2_CHANGENUM = 10;//(int)Math.Round(((WEIGHT2_MAX - WEIGHT2_MIN) / WEIGHT2_RANGE)) + 1;


        //グリッドサーチΔTΔFの変更

        //ΔTΔF初期値
        public const int DELTA_T_MIN = 300;
        public const int DELTA_F_MIN = 1000;

        //ΔTΔF変更幅(加算）
        public const int DELTA_T_RANGE = 100;
        public const int DELTA_F_RANGE = 1000;

        //変更回数
        public const int DELTA_T_CHANGENUM = 0;
        public const int DELTA_F_CHANGENUM = 0;

        public static int DELTA_T_MAX = 600;
        public const int DELTA_F_MAX = 3000;


    }

}
