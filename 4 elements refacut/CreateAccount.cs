using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace _4_elements_revamped
{
    public partial class CreateAccount : Form
    {
        Login login;
        SqlCommand cmd;
        SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Players.mdf;Integrated Security=True");
        public CreateAccount(Login log)
        {
            login = log;
            InitializeComponent();
        }

        private void CreateAccount_Load(object sender, EventArgs e)
        {
            con.Open();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            login.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] splitaround = textBox2.Text.Split('@');
            if (splitaround.Length > 1) {
                string[] splitpoint = splitaround[1].Split('.');
                if (splitpoint.Length > 1 && splitaround[0] + "@" + splitpoint[0] + "." + splitpoint[1] == textBox2.Text)
                {
                    cmd = new SqlCommand("SELECT * FROM Accounts WHERE EmailUser='" + textBox2.Text + "'", con);
                    var red = cmd.ExecuteReader();
                    if (!red.Read())
                    {
                        red.Close();
                        label5.Text = "";
                    }
                    else
                    {
                        red.Close();
                        label5.Text = "The e-mail must be unique!";
                    }
                }
                else
                {
                    label5.Text = "You did not enter a correct email adress!";
                }
            }
            else
            {
                label5.Text = "You did not enter a correct email adress!";
            }
            if(textBox1.Text.Length > 0)
            {
                cmd = new SqlCommand("SELECT * FROM Accounts WHERE Name='" + textBox1.Text + "'",con);
                var red = cmd.ExecuteReader();
                if (!red.Read())
                {
                    red.Close();
                    label4.Text = "";
                }
                else
                {
                    red.Close();
                    label4.Text = "The name must be unique!";
                }
            }
            else
            {
                label4.Text = "The name cannot be empty!";
            }
            if(textBox3.Text.Length >= 8)
            {
                label6.Text = "";
            }
            else
            {
                label6.Text = "The password must be at least 8 characters!";
            }
            if(label4.Text.Length == 0 && label5.Text.Length == 0 && label6.Text.Length == 0)
            {
                cmd = new SqlCommand("INSERT Accounts(EmailUser,PasswordUser,Name,CurrentLevel) VALUES ('" + textBox2.Text + "','" + textBox3.Text + "','" + textBox1.Text + "','1')",con);
                cmd.ExecuteNonQuery();
                this.Close();
                login.Show();
            }
        }

        private void CreateAccount_FormClosed(object sender, FormClosedEventArgs e)
        {
            login.Show();
        }
    }
}
