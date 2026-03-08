namespace WinFormsApp1
{
    partial class frmLock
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLock));
            btnCikis = new Button();
            btnGeridon = new Button();
            SuspendLayout();
            // 
            // btnCikis
            // 
            btnCikis.BackgroundImage = (Image)resources.GetObject("btnCikis.BackgroundImage");
            btnCikis.BackgroundImageLayout = ImageLayout.Stretch;
            btnCikis.FlatStyle = FlatStyle.Popup;
            btnCikis.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnCikis.Location = new Point(12, 399);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(45, 39);
            btnCikis.TabIndex = 1;
            btnCikis.UseVisualStyleBackColor = true;
            // 
            // btnGeridon
            // 
            btnGeridon.BackgroundImage = (Image)resources.GetObject("btnGeridon.BackgroundImage");
            btnGeridon.BackgroundImageLayout = ImageLayout.Stretch;
            btnGeridon.FlatStyle = FlatStyle.Popup;
            btnGeridon.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeridon.Location = new Point(63, 399);
            btnGeridon.Name = "btnGeridon";
            btnGeridon.Size = new Size(45, 39);
            btnGeridon.TabIndex = 2;
            btnGeridon.UseVisualStyleBackColor = true;
            // 
            // frmLock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCikis);
            Controls.Add(btnGeridon);
            Name = "frmLock";
            Text = "frmLock";
            ResumeLayout(false);
        }

        #endregion

        private Button btnCikis;
        private Button btnGeridon;
    }
}