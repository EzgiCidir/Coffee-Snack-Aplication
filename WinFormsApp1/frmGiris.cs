using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class frmGiris : Form
    {

        public frmGiris()
        {
            InitializeComponent();
        }


        private void btnGiris_Click(object sender, EventArgs e)
        {
            cGenel gnl = new cGenel();
            cPersoneller p = new cPersoneller();
            bool result = p.personelEntryControl(txtSifre.Text, cGenel._personelId);

            if (result)
            {
                cPersonelHareketleri ch = new cPersonelHareketleri();
                ch.PersonelId = cGenel._personelId;
                ch.Islem = "Giriş yaptı";
                ch.Tarih = DateTime.Now;
                ch.PersonelActionSave(ch);


                this.Hide();
                FrmMenu menu = new FrmMenu();
                menu.Show();
            }
            else
            {
                MessageBox.Show("pardonnnnn Şifreniz Yanlış?", "Uyarı !!!!", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }



        private void frmGiris_Load_1(object sender, EventArgs e)
        {
            cPersoneller p = new cPersoneller();
            p.personelGetbyInfromation(cbKullanici);
        }

        private void cbKullanici_SelectedIndexChanged(object sender, EventArgs e)
        {
            cPersoneller p = (cPersoneller)cbKullanici.SelectedItem;
            cGenel._personelId = p.PersonelId;
            cGenel._gorevId = p.PersonelGorevId;
        }
        private void btnCıkıs_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Uyarı!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
