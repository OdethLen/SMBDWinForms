using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace SMBDWinForms
{
    public partial class FrmUpdate : Form
    {

        static string sqlServerConnection =
        "Server=localhost,1435;Database=LibraryDB;User Id=sa;Password=SqlServer2024!;TrustServerCertificate=True";

        static string mariaConnection =
        "Server=localhost;Port=3308;Database=LibraryDB;Uid=root;Pwd=Root123!;";

        int selectedId = -1;

        public FrmUpdate()
        {
            InitializeComponent();
            cbxSearchDB.Items.Clear();
            cbxSearchDB.Items.Add("SQLServer");
            cbxSearchDB.Items.Add("MariaDB");

            cbxSearchDB.SelectedIndex = 0; // opcional: selecciona el primero
        }



        // =========================
        // BOTON SEARCH
        // =========================

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string db = cbxSearchDB.SelectedItem?.ToString();

            if (db == null)
            {
                MessageBox.Show("Select a database first.");
                return;
            }

            DataTable dt = new DataTable();

            try
            {
                if (db == "SQLServer")
                {
                    using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                    {
                        conn.Open();

                        string query = "SELECT * FROM Book";

                        SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                        adapter.Fill(dt);
                    }
                }
                else
                {
                    using (MySqlConnection conn = new MySqlConnection(mariaConnection))
                    {
                        conn.Open();

                        string query = "SELECT * FROM Book";

                        MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                        adapter.Fill(dt);
                    }
                }

                dgvData.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =========================
        // CLICK EN DATA GRID VIEW
        // =========================

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvData.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["id"].Value);

                txtTitle.Text = row.Cells["title"].Value.ToString();
                txtAuthor.Text = row.Cells["author"].Value.ToString();
                txtISBN.Text = row.Cells["isbn"].Value.ToString();
                txtPublisher.Text = row.Cells["publisher"].Value.ToString();
            }
        }

        // =========================
        // BOTON SAVE (UPDATE)
        // =========================

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Select a record first.");
                return;
            }

            string db = cbxSearchDB.SelectedItem?.ToString();

            string title = txtTitle.Text;
            string author = txtAuthor.Text;
            string isbn = txtISBN.Text;
            string publisher = txtPublisher.Text;

            try
            {
                if (db == "SQLServer")
                {
                    using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                    {
                        conn.Open();

                        string query = @"UPDATE Book 
                        SET title=@title,
                            author=@author,
                            isbn=@isbn,
                            publisher=@publisher
                        WHERE id=@id";

                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@author", author);
                        cmd.Parameters.AddWithValue("@isbn", isbn);
                        cmd.Parameters.AddWithValue("@publisher", publisher);
                        cmd.Parameters.AddWithValue("@id", selectedId);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Record updated successfully in SQL Server.");
                }
                else
                {
                    using (MySqlConnection conn = new MySqlConnection(mariaConnection))
                    {
                        conn.Open();

                        string query = @"UPDATE Book 
                        SET title=@title,
                            author=@author,
                            isbn=@isbn,
                            publisher=@publisher
                        WHERE id=@id";

                        MySqlCommand cmd = new MySqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@author", author);
                        cmd.Parameters.AddWithValue("@isbn", isbn);
                        cmd.Parameters.AddWithValue("@publisher", publisher);
                        cmd.Parameters.AddWithValue("@id", selectedId);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Record updated successfully in MariaDB.");
                }

                ClearFields();
                btnSearch_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =========================
        // LIMPIAR CAMPOS
        // =========================

        private void ClearFields()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtISBN.Clear();
            txtPublisher.Clear();

            selectedId = -1;
        }

        // =========================
        // EVENTOS VACIOS
        // =========================

        private void cbxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCategories();
        }


        private void LoadCategories()
        {
            string db = cbxSearchDB.SelectedItem?.ToString();

            if (db == null)
                return;

            DataTable dt = new DataTable();

            try
            {
                if (db == "SQLServer")
                {
                    using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                    {
                        conn.Open();

                        string query = "SELECT id, name FROM Category";

                        SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                        adapter.Fill(dt);
                    }
                }
                else
                {
                    using (MySqlConnection conn = new MySqlConnection(mariaConnection))
                    {
                        conn.Open();

                        string query = "SELECT id, name FROM Category";

                        MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                        adapter.Fill(dt);
                    }
                }

                cbxCategory.DataSource = dt;
                cbxCategory.DisplayMember = "name"; // lo que ve el usuario
                cbxCategory.ValueMember = "id";     // lo que se guarda en la BD
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtISBN_TextChanged(object sender, EventArgs e) { }

        private void txtAuthor_TextChanged(object sender, EventArgs e) { }

        private void txtTitle_TextChanged(object sender, EventArgs e) { }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Select a record first.");
                return;
            }

            string db = cbxSearchDB.SelectedItem?.ToString();

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                if (db == "SQLServer")
                {
                    using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                    {
                        conn.Open();

                        string query = "DELETE FROM Book WHERE id=@id";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", selectedId);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Record deleted successfully from SQL Server.");
                }
                else
                {
                    using (MySqlConnection conn = new MySqlConnection(mariaConnection))
                    {
                        conn.Open();

                        string query = "DELETE FROM Book WHERE id=@id";

                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", selectedId);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Record deleted successfully from MariaDB.");
                }

                // limpiar campos
                ClearFields();

                // recargar tabla
                btnSearch_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
