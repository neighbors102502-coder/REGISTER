using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace joel_project
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;
            string course = comboBox1.Text;
            string year = comboBox2.Text;

            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "INSERT INTO records_tbl (username, password, course, year) VALUES (@usernameValue, @passwordValue, @courseValue, @yearValue)";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@usernameValue", username);
                cmd.Parameters.AddWithValue("@passwordValue", password);
                cmd.Parameters.AddWithValue("@courseValue", course);
                cmd.Parameters.AddWithValue("@yearValue", year);

                cmd.ExecuteNonQuery();
                MessageBox.Show("ADDED SUCCESSFULY");
            }

            catch (Exception ex)
            {


            }

            finally
            {
                db.Close();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
