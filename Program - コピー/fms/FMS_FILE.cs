namespace fms
{
    public class FILE
    {
        string PATH;
        string GA_PATH;
        string ROLLING_PATH;
        string NN_PATH;
        string GS_PATH;
        string BO_PATH;
        string PROBLEM_PATH;
        string NNWEIGHT_PATH;
        string LCweight_PATH;
        string NNINFO_PATH;
        string PREATC_PATH;
        string ATC_TRIAL_PATH;
        string RESULT_PATH;
        string SAVE_PATH;
        string TEST_PATH;
        string SBH_PATH;

        //整数計画ソルバー用のLPファイル格納用
        public string FILENAME_LP_FILE_PARTS;

        //問題形式変換ファイル
        public string FILENAME_SOL_CONVERT_ANSWER;

        //部品群ファイル
        public string FOLDANAME_TESTPARTS;
        public string FILENAME_TESTPARTS;

        //結果ファイル
        public string FOLDANAME_RESULT;
        public string FILENAME_CALTIME;
        public string FILENAME_RESULT;

        //preATCファイル
        public string FOLDANAME_PREATC_ALLPARA;
        public string FILENAME_PREATC_ALLPARA;
        public string FOLDANAME_PREATC_BESTPARA;
        public string FILENAME_PREATC_BESTPARA;

        //atcALLTRIALファイル
        public string FOLDANAME_ATC_TRIAL_ALLPARA;
        public string FILENAME_ATC_TRIAL_ALLPARA;
        public string FOLDANAME_ATC_TRIAL_BESTPARA;
        public string FILENAME_ATC_TRIAL_BESTPARA;

        //学習用問題と評価用問題
        public string FOLDANAME_PROBLEM;
        public string FOLDANAME_PROBLEM_TEA;
        public string FOLDANAME_PROBLEM_TEST;

        //ニューラルネットワークファイル（自動ー問題用）
        public string FOLDANAME_PROBLEM_EVA1;
        public string FOLDANAME_PROBLEM_EVA2;

        //NN問題変更用ファイル
        public string FOLDANAME_SAVEPROBLEM_SIMULATION;
        public string FOLDANAME_SAVEPROBLEM_BUG;

        //SA用
        public string FOLDANAME_NN_INITIAL_WEIGHT;
        public string FILENAME_NN_INITIAL_WEIGHT;
        public string FOLDANAME_NN_TEA_RESULT;
        public string FILENAME_NN_TEA_RESULT;
        public string FOLDANAME_NN_TRIALRESULT;
        public string FOLDANAME_NN_TRIAL;

        //GS用
        public string FILENAME_GS_WEIGHT;
        public string FOLDANAME_GS_TEA_RESULT;
        public string FILENAME_GS_TEA_RESULT;
        public string FOLDANAME_GS_TRIALRESULT;

        //BO用
        public string FILENAME_BO_TEA_RESULT;
        public string FILENAME_BO_EVA_RESULT;
        public string FOLDANAME_BO_RESULT;

        //ニューラルネットワークファイル（重み保存用）
        public string FOLDANAME_NN_WEIGHT;
        public string FILENAME_NN_WEIGHT;
        public string FILENAME_NN_MIXWEIGHT;
        public string FILENAME_NN_EACH_WEIGHT;

        //ニューラルネットワークファイル（学習）
        public string FILENAME_NN_INFO_WEIGHT_EPOCHRESULT;
        public string FILENAME_NN_INFO_WEIGHT_GOSARESULT;
        public string FILENAME_NN_INFO;
        public string FOLDANAME_NN_INFO;
        public string FOLDANAME_NN_INFO_WEIGHT;

        //教師データファイル
        public string FOLDANAME_NN_BPTEA;
        public string FILENAME_NN_BPTEA;
        public string FOLDANAME_NN_TEADATA;
        public string FILENAME_NN_INTEGRATE_RESULT;
        public string FOLDANAME_NN_INTEGRATE_BPTEA;

        //分割作成用
        public string FOLDANAME_NN_SEPARATEPARTS;
        public string FILENAME_NN_SEPARATEPARTS;
        public string FOLDANAME_NN_SEPARATETOTALJOB;
        public string FILENAME_NN_SEPARATETOTALJOB;

        //GAファイル
        public string FOLDANAME_GA_RESULT;
        public string FILENAME_GA_RESULT_TRIAL;
        public string FILENAME_GA_RESULT_STATISTICS;
        public string FILENAME_GA_FINALPRI;
        public string FOLDANAME_GA_FINALPRI;
        public string FILENAME_GA_PARETO_CHANGE;
        public string FILENAME_GA_PARETO_FRONT;
        public string FILENAME_GA_SINGLE_CHANGE;
        public string FOLDANAME_GA_CHARACTOR;
        public string FILENAME_GA_CHARACTOR;

        //ローリングスケジューリングファイル
        public string FOLDANAME_ROLLING_RESULT;
        public string FILENAME_ROLLING_RESULT;
        public string FOLDANAME_ROLLING_CALTIME;
        public string FILENAME_ROLLING_CALTIME;
        public string FOLDANAME_ROLLING_JOBNUM;
        public string FILENAME_ROLLING_JOBNUM;
        public string FLODANAME_ROLLING_FILENUM;
        public string FILENAME_ROLLING_FILENUM;

        //AUTOファイル
        public string FOLDANAME_SAVE_NN_INFO;
        public string FOLDANAME_SAVE_BPTEA;
        public string FOLDANAME_SAVE_TEARESULT;
        public string FOLDANAME_SAVE_TESTRESULT;
        public string FOLDANAME_SAVE_EVA1RESULT;
        public string FOLDANAME_SAVE_EVA2RESULT;
        public string FOLDANAME_SAVE_PARA_AUTO;
        public string FILENAME_SAVE_PARA_AUTO;
        public string FOLDANAME_SAVE_ZEMI;
        public string FILENAME_SAVE_ZEMI;
        public string FILENAME_SAVE_CALTIME;

        //SBHファイル用
        public string FOLDANAME_SCHEDULE_RESULT;
        public string FILENAME_SCHEDULE_RESULT;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public FILE()
        {
            PATH = "Priority";
            GA_PATH = PATH + "\\GA";
            ROLLING_PATH = PATH + "\\Rolling";
            NN_PATH = PATH + "\\NN";
            PROBLEM_PATH = PATH + "\\Problem";
            NNWEIGHT_PATH = PATH + "\\NN\\Weight";
            NNINFO_PATH = PATH + "\\NN\\Info";
            GS_PATH = PATH + "\\GS";
            BO_PATH = PATH + "\\BO";
            LCweight_PATH = PATH + "\\GS\\Weight";
            PREATC_PATH = PATH + "\\preATC";
            ATC_TRIAL_PATH = PATH + "\\ATCtrial";
            RESULT_PATH = PATH + "\\Result";
            SAVE_PATH = PATH + "\\Save";
            TEST_PATH = PATH + "\\TestParts";
            SBH_PATH = PATH + "\\SBH";

            //整数計画ソルバー用のLPファイル格納用
            FILENAME_LP_FILE_PARTS = TEST_PATH + "\\lp_file\\parts";

            //問題形式変換ファイル
            FILENAME_SOL_CONVERT_ANSWER = TEST_PATH + "\\convert\\answer\\answer";

            //部品群ファイル
            FOLDANAME_TESTPARTS = TEST_PATH;
            FILENAME_TESTPARTS = TEST_PATH + "\\p";

            //結果ファイル
            FOLDANAME_RESULT = RESULT_PATH;
            FILENAME_RESULT = RESULT_PATH + "\\Result.dat";
            FILENAME_CALTIME = RESULT_PATH + "\\CalTime.dat";

            //preATCファイル
            FOLDANAME_PREATC_ALLPARA = PREATC_PATH + "\\AllPara";
            FILENAME_PREATC_ALLPARA = PREATC_PATH + "\\AllPara\\File";
            FOLDANAME_PREATC_BESTPARA = PREATC_PATH + "\\BestPara";
            FILENAME_PREATC_BESTPARA = PREATC_PATH + "\\BestPara\\BestPara.dat";

            //atcALLTRIALファイル
            FOLDANAME_ATC_TRIAL_ALLPARA = ATC_TRIAL_PATH + "\\AllPara";
            FILENAME_ATC_TRIAL_ALLPARA = ATC_TRIAL_PATH + "\\AllPara\\AllPara.dat";
            FOLDANAME_ATC_TRIAL_BESTPARA = ATC_TRIAL_PATH + "\\BestPara";
            FILENAME_ATC_TRIAL_BESTPARA = ATC_TRIAL_PATH + "\\BestPara\\BestPara.dat";

            //ニューラルネットワーク（自動ー問題用）
            FOLDANAME_PROBLEM = PROBLEM_PATH;
            FOLDANAME_PROBLEM_TEA = PROBLEM_PATH + "\\TeaProblem";
            FOLDANAME_PROBLEM_TEST = PROBLEM_PATH + "\\TestProblem";
            FOLDANAME_PROBLEM_EVA1 = PROBLEM_PATH + "\\EvaluationProblem1";
            FOLDANAME_PROBLEM_EVA2 = PROBLEM_PATH + "\\EvaluationProblem2";

            //NN問題変更用ファイル
            FOLDANAME_SAVEPROBLEM_SIMULATION = NN_PATH + "\\SaveProblem-simulation";
            FOLDANAME_SAVEPROBLEM_BUG = NN_PATH + "\\SaveProblem-bug";

            //ニューラルネットワークファイル（重み保存用）
            FOLDANAME_NN_WEIGHT = NNWEIGHT_PATH;
            FILENAME_NN_EACH_WEIGHT = NNWEIGHT_PATH + "\\";
            FILENAME_NN_WEIGHT = NNWEIGHT_PATH + "\\WeightOfNN.dat";
            FILENAME_NN_MIXWEIGHT = NN_PATH + "\\MixWeight\\WeightOfNN";

            //ニューラルネットワークファイル（学習）
            FILENAME_NN_INFO_WEIGHT_EPOCHRESULT = NNINFO_PATH + "\\Weight\\EpochResult.dat";
            FILENAME_NN_INFO_WEIGHT_GOSARESULT = NNINFO_PATH + "\\Weight\\GosaResult.dat";
            FILENAME_NN_INFO = NNINFO_PATH + "\\";
            FOLDANAME_NN_INFO = NNINFO_PATH;
            FOLDANAME_NN_INFO_WEIGHT = NNINFO_PATH + "\\Info\\Weight";
            FOLDANAME_NN_BPTEA = NN_PATH + "\\BPTea";
            FILENAME_NN_BPTEA = NN_PATH + "\\BPTea\\Tea";
            FOLDANAME_NN_TEADATA = NN_PATH + "\\TeaData\\TeaData";
            FILENAME_NN_INTEGRATE_RESULT = NN_PATH + "\\Integrate\\Result\\Result";
            FOLDANAME_NN_INTEGRATE_BPTEA = NN_PATH + "\\Integrate\\BPTea\\BPTea";
            FOLDANAME_NN_INITIAL_WEIGHT= NN_PATH + "\\SA\\InitialWeight";
            FILENAME_NN_INITIAL_WEIGHT= NN_PATH + "\\SA\\InitialWeight\\WeightOfNN.dat";
            FOLDANAME_NN_TEA_RESULT = NN_PATH + "\\SA\\TeaBestResult";
            FILENAME_NN_TEA_RESULT = NN_PATH + "\\SA\\TeaBestResult\\WeightOfNN.dat";
            FOLDANAME_NN_TRIALRESULT = NN_PATH + "\\SA\\TrialResult\\Trial";
            FOLDANAME_NN_TRIAL = NN_PATH + "\\SA\\TrialResult";
           

            //ローリングスケジューリング用
            FOLDANAME_NN_SEPARATEPARTS = NN_PATH + "\\SeparateParts";
            FILENAME_NN_SEPARATEPARTS = NN_PATH + "\\SeparateParts\\p";
            FOLDANAME_NN_SEPARATETOTALJOB = NN_PATH + "\\SeparateTotalJob";
            FILENAME_NN_SEPARATETOTALJOB = NN_PATH + "\\SeparateTotalJob\\File";

            //GSファイル
            FILENAME_GS_WEIGHT = LCweight_PATH;
            FOLDANAME_GS_TEA_RESULT = GS_PATH + "\\TeaResults";
            FILENAME_GS_TEA_RESULT = GS_PATH + "\\TeaResults" + "\\TeaResults.dat";
            FOLDANAME_GS_TRIALRESULT = GS_PATH + "\\GS\\TrialResult\\Trial";

            //BOファイル
            FOLDANAME_BO_RESULT = BO_PATH + "\\Results";
            FILENAME_BO_TEA_RESULT = BO_PATH + "\\Results" + "\\TeaResults.dat";
            FILENAME_BO_EVA_RESULT = BO_PATH + "\\Results" + "\\EvaResults.dat";

            //GAファイル
            FOLDANAME_GA_RESULT = GA_PATH + "\\Result";
            FILENAME_GA_RESULT_TRIAL = GA_PATH + "\\Result\\Trial";
            FILENAME_GA_RESULT_STATISTICS = GA_PATH + "\\Result\\Statistics.dat";
            FILENAME_GA_FINALPRI = GA_PATH + "\\FinalPri\\Pri";
            FOLDANAME_GA_FINALPRI = GA_PATH + "\\FinalPri";
            FILENAME_GA_PARETO_CHANGE = GA_PATH + "\\Pareto\\Pareto";
            FILENAME_GA_PARETO_FRONT = GA_PATH + "\\Pareto\\Front.dat";
            FILENAME_GA_SINGLE_CHANGE = GA_PATH + "\\Single\\Single";
            FOLDANAME_GA_CHARACTOR = GA_PATH + "\\Charactor";
            FILENAME_GA_CHARACTOR = GA_PATH + "\\Charactor\\File";

            //ローリングスケジューリングファイル
            FOLDANAME_ROLLING_RESULT = ROLLING_PATH + "\\Result";
            FILENAME_ROLLING_RESULT = FOLDANAME_ROLLING_RESULT + "\\Result.dat";
            FOLDANAME_ROLLING_CALTIME = ROLLING_PATH + "\\CalTime";
            FILENAME_ROLLING_CALTIME = FOLDANAME_ROLLING_CALTIME + "\\CalTime.dat";
            FOLDANAME_ROLLING_JOBNUM = ROLLING_PATH + "\\JobNum";
            FILENAME_ROLLING_JOBNUM = FOLDANAME_ROLLING_JOBNUM + "\\JobNum.dat";
            FLODANAME_ROLLING_FILENUM = ROLLING_PATH + "\\FileNum";
            FILENAME_ROLLING_FILENUM = FLODANAME_ROLLING_FILENUM + "\\FileNum.dat";

            //AUTOファイル
            FOLDANAME_SAVE_NN_INFO = SAVE_PATH + "\\SaveNNInfo\\NNInfo";
            FOLDANAME_SAVE_BPTEA = SAVE_PATH + "\\SaveBPtea\\Bptea";
            FOLDANAME_SAVE_TEARESULT = SAVE_PATH + "\\SaveTeaResult\\Result";
            FOLDANAME_SAVE_TESTRESULT = SAVE_PATH + "\\SaveTestResult\\Result";
            FOLDANAME_SAVE_EVA1RESULT = SAVE_PATH + "\\SaveEva1Result\\Result";
            FOLDANAME_SAVE_EVA2RESULT = SAVE_PATH + "\\SaveEva2Result\\Result";
            FOLDANAME_SAVE_PARA_AUTO = SAVE_PATH + "\\SaveParaAuto";
            FILENAME_SAVE_PARA_AUTO = SAVE_PATH + "\\SaveParaAuto\\Result.dat";
            FOLDANAME_SAVE_ZEMI = SAVE_PATH + "\\Zemi";
            FILENAME_SAVE_ZEMI = SAVE_PATH + "\\Zemi\\Zemi.dat";
            FILENAME_SAVE_CALTIME = SAVE_PATH + "\\Zemi\\Cal.dat";

            //SBHファイル用
            FOLDANAME_SCHEDULE_RESULT=SBH_PATH+ "\\JobOrder";
            FILENAME_SCHEDULE_RESULT= SBH_PATH + "\\JobOrder\\oder";
        }
    }
}
