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
    public partial class EditTiles : Form
    {
        Font normal = new Font(FontFamily.GenericSansSerif, 24);
        List<int> base2 = new List<int>();
        int numTile, typeTile, i, j, hasIce = 0, layers = 1, ok = 0;
        Brush gameRed = new SolidBrush(Color.Red);
        Brush gameBlue = new SolidBrush(Color.Blue);
        Brush gameGreen = new SolidBrush(Color.LawnGreen);
        Brush gameYellow = new SolidBrush(Color.Yellow);

        Brush iceBlue = new SolidBrush(Color.FromArgb(255, 0, 255, 255));
        Brush tile1Brown = new SolidBrush(Color.FromArgb(255, 128, 97, 15));
        Brush tile2Brown = new SolidBrush(Color.FromArgb(255, 162, 123, 20));
        Brush tile3Brown = new SolidBrush(Color.FromArgb(255, 188, 153, 61));

        Brush grayArrow = new SolidBrush(Color.SlateGray);
        Brush greenArrow = new SolidBrush(Color.Green);
        Brush black = new SolidBrush(Color.Black);
        Brush orangeFire = new SolidBrush(Color.OrangeRed);
        
        TextBox distBox = new TextBox();
        RadioButton green = new RadioButton();
        RadioButton yellow = new RadioButton();
        RadioButton red = new RadioButton();
        RadioButton blue = new RadioButton();
        TextBox layerBox = new TextBox();
        CheckBox iceCheck = new CheckBox();

        CheckBox upRight = new CheckBox();
        CheckBox upMiddle = new CheckBox();
        CheckBox upLeft = new CheckBox();
        CheckBox middleLeft = new CheckBox();
        CheckBox downLeft = new CheckBox();
        CheckBox downMiddle = new CheckBox();
        CheckBox downRight = new CheckBox();
        CheckBox middleRight = new CheckBox();

        CreateLevels frm;
        private int changeDigit(int number, int digit, int poz)
        {
            int pow10 = 1, cn = 1;
            while(cn < poz)
            {
                pow10 *= 10;
                cn++;
            }
            number = number - (number / pow10 % 10) * pow10;
            number = number + digit * pow10;
            return number;
        }
        private List<int> convertToBase2(int number)
        {
            List<int> rest = new List<int>();
            while(number > 0)
            {
                rest.Add(2 - number % 2);
                number = number / 2;
            }
            return rest;
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if(typeTile == 1)
            {
                if (numTile / 100 % 10 == 1)
                {
                    e.Graphics.FillRectangle(tile1Brown, 0, 0, 150, 150);
                }
                else if (numTile / 100 % 10 == 2)
                {
                    e.Graphics.FillRectangle(tile2Brown, 0, 0, 150, 150);
                }
                else if(numTile / 100 % 10 == 3)
                {
                    e.Graphics.FillRectangle(tile3Brown, 0, 0, 150, 150);
                }
                else if(numTile / 100 % 10 == 4)
                {
                    e.Graphics.FillRectangle(iceBlue, 0, 0, 150, 150);
                    e.Graphics.FillRectangle(tile1Brown, 15, 15, 120, 120);
                }
                else if(numTile / 100 % 10 == 5)
                {
                    e.Graphics.FillRectangle(iceBlue, 0, 0, 150, 150);
                    e.Graphics.FillRectangle(tile2Brown, 15, 15, 120, 120);
                }
                else
                {
                    e.Graphics.FillRectangle(iceBlue, 0, 0, 150, 150);
                    e.Graphics.FillRectangle(tile3Brown, 15, 15, 120, 120);
                }
                if (numTile / 1000 % 10 == 1)
                {
                    e.Graphics.FillEllipse(gameGreen, 30, 30, 90, 90);
                }
                else if(numTile / 1000 % 10 == 2)
                {
                    Point[] upTriangle = new Point[] {new Point(30, 120), new Point(120, 120), new Point(75, 30) };
                    e.Graphics.FillPolygon(gameYellow, upTriangle);
                }
                else if (numTile / 1000 % 10 == 3)
                {
                    Point[] downTriangle = new Point[] { new Point(30, 30), new Point(120, 30), new Point(75, 120) };
                    e.Graphics.FillPolygon(gameRed, downTriangle);
                }
                else 
                {
                    e.Graphics.FillRectangle(gameBlue, 30, 30, 90, 90);
                }
            }
            else
            {
                e.Graphics.FillRectangle(black, 0, 0, 150, 150);
                e.Graphics.FillEllipse(grayArrow, 45, 45, 60, 60);
                if (numTile / 100 % 1000 == 255)
                {
                    e.Graphics.FillEllipse(orangeFire, 60, 60, 30, 30);
                }
                else
                {
                    e.Graphics.FillEllipse(greenArrow, 60, 60, 30, 30);
                }
                base2 = convertToBase2(numTile / 100 % 1000);
                Point[] arrowUp = new Point[] { new Point(69, 54), new Point(81, 54), new Point(81, 33), new Point(93, 33), new Point(75, 15), new Point(57, 33), new Point(69, 33) };
                Point[] arrowDown = new Point[] { new Point(69, 96), new Point(81, 96), new Point(81, 117), new Point(93, 117), new Point(75, 135), new Point(57, 117), new Point(69, 117) };
                Point[] arrowLeft = new Point[] { new Point(54, 81), new Point(54, 69), new Point(33, 69), new Point(33, 57), new Point(15, 75), new Point(33, 93), new Point(33, 81) };
                Point[] arrowRight = new Point[] { new Point(96, 81), new Point(96, 69), new Point(117, 69), new Point(117, 57), new Point(135, 75), new Point(117, 93), new Point(117, 81) };
                Point[] arrowUpLeft = new Point[] { new Point(60, 51), new Point(54, 57), new Point(42, 45), new Point(33, 54), new Point(33, 33), new Point(54, 33), new Point(45, 42) };
                Point[] arrowUpRight = new Point[] { new Point(90, 51), new Point(96, 57), new Point(108, 45), new Point(117, 54), new Point(117, 33), new Point(96, 33), new Point(105, 42) };
                Point[] arrowDownLeft = new Point[] { new Point(60, 99), new Point(54, 93), new Point(42, 105), new Point(33, 96), new Point(33, 117), new Point(54, 117), new Point(45, 108) };
                Point[] arrowDownRight = new Point[] { new Point(90, 99), new Point(96, 93), new Point(108, 105), new Point(117, 96), new Point(117, 117), new Point(96, 117), new Point(105, 108) };
                List<Point[]> arrows = new List<Point[]> {arrowUp,arrowUpLeft,arrowLeft,arrowDownLeft,arrowDown,arrowDownRight,arrowRight,arrowUpRight};
                for(int i = 0; i <= base2.Count - 1; i++)
                {
                    if (base2[i] == 1)
                    {
                        e.Graphics.FillPolygon(grayArrow, arrows[i]);
                    }
                }
                if (int.Parse(distBox.Text) < 10)
                {
                    e.Graphics.DrawString(distBox.Text, normal, black, 60, 57);
                }
                else if (int.Parse(distBox.Text) < 100)
                {
                    e.Graphics.DrawString(distBox.Text, normal, black, 51, 57);
                }
                else
                {
                    e.Graphics.DrawString(distBox.Text, normal, black, 42, 57);
                }
            }
        }

        
        public EditTiles(int type, int num, CreateLevels crtForm, int pozX, int pozY)
        {
            i = pozY;
            j = pozX;
            frm = crtForm;
            typeTile = type;
            numTile = num;
            InitializeComponent();
        }
        private void red_CheckedChanged(object sender, EventArgs e)
        {
            if (red.Checked)
            {
                numTile = changeDigit(numTile, 3, 4);
                panel1.Refresh();
            }
        }
        private void blue_CheckedChanged(object sender, EventArgs e)
        {
            if (blue.Checked)
            {
                numTile = changeDigit(numTile, 4, 4);
                panel1.Refresh();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (typeTile == 2)
            {
                try
                {
                    if (int.Parse(distBox.Text) <= 960)
                    {
                        numTile = numTile % 100000 + int.Parse(distBox.Text) * 100000;
                        frm.changeFieldValue(i, j, numTile);
                    }
                    else
                    {
                        MessageBox.Show("The arrow cannot travel more than 960 tiles!");
                    }
                }
                catch
                {
                    MessageBox.Show("Put a number without decimals in the text box!");
                }
            }
            else {
                frm.changeFieldValue(i, j, numTile);
            }
            this.Close();
        }
        private void iceCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (iceCheck.Checked)
            {
                hasIce = 3;
                numTile = changeDigit(numTile, layers + hasIce, 3);
                panel1.Refresh();
            }
            else
            {
                hasIce = 0;
                numTile = changeDigit(numTile, layers + hasIce, 3);
                panel1.Refresh();
            }
        }
        private void upLeft_CheckedChanged(object sender, EventArgs e)
        {
            if (upLeft.Checked)
            {
                numTile += 200;
            }
            else
            {
                numTile -= 200;
                if (numTile / 100 % 1000 == 0)
                {
                    upLeft.Checked = true;
                    MessageBox.Show("You cannot turn off all the arrows!");
                }
            }
            panel1.Refresh();
        }
        private void upMiddle_CheckedChanged(object sender, EventArgs e)
        {
            if (upMiddle.Checked)
            {
                numTile += 100;
            }
            else 
            {
                numTile -= 100;
                if(numTile / 100 % 1000 == 0)
                {
                    upMiddle.Checked = true;
                    MessageBox.Show("You cannot turn off all the arrows!");
                }
            }
            panel1.Refresh();
        }
        private void upRight_CheckedChanged(object sender, EventArgs e)
        {
            if (upRight.Checked)
            {
                numTile += 12800;
            }
            else
            {
                numTile -= 12800;
                if (numTile / 100 % 1000 == 0)
                {
                    upRight.Checked = true;
                    MessageBox.Show("You cannot turn off all the arrows!");
                }
            }
            panel1.Refresh();
        }
        private void middleRight_CheckedChanged(object sender, EventArgs e)
        {
            if (middleRight.Checked)
            {
                numTile += 6400;
            }
            else
            {
                numTile -= 6400;
                if (numTile / 100 % 1000 == 0)
                {
                    middleRight.Checked = true;
                    MessageBox.Show("You cannot turn off all the arrows!");
                }
            }
            panel1.Refresh();
        }
        private void downRight_CheckedChanged(object sender, EventArgs e)
        {
            if (downRight.Checked)
            {
                numTile += 3200;
            }
            else
            {
                numTile -= 3200;
                if (numTile / 100 % 1000 == 0)
                {
                    downRight.Checked = true;
                    MessageBox.Show("You cannot turn off all the arrows!");
                }
            }
            panel1.Refresh();
        }
        private void downMiddle_CheckedChanged(object sender, EventArgs e)
        {
            if (downMiddle.Checked)
            {
                numTile += 1600;
            }
            else
            {
                numTile -= 1600;
                if (numTile / 100 % 1000 == 0)
                {
                    downMiddle.Checked = true;
                    MessageBox.Show("You cannot turn off all the arrows!");
                }
            }
            panel1.Refresh();
        }
        private void downLeft_CheckedChanged(object sender, EventArgs e)
        {
            if (downLeft.Checked)
            {
                numTile += 800;
            }
            else
            {
                numTile -= 800;
                if (numTile / 100 % 1000 == 0)
                {
                    downLeft.Checked = true;
                    MessageBox.Show("You cannot turn off all the arrows!");
                }
            }
            panel1.Refresh();
        }
        private void middleLeft_CheckedChanged(object sender, EventArgs e)
        {
            if (middleLeft.Checked)
            {
                numTile += 400;
            }
            else
            {
                numTile -= 400;
                if (numTile / 100 % 1000 == 0)
                {
                    middleLeft.Checked = true;
                    MessageBox.Show("You cannot turn off all the arrows!");
                }
            }
            panel1.Refresh();
        }
        private void layerButton_Click(object sender, EventArgs e)
        {
            try
            {
                int copyLayers = layers;
                layers = int.Parse(layerBox.Text);
                if(layers >= 1 && layers <= 3)
                {
                    numTile = changeDigit(numTile, layers + hasIce, 3);
                    panel1.Refresh();
                }
                else
                {
                    MessageBox.Show("You need to put a number between 1 and 3.");
                    layers = copyLayers;
                }
            }
            catch
            {
                MessageBox.Show("You need to put a number between 1 and 3.");
            }
        }
        private void yellow_CheckedChanged(object sender, EventArgs e)
        {
            if (yellow.Checked)
            {
                numTile = changeDigit(numTile, 2, 4);
                panel1.Refresh();
            }
        }
        private void green_CheckedChanged(object sender, EventArgs e)
        {
            if (green.Checked)
            {
                numTile = changeDigit(numTile, 1, 4);
                panel1.Refresh();
            }
        }
        private void distBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (int.Parse(distBox.Text) <= 960)
                {
                    panel1.Refresh();
                }
            }
            catch
            {

            }
        }
        private void EditTiles_Load(object sender, EventArgs e)
        {
            if(typeTile == 1)
            {
                Label descElem = new Label();
                descElem.AutoSize = true;
                descElem.Text = "Select the color of the game piece in the tile:";
                descElem.ForeColor = Color.White;
                descElem.Location = new Point(12, 12);
                this.Controls.Add(descElem);
                
                blue.Location = new Point(12, 32);
                blue.Text = "Blue";
                blue.ForeColor = Color.White;
                blue.CheckedChanged += blue_CheckedChanged;
                this.Controls.Add(blue);
                
                red.Location = new Point(142, 32);
                red.Text = "Red";
                red.ForeColor = Color.White;
                red.CheckedChanged += red_CheckedChanged;
                this.Controls.Add(red);
                
                yellow.Location = new Point(12, 72);
                yellow.Text = "Yellow";
                yellow.ForeColor = Color.White;
                yellow.CheckedChanged += yellow_CheckedChanged;
                this.Controls.Add(yellow);
                
                green.Location = new Point(142, 72);
                green.Text = "Green";
                green.ForeColor = Color.White;
                green.Checked = true;
                green.CheckedChanged += green_CheckedChanged;
                this.Controls.Add(green);

                Label descLayers = new Label();
                descLayers.AutoSize = true;
                descLayers.Text = "Write the number of layers of the tile:";
                descLayers.ForeColor = Color.White;
                descLayers.Location = new Point(12, 122);
                this.Controls.Add(descLayers);

                layerBox.Location = new Point(12, 152);
                this.Controls.Add(layerBox);

                Button layerButton = new Button();
                layerButton.Location = new Point(142, 152);
                layerButton.Text = "Confirm number";
                layerButton.BackColor = Color.YellowGreen;
                layerButton.ForeColor = Color.White;
                layerButton.Click += layerButton_Click;
                this.Controls.Add(layerButton);

                iceCheck.Location = new Point(12, 182);
                iceCheck.Text = "Ice";
                iceCheck.ForeColor = Color.White;
                iceCheck.CheckedChanged += iceCheck_CheckedChanged;
                this.Controls.Add(iceCheck);
            }
            else
            {
                Label descElem = new Label();
                descElem.AutoSize = true;
                descElem.Text = "Select which of the arrows you want:";
                descElem.ForeColor = Color.White;
                descElem.Location = new Point(12, 12);
                this.Controls.Add(descElem);

                upLeft.Location = new Point(12, 36);
                upLeft.Text = "Up left";
                upLeft.ForeColor = Color.White;
                upLeft.CheckedChanged += upLeft_CheckedChanged;
                this.Controls.Add(upLeft);

                upMiddle.Location = new Point(132, 36);
                upMiddle.Text = "Up middle";
                upMiddle.ForeColor = Color.White;
                upMiddle.CheckedChanged += upMiddle_CheckedChanged;
                this.Controls.Add(upMiddle);

                upRight.Location = new Point(252, 36);
                upRight.Text = "Up right";
                upRight.ForeColor = Color.White;
                upRight.CheckedChanged += upRight_CheckedChanged;
                this.Controls.Add(upRight);

                downLeft.Location = new Point(12, 108);
                downLeft.Text = "Down left";
                downLeft.ForeColor = Color.White;
                downLeft.CheckedChanged += downLeft_CheckedChanged;
                this.Controls.Add(downLeft);

                downMiddle.Location = new Point(132, 108);
                downMiddle.Text = "Down middle";
                downMiddle.ForeColor = Color.White;
                downMiddle.CheckedChanged += downMiddle_CheckedChanged;
                this.Controls.Add(downMiddle);

                downRight.Location = new Point(252, 108);
                downRight.Text = "Down right";
                downRight.ForeColor = Color.White;
                downRight.CheckedChanged += downRight_CheckedChanged;
                this.Controls.Add(downRight);

                middleLeft.Location = new Point(12, 72);
                middleLeft.Text = "Middle left";
                middleLeft.ForeColor = Color.White;
                middleLeft.CheckedChanged += middleLeft_CheckedChanged;
                this.Controls.Add(middleLeft);

                middleRight.Location = new Point(252, 72);
                middleRight.Text = "Middle right";
                middleRight.ForeColor = Color.White;
                middleRight.CheckedChanged += middleRight_CheckedChanged;
                this.Controls.Add(middleRight);

                Label distLabel = new Label();
                distLabel.AutoSize = true;
                distLabel.Text = "Edit how many tiles do the arrows travel:";
                distLabel.ForeColor = Color.White;
                distLabel.Location = new Point(12, 150);
                this.Controls.Add(distLabel);

                distBox.Location = new Point(12, 180);
                distBox.Text = (numTile / 100000).ToString();
                distBox.TextChanged += distBox_TextChanged;
                this.Controls.Add(distBox);

                List<CheckBox> checkBoxes = new List<CheckBox>() { upMiddle, upLeft, middleLeft, downLeft, downMiddle, downRight, middleRight, upRight };
                base2 = convertToBase2(numTile / 100 % 1000);
                int pow2 = 1;
                for (int i = 0; i <= base2.Count - 1; i++)
                {
                    if (base2[i] == 1)
                    {
                        checkBoxes[i].Checked = true;
                        numTile -= 100 * pow2;
                    }
                    pow2 = pow2 * 2;
                }
            }
        }
    }
}
