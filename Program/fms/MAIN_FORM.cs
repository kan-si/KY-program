using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;
using Microsoft.VisualBasic.FileIO;
using static System.Net.WebRequestMethods;
using System.Security.Cryptography.X509Certificates;

namespace fms
{

    /// <summary>
    /// MainForm Class
    /// </summary>
    public class MAIN_FORM : Form
    {
        //クラス変数
        private FILE file;
        private GANTT_FORM gcf;
        private NN_FUNC nf;
        private ROLLING_FUNC rf;

        private System.Diagnostics.Process cppProcess;
        private MainMenu mainMenu1;
        private MenuItem menuItem1;
        private MenuItem menuItem2;
        private MenuItem menuItem3;
        private MenuItem menuItem6;
        private IContainer components;
        private MenuItem menuItem14;
        private MenuItem menuItem15;
        private MenuItem menuItem16;
        private MenuItem menuItem17;
        private MenuItem menuItem18;
        private MenuItem menuItem10;
        private MenuItem menuItem13;
        private MenuItem menuItem4;
        private MenuItem menuItem5;
        private MenuItem menuItem12;
        private MenuItem menuItem19;
        private MenuItem menuItem21;
        private MenuItem menuItem30;
        private MenuItem menuItem31;
        private MenuItem menuItem32;
        private MenuItem menuItem34;
        private MenuItem menuItem35;
        private MenuItem menuItem36;
        private MenuItem menuItem37;
        private MenuItem menuItem38;
        private MenuItem menuItem39;
        private MenuItem menuItem40;
        private MenuItem menuItem41;
        private MenuItem menuItem22;
        private MenuItem menuItem23;
        private MenuItem menuItem24;
        private MenuItem menuItem25;
        private MenuItem menuItem8;
        private MenuItem menuItem9;
        private MenuItem menuItem29;
        private MenuItem menuItem42;
        private MenuItem menuItem43;
        private MenuItem menuItem44;
        private MenuItem menuItem45;
        private MenuItem menuItem46;
        private MenuItem menuItem11;
        private MenuItem menuItem20;
        private MenuItem menuItem27;
        private MenuItem menuItem28;
        private MenuItem menuItem33;
        private MenuItem menuItem47;
        private MenuItem menuItem48;
        private MenuItem menuItem26;
        private MenuItem menuItem49;
        private MenuItem menuItem51;
        private MenuItem menuItem52;
        private MenuItem menuItem50;
        private MenuItem menuItem53;
        private MenuItem menuItem54;
        private MenuItem menuItem55;
        private MenuItem menuItem56;
        private MenuItem menuItem57;
        private MenuItem menuItem58;
        private MenuItem menuItem59;
        private MenuItem menuItem60;
        private MenuItem menuItem61;
        private MenuItem menuItem62;
        private MenuItem menuItem63;
        private MenuItem menuItem64;
        private MenuItem menuItem65;
        private MenuItem menuItem66;
        private MenuItem menuItem67;
        private MenuItem menuItem68;
        private MenuItem menuItem69;
        private MenuItem menuItem70;
        private MenuItem menuItem71;
        private MenuItem menuItem74;
        private MenuItem menuItem72;
        private MenuItem menuItem75;
        private MenuItem menuItem76;
        private MenuItem menuItem73;
        private MenuItem menuItem77;
        private MenuItem menuItem78;
        private MenuItem menuItem79;
        private MenuItem menuItem80;
        private MenuItem menuItem81;
        private MenuItem menuItem82;
        private MenuItem menuItem83;
        private MenuItem menuItem84;
        private MenuItem menuItem85;
        private MenuItem menuItem89;
        private MenuItem menuItem91;
        private MenuItem menuItem90;
        private MenuItem menuItem92;
        private MenuItem menuItem93;
        private MenuItem menuItem94;
        private MenuItem menuItem86;
        private MenuItem menuItem87;
        private MenuItem menuItem88;
        private MenuItem menuItem95;
        private MenuItem menuItem96;
        private MenuItem menuItem97;
        private MenuItem menuItem98;
        private MenuItem menuItem99;
        private MenuItem menuItem100;
        private MenuItem menuItem102;
        private MenuItem menuItem104;
        private MenuItem menuItem103;
        private MenuItem menuItem105;
        private MenuItem menuItem106;
        private MenuItem menuItem107;
        private MenuItem menuItem110;
        private MenuItem menuItem108;
        private MenuItem menuItem109;
        private MenuItem menuItem111;
        private MenuItem menuItem112;
        private MenuItem menuItem113;
        private MenuItem menuItem114;
        private MenuItem menuItem115;
        private MenuItem menuItem116;
        private MenuItem menuItem118;
        private MenuItem menuItem119;
        private MenuItem menuItem120;
        private MenuItem menuItem101;
        private MenuItem menuItem117;
        private MenuItem menuItem121;
        private MenuItem menuItem122;
        private MenuItem menuItem123;
        private MenuItem menuItem124;
        private MenuItem menuItem125;
        private MenuItem menuItem126;
        private MenuItem menuItem127;
        private MenuItem menuItem128;
        private MenuItem menuItem129;
        private MenuItem menuItem130;
        private MenuItem menuItem131;
        private MenuItem menuItem132;
        private MenuItem menuItem133;
        private MenuItem menuItem134;
        private MenuItem menuItem135;
        private MenuItem menuItem136;
        private MenuItem menuItem137;
        private MenuItem menuItem138;
        private MenuItem menuItem7;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public MAIN_FORM()
        {
            //
            // Windows フォーム デザイナ サポートに必要です。
            //
            InitializeComponent();

            // コンストラクタ内の以下は各自で追加した処理
            file = new FILE();
            gcf = new GANTT_FORM();
            gcf.MdiParent = this;
        }

        #region Windows フォーム デザイナで生成されたコード 

