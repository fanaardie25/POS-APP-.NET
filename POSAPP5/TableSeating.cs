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


    public partial class TableSeating : Form
    {
        int TableID;
        int EmployeeId = 0;
        int TransactionsId = 0;
        public TableSeating(int tableid)
        {
            InitializeComponent();
            TableID = tableid;
            getTransaction();
        }

        private void getTransaction()
        {
            using (SqlConnection conn = new koneksi().GetConnection())
            {
                string query = @"SELECT Transactions.TransactionID,
		                        Transactions.CustomerName,
		                        Orders.EmployeeID
                        FROM Transactions
                        JOIN Orders ON Transactions.TransactionID = Orders.TransactionID
                        WHERE Transactions.TableID = @id
                        AND Transactions.Status = 'Ongoing'";
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@id", TableID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            EmployeeId = Convert.ToInt32(reader["EmployeeID"]);
                            inputName.Text = reader["CustomerName"].ToString();
                            TransactionsId = Convert.ToInt32(reader["TransactionID"]);
                        }
                    }
                }
            }
        }

        private void TableSeating_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hovSedhepDatabaseDataSet.Employees' table. You can move, or remove it, as needed.
            this.employeesTableAdapter.Fill(this.hovSedhepDatabaseDataSet.Employees);
            try
            {
                this.employeesTableAdapter.FillById(this.hovSedhepDatabaseDataSet.Employees, ((int)EmployeeId));
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void fillByIdToolStripButton_Click(object sender, EventArgs e)
        {
            

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new koneksi().GetConnection())
            {
                string query = @"UPDATE Transactions SET Status = 'Completed' WHERE TransactionID = @id";
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@id", TransactionsId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("succes update status");
                    this.Close();
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new koneksi().GetConnection())
            {
                string query = @"UPDATE Transactions SET Status = 'Cancelled' WHERE TransactionID = @id";
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", TransactionsId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("succes update status");
                    this.Close();
                }
            }
        }
    }
}
