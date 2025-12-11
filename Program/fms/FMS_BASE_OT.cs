using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fms
{
    public class BASE_OT//残業、負荷計画に関するクラス
    {
        public static bool OVERTIME_MODE = false;
        public const int DT1 = 100;//正規の稼働時間(100)
        public const int DT2 = 50;//残業時間(50)
        public const int DT3 = 150;//非稼働時間(150)
        public static int DELTA_P = 1500;
        public const int DT = DT1 + DT2 + DT3; 
        
        public const int PER_OTRATIO_CHANGENUM = 11;
        public const int PER_OTRATIO_MIN = 0;
        public const int PER_OTRATIO_RANGE = 10;


        public static double CR_K = 1;
        public const int CR_K_CHANGENUM = 11;
        public const double CR_K_MIN = 0;
        public const double CR_K_RANGE = 0.1;

        //負荷計画表
        public static int[,] LIST_OF_LOAD_PLANS = new int[BASE.MACHINE_MAX + 1,(DELTA_P/DT) + 5];

        //負荷計画表を作るかどうか
        public static bool MAKE_PLANNINGLIST_MODE = false;

        //GAで残業時間を最適化するモード
        public static bool GA_OT_MODE = false;

        // PER_OTRATIOを固定値にする場合
        public const int DEFAULT_PER_OTRATIO = 100;


        // 実際の値を保存するためのプライベートな静的フィールド
        private static int _perOtratio = 100;

        // MACHINE_PER_OTRATIO 配列
        public static int[] MACHINE_PER_OTRATIO = new int[BASE.MACHINE_MAX + 1];

        // PER_OTRATIO が変更されたら全てのMACHINE_PER_OTRATIOを変更する
        public static int PER_OTRATIO
        {
            // 値を取得するとき (PER_OTRATIO を参照したとき)
            get
            {
                return _perOtratio;
            }
            // 値を設定するとき (PER_OTRATIO に代入したとき)
            set
            {
                // 1. 新しい値をプライベートフィールドに保存
                _perOtratio = value;

                // 2. 配列の全要素を新しい値で更新
                for (int i = 0; i < MACHINE_PER_OTRATIO.Length; i++)
                {
                    MACHINE_PER_OTRATIO[i] = value;
                }
            }
        }

    }

}
