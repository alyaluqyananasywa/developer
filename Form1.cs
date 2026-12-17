using Npgsql;
using System.Data;
using System.Net.Sockets;


namespace developer
{
    public partial class Form1 : Form
    {
        string connectionString = "Host=localhost;Username=postgres;Password=informatika;Database=responsi";
        public Form1()
        {
            InitializeComponent();

        }
        void loadData()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand("SELECT * FROM proyek1", conn);
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dataGridView1.DataSource = dt;
            }
        }

        void Eksekusi(string sql, NpgsqlParameter[] p)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.Parameters.AddRange(p);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Berhasil");
                    Load.Data();
                    Bersihkan();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
        }

        void Bersihkan()
        {
            txtId.Clear();
            txtClient.Clear();
            txtNama.Clear();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Eksekusi("DELETE FROM proyek1 WHERE id = @id", new NpgsqlParameter[]
            {
                new NpgsqlParameter("@id", txtId.Text)
            });
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            Eksekusi("INSERT INTO proyek1 (id, nama, client) VALUES (@id_proyek, @nama_proyek, @client)", new NpgsqlParameter[]
            {
                new NpgsqlParameter("@id_proyek", txtId.Text),
                new NpgsqlParameter("@nama_proyek", txtClient.Text),
                new NpgsqlParameter("@client", txtClient.Text)
            });
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if le.RwIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtId.Text = row.Cells["id"].Value.ToString();
                txtNama.Text = row.Cells["nama"].Value.ToString();
                txtClient.Text = row.Cells["client"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Eksekusi("UPDATE proyek1 SET nama = @nama_proyek, client = @client WHERE id = @id_proyek", new NpgsqlParameter[]
            {
                new NpgsqlParameter("@id_proyek", txtId.Text),
                new NpgsqlParameter("@nama_proyek", txtClient.Text),
                new NpgsqlParameter("@client", txtClient.Text)
            });
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtClient_TextChanged(object sender, EventArgs e)
        {

        }
        Akun Akun1 = new Akun();
        try{
            Akun1.Budget = 8000000;
            Akun1.TampilkanBudget();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        } 
    }
}
