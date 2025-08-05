using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HashGen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.btnInfo.Click += new System.EventHandler(this.btnInfo_Click);

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cmbAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbAlgorithm.Items.Add("MD5");
            cmbAlgorithm.Items.Add("SHA1");
            cmbAlgorithm.Items.Add("SHA256");
            cmbAlgorithm.SelectedIndex = 0;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text;
            string algorithm = cmbAlgorithm.SelectedItem.ToString();
            txtHashResult.Text = ComputeHash(input, algorithm);
        }

        private void btnCompare_Click(object sender, EventArgs e)
        {
            string input1 = txtInput.Text;
            string input2 = txtCompare.Text;
            string algorithm = cmbAlgorithm.SelectedItem.ToString();

            string hash1 = ComputeHash(input1, algorithm);
            string hash2 = ComputeHash(input2, algorithm);

            lblResult.Text = hash1 == hash2 ? "✅ EŞLEŞTİ" : "❌ EŞLEŞMEDİ";
        }
        private string ComputeHash(string input, string algorithm)
        {
            HashAlgorithm hashAlg = null;

            switch (algorithm)
            {
                case "MD5":
                    hashAlg = MD5.Create();
                    break;
                case "SHA1":
                    hashAlg = SHA1.Create();
                    break;
                case "SHA256":
                    hashAlg = SHA256.Create();
                    break;
            }

            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = hashAlg.ComputeHash(inputBytes);

            // Hex formatına çevir
            StringBuilder sb = new StringBuilder();
            foreach (byte b in hashBytes)
                sb.Append(b.ToString("x2"));

            return sb.ToString();
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {
            string bilgi =
        "🔐 Hash Nedir?\n\n" +
        "Hash, bir veriyi (örneğin bir parolayı) sabit uzunlukta, geri döndürülemez bir biçimde özetleyen algoritmadır.\n\n" +
        "➡ Aynı veri her zaman aynı hash sonucunu üretir.\n" +
        "➡ Küçük bir değişiklik bile bambaşka bir hash oluşturur.\n" +
        "➡ Hash geri çözülemez.\n\n" +
        "💡 Nerede Kullanılır?\n" +
        "- Parola saklama\n" +
        "- Dosya bütünlüğü kontrolü\n" +
        "- Dijital imza\n" +
        "- Adli bilişim ve CTF yarışmaları\n\n";

            MessageBox.Show(bilgi, "Hash Nedir?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

