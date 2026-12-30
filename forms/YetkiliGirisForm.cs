using System;
using System.Windows.Forms;

namespace KYKcamasirhane
{
    public partial class YetkiliGirisForm : Form
    {
        // Sabit yetkili şifresi (kolayca değiştirilebilir)
        public const string YetkiliSifre = "1234";

        public YetkiliGirisForm()
        {
            InitializeComponent();
        }

        private void YetkiliGirisForm_Load(object sender, EventArgs e)
        {
            lblSifreBilgi.Text = $"Varsayılan Yetkili Şifresi: {YetkiliSifre}";
            txtSifre.Focus();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (txtSifre.Text == YetkiliSifre)
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            MessageBox.Show("Hatalı yetkili şifresi!", "Yetkisiz Erişim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
