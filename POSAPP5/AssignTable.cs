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
    public partial class AssignTable : Form
    {
        int TableId;
        int capacity;
        public AssignTable(int TableId)
        {
            InitializeComponent();
            this.TableId = TableId;
            getCapcity();
        }

        private void getCapcity()
        {
            using (SqlConnection conn = new koneksi().GetConnection())
            {
                string query = @"SELECT Capacity FROM RestaurantTables WHERE TableID = @id";

                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@id", TableId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            capacity = Convert.ToInt32(reader["Capacity"]);
                        }
                    }
                }
            }
        }

        private void InsertTable()
        {
            using (SqlConnection conn = new koneksi().GetConnection())
            {
                string insertTransaction = @"INSERT INTO Transactions (TableID,CustomerName,Status) VALUES (@TID,@CN,@Status); SELECT SCOPE_IDENTITY()";
                conn.Open();
                int TransactionId = 0;
                using (SqlCommand cmd = new SqlCommand(insertTransaction, conn))
                {
                    cmd.Parameters.AddWithValue("@TID", TableId);
                    cmd.Parameters.AddWithValue("@CN", inputName.Text);
                    cmd.Parameters.AddWithValue("@Status", "Ongoing");

                    TransactionId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                string insertorder = @"INSERT INTO Orders (TransactionID,EmployeeID) VALUES (@TD,@ED)";

                using (SqlCommand cmdO = new SqlCommand(insertorder, conn))
                {
                    cmdO.Parameters.AddWithValue("@TD", TransactionId);
                    cmdO.Parameters.AddWithValue("@ED", inputWaitress.SelectedValue);

                    cmdO.ExecuteNonQuery();

                   
                }
                if (TransactionId > 0)
                {
                    MessageBox.Show("Succes assign data");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("gagal assign data");
                }
            }
        }

        private void AssignTable_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hovSedhepDatabaseDataSet.Employees' table. You can move, or remove it, as needed.
            this.employeesTableAdapter.Fill(this.hovSedhepDatabaseDataSet.Employees);
            try
            {
                this.employeesTableAdapter.FillByRole(this.hovSedhepDatabaseDataSet.Employees);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void fillByRoleToolStripButton_Click(object sender, EventArgs e)
        {
           

        }

        private void btnOk_Click(object sender, EventArgs e)
        {


            if(inputPaxSize.Value > capacity)
            {
                MessageBox.Show("Maximum Capacity = " + capacity.ToString());
                return;
            }

            InsertTable();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
