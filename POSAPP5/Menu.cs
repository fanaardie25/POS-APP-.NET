using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSAPP5
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            loadMenu();
        }

        private void loadMenu()
        {
            using (SqlConnection conn = new koneksi().GetConnection())
            {
                string query = @"SELECT MenuItems.MenuItemID,
		                        Categories.Name AS Category,
		                        MenuItems.Name,
		                        MenuItems.Price,
		                        MenuItems.Description
                        FROM MenuItems
                        JOIN Categories ON MenuItems.CategoryID = Categories.CategoryID
                        WHERE (@category IS NULL OR MenuItems.CategoryID = @category)
                        AND (@name IS NULL OR MenuItems.Name LIKE '%' + @name + '%')"
                        ;

                conn.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter(query,conn))
                {
                    if (inputcategory.SelectedIndex == -1)
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@category", DBNull.Value);
                    }
                    else
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@category", inputcategory.SelectedValue);
                    }

                    if (String.IsNullOrEmpty(inputName.Text))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@name", DBNull.Value);
                    }
                    else
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@name", inputName.Text);
                    }

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;


                }
            }
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hovSedhepDatabaseDataSet1.Categories' table. You can move, or remove it, as needed.
            this.categoriesTableAdapter.Fill(this.hovSedhepDatabaseDataSet1.Categories);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            loadMenu();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            History hs = new History();
            hs.Show(this);
            this.Hide();
        }
    }
}
