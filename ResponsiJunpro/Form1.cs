using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using System.Windows.Forms;
using System.Net.NetworkInformation;

namespace ResponsiJunpro
{
    Form2 f2 = new Form2(this);
    f2.show();
    public partial class Form1 : Form
    {
        string connstring = "Host=localhost;Port=5432;Username=postgres;Password=usti;Database=responsi";
        NpgsqlConnection conn = new NpgsqlConnection(connstring);

        public DataTable dt;
        public IcmpV4Statistics NpgsqlCommand;
        private string sql = null;
        private DataGridView row;

        public Form1()
        {
            InitializeComponent();
            conn = new NpgsqlConnection(connstring);
        }

        //INSERT
        public void btnLoad_Click(object sender, EventArgs e)
        {
            conn.Open();
            dgvData.DataSource = null;
            string sql = "select * from st_select()";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            DataTable dt = new DataTable();
            NpgsqlDataReader dr = cmd.ExecuteReader();
            dt.Load(dr);
            dgvData.DataSource = dt;
            conn.Close();
        }

        //CREATE
        public void btnInsert_Click(object sender, EventArgs e)
        {
            sql = @"INSERT INTO proyek(nama_dev, status_kontrak, fitur_selesai, jumlah_bug) VALUES(_nama, _status, _fitur, _jumlah_bug)";
            cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("_nama", txtNama.Text);
            cmd.Parameters.AddWithValue("_status", txtStatus.Text);
            cmd.Parameters.AddWithValue("_fitur", txtFitur.Text);
            cmd.Parameters.AddWithValue("_jumlah_bug", txtBug.Text);
            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Data berhasil ditambahkan.");
                LoadData();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Gagal menambahkan data.");
            }
        }

        //CELL CLICK
        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                row = dgvData.Rows[e.RowIndex];
                txtIdProyek.Text = row.Cells["id_proyek"].Value.ToString();
                txtNama.Text = row.Cells["nama_dev"].Value.ToString();
                txtStatus.Text = row.Cells["status_kontrak"].Value.ToString();
                txtFitur.Text = row.Cells["fitur_selesai"].Value.ToString();
                txtBug.Text = row.Cells["jumlah_bug"].Value.ToString();
            }
        }

        //UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (row == null)
            {
                MessageBox.Show("Pilih baris data yang ingin diperbarui.");
                return;
            }
            sql = @"UPDATE proyek SET nama_dev=_nama_dev, status_kontrak=_status_kontrak, fitur_selesai=_fitur_selesai, jumlah_bug=_jumlah_bug WHERE id_proyek=_id_proyek";
            cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("_nama_dev", txtNama.Text);
            cmd.Parameters.AddWithValue("_status_kontrak", txtStatus.Text);
            cmd.Parameters.AddWithValue("_fitur_selesai", txtFitur.Text);
            cmd.Parameters.AddWithValue("_jumlah_bug", txtBug.Text);
            cmd.Parameters.AddWithValue("_id_proyek", Convert.ToInt32(txtIdProyek.Text));
            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Data berhasil diperbarui.");
                LoadData();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Gagal memperbarui data.");
            }
        }

        //DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (row == null)
            {
                MessageBox.Show("Pilih baris data yang ingin dihapus.");
                return;
            }
            sql = @"DELETE FROM proyek WHERE id_proyek=_id_proyek";
            cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("_id_proyek", row.Cells["id_proyek"].Value.ToString());
            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Data berhasil dihapus.");
                LoadData();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Gagal menghapus data.");
            }
        }
    }
}
