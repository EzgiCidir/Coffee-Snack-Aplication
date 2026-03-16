namespace WinFormsApp1
{
    partial class frmBill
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBill));
            gbIndirim = new GroupBox();
            label1 = new Label();
            txtIndirimTutari = new TextBox();
            lvUrunler = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            rbNakit = new RadioButton();
            rbKrediKarti = new RadioButton();
            rbTicket = new RadioButton();
            groupBox2 = new GroupBox();
            label6 = new Label();
            label10 = new Label();
            lblOdenecek = new Label();
            label11 = new Label();
            label9 = new Label();
            label3 = new Label();
            label5 = new Label();
            label8 = new Label();
            lblKdv = new Label();
            lblIndirim = new Label();
            lblToplamTutar = new Label();
            label7 = new Label();
            label4 = new Label();
            groupBox3 = new GroupBox();
            btnGeridon = new Button();
            btnCikis = new Button();
            groupBox4 = new GroupBox();
            chkIndirim = new CheckBox();
            label2 = new Label();
            lblAdisyonId = new Label();
            btnHesapOzeti = new Button();
            btnHesapKapat = new Button();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            gbIndirim.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // gbIndirim
            // 
            gbIndirim.BackColor = Color.Transparent;
            gbIndirim.Controls.Add(label1);
            gbIndirim.Controls.Add(txtIndirimTutari);
            gbIndirim.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            gbIndirim.ForeColor = SystemColors.ControlLight;
            gbIndirim.Location = new Point(584, 77);
            gbIndirim.Name = "gbIndirim";
            gbIndirim.Size = new Size(204, 100);
            gbIndirim.TabIndex = 0;
            gbIndirim.TabStop = false;
            gbIndirim.Text = "Özel Aktivite";
            gbIndirim.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 31);
            label1.Name = "label1";
            label1.Size = new Size(149, 19);
            label1.TabIndex = 11;
            label1.Text = "İndirim Tutarı Giriniz";
            label1.Visible = false;
            // 
            // txtIndirimTutari
            // 
            txtIndirimTutari.Location = new Point(18, 58);
            txtIndirimTutari.Name = "txtIndirimTutari";
            txtIndirimTutari.Size = new Size(176, 26);
            txtIndirimTutari.TabIndex = 11;
            txtIndirimTutari.Visible = false;
            txtIndirimTutari.TextChanged += txtIndirimTutari_TextChanged;
            // 
            // lvUrunler
            // 
            lvUrunler.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            lvUrunler.FullRowSelect = true;
            lvUrunler.Location = new Point(50, 42);
            lvUrunler.Name = "lvUrunler";
            lvUrunler.Size = new Size(307, 180);
            lvUrunler.TabIndex = 1;
            lvUrunler.UseCompatibleStateImageBehavior = false;
            lvUrunler.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "UrunAdı";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Adet";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "UrunId";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Fiyat";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "SatısId";
            // 
            // rbNakit
            // 
            rbNakit.AutoSize = true;
            rbNakit.Location = new Point(41, 25);
            rbNakit.Name = "rbNakit";
            rbNakit.Size = new Size(65, 23);
            rbNakit.TabIndex = 2;
            rbNakit.TabStop = true;
            rbNakit.Text = "Nakit";
            rbNakit.UseVisualStyleBackColor = true;
            // 
            // rbKrediKarti
            // 
            rbKrediKarti.AutoSize = true;
            rbKrediKarti.Location = new Point(41, 50);
            rbKrediKarti.Name = "rbKrediKarti";
            rbKrediKarti.Size = new Size(104, 23);
            rbKrediKarti.TabIndex = 2;
            rbKrediKarti.TabStop = true;
            rbKrediKarti.Text = "Kredi Kartı";
            rbKrediKarti.UseVisualStyleBackColor = true;
            // 
            // rbTicket
            // 
            rbTicket.AutoSize = true;
            rbTicket.Location = new Point(41, 75);
            rbTicket.Name = "rbTicket";
            rbTicket.Size = new Size(70, 23);
            rbTicket.TabIndex = 2;
            rbTicket.TabStop = true;
            rbTicket.Text = "Ticket";
            rbTicket.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(lblOdenecek);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(lblKdv);
            groupBox2.Controls.Add(lblIndirim);
            groupBox2.Controls.Add(lblToplamTutar);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label4);
            groupBox2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox2.ForeColor = SystemColors.ControlLight;
            groupBox2.Location = new Point(21, 228);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(231, 146);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ödeme Bilgileri";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(38, 106);
            label6.Name = "label6";
            label6.Size = new Size(99, 19);
            label6.TabIndex = 2;
            label6.Text = "Ara Toplam   ";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(181, 106);
            label10.Name = "label10";
            label10.Size = new Size(37, 19);
            label10.TabIndex = 2;
            label10.Text = "  TL";
            // 
            // lblOdenecek
            // 
            lblOdenecek.AutoSize = true;
            lblOdenecek.Location = new Point(134, 102);
            lblOdenecek.Name = "lblOdenecek";
            lblOdenecek.Size = new Size(37, 19);
            lblOdenecek.TabIndex = 2;
            lblOdenecek.Text = "  0   ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(185, 56);
            label11.Name = "label11";
            label11.Size = new Size(33, 19);
            label11.TabIndex = 2;
            label11.Text = " TL";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(185, 34);
            label9.Name = "label9";
            label9.Size = new Size(33, 19);
            label9.TabIndex = 2;
            label9.Text = " TL";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 34);
            label3.Name = "label3";
            label3.Size = new Size(77, 19);
            label3.TabIndex = 2;
            label3.Text = "İndirim     ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(38, 78);
            label5.Name = "label5";
            label5.Size = new Size(79, 19);
            label5.TabIndex = 2;
            label5.Text = "Fiyat         ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(181, 81);
            label8.Name = "label8";
            label8.Size = new Size(37, 19);
            label8.TabIndex = 2;
            label8.Text = "  TL";
            // 
            // lblKdv
            // 
            lblKdv.AutoSize = true;
            lblKdv.Location = new Point(134, 58);
            lblKdv.Name = "lblKdv";
            lblKdv.Size = new Size(37, 19);
            lblKdv.TabIndex = 2;
            lblKdv.Text = "  0   ";
            // 
            // lblIndirim
            // 
            lblIndirim.AutoSize = true;
            lblIndirim.Location = new Point(134, 34);
            lblIndirim.Name = "lblIndirim";
            lblIndirim.Size = new Size(37, 19);
            lblIndirim.TabIndex = 2;
            lblIndirim.Text = "  0   ";
            // 
            // lblToplamTutar
            // 
            lblToplamTutar.AutoSize = true;
            lblToplamTutar.Location = new Point(134, 77);
            lblToplamTutar.Name = "lblToplamTutar";
            lblToplamTutar.Size = new Size(37, 19);
            lblToplamTutar.TabIndex = 2;
            lblToplamTutar.Text = "  0   ";
            // 
            // label7
            // 
            label7.Location = new Point(0, 0);
            label7.Name = "label7";
            label7.Size = new Size(100, 23);
            label7.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(38, 56);
            label4.Name = "label4";
            label4.Size = new Size(104, 19);
            label4.TabIndex = 2;
            label4.Text = "KDV               ";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(rbTicket);
            groupBox3.Controls.Add(rbNakit);
            groupBox3.Controls.Add(rbKrediKarti);
            groupBox3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox3.ForeColor = SystemColors.ControlLight;
            groupBox3.Location = new Point(258, 228);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(234, 146);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ödeme Türü";
            // 
            // btnGeridon
            // 
            btnGeridon.BackgroundImage = Properties.Resources.yenile;
            btnGeridon.BackgroundImageLayout = ImageLayout.Stretch;
            btnGeridon.FlatStyle = FlatStyle.Popup;
            btnGeridon.Location = new Point(94, 394);
            btnGeridon.Name = "btnGeridon";
            btnGeridon.Size = new Size(48, 44);
            btnGeridon.TabIndex = 9;
            btnGeridon.UseVisualStyleBackColor = true;
            btnGeridon.Click += btnGeridon_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackgroundImage = Properties.Resources.çıkışş;
            btnCikis.BackgroundImageLayout = ImageLayout.Stretch;
            btnCikis.FlatStyle = FlatStyle.Popup;
            btnCikis.Location = new Point(40, 394);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(48, 44);
            btnCikis.TabIndex = 10;
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click;
            // 
            // groupBox4
            // 
            groupBox4.BackColor = Color.Transparent;
            groupBox4.Controls.Add(chkIndirim);
            groupBox4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox4.ForeColor = SystemColors.ControlLight;
            groupBox4.Location = new Point(378, 77);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(200, 100);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "Özel İndirim";
            // 
            // chkIndirim
            // 
            chkIndirim.AutoSize = true;
            chkIndirim.Location = new Point(26, 42);
            chkIndirim.Name = "chkIndirim";
            chkIndirim.Size = new Size(127, 23);
            chkIndirim.TabIndex = 1;
            chkIndirim.Text = "İndirim Uygula";
            chkIndirim.UseVisualStyleBackColor = true;
            chkIndirim.CheckedChanged += chkIndirim_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.White;
            label2.Location = new Point(50, 18);
            label2.Name = "label2";
            label2.Size = new Size(81, 21);
            label2.TabIndex = 11;
            label2.Text = "Siparişler";
            // 
            // lblAdisyonId
            // 
            lblAdisyonId.AutoSize = true;
            lblAdisyonId.BackColor = Color.Transparent;
            lblAdisyonId.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAdisyonId.ForeColor = Color.DarkRed;
            lblAdisyonId.Location = new Point(147, 18);
            lblAdisyonId.Name = "lblAdisyonId";
            lblAdisyonId.Size = new Size(25, 21);
            lblAdisyonId.TabIndex = 11;
            lblAdisyonId.Text = "Id";
            // 
            // btnHesapOzeti
            // 
            btnHesapOzeti.BackColor = SystemColors.ControlLightLight;
            btnHesapOzeti.BackgroundImage = (Image)resources.GetObject("btnHesapOzeti.BackgroundImage");
            btnHesapOzeti.BackgroundImageLayout = ImageLayout.Stretch;
            btnHesapOzeti.Cursor = Cursors.Hand;
            btnHesapOzeti.FlatStyle = FlatStyle.Popup;
            btnHesapOzeti.Location = new Point(584, 234);
            btnHesapOzeti.Name = "btnHesapOzeti";
            btnHesapOzeti.Size = new Size(150, 62);
            btnHesapOzeti.TabIndex = 12;
            btnHesapOzeti.UseVisualStyleBackColor = false;
            btnHesapOzeti.Click += btnHesapOzeti_Click;
            // 
            // btnHesapKapat
            // 
            btnHesapKapat.BackColor = SystemColors.ControlLightLight;
            btnHesapKapat.BackgroundImage = Properties.Resources.hesap_kapat;
            btnHesapKapat.BackgroundImageLayout = ImageLayout.Stretch;
            btnHesapKapat.Cursor = Cursors.Hand;
            btnHesapKapat.FlatStyle = FlatStyle.Popup;
            btnHesapKapat.Location = new Point(584, 312);
            btnHesapKapat.Name = "btnHesapKapat";
            btnHesapKapat.Size = new Size(150, 62);
            btnHesapKapat.TabIndex = 12;
            btnHesapKapat.UseVisualStyleBackColor = false;
            btnHesapKapat.Click += btnHesapKapat_Click;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage_1;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // frmBill
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.arkaplan2;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHesapKapat);
            Controls.Add(btnHesapOzeti);
            Controls.Add(lblAdisyonId);
            Controls.Add(label2);
            Controls.Add(btnGeridon);
            Controls.Add(btnCikis);
            Controls.Add(lvUrunler);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox4);
            Controls.Add(gbIndirim);
            DoubleBuffered = true;
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmBill";
            Text = "frmBill";
            Load += frmBill_Load;
            gbIndirim.ResumeLayout(false);
            gbIndirim.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbIndirim;
        private ListView lvUrunler;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private RadioButton rbNakit;
        private RadioButton rbKrediKarti;
        private RadioButton rbTicket;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label lblIndirimmm;
        private Label lblKdv;
        private Label lblToplamTutar;
        private Label lblOdenecek;
        private Button btnGeridon;
        private Button btnCikis;
        private TextBox txtIndirimTutari;
        private GroupBox groupBox4;
        private CheckBox chkIndirim;
        private Label label1;
        private Label label2;
        private Label lblAdisyonId;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label11;
        private Label lblKdvv;
        private Label lblIndirim;
        private Button btnHesapOzeti;
        private Button btnHesapKapat;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}