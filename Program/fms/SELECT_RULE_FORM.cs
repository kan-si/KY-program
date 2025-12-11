namespace fms
{
	/// <summary>
	/// KeyInputForm の概要の説明です。
	/// </summary>
	public class SELECT_RULE_FORM : System.Windows.Forms.Form
	{
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox keyTextBox;
		private System.Windows.Forms.Button setButton;
		private System.Windows.Forms.ListBox infoListBox;

		/** デザイン外変数 *****************************************/

		/// <summary>
		/// 入力したキー
		/// </summary>
		public string input;

		/***********************************************************/

		public SELECT_RULE_FORM()
		{
			//
			// Windows フォーム デザイナ サポートに必要です。
			//
			InitializeComponent();

			//
			// TODO: InitializeComponent 呼び出しの後に、コンストラクタ コードを追加してください。
			//
		}

		#region Windows フォーム デザイナで生成されたコード 
		/// <summary>
		/// デザイナ サポートに必要なメソッドです。このメソッドの内容を
		/// コード エディタで変更しないでください。
		/// </summary>
		private void InitializeComponent()
		{
            this.infoListBox = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.keyTextBox = new System.Windows.Forms.TextBox();
            this.setButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // infoListBox
            // 
            this.infoListBox.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.infoListBox.HorizontalScrollbar = true;
            this.infoListBox.Location = new System.Drawing.Point(24, 16);
            this.infoListBox.Name = "infoListBox";
            this.infoListBox.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.infoListBox.Size = new System.Drawing.Size(392, 238);
            this.infoListBox.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 306);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "ここに入力して下さい→";
            // 
            // keyTextBox
            // 
            this.keyTextBox.Location = new System.Drawing.Point(160, 304);
            this.keyTextBox.Name = "keyTextBox";
            this.keyTextBox.Size = new System.Drawing.Size(40, 19);
            this.keyTextBox.TabIndex = 2;
            this.keyTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // setButton
            // 
            this.setButton.Location = new System.Drawing.Point(344, 312);
            this.setButton.Name = "setButton";
            this.setButton.Size = new System.Drawing.Size(64, 23);
            this.setButton.TabIndex = 3;
            this.setButton.Text = "セット";
            this.setButton.Click += new System.EventHandler(this.setButton_Click);
            // 
            // SELECT_RULE_FORM
            // 
            this.AcceptButton = this.setButton;
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 12);
            this.ClientSize = new System.Drawing.Size(440, 357);
            this.Controls.Add(this.setButton);
            this.Controls.Add(this.keyTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.infoListBox);
            this.Name = "SELECT_RULE_FORM";
            this.Text = "KeyInputForm";
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		#endregion

		/***********************************************************/
		/// <summary>
		/// リストボックスに表示するテキストを追加する。
		/// </summary>
		/// <param name="text">表示するテキスト</param>
		public void addListBox(string text)
		{
			infoListBox.Items.Add((string)text);
		}

		/// <summary>
		/// 空行をリストボックスに追加する。
		/// </summary>
		public void addListBox()
		{
			infoListBox.Items.Add((string)"");
		}

		/// <summary>
		/// 入力したキーをセットする。
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void setButton_Click(object sender, System.EventArgs e)
		{
			input = keyTextBox.Text;
			Close();
		}
    }
}
