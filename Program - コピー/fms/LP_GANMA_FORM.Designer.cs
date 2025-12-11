
namespace fms
{
    partial class LP_GANMA_FORM
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.TextLabel = new System.Windows.Forms.Label();
            this.LpComboBox = new System.Windows.Forms.ComboBox();
            this.OKbutton = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TextLabel
            // 
            this.TextLabel.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextLabel.Location = new System.Drawing.Point(32, 53);
            this.TextLabel.Name = "TextLabel";
            this.TextLabel.Size = new System.Drawing.Size(213, 21);
            this.TextLabel.TabIndex = 0;
            this.TextLabel.Text = "Please select LP_GANAMA. ⇒";
            // 
            // LpComboBox
            // 
            this.LpComboBox.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.LpComboBox.FormattingEnabled = true;
            this.LpComboBox.Items.AddRange(new object[] {
            "0",
            "0.1",
            "0.2",
            "0.3",
            "0.4",
            "0.5",
            "0.6",
            "0.7",
            "0.8",
            "0.9",
            "1.0"});
            this.LpComboBox.Location = new System.Drawing.Point(251, 53);
            this.LpComboBox.MaxDropDownItems = 11;
            this.LpComboBox.Name = "LpComboBox";
            this.LpComboBox.Size = new System.Drawing.Size(61, 26);
            this.LpComboBox.TabIndex = 1;
            this.LpComboBox.Text = "0.3";
            // 
            // OKbutton
            // 
            this.OKbutton.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.OKbutton.Location = new System.Drawing.Point(340, 53);
            this.OKbutton.Name = "OKbutton";
            this.OKbutton.Size = new System.Drawing.Size(252, 26);
            this.OKbutton.TabIndex = 2;
            this.OKbutton.Text = "Normal";
            this.OKbutton.UseVisualStyleBackColor = true;
            this.OKbutton.Click += new System.EventHandler(this.OKbutton_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.button1.Location = new System.Drawing.Point(340, 85);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(252, 26);
            this.button1.TabIndex = 3;
            this.button1.Text = "RollingScheduling";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // LP_GANMA_FORM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(615, 118);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.OKbutton);
            this.Controls.Add(this.LpComboBox);
            this.Controls.Add(this.TextLabel);
            this.Name = "LP_GANMA_FORM";
            this.Text = "LP_GANMA_FORM";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label TextLabel;
        private System.Windows.Forms.ComboBox LpComboBox;
        private System.Windows.Forms.Button OKbutton;
        private System.Windows.Forms.Button button1;
    }
}