using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || !maskedTextBox1.MaskCompleted)
            {
                MessageBox.Show("Lütfen tüm alanları eksiksiz doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                if (satir.IsNewRow) continue;

                // Telefon numarası sütunu (2. index) ile girilen numara eşleşiyor mu?
                if (satir.Cells[2].Value != null && satir.Cells[2].Value.ToString() == maskedTextBox1.Text)
                {
                    MessageBox.Show("Bu telefon numara zaten rehberde kayıtlı!", "Tekrar Eden Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; 
                }
            }

            {
                dataGridView1.Rows.Add(textBox1.Text, textBox2.Text, maskedTextBox1.Text, richTextBox1.Text, richTextBox2.Text, comboBox1.Text);

                textBox1.Clear();
                textBox2.Clear();
                maskedTextBox1.Clear();
                richTextBox1.Clear();
                richTextBox2.Clear();
                comboBox1.SelectedIndex = -1;

                textBox1.Focus();
                KisiSayisiniGuncelle();
                dataGridView1.ClearSelection();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Lütfen silmek için listeden bir kişi seçin.");
            }
            
            KisiSayisiniGuncelle();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0 && !dataGridView1.SelectedRows[0].IsNewRow)
            {
                DataGridViewRow satir = dataGridView1.SelectedRows[0];
                string seciliKisi = satir.Cells[0].Value + " " + satir.Cells[1].Value;

                
                DialogResult onay = MessageBox.Show($"{seciliKisi} adlı kişinin bilgilerini güncellemek istiyor musunuz?", "Güncelleme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {


                    if (!string.IsNullOrWhiteSpace(textBox1.Text))
                        satir.Cells[0].Value = textBox1.Text;

                    if (!string.IsNullOrWhiteSpace(textBox2.Text))
                        satir.Cells[1].Value = textBox2.Text;

                    if (maskedTextBox1.MaskCompleted)
                        satir.Cells[2].Value = maskedTextBox1.Text;

                    if (!string.IsNullOrWhiteSpace(richTextBox1.Text))
                        satir.Cells[3].Value = richTextBox1.Text;

                    if (!string.IsNullOrWhiteSpace(richTextBox2.Text))
                        satir.Cells[4].Value = richTextBox2.Text;

                    if (!string.IsNullOrWhiteSpace(comboBox1.Text))
                        satir.Cells[5].Value = comboBox1.Text;

                    textBox1.Clear();
                    textBox2.Clear();
                    maskedTextBox1.Clear();
                    richTextBox1.Clear();
                    richTextBox2.Clear();
                    comboBox1.SelectedIndex = -1;
                    dataGridView1.ClearSelection();
                }
            }
            else
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir kişi seçin.");
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value?.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value?.ToString();
                maskedTextBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value?.ToString();
                richTextBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value?.ToString();
                richTextBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value?.ToString();
                comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value?.ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Tüm rehber verileri silinecek. Emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (cevap == DialogResult.Yes)
            {
                dataGridView1.Rows.Clear();
                textBox1.Clear();
                textBox2.Clear();
                maskedTextBox1.Clear();
                richTextBox1.Clear();
                richTextBox2.Clear();
                comboBox1.SelectedIndex = -1;
            }
            
            KisiSayisiniGuncelle();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string aranan = textBox3.Text.ToLower();

            // Tablodaki her bir satırı kontrol eder
            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                // Boş satırları (yeni satır alanı vb.) atlamak için
                if (satir.IsNewRow) continue;

                bool bulundu = false;

                // Satırdaki tüm hücreleri tarar (Ad, Soyad, Telefon)
                foreach (DataGridViewCell hucre in satir.Cells)
                {
                    if (hucre.Value != null && hucre.Value.ToString().ToLower().Contains(aranan))
                    {
                        bulundu = true;
                        break;
                    }
                }

                satir.Visible = bulundu;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            dataGridView1.Sort(dataGridView1.Columns[0], System.ComponentModel.ListSortDirection.Ascending);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            dataGridView1.Sort(dataGridView1.Columns[0], System.ComponentModel.ListSortDirection.Descending);
        }
        
        private void KisiSayisiniGuncelle()
        {
            int sayi = dataGridView1.Rows.Count;

            if (dataGridView1.AllowUserToAddRows && sayi > 0)
            {
                sayi--;
            }

            label6.Text = "Kayıtlı Kişiler: " + sayi;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
