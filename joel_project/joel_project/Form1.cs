namespace joel_project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();

            DBConnect db = new DBConnect();


            try
            {
                db.Open();
                string query = "SELECT COUNT(*) FROM login_sys_tbl where username=@UsernameValue AND password=@PasswordValue";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@UsernameValue", username);
                cmd.Parameters.AddWithValue("@PasswordValue", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 0)
                {
                    MessageBox.Show("Mali naman yung password mo");
                }
                else
                {
                    MessageBox.Show("Log in successfully");

                    new frmDashboard().Show();
                    this.Hide();
                }
            }

            catch (Exception ex) 
            {
                MessageBox.Show(ex.ToString());

            }

            finally
            {
                db.Close();

            }

        }

        


    }
}
