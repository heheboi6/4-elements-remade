using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
namespace _4_elements_revamped
{
    public partial class CreateLevels : Form
    {
        int timeLimit = 100;
        string backgroundPath = null, username = null, songPath = null;
        FourElementsMenu menu;
        Font normal = new Font(FontFamily.GenericSansSerif, 8);

        Pen thinRust = new Pen(Color.FromArgb(255,51,41,14));
        Pen thinWhite = new Pen(Color.White);
        Pen thickgreen = new Pen(Color.LawnGreen,5);
        Pen thickdarkgreen = new Pen(Color.DarkGreen, 5);
        Pen thickblue = new Pen(Color.Blue,5);
        Pen lineRed = new Pen (Color.Red,5);

        Pen airBlue = new Pen(Color.DeepSkyBlue, 2);
        Pen thickAirBlue = new Pen(Color.DeepSkyBlue, 6);
        Pen fireRed = new Pen(Color.Orange, 2);
        Pen thickFireRed = new Pen(Color.Orange, 6);
        Pen waterBlue = new Pen(Color.Aquamarine, 2);
        Pen thickWaterBlue = new Pen(Color.Aquamarine, 6); 

        Brush fillAirBlue = new SolidBrush(Color.DeepSkyBlue);
        Brush fillFireRed = new SolidBrush(Color.Orange);
        Brush fillWaterBlue = new SolidBrush(Color.Aquamarine); 
        Brush fillEarthGreen = new SolidBrush(Color.Green);

        Brush gameRed = new SolidBrush(Color.Red);
        Brush gameBlue = new SolidBrush(Color.Blue);
        Brush gameGreen = new SolidBrush(Color.LawnGreen);
        Brush gameYellow = new SolidBrush(Color.Yellow);

        Brush filldarkgreen = new SolidBrush(Color.DarkGreen);
        Brush orange = new SolidBrush(Color.Orange);
        Brush orangeFire = new SolidBrush(Color.Orange);
        Brush lightblue = new SolidBrush(Color.CornflowerBlue);

        Brush iceBlue = new SolidBrush(Color.FromArgb(255,0,255,255));
        Brush tile1Brown = new SolidBrush(Color.FromArgb(255,128,97,15));
        Brush tile2Brown = new SolidBrush(Color.FromArgb(255, 162, 123, 20));
        Brush tile3Brown = new SolidBrush(Color.FromArgb(255, 188, 153, 61));
        Brush grayStone = new SolidBrush(Color.FromArgb(255,55,57,57));
        Brush grayArrow = new SolidBrush(Color.SlateGray);
        Brush greenArrow = new SolidBrush(Color.Green);
        Brush rustBrown = new SolidBrush(Color.FromArgb(255, 130, 84, 34));

