namespace fms
{
    public class BASE_ATC//RSPTを追加したが名前を変更していない
    {
        // バッキングフィールド
        private static int _atc_rspt;

        public static int ATC_RSPT//0の時ATC、１の時RSPT
        {
            get => _atc_rspt;
            set
            {
                _atc_rspt = value;
                SetParameters();  // 値が設定されたときに自動でパラメータ更新
            }
        }

        public const int ATC = 0;
        public const int RSPT = 1;

        //探索
        public static int PRE_ATC_MODE = BASE.OFF;
        public static int ATC_ALL_TRIAL_MODE = BASE.OFF;

        //固定値を用いる場合
        public static double ATC_K;
        public static double ATC_B;

        //GI幅調整用（ATCの所に追加した、要名前変更）
        public static double PRE_ATC_KMAX;//5.0
        public static double PRE_ATC_KMIN;//0.5
        public static double PRE_ATC_KRANGE;//0.5
        public static double PRE_ATC_BMAX;//2.5
        public static double PRE_ATC_BMIN;//0.5
        public static double PRE_ATC_BRANGE;//0.5

        //GIのBとKを何通りつ変更するか、（確実にループさせるために追加）
        public const int GI_KCOUNT = 10;
        public const int GI_BCOUNT = 1;



        private static void SetParameters()
        {
            if (_atc_rspt == 0) // ATCモード
            {
                ATC_K = 1.5;
                ATC_B = 1.0;
                PRE_ATC_KMAX = 5.0;
                PRE_ATC_KMIN = 0.5;
                PRE_ATC_KRANGE = 0.5;
                PRE_ATC_BMAX = 2.5;
                PRE_ATC_BMIN = 0.5;
                PRE_ATC_BRANGE = 0.5;
            }
            else // RSPTモード
            {
                ATC_K = 1.5;
                ATC_B = 0.8;
                PRE_ATC_KMAX = 2.5;
                PRE_ATC_KMIN = 0.25;
                PRE_ATC_KRANGE = 0.25;
                PRE_ATC_BMAX = 1.2;
                PRE_ATC_BMIN = 0.8;
                PRE_ATC_BRANGE = 0.1;
            }
        }

        

        //ATC_ALL_TRIAL幅調整用
        public const double ATC_TRIAL_GAMMAMIN = 0;
        public const double ATC_TRIAL_GAMMAMAX = 0.3;
        public const double ATC_TRIAL_GAMMARANGE = 0.1;
        public const double ATC_TRIAL_KMAX = 5.0;//5.0
        public const double ATC_TRIAL_KMIN = 0.5;//0.5
        public const double ATC_TRIAL_KRANGE = 0.5;//0.5
        public const double ATC_TRIAL_BMAX = 2.5;//2.5
        public const double ATC_TRIAL_BMIN = 0.5;//0.5
        public const double ATC_TRIAL_BRANGE = 0.1;//0.1
        public static double GAMMA_TRIAL = (ATC_TRIAL_GAMMAMAX - ATC_TRIAL_GAMMAMIN) / ATC_TRIAL_GAMMARANGE + 1;
        public static double ATC_K_TRIAL = (ATC_TRIAL_KMAX - ATC_TRIAL_KMIN) / ATC_TRIAL_KRANGE + 1;
        public static double ATC_B_TRIAL = (ATC_TRIAL_BMAX - ATC_TRIAL_BMIN) / ATC_TRIAL_BRANGE + 1;

        //SiftingBottleNeck法幅調整用
        public const double PRE_SIF_ATC_KMAX = 0.7;//5.0
        public const double PRE_SIF_ATC_KMIN = 0.7;//0.5
        public const double PRE_SIF_ATC_KRANGE = 0.1;//0.1
        public const double PRE_SIF_ATC_BMAX = 7.0;//5.0
        public const double PRE_SIF_ATC_BMIN = 1.0;//0.5
        public const double PRE_SIF_ATC_BRANGE = 1.0;//0.5



    }
}
