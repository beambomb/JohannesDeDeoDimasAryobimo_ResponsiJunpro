using Npgsql;
using System.Data;


namespace junpro_responsi1
{
    public partial class Form1 : Form
    {
        private int selectedId = -1;
        public Form1() => InitializeComponent();
        private void form1_load(object sender, EventArgs e)
        {
            dgvData.AllowUserToAddRows = false;
            cbStatus.Items.AddRange(new string[] { "Freelance", "Fulltime" });
            cbStatus.SelectedIndex = 0;
            LoadProyek();
            LoadData();
        }
        private void LoadData()
        {
            dgvData.DataSource = DatabaseHelper.ExecuteQuery(
                "select d.id_dev, d.nama_dev, d.status_kontrak, d.fitur_selesai, d.jumlah_bug, p.nama_proyek from developer d left join proyek p on d.id_proyek = p.ide_proyek order by d.id_dev"
                );
        }
        private void LoadProyek()
        {
            cbProyek.DataSource = DatabaseHelper.ExecuteQuery(
                "select d.id_dev, d.nama_dev, d.status_kontrak, d.fitur_selesai, d.jumlah_bug, p.nama_proyek, d.id_proyek from developer d left join proyek p on d.id_proyek = p.id_proyek order by d.id_dev"
                );
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "select hitung_total_developer()"
                );
            this.Text = $"Tracker Developer(Total:{dt.Rows[0][0]}";
        }
        private Developer BuatObjekDeveloper()
        {
            Developer dev = cbStatus.Text == "Freelance" ? new FreelanceDeveloper() : new KartapDeveloper();
            dev.NamaDev = tbNama.Text;
            dev.FiturSelesai = int.TryParse(tbFitur.Text, out int f) ? f : 0;
            dev.JumlahBug = int.TryParse(tbBug.Text, out int b) ? b : 0;
            dev.IdProyek = Convert.ToInt32(cbProyek.SelectedValue);
            return dev;
        }
        private void ClearInput()
        {
            tbNama.Clear(); tbFitur.Clear(); tbBug.Clear(); selectedId = -1;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            Developer dev = BuatObjekDeveloper();
            DatabaseHelper.ExecuteNonquery(
                @"insert into developer(nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek) values(@nama, @status, @fitur, @bug, @proyek)",
                new NpgsqlParameter("@nama", dev.NamaDev),
                new NpgsqlParameter("@status", dev.GetStatusKontrak()),
                new NpgsqlParameter("@fitur", dev.FiturSelesai),
                new NpgsqlParameter("@bug", dev.JumlahBug),
                new NpgsqlParameter("@proyek", dev.IdProyek)
            );
            MessageBox.Show("Data berhasil ditambahkan"); LoadData(); ClearInput();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvData.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["id_dev"].Value);
                tbNama.Text = row.Cells["nama_dev"].Value.ToString();
                cbStatus.Text = row.Cells["status_kontrak"].Value.ToString();
                tbFitur.Text = row.Cells["fitur_selesai"].Value.ToString();
                tbBug.Text = row.Cells["jumlah_bug"].Value.ToString();
                cbProyek.SelectedValue = Convert.ToInt32(row.Cells["id_proyek"].Value);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId < 0) { MessageBox.Show("Pilih data yang akan diubah"); return; }
            Developer dev = BuatObjekDeveloper();
            DatabaseHelper.ExecuteNonquery(
                @"update developer set nama_dev=@nama, status_kontrak=@status, fitur_selesai=@fitur, jumlah_bug=@bug, id_proyek=@proyek where id_dev=@id",
                new NpgsqlParameter("@nama", dev.NamaDev),
                new NpgsqlParameter("@status", dev.GetStatusKontrak()),
                new NpgsqlParameter("@fitur", dev.FiturSelesai),
                new NpgsqlParameter("@bug", dev.JumlahBug),
                new NpgsqlParameter("@proyek", dev.IdProyek),
                new NpgsqlParameter("@id", selectedId)
            );
            MessageBox.Show("Data berhasil diubah"); LoadData(); ClearInput();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId < 0) { MessageBox.Show("Pilih data yang akan dihapus"); return; }
            DatabaseHelper.ExecuteNonquery(
                @"delete from developer where id_dev=@id",
                new NpgsqlParameter("@id", selectedId)
            );
            MessageBox.Show("Data berhasil dihapus"); LoadData(); ClearInput();
        }

    }
}