        /// <summary>
        /// デザイナ サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディタで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mainMenu1 = new System.Windows.Forms.MainMenu(this.components);
            this.menuItem1 = new System.Windows.Forms.MenuItem();
            this.menuItem2 = new System.Windows.Forms.MenuItem();
            this.menuItem30 = new System.Windows.Forms.MenuItem();
            this.menuItem20 = new System.Windows.Forms.MenuItem();
            this.menuItem28 = new System.Windows.Forms.MenuItem();
            this.menuItem33 = new System.Windows.Forms.MenuItem();
            this.menuItem47 = new System.Windows.Forms.MenuItem();
            this.menuItem48 = new System.Windows.Forms.MenuItem();
            this.menuItem58 = new System.Windows.Forms.MenuItem();
            this.menuItem59 = new System.Windows.Forms.MenuItem();
            this.menuItem60 = new System.Windows.Forms.MenuItem();
            this.menuItem61 = new System.Windows.Forms.MenuItem();
            this.menuItem62 = new System.Windows.Forms.MenuItem();
            this.menuItem67 = new System.Windows.Forms.MenuItem();
            this.menuItem71 = new System.Windows.Forms.MenuItem();
            this.menuItem74 = new System.Windows.Forms.MenuItem();
            this.menuItem72 = new System.Windows.Forms.MenuItem();
            this.menuItem75 = new System.Windows.Forms.MenuItem();
            this.menuItem76 = new System.Windows.Forms.MenuItem();
            this.menuItem68 = new System.Windows.Forms.MenuItem();
            this.menuItem69 = new System.Windows.Forms.MenuItem();
            this.menuItem70 = new System.Windows.Forms.MenuItem();
            this.menuItem73 = new System.Windows.Forms.MenuItem();
            this.menuItem31 = new System.Windows.Forms.MenuItem();
            this.menuItem32 = new System.Windows.Forms.MenuItem();
            this.menuItem11 = new System.Windows.Forms.MenuItem();
            this.menuItem46 = new System.Windows.Forms.MenuItem();
            this.menuItem3 = new System.Windows.Forms.MenuItem();
            this.menuItem34 = new System.Windows.Forms.MenuItem();
            this.menuItem35 = new System.Windows.Forms.MenuItem();
            this.menuItem36 = new System.Windows.Forms.MenuItem();
            this.menuItem7 = new System.Windows.Forms.MenuItem();
            this.menuItem19 = new System.Windows.Forms.MenuItem();
            this.menuItem37 = new System.Windows.Forms.MenuItem();
            this.menuItem38 = new System.Windows.Forms.MenuItem();
            this.menuItem39 = new System.Windows.Forms.MenuItem();
            this.menuItem40 = new System.Windows.Forms.MenuItem();
            this.menuItem41 = new System.Windows.Forms.MenuItem();
            this.menuItem22 = new System.Windows.Forms.MenuItem();
            this.menuItem23 = new System.Windows.Forms.MenuItem();
            this.menuItem24 = new System.Windows.Forms.MenuItem();
            this.menuItem25 = new System.Windows.Forms.MenuItem();
            this.menuItem26 = new System.Windows.Forms.MenuItem();
            this.menuItem49 = new System.Windows.Forms.MenuItem();
            this.menuItem51 = new System.Windows.Forms.MenuItem();
            this.menuItem52 = new System.Windows.Forms.MenuItem();
            this.menuItem63 = new System.Windows.Forms.MenuItem();
            this.menuItem50 = new System.Windows.Forms.MenuItem();
            this.menuItem64 = new System.Windows.Forms.MenuItem();
            this.menuItem65 = new System.Windows.Forms.MenuItem();
            this.menuItem66 = new System.Windows.Forms.MenuItem();
            this.menuItem77 = new System.Windows.Forms.MenuItem();
            this.menuItem78 = new System.Windows.Forms.MenuItem();
            this.menuItem79 = new System.Windows.Forms.MenuItem();
            this.menuItem80 = new System.Windows.Forms.MenuItem();
            this.menuItem91 = new System.Windows.Forms.MenuItem();
            this.menuItem90 = new System.Windows.Forms.MenuItem();
            this.menuItem92 = new System.Windows.Forms.MenuItem();
            this.menuItem81 = new System.Windows.Forms.MenuItem();
            this.menuItem82 = new System.Windows.Forms.MenuItem();
            this.menuItem94 = new System.Windows.Forms.MenuItem();
            this.menuItem86 = new System.Windows.Forms.MenuItem();
            this.menuItem122 = new System.Windows.Forms.MenuItem();
            this.menuItem87 = new System.Windows.Forms.MenuItem();
            this.menuItem88 = new System.Windows.Forms.MenuItem();
            this.menuItem100 = new System.Windows.Forms.MenuItem();
            this.menuItem93 = new System.Windows.Forms.MenuItem();
            this.menuItem95 = new System.Windows.Forms.MenuItem();
            this.menuItem96 = new System.Windows.Forms.MenuItem();
            this.menuItem97 = new System.Windows.Forms.MenuItem();
            this.menuItem98 = new System.Windows.Forms.MenuItem();
            this.menuItem83 = new System.Windows.Forms.MenuItem();
            this.menuItem84 = new System.Windows.Forms.MenuItem();
            this.menuItem85 = new System.Windows.Forms.MenuItem();
            this.menuItem89 = new System.Windows.Forms.MenuItem();
            this.menuItem99 = new System.Windows.Forms.MenuItem();
            this.menuItem107 = new System.Windows.Forms.MenuItem();
            this.menuItem110 = new System.Windows.Forms.MenuItem();
            this.menuItem112 = new System.Windows.Forms.MenuItem();
            this.menuItem125 = new System.Windows.Forms.MenuItem();
            this.menuItem108 = new System.Windows.Forms.MenuItem();
            this.menuItem109 = new System.Windows.Forms.MenuItem();
            this.menuItem111 = new System.Windows.Forms.MenuItem();
            this.menuItem120 = new System.Windows.Forms.MenuItem();
            this.menuItem118 = new System.Windows.Forms.MenuItem();
            this.menuItem119 = new System.Windows.Forms.MenuItem();
            this.menuItem123 = new System.Windows.Forms.MenuItem();
            this.menuItem124 = new System.Windows.Forms.MenuItem();
            this.menuItem101 = new System.Windows.Forms.MenuItem();
            this.menuItem117 = new System.Windows.Forms.MenuItem();
            this.menuItem121 = new System.Windows.Forms.MenuItem();
            this.menuItem102 = new System.Windows.Forms.MenuItem();
            this.menuItem104 = new System.Windows.Forms.MenuItem();
            this.menuItem113 = new System.Windows.Forms.MenuItem();
            this.menuItem114 = new System.Windows.Forms.MenuItem();
            this.menuItem103 = new System.Windows.Forms.MenuItem();
            this.menuItem105 = new System.Windows.Forms.MenuItem();
            this.menuItem106 = new System.Windows.Forms.MenuItem();
            this.menuItem115 = new System.Windows.Forms.MenuItem();
            this.menuItem116 = new System.Windows.Forms.MenuItem();
            this.menuItem127 = new System.Windows.Forms.MenuItem();
            this.menuItem128 = new System.Windows.Forms.MenuItem();
            this.menuItem129 = new System.Windows.Forms.MenuItem();
            this.menuItem130 = new System.Windows.Forms.MenuItem();
            this.menuItem131 = new System.Windows.Forms.MenuItem();
            this.menuItem132 = new System.Windows.Forms.MenuItem();
            this.menuItem133 = new System.Windows.Forms.MenuItem();
            this.menuItem134 = new System.Windows.Forms.MenuItem();
            this.menuItem135 = new System.Windows.Forms.MenuItem();
            this.menuItem136 = new System.Windows.Forms.MenuItem();
            this.menuItem6 = new System.Windows.Forms.MenuItem();
            this.menuItem44 = new System.Windows.Forms.MenuItem();
            this.menuItem53 = new System.Windows.Forms.MenuItem();
            this.menuItem54 = new System.Windows.Forms.MenuItem();
            this.menuItem55 = new System.Windows.Forms.MenuItem();
            this.menuItem56 = new System.Windows.Forms.MenuItem();
            this.menuItem57 = new System.Windows.Forms.MenuItem();
            this.menuItem126 = new System.Windows.Forms.MenuItem();
            this.menuItem45 = new System.Windows.Forms.MenuItem();
            this.menuItem14 = new System.Windows.Forms.MenuItem();
            this.menuItem15 = new System.Windows.Forms.MenuItem();
            this.menuItem16 = new System.Windows.Forms.MenuItem();
            this.menuItem8 = new System.Windows.Forms.MenuItem();
            this.menuItem9 = new System.Windows.Forms.MenuItem();
            this.menuItem17 = new System.Windows.Forms.MenuItem();
            this.menuItem18 = new System.Windows.Forms.MenuItem();
            this.menuItem10 = new System.Windows.Forms.MenuItem();
            this.menuItem4 = new System.Windows.Forms.MenuItem();
            this.menuItem13 = new System.Windows.Forms.MenuItem();
            this.menuItem5 = new System.Windows.Forms.MenuItem();
            this.menuItem12 = new System.Windows.Forms.MenuItem();
            this.menuItem42 = new System.Windows.Forms.MenuItem();
            this.menuItem21 = new System.Windows.Forms.MenuItem();
            this.menuItem29 = new System.Windows.Forms.MenuItem();
            this.menuItem43 = new System.Windows.Forms.MenuItem();
            this.menuItem27 = new System.Windows.Forms.MenuItem();
            this.cppProcess = new System.Diagnostics.Process();
            this.menuItem137 = new System.Windows.Forms.MenuItem();
            this.menuItem138 = new System.Windows.Forms.MenuItem();
            this.SuspendLayout();
            // 
            // mainMenu1
            // 
            this.mainMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem1,
            this.menuItem6,
            this.menuItem14,
            this.menuItem17,
            this.menuItem10,
            this.menuItem5,
            this.menuItem27});
            // 
            // menuItem1
            // 
            this.menuItem1.Index = 0;
            this.menuItem1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem2,
            this.menuItem3,
            this.menuItem19,
            this.menuItem26,
            this.menuItem77,
            this.menuItem127});
            this.menuItem1.Text = "シミュレーション(&F)";
            // 
            // menuItem2
            // 
            this.menuItem2.Index = 0;
            this.menuItem2.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem30,
            this.menuItem20,
            this.menuItem31,
            this.menuItem32,
            this.menuItem11,
            this.menuItem46});
            this.menuItem2.Text = "DISPシミュレーション(&F)";
            // 
            // menuItem30
            // 
            this.menuItem30.Index = 0;
            this.menuItem30.Text = "選択可能(&F)";
            this.menuItem30.Click += new System.EventHandler(this.menuItem30_Click);
            // 
            // menuItem20
            // 
            this.menuItem20.Index = 1;
            this.menuItem20.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem28,
            this.menuItem33,
            this.menuItem47,
            this.menuItem48,
            this.menuItem58,
            this.menuItem59,
            this.menuItem60,
            this.menuItem61,
            this.menuItem62,
            this.menuItem67,
            this.menuItem68});
            this.menuItem20.Text = "RollingScheduling(&R)";
            this.menuItem20.Click += new System.EventHandler(this.menuItem20_Click);
            // 
            // menuItem28
            // 
            this.menuItem28.Index = 0;
            this.menuItem28.Text = "選択可能";
            this.menuItem28.Click += new System.EventHandler(this.menuItem28_Click);
            // 
            // menuItem33
            // 
            this.menuItem33.Index = 1;
            this.menuItem33.Text = "GA単独";
            this.menuItem33.Click += new System.EventHandler(this.menuItem33_Click);
            // 
            // menuItem47
            // 
            this.menuItem47.Index = 2;
            this.menuItem47.Text = "GA+DISP_GI LP法のγは選択可能";
            this.menuItem47.Click += new System.EventHandler(this.menuItem47_Click);
            // 
            // menuItem48
            // 
            this.menuItem48.Index = 3;
            this.menuItem48.Text = "GA+preATC LP法のγは選択可能";
            this.menuItem48.Click += new System.EventHandler(this.menuItem48_Click);
            // 
            // menuItem58
            // 
            this.menuItem58.Index = 4;
            this.menuItem58.Text = "SBHATC";
            this.menuItem58.Click += new System.EventHandler(this.menuItem58_Click);
            // 
            // menuItem59
            // 
            this.menuItem59.Index = 5;
            this.menuItem59.Text = "SBHpreATC";
            this.menuItem59.Click += new System.EventHandler(this.menuItem59_Click);
            // 
            // menuItem60
            // 
            this.menuItem60.Index = 6;
            this.menuItem60.Text = "SBHATCパラメータ自動";
            this.menuItem60.Click += new System.EventHandler(this.menuItem60_Click);
            // 
            // menuItem61
            // 
            this.menuItem61.Index = 7;
            this.menuItem61.Text = "SBHpreATCパラメータ自動";
            this.menuItem61.Click += new System.EventHandler(this.menuItem61_Click);
            // 
            // menuItem62
            // 
            this.menuItem62.Index = 8;
            this.menuItem62.Text = "GA+preATCパラメータ自動";
            this.menuItem62.Click += new System.EventHandler(this.menuItem62_Click);
            // 
            // menuItem67
            // 
            this.menuItem67.Index = 9;
            this.menuItem67.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem71,
            this.menuItem72});
            this.menuItem67.Text = "評価をNNで決定(学習から適用まで)";
            // 
            // menuItem71
            // 
            this.menuItem71.Index = 0;
            this.menuItem71.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem74});
            this.menuItem71.Text = "初期重み固定";
            this.menuItem71.Click += new System.EventHandler(this.menuItem71_Click);
            // 
            // menuItem74
            // 
            this.menuItem74.Index = 0;
            this.menuItem74.Text = "入力情報分割無し";
            this.menuItem74.Click += new System.EventHandler(this.menuItem74_Click);
            // 
            // menuItem72
            // 
            this.menuItem72.Index = 1;
            this.menuItem72.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem75,
            this.menuItem76});
            this.menuItem72.Text = "初期重みランダム";
            this.menuItem72.Click += new System.EventHandler(this.menuItem72_Click);
            // 
            // menuItem75
            // 
            this.menuItem75.Index = 0;
            this.menuItem75.Text = "入力情報分割";
            this.menuItem75.Click += new System.EventHandler(this.menuItem75_Click);
            // 
            // menuItem76
            // 
            this.menuItem76.Index = 1;
            this.menuItem76.Text = "入力情報分割無し";
            this.menuItem76.Click += new System.EventHandler(this.menuItem76_Click);
            // 
            // menuItem68
            // 
            this.menuItem68.Index = 10;
            this.menuItem68.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem69,
            this.menuItem70,
            this.menuItem73});
            this.menuItem68.Text = "評価をNNで決定(重みを読み込んで解く)";
            // 
            // menuItem69
            // 
            this.menuItem69.Index = 0;
            this.menuItem69.Text = "入力情報分割";
            this.menuItem69.Click += new System.EventHandler(this.menuItem69_Click);
            // 
            // menuItem70
            // 
            this.menuItem70.Index = 1;
            this.menuItem70.Text = "入力情報分割無し";
            this.menuItem70.Click += new System.EventHandler(this.menuItem70_Click);
            // 
            // menuItem73
            // 
            this.menuItem73.Index = 2;
            this.menuItem73.Text = "GA";
            this.menuItem73.Click += new System.EventHandler(this.menuItem73_Click);
            // 
            // menuItem31
            // 
            this.menuItem31.Index = 2;
            this.menuItem31.Text = "NN(&N)";
            this.menuItem31.Click += new System.EventHandler(this.menuItem31_Click);
            // 
            // menuItem32
            // 
            this.menuItem32.Index = 3;
            this.menuItem32.Text = "DISP_GI(&A)";
            this.menuItem32.Click += new System.EventHandler(this.menuItem32_Click);
            // 
            // menuItem11
            // 
            this.menuItem11.Index = 4;
            this.menuItem11.Text = "DISP_GI-ALLTRIAL";
            this.menuItem11.Click += new System.EventHandler(this.menuItem11_Click);
            // 
            // menuItem46
            // 
            this.menuItem46.Index = 5;
            this.menuItem46.Text = "preATC(&T)";
            this.menuItem46.Click += new System.EventHandler(this.menuItem46_Click);
            // 
            // menuItem3
            // 
            this.menuItem3.Index = 1;
            this.menuItem3.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem34,
            this.menuItem35,
            this.menuItem36,
            this.menuItem7});
            this.menuItem3.Text = "GAシミュレーション(&S)";
            // 
            // menuItem34
            // 
            this.menuItem34.Index = 0;
            this.menuItem34.Text = "選択可能(&S)";
            this.menuItem34.Click += new System.EventHandler(this.menuItem34_Click);
            // 
            // menuItem35
            // 
            this.menuItem35.Index = 1;
            this.menuItem35.Text = "単独";
            this.menuItem35.Click += new System.EventHandler(this.menuItem35_Click);
            // 
            // menuItem36
            // 
            this.menuItem36.Index = 2;
            this.menuItem36.Text = "NN";
            this.menuItem36.Click += new System.EventHandler(this.menuItem36_Click);
            // 
            // menuItem7
            // 
            this.menuItem7.Index = 3;
            this.menuItem7.Text = "preATC";
            this.menuItem7.Click += new System.EventHandler(this.menuItem7_Click);
            // 
            // menuItem19
            // 
            this.menuItem19.Index = 2;
            this.menuItem19.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem37,
            this.menuItem38,
            this.menuItem22});
            this.menuItem19.Text = "GA(Pareto)";
            // 
            // menuItem37
            // 
            this.menuItem37.Index = 0;
            this.menuItem37.Text = "選択可能";
            this.menuItem37.Click += new System.EventHandler(this.menuItem37_Click);
            // 
            // menuItem38
            // 
            this.menuItem38.Index = 1;
            this.menuItem38.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem39,
            this.menuItem40,
            this.menuItem41});
            this.menuItem38.Text = "単独";
            // 
            // menuItem39
            // 
            this.menuItem39.Index = 0;
            this.menuItem39.Text = "平均納期遅れ";
            this.menuItem39.Click += new System.EventHandler(this.menuItem39_Click);
            // 
            // menuItem40
            // 
            this.menuItem40.Index = 1;
            this.menuItem40.Text = "最大納期遅れ";
            this.menuItem40.Click += new System.EventHandler(this.menuItem40_Click);
            // 
            // menuItem41
            // 
            this.menuItem41.Index = 2;
            this.menuItem41.Text = "納期遅れ率";
            this.menuItem41.Click += new System.EventHandler(this.menuItem41_Click);
            // 
            // menuItem22
            // 
            this.menuItem22.Index = 2;
            this.menuItem22.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem23,
            this.menuItem24,
            this.menuItem25});
            this.menuItem22.Text = "NN";
            // 
            // menuItem23
            // 
            this.menuItem23.Index = 0;
            this.menuItem23.Text = "平均納期遅れ";
            this.menuItem23.Click += new System.EventHandler(this.menuItem23_Click);
            // 
            // menuItem24
            // 
            this.menuItem24.Index = 1;
            this.menuItem24.Text = "最大納期遅れ";
            this.menuItem24.Click += new System.EventHandler(this.menuItem24_Click);
            // 
            // menuItem25
            // 
            this.menuItem25.Index = 2;
            this.menuItem25.Text = "納期遅れ率";
            this.menuItem25.Click += new System.EventHandler(this.menuItem25_Click);
            // 
            // menuItem26
            // 
            this.menuItem26.Index = 3;
            this.menuItem26.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem49,
            this.menuItem50,
            this.menuItem64,
            this.menuItem65,
            this.menuItem66});
            this.menuItem26.Text = "SBH";
            // 
            // menuItem49
            // 
            this.menuItem49.Index = 0;
            this.menuItem49.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem51,
            this.menuItem52,
            this.menuItem63});
            this.menuItem49.Text = "単体";
            // 
            // menuItem51
            // 
            this.menuItem51.Index = 0;
            this.menuItem51.Text = "DISP_GI";
            this.menuItem51.Click += new System.EventHandler(this.menuItem51_Click);
            // 
            // menuItem52
            // 
            this.menuItem52.Index = 1;
            this.menuItem52.Text = "preATC";
            this.menuItem52.Click += new System.EventHandler(this.menuItem52_Click);
            // 
            // menuItem63
            // 
            this.menuItem63.Index = 2;
            this.menuItem63.Text = "NN";
            this.menuItem63.Click += new System.EventHandler(this.menuItem63_Click);
            // 
            // menuItem50
            // 
            this.menuItem50.Index = 1;
            this.menuItem50.Text = "GA";
            this.menuItem50.Click += new System.EventHandler(this.menuItem50_Click);
            // 
            // menuItem64
            // 
            this.menuItem64.Index = 2;
            this.menuItem64.Text = "自動学習";
            this.menuItem64.Click += new System.EventHandler(this.menuItem64_Click);
            // 
            // menuItem65
            // 
            this.menuItem65.Index = 3;
            this.menuItem65.Text = "SAによるNNの重み探索";
            this.menuItem65.Click += new System.EventHandler(this.menuItem65_Click);
            // 
            // menuItem66
            // 
            this.menuItem66.Index = 4;
            this.menuItem66.Text = "GAによるNNの重み探索";
            this.menuItem66.Click += new System.EventHandler(this.menuItem66_Click);
            // 
            // menuItem77
            // 
            this.menuItem77.Index = 4;
            this.menuItem77.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem78,
            this.menuItem79,
            this.menuItem80,
            this.menuItem91,
            this.menuItem81,
            this.menuItem120});
            this.menuItem77.Text = "ローリングスケジューリング";
            // 
            // menuItem78
            // 
            this.menuItem78.Index = 0;
            this.menuItem78.Text = "GA+preATC";
            this.menuItem78.Click += new System.EventHandler(this.menuItem78_Click);
            // 
            // menuItem79
            // 
            this.menuItem79.Index = 1;
            this.menuItem79.Text = "GA+DISP_GI";
            this.menuItem79.Click += new System.EventHandler(this.menuItem79_Click);
            // 
            // menuItem80
            // 
            this.menuItem80.Index = 2;
            this.menuItem80.Text = "preATC";
            this.menuItem80.Click += new System.EventHandler(this.menuItem80_Click);
            // 
            // menuItem91
            // 
            this.menuItem91.Index = 3;
            this.menuItem91.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem90,
            this.menuItem92});
            this.menuItem91.Text = "SBH";
            // 
            // menuItem90
            // 
            this.menuItem90.Index = 0;
            this.menuItem90.Text = "DISP_GI";
            this.menuItem90.Click += new System.EventHandler(this.menuItem90_Click);
            // 
            // menuItem92
            // 
            this.menuItem92.Index = 1;
            this.menuItem92.Text = "preATC";
            this.menuItem92.Click += new System.EventHandler(this.menuItem92_Click);
            // 
            // menuItem81
            // 
            this.menuItem81.Index = 4;
            this.menuItem81.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem82,
            this.menuItem83,
            this.menuItem107,
            this.menuItem108});
            this.menuItem81.Text = "評価関数NN";
            this.menuItem81.Click += new System.EventHandler(this.menuItem81_Click);
            // 
            // menuItem82
            // 
            this.menuItem82.Index = 0;
            this.menuItem82.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem94,
            this.menuItem93});
            this.menuItem82.Text = "学習";
            // 
            // menuItem94
            // 
            this.menuItem94.Index = 0;
            this.menuItem94.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem86,
            this.menuItem122,
            this.menuItem87,
            this.menuItem88,
            this.menuItem100});
            this.menuItem94.Text = "ランダム";
            // 
            // menuItem86
            // 
            this.menuItem86.Index = 0;
            this.menuItem86.Text = "preATC";
            this.menuItem86.Click += new System.EventHandler(this.menuItem86_Click_1);
            // 
            // menuItem122
            // 
            this.menuItem122.Index = 1;
            this.menuItem122.Text = "GI-RATC";
            this.menuItem122.Click += new System.EventHandler(this.menuItem122_Click);
            // 
            // menuItem87
            // 
            this.menuItem87.Index = 2;
            this.menuItem87.Text = "GA";
            this.menuItem87.Click += new System.EventHandler(this.menuItem87_Click_1);
            // 
            // menuItem88
            // 
            this.menuItem88.Index = 3;
            this.menuItem88.Text = "GA+DISP_GI";
            this.menuItem88.Click += new System.EventHandler(this.menuItem88_Click_1);
            // 
            // menuItem100
            // 
            this.menuItem100.Index = 4;
            this.menuItem100.Text = "GA+preATC";
            this.menuItem100.Click += new System.EventHandler(this.menuItem100_Click);
            // 
            // menuItem93
            // 
            this.menuItem93.Index = 1;
            this.menuItem93.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem95,
            this.menuItem96,
            this.menuItem97,
            this.menuItem98});
            this.menuItem93.Text = "初期重み引き継ぎ";
            // 
            // menuItem95
            // 
            this.menuItem95.Index = 0;
            this.menuItem95.Text = "preATC";
            this.menuItem95.Click += new System.EventHandler(this.menuItem95_Click);
            // 
            // menuItem96
            // 
            this.menuItem96.Index = 1;
            this.menuItem96.Text = "GA";
            this.menuItem96.Click += new System.EventHandler(this.menuItem96_Click);
            // 
            // menuItem97
            // 
            this.menuItem97.Index = 2;
            this.menuItem97.Text = "GA+DISP_GI";
            this.menuItem97.Click += new System.EventHandler(this.menuItem97_Click);
            // 
            // menuItem98
            // 
            this.menuItem98.Index = 3;
            this.menuItem98.Text = "GA+preATC";
            this.menuItem98.Click += new System.EventHandler(this.menuItem98_Click);
            // 
            // menuItem83
            // 
            this.menuItem83.Index = 1;
            this.menuItem83.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem84,
            this.menuItem85,
            this.menuItem89,
            this.menuItem99});
            this.menuItem83.Text = "解く";
            // 
            // menuItem84
            // 
            this.menuItem84.Index = 0;
            this.menuItem84.Text = "G-DISP_GI";
            this.menuItem84.Click += new System.EventHandler(this.menuItem84_Click);
            // 
            // menuItem85
            // 
            this.menuItem85.Index = 1;
            this.menuItem85.Text = "GA";
            this.menuItem85.Click += new System.EventHandler(this.menuItem85_Click);
            // 
            // menuItem89
            // 
            this.menuItem89.Index = 2;
            this.menuItem89.Text = "GA+DISP_GI";
            this.menuItem89.Click += new System.EventHandler(this.menuItem89_Click);
            // 
            // menuItem99
            // 
            this.menuItem99.Index = 3;
            this.menuItem99.Text = "GA+G-DISP_GI";
            this.menuItem99.Click += new System.EventHandler(this.menuItem99_Click);
            // 
            // menuItem107
            // 
            this.menuItem107.Index = 2;
            this.menuItem107.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem110});
            this.menuItem107.Text = "ΔTΔFを変えて学習";
            // 
            // menuItem110
            // 
            this.menuItem110.Index = 0;
            this.menuItem110.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem112,
            this.menuItem125});
            this.menuItem110.Text = "ランダム";
            // 
            // menuItem112
            // 
            this.menuItem112.Index = 0;
            this.menuItem112.Text = "GI-DISP_GI";
            this.menuItem112.Click += new System.EventHandler(this.menuItem112_Click);
            // 
            // menuItem125
            // 
            this.menuItem125.Index = 1;
            this.menuItem125.Text = "GI-RSPT";
            this.menuItem125.Click += new System.EventHandler(this.menuItem125_Click);
            // 
            // menuItem108
            // 
            this.menuItem108.Index = 3;
            this.menuItem108.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem109,
            this.menuItem111});
            this.menuItem108.Text = "ΔTΔFを変えて解く";
            // 
            // menuItem109
            // 
            this.menuItem109.Index = 0;
            this.menuItem109.Text = "G-DISP_GI";
            this.menuItem109.Click += new System.EventHandler(this.menuItem109_Click);
            // 
            // menuItem111
            // 
            this.menuItem111.Index = 1;
            this.menuItem111.Text = "GA+DISP_GI";
            this.menuItem111.Click += new System.EventHandler(this.menuItem111_Click);
            // 
            // menuItem120
            // 
            this.menuItem120.Index = 5;
            this.menuItem120.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem118,
            this.menuItem123,
            this.menuItem101,
            this.menuItem102,
            this.menuItem103});
            this.menuItem120.Text = "評価関数LC";
            // 
            // menuItem118
            // 
            this.menuItem118.Index = 0;
            this.menuItem118.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem119});
            this.menuItem118.Text = "ベイズ最適化";
            // 
            // menuItem119
            // 
            this.menuItem119.Index = 0;
            this.menuItem119.Text = "GI-RSPT";
            this.menuItem119.Click += new System.EventHandler(this.menuItem119_Click);
            // 
            // menuItem123
            // 
            this.menuItem123.Index = 1;
            this.menuItem123.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem124});
            this.menuItem123.Text = "ベイズ最適化(ΔT,ΔF変更）";
            // 
            // menuItem124
            // 
            this.menuItem124.Index = 0;
            this.menuItem124.Text = "GI+RSPT";
            this.menuItem124.Click += new System.EventHandler(this.menuItem124_Click);
            // 
            // menuItem101
            // 
            this.menuItem101.Index = 2;
            this.menuItem101.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem117,
            this.menuItem121});
            this.menuItem101.Text = "初期値で解く（BO）";
            // 
            // menuItem117
            // 
            this.menuItem117.Index = 0;
            this.menuItem117.Text = "GI-RSPT";
            this.menuItem117.Click += new System.EventHandler(this.menuItem117_Click);
            // 
            // menuItem121
            // 
            this.menuItem121.Index = 1;
            this.menuItem121.Text = "GA + RSPT";
            this.menuItem121.Click += new System.EventHandler(this.menuItem121_Click);
            // 
            // menuItem102
            // 
            this.menuItem102.Index = 3;
            this.menuItem102.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem104,
            this.menuItem113,
            this.menuItem114});
            this.menuItem102.Text = "グリッドサーチ";
            // 
            // menuItem104
            // 
            this.menuItem104.Index = 0;
            this.menuItem104.Text = "preATC";
            this.menuItem104.Click += new System.EventHandler(this.menuItem104_Click);
            // 
            // menuItem113
            // 
            this.menuItem113.Index = 1;
            this.menuItem113.Text = "GA+DISP_GI";
            this.menuItem113.Click += new System.EventHandler(this.menuItem113_Click);
            // 
            // menuItem114
            // 
            this.menuItem114.Index = 2;
            this.menuItem114.Text = "preRSPT";
            this.menuItem114.Click += new System.EventHandler(this.menuItem114_Click);
            // 
            // menuItem103
            // 
            this.menuItem103.Index = 4;
            this.menuItem103.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem105,
            this.menuItem106,
            this.menuItem115,
            this.menuItem116});
            this.menuItem103.Text = "初期値で解く (GS)";
            this.menuItem103.Click += new System.EventHandler(this.menuItem103_Click);
            // 
            // menuItem105
            // 
            this.menuItem105.Index = 0;
            this.menuItem105.Text = "preATC";
            this.menuItem105.Click += new System.EventHandler(this.menuItem105_Click);
            // 
            // menuItem106
            // 
            this.menuItem106.Index = 1;
            this.menuItem106.Text = "GA+DISP_GI";
            this.menuItem106.Click += new System.EventHandler(this.menuItem106_Click);
            // 
            // menuItem115
            // 
            this.menuItem115.Index = 2;
            this.menuItem115.Text = "preRSPT";
            this.menuItem115.Click += new System.EventHandler(this.menuItem115_Click);
            // 
            // menuItem116
            // 
            this.menuItem116.Index = 3;
            this.menuItem116.Text = "GA+RSPT";
            this.menuItem116.Click += new System.EventHandler(this.menuItem116_Click);
            // 
            // menuItem127
            // 
            this.menuItem127.Index = 5;
            this.menuItem127.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem128,
            this.menuItem131,
            this.menuItem133,
            this.menuItem134});
            this.menuItem127.Text = "残業時間考慮ローリング";
            this.menuItem127.Click += new System.EventHandler(this.menuItem127_Click);
            // 
            // menuItem128
            // 
            this.menuItem128.Index = 0;
            this.menuItem128.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem129,
            this.menuItem130});
            this.menuItem128.Text = "ディスパッチング";
            // 
            // menuItem129
            // 
            this.menuItem129.Index = 0;
            this.menuItem129.Text = "GI-RSPT";
            this.menuItem129.Click += new System.EventHandler(this.menuItem129_Click);
            // 
            // menuItem130
            // 
            this.menuItem130.Index = 1;
            this.menuItem130.Text = "GA+RSPT";
            this.menuItem130.Click += new System.EventHandler(this.menuItem130_Click);
            // 
            // menuItem131
            // 
            this.menuItem131.Index = 1;
            this.menuItem131.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem132});
            this.menuItem131.Text = "負荷計画";
            this.menuItem131.Click += new System.EventHandler(this.menuItem131_Click);
            // 
            // menuItem132
            // 
            this.menuItem132.Index = 0;
            this.menuItem132.Text = "NN残業決定";
            this.menuItem132.Click += new System.EventHandler(this.menuItem132_Click);
            // 
            // menuItem133
            // 
            this.menuItem133.Index = 2;
            this.menuItem133.Text = "残業時間固定";
            this.menuItem133.Click += new System.EventHandler(this.menuItem133_Click);
            // 
            // menuItem134
            // 
            this.menuItem134.Index = 3;
            this.menuItem134.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem136,
            this.menuItem137});
            this.menuItem134.Text = "評価関数変更";
            // 
            // menuItem135
            // 
            this.menuItem135.Index = 0;
            this.menuItem135.Text = "GA+RSPT";
            this.menuItem135.Click += new System.EventHandler(this.menuItem135_Click);
            // 
            // menuItem136
            // 
            this.menuItem136.Index = 0;
            this.menuItem136.Text = "NN(SA)";
            // 
            // menuItem6
            // 
            this.menuItem6.Index = 1;
            this.menuItem6.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem44,
            this.menuItem45});
            this.menuItem6.Text = "部品データ作成(&C)";
            // 
            // menuItem44
            // 
            this.menuItem44.Index = 0;
            this.menuItem44.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem53,
            this.menuItem54,
            this.menuItem55,
            this.menuItem126});
            this.menuItem44.Text = "工程納期逆算決定法";
            this.menuItem44.Click += new System.EventHandler(this.menuItem44_Click);
            // 
            // menuItem53
            // 
            this.menuItem53.Index = 0;
            this.menuItem53.Text = "同ジョブが同機械を通る";
            this.menuItem53.Click += new System.EventHandler(this.menuItem53_Click);
            // 
            // menuItem54
            // 
            this.menuItem54.Index = 1;
            this.menuItem54.Text = "同ジョブが同機械を通らない";
            this.menuItem54.Click += new System.EventHandler(this.menuItem54_Click);
            // 
            // menuItem55
            // 
            this.menuItem55.Index = 2;
            this.menuItem55.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem56,
            this.menuItem57});
            this.menuItem55.Text = "ボトルネック機械を生成";
            // 
            // menuItem56
            // 
            this.menuItem56.Index = 0;
            this.menuItem56.Text = "4機械生成";
            this.menuItem56.Click += new System.EventHandler(this.menuItem56_Click);
            // 
            // menuItem57
            // 
            this.menuItem57.Index = 1;
            this.menuItem57.Text = "2機械ごとに変化";
            this.menuItem57.Click += new System.EventHandler(this.menuItem57_Click);
            // 
            // menuItem126
            // 
            this.menuItem126.Index = 3;
            this.menuItem126.Text = "閉業時間考慮";
            this.menuItem126.Click += new System.EventHandler(this.menuItem126_Click);
            // 
            // menuItem45
            // 
            this.menuItem45.Index = 1;
            this.menuItem45.Text = "工程納期比例分配決定法";
            this.menuItem45.Click += new System.EventHandler(this.menuItem45_Click);
            // 
            // menuItem14
            // 
            this.menuItem14.Index = 2;
            this.menuItem14.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem15,
            this.menuItem16,
            this.menuItem8,
            this.menuItem9});
            this.menuItem14.Text = "NN(学習)";
            // 
            // menuItem15
            // 
            this.menuItem15.Index = 0;
            this.menuItem15.Text = "勾配降下法";
            this.menuItem15.Click += new System.EventHandler(this.menuItem15_Click);
            // 
            // menuItem16
            // 
            this.menuItem16.Index = 1;
            this.menuItem16.Text = "教師データの統合";
            this.menuItem16.Click += new System.EventHandler(this.menuItem16_Click);
            // 
            // menuItem8
            // 
            this.menuItem8.Index = 2;
            this.menuItem8.Text = "誤差逆伝播法による機械学習";
            this.menuItem8.Click += new System.EventHandler(this.menuItem8_Click);
            // 
            // menuItem9
            // 
            this.menuItem9.Index = 3;
            this.menuItem9.Text = "ライブラリによる機械学習";
            this.menuItem9.Click += new System.EventHandler(this.menuItem9_Click);
            // 
            // menuItem17
            // 
            this.menuItem17.Index = 3;
            this.menuItem17.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem18});
            this.menuItem17.Text = "整数計画ソルバー";
            // 
            // menuItem18
            // 
            this.menuItem18.Index = 0;
            this.menuItem18.Text = "ソルバー";
            this.menuItem18.Click += new System.EventHandler(this.menuItem18_Click);
            // 
            // menuItem10
            // 
            this.menuItem10.Index = 4;
            this.menuItem10.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem4,
            this.menuItem13});
            this.menuItem10.Text = "NN補足機能";
            // 
            // menuItem4
            // 
            this.menuItem4.Index = 0;
            this.menuItem4.Text = "NN教師データファイル番号通し";
            this.menuItem4.Click += new System.EventHandler(this.menuItem4_Click);
            // 
            // menuItem13
            // 
            this.menuItem13.Index = 1;
            this.menuItem13.Text = "NN教師データ固定入力情報追加";
            this.menuItem13.Click += new System.EventHandler(this.menuItem13_Click);
            // 
            // menuItem5
            // 
            this.menuItem5.Index = 5;
            this.menuItem5.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem12,
            this.menuItem42,
            this.menuItem21,
            this.menuItem29,
            this.menuItem43});
            this.menuItem5.Text = "自動で繰返し";
            // 
            // menuItem12
            // 
            this.menuItem12.Index = 0;
            this.menuItem12.Text = "UpdateMax回の繰返し（simulation-60%）";
            this.menuItem12.Click += new System.EventHandler(this.menuItem12_Click);
            // 
            // menuItem42
            // 
            this.menuItem42.Index = 1;
            this.menuItem42.Text = "UpdateMax回の繰り返し(simulation-80%）";
            this.menuItem42.Click += new System.EventHandler(this.menuItem42_Click);
            // 
            // menuItem21
            // 
            this.menuItem21.Index = 2;
            this.menuItem21.Text = "UpdateMax回の繰返し（パレート解）";
            this.menuItem21.Click += new System.EventHandler(this.menuItem21_Click);
            // 
            // menuItem29
            // 
            this.menuItem29.Index = 3;
            this.menuItem29.Text = "UpdateMax回の繰り返し（bug）";
            this.menuItem29.Click += new System.EventHandler(this.menuItem29_Click);
            // 
            // menuItem43
            // 
            this.menuItem43.Index = 4;
            this.menuItem43.Text = "UpdateMax回の繰り返し（simulation）";
            this.menuItem43.Click += new System.EventHandler(this.menuItem43_Click);
            // 
            // menuItem27
            // 
            this.menuItem27.Index = 6;
            this.menuItem27.Text = "プログラムコピー用";
            this.menuItem27.Click += new System.EventHandler(this.menuItem27_Click);
            // 
            // cppProcess
            // 
            this.cppProcess.StartInfo.Domain = "";
            this.cppProcess.StartInfo.LoadUserProfile = false;
            this.cppProcess.StartInfo.Password = null;
            this.cppProcess.StartInfo.StandardErrorEncoding = null;
            this.cppProcess.StartInfo.StandardOutputEncoding = null;
            this.cppProcess.StartInfo.UserName = "";
            this.cppProcess.SynchronizingObject = this;
            // 
            // menuItem137
            // 
            this.menuItem137.Index = 1;
            this.menuItem137.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem135,
            this.menuItem138});
            this.menuItem137.Text = "LC(ベイズ最適化)";
            this.menuItem137.Click += new System.EventHandler(this.menuItem137_Click);
            // 
            // menuItem138
            // 
            this.menuItem138.Index = 1;
            this.menuItem138.Text = "GI-RSPT";
            this.menuItem138.Click += new System.EventHandler(this.menuItem138_Click);
            // 
            // MAIN_FORM
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 12);
            this.ClientSize = new System.Drawing.Size(904, 348);
            this.IsMdiContainer = true;
            this.Menu = this.mainMenu1;
            this.Name = "MAIN_FORM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FMS";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);

        }

        #endregion


        /// <summary>
        /// DISP-選択可能
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem30_Click(object sender, EventArgs e)
        {
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// DISP-ローリングスケジューリング-選択可能
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem28_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }


        /// <summary>
        /// DISP-ローリングスケジューリング-GA単独
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem33_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.GA;
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// DISP-ローリングスケジューリング-GA+DISP_GI
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem47_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.OFF;
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            LP_GANMA_FORM lgf = new LP_GANMA_FORM();
            lgf.ShowDialog();
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// DISP-ローリングスケジューリング-GA+preATC
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem48_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            BASE_ROLLING.GI_MODE = BASE.ON;
            LP_GANMA_FORM lgf = new LP_GANMA_FORM();
            lgf.ShowDialog();
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// DISP-NN
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem31_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.NN;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// DISP-DISP_GI
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem32_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.DISP_GI;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// DISP-DISP_GI-AllTrial
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem11_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.DISP_GI;
            BASE_DISP_GI.ATC_ALL_TRIAL_MODE = BASE.ON;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// DISP-preATC
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem46_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.DISP_GI;
            BASE_DISP_GI.GI_MODE = BASE.ON;
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.ATC;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// GA-選択可能
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem34_Click(object sender, EventArgs e)
        {
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// GA-単独
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem35_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.GA;
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// GA-NN
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem36_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.NN;
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// GA-preATC
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem7_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.DISP_GI;
            BASE_DISP_GI.GI_MODE = BASE.ON;
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// GA(Pareto)-選択可能
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem37_Click(object sender, EventArgs e)
        {
            UTIL.Confirm("パレート解の最終的な個体の選び方は入力しましたか？\n" +
            "他で必要なことはありません．");
            SCHEDULING_GA.RANKING_SORT_MODE = BASE.NSGA2_SORT;
            BASE.SCHEDULING_ESTIMATION = BASE.PARETO_SOLUTION;
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// GA(Pareto)-平均納期遅れ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem39_Click(object sender, EventArgs e)
        {
            SCHEDULING_GA.RANKING_SORT_MODE = BASE.NSGA2_SORT;
            BASE.SCHEDULING_ESTIMATION = BASE.PARETO_SOLUTION;
            BASE.PARETO_AVE_TARDINESS = BASE.ON;
            BASE.SELECT_RULE = BASE.GA;
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// GA(Pareto)-最大納期遅れ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem40_Click(object sender, EventArgs e)
        {
            SCHEDULING_GA.RANKING_SORT_MODE = BASE.NSGA2_SORT;
            BASE.SCHEDULING_ESTIMATION = BASE.PARETO_SOLUTION;
            BASE.PARETO_MAX_TARDINESS = BASE.ON;
            BASE.SELECT_RULE = BASE.GA;
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// GA(Pareto)-納期遅れ率
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem41_Click(object sender, EventArgs e)
        {
            SCHEDULING_GA.RANKING_SORT_MODE = BASE.NSGA2_SORT;
            BASE.SCHEDULING_ESTIMATION = BASE.PARETO_SOLUTION;
            BASE.PARETO_TARDY_JOBNUM = BASE.ON;
            BASE.SELECT_RULE = BASE.GA;
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// GA(Pareto)-平均納期遅れ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem23_Click(object sender, EventArgs e)
        {
            SCHEDULING_GA.RANKING_SORT_MODE = BASE.NSGA2_SORT;
            BASE.SCHEDULING_ESTIMATION = BASE.PARETO_SOLUTION;
            BASE.PARETO_AVE_TARDINESS = BASE.ON;
            BASE.SELECT_RULE = BASE.NN;
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// GA(Pareto)-最大納期遅れ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem24_Click(object sender, EventArgs e)
        {
            SCHEDULING_GA.RANKING_SORT_MODE = BASE.NSGA2_SORT;
            BASE.SCHEDULING_ESTIMATION = BASE.PARETO_SOLUTION;
            BASE.PARETO_MAX_TARDINESS = BASE.ON;
            BASE.SELECT_RULE = BASE.NN;
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// GA(Pareto)-納期遅れ率
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem25_Click(object sender, EventArgs e)
        {
            SCHEDULING_GA.RANKING_SORT_MODE = BASE.NSGA2_SORT;
            BASE.SCHEDULING_ESTIMATION = BASE.PARETO_SOLUTION;
            BASE.PARETO_TARDY_JOBNUM = BASE.ON;
            BASE.SELECT_RULE = BASE.NN;
            gcf.SetCurMode(GANTT_BASE.GA_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// partsfile作成（工程納期逆算法）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem44_Click(object sender, EventArgs e)
        {
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
            PARTS parts = new PARTS();
            parts.PROCESS_DUE_DATE_MODE = PARTS.BACK_CALCULATION;
            parts.CreateParts();
        }

        /// <summary>
        /// partsfile作成（工程納期比例分配決定法）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem45_Click(object sender, EventArgs e)
        {
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
            PARTS parts = new PARTS();
            parts.PROCESS_DUE_DATE_MODE = PARTS.PROPORTIONAL_DISTRIBUTION;
            parts.CreateParts();
        }

        /// <summary>
        /// NN-勾配降下法
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem15_Click(object sender, EventArgs e)
        {
            BASE_NN.NNT_METHOD = BASE_NN.NNT_LEARN;
            gcf.SetCurMode(GANTT_BASE.NNT_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// NN-教師データ統合
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem16_Click(object sender, EventArgs e)
        {
            BASE_NN.NNT_METHOD = BASE_NN.NNT_INTEGRATE;
            gcf.SetCurMode(GANTT_BASE.NNT_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// 誤差逆伝播法による機械学習
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem8_Click(object sender, EventArgs e)
        {
            gcf.SetCurMode(GANTT_BASE.MACHINE_LEARNING_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// ライブラリによる機械学習
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem9_Click(object sender, EventArgs e)
        {
            GANTT_FORM gcf = new GANTT_FORM();
            gcf.SetCurMode(GANTT_BASE.LIBRARY_MACHINE_LEARNING_MODE);
            gcf.Show();
            gcf.Start();
        }

        /// <summary>
        /// ソルバーファイル作成
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem18_Click(object sender, EventArgs e)
        {
            INTEGER_PROGRAMMING integer_programming = new INTEGER_PROGRAMMING();
            integer_programming.make_lp_file();
        }

        /// <summary>
        /// TeaFile番号を通し番号にする
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem4_Click(object sender, EventArgs e)
        {
            nf = new NN_FUNC(gcf);
            nf.StartSerialTea();
        }

        /// <summary>
        /// NNの入力情報追加
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem13_Click(object sender, EventArgs e)
        {
            nf = new NN_FUNC(gcf);
            nf.AddInputInfo();
        }

        /// <summary>
        /// 繰返しを自動化（本番pareto用）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem21_Click(object sender, EventArgs e)
        {
            BASE.SCHEDULING_ESTIMATION = BASE.PARETO_SOLUTION;
            SCHEDULING_GA.RANKING_SORT_MODE = BASE.NSGA2_SORT;

            nf = new NN_FUNC(gcf);
            nf.AutoNNStart();
        }

        /// <summary>
        /// 繰返しを自動化（bug確認用）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem29_Click(object sender, EventArgs e)
        {
            BASE_NN.BATCH = 10;
            BASE_NN.EPOCH = 10;
            BASE_NN.BP_TRIAL = 3;
            BASE_NNFUNC.UPDATE_MAX = 4;
            BASE_NNFUNC.POPULATION_MAX[0] = 10;
            BASE_NNFUNC.POPULATION_MAX[1] = 10;
            BASE_NNFUNC.GENERATION_MAX[0] = 10;
            BASE_NNFUNC.GENERATION_MAX[1] = 10;
            SCHEDULING_GA.POPULATION = 10;
            SCHEDULING_GA.GENERATION_MAX = 10;
            FileSystem.DeleteDirectory(file.FOLDANAME_PROBLEM, DeleteDirectoryOption.DeleteAllContents);
            FileSystem.CopyDirectory(file.FOLDANAME_SAVEPROBLEM_BUG, file.FOLDANAME_PROBLEM, true);

            nf = new NN_FUNC(gcf);
            nf.AutoNNStart();
        }

        /// <summary>
        /// 繰返しを自動化（本番simulation60%用）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem12_Click(object sender, EventArgs e)
        {
            BASE_NN.BATCH = 1000;
            BASE_NN.EPOCH = 100;
            BASE_NN.BP_TRIAL = 5;
            BASE_NNFUNC.UPDATE_MAX = 7;
            BASE_NNFUNC.POPULATION_MAX[0] = 300;
            BASE_NNFUNC.POPULATION_MAX[1] = 100;
            BASE_NNFUNC.GENERATION_MAX[0] = 300;
            BASE_NNFUNC.GENERATION_MAX[1] = 100;
            SCHEDULING_GA.POPULATION = 300;
            SCHEDULING_GA.POPULATION = 300;
            FileSystem.DeleteDirectory(file.FOLDANAME_PROBLEM, DeleteDirectoryOption.DeleteAllContents);
            FileSystem.CopyDirectory(file.FOLDANAME_SAVEPROBLEM_SIMULATION, file.FOLDANAME_PROBLEM, true);

            nf = new NN_FUNC(gcf);
            nf.AutoNNStart();
        }

        /// <summary>
        /// 繰返しを自動化（本番simulation80%用）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem42_Click(object sender, EventArgs e)
        {
            BASE_NN.BATCH = 1000;
            BASE_NN.EPOCH = 100;
            BASE_NN.BP_TRIAL = 5;
            BASE_NNFUNC.UPDATE_MAX = 7;
            BASE_NNFUNC.POPULATION_MAX[0] = 300;
            BASE_NNFUNC.POPULATION_MAX[1] = 100;
            BASE_NNFUNC.GENERATION_MAX[0] = 300;
            BASE_NNFUNC.GENERATION_MAX[1] = 100;
            BASE_NNFUNC.JOB_MAX[0] = 150;
            SCHEDULING_GA.POPULATION = 300;
            SCHEDULING_GA.POPULATION = 300;
            FileSystem.DeleteDirectory(file.FOLDANAME_PROBLEM, DeleteDirectoryOption.DeleteAllContents);
            FileSystem.CopyDirectory(file.FOLDANAME_SAVEPROBLEM_SIMULATION, file.FOLDANAME_PROBLEM, true);

            nf = new NN_FUNC(gcf);
            nf.AutoNNStart();
        }

        /// <summary>
        /// 繰返しを自動化simulation（自分でカスタマイズ可能）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem43_Click(object sender, EventArgs e)
        {
            nf = new NN_FUNC(gcf);
            nf.AutoNNStart();
        }

        /// <summary>
        /// プログラムコピー用
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem27_Click(object sender, EventArgs e)
        {
            gcf = new GANTT_FORM();
            gcf.ReductionProgram();
            UTIL.Notice("完了しました");
        }

        

        private void menuItem56_Click(object sender, EventArgs e)
        {
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
            PARTS parts = new PARTS();
            parts.GeneratePartsMode = PARTS.BottleNeckMachine;
            parts.PROCESS_DUE_DATE_MODE = PARTS.BACK_CALCULATION;
            parts.CreateParts();
        }

        private void menuItem57_Click(object sender, EventArgs e)
        {
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
            PARTS parts = new PARTS();
            parts.GeneratePartsMode = PARTS.BottleNeckMachine1;
            parts.PROCESS_DUE_DATE_MODE = PARTS.BACK_CALCULATION;
            parts.CreateParts();
        }

        private void menuItem53_Click(object sender, EventArgs e)
        {
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
            PARTS parts = new PARTS();
            parts.GeneratePartsMode = PARTS.PassSameMachine;
            parts.PROCESS_DUE_DATE_MODE = PARTS.BACK_CALCULATION;
            parts.CreateParts();
        }

        private void menuItem54_Click(object sender, EventArgs e)
        {
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
            PARTS parts = new PARTS();
            parts.GeneratePartsMode = PARTS.NotPassSameMachine;
            parts.PROCESS_DUE_DATE_MODE = PARTS.BACK_CALCULATION;
            parts.CreateParts();
        }

        private void menuItem51_Click(object sender, EventArgs e)
        {
            GANTT_FORM gcf = new GANTT_FORM();
            gcf.SetCurMode(GANTT_BASE.SBH_MODE);
            BASE.SELECT_RULE = 0;
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            gcf.MdiParent = this;
            gcf.Show();
            gcf.Start();
        }
        private void menuItem52_Click(object sender, EventArgs e)
        {
            BASE_DISP_GI.GI_MODE = BASE.ON;
            GANTT_FORM gcf = new GANTT_FORM();
            gcf.SetCurMode(GANTT_BASE.SBH_MODE);
            BASE.SELECT_RULE = 0;
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            gcf.MdiParent = this;
            gcf.Show();
            gcf.Start();
        }

        private void menuItem58_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.SBH;
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem59_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.GI_MODE = BASE.ON;
            BASE_ROLLING.SELECT_RULE = BASE.SBH;
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem60_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.SBH;
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            rf = new ROLLING_FUNC(gcf);
            rf.StartAutoParameter();
        }

        private void menuItem62_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            if (BASE_ROLLING.LP_GAMMA == 1.0)
            {
                LP_GANMA_FORM lgf = new LP_GANMA_FORM();
                lgf.ShowDialog();
            }
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            rf = new ROLLING_FUNC(gcf);
            rf.StartAutoParameter();
        }

        private void menuItem61_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.GI_MODE = BASE.ON;
            BASE_ROLLING.SELECT_RULE = BASE.SBH;
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            rf = new ROLLING_FUNC(gcf);
            rf.StartAutoParameter();
        }

        private void menuItem63_Click(object sender, EventArgs e)
        {
            GANTT_FORM gcf = new GANTT_FORM();
            gcf.SetCurMode(GANTT_BASE.SBH_MODE);
            BASE.SELECT_RULE = 0;
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            gcf.MdiParent = this;
            gcf.Show();
            gcf.Start();
        }

        private void menuItem64_Click(object sender, EventArgs e)
        {
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            BASE_SBH.NN_SBH_MODE = BASE.ON;
            BASE_SBH.LEARNING_MODE = BASE.ON;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem65_Click(object sender, EventArgs e)
        {
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            BASE_SBH.NN_SBH_MODE = BASE.ON;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem66_Click(object sender, EventArgs e)
        {
            BASE_NN.NNT_METHOD = BASE_NN.NNT_GA;
            NOMAL_GA.POPULATION = 100;
            NOMAL_GA.GENERATION = 200;
            BASE_SBH.NN_SBH_MODE = BASE.ON;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem69_Click(object sender, EventArgs e)
        {
            BASE_NN.DIVISION_MODE = true;
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            BASE.NN_ESTIMATION_MODE = true;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem70_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            BASE.NN_ESTIMATION_MODE = true;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem74_Click(object sender, EventArgs e)
        {
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem75_Click(object sender, EventArgs e)
        {
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.DIVISION_MODE = true;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem76_Click(object sender, EventArgs e)
        {
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem71_Click(object sender, EventArgs e)
        {
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.FIXED;
        }

        private void menuItem72_Click(object sender, EventArgs e)
        {
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
        }

        private void menuItem73_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            BASE_ROLLING.SELECT_RULE = BASE.GA;
            BASE.NN_ESTIMATION_MODE = true;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem84_Click(object sender, EventArgs e)
        {
            BASE.NN_ESTIMATION_MODE = true;
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            BASE.NN_ESTIMATION_MODE = true;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem85_Click(object sender, EventArgs e)
        {
            BASE.NN_ESTIMATION_MODE = true;
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            BASE_ROLLING.SELECT_RULE = BASE.GA;
            BASE.NN_ESTIMATION_MODE = true;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem89_Click(object sender, EventArgs e)
        {
            BASE.NN_ESTIMATION_MODE = true;
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem20_Click(object sender, EventArgs e)
        {
          
        }

        private void menuItem78_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem79_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.OFF;
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem80_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem86_Click_1(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;

            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem87_Click_1(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.GA;
            //GAの条件
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem88_Click_1(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            //GAの条件
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem95_Click(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.FIXED;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem96_Click(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.FIXED;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.GA;
            //GAの条件
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem97_Click(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.FIXED;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            //GAの条件
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem98_Click(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.FIXED;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem90_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.SBH;
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem92_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.GI_MODE = BASE.ON;
            BASE_ROLLING.SELECT_RULE = BASE.SBH;
            NOMAL_GA.POPULATION = 1;
            NOMAL_GA.GENERATION = 1;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem99_Click(object sender, EventArgs e)
        {
            BASE.NN_ESTIMATION_MODE = true;
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();

        }

        private void menuItem100_Click(object sender, EventArgs e)
        {
            // NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem50_Click(object sender, EventArgs e)
        {
            GANTT_FORM gcf = new GANTT_FORM();
            gcf.SetCurMode(GANTT_BASE.SBH_MODE);
            BASE.SELECT_RULE = 0;
            gcf.MdiParent = this;
            gcf.Show();
            gcf.Start();
        }

        private void menuItem101_Click(object sender, EventArgs e)
        {

        }

        private void menuItem81_Click(object sender, EventArgs e)
        {

        }

        private void menuItem104_Click(object sender, EventArgs e)
        {
            //GS評価関数モード
            BASE.LC_ESTIMATION_MODE = true;

            //GSの条件
            BASE_LC.LC_SERCHMODE = true;
            BASE_LC.LC_GA_MODE = false;
            
            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.ATC;

            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            gcf.SetCurMode(GANTT_BASE.GS_MODE);
            gcf.Start();
        }

        private void menuItem105_Click(object sender, EventArgs e)
        {
            //GS評価関数モード
            BASE.LC_ESTIMATION_MODE = true;

            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.ATC;

            //GS条件
            BASE_LC.LC_SERCHMODE = false;
            BASE_LC.LC_GA_MODE = false;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            gcf.SetCurMode(GANTT_BASE.GS_MODE);
            gcf.Start();

        }

        private void menuItem106_Click(object sender, EventArgs e)
        {
            //GS評価関数モード
            BASE.LC_ESTIMATION_MODE = true;
            BASE_LC.LC_SERCHMODE = false;
            BASE_LC.LC_GA_MODE = true;

            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.ATC;

            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.OFF;
            //GAの条件
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            gcf.SetCurMode(GANTT_BASE.GS_MODE);
            gcf.Start();
        }

        private void menuItem112_Click(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.ATC;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            //ΔTΔFを変更する
            BASE_NN.DELTA_CHANGEMODE = true;
            ns.AutoNN();
        }

        private void menuItem109_Click(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            //ΔTΔFを変更する
            BASE_NN.DELTA_CHANGEMODE = true;
            //SAでサーチするかどうか
            BASE_NN.SA_serchmode = false;
            ns.AutoNN();
        }

        private void menuItem111_Click(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.OFF;
            //GAの条件
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            //ΔTΔFを変更する
            BASE_NN.DELTA_CHANGEMODE = true;
            //SAでサーチするかどうか
            BASE_NN.SA_serchmode = false;
            ns.AutoNN();
        }

        private void menuItem113_Click(object sender, EventArgs e)
        {
            //GS評価関数モード
            BASE.LC_ESTIMATION_MODE = true;

            //GS条件
            BASE_LC.LC_SERCHMODE = true;
            BASE_LC.LC_GA_MODE = true;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.OFF;
            //GAの条件
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            gcf.SetCurMode(GANTT_BASE.GS_MODE);
            gcf.Start();
        }

        private void menuItem114_Click(object sender, EventArgs e)
        {
            //GS評価関数モード
            BASE.LC_ESTIMATION_MODE = true;

            //GSの条件
            BASE_LC.LC_SERCHMODE = true;
            BASE_LC.LC_GA_MODE = false;

            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;

            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            gcf.SetCurMode(GANTT_BASE.GS_MODE);
            gcf.Start();

        }

        private void menuItem115_Click(object sender, EventArgs e)
        {
            //GS評価関数モード
            BASE.LC_ESTIMATION_MODE = true;

            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;

            //GS条件
            BASE_LC.LC_SERCHMODE = false;
            BASE_LC.LC_GA_MODE = false;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            gcf.SetCurMode(GANTT_BASE.GS_MODE);
            gcf.Start();
        }

        private void menuItem116_Click(object sender, EventArgs e)
        {
            //GS評価関数モード
            BASE.LC_ESTIMATION_MODE = true;
            BASE_LC.LC_SERCHMODE = false;
            BASE_LC.LC_GA_MODE = true;

            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;

            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.OFF;
            //GAの条件
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            gcf.SetCurMode(GANTT_BASE.GS_MODE);
            gcf.Start();
        }

        private void menuItem119_Click(object sender, EventArgs e)
        {
            //GS評価関数モード
            BASE.LC_ESTIMATION_MODE = true;

            //GSの条件
            BASE_LC.LC_SERCHMODE = true;
            BASE_LC.LC_GA_MODE = false;

            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;

            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            gcf.SetCurMode(GANTT_BASE.BO_MODE);
            gcf.Start();
        }

        private void menuItem103_Click(object sender, EventArgs e)
        {

        }

        private void menuItem117_Click(object sender, EventArgs e)
        {
            //GS評価関数モード
            BASE.LC_ESTIMATION_MODE = true;

            //GSの条件
            BASE_LC.LC_SERCHMODE = true;
            BASE_LC.LC_GA_MODE = false;

            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;

            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            gcf.SetCurMode(GANTT_BASE.BO_MODE);
            gcf.Start();
        }

        private void menuItem121_Click(object sender, EventArgs e)
        {
            //LC評価関数モード
            BASE.LC_ESTIMATION_MODE = true;

            //LCの条件
            BASE_LC.LC_SERCHMODE = true;
            BASE_LC.LC_GA_MODE = true;

            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;

            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.OFF;
            //GAの条件
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;

            //BOの条件
            BASE_LC.BO_SEARCHNUM = 1;

            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            gcf.SetCurMode(GANTT_BASE.BO_MODE);
            gcf.Start();
        }

        private void menuItem122_Click(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;

            BASE_ROLLING.GI_MODE = BASE.ON;
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem124_Click(object sender, EventArgs e)
        {
            // LC評価関数モード
            BASE.LC_ESTIMATION_MODE = true;

            //LCの条件
            BASE_LC.LC_SERCHMODE = true;
            BASE_LC.LC_GA_MODE = false;

            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;

            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);

            //BOのモード
            BASE_LC.BO_DELTA_CHANGE_MODE = true;
            gcf.SetCurMode(GANTT_BASE.BO_MODE);
            gcf.Start();
        }

        private void menuItem125_Click(object sender, EventArgs e)
        {
            //NN評価関数モード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE.NN_ESTIMATION_MODE = true;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            //ΔTΔFを変更する
            BASE_NN.DELTA_CHANGEMODE = true;
            ns.AutoNN();
        }

        private void menuItem126_Click(object sender, EventArgs e)
        {
            UTIL.ResetDirectory(file.FOLDANAME_TESTPARTS);
            PARTS parts = new PARTS();
            BASE_OT.OVERTIME_MODE = true;
            parts.GeneratePartsMode = PARTS.NotPassSameMachine;
            parts.PROCESS_DUE_DATE_MODE = PARTS.BACK_CALCULATION;
            parts.CreateParts();
        }

        private void menuItem127_Click(object sender, EventArgs e)
        {

        }

        private void menuItem129_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            BASE_OT.OVERTIME_MODE = true;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem130_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.OFF;
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;
            SCHEDULING_GA.POPULATION = 50;
            SCHEDULING_GA.GENERATION_MAX = 50;
            BASE_OT.OVERTIME_MODE = true;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem131_Click(object sender, EventArgs e)
        {

        }

        private void menuItem132_Click(object sender, EventArgs e)
        {
            //NNモード
            BASE_NN.INITIAL_WEIGHT_MODE = BASE_NN.RANDOM;
            BASE_NN.NNT_METHOD = BASE_NN.NNT_SA;
            BASE_NN.SOL_PROBLEM_MODE = BASE_NN.FUNCTION;
            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;

            BASE_ROLLING.GI_MODE = BASE.ON;
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;

            //残業モード
            BASE_OT.OVERTIME_MODE = true;
            BASE_OT.MAKE_PLANNINGLIST_MODE = true;

            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);
            ns.AutoNN();
        }

        private void menuItem133_Click(object sender, EventArgs e)
        {
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            BASE_OT.OVERTIME_MODE = true;
            BASE_OT.MAKE_PLANNINGLIST_MODE = false;
            gcf.SetCurMode(GANTT_BASE.DISP_MODE);
            gcf.Show();
            gcf.Start();
        }

        private void menuItem135_Click(object sender, EventArgs e)
        {
            //GS評価関数モード
            BASE.LC_ESTIMATION_MODE = true;

            //GSの条件
            BASE_LC.LC_SERCHMODE = true;
            BASE_LC.LC_GA_MODE = false;

            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;

            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.OFF;
            //GAの条件
            SCHEDULING_GA.POPULATION = BASE_ROLLING.GA_POPULATION;
            SCHEDULING_GA.GENERATION_MAX = BASE_ROLLING.GA_GENEARATION_MAX;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);

            //残業考慮
            BASE_OT.OVERTIME_MODE = true;

            //残業時間をGAで最適化
            BASE_OT.GA_OT_MODE = true;

            gcf.SetCurMode(GANTT_BASE.BO_MODE);
            gcf.Start();
        }

        private void menuItem137_Click(object sender, EventArgs e)
        {

        }

        private void menuItem138_Click(object sender, EventArgs e)
        {
            //GS評価関数モード
            BASE.LC_ESTIMATION_MODE = true;

            //GSの条件
            BASE_LC.LC_SERCHMODE = true;
            BASE_LC.LC_GA_MODE = false;

            //ルール選択
            BASE_DISP_GI.ATC_RSPT = BASE_DISP_GI.RSPT;

            //RollingSchedulingモード
            BASE.SELECT_RULE = BASE.ROLLING_SCHEDULING;
            BASE_ROLLING.SELECT_RULE = BASE.DISP_GI;
            BASE_ROLLING.GI_MODE = BASE.ON;
            //GAの条件
            SCHEDULING_GA.POPULATION = 1;
            SCHEDULING_GA.GENERATION_MAX = 1;
            NN_EXECUTE ns = new NN_EXECUTE(gcf);

            //残業考慮
            BASE_OT.OVERTIME_MODE = true;

            gcf.SetCurMode(GANTT_BASE.BO_MODE);
            gcf.Start();
        }
    }
}