        Brush black = new SolidBrush(Color.Black);
        Brush white = new SolidBrush(Color.White);
        int pozEditorX=-1,pozEditorY=-1,pozFieldX,pozFieldY,crtPageEditor=0,shiftedRight=0,shiftedDown=0,editorMode=1,pozEndX=-1,pozEndY=-1,elementChosen = 0;
        int[,] playingField = new int[1000,1000];
        Boolean showGridLines = false,startBlockPlaced = false,endBlockPlaced = false, closed = false;
        List<int> base2 = new List<int>();
        private void writeLevel(StreamWriter write)
        {
            write.WriteLine(timeLimit);
            if (backgroundPath != null)
            {
                write.WriteLine(backgroundPath);
            }
            else
            {
                write.WriteLine("0");
            }
            if(songPath != null)
            {
                write.WriteLine(songPath);
            }
            else
            {
                write.WriteLine("0");
            }
            write.WriteLine(elementChosen.ToString());
            string line = null;
            for(int i = 0; i < 1000; i++)
            {
                line = playingField[0,i].ToString();
                for(int j = 1; j < 1000; j++)
                {
                    line = line + " " + playingField[j,i].ToString();
                }
                write.WriteLine(line);
            }
            write.Close();
        }
        private List<int> convertToBase2(int number)
        {
            List<int> rest = new List<int>();
            while (number > 0)
            {
                rest.Add(2 - number % 2);
                number = number / 2;
            }
            return rest;
        }
        public CreateLevels(FourElementsMenu fem, string user)
        {
            username = user;
            menu = fem;
            InitializeComponent();
        }
        public void changeFieldValue(int i, int j, int val)
        {
            playingField[j, i] = val;
            panel1.Refresh();
        }
        private void CreateLevels_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            closed = true;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        { 
            openFileDialog1.Filter = "JPG files (*.jpg)|*.jpg|PNG files (*.png)|*.png|All files (*.*)|*.*";
            openFileDialog1.ShowDialog();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                elementChosen = 2;
                checkBox2.Checked = false;
                checkBox4.Checked = false;
                checkBox5.Checked = false;
            }
            else if (elementChosen == 2)
            {
                elementChosen = 0;
            }
            panel2.Refresh();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                elementChosen = 3;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                checkBox5.Checked = false;
            }
            else if (elementChosen == 3)
            {
                elementChosen = 0;
            }
            panel2.Refresh();
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked)
            {
                elementChosen = 4;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                checkBox4.Checked = false;
            }
            else if (elementChosen == 4)
            {
                elementChosen = 0;
            }
            panel2.Refresh();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                timeLimit = int.Parse(textBox1.Text);
                saveFileDialog1.Filter = "Text files|*.txt";
                Directory.CreateDirectory(Path.Combine(Environment.CurrentDirectory, "Levels"));
                saveFileDialog1.InitialDirectory = Path.Combine(Environment.CurrentDirectory, "Levels");
                saveFileDialog1.ShowDialog();
            }
            catch
            {
                MessageBox.Show("You didn't introduce a valid time limit!");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            panel1.BackgroundImage = null;
        }

        private void CreateLevels_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (closed)
            {
                menu.Show();
            }
            else
            {
                menu.Close();
            }
        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            StreamWriter write = new StreamWriter(saveFileDialog1.FileName);
            writeLevel(write);
            write.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            openFileDialog2.Filter = "Text files|*.txt";
            Directory.CreateDirectory(Path.Combine(Environment.CurrentDirectory, "Levels"));
            openFileDialog2.InitialDirectory = Path.Combine(Environment.CurrentDirectory, "Levels");
            openFileDialog2.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            openFileDialog3.Filter = "MP3 files (*.mp3)|*.mp3";
            openFileDialog3.ShowDialog();
        }

        private void openFileDialog3_FileOk(object sender, CancelEventArgs e)
        {
            string[] split = openFileDialog3.FileName.Split('\\');
            File.Copy(openFileDialog3.FileName, Path.Combine(Environment.CurrentDirectory, "LevelSoundFiles\\" + split[split.Length - 1]),true);
            songPath = split[split.Length - 1];
        }

        private void openFileDialog2_FileOk(object sender, CancelEventArgs e)
        {
            if (openFileDialog2.FileName.Contains(Path.Combine(Environment.CurrentDirectory,"Levels")))
            {
                StreamReader read  = new StreamReader(openFileDialog2.FileName);
                try
                {
                    bool start = false, end = false;
                    int pendX = -1, pendY = -1;
                    string line;
                    line = read.ReadLine();
                    timeLimit = int.Parse(line);
                    textBox1.Text = line;
                    line = read.ReadLine();
                    if (line != "0")
                    {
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
                    while((line = read.ReadLine()) != null)
                    {
                        i++;
                        string[] split = line.Split(' ');
                        for(int j = 0; j < split.Length; j++)
                        {
                            playingField[j, i] = int.Parse(split[j]);
                            if (playingField[j, i] == 13)
                            {
        
                                start = true;
                            }
                            if (playingField[j, i] == 14)
                            {
                                pendX = j;
                                pendY = i;
                                end = true;
                            }
                        }
                    }
                    startBlockPlaced = start;
                    endBlockPlaced = end;
                    pozEndX = pendX;
                    pozEndY = pendY;
                    checkBox2.Checked = false;
                    checkBox3.Checked = false;
                    checkBox4.Checked = false;
                    checkBox5.Checked = false;
                    if(elementChosen == 1)
                    {
                        checkBox2.Checked = true;
                    }
                    if (elementChosen == 2)
                    {
                        checkBox3.Checked = true;
                    }
                    if (elementChosen == 3)
                    {
                        checkBox4.Checked = true;
                    }
                    if (elementChosen == 4)
                    {
                        checkBox5.Checked = true;
                    }
                    panel1.Refresh();
                }
                catch
                {
                    MessageBox.Show("The text file does not have correct level information!");
                }
                read.Close();
            }
            else
            {
                MessageBox.Show("You can only choose files from the " + Path.Combine(Environment.CurrentDirectory, "Levels") + " directory!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if(startBlockPlaced && endBlockPlaced)
            {
                try
                {
                    timeLimit = int.Parse(textBox1.Text);
                    PlayLevel ply = new PlayLevel(this,playingField, timeLimit, elementChosen,backgroundPath,songPath,button3);
                    ply.Show();
                    this.Hide();
                }
                catch
                {
                    MessageBox.Show("You did not insert a valid time limit!");
                }
            }
            else
            {
                MessageBox.Show("The level does not have a start block and an end block!");
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                elementChosen = 1;
                checkBox3.Checked = false;
                checkBox4.Checked = false;
                checkBox5.Checked = false;
            }
            else if(elementChosen == 1)
            {
                elementChosen = 0;
            }
            panel2.Refresh();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            if(shiftedRight < 39)
            {
                //e.Graphics.DrawRectangle(thickblue, 100, 50, 50, 50);
                e.Graphics.FillRectangle(lightblue, 100, 50, 50, 50);
                Point[] arrowRight = new Point[] { new Point(110, 60), new Point(140, 75), new Point(110, 90) };
                e.Graphics.FillPolygon(filldarkgreen, arrowRight);
            }
            if(shiftedDown < 59)
            {
                //e.Graphics.DrawRectangle(thickblue, 50, 100, 50, 50);
                e.Graphics.FillRectangle(lightblue, 50, 100, 50, 50);
                Point[] arrowRight = new Point[] { new Point(60, 110), new Point(75, 140), new Point(90, 110) };
                e.Graphics.FillPolygon(filldarkgreen, arrowRight);
            }
            if(shiftedDown > 0)
            {
                //e.Graphics.DrawRectangle(thickblue, 50, 0, 50, 50);
                e.Graphics.FillRectangle(lightblue, 50, 0, 50, 50);
                Point[] arrowRight = new Point[] { new Point(60, 40), new Point(75, 10), new Point(90, 40) };
                e.Graphics.FillPolygon(filldarkgreen, arrowRight);
            }
            if (shiftedRight > 0)
            {
                //e.Graphics.DrawRectangle(thickblue, 0, 50, 50, 50);
                e.Graphics.FillRectangle(lightblue, 0, 50, 50, 50);
                Point[] arrowRight = new Point[] { new Point(40, 60), new Point(10, 75), new Point(40, 90) };
                e.Graphics.FillPolygon(filldarkgreen, arrowRight);
            }
        }

        private void panel3_MouseClick(object sender, MouseEventArgs e)
        {
            if(e.Location.X <= 50 && e.Location.Y >= 50 && e.Location.Y <= 100 && shiftedRight > 0)
            {
                shiftedRight--;
                panel1.Refresh();
                panel3.Refresh();
            }
            if (e.Location.Y <= 50 && e.Location.X >= 50 && e.Location.X <= 100 && shiftedDown > 0)
            {
                shiftedDown--;
                panel1.Refresh();
                panel3.Refresh();
            }
            if (e.Location.X >= 100 && e.Location.Y >= 50 && e.Location.Y <= 100 && shiftedRight < 39)
            {
                shiftedRight++;
                panel1.Refresh();
                panel3.Refresh();
            }
            if (e.Location.Y >= 100 && e.Location.X >= 50 && e.Location.X <= 100 && shiftedDown < 59)
            {
                shiftedDown++;
                panel1.Refresh();
                panel3.Refresh();
            }
            label2.Text = "x=" + (shiftedRight+1).ToString();
            label3.Text = "y=" + (shiftedDown+1).ToString();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                pozEditorX = -1;
                pozEditorY = -1;
                panel2.Refresh();
                editorMode = 2;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                editorMode = 1;
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                pozEditorX = -1;
                pozEditorY = -1;
                panel2.Refresh();
                editorMode = 3;
            }
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            try{
                panel1.BackgroundImage = Image.FromFile(openFileDialog1.FileName);
                backgroundPath = openFileDialog1.FileName;
            }
            catch
            {
                MessageBox.Show("The file that you selected is not valid!");
            }
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            
            Point[] triangleLeft = new Point[] { new Point(50, 30), new Point(20, 60), new Point(50, 90) };
            Point[] triangleRight = new Point[] { new Point(525, 30), new Point(555, 60), new Point(525, 90) };
            if (crtPageEditor > 0)
            {
                e.Graphics.DrawRectangle(thickblue, 10, 20, 50, 85);
                e.Graphics.FillRectangle(lightblue, 10, 20, 50, 85);
                e.Graphics.DrawPolygon(thickgreen, triangleLeft);
                e.Graphics.FillPolygon(orange, triangleLeft);
            }
            if (crtPageEditor < 1)
            {
                e.Graphics.DrawRectangle(thickblue, 515, 20, 50, 85);
                e.Graphics.FillRectangle(lightblue, 515, 20, 50, 85);
                e.Graphics.DrawPolygon(thickgreen, triangleRight);
                e.Graphics.FillPolygon(orange, triangleRight);
            }

            if (crtPageEditor == 0)
            {
                e.Graphics.FillRectangle(tile1Brown, 100, 5, 50, 50);

                e.Graphics.FillRectangle(tile2Brown, 165, 5, 50, 50);

                e.Graphics.FillRectangle(tile3Brown, 230, 5, 50, 50);

                e.Graphics.FillRectangle(iceBlue, 295, 5, 50, 50);
                e.Graphics.FillRectangle(tile1Brown, 300, 10, 40, 40);

                e.Graphics.FillRectangle(iceBlue, 360, 5, 50, 50);
                e.Graphics.FillRectangle(tile2Brown, 365, 10, 40, 40);

                e.Graphics.FillRectangle(iceBlue, 425, 5, 50, 50);
                e.Graphics.FillRectangle(tile3Brown, 430, 10, 40, 40);

                e.Graphics.FillRectangle(tile1Brown, 100, 70, 50, 50);
                e.Graphics.FillEllipse(grayStone, 110, 80, 30, 30);

                e.Graphics.FillRectangle(tile2Brown, 165, 70, 50, 50);
                e.Graphics.FillEllipse(grayStone, 175, 80, 30, 30);

                e.Graphics.FillRectangle(tile3Brown, 230, 70, 50, 50);
                e.Graphics.FillEllipse(grayStone, 240, 80, 30, 30);

                e.Graphics.FillRectangle(iceBlue, 295, 70, 50, 50);
                e.Graphics.FillRectangle(tile1Brown, 300, 75, 40, 40);
                e.Graphics.FillEllipse(grayStone, 305, 80, 30, 30);

                e.Graphics.FillRectangle(iceBlue, 360, 70, 50, 50);
                e.Graphics.FillRectangle(tile2Brown, 365, 75, 40, 40);
                e.Graphics.FillEllipse(grayStone, 370, 80, 30, 30);

                e.Graphics.FillRectangle(iceBlue, 425, 70, 50, 50);
                e.Graphics.FillRectangle(tile3Brown, 430, 75, 40, 40);
                e.Graphics.FillEllipse(grayStone, 435, 80, 30, 30);
            }
            else if(crtPageEditor == 1)
            {
                e.Graphics.FillRectangle(black, 100, 5, 50, 50);
                e.Graphics.DrawString("Start", new Font(FontFamily.GenericSansSerif, 8), white, 112, 25);

                if (elementChosen == 1)
                {
                    e.Graphics.FillRectangle(black, 165, 5, 50, 50);
                    e.Graphics.FillEllipse(tile2Brown, 170, 10, 40, 40);
                    e.Graphics.FillEllipse(black, 185, 25, 10, 10);
                    for (int i = 0; i <= 2; i++)
                    {
                        for (int j = 0; j <= 2; j++)
                        {
                            if (i * j == 4 || Math.Abs(i - j) == 2 || i + j == 0)
                            {
                                e.Graphics.FillEllipse(fillEarthGreen, 175 + i * 10, 15 + j * 10, 10, 10);
                            }
                        }
                    }
                }
                else if(elementChosen == 4)
                {
                    e.Graphics.FillRectangle(black, 165, 5, 50, 50);
                    e.Graphics.FillEllipse(tile2Brown, 170, 10, 40, 40);
                    e.Graphics.DrawEllipse(waterBlue, 174, 14, 32, 32);
                    e.Graphics.DrawEllipse(waterBlue, 179, 19, 22, 22);
                    e.Graphics.FillEllipse(black, 185, 25, 10, 10);
                }
                else if(elementChosen == 2)
                {
                    e.Graphics.FillRectangle(black, 165, 5, 50, 50);
                    e.Graphics.FillEllipse(tile2Brown, 170, 10, 40, 40);
                    e.Graphics.DrawEllipse(fireRed, 176, 16, 28, 28);
                    e.Graphics.FillEllipse(black, 185, 25, 10, 10);
                    e.Graphics.FillEllipse(fillFireRed, 172, 25, 10, 10);
                    e.Graphics.FillEllipse(fillFireRed, 198, 25, 10, 10);
                }
                else if(elementChosen == 3)
                {
                    e.Graphics.FillRectangle(black, 165, 5, 50, 50);
                    e.Graphics.FillEllipse(tile2Brown, 170, 10, 40, 40);
                    e.Graphics.DrawEllipse(airBlue, 176, 16, 28, 28);
                    e.Graphics.FillEllipse(black, 185, 25, 10, 10);
                    e.Graphics.DrawRectangle(airBlue, 173, 26, 8, 8);
                    e.Graphics.DrawRectangle(airBlue, 200, 26, 8, 8);
                }
                else
                {
                    e.Graphics.FillRectangle(black, 165, 5, 50, 50);
                    e.Graphics.FillEllipse(tile2Brown, 170, 10, 40, 40);
                    e.Graphics.FillEllipse(black, 185, 25, 10, 10);
                }

                e.Graphics.FillRectangle(tile1Brown, 230, 5, 50, 50);
                e.Graphics.FillEllipse(gameGreen, 235, 10, 40, 40);

                e.Graphics.FillRectangle(black, 295, 5, 50, 50);
                
                Point[] arrowUp = new Point[] {new Point(318, 23), new Point(322, 23), new Point(322, 16), new Point(326, 16), new Point(320, 10), new Point(314, 16), new Point(318, 16) };
                e.Graphics.FillPolygon(grayArrow, arrowUp);
                e.Graphics.FillEllipse(grayArrow, 310, 20, 20, 20);
                e.Graphics.FillEllipse(greenArrow, 315, 25, 10, 10);

                e.Graphics.FillRectangle(rustBrown, 360, 5, 50, 50);
                e.Graphics.DrawRectangle(thinRust, 370, 15, 30, 30);
                e.Graphics.DrawLine(thinRust, 360, 5, 370, 15);
                e.Graphics.DrawLine(thinRust, 409, 5, 400, 15);
                e.Graphics.DrawLine(thinRust, 409, 55, 400, 45);
                e.Graphics.DrawLine(thinRust, 360, 55, 370, 45);

                e.Graphics.FillRectangle(black, 425, 5, 50, 50);
            }
            if (pozEditorX != -1 && pozEditorY != -1)
            {
                e.Graphics.DrawRectangle(thickdarkgreen, 100 + pozEditorX * 65, 5 + pozEditorY * 65, 50, 50);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            showGridLines = checkBox1.Checked;
            panel1.Refresh();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            for(int i = shiftedDown * 16; i < shiftedDown * 16 + 16; i++)
            {
                for(int j = shiftedRight * 24; j < shiftedRight * 24 + 24; j++)
                {
                    if (playingField[j, i] == -1)
                    {
                        e.Graphics.FillRectangle(black, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        if (j != 0 && i != 0 && playingField[j, i - 1] == -1 && playingField[j - 1, i] == -1)
                        {
                            e.Graphics.FillEllipse(tile2Brown, (j % 24 - 2) * 50 + 15, (i % 16 - 2) * 50 + 15, 120, 120);
                            e.Graphics.FillEllipse(black, (j % 24 - 2) * 50 + 60, (i % 16 - 2) * 50 + 60, 30, 30);
                            if(elementChosen == 1)
                            {
                                for (int k = 0; k <= 2; k++)
                                {
                                    for (int l = 0; l <= 2; l++)
                                    {
                                        if (k * l == 4 || Math.Abs(k - l) == 2 || k + l == 0)
                                        {
                                            e.Graphics.FillEllipse(fillEarthGreen, (j % 24 - 2) * 50 + 30 + k * 30, (i % 16 - 2) * 50 + 30 + l * 30, 30, 30);
                                        }
                                    }
                                }
                            }
                            else if(elementChosen == 2)
                            {
                                e.Graphics.DrawEllipse(thickFireRed, (j % 24 - 2) * 50 + 33, (i % 16 - 2) * 50 + 33, 84, 84);
                                e.Graphics.FillEllipse(fillFireRed, (j % 24 - 2) * 50 + 21, (i % 16 - 2) * 50 + 60, 30, 30);
                                e.Graphics.FillEllipse(fillFireRed, (j % 24 - 2) * 50 + 99, (i % 16 - 2) * 50 + 60, 30, 30);
                            }
                            else if(elementChosen == 3)
                            {
                                e.Graphics.DrawEllipse(thickAirBlue, (j % 24 - 2) * 50 + 33, (i % 16 - 2) * 50 + 33, 84, 84);
                                e.Graphics.DrawRectangle(thickAirBlue, (j % 24 - 2) * 50 + 24, (i % 16 - 2) * 50 + 63, 24, 24);
                                e.Graphics.DrawRectangle(thickAirBlue, (j % 24 - 2) * 50 + 105, (i % 16 - 2) * 50 + 63, 24, 24);
                            }
                            else
                            {
                                e.Graphics.DrawEllipse(thickWaterBlue, (j % 24 - 2) * 50 + 27, (i % 16 - 2) * 50 + 27, 96, 96);
                                e.Graphics.DrawEllipse(thickWaterBlue, (j % 24 - 2) * 50 + 42, (i % 16 - 2) * 50 + 42, 66, 66);
                            }
                        }
                    }
                    if (playingField[j, i] == 1)
                    {
                        e.Graphics.FillRectangle(tile1Brown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                    }
                    if (playingField[j, i] == 2)
                    {
                        e.Graphics.FillRectangle(tile2Brown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                    }
                    if (playingField[j, i] == 3)
                    {
                        e.Graphics.FillRectangle(tile3Brown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                    }
                    if (playingField[j, i] == 4)
                    {
                        e.Graphics.FillRectangle(iceBlue, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.FillRectangle(tile1Brown, (j % 24) * 50 + 5, (i % 16) * 50 + 5, 40, 40);
                    }
                    if (playingField[j, i] == 5)
                    {
                        e.Graphics.FillRectangle(iceBlue, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.FillRectangle(tile2Brown, (j % 24) * 50 + 5, (i % 16) * 50 + 5, 40, 40);
                    }
                    if (playingField[j, i] == 6)
                    {
                        e.Graphics.FillRectangle(iceBlue, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.FillRectangle(tile3Brown, (j % 24) * 50 + 5, (i % 16) * 50 + 5, 40, 40);
                    }
                    if (playingField[j, i] == 7)
                    {
                        e.Graphics.FillRectangle(tile1Brown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.FillEllipse(grayStone, (j % 24) * 50 + 10, (i % 16) * 50 + 10, 30, 30);
                    }
                    if (playingField[j, i] == 8)
                    {
                        e.Graphics.FillRectangle(tile2Brown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.FillEllipse(grayStone, (j % 24) * 50 + 10, (i % 16) * 50 + 10, 30, 30);
                    }
                    if (playingField[j, i] == 9)
                    {
                        e.Graphics.FillRectangle(tile3Brown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.FillEllipse(grayStone, (j % 24) * 50 + 10, (i % 16) * 50 + 10, 30, 30);
                    }
                    if (playingField[j, i] == 10)
                    {
                        e.Graphics.FillRectangle(iceBlue, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.FillRectangle(tile1Brown, (j % 24) * 50 + 5, (i % 16) * 50 + 5, 40, 40);
                        e.Graphics.FillEllipse(grayStone, (j % 24) * 50 + 10, (i % 16) * 50 + 10, 30, 30);
                    }
                    if (playingField[j, i] == 11)
                    {
                        e.Graphics.FillRectangle(iceBlue, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.FillRectangle(tile2Brown, (j % 24) * 50 + 5, (i % 16) * 50 + 5, 40, 40);
                        e.Graphics.FillEllipse(grayStone, (j % 24) * 50 + 10, (i % 16) * 50 + 10, 30, 30);
                    }
                    if (playingField[j, i] == 12)
                    {
                        e.Graphics.FillRectangle(iceBlue, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.FillRectangle(tile3Brown, (j % 24) * 50 + 5, (i % 16) * 50 + 5, 40, 40);
                        e.Graphics.FillEllipse(grayStone, (j % 24) * 50 + 10, (i % 16) * 50 + 10, 30, 30);
                    }
                    if (playingField[j, i] == 13)
                    {
                        e.Graphics.FillRectangle(black, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.DrawString("Start", new Font(FontFamily.GenericSansSerif, 8), white, (j % 24) * 50 + 12, (i % 16) * 50 + 25);
                    }
                    if (playingField[j, i] == 14)
                    {
                        e.Graphics.FillRectangle(black, (j % 24) * 50, (i % 16) * 50, 50, 50);
                    }
                    if(playingField[j, i] % 100 == 15)
                    {
                        if (playingField[j, i] / 100 % 10 == 1)
                        {
                            e.Graphics.FillRectangle(tile1Brown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        }
                        else if(playingField[j, i] / 100 % 10 == 2)
                        {
                            e.Graphics.FillRectangle(tile2Brown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        }
                        else if (playingField[j, i] / 100 % 10 == 3)
                        {
                            e.Graphics.FillRectangle(tile3Brown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        }
                        else if (playingField[j, i] / 100 % 10 == 4)
                        {
                            e.Graphics.FillRectangle(iceBlue, (j % 24) * 50, (i % 16) * 50, 50, 50);
                            e.Graphics.FillRectangle(tile1Brown, (j % 24) * 50 + 5, (i % 16) * 50 + 5, 40, 40);
                        }
                        else if (playingField[j, i] / 100 % 10 == 5)
                        {
                            e.Graphics.FillRectangle(iceBlue, (j % 24) * 50, (i % 16) * 50, 50, 50);
                            e.Graphics.FillRectangle(tile2Brown, (j % 24) * 50 + 5, (i % 16) * 50 + 5, 40, 40);
                        }
                        else
                        {
                            e.Graphics.FillRectangle(iceBlue, (j % 24) * 50, (i % 16) * 50, 50, 50);
                            e.Graphics.FillRectangle(tile3Brown, (j % 24) * 50 + 5, (i % 16) * 50 + 5, 40, 40);
                        }
                        if (playingField[j,i] / 1000 % 10 == 1)
                        {
                            e.Graphics.FillEllipse(gameGreen, (j % 24) * 50 + 10, (i % 16) * 50 + 10, 30, 30);
                        }
                        else if (playingField[j, i] / 1000 % 10 == 2)
                        {
                            Point[] upTriangle = new Point[] { new Point((j % 24) * 50 + 10, (i % 16) * 50 + 40), new Point((j % 24) * 50 + 40, (i % 16) * 50 + 40), new Point((j % 24) * 50 + 25, (i % 16) * 50 + 10) };
                            e.Graphics.FillPolygon(gameYellow, upTriangle);
                        }
                        else if (playingField[j, i] / 1000 % 10 == 3)
                        {
                            Point[] upTriangle = new Point[] { new Point((j % 24) * 50 + 10, (i % 16) * 50 + 10), new Point((j % 24) * 50 + 40, (i % 16) * 50 + 10), new Point((j % 24) * 50 + 25, (i % 16) * 50 + 40) };
                            e.Graphics.FillPolygon(gameRed, upTriangle);
                        }
                        else
                        {
                            e.Graphics.FillRectangle(gameBlue, (j % 24) * 50 + 10, (i % 16) * 50 + 10, 30, 30);
                        }
                    }
                    if(playingField[j, i] % 100 == 16)
                    {
                        e.Graphics.FillRectangle(black, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.FillEllipse(grayArrow, (j % 24) * 50 + 15, (i % 16) * 50 + 15, 20, 20);
                        if (playingField[j, i] / 100 % 1000 == 255)
                        {
                            e.Graphics.FillEllipse(orangeFire, (j % 24) * 50 + 20, (i % 16) * 50 + 20, 10, 10);
                        }
                        else
                        {
                            e.Graphics.FillEllipse(greenArrow, (j % 24) * 50 + 20, (i % 16) * 50 + 20, 10, 10);
                        }
                     
                        base2 = convertToBase2(playingField[j, i] / 100 % 1000);
                        Point[] arrowUp = new Point[] { new Point((j % 24) * 50 + 23,(i % 16) * 50 + 18), new Point((j % 24) * 50 + 27, (i % 16) * 50 + 18), new Point((j % 24) * 50 + 27, (i % 16) * 50 + 11), new Point((j % 24) * 50 + 31, (i % 16) * 50 + 11), new Point((j % 24) * 50 + 25, (i % 16) * 50 + 5), new Point((j % 24) * 50 + 19, (i % 16) * 50 + 11), new Point((j % 24) * 50 + 23, (i % 16) * 50 + 11) };
                        Point[] arrowDown = new Point[] { new Point((j % 24) * 50 + 23, (i % 16) * 50 + 32), new Point((j % 24) * 50 + 27, (i % 16) * 50 + 32), new Point((j % 24) * 50 + 27, (i % 16) * 50 + 39), new Point((j % 24) * 50 + 31, (i % 16) * 50 + 39), new Point((j % 24) * 50 + 25, (i % 16) * 50 + 45), new Point((j % 24) * 50 + 19, (i % 16) * 50 + 39), new Point((j % 24) * 50 + 23, (i % 16) * 50 + 39) };
                        Point[] arrowLeft = new Point[] { new Point((j % 24) * 50 + 18, (i % 16) * 50 + 27), new Point((j % 24) * 50 + 18, (i % 16) * 50 + 23), new Point((j % 24) * 50 + 11, (i % 16) * 50 + 23), new Point((j % 24) * 50 + 11, (i % 16) * 50 + 19), new Point((j % 24) * 50 + 5, (i % 16) * 50 + 25), new Point((j % 24) * 50 + 11, (i % 16) * 50 + 31), new Point((j % 24) * 50 + 11, (i % 16) * 50 + 27) };
                        Point[] arrowRight = new Point[] { new Point((j % 24) * 50 + 32, (i % 16) * 50 + 27), new Point((j % 24) * 50 + 32, (i % 16) * 50 + 23), new Point((j % 24) * 50 + 39, (i % 16) * 50 + 23), new Point((j % 24) * 50 + 39, (i % 16) * 50 + 19), new Point((j % 24) * 50 + 45, (i % 16) * 50 + 25), new Point((j % 24) * 50 + 39, (i % 16) * 50 + 31), new Point((j % 24) * 50 + 39, (i % 16) * 50 + 27) };
                        Point[] arrowUpLeft = new Point[] { new Point((j % 24) * 50 + 20, (i % 16) * 50 + 17), new Point((j % 24) * 50 + 18, (i % 16) * 50 + 19), new Point((j % 24) * 50 + 14, (i % 16) * 50 + 15), new Point((j % 24) * 50 + 11, (i % 16) * 50 + 18), new Point((j % 24) * 50 + 11, (i % 16) * 50 + 11), new Point((j % 24) * 50 + 18, (i % 16) * 50 + 11), new Point((j % 24) * 50 + 15, (i % 16) * 50 + 14) };
                        Point[] arrowUpRight = new Point[] { new Point((j % 24) * 50 + 30, (i % 16) * 50 + 17), new Point((j % 24) * 50 + 32, (i % 16) * 50 + 19), new Point((j % 24) * 50 + 36, (i % 16) * 50 + 15), new Point((j % 24) * 50 + 39, (i % 16) * 50 + 18), new Point((j % 24) * 50 + 39, (i % 16) * 50 + 11), new Point((j % 24) * 50 + 32, (i % 16) * 50 + 11), new Point((j % 24) * 50 + 35, (i % 16) * 50 + 14) };
                        Point[] arrowDownLeft = new Point[] { new Point((j % 24) * 50 + 20, (i % 16) * 50 + 33), new Point((j % 24) * 50 + 18, (i % 16) * 50 + 31), new Point((j % 24) * 50 + 14, (i % 16) * 50 + 35), new Point((j % 24) * 50 + 11, (i % 16) * 50 + 32), new Point((j % 24) * 50 + 11, (i % 16) * 50 + 39), new Point((j % 24) * 50 + 18, (i % 16) * 50 + 39), new Point((j % 24) * 50 + 15, (i % 16) * 50 + 36) };
                        Point[] arrowDownRight = new Point[] { new Point((j % 24) * 50 + 30, (i % 16) * 50 + 33), new Point((j % 24) * 50 + 32, (i % 16) * 50 + 31), new Point((j % 24) * 50 + 36, (i % 16) * 50 + 35), new Point((j % 24) * 50 + 39, (i % 16) * 50 + 32), new Point((j % 24) * 50 + 39, (i % 16) * 50 + 39), new Point((j % 24) * 50 + 32, (i % 16) * 50 + 39), new Point((j % 24) * 50 + 35, (i % 16) * 50 + 36) };
                        List<Point[]> arrows = new List<Point[]> { arrowUp, arrowUpLeft, arrowLeft, arrowDownLeft, arrowDown, arrowDownRight, arrowRight, arrowUpRight };
                        for (int k = 0; k <= base2.Count - 1; k++)
                        {
                            if (base2[k] == 1)
                            {
                                e.Graphics.FillPolygon(grayArrow, arrows[k]);
                            }
                        }
                        if (playingField[j, i] / 100000 < 10)
                        {
                            e.Graphics.DrawString((playingField[j, i] / 100000).ToString(), normal, black, (j % 24) * 50 + 20, (i % 16) * 50 + 19);
                        }
                        else if (playingField[j,i] / 100000 < 100)
                        {
                            e.Graphics.DrawString((playingField[j, i] / 100000).ToString(), normal, black, (j % 24) * 50 + 17, (i % 16) * 50 + 19);
                        }
                        else
                        {
                            e.Graphics.DrawString((playingField[j, i] / 100000).ToString(), normal, black, (j % 24) * 50 + 14, (i % 16) * 50 + 19);
                        }
                    }
                    if (playingField[j,i] == 17)
                    {
                        e.Graphics.FillRectangle(rustBrown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                        e.Graphics.DrawRectangle(thinRust, (j % 24) * 50 + 10, (i % 16) * 50 + 10, 30, 30);

                        e.Graphics.DrawLine(thinRust, (j % 24) * 50, (i % 16) * 50, (j % 24) * 50 + 10, (i % 16) * 50 + 10);
                        e.Graphics.DrawLine(thinRust, (j % 24) * 50 + 50, (i % 16) * 50, (j % 24) * 50 + 40, (i % 16) * 50 + 10);
                        e.Graphics.DrawLine(thinRust, (j % 24) * 50 + 50, (i % 16) * 50 + 50, (j % 24) * 50 + 40, (i % 16) * 50 + 40);
                        e.Graphics.DrawLine(thinRust, (j % 24) * 50, (i % 16) * 50 + 50, (j % 24) * 50 + 10, (i % 16) * 50 + 40);
                    }
                    if (playingField[j,i] == 18)
                    {
                        e.Graphics.FillRectangle(black, (j % 24) * 50, (i % 16) * 50, 50, 50);
                    }
                }
            }
            if (showGridLines)
            {
                for (int i = 50; i < panel1.Width; i += 50) {
                    e.Graphics.DrawLine(thinWhite, i, 0, i, panel1.Height);
                    if(i < panel1.Height)
                    {
                        e.Graphics.DrawLine(thinWhite, 0, i, panel1.Width,i);
                    }
                }
            }
        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            if(pozEditorX != -1 && pozEditorY != -1 && editorMode == 1)
            {
                button3.Enabled = false;
                pozFieldX = e.Location.X / 50;
                pozFieldY = e.Location.Y / 50;
                if (1 + pozEditorX + pozEditorY * 6 + crtPageEditor * 12 == 13 && startBlockPlaced)
                {
                    MessageBox.Show("You cannot place more than one start block.");
                }
                else if (1 + pozEditorX + pozEditorY * 6 + crtPageEditor * 12 == 14 && endBlockPlaced)
                {
                    MessageBox.Show("You cannot place more than one altar.");
                }
                else if (1 + pozEditorX + pozEditorY * 6 + crtPageEditor * 12 == 14 && !endBlockPlaced && pozFieldX + shiftedRight * 24 > 0 && pozFieldY + shiftedDown * 16 > 0 && pozFieldX + shiftedRight * 24 < 959 && pozFieldY + shiftedDown * 16 < 959)
                {
                    if (elementChosen != 0)
                    {
                        pozEndX = pozFieldX + shiftedRight * 24;
                        pozEndY = pozFieldY + shiftedDown * 16;
                        endBlockPlaced = true;
                        for (int i = pozEndX - 1; i <= pozEndX + 1; i++)
                        {
                            for (int j = pozEndY - 1; j <= pozEndY + 1; j++)
                            {
                                if (playingField[i,j] == 13)
                                {
                                    startBlockPlaced = false;
                                }
                                playingField[i, j] = -1;
                            }
                        }
                        if (playingField[pozEndX,pozEndY] == 13)
                        {
                            startBlockPlaced = false;
                        }
                        playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16] = 1 + pozEditorX + pozEditorY * 6 + crtPageEditor * 12;
                    }
                    else
                    {
                        MessageBox.Show("You cannot place an altar without choosing the element.");
                    }
                }
                else if(1 + pozEditorX + pozEditorY * 6 + crtPageEditor * 12 == 15)
                {
                    playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16] = 1101 + pozEditorX + pozEditorY * 6 + crtPageEditor * 12;
                }
                else if(1 + pozEditorX + pozEditorY * 6 + crtPageEditor * 12 == 16)
                {
                    playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16] = 100101 + pozEditorX + pozEditorY * 6 + crtPageEditor * 12;
                }
                else 
                {
                    if(playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16] == -1 || playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16] == 14)
                    {
                        for (int i = pozEndX - 1; i <= pozEndX + 1; i++)
                        {
                            for (int j = pozEndY - 1; j <= pozEndY + 1; j++)
                            {
                                playingField[i, j] = 0;
                            }
                        }
                        endBlockPlaced = false;
                    }
                    if(playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16] == 13)
                    {
                        startBlockPlaced = false;
                    }
                    playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16] = 1 + pozEditorX + pozEditorY * 6 + crtPageEditor * 12;
                }
                if (1 + pozEditorX + pozEditorY * 6 + crtPageEditor * 12 == 13)
                {
                    startBlockPlaced = true;
                }
                panel1.Refresh();
            }
            else if(editorMode == 2)
            {
                button3.Enabled = false;
                pozFieldX = e.Location.X / 50;
                pozFieldY = e.Location.Y / 50;
                if(playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16] % 100 == 15)
                {
                    EditTiles edit = new EditTiles(1,playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16],this, pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16);
                    edit.Show();
                }
                if (playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16] % 100 == 16)
                {
                    EditTiles edit = new EditTiles(2, playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16], this, pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16);
                    edit.Show();
                }
            }
            else if(editorMode == 3)
            {
                button3.Enabled = false;
                pozFieldX = e.Location.X / 50;
                pozFieldY = e.Location.Y / 50;
                if (playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16] == 13)
                {
                    startBlockPlaced = false;
                }
                if (pozFieldX + shiftedRight * 24 <= pozEndX + 1 && pozFieldX + shiftedRight * 24 >= pozEndX - 1 && pozFieldY + shiftedDown * 16 <= pozEndY + 1 && pozFieldY + shiftedDown * 16 >= pozEndY - 1)
                {
                    endBlockPlaced = false;
                    for (int i = pozEndX - 1; i <= pozEndX + 1; i++)
                    {
                        for (int j = pozEndY - 1; j <= pozEndY + 1; j++)
                        {
                            playingField[i, j] = 0;
                        }
                    }
                    pozEndX = -1;
                    pozEndY = -1;
                }
                playingField[pozFieldX + shiftedRight * 24, pozFieldY + shiftedDown * 16] = 0;
                panel1.Refresh();
            }
        }

        private void panel2_MouseClick(object sender, MouseEventArgs e)
        {
            if(e.Location.X >= 100 && e.Location.X <= 475 && e.Location.Y > 5 && e.Location.Y < 120 && editorMode == 1)
            {
                if((e.Location.X - 100) % 65 <= 50 && (e.Location.Y - 5) % 65 <= 50)
                {
                    if (((pozEditorX == -1 && pozEditorY == -1) || (pozEditorX != (e.Location.X - 100) / 65 || pozEditorY != (e.Location.Y - 5) / 65)) && !((e.Location.Y - 5) / 65 != 0 && crtPageEditor >= 1))
                    {
                        pozEditorX = (e.Location.X - 100) / 65;
                        pozEditorY = (e.Location.Y - 5) / 65;
                    }
                    else
                    {
                        pozEditorX = -1;
                        pozEditorY = -1;
                    }
                    panel2.Refresh();
                }
            }
            if(e.Location.X >= 10 && e.Location.X <= 60 && e.Location.Y >= 20 && e.Location.Y <= 105 && crtPageEditor > 0)
            {
                crtPageEditor--;
                pozEditorX = -1;
                pozEditorY = -1;
                panel2.Refresh();
            }
            else if (e.Location.X >= 515 && e.Location.X <= 565 && e.Location.Y >= 20 && e.Location.Y <= 105 && crtPageEditor < 1)
            {
                crtPageEditor++;
                pozEditorX = -1;
                pozEditorY = -1;
                panel2.Refresh();
            }
        }
    }
}
