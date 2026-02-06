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
    public partial class History : Form
    {
        public History()
        {
            InitializeComponent();
            loadAll();
        }

        private void History_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hovSedhepDatabaseDataSet2.RestaurantTables' table. You can move, or remove it, as needed.
            this.restaurantTablesTableAdapter.Fill(this.hovSedhepDatabaseDataSet2.RestaurantTables);

        }

        private void loadAll()
        {
            loadTransactions();
            loadOrder();
            loadOrderDetails();
        }

        private void loadTransactions()
        {
            using (SqlConnection conn = new koneksi().GetConnection())
            {
                string query = @"SELECT Transactions.TransactionID,
		                        RestaurantTables.Name,
		                        Transactions.CustomerName,
		                        Transactions.TransactionDate,
		                        SUM(OrderDetails.Price * OrderDetails.Quantity) AS TotalPrice
                        FROM Transactions
                        JOIN RestaurantTables ON Transactions.TableID = RestaurantTables.TableID
                        JOIN Orders ON Transactions.TransactionID = Orders.TransactionID
                        JOIN OrderDetails ON Orders.OrderID = OrderDetails.OrderDetailID
                        WHERE (@tableId IS NULL OR Transactions.TableID = @tableId)
                        GROUP BY
                        Transactions.TransactionID,
                        RestaurantTables.Name,
                        Transactions.CustomerName,
                        Transactions.TransactionDate";

                conn.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter(query,conn))
                {
                    if (inputTable.SelectedIndex == -1)
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@tableId", DBNull.Value);
                    }
                    else
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@tableId", inputTable.SelectedValue);
                    }

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void loadOrder()
        {
            using (SqlConnection conn  = new koneksi().GetConnection())
            {
                string query = @"SELECT o.TransactionID,
		                        o.OrderID,
		                        o.OrderTime,
		                        e.Name,
		                        COUNT(od.OrderID) AS NumberOfItemOrdered
                        FROM Orders o
                        JOIN Employees e ON o.EmployeeID = e.EmployeeID
                        JOIN OrderDetails od ON o.OrderID = od.OrderID
                        JOIN Transactions t ON o.TransactionID = t.TransactionID
                        WHERE (@tableId IS NULL OR t.TableID = @tableId)
                        GROUP BY
                        o.TransactionID,
                        o.OrderID,
                        o.OrderTime,
                        e.Name";

                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query,conn))
                {
                    if (inputTable.SelectedIndex == -1)
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@tableId", DBNull.Value);
                    }
                    else
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@tableId", inputTable.SelectedValue);
                    }

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView2.DataSource = dt;
                }
            }
        }

        private void loadOrderDetails()
        {
            using (SqlConnection conn  = new koneksi().GetConnection())
            {
                string query = @"SELECT OrderDetails.OrderID,
		                    OrderDetails.OrderDetailID,
		                    MenuItems.Name,
		                    OrderDetails.Quantity,
		                    OrderDetails.Price
                    FROM OrderDetails
                    JOIN MenuItems ON OrderDetails.MenuItemID = MenuItems.MenuItemID
                    JOIN Orders ON OrderDetails.OrderID = Orders.OrderID
                    JOIN Transactions ON Orders.TransactionID = Transactions.TransactionID
                    WHERE (@tableId IS NULL OR Transactions.TableID = @tableId)
";

                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query,conn))
                {
                    if (inputTable.SelectedIndex == -1)
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@tableId", DBNull.Value);
                    }
                    else
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@tableId", inputTable.SelectedValue);
                    }

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView3.DataSource = dt;
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            loadAll();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            History hs = new History();
            hs.Show();
            this.Hide();
        }
    }
}
