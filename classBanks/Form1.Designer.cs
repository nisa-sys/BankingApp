namespace classBanks
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.OwnertxtBox = new System.Windows.Forms.TextBox();
            this.AmountUpdown = new System.Windows.Forms.NumericUpDown();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.DepositBtn = new System.Windows.Forms.Button();
            this.WithDrawBtn = new System.Windows.Forms.Button();
            this.CreateAccountBttn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.ınteristRateNum = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.AmountUpdown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ınteristRateNum)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 68);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Owner";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(46, 275);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Amount";
            // 
            // OwnertxtBox
            // 
            this.OwnertxtBox.Location = new System.Drawing.Point(177, 68);
            this.OwnertxtBox.Name = "OwnertxtBox";
            this.OwnertxtBox.Size = new System.Drawing.Size(156, 26);
            this.OwnertxtBox.TabIndex = 2;
            // 
            // AmountUpdown
            // 
            this.AmountUpdown.Location = new System.Drawing.Point(135, 270);
            this.AmountUpdown.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.AmountUpdown.Minimum = new decimal(new int[] {
            999999,
            0,
            0,
            -2147483648});
            this.AmountUpdown.Name = "AmountUpdown";
            this.AmountUpdown.Size = new System.Drawing.Size(156, 26);
            this.AmountUpdown.TabIndex = 3;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(578, 51);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(339, 155);
            this.dataGridView1.TabIndex = 4;
            // 
            // DepositBtn
            // 
            this.DepositBtn.Location = new System.Drawing.Point(599, 243);
            this.DepositBtn.Name = "DepositBtn";
            this.DepositBtn.Size = new System.Drawing.Size(102, 36);
            this.DepositBtn.TabIndex = 5;
            this.DepositBtn.Text = "Deposit";
            this.DepositBtn.UseVisualStyleBackColor = true;
            this.DepositBtn.Click += new System.EventHandler(this.DepositBtn_Click);
            // 
            // WithDrawBtn
            // 
            this.WithDrawBtn.Location = new System.Drawing.Point(784, 243);
            this.WithDrawBtn.Name = "WithDrawBtn";
            this.WithDrawBtn.Size = new System.Drawing.Size(110, 36);
            this.WithDrawBtn.TabIndex = 6;
            this.WithDrawBtn.Text = "Withdraw";
            this.WithDrawBtn.UseVisualStyleBackColor = true;
            this.WithDrawBtn.Click += new System.EventHandler(this.WithDrawBtn_Click);
            // 
            // CreateAccountBttn
            // 
            this.CreateAccountBttn.Location = new System.Drawing.Point(177, 170);
            this.CreateAccountBttn.Name = "CreateAccountBttn";
            this.CreateAccountBttn.Size = new System.Drawing.Size(156, 36);
            this.CreateAccountBttn.TabIndex = 7;
            this.CreateAccountBttn.Text = "Create Account";
            this.CreateAccountBttn.UseVisualStyleBackColor = true;
            this.CreateAccountBttn.Click += new System.EventHandler(this.CreateAccountBttn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(46, 114);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Interest Rate(%)";
            // 
            // ınteristRateNum
            // 
            this.ınteristRateNum.Location = new System.Drawing.Point(213, 114);
            this.ınteristRateNum.Name = "ınteristRateNum";
            this.ınteristRateNum.Size = new System.Drawing.Size(120, 26);
            this.ınteristRateNum.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1026, 353);
            this.Controls.Add(this.ınteristRateNum);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.CreateAccountBttn);
            this.Controls.Add(this.WithDrawBtn);
            this.Controls.Add(this.DepositBtn);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.AmountUpdown);
            this.Controls.Add(this.OwnertxtBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.AmountUpdown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ınteristRateNum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox OwnertxtBox;
        private System.Windows.Forms.NumericUpDown AmountUpdown;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button DepositBtn;
        private System.Windows.Forms.Button WithDrawBtn;
        private System.Windows.Forms.Button CreateAccountBttn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown ınteristRateNum;
    }
}

