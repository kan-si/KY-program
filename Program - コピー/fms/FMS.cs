using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace fms
{
    public class FMS
    {
        public static void Main()
        {
            MAIN_FORM mainForm = new MAIN_FORM();
            mainForm.ShowDialog();
        }
    }
}
/******************************************************************************
　基本命名規則

    クラス名とメソッド名はアッパースネークにする
    クラス変数はアッパースネーク
    publicはアッパースネーク
    local変数はパスカル
    

	＋Of△△などつけることあり
	＋By△△などつけることあり

　－－省略関連ーーーーーーーーーーーーーーーーーーーーーーーーーーーーーーーーー
　Parameter							→		Para
　Conflict							→		Conf
　Priority							→		Pri
　Simulate							→		Sim
　Current							→		Cur
　Infomation						→		Info
  Population						→		Pop
  Evaluation						→		Eva
  Function							→		Func
　Earliest							→　　　Ear
　Ranking							→		Rank
　Average							→		Ave
　Variance（分散）					→		Var
　Deviation（偏差）					→		Dev

　－－変数関連ーーーーーーーーーーーーーーーーーーーーーーーーーーーーーーーーー
　○○番号							→		○○Num
　○○値							→		○○Value
　○○の平均（分散や偏差も同じ）	→		○○Ave（Var，Dev）
　○○配列							→		○○Array
　○○リスト						→		○○List
　StreamReader						→		fin
　StreamWriter						→		fout
　FileNextReader					→		fnr
　FMS_○○クラスのオブジェクト		→　　　(小文字)○○
　

　－－メソッド関連ーーーーーーーーーーーーーーーーーーーーーーーーーーーーーーー
　○○を開始						→		Start○○
　○○を初期化						→		Reset○○
　○○の統計処理					→		Statisics○○
　○○によるシミュレーション		→		SimBy○○
　○○を選択						→		Select○○
　○○を処理						→		Process○○
　○○の準備　						→		Prepare○○
　○○を描写						→		Draw○○
　○○ファイルに出力				→		Write○○
　○○情報をファイルに出力			→		Record○○
　ファイルから○○の情報を読取		→		Read○○
　○○の方法を算出					→		Cal○○
　○○情報を保存					→		Set○○
　○○情報を保存②					→		Save○○
　○○情報を呼出					→		Get○○
　○○情報を削除					→		Delete○○
　○○情報を収集					→		Collect○○
　○○情報を公開					→		Show○○
　○○を作成						→		Create○○
　○○を決定						→		Determine○○
　○○で学習						→		LearnBy○○

******************************************************************************/
