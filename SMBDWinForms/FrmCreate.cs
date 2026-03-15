using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SMBDWinForms
{
    public partial class FrmCreate : Form
    {

        static string sqlServerConnection =
            "Server=localhost,1435;Database=LibraryDB;User Id=sa;Password=SqlServer2024!;TrustServerCertificate=True";

        static string mariaConnection =
        "Server=localhost;Port=3308;Database=LibraryDB;Uid=root;Pwd=Root123!;"; 
        public FrmCreate()
        {
            InitializeComponent();
            
        }

        private void FrmCreate_Load(object sender, EventArgs e)
        {
        
            cbxSearchDB.Items.Add("SQLServer");
            cbxSearchDB.Items.Add("MariaDB");
        
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtPublisher_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtISBN_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAuthor_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string db = cbxSearchDB.SelectedItem.ToString();

            string title = txtTitle.Text;
            string author = txtAuthor.Text;
            string isbn = txtISBN.Text;
            string publisher = txtPublisher.Text;

            int categoryId = ((ComboItem)cbxCategory.SelectedItem).Id;

            try
            {
                if (db == "SQLServer")
                {
                    using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                    {
                        conn.Open();

                        string query = @"INSERT INTO Book 
                (title, author, isbn, publisher, idCategory)
                VALUES (@title,@author,@isbn,@publisher,@category)";

                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@author", author);
                        cmd.Parameters.AddWithValue("@isbn", isbn);
                        cmd.Parameters.AddWithValue("@publisher", publisher);
                        cmd.Parameters.AddWithValue("@category", categoryId);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Book saved successfully in SQL Server.");
                }
                else
                {
                    using (MySqlConnection conn = new MySqlConnection(mariaConnection))
                    {
                        conn.Open();

                        string query = @"INSERT INTO Book 
                (title, author, isbn, publisher, idCategory)
                VALUES (@title,@author,@isbn,@publisher,@category)";

                        MySqlCommand cmd = new MySqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@author", author);
                        cmd.Parameters.AddWithValue("@isbn", isbn);
                        cmd.Parameters.AddWithValue("@publisher", publisher);
                        cmd.Parameters.AddWithValue("@category", categoryId);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Book saved successfully in MariaDB.");
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void ClearFields()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtISBN.Clear();
            txtPublisher.Clear();
            cbxCategory.SelectedIndex = -1;
        }

        private void cbxSearchDB_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbxCategory.Items.Clear();

            string db = cbxSearchDB.SelectedItem.ToString();

            try
            {
                if (db == "SQLServer")
                {
                    using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                    {
                        conn.Open();

                        string query = "SELECT id, name FROM Category";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            cbxCategory.Items.Add(new ComboItem
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1)
                            });
                        }
                    }
                }
                else
                {
                    using (MySqlConnection conn = new MySqlConnection(mariaConnection))
                    {
                        conn.Open();

                        string query = "SELECT id, name FROM Category";

                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        MySqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            cbxCategory.Items.Add(new ComboItem
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1)
                            });
                        }
                    }
                }

                cbxCategory.DisplayMember = "Name";
                cbxCategory.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
