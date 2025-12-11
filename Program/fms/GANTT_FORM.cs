using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace fms
{
    public class GANTT_FORM : Form
    {
        //クラス変数
        public FILE file;
        public SIM simulator;
        public HOST_COMPUTER hostComputer;
        public SCHEDULING_GA ga;
        public NNT nnt;
        public GS gs;
        public BO bo;
        public JOB FirstJob;
        public JOB CurJob;
        public PROCESS Process;
        public FMS_MACHINE_LEARNING MachineLearning;
        public SBH sbh;

        //現在のモード
        public int CurMode;

        //GanttChart出力用
        private ToolBar ToolBar1;
        private Panel MainPanel;
        private PictureBox TitlePictureBox;
        private PictureBox VPictureBox;
        private PictureBox HPictureBox;
        private PictureBox MainPictureBox;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label1;
        private Button goButton;
        private ComboBox timeSpanConboBox;
        private NumericUpDown numericUpDown1;
        private NumericUpDown jobNumUpDown;
        private NumericUpDown fileNumericUpDown;
        private CheckBox drawModeCheckBox;
        private CheckBox colorfulCheckBox;

        //GanttChart出力用
        private int FileNum;
        private int Trial;
        private int Generation;
        private int BestIndividual;
        private double Fitness;
        private double AveFitness;

        //GanttChart基本設計用
        private int EVERY_TIME;//上に表示する時間間隔
        private double ONE_TIME_SPAN;//1system time間のピクセル
        private const int EVERY_TIME_SPAN = 100; //上に表示する時間間隔の周期
        private const int UNDER_HEIGHT_OF_MAIN = 350;
        private const int RIGHT_WIDTH_OF_MAIN = 10;
        private const int MIN_WIDTH_OF_MAIN = 1200;
        private const int BOX_HEIGHT = 40;//枠の高さ
        private const byte TRANSLUCENT = 40;//半透明の濃さ(0～255)
        private string[] MACHINE_NAME;//ガントチャート用機械[機械番号]

        //GanttChart応用設計用
        private int DrawMode;
        private int MaxSystemTime;//SystemTimeの最大値
        private int LimitTime;//納期に遅れそうな状態にする時間の境界
        private int mouseX;//フォームから見たマウスカーソルの座標
        private int mouseY;//フォームから見たマウスカーソルの座標
        private int panelX;//ガントチャートパネルから見たマウスカーソルの位置
        private int panelY;//ガントチャートパネルから見たマウスカーソルの位置
        private bool didStart = false;//ガントチャート描写を開始したかどうか．
        private JOB[] FirstJobs;//ファイル別の最良ジョブ[ファイル番号, ジョブ番号]

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public GANTT_FORM()
        {
            InitializeGantt();
            //
            // Windows フォーム デザイナ サポートに必要です。
            //
            InitializeComponent();

            //
            // TODO: InitializeComponent 呼び出しの後に、コンストラクタ コードを追加してください。
            //
            file = new FILE();
            fileNumericUpDown.Maximum = BASE.FILE_MAX - 1;

            // システムタイムの表記をセット
            ONE_TIME_SPAN = double.Parse(timeSpanConboBox.Text);
            EVERY_TIME = (int)(EVERY_TIME_SPAN / ONE_TIME_SPAN);
            LimitTime = (int)numericUpDown1.Value;

            // 始めはこのモード
            DrawMode = GANTT_BASE.ALL_JOB_DRAW_MODE;

            //機械の名前
            MACHINE_NAME = new string[BASE.MACHINE_MAX + 1];
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                MACHINE_NAME[mNum] = "M" + mNum.ToString();
            }
        }

        /// <summary>
        /// プログラムを軽量化する
        /// </summary>
        public void ReductionProgram()
        {
            ResetDirectoryDISP();
            ResetDirectoryGA();
        }

        /// <summary>
        /// GANTTを初期化する
        /// </summary>
        private void InitializeGantt()
        {
            FirstJobs = new JOB[BASE.FILE_MAX];
        }

        #region Windows フォーム デザイナで生成されたコード 
        /// <summary>
        /// デザイナ サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディタで変更しないでください。c
        /// </summary>
        private void InitializeComponent()
        {
            this.ToolBar1 = new System.Windows.Forms.ToolBar();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.TitlePictureBox = new System.Windows.Forms.PictureBox();
            this.VPictureBox = new System.Windows.Forms.PictureBox();
            this.HPictureBox = new System.Windows.Forms.PictureBox();
            this.MainPictureBox = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.goButton = new System.Windows.Forms.Button();
            this.timeSpanConboBox = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.drawModeCheckBox = new System.Windows.Forms.CheckBox();
            this.jobNumUpDown = new System.Windows.Forms.NumericUpDown();
            this.colorfulCheckBox = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.fileNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.MainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TitlePictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MainPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobNumUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // ToolBar1
            // 
            this.ToolBar1.DropDownArrows = true;
            this.ToolBar1.Location = new System.Drawing.Point(0, 0);
            this.ToolBar1.Name = "ToolBar1";
            this.ToolBar1.ShowToolTips = true;
            this.ToolBar1.Size = new System.Drawing.Size(1328, 42);
            this.ToolBar1.TabIndex = 0;
            // 
            // MainPanel
            // 
            this.MainPanel.AutoScroll = true;
            this.MainPanel.BackColor = System.Drawing.SystemColors.Control;
            this.MainPanel.Controls.Add(this.TitlePictureBox);
            this.MainPanel.Controls.Add(this.VPictureBox);
            this.MainPanel.Controls.Add(this.HPictureBox);
            this.MainPanel.Controls.Add(this.MainPictureBox);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(0, 42);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(1328, 742);
            this.MainPanel.TabIndex = 14;
            // 
            // TitlePictureBox
            // 
            this.TitlePictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.TitlePictureBox.Location = new System.Drawing.Point(0, 0);
            this.TitlePictureBox.Name = "TitlePictureBox";
            this.TitlePictureBox.Size = new System.Drawing.Size(144, 72);
            this.TitlePictureBox.TabIndex = 3;
            this.TitlePictureBox.TabStop = false;
            this.TitlePictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.TitlePictureBox_Paint);
            // 
            // VPictureBox
            // 
            this.VPictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.VPictureBox.Dock = System.Windows.Forms.DockStyle.Left;
            this.VPictureBox.Location = new System.Drawing.Point(0, 72);
            this.VPictureBox.Name = "VPictureBox";
            this.VPictureBox.Size = new System.Drawing.Size(144, 670);
            this.VPictureBox.TabIndex = 2;
            this.VPictureBox.TabStop = false;
            this.VPictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.VPictureBox_Paint);
            // 
            // HPictureBox
            // 
            this.HPictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.HPictureBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.HPictureBox.Location = new System.Drawing.Point(0, 0);
            this.HPictureBox.Name = "HPictureBox";
            this.HPictureBox.Size = new System.Drawing.Size(1328, 72);
            this.HPictureBox.TabIndex = 1;
            this.HPictureBox.TabStop = false;
            this.HPictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.HPictureBox_Paint);
            // 
            // MainPictureBox
            // 
            this.MainPictureBox.BackColor = System.Drawing.Color.White;
            this.MainPictureBox.Location = new System.Drawing.Point(144, 72);
            this.MainPictureBox.Name = "MainPictureBox";
            this.MainPictureBox.Size = new System.Drawing.Size(1244, 670);
            this.MainPictureBox.TabIndex = 0;
            this.MainPictureBox.TabStop = false;
            this.MainPictureBox.Click += new System.EventHandler(this.mainPictureBox_Click);
            this.MainPictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.MainPictureBox_Paint);
            this.MainPictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.mainPictureBox_MouseMove);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("MS UI Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label4.Location = new System.Drawing.Point(200, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 24);
            this.label4.TabIndex = 18;
            this.label4.Text = "納期間近ジョブ：納期余裕";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(328, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 12);
            this.label5.TabIndex = 23;
            this.label5.Text = "以下";
            // 
            // goButton
            // 
            this.goButton.Location = new System.Drawing.Point(8, 12);
            this.goButton.Name = "goButton";
            this.goButton.Size = new System.Drawing.Size(88, 23);
            this.goButton.TabIndex = 1;
            this.goButton.Text = "ファイルを開く";
            this.goButton.Click += new System.EventHandler(this.goButton_Click);
            // 
            // timeSpanConboBox
            // 
            this.timeSpanConboBox.Items.AddRange(new object[] {
            "3.0",
            "2.0",
            "1.0",
            "0.9",
            "0.8",
            "0.7",
            "0.6",
            "0.5",
            "0.45",
            "0.40",
            "0.39",
            "0.38",
            "0.37",
            "0.36",
            "0.35",
            "0.34",
            "0.33",
            "0.32",
            "0.31",
            "0.30",
            "0.29",
            "0.28",
            "0.27",
            "0.26",
            "0.25",
            "0.24",
            "0.23",
            "0.22",
            "0.21",
            "0.20",
            "0.19",
            "0.18",
            "0.17",
            "0.16",
            "0.15",
            "0.14",
            "0.13",
            "0.12",
            "0.11",
            "0.10",
            "0.09",
            "0.08",
            "0.07",
            "0.06",
            "0.05",
            "0.04",
            "0.03",
            "0.02",
            "0.01"});
            this.timeSpanConboBox.Location = new System.Drawing.Point(424, 13);
            this.timeSpanConboBox.Name = "timeSpanConboBox";
            this.timeSpanConboBox.Size = new System.Drawing.Size(56, 20);
            this.timeSpanConboBox.TabIndex = 26;
            this.timeSpanConboBox.Text = "0.50";
            this.timeSpanConboBox.SelectedIndexChanged += new System.EventHandler(this.timeSpanConboBox_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(376, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 12);
            this.label6.TabIndex = 25;
            this.label6.Text = "time間隔";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDown1.Location = new System.Drawing.Point(280, 14);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(48, 19);
            this.numericUpDown1.TabIndex = 27;
            this.numericUpDown1.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.limitTextBox_TextChanged);
            // 
            // drawModeCheckBox
            // 
            this.drawModeCheckBox.Enabled = false;
            this.drawModeCheckBox.Location = new System.Drawing.Point(520, 11);
            this.drawModeCheckBox.Name = "drawModeCheckBox";
            this.drawModeCheckBox.Size = new System.Drawing.Size(96, 24);
            this.drawModeCheckBox.TabIndex = 29;
            this.drawModeCheckBox.Text = "ジョブ別に表示";
            this.drawModeCheckBox.CheckedChanged += new System.EventHandler(this.drawModeCheckBox_CheckedChanged);
            // 
            // jobNumUpDown
            // 
            this.jobNumUpDown.Enabled = false;
            this.jobNumUpDown.Location = new System.Drawing.Point(616, 14);
            this.jobNumUpDown.Maximum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.jobNumUpDown.Name = "jobNumUpDown";
            this.jobNumUpDown.Size = new System.Drawing.Size(56, 19);
            this.jobNumUpDown.TabIndex = 28;
            this.jobNumUpDown.ValueChanged += new System.EventHandler(this.jobNumUpDown_ValueChanged);
            // 
            // colorfulCheckBox
            // 
            this.colorfulCheckBox.Location = new System.Drawing.Point(680, 11);
            this.colorfulCheckBox.Name = "colorfulCheckBox";
            this.colorfulCheckBox.Size = new System.Drawing.Size(104, 24);
            this.colorfulCheckBox.TabIndex = 30;
            this.colorfulCheckBox.Text = "カラフル表示";
            this.colorfulCheckBox.CheckedChanged += new System.EventHandler(this.colorfulCheckBox_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Enabled = false;
            this.label1.Location = new System.Drawing.Point(112, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(24, 12);
            this.label1.TabIndex = 33;
            this.label1.Text = "File";
            // 
            // fileNumericUpDown
            // 
            this.fileNumericUpDown.Location = new System.Drawing.Point(136, 14);
            this.fileNumericUpDown.Maximum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.fileNumericUpDown.Name = "fileNumericUpDown";
            this.fileNumericUpDown.Size = new System.Drawing.Size(40, 19);
            this.fileNumericUpDown.TabIndex = 34;
            this.fileNumericUpDown.ValueChanged += new System.EventHandler(this.fileNumericUpDown_ValueChanged);
            // 
            // GanttChartForm
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 12);
            this.ClientSize = new System.Drawing.Size(1328, 784);
            this.Controls.Add(this.fileNumericUpDown);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.colorfulCheckBox);
            this.Controls.Add(this.drawModeCheckBox);
            this.Controls.Add(this.jobNumUpDown);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.timeSpanConboBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.goButton);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.ToolBar1);
            this.Name = "GanttChartForm";
            this.Text = "ガントチャート";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.MainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TitlePictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MainPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobNumUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        /// <summary>
        /// simulationのmodeをset
        /// </summary>
        /// <param name="mode"></param>
        public void SetCurMode(int mode)
        {
            CurMode = mode;//分岐処理を実行するために現在のモードを設定する

            switch (CurMode)
            {
                //ディスパッチングルール
                case GANTT_BASE.DISP_MODE:
                    goButton.Text = "DISPスタート";
                    Text = "リアルタイムシミュレータ";
                    break;

                //遺伝的アルゴリズム
                case GANTT_BASE.GA_MODE:
                    goButton.Text = "GAスタート";
                    Text = "静的GA最適化";
                    break;

                //ニューラルネットワーク関連
                case GANTT_BASE.NNT_MODE:
                    goButton.Text = "NNスタート";
                    Text = "NN学習";
                    break;

                //その他の場合
                default:
                    goButton.Text = "スタート";
                    break;
            }
        }

        /// <summary>
        /// ボタンをクリックすることで、ファイルを読み込んでガントチャートを描く等の開始処理を行う。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void goButton_Click(object sender, EventArgs e)
        {
            Start();
        }

        /// <summary>
        /// ファイルを読み込んでガントチャートを描く等の開始処理を行う
        /// </summary>
        public void Start()
        {
            switch (CurMode)
            {
                //ディスパッチングルールでシミュレーション
                case GANTT_BASE.DISP_MODE:
                    StartDISP();
                    break;

                //遺伝的アルゴリズムでシミュレーション
                case GANTT_BASE.GA_MODE:
                    StartGA();
                    break;

                //ニューラルネットワークでシミュレーション
                case GANTT_BASE.NNT_MODE:
                    StartNN();
                    break;

                //線形結合評価関数を探索
                case GANTT_BASE.GS_MODE:
                    StartGS();
                    break;

                case GANTT_BASE.BO_MODE:
                    StartBO();
                    break;



                case GANTT_BASE.MACHINE_LEARNING_MODE:
                    StartMACHINE_LEARNING();
                    break;
                case GANTT_BASE.SBH_MODE:
                    StartSBH();
                    break;
            }
        }

        /// <summary>
        /// ディスパッチングルールでシミュレーションを開始する
        /// </summary>
        public void StartDISP()
        {
            /********DISPで使用するディレクトリのリセット************/
            ResetDirectoryDISP();
            /********************************************************/

            /********オブジェクト生成と共通化************/
            simulator = new SIM(this);//オブジェクトの生成
            hostComputer = simulator.hostComputer;//オブジェクトの共通化
            /********************************************/

            /********DISPでシミュレーション************/
            simulator.StartDISP();
            /******************************************/
        }

        /// <summary>
        /// GAでシミュレーションを開始する
        /// </summary>
        private void StartGA()
        {
            /********GAで使用するディレクトリのリセット************/
            ResetDirectoryGA();
            /********************************************************/

            /********オブジェクト生成と共通化************/
            ga = new SCHEDULING_GA(this);
            simulator = ga.simulator;
            hostComputer = simulator.hostComputer;
            /********************************************/

            /********GAでシミュレーション************/
            ga.StartGA();
            /****************************************/
        }

        /// <summary>
        /// SBHでシミュレーションを開始する
        /// </summary>
        private void StartSBH()
        {
            //ガントチャートディレクトリ，RESULTディレクトリ，teaディレクトリ，BPteaディレクトリを作成，下ではteaのGAディレクトリを作成
            UTIL.ResetDirectory(file.FOLDANAME_RESULT);

            //SBHクラスの設定を行うためにオブジェクト生成し，設定を行う
            NOMAL_GA.MODE=NOMAL_GA.SBH;
            sbh = new SBH(this);

            //オブジェクトを返す
            simulator = sbh.simulator;
            hostComputer = simulator.hostComputer;

            //SBHによってすべてのシミュレーションを完成させる
            if (BASE_SBH.LEARNING_MODE == BASE.ON)
            {
                sbh.CreateTeaData();
            }
            else
            {
                sbh.StartSBH();
            }

            //スケジューリング結果の統計量算出
            hostComputer.StatisticsResult();
        }


        /// <summary>
        /// NN学習を開始する
        /// </summary>
        private void StartNN()
        {
            /********DISPで使用するディレクトリのリセット************/
            UTIL.ResetDirectory(file.FOLDANAME_RESULT);
            /********************************************************/

            /********オブジェクト生成************/
            nnt = new NNT(this);
            /************************************/

            /********DISPでシミュレーション************/
            nnt.StartNN();
            /******************************************/
        }

        private void StartGS()
        {
            /********DISPで使用するディレクトリのリセット************/
            UTIL.ResetDirectory(file.FOLDANAME_RESULT);
            /********************************************************/

            /********オブジェクト生成************/
            gs = new GS(this);
            /************************************/

            /********DISPでシミュレーション************/
            gs.Learn_GS();
            /******************************************/
        }


        private void StartBO()
        {
            /********DISPで使用するディレクトリのリセット************/
            UTIL.ResetDirectory(file.FOLDANAME_RESULT);
            /********************************************************/

            /********オブジェクト生成************/
            bo = new BO(this);
            /************************************/

            /********DISPでシミュレーション************/
            if(BASE_LC.BO_DELTA_CHANGE_MODE)
            {
                bo.Learn_BO_Deltachange();
            }
            else
            {
                bo.Learn_BO();
            }
            /******************************************/
        }



        /// <summary>
        /// 誤差逆伝播法による機械学習
        /// </summary>
        private void StartMACHINE_LEARNING()
        {
            UTIL.ResetDirectory(file.FOLDANAME_RESULT);

            MachineLearning = new FMS_MACHINE_LEARNING(this);
            MachineLearning.StartMACHINE_LEARNING();
        }

        /// <summary>
        /// ディスパッチングルールで使用するディレクトリをリセット
        /// </summary>
        private void ResetDirectoryDISP()
        {
            //StreamWriterでoverWriteの部分をtrueにしている場合下にずっと書かれていくので中身のファイルを削除，または無ければ作成
            UTIL.ResetDirectory(file.FOLDANAME_RESULT);
            UTIL.ResetDirectory(file.FOLDANAME_NN_BPTEA);
            UTIL.ResetDirectory(file.FOLDANAME_PREATC_ALLPARA);
            UTIL.ResetDirectory(file.FOLDANAME_ATC_TRIAL_ALLPARA);
            UTIL.ResetDirectory(file.FOLDANAME_PREATC_BESTPARA);
            UTIL.ResetDirectory(file.FOLDANAME_ATC_TRIAL_BESTPARA);
            UTIL.ResetDirectory(file.FOLDANAME_NN_SEPARATEPARTS);
            UTIL.ResetDirectory(file.FOLDANAME_NN_SEPARATETOTALJOB);
        }

        /// <summary>
        /// GAで使用するディレクトリのリセット
        /// </summary>
        private void ResetDirectoryGA()
        {
            //StreamWriterでoverWriteの部分をtrueにしている場合下にずっと書かれていくので中身のファイルを削除，または無ければ作成
            UTIL.ResetDirectory(file.FOLDANAME_RESULT);
            UTIL.ResetDirectory(file.FOLDANAME_NN_BPTEA);
            UTIL.ResetDirectory(file.FOLDANAME_GA_RESULT);
            for (int trialNum = 0; trialNum < SCHEDULING_GA.TRIAL; trialNum++)
            {
                UTIL.ResetDirectory(file.FILENAME_GA_RESULT_TRIAL + trialNum);
            }
            UTIL.ResetDirectory(file.FOLDANAME_PREATC_ALLPARA);
            UTIL.ResetDirectory(file.FOLDANAME_ATC_TRIAL_ALLPARA);
            UTIL.ResetDirectory(file.FOLDANAME_PREATC_BESTPARA);
            UTIL.ResetDirectory(file.FOLDANAME_ATC_TRIAL_BESTPARA);
            UTIL.ResetDirectory(file.FOLDANAME_GA_CHARACTOR);
            UTIL.ResetDirectory(file.FOLDANAME_SCHEDULE_RESULT);
            File.Delete(file.FILENAME_GA_PARETO_FRONT);
        }

        /// <summary>
        /// Ganttchartを開始する
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="doDrawGantt"></param>
        public void StartGanttChart(int fNum, bool doDrawGantt)
        {
            if (!doDrawGantt) return;

            //ガントチャート準備
            PrepareGanttChart(fNum);

            //ガントチャート描写
            DrawGanttChart();
        }

        /// <summary>
        /// Ganttchartを各準備をする
        /// </summary>
        /// <param name="fNum"></param>
        private void PrepareGanttChart(int fNum)
        {
            FileNum = fNum;

            // 開始した
            didStart = true;
            drawModeCheckBox.Enabled = true;

            //スケジューリング完了時刻
            int allJobCompletionTime = int.MinValue;
            FirstJob = hostComputer.FirstJob.FirstJobCopy();
            CurJob = FirstJob;
            do
            {
                allJobCompletionTime = Math.Max(allJobCompletionTime, CurJob.CompletionTime);
                CurJob = CurJob.right;
            } while (CurJob != null);

            //メインピクチャーの幅を設定しなおす
            MaxSystemTime = allJobCompletionTime + 100;
            MainPictureBox.Width = (int)(MaxSystemTime * ONE_TIME_SPAN) + RIGHT_WIDTH_OF_MAIN;
            MainPictureBox.Width = Math.Max(MainPictureBox.Width, MIN_WIDTH_OF_MAIN);
            MainPictureBox.Height = 100 * BASE.MACHINE_MAX + UNDER_HEIGHT_OF_MAIN;

            //ジョブの遅れモードを変更する
            CurJob = FirstJob;
            do
            {
                CurJob.SetLimitTime(LimitTime);
                CurJob = CurJob.right;
            } while (CurJob != null);

            //メイン以外書く
            TitlePaint(TitlePictureBox.CreateGraphics());
            HPaint(HPictureBox.CreateGraphics());
            VPaint(VPictureBox.CreateGraphics());
        }

        /// <summary>
		/// タイトルピクチャーボックスに斜線を描写する。
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void TitlePictureBox_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            TitlePaint(g);
        }

        /// <summary>
        /// タイトルピクチャーボックスに斜線を描写
        /// </summary>
        /// <param name="g"></param>
        private void TitlePaint(Graphics g)
        {
            g.Clear(TitlePictureBox.BackColor);

            Point leftTop, rightBottom;
            leftTop = new Point(0, 0);
            rightBottom = new Point(TitlePictureBox.Width, TitlePictureBox.Height);
            g.DrawLine(GANTT_BASE.BlackPen, leftTop, rightBottom);
            g.DrawString("Machine", GANTT_BASE.Font12, GANTT_BASE.BlackBrush, 15, 45);
            g.DrawString("Time", GANTT_BASE.Font12, GANTT_BASE.BlackBrush, 70, 10);
        }

        /// <summary>
		/// 上枠に各システムタイムを再描写する。
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void HPictureBox_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            HPaint(g);
        }

        /// <summary>
        /// 上枠に各システムタイムを描写
        /// </summary>
        /// <param name="g"></param>
        private void HPaint(Graphics g)
        {
            g.Clear(HPictureBox.BackColor);

            int span = EVERY_TIME;
            Point top, bottom;
            for (int sTime = 0; sTime <= MaxSystemTime; sTime += span)
            {
                top = new Point(TitlePictureBox.Width + (int)(sTime * ONE_TIME_SPAN), 0);
                bottom = new Point(TitlePictureBox.Width + (int)(sTime * ONE_TIME_SPAN), HPictureBox.Height);
                GANTT_BASE.BlackPen.DashStyle = DashStyle.Solid;
                g.DrawLine(GANTT_BASE.BlackPen, top, bottom);
                g.DrawString(sTime.ToString(), GANTT_BASE.Font8, GANTT_BASE.BlackBrush,
                    new Point(bottom.X + 3, bottom.Y - 20));
            }
        }

        /// <summary>
		/// 機械番号や横線を描写する。
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void VPictureBox_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            VPaint(g);
        }

        /// <summary>
        /// 横枠の機械情報を書く
        /// </summary>
        /// <param name="g"></param>
        private void VPaint(Graphics g)
        {
            g.Clear(VPictureBox.BackColor);

            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                g.DrawLine(GANTT_BASE.BlackPen, new Point(0, BOX_HEIGHT * mNum), new Point(VPictureBox.Width, BOX_HEIGHT * mNum));
                g.DrawString(MACHINE_NAME[mNum], GANTT_BASE.Font16, GANTT_BASE.BlackBrush,
                    new Point(15, BOX_HEIGHT * mNum - BOX_HEIGHT / 2 - 8));
            }
        }

        /// <summary>
		/// ガントチャートを再描写する。
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void MainPictureBox_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            MainPaint(g);
        }

        /// <summary>
        /// Ganttchartを描写する
        /// </summary>
        /// <param name="g"></param>
        private void MainPaint(Graphics g)
        {
            //スタートしてなかったら戻る
            if (!didStart) return;

            //背景色を消す
            g.Clear(MainPictureBox.BackColor);

            //各システムタイムごとに縦線を引く
            Point top, bottom;
            for (int sTime = 0; sTime <= MaxSystemTime; sTime += EVERY_TIME)
            {
                top = new Point((int)(sTime * ONE_TIME_SPAN), 0);
                bottom = new Point((int)(sTime * ONE_TIME_SPAN), BOX_HEIGHT * BASE.MACHINE_MAX);
                GANTT_BASE.DarkGrayPen.DashStyle = DashStyle.Dash;
                g.DrawLine(GANTT_BASE.DarkGrayPen, top, bottom);
            }

            //機械の行ごとに横線を引く
            Point left, right;
            for (int mNum = 1; mNum <= BASE.MACHINE_MAX; mNum++)
            {
                left = new Point(0, BOX_HEIGHT * (mNum));
                right = new Point(MainPictureBox.Width, BOX_HEIGHT * (mNum));
                GANTT_BASE.DarkGrayPen.DashStyle = DashStyle.Solid;
                g.DrawLine(GANTT_BASE.DarkGrayPen, left, right);
            }

            //ジョブのガントチャートを描写
            switch (DrawMode)
            {
                case GANTT_BASE.ALL_JOB_DRAW_MODE:
                    if (!colorfulCheckBox.Checked)
                    {
                        DrawAllUpdate(g, ONE_TIME_SPAN, LimitTime);
                    }
                    else
                    {
                        CurJob = FirstJob;
                        do
                        {
                            DrawColorful(g, DrawMode, ONE_TIME_SPAN, 255, false);
                            CurJob = CurJob.right;
                        } while (CurJob != null);
                    }
                    break;

                case GANTT_BASE.SINGLE_JOB_DRAW_MODE:
                    CurJob = FirstJob;
                    do
                    {
                        if (CurJob.JobNum == (int)jobNumUpDown.Value)
                        {
                            DrawColorful(g, DrawMode, ONE_TIME_SPAN, 255, true);
                        }
                        else
                        {
                            DrawColorful(g, DrawMode, ONE_TIME_SPAN, TRANSLUCENT, false);
                        }
                        CurJob = CurJob.right;
                    } while (CurJob != null);
                    break;
            }

            // 必要な情報を描写
            g.DrawString("FIleNumber: " + FileNum.ToString(), GANTT_BASE.Font12, GANTT_BASE.BlackBrush,
                10, BOX_HEIGHT * (float)BASE.MACHINE_MAX + 30);

            // 単純シミュレーション時のルール
            if (CurMode == GANTT_BASE.DISP_MODE)
            {
                g.DrawString("Dispatching Rule: " + RuleToString(BASE.SELECT_RULE), GANTT_BASE.Font12, GANTT_BASE.BlackBrush,
                    10, BOX_HEIGHT * (float)BASE.MACHINE_MAX + 60);
            }

            // GA用
            if (CurMode == GANTT_BASE.GA_MODE)
            {
                g.DrawString("Trial: " + Trial,
                    GANTT_BASE.Font12, GANTT_BASE.BlackBrush, 10, BOX_HEIGHT * (float)BASE.MACHINE_MAX + 60);
                g.DrawString("Generation: " + Generation,
                    GANTT_BASE.Font12, GANTT_BASE.BlackBrush, 10, BOX_HEIGHT * (float)BASE.MACHINE_MAX + 90);
                g.DrawString("BestIndividual: " + BestIndividual + "\t\tFitness: " + Math.Round(Fitness, 2) + "\t\tAveFitness: " + Math.Round(AveFitness, 2),
                    GANTT_BASE.Font12, GANTT_BASE.BlackBrush, 10, BOX_HEIGHT * (float)BASE.MACHINE_MAX + 120);
                g.DrawString("GA MixRule: " + "GA" + "+" + RuleToString(BASE.SELECT_RULE),
                    GANTT_BASE.Font12, GANTT_BASE.BlackBrush, 10, BOX_HEIGHT * (float)BASE.MACHINE_MAX + 150);
            }
        }

        /// <summary>
        /// ガントチャート更新スケジューリング用に全工程を描く。（赤青黄色）
        /// </summary>
        /// <param name="g"></param>
        /// <param name="span"></param>
        /// <param name="limitTime"></param>
        public void DrawAllUpdate(Graphics g, double span, int limitTime)
        {
            int alpha = 255;
            SolidBrush brush;
            Color blue = Color.FromArgb(alpha, Color.Blue);
            Color yellow = Color.FromArgb(alpha, Color.Yellow);
            Color red = Color.FromArgb(alpha, Color.Red);
            Color blueViolet = Color.FromArgb(alpha, Color.BlueViolet);
            CurJob = FirstJob;
            do
            {
                // ジョブ別に色を分けたブラシとペン
                SolidBrush brush2 = new SolidBrush(GANTT_BASE.color[CurJob.JobNum % GANTT_BASE.color.Length]);

                //ガントチャートの四角を描く
                for (int pNum = 1; pNum <= CurJob.TotalProcessNum; pNum++)
                {
                    //大きさ決定
                    Process = CurJob.GetProcess(pNum);
                    Process.X = (int)(Process.ProcessStartTime * span);
                    Process.Y = Process.ProcessMachineNum * BOX_HEIGHT - BOX_HEIGHT + BOX_HEIGHT / 5;
                    Process.Width = (int)(Process.ProcessTime * span);
                    Process.Height = BOX_HEIGHT / 2;

                    //納期遅れしていないならば青色
                    if (CurJob.LateMode == JOB.OK)
                    {
                        brush = new SolidBrush(blue);
                    }
                    //納期遅れしそうならば黄色
                    else if (CurJob.LateMode == JOB.NEARLY_LATE)
                    {
                        brush = new SolidBrush(yellow);
                    }
                    //納期遅れしているなら赤色
                    else
                    {
                        brush = new SolidBrush(red);
                    }

                    // 第一工程は紫色
                    if (pNum == 1)
                    {
                        brush = new SolidBrush(blueViolet);
                    }
                    g.FillRectangle(brush, Process.X, Process.Y, Process.Width, Process.Height);

                    //ジョブ番号や工程等を描写
                    g.DrawString(CurJob.JobNum.ToString(), GANTT_BASE.Font8, brush2, Process.X, Process.Y + Process.Height);
                }
                CurJob = CurJob.right;
            } while (CurJob != null);
        }

        /// <summary>
        /// ジョブに透明度を考慮してガントチャートを描く。（カラフル）
        /// </summary>
        /// <param name="g"></param>
        /// <param name="mode"></param>
        /// <param name="span"></param>
        /// <param name="alpha"></param>
        /// <param name="dueBool"></param>
        public void DrawColorful(Graphics g, int mode, double span, byte alpha, bool dueBool)
        {
            Color col = Color.FromArgb(alpha, GANTT_BASE.color[CurJob.JobNum % GANTT_BASE.color.Length]);
            SolidBrush brush = new SolidBrush(col);

            //カラフルモードで書く
            for (int pNum = 1; pNum <= CurJob.TotalProcessNum; pNum++)
            {
                //大きさ決定
                Process = CurJob.GetProcess(pNum);
                Process.X = (int)(Process.ProcessStartTime * span);
                Process.Y = Process.ProcessMachineNum * BOX_HEIGHT - BOX_HEIGHT + BOX_HEIGHT / 5;
                Process.Width = (int)((Process.ProcessTime) * span);
                Process.Height = BOX_HEIGHT / 2;

                //納期に間に合ったら普通の四角
                if (CurJob.LateMode != JOB.LATE)
                {
                    g.FillRectangle(brush, Process.X, Process.Y, Process.Width, Process.Height);
                }
                //納期に間に合わなかった時の処理
                else
                {
                    g.FillEllipse(brush, Process.X, Process.Y, Process.Width, Process.Height);
                }

                // ジョブ番号や工程等を描写
                if (mode == GANTT_BASE.ALL_JOB_DRAW_MODE)
                {
                    g.DrawString(CurJob.JobNum.ToString(), GANTT_BASE.Font8, brush, Process.X, Process.Y + Process.Height);
                }

                // ジョブ別表示の時の処理
                if (dueBool)
                {
                    // ジョブ別に描く時
                    g.DrawString(CurJob.JobNum + "：" + CurJob.TotalProcessNum + "（" + pNum + "）",
                        GANTT_BASE.Font8, brush, Process.X, Process.Y + Process.Height);

                    // つまり、最後のジョブの描写の時
                    if (pNum == CurJob.TotalProcessNum)
                    {
                        // 投入時間に線を引く
                        Point top, bottom;
                        top = new Point((int)(CurJob.ArrivalTime * span), 0);
                        bottom = new Point((int)(CurJob.ArrivalTime * span), (BASE.MACHINE_MAX + 4) * BOX_HEIGHT + 20);
                        Pen pen = new Pen(brush, 2);
                        pen.DashStyle = DashStyle.DashDot;
                        g.DrawLine(pen, top, bottom);

                        g.DrawString("ArrivalTime: " + CurJob.ArrivalTime, GANTT_BASE.Font12, brush, bottom);

                        //納期の時間に線を引く
                        top = new Point((int)(CurJob.DueDate * span), 0);
                        bottom = new Point((int)(CurJob.DueDate * span), (BASE.MACHINE_MAX + 4) * BOX_HEIGHT + 40);
                        pen = new Pen(brush, 2);
                        pen.DashStyle = DashStyle.DashDotDot;
                        g.DrawLine(pen, top, bottom);
                        g.DrawString("DueDate: " + CurJob.DueDate, GANTT_BASE.Font12, brush, bottom);

                        // 納期余裕を描写する
                        bottom = new Point((int)(CurJob.DueDate * span), (BASE.MACHINE_MAX + 4) * BOX_HEIGHT + 60);
                        g.DrawString("Margin: " + (CurJob.DueDate - Process.ProcessFinishTime),
                            GANTT_BASE.Font12, GANTT_BASE.RedBrush, bottom);

                        // 納期遅れコストを表示する
                        if (CurJob.LateMode == JOB.LATE)
                        {
                            bottom = new Point((int)(CurJob.DueDate * span), (BASE.MACHINE_MAX + 4) * BOX_HEIGHT + 80);
                            g.DrawString("DuePenaltyCost: " + (Process.ProcessFinishTime - CurJob.DueDate) * CurJob.DuePenalty,
                                GANTT_BASE.Font12, GANTT_BASE.RedBrush, bottom);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// GAの情報をセットする
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="trial"></param>
        /// <param name="generation"></param>
        /// <param name="bestIndividual"></param>
        /// <param name="fitness"></param>
        /// <param name="aveFitness"></param>
        public void SetGAInfo(int fNum, int trial, int generation, int bestIndividual, double fitness, double aveFitness)
        {
            FileNum = fNum;
            Trial = trial;
            BestIndividual = bestIndividual;
            Generation = generation;
            Fitness = fitness;
            AveFitness = aveFitness;
        }

        /// <summary>
        /// 表示タイム間隔が変更された時の処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timeSpanConboBox_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            ONE_TIME_SPAN = double.Parse(timeSpanConboBox.Text);
            EVERY_TIME = (int)(EVERY_TIME_SPAN / ONE_TIME_SPAN);
            EVERY_TIME = Math.Min(EVERY_TIME, MaxSystemTime);

            //ピクチャーボックスの幅と高さを設定し直す
            MainPictureBox.Width = (int)(MaxSystemTime * ONE_TIME_SPAN) + RIGHT_WIDTH_OF_MAIN;
            MainPictureBox.Width = Math.Max(MainPictureBox.Width, MIN_WIDTH_OF_MAIN);
            DrawGanttChart();
        }

        /// <summary>
        /// ジョブの描写モードを変更する。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void drawModeCheckBox_CheckedChanged(object sender, System.EventArgs e)
        {
            if (drawModeCheckBox.Checked)
            {
                jobNumUpDown.Enabled = true;
                jobNumUpDown.Maximum = BASE.JOB_MAX - 1;
                DrawMode = GANTT_BASE.SINGLE_JOB_DRAW_MODE;
            }
            else
            {
                jobNumUpDown.Enabled = false;
                DrawMode = GANTT_BASE.ALL_JOB_DRAW_MODE;
            }

            DrawGanttChart();
        }

        /// <summary>
        /// 遅れそうなジョブの定義が変わった時の処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void limitTextBox_TextChanged(object sender, System.EventArgs e)
        {
            //再定義
            LimitTime = (int)numericUpDown1.Value;
            CurJob = FirstJob;
            do
            {
                CurJob.SetLimitTime(LimitTime);
                CurJob = CurJob.right;
            } while (CurJob != null);

            DrawGanttChart();
        }

        /// <summary>
        /// ジョブ別に描写する時に、描写するジョブが変更された時に行う処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void jobNumUpDown_ValueChanged(object sender, System.EventArgs e)
        {
            DrawGanttChart();
        }

        /// <summary>
        /// このチェックボックスでジョブをカラフルにするモードに切り替える。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void colorfulCheckBox_CheckedChanged(object sender, System.EventArgs e)
        {
            DrawGanttChart();
        }

        /// <summary>
        /// ガントチャートが表示されているメインパネルを描画
        /// </summary>
        private void DrawGanttChart()
        {
            MainPaint(MainPictureBox.CreateGraphics());
            timeSpanConboBox.Update();
            Update();
        }

        /// <summary>
        /// それぞれのデータを格納しておく
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="drawGanttChart"></param>
        public void SaveGanttChartOfFile(int fNum, bool doDrawGantt)
        {
            if (doDrawGantt)
            {
                SaveFirstJobs(fNum);
            }
            else
            {
                if (BASE_ROLLING.SOL_MODE == BASE.ON)
                {
                    return;
                }
                Console.WriteLine("ファイル" + fNum + "終了");
            }
        }

        /// <summary>
        /// ファイル別の最良ジョブ群を保存する
        /// </summary>
        /// <param name="fNum"></param>
        /// <param name="GanttJobArray"></param>
        public void SaveFirstJobs(int fNum)
        {
            FirstJobs[fNum] = hostComputer.FirstJob;
        }

        /// <summary>
        /// 指定したファイル番号の最良ジョブ群を表示用ジョブにする
        /// </summary>
        /// <param name="fNum"></param>
        private void SetFirstJob(int fNum)
        {
            if (!didStart) return;

            FirstJob = FirstJobs[fNum];
        }

        /// <summary>
        /// ファイル番号を変更して、表示する情報を変更する。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void fileNumericUpDown_ValueChanged(object sender, System.EventArgs e)
        {
            FileNum = (int)fileNumericUpDown.Value;
            SetFirstJob(FileNum);
            DrawGanttChart();
        }

        /// <summary>
        /// マウスが移動した時に発生するイベント処理。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mainPictureBox_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            mouseX = e.X;
            mouseY = e.Y;
        }

        /// <summary>
        /// ガントチャートが描かれているパネルをクリックした時のイベント処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mainPictureBox_Click(object sender, System.EventArgs e)
        {
            if (!didStart) return;

            panelX = mouseX - MainPanel.Location.X;
            panelY = mouseY - MainPanel.Location.Y + ToolBar1.Height;

            int processNum;
            bool isEqualProcess = false;
            PROCESS process;
            PROCESS pushProcess = null;
            CurJob = FirstJob;
            do
            {
                for (processNum = 1; processNum <= CurJob.TotalProcessNum; processNum++)
                {
                    process = CurJob.GetProcess(processNum);
                    if (process.X <= panelX && panelX <= process.X + process.Width && process.Y <= panelY && panelY <= process.Y + process.Height)
                    {
                        pushProcess = CurJob.GetProcess(processNum);
                        isEqualProcess = true;
                        break;
                    }
                }

                if (isEqualProcess) break;
                CurJob = CurJob.right;
            } while (CurJob != null);

            if (pushProcess != null)
            {
                string message;
                message = "ジョブ：" + CurJob.JobNum + "\n\n"
                    + "総工程数：" + CurJob.TotalProcessNum + "\n\n"
                    + "工程：" + processNum + "\n\n"
                    + "処理機械：" + MACHINE_NAME[pushProcess.ProcessMachineNum] + "\n\n"
                    + "処理時間：" + pushProcess.ProcessTime + "\n\n"
                    + "処理開始時間：" + pushProcess.ProcessStartTime + "\n\n"
                    + "処理終了時間：" + pushProcess.ProcessFinishTime + "\n\n"
                    + "投入時刻：" + CurJob.ArrivalTime + "\n\n"
                    + "納期：" + CurJob.DueDate + "\n\n"
                    + "納期遅れ係数：" + CurJob.DuePenalty + "\n\n"
                    + "工程納期遅れ時間：" + (pushProcess.ProcessDueDate - pushProcess.ProcessFinishTime) + "\n\n"
                    + "納期ずれ：" + (CurJob.DueDate - CurJob.CompletionTime) + "\n\n"
                    + "工程納期遅れコスト：" + ((pushProcess.ProcessDueDate - pushProcess.ProcessFinishTime) * CurJob.DuePenalty) + "\n\n"
                    + "納期遅れコスト：" + ((CurJob.DueDate - CurJob.CompletionTime) * CurJob.DuePenalty);

                UTIL.Notice(message);
            }
        }

        /// <summary>
        /// 指定したルールの名前をstring型で返す。
        /// </summary>
        /// <param name="rule"></param>
        /// <returns></returns>
        public string RuleToString(int rule)
        {
            string name;

            switch (rule)
            {
                case BASE.MAKE_SOL_SCH://0
                    name = "MAKE_SOL_SCH";
                    BASE.SELECT_RULE = 0;
                    break;
                case BASE.SPT://1
                    name = "SPT";
                    break;
                case BASE.LPT://2
                    name = "LPT";
                    break;
                case BASE.FIFO://3
                    name = "FIFO";
                    break;

                //納期関係
                case BASE.SLACK://50
                    name = "SLACK";
                    break;
                case BASE.EDD://51
                    name = "EDD";
                    break;

                //納期コスト関連
                case BASE.remainSPTEDDATC://100
                    name = "rSEARC";
                    break;
                case BASE.DISP_GI://101
                    name = "DISP_GI";
                    break;
                case BASE.W_CR_SPT://102
                    name = "W_CR_SPT";
                    break;
                case BASE.GA:
                    name = "GA";
                    break;
                case -1000:
                    name = "UNKNOWN";
                    break;

                //NN関連
                case 1000:
                    name = "NN";
                    break;

                default:
                    name = rule.ToString();
                    break;
            }

            return name;
        }
    }
}
