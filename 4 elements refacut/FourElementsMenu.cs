using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4_elements_revamped
{
    public partial class FourElementsMenu : Form
    {
        Login login;
        string name;
        bool closed = false;
        int levelCount, iduser;
        public FourElementsMenu(Login log, string nm, int id)
        {
            iduser = id;
            name = nm;
            login = log;
            InitializeComponent();
        }

        private void FourElementsMenu_Load(object sender, EventArgs e)
        {
            label1.Text = "Welcome back, " + name + "!";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            login.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CreateLevels create = new CreateLevels(this,name);
            create.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            login.resetText();
            closed = true;
            this.Close();
        }

        private void FourElementsMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (closed)
            {
                login.Show();
            }
            else
            {
                login.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PlayMenu pm = new PlayMenu(iduser, this);
            pm.Show();
            this.Hide();
        }
    }
}
