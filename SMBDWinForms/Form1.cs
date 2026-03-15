using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace SMBDWinForms
{
    public partial class Form1 : Form
    {
        static string sqlServerConnection =
        "Server=localhost,1435;Database=LibraryDB;User Id=sa;Password=SqlServer2024!;TrustServerCertificate=True";

        static string mariaConnection =
        "Server=localhost;Port=3308;Database=LibraryDB;Uid=root;Pwd=Root123!;";

        public Form1()
        {
            InitializeComponent();

            LoadDatabases();
            LoadTables();
        }

        private void LoadDatabases()
        {
            cbxSearchDB.Items.Add("SQLServer");
            cbxSearchDB.Items.Add("MariaDB");
        }

        private void LoadTables()
        {
            cbxSearchTable.Items.Add("User");
            cbxSearchTable.Items.Add("Category");
            cbxSearchTable.Items.Add("Book");
            cbxSearchTable.Items.Add("Loan");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string database = cbxSearchDB.SelectedItem?.ToString();
            string table = cbxSearchTable.SelectedItem?.ToString();

            if (database == null || table == null)
            {
                MessageBox.Show("Please select database and table");
                return;
            }

            if (database == "SQLServer")
            {
                LoadSqlServerData(table);
            }
            else if (database == "MariaDB")
            {
                LoadMariaDBData(table);
            }
        }

        private void LoadSqlServerData(string table)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                {
                    conn.Open();

                    string query = $"SELECT * FROM [{table}]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dgvData.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Server Error: " + ex.Message);
            }
        }

        private void LoadMariaDBData(string table)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(mariaConnection))
                {
                    conn.Open();

                    string query = $"SELECT * FROM `{table}`";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dgvData.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("MariaDB Error: " + ex.Message);
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            FrmCreate createForm = new FrmCreate();
            this.Hide();
            createForm.Show();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            FrmUpdate updateForm = new FrmUpdate();
            this.Hide();
            updateForm.Show();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cbxSearchDB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxSearchTable_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            string database = cbxSearchDB.SelectedItem?.ToString();
            string table = cbxSearchTable.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(database) || string.IsNullOrEmpty(table))
            {
                MessageBox.Show("Select a database and a table.");
                return;
            }

            DataTable dt = new DataTable();

            try
            {
                if (database == "SQLServer")
                {
                    using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                    {
                        conn.Open();

                        string query = $"SELECT * FROM [{table}]";

                        SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                        adapter.Fill(dt);
                    }
                }
                else if (database == "MariaDB")
                {
                    using (MySqlConnection conn = new MySqlConnection(mariaConnection))
                    {
                        conn.Open();

                        string query = $"SELECT * FROM `{table}`";

                        MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                        adapter.Fill(dt);
                    }
                }

                dgvData.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}