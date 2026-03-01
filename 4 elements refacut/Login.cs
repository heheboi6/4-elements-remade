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

namespace _4_elements_revamped
{
    public partial class Login : Form
    {
        SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Players.mdf;Integrated Security=True");
        SqlCommand cmd;
        public Login()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CreateAccount ca = new CreateAccount(this);
            ca.Show();
            this.Hide();
        }
        public void resetText()
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand("SELECT * FROM Accounts WHERE EmailUser='" + textBox1.Text + "' AND PasswordUser='" + textBox2.Text + "'",con);
            var red = cmd.ExecuteReader();
            if (red.Read())
            {
                label4.Text = "";
                FourElementsMenu menu = new FourElementsMenu(this, red[3].ToString(), int.Parse(red[0].ToString()));
                menu.Show();
                this.Hide();
            }
            else
            {
                label4.Text = "The password and email do not match!";
            }
            red.Close();
        }
        private void Login_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'playersDataSet.Accounts' table. You can move, or remove it, as needed.
            con.Open();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
