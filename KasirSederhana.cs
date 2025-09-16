namespace KasirSederhana
{
    public partial class KasirSederhana : Form
    {
        //daftar makanan
        private Dictionary<string, int> hargaMakanan = new Dictionary<string, int>
        {
            { "Ayam Merah", 15000 },
            { "Nasi Goreng", 12000 },
            { "Nasi Goreng Seafood", 15000 },
            { "Nasi Goreng Spesial", 20000 }
        };

        //daftar minuman
        private Dictionary<string, int> hargaMinuman = new Dictionary<string, int>
        {
            { "Es Teh", 6000 },
            { "Es Teh Lemon", 8000 },
            { "Es Jeruk", 7000 },
            { "Air Mineral", 5000 }
        };

        //total harga
        private int totalHarga = 0;

        public KasirSederhana()
        {
            InitializeComponent();
            cbmakanan.Items.AddRange(new object[] {
                "Ayam Merah",
                "Nasi Goreng",
                "Nasi Goreng Seafood",
                "Nasi Goreng Spesial"
            });

            cbminuman.Items.AddRange(new object[] {
                "Es Teh",
                "Es Teh Lemon",
                "Es Jeruk",
                "Air Mineral"
            });

            cbmakanan.SelectedIndex = 0;
            cbminuman.SelectedIndex = 0;

            // NumericUpDown
            nudmkn.Minimum = 1;
            nudmkn.Maximum = 100;
            nudmkn.Value = 1;

            nudmnm.Minimum = 1;
            nudmnm.Maximum = 100;
            nudmnm.Value = 1;


            // event supaya total update otomatis
            nudmkn.ValueChanged += (s, e) => HitungTotal();
            nudmnm.ValueChanged += (s, e) => HitungTotal();
        }

        private void HitungTotal()
        {
            if (cbmakanan.SelectedItem != null && cbminuman.SelectedItem != null)
            {
                string makananDipilih = cbmakanan.SelectedItem.ToString();
                string minumanDipilih = cbminuman.SelectedItem.ToString();

                int hargamkn = hargaMakanan[makananDipilih];
                int hargamnm = hargaMinuman[minumanDipilih];

                // Ambil jumlah dari numeric updown
                int jumlahMkn = (int)nudmkn.Value;
                int jumlahMnm = (int)nudmnm.Value;

                // Update harga di groupbox 2
                txthargamkn.Text = (hargamkn * jumlahMkn).ToString();
                txthargamnm.Text = (hargamnm * jumlahMnm).ToString();

                int total = (hargamkn * jumlahMkn) + (hargamnm * jumlahMnm);

                txttotal.Text = total.ToString();
            }
        }

        private void cbmakanan_SelectedIndexChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void cbminuman_SelectedIndexChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void nudmkn_ValueChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void nudmnm_ValueChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtnamakasir.Clear();
            cbmakanan.SelectedIndex = 0;
            cbminuman.SelectedIndex = 0;
            txthargamkn.Clear();
            txthargamnm.Clear();
            nudmkn.Value = 1;
            nudmnm.Value = 1;
            txttotal.Clear();
            txtbayar.Clear();
            txtkembali.Clear();
        }

        private void btnproses_Click(object sender, EventArgs e)
        {
            string namaKasir, makanan, minuman;

            namaKasir = txtnamakasir.Text;
            makanan = cbmakanan.SelectedItem.ToString();
            minuman = cbminuman.SelectedItem.ToString();

            int hargamkn = hargaMakanan[makanan];
            int hargamnm = hargaMinuman[minuman];

            int jumlahMkn = (int)nudmkn.Value;
            int jumlahMnm = (int)nudmnm.Value;

            int subtotalMakanan = hargamkn * jumlahMkn;
            int subtotalMinuman = hargamnm * jumlahMnm;
            int total = subtotalMakanan + subtotalMinuman;

            int bayar = 0;
            int.TryParse(txtbayar.Text, out bayar);
            int kembali = bayar - total;

            txtkembali.Text = kembali.ToString();

            MessageBox.Show(
               "NOTA PEMBELIAN \n" +
               "====================\n" +
               "Nama Kasir\t: " + namaKasir + "\n" +
               makanan + " x" + jumlahMkn + "\t: " + subtotalMakanan + "\n" +
               minuman + " x" + jumlahMnm + "\t: " + subtotalMinuman + "\n" +
               "====================\n" +
               "Total\t\t: " + total + "\n" +
               "Bayar\t\t: " + bayar + "\n" +
               "Kembali\t\t: " + kembali + "\n"
               );
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void KasirSederhana_Load(object sender, EventArgs e)
        {

        }

        private void txtbayar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
