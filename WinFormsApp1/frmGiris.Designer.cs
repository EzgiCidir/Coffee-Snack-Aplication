namespace WinFormsApp1
{
    partial class frmGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGiris));
            cbKullanici = new ComboBox();
            txtSifre = new TextBox();
            btnGiris = new Button();
            btnCıkıs = new Button();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // cbKullanici
            // 
            cbKullanici.DropDownStyle = ComboBoxStyle.DropDownList;
            cbKullanici.FormattingEnabled = true;
            cbKullanici.Location = new Point(517, 224);
            cbKullanici.Name = "cbKullanici";
            cbKullanici.Size = new Size(250, 29);
            cbKullanici.TabIndex = 0;
            cbKullanici.SelectedIndexChanged += cbKullanici_SelectedIndexChanged;
            // 
            // txtSifre
            // 
            txtSifre.BorderStyle = BorderStyle.None;
            txtSifre.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtSifre.Location = new Point(517, 259);
            txtSifre.Multiline = true;
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.PlaceholderText = "Şifrenizi Giriniz";
            txtSifre.Size = new Size(250, 29);
            txtSifre.TabIndex = 1;
            // 
            // btnGiris
            // 
            btnGiris.BackgroundImage = (Image)resources.GetObject("btnGiris.BackgroundImage");
            btnGiris.BackgroundImageLayout = ImageLayout.Stretch;
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Location = new Point(517, 294);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(188, 49);
            btnGiris.TabIndex = 2;
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += btnGiris_Click;
            // 
            // btnCıkıs
            // 
            btnCıkıs.BackgroundImage = (Image)resources.GetObject("btnCıkıs.BackgroundImage");
            btnCıkıs.BackgroundImageLayout = ImageLayout.Stretch;
            btnCıkıs.Cursor = Cursors.Hand;
            btnCıkıs.FlatStyle = FlatStyle.Flat;
            btnCıkıs.Location = new Point(711, 294);
            btnCıkıs.Name = "btnCıkıs";
            btnCıkıs.Size = new Size(56, 49);
            btnCıkıs.TabIndex = 2;
            btnCıkıs.UseVisualStyleBackColor = true;
            btnCıkıs.Click += btnCıkıs_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(505, 15);
            button1.Name = "button1";
            button1.Size = new Size(271, 206);
            button1.TabIndex = 3;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Book Antiqua", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.AliceBlue;
            label1.Location = new Point(368, 224);
            label1.Name = "label1";
            label1.Size = new Size(143, 26);
            label1.TabIndex = 4;
            label1.Text = "Kullanıcı Adı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Book Antiqua", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.AliceBlue;
            label2.Location = new Point(368, 262);
            label2.Name = "label2";
            label2.Size = new Size(59, 26);
            label2.TabIndex = 4;
            label2.Text = "Şifre";
            // 
            // frmGiris
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.ControlLightLight;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(btnCıkıs);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(cbKullanici);
            DoubleBuffered = true;
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.CadetBlue;
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yetkili Girişi";
            Load += frmGiris_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbKullanici;
        private TextBox txtSifre;
        private Button btnGiris;
        private Button btnCıkıs;
        private Button button1;
        private Label label1;
        private Label label2;
    }
}
