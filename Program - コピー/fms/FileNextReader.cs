using System;
using System.IO;

namespace fms
{
    public class FileNextReader
    {
        private StreamReader fileReader;
        private int index;
        private string line;
        string[] words;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="streamReader">使用するStreamReader</param>
        public FileNextReader(StreamReader streamReader)
        {
            fileReader = streamReader;

            //これで最初の行を読取ることが出来る
            words = new string[1];
            index = 1;
        }

        /// <summary>
        ///読み込んでいるテキストデータの次のstringを返す。
        ///ただし、空行と"\t"は読み飛ばす。なければnullを返す。
        ///また、各データはタブ（"\t"）で区切られているものとする。
        /// </summary>
        /// <returns>テキストデータの次の文字列</returns>
        public string NextRead()
        {
            //行の最後まで読取ったならば
            if (index == words.Length)
            {
                //空白の行は飛ばす
                while ((line = fileReader.ReadLine()) == "")
                {
                    if (fileReader.Peek() == -1) return null;
                }
                index = 0;
            }

            //文字があれば分割する
            words = line.Split();

            //文字があるまで移動する
            while (words[index] == "")
            {
                index++;

                //仕様上，最後に空白の配列があるので再帰呼び出し
                return NextRead();
            }
            return words[index++];
        }
    }
}
