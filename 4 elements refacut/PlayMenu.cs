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
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace _4_elements_revamped
{
    public partial class PlayMenu : Form
    {
        SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Players.mdf;Integrated Security=True");
        SqlCommand cmd;
        Font normal = new Font(FontFamily.GenericSansSerif, 24);
        SolidBrush brownFill = new SolidBrush(Color.FromArgb(255, 128, 97, 15));
        SolidBrush greenFill = new SolidBrush(Color.Green);
        SolidBrush blackFill = new SolidBrush(Color.Black);

        Brush fillAirBlue = new SolidBrush(Color.DeepSkyBlue);
        Brush fillFireRed = new SolidBrush(Color.Orange);
        Brush fillWaterBlue = new SolidBrush(Color.Aquamarine);
        Brush fillEarthGreen = new SolidBrush(Color.Green);
        int levelCount, idUser, timeLimit, elementChosen;
        string songPath = null;
        int[,] playingField = new int[1000, 1000]; 
        FourElementsMenu last;
        
        public PlayMenu(int id, FourElementsMenu frm)
        {
            idUser = id;
            last = frm;
            InitializeComponent();
        }
        public void nextLevel()
        {
            levelCount++;
            if(levelCount == 65)
            {
                levelCount = 1;
            }
            cmd = new SqlCommand("UPDATE Accounts SET CurrentLevel='" + levelCount + "' WHERE IdUser='" + idUser + "'", con);
            cmd.ExecuteNonQuery();
            panel1.Refresh();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(brownFill, 525, 0, 150, 800);
            e.Graphics.FillRectangle(brownFill, 0, 325, 1200, 150);
            e.Graphics.FillRectangle(brownFill, 450, 250, 300, 300);
            e.Graphics.FillRectangle(greenFill, 525, 325, 150, 150);
            e.Graphics.DrawString("START", normal, blackFill, 540, 380);
            int squareCount = 0;
            for(int i1 = 0; i1 <= 1; i1++)
            {
                for(int j1 = 0; j1 <= 1; j1++)
                {
                    for(int i = 0; i <= 3; i++)
                    {
                        for(int j =0; j <=3; j++)
                        {
                            squareCount++;
                            if(levelCount > squareCount)
                            {
                                if (squareCount <= 16) {
                                    e.Graphics.FillRectangle(fillEarthGreen, 50 + j1 * 900 + j * 50, 50 + i1 * 500 + i * 50, 40, 40);
                                }
                                else if(squareCount <= 32)
                                {
                                    e.Graphics.FillRectangle(fillFireRed, 50 + j1 * 900 + j * 50, 50 + i1 * 500 + i * 50, 40, 40);
                                }
                                else if (squareCount <= 48)
                                {
                                    e.Graphics.FillRectangle(fillAirBlue, 50 + (1 - j1) * 900 + j * 50, 50 + i1 * 500 + i * 50, 40, 40);
                                }
                                else if (squareCount <= 64)
                                {
                                    e.Graphics.FillRectangle(fillWaterBlue, 50 + (1 - j1) * 900 + j * 50, 50 + i1 * 500 + i * 50, 40, 40);
                                }
                            }
                            else
                            {
                                if(squareCount <= 32)
                                {
                                    e.Graphics.FillRectangle(blackFill, 50 + j1 * 900 + j * 50, 50 + i1 * 500 + i * 50, 40, 40);
                                }
                                else
                                {
                                    e.Graphics.FillRectangle(blackFill, 50 + (1 - j1) * 900 + j * 50, 50 + i1 * 500 + i * 50, 40, 40);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var warning = MessageBox.Show("Restart the save file? This action cannot be reversed, proceed with caution", "Warning", MessageBoxButtons.YesNo);
            if (warning == DialogResult.Yes)
            {
                levelCount = 0;
                nextLevel();
            }
        }

        private void PlayMenu_Load(object sender, EventArgs e)
        {
            con.Open();
            cmd = new SqlCommand("SELECT * FROM Accounts WHERE IdUser='" + idUser + "'", con);
            var red = cmd.ExecuteReader();
            if(red.Read())
            {
                levelCount = int.Parse(red[4].ToString());
            }
            else
            {
                levelCount = 1;
            }
            red.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            last.Show();
            this.Close();
        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            if(e.X > 525 && e.X < 675 && e.Y > 325 && e.Y < 475)
            {
                string currentLevelString = Environment.CurrentDirectory + "\\OfficialLevels\\level" + levelCount + ".txt";
                try
                {
                    StreamReader read = new StreamReader(currentLevelString);
                    string line, backgroundPath = null;
                    line = read.ReadLine();
                    timeLimit = int.Parse(line);
                    line = read.ReadLine();
                    if (line != "0")
                    {
                        backgroundPath = line;
                        panel1.BackgroundImage = Image.FromFile(line);
                    }
                    else
                    {
                        panel1.BackgroundImage = null;
                    }
                    line = read.ReadLine();
                    if (line != "0")
                    {
                        songPath = line;
                    }
                    elementChosen = int.Parse(read.ReadLine());

                    int i = -1;
                    while ((line = read.ReadLine()) != null)
                    {
                        i++;
                        string[] split = line.Split(' ');
                        for (int j = 0; j < split.Length; j++)
                        {
                            playingField[j, i] = int.Parse(split[j]);
                        }
                    }
                    PlayLevel plvl = new PlayLevel(this, playingField, timeLimit, elementChosen,backgroundPath,songPath,true);
                    plvl.Show();
                    this.Hide();
                }
                catch
                {
                    MessageBox.Show("That level does not exist yet!");
                }
            }
        }
    }
}
