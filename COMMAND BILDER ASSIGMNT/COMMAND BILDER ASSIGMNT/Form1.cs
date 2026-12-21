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



namespace COMMAND_BILDER_ASSIGMNT
{
    public partial class Form1 : Form
    {
        string conication = @"Data Source=MEMEPC\SQLEXPRESS;Initial Catalog=zamzam;Integrated Security=SSPI";

        void Save(Action<DataTable> change)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conication))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM STUDENTSSS", con);
                    SqlCommandBuilder cb = new SqlCommandBuilder(da);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    change(dt);
                    da.Update(dt);

                    dt.Clear();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public Form1()
        {
            InitializeComponent();
        }


        private void button4_Click(object sender, EventArgs e)
        {

            using (SqlConnection con = new SqlConnection(conication))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM STUDENTSSS", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }


        }






        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conication))
            {
                con.Open();
                MessageBox.Show("Waa la isku xiray!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Save(dt => dt.Rows.Add(txtname.Text, int.Parse(txtage.Text), txtcourse.Text));
        }
        

        private void button3_Click(object sender, EventArgs e)
        {
            Save(dt =>
            {
                DataRow[] rows = dt.Select("ID = " + int.Parse(txtId.Text));
                foreach (DataRow row in rows)
                    row.Delete();

                MessageBox.Show(rows.Length + " saf ayaa la tirtirayaa");
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Save(dt =>
            {
                DataRow[] rows = dt.Select("ID = " + int.Parse(txtId.Text));
                foreach (DataRow row in rows)
                {
                    row["Namee"] = txtname.Text;
                    row["course"] = txtcourse.Text;
                    row["Age"]=txtage.Text;
                }

                MessageBox.Show(rows.Length + " saf ayaa la beddelayaa");
            });
        }
    }
        }
    


