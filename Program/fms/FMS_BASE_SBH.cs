using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fms
{
    public class BASE_SBH
    {
        //NN用
        public static int LEARNING_MODE = BASE.OFF;
        public static int NN_SBH_MODE = BASE.OFF;
        public static int SOLVE_NN_MODE = BASE.OFF;
        public static double[,,] NNweight;
        public static double[,] BatchNormalDis;
        public static double[,] BatchNormalAve;
        public static int fileNum;

        //局所探索用ハイブリッド
        public static int LOCAL_SEARCH_METHOD= NearestNeighborSearch;//探索方法決定変数
        public const int RandomSwaps = 0;//ランダムに順序を入れ替える
        public const int NearestNeighborSearch = 1;//隣通しのジョブの処理順序を変更する
        public const int RandomXchIns = 2;//ランダムに選択したジョブで処理順序が後のジョブを前のジョブの一つ前に処理する．

        public static int LOCAL_SEARCH_MODE = BASE.OFF;//局所探索を行うかどうか
        public static int CUR_LOCAL_SEARCH_MODE=BASE.OFF;//ここは変えない
        public static int LOCAL_SEARCH_NUM = 1000;//一機械での局所探索回数（8機械だったら8000回）
        public static int SEARCH_NUM = 3;//繰り返し探索回数

        //これは触らない
        public static int CycleCheckMode = BASE.OFF;

        //このコードを使えばFMS_SBH.csのコードの量を減らせる．
        ///
        ///POINTERに情報格納
        ///
        public static void SetPointerData(POINTER pointer, int jNum, int pNum, int[][][]VA,int ProcessCount)
        {
            pointer.JobID = jNum;
            pointer.ProcessID = pNum;
            pointer.ProcessTime = VA[jNum][pNum][1];
            pointer.MachineID = VA[jNum][pNum][0];
            pointer.ProcessingOrder = ProcessCount;
        }

    }
}
