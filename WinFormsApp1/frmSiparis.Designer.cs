namespace WinFormsApp1
{
    partial class frmSiparis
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSiparis));
            lblMasaNo = new Label();
            btnAnaYemek1 = new Button();
            groupBox1 = new GroupBox();
            btnAraSicak2 = new Button();
            btnMakarana = new Button();
            btnCorba = new Button();
            btnSalata = new Button();
            btnİcecekler = new Button();
            btnFastFood = new Button();
            btnTatlilar = new Button();
            groupBox2 = new GroupBox();
            lvMenu = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            groupBox3 = new GroupBox();
            lvSiparisler = new ListView();
            columnHeader7 = new ColumnHeader();
            columnHeader8 = new ColumnHeader();
            columnHeader9 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            txtAra = new TextBox();
            label1 = new Label();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnTemizle = new Button();
            btn0 = new Button();
            txtAdet = new TextBox();
            btnCikis = new Button();
            btnGeridon = new Button();
            btnOdeme = new Button();
            btnSiparis = new Button();
            button1 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // lblMasaNo
            // 
            lblMasaNo.AutoSize = true;
            lblMasaNo.BackColor = Color.Transparent;
            lblMasaNo.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMasaNo.ForeColor = Color.White;
            lblMasaNo.Location = new Point(18, 9);
            lblMasaNo.Name = "lblMasaNo";
            lblMasaNo.Size = new Size(84, 26);
            lblMasaNo.TabIndex = 0;
            lblMasaNo.Text = "MASA 1";
            lblMasaNo.Click += label1_Click;
            // 
            // btnAnaYemek1
            // 
            btnAnaYemek1.BackgroundImage = Properties.Resources.anayemek;
            btnAnaYemek1.BackgroundImageLayout = ImageLayout.Stretch;
            btnAnaYemek1.Cursor = Cursors.Hand;
            btnAnaYemek1.FlatStyle = FlatStyle.Popup;
            btnAnaYemek1.Location = new Point(6, 22);
            btnAnaYemek1.Name = "btnAnaYemek1";
            btnAnaYemek1.Size = new Size(109, 53);
            btnAnaYemek1.TabIndex = 0;
            btnAnaYemek1.UseVisualStyleBackColor = true;
            btnAnaYemek1.Click += btnAnaYemek_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(btnAraSicak2);
            groupBox1.Controls.Add(btnMakarana);
            groupBox1.Controls.Add(btnCorba);
            groupBox1.Controls.Add(btnSalata);
            groupBox1.Controls.Add(btnİcecekler);
            groupBox1.Controls.Add(btnFastFood);
            groupBox1.Controls.Add(btnTatlilar);
            groupBox1.Controls.Add(btnAnaYemek1);
            groupBox1.Location = new Point(1, 38);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(237, 263);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Menü";
            // 
            // btnAraSicak2
            // 
            btnAraSicak2.BackgroundImage = (Image)resources.GetObject("btnAraSicak2.BackgroundImage");
            btnAraSicak2.BackgroundImageLayout = ImageLayout.Stretch;
            btnAraSicak2.Cursor = Cursors.Hand;
            btnAraSicak2.FlatStyle = FlatStyle.Popup;
            btnAraSicak2.Location = new Point(121, 200);
            btnAraSicak2.Name = "btnAraSicak2";
            btnAraSicak2.Size = new Size(109, 53);
            btnAraSicak2.TabIndex = 0;
            btnAraSicak2.UseVisualStyleBackColor = true;
            // 
            // btnMakarana
            // 
            btnMakarana.BackgroundImage = (Image)resources.GetObject("btnMakarana.BackgroundImage");
            btnMakarana.BackgroundImageLayout = ImageLayout.Stretch;
            btnMakarana.Cursor = Cursors.Hand;
            btnMakarana.FlatStyle = FlatStyle.Popup;
            btnMakarana.Location = new Point(6, 199);
            btnMakarana.Name = "btnMakarana";
            btnMakarana.Size = new Size(109, 53);
            btnMakarana.TabIndex = 0;
            btnMakarana.UseVisualStyleBackColor = true;
            // 
            // btnCorba
            // 
            btnCorba.BackgroundImage = (Image)resources.GetObject("btnCorba.BackgroundImage");
            btnCorba.BackgroundImageLayout = ImageLayout.Stretch;
            btnCorba.Cursor = Cursors.Hand;
            btnCorba.FlatStyle = FlatStyle.Popup;
            btnCorba.Location = new Point(121, 140);
            btnCorba.Name = "btnCorba";
            btnCorba.Size = new Size(109, 53);
            btnCorba.TabIndex = 0;
            btnCorba.UseVisualStyleBackColor = true;
            // 
            // btnSalata
            // 
            btnSalata.BackgroundImage = (Image)resources.GetObject("btnSalata.BackgroundImage");
            btnSalata.BackgroundImageLayout = ImageLayout.Stretch;
            btnSalata.Cursor = Cursors.Hand;
            btnSalata.FlatStyle = FlatStyle.Popup;
            btnSalata.Location = new Point(121, 81);
            btnSalata.Name = "btnSalata";
            btnSalata.Size = new Size(109, 53);
            btnSalata.TabIndex = 0;
            btnSalata.UseVisualStyleBackColor = true;
            // 
            // btnİcecekler
            // 
            btnİcecekler.BackgroundImage = (Image)resources.GetObject("btnİcecekler.BackgroundImage");
            btnİcecekler.BackgroundImageLayout = ImageLayout.Stretch;
            btnİcecekler.Cursor = Cursors.Hand;
            btnİcecekler.FlatStyle = FlatStyle.Popup;
            btnİcecekler.Location = new Point(121, 22);
            btnİcecekler.Name = "btnİcecekler";
            btnİcecekler.Size = new Size(109, 53);
            btnİcecekler.TabIndex = 0;
            btnİcecekler.UseVisualStyleBackColor = true;
            // 
            // btnFastFood
            // 
            btnFastFood.BackgroundImage = (Image)resources.GetObject("btnFastFood.BackgroundImage");
            btnFastFood.BackgroundImageLayout = ImageLayout.Stretch;
            btnFastFood.Cursor = Cursors.Hand;
            btnFastFood.FlatStyle = FlatStyle.Popup;
            btnFastFood.Location = new Point(6, 140);
            btnFastFood.Name = "btnFastFood";
            btnFastFood.Size = new Size(109, 53);
            btnFastFood.TabIndex = 0;
            btnFastFood.UseVisualStyleBackColor = true;
            // 
            // btnTatlilar
            // 
            btnTatlilar.BackgroundImage = (Image)resources.GetObject("btnTatlilar.BackgroundImage");
            btnTatlilar.BackgroundImageLayout = ImageLayout.Stretch;
            btnTatlilar.Cursor = Cursors.Hand;
            btnTatlilar.FlatStyle = FlatStyle.Popup;
            btnTatlilar.Location = new Point(6, 81);
            btnTatlilar.Name = "btnTatlilar";
            btnTatlilar.Size = new Size(109, 53);
            btnTatlilar.TabIndex = 0;
            btnTatlilar.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(lvMenu);
            groupBox2.Location = new Point(244, 38);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(266, 194);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Menü";
            // 
            // lvMenu
            // 
            lvMenu.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            lvMenu.GridLines = true;
            lvMenu.Location = new Point(6, 22);
            lvMenu.Name = "lvMenu";
            lvMenu.Size = new Size(254, 164);
            lvMenu.TabIndex = 0;
            lvMenu.UseCompatibleStateImageBehavior = false;
            lvMenu.View = View.Details;
            lvMenu.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Ürün Adı";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Ürün Fiyatı";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Ürün No";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(lvSiparisler);
            groupBox3.Location = new Point(244, 237);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(369, 194);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Menü";
            // 
            // lvSiparisler
            // 
            lvSiparisler.Columns.AddRange(new ColumnHeader[] { columnHeader7, columnHeader8, columnHeader9, columnHeader4, columnHeader5, columnHeader6 });
            lvSiparisler.GridLines = true;
            lvSiparisler.Location = new Point(6, 22);
            lvSiparisler.Name = "lvSiparisler";
            lvSiparisler.Size = new Size(356, 166);
            lvSiparisler.TabIndex = 0;
            lvSiparisler.UseCompatibleStateImageBehavior = false;
            lvSiparisler.View = View.Details;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Ürün Adı";
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "Ürün Adet";
            // 
            // columnHeader9
            // 
            columnHeader9.Text = "Ürün Fiyat";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "ÜrünId";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "SatisId";
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "SilinenId";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(278, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(100, 23);
            txtAra.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(195, 12);
            label1.Name = "label1";
            label1.Size = new Size(77, 21);
            label1.TabIndex = 0;
            label1.Text = "Urun No";
            label1.Click += label1_Click;
            // 
            // btn1
            // 
            btn1.BackColor = Color.Yellow;
            btn1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn1.Location = new Point(634, 75);
            btn1.Name = "btn1";
            btn1.Size = new Size(48, 38);
            btn1.TabIndex = 5;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            // 
            // btn2
            // 
            btn2.BackColor = Color.Yellow;
            btn2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn2.Location = new Point(688, 75);
            btn2.Name = "btn2";
            btn2.Size = new Size(48, 38);
            btn2.TabIndex = 5;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            // 
            // btn3
            // 
            btn3.BackColor = Color.Yellow;
            btn3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn3.Location = new Point(742, 75);
            btn3.Name = "btn3";
            btn3.Size = new Size(48, 38);
            btn3.TabIndex = 5;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            // 
            // btn7
            // 
            btn7.BackColor = Color.Yellow;
            btn7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn7.Location = new Point(634, 163);
            btn7.Name = "btn7";
            btn7.Size = new Size(48, 38);
            btn7.TabIndex = 5;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            // 
            // btn8
            // 
            btn8.BackColor = Color.Yellow;
            btn8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn8.Location = new Point(688, 163);
            btn8.Name = "btn8";
            btn8.Size = new Size(48, 38);
            btn8.TabIndex = 5;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            // 
            // btn9
            // 
            btn9.BackColor = Color.Yellow;
            btn9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn9.Location = new Point(742, 163);
            btn9.Name = "btn9";
            btn9.Size = new Size(48, 38);
            btn9.TabIndex = 5;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            // 
            // btn4
            // 
            btn4.BackColor = Color.Yellow;
            btn4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn4.Location = new Point(634, 119);
            btn4.Name = "btn4";
            btn4.Size = new Size(48, 38);
            btn4.TabIndex = 5;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            // 
            // btn5
            // 
            btn5.BackColor = Color.Yellow;
            btn5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn5.Location = new Point(688, 119);
            btn5.Name = "btn5";
            btn5.Size = new Size(48, 38);
            btn5.TabIndex = 5;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += btn5_Click;
            // 
            // btn6
            // 
            btn6.BackColor = Color.Yellow;
            btn6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn6.Location = new Point(742, 119);
            btn6.Name = "btn6";
            btn6.Size = new Size(48, 38);
            btn6.TabIndex = 5;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.Yellow;
            btnTemizle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnTemizle.Location = new Point(634, 207);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(102, 38);
            btnTemizle.TabIndex = 5;
            btnTemizle.Text = "C";
            btnTemizle.UseVisualStyleBackColor = false;
            // 
            // btn0
            // 
            btn0.BackColor = Color.Yellow;
            btn0.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn0.Location = new Point(742, 207);
            btn0.Name = "btn0";
            btn0.Size = new Size(48, 38);
            btn0.TabIndex = 5;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            // 
            // txtAdet
            // 
            txtAdet.Location = new Point(634, 46);
            txtAdet.Name = "txtAdet";
            txtAdet.Size = new Size(156, 23);
            txtAdet.TabIndex = 4;
            // 
            // btnCikis
            // 
            btnCikis.BackgroundImage = Properties.Resources.çıkışş;
            btnCikis.BackgroundImageLayout = ImageLayout.Stretch;
            btnCikis.FlatStyle = FlatStyle.Popup;
            btnCikis.Location = new Point(18, 394);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(48, 44);
            btnCikis.TabIndex = 6;
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click;
            // 
            // btnGeridon
            // 
            btnGeridon.BackgroundImage = Properties.Resources.yenile;
            btnGeridon.BackgroundImageLayout = ImageLayout.Stretch;
            btnGeridon.FlatStyle = FlatStyle.Popup;
            btnGeridon.Location = new Point(72, 394);
            btnGeridon.Name = "btnGeridon";
            btnGeridon.Size = new Size(48, 44);
            btnGeridon.TabIndex = 6;
            btnGeridon.UseVisualStyleBackColor = true;
            btnGeridon.Click += btnGeridon_Click;
            // 
            // btnOdeme
            // 
            btnOdeme.BackgroundImage = (Image)resources.GetObject("btnOdeme.BackgroundImage");
            btnOdeme.BackgroundImageLayout = ImageLayout.Stretch;
            btnOdeme.Cursor = Cursors.Hand;
            btnOdeme.FlatStyle = FlatStyle.Popup;
            btnOdeme.Location = new Point(634, 251);
            btnOdeme.Name = "btnOdeme";
            btnOdeme.Size = new Size(76, 41);
            btnOdeme.TabIndex = 0;
            btnOdeme.UseVisualStyleBackColor = true;
            // 
            // btnSiparis
            // 
            btnSiparis.BackgroundImage = (Image)resources.GetObject("btnSiparis.BackgroundImage");
            btnSiparis.BackgroundImageLayout = ImageLayout.Stretch;
            btnSiparis.Cursor = Cursors.Hand;
            btnSiparis.FlatStyle = FlatStyle.Popup;
            btnSiparis.Location = new Point(716, 251);
            btnSiparis.Name = "btnSiparis";
            btnSiparis.Size = new Size(76, 41);
            btnSiparis.TabIndex = 0;
            btnSiparis.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(676, 298);
            button1.Name = "button1";
            button1.Size = new Size(76, 41);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = true;
            // 
            // frmSiparis
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.arkaplan1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeridon);
            Controls.Add(btnCikis);
            Controls.Add(btn0);
            Controls.Add(btnSiparis);
            Controls.Add(button1);
            Controls.Add(btnOdeme);
            Controls.Add(btn9);
            Controls.Add(btn6);
            Controls.Add(btn3);
            Controls.Add(btn5);
            Controls.Add(btn8);
            Controls.Add(btn2);
            Controls.Add(btn4);
            Controls.Add(btnTemizle);
            Controls.Add(btn7);
            Controls.Add(btn1);
            Controls.Add(txtAdet);
            Controls.Add(txtAra);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(lblMasaNo);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmSiparis";
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmSiparis_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMasaNo;
        private Button btnAnaYemek1;
        private GroupBox groupBox1;
        private Button btnAraSicak2;
        private Button btnCorba;
        private Button btnSalata;
        private Button btnİcecekler;
        private Button btnMakarana;
        private Button btnFastFood;
        private Button btnTatlilar;
        private GroupBox groupBox2;
        private ListView lvMenu;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private GroupBox groupBox3;
        private ListView lvSiparisler;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
        private ColumnHeader columnHeader9;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private TextBox txtAra;
        private Label label1;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnTemizle;
        private Button btn0;
        private TextBox txtAdet;
        private Button btnCikis;
        private Button btnGeridon;
        private Button btnOdeme;
        private Button btnSiparis;
        private Button button1;
    }
}