using System.Drawing;

namespace fms
{
    public class GANTT_BASE
    {
        /// <summary>
        /// simulationのmode
        /// </summary>
        public const int DISP_MODE = 1;
        public const int GA_MODE = 2;
        public const int NNT_MODE = 3;
        public const int MACHINE_LEARNING_MODE = 4;
        public const int LIBRARY_MACHINE_LEARNING_MODE = 5;
        public const int SBH_MODE = 6;
        public const int GS_MODE = 7;
        public const int BO_MODE = 8;

        /*************************************************/
        // 各評価を記録する時に使用する
        //納期遅れ
        public const int AVE_TARDINESS_TIME = 0;
        public const int MAX_TARDINESS_TIME = 1;

        //納期遅れ率
        public const int AVE_TARDINESS_RATIO = 2;

        //納期遅れコスト
        public const int AVE_DUE_PENALTY = 3;
        public const int MAX_DUE_PENALTY = 4;



        /*************************************************/
        // ガントチャートの描き方の指定
        public const int ALL_JOB_DRAW_MODE = 0;         //全ジョブを描写
        public const int SINGLE_JOB_DRAW_MODE = 1;      //一つにジョブに焦点を置く
        public const int ALL_COLORFUL_JOB_DRAW_MODE = 2;//カラフルにして全ジョブ描写

        /*************************************************/
        // 評価の際に考慮する各モード

        public const int ALL = 0;
        public const int PRODUCT = 3;

        /*************************************************/
        // ペン、ブラシ、カラーなど

        public static Color[] color = new Color[]{Color.SlateBlue,Color.Violet,Color.Salmon,Color.CornflowerBlue,Color.Black,Color.Blue,Color.BlueViolet
                                                      ,Color.Brown,Color.CadetBlue,Color.Chocolate
                                                      ,Color.Coral,Color.Crimson,Color.DarkBlue
                                                      ,Color.DarkCyan,Color.DarkGoldenrod,Color.SeaGreen,Color.DarkGreen
                                                      ,Color.DarkKhaki,Color.DarkMagenta,Color.DarkOliveGreen,Color.DarkOrange
                                                      ,Color.DarkOrchid,Color.DarkRed,Color.DarkSalmon,Color.DarkSeaGreen,Color.DarkSlateBlue
                                                      ,Color.DarkSlateGray,Color.DarkTurquoise,Color.DarkViolet
                                                      ,Color.DeepPink,Color.DeepSkyBlue,Color.DimGray,Color.DodgerBlue
                                                      ,Color.Firebrick,Color.Peru,Color.ForestGreen,Color.Fuchsia
                                                      ,Color.SteelBlue,Color.Gold,Color.Goldenrod,Color.YellowGreen,Color.Green
                                                      ,Color.HotPink,Color.IndianRed,Color.Indigo
                                                      ,Color.Plum,Color.SandyBrown
                                                      ,Color.LimeGreen,Color.RoyalBlue,Color.Magenta,Color.Maroon
                                                      ,Color.MediumAquamarine,Color.MediumBlue,Color.MediumOrchid
                                                      ,Color.MediumPurple,Color.MediumSeaGreen,Color.MediumSlateBlue
                                                      ,Color.MediumVioletRed,Color.MidnightBlue,Color.Purple
                                                      ,Color.Navy,Color.Olive,Color.OliveDrab,Color.Orange
                                                      ,Color.OrangeRed,Color.Orchid
                                                      ,Color.PaleVioletRed};

        public static Pen BlackPen = new Pen(Color.Black, 2);
        public static Pen GreenPen2 = new Pen(Color.Green, 2);
        public static Pen DarkGrayPen = new Pen(Color.DarkGray, 1);
        public static Pen GrayPen1 = new Pen(Color.LightGray, 1);
        public static Font Font7 = new Font("MS UI Gothic", 7);
        public static Font Font8 = new Font("Impact", 8);
        public static Font Font12 = new Font("Impact", 12);
        public static Font Font10 = new Font("MS UI Gothic", 10);
        public static Font Font16 = new Font("Impact", 16);
        public static SolidBrush BlackBrush = new SolidBrush(Color.Black);
        public static SolidBrush RedBrush = new SolidBrush(Color.Red);
        public static SolidBrush GreenBrush = new SolidBrush(Color.Green);

    }
}
