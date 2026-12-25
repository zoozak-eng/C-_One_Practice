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

namespace Class_Practice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
      static string Connection = "Data Source=MEMEPC\\SQLEXPRESS;Initial Catalog=Pratico;Integrated Security=True";
        SqlConnection conn = new SqlConnection(Connection);
        private void btnread_Click(object sender, EventArgs e)
        {
            //Sql connection
            SqlConnection conn = new SqlConnection(Connection);

                SqlDataAdapter Data = new SqlDataAdapter("Select * from Students", conn);
                DataTable Taple= new DataTable();
                Data.Fill(Taple);
                dataGridView1.DataSource= Taple;
            
            }

        private void btninsert_Click(object sender, EventArgs e)
        {
            //Create Quere Insert
            string Quere = "Insert Into Students Values(@stid,@fullname,@Age,@Mobile)";

            //Connection Open
            conn.Open();

            //Sql Command
            SqlCommand cmd = new SqlCommand(Quere, conn);

            //Reading Data Input

            cmd.Parameters.AddWithValue("@stid",txtId.Text);
            cmd.Parameters.AddWithValue("@fullname",txtname.Text);
            cmd.Parameters.AddWithValue("@Age",txtage.Text);
            cmd.Parameters.AddWithValue("@Mobile",txtmobile.Text);

            cmd.ExecuteNonQuery();
            MessageBox.Show("Succeful");

            //Close The connection
            conn.Close();



        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            //Create Update query
            string query = "Update Students Set fullname=@fullname,Age=@Age,Mobile=@mobile Where Stid=@stid";

            //Connection open
            conn.Open();

            //Sql Command
            SqlCommand cmd= new SqlCommand(query, conn);

            //Reading Data Input
            cmd.Parameters.AddWithValue("@stid", txtId.Text);
            cmd.Parameters.AddWithValue("@fullname", txtname.Text);
            cmd.Parameters.AddWithValue("@Age", txtage.Text);
            cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);

            //Execute Command
            cmd.ExecuteNonQuery();

            MessageBox.Show("Dateda waa La update gareeyay");

            //Close Connection
            conn.Close();

            //refresh datagriadeView
            btnread_Click(sender, e);
           
                
        }

        private void btndelede_Click(object sender, EventArgs e)
        {
            //Create delete Query
            string querey = "Delete From Students Where Stid=@stid";

            //Connection Open
            conn.Open();

            //Sql Command
            SqlCommand cmd=new SqlCommand(querey, conn);

            //Reading iD
            cmd.Parameters.AddWithValue("@stid",txtId.Text);

            //Confirmation
            DialogResult result = MessageBox.Show("Ma hubta in xogtaan Aa Daled Rabtid?","Waa Huba",
            MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes) { 
            cmd.ExecuteNonQuery();

                MessageBox.Show("Waa La daleday");
            }

            //Close Connection
            conn.Close();

            //Refresh DataGrideView

            btnread_Click(sender, e);




        }
    }
    }

