namespace KasirSederhana
{
    partial class KasirSederhana
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            nudmnm = new NumericUpDown();
            nudmkn = new NumericUpDown();
            cbminuman = new ComboBox();
            cbmakanan = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            txthargamnm = new TextBox();
            txthargamkn = new TextBox();
            label1 = new Label();
            txttotal = new TextBox();
            txtbayar = new TextBox();
            txtkembali = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtnamakasir = new TextBox();
            btnclear = new Button();
            btnproses = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudmnm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudmkn).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(nudmnm);
            groupBox1.Controls.Add(nudmkn);
            groupBox1.Controls.Add(cbminuman);
            groupBox1.Controls.Add(cbmakanan);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(31, 38);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(361, 146);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Makanan";
            // 
            // nudmnm
            // 
            nudmnm.Location = new Point(296, 93);
            nudmnm.Name = "nudmnm";
            nudmnm.Size = new Size(55, 31);
            nudmnm.TabIndex = 5;
            // 
            // nudmkn
            // 
            nudmkn.Location = new Point(296, 43);
            nudmkn.Name = "nudmkn";
            nudmkn.Size = new Size(55, 31);
            nudmkn.TabIndex = 4;
            // 
            // cbminuman
            // 
            cbminuman.FormattingEnabled = true;
            cbminuman.Location = new Point(157, 90);
            cbminuman.Name = "cbminuman";
            cbminuman.Size = new Size(121, 33);
            cbminuman.TabIndex = 3;
            cbminuman.SelectedIndexChanged += cbminuman_SelectedIndexChanged;
            // 
            // cbmakanan
            // 
            cbmakanan.FormattingEnabled = true;
            cbmakanan.Location = new Point(157, 41);
            cbmakanan.Name = "cbmakanan";
            cbmakanan.Size = new Size(121, 33);
            cbmakanan.TabIndex = 2;
            cbmakanan.SelectedIndexChanged += cbmakanan_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 90);
            label3.Name = "label3";
            label3.Size = new Size(124, 25);
            label3.TabIndex = 1;
            label3.Text = "Pilih Minuman";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 44);
            label2.Name = "label2";
            label2.Size = new Size(121, 25);
            label2.TabIndex = 0;
            label2.Text = "Pilih Makanan";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txthargamnm);
            groupBox2.Controls.Add(txthargamkn);
            groupBox2.Location = new Point(497, 38);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(338, 146);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Harga";
            // 
            // txthargamnm
            // 
            txthargamnm.Location = new Point(31, 92);
            txthargamnm.Name = "txthargamnm";
            txthargamnm.ReadOnly = true;
            txthargamnm.Size = new Size(287, 31);
            txthargamnm.TabIndex = 1;
            // 
            // txthargamkn
            // 
            txthargamkn.Location = new Point(31, 46);
            txthargamkn.Name = "txthargamkn";
            txthargamkn.ReadOnly = true;
            txthargamkn.Size = new Size(287, 31);
            txthargamkn.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // txttotal
            // 
            txttotal.Location = new Point(528, 221);
            txttotal.Name = "txttotal";
            txttotal.ReadOnly = true;
            txttotal.Size = new Size(287, 31);
            txttotal.TabIndex = 2;
            // 
            // txtbayar
            // 
            txtbayar.Location = new Point(528, 280);
            txtbayar.Name = "txtbayar";
            txtbayar.Size = new Size(287, 31);
            txtbayar.TabIndex = 3;
            txtbayar.TextChanged += txtbayar_TextChanged;
            // 
            // txtkembali
            // 
            txtkembali.Location = new Point(528, 342);
            txtkembali.Name = "txtkembali";
            txtkembali.ReadOnly = true;
            txtkembali.Size = new Size(287, 31);
            txtkembali.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(447, 224);
            label4.Name = "label4";
            label4.Size = new Size(49, 25);
            label4.TabIndex = 4;
            label4.Text = "Total";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(447, 280);
            label5.Name = "label5";
            label5.Size = new Size(55, 25);
            label5.TabIndex = 5;
            label5.Text = "Bayar";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(427, 345);
            label6.Name = "label6";
            label6.Size = new Size(75, 25);
            label6.TabIndex = 6;
            label6.Text = "Kembali";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(31, 207);
            label7.Name = "label7";
            label7.Size = new Size(101, 25);
            label7.TabIndex = 7;
            label7.Text = "Nama Kasir";
            label7.Click += label7_Click;
            // 
            // txtnamakasir
            // 
            txtnamakasir.Location = new Point(31, 246);
            txtnamakasir.Name = "txtnamakasir";
            txtnamakasir.Size = new Size(287, 31);
            txtnamakasir.TabIndex = 8;
            // 
            // btnclear
            // 
            btnclear.Location = new Point(31, 304);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(112, 34);
            btnclear.TabIndex = 9;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = true;
            // 
            // btnproses
            // 
            btnproses.Location = new Point(162, 304);
            btnproses.Name = "btnproses";
            btnproses.Size = new Size(112, 34);
            btnproses.TabIndex = 11;
            btnproses.Text = "Proses";
            btnproses.UseVisualStyleBackColor = true;
            btnproses.Click += btnproses_Click;
            // 
            // KasirSederhana
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(935, 492);
            Controls.Add(btnproses);
            Controls.Add(btnclear);
            Controls.Add(txtnamakasir);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtkembali);
            Controls.Add(txtbayar);
            Controls.Add(txttotal);
            Controls.Add(label1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "KasirSederhana";
            Text = "Form1";
            Load += KasirSederhana_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudmnm).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudmkn).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private GroupBox groupBox2;
        private Label label1;
        private ComboBox cbminuman;
        private ComboBox cbmakanan;
        private TextBox txthargamnm;
        private TextBox txthargamkn;
        private TextBox txttotal;
        private TextBox txtbayar;
        private TextBox txtkembali;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtnamakasir;
        private Button btnclear;
        private Button btnproses;
        private NumericUpDown nudmnm;
        private NumericUpDown nudmkn;
    }
}
