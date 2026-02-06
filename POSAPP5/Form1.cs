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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            setActive();
        }

        private void setRedirect(int TableID)
        {
            if (isOngoing(TableID))
            {
                TableSeating ts = new TableSeating(TableID);
                ts.ShowDialog(this);
            }
            else
            {
                AssignTable At = new AssignTable(TableID);
                At.ShowDialog(this);
            }
        }

        private void setActive()
        {
            if (isOngoing(1))
            {
                A1.BackColor = Color.Yellow;
            }
            else
            {
                A1.BackColor = Color.White;
            }

            
            if (isOngoing(2))
            {
                A2.BackColor = Color.Yellow;
            }
            else
            {
                A2.BackColor = Color.White;
            }

            
            if (isOngoing(3))
            {
                A3.BackColor = Color.Yellow;
            }
            else
            {
                A3.BackColor = Color.White;
            }

            
            if (isOngoing(4))
            {
                A4.BackColor = Color.Yellow;
            }
            else
            {
                A4.BackColor = Color.White;
            }

            
            if (isOngoing(5))
            {
                B1.BackColor = Color.Yellow;
            }
            else
            {
                B1.BackColor = Color.White;
            }

            
            if (isOngoing(6))
            {
                B2.BackColor = Color.Yellow;
            }
            else
            {
                B2.BackColor = Color.White;
            }

            
            if (isOngoing(7))
            {
                C1.BackColor = Color.Yellow;
            }
            else
            {
                C1.BackColor = Color.White;
            }

            
            if (isOngoing(8))
            {
                C2.BackColor = Color.Yellow;
            }
            else
            {
                C2.BackColor = Color.White;
            }


        }

        private bool isOngoing(int TableID)
        {
            using (SqlConnection conn = new koneksi().GetConnection())
            {
                string query = @"SELECT COUNT(TableID) FROM Transactions WHERE TableID = @id AND Status = 'Ongoing'";
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@id", TableID);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            setActive();
        }

        private void A1_Click(object sender, EventArgs e)
        {
            setRedirect(1);
        }

        private void C1_Click(object sender, EventArgs e)
        {
            setRedirect(7);
        }

        private void A2_Click(object sender, EventArgs e)
        {
            setRedirect(2);
        }

        private void A3_Click(object sender, EventArgs e)
        {
            setRedirect(3);
        }

        private void A4_Click(object sender, EventArgs e)
        {
            setRedirect(4);
        }

        private void B1_Click(object sender, EventArgs e)
        {
            setRedirect(5);
        }

        private void B2_Click(object sender, EventArgs e)
        {
            setRedirect(6);
        }

        private void C2_Click(object sender, EventArgs e)
        {
            setRedirect(8);
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            setActive();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            History hs = new History();
            hs.Show(this);
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show(this);
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
