using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.Runtime.InteropServices.ComTypes;
using System.IO;
using WMPLib;
namespace _4_elements_revamped
{
    public partial class PlayLevel : Form
    {
        WindowsMediaPlayer player = new WindowsMediaPlayer();
        Button uploadLevel;
        
        Font big = new Font(FontFamily.GenericSansSerif, 100);
        Font medium = new Font(FontFamily.GenericSansSerif, 16);
        Font normal = new Font(FontFamily.GenericSansSerif, 8);

        Pen thinRust = new Pen(Color.FromArgb(255, 51, 41, 14));
        Pen thinWhite = new Pen(Color.White);
        Pen thickgreen = new Pen(Color.LawnGreen, 5);
        Pen thickdarkgreen = new Pen(Color.DarkGreen, 5);
        Pen thickblue = new Pen(Color.Blue, 5);
        Pen lineRed = new Pen(Color.Red, 5);

        Pen airBlue = new Pen(Color.DeepSkyBlue, 2);
        Pen thickAirBlue = new Pen(Color.DeepSkyBlue, 6);
        Pen fireRed = new Pen(Color.Orange, 2);
        Pen thickFireRed = new Pen(Color.Orange, 6);
        Pen waterBlue = new Pen(Color.Aquamarine, 2);
        Pen thickWaterBlue = new Pen(Color.Aquamarine, 6);
        Pen blackPen = new Pen(Color.Black, 2);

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

        Brush iceBlue = new SolidBrush(Color.FromArgb(255, 0, 255, 255));
        Brush tile1Brown = new SolidBrush(Color.FromArgb(255, 128, 97, 15));
        Brush tile2Brown = new SolidBrush(Color.FromArgb(255, 162, 123, 20));
        Brush tile3Brown = new SolidBrush(Color.FromArgb(255, 188, 153, 61));
        Brush grayStone = new SolidBrush(Color.FromArgb(255, 55, 57, 57));
        Brush grayArrow = new SolidBrush(Color.SlateGray);
        Brush greenArrow = new SolidBrush(Color.Green);
        Brush rustBrown = new SolidBrush(Color.FromArgb(255, 130, 84, 34));

        Brush black = new SolidBrush(Color.Black);
        Brush white = new SolidBrush(Color.White);
        Brush timerGreen = new SolidBrush(Color.LimeGreen);
        CreateLevels last;
        PlayMenu last2;
        bool countdown = true, last15 = false, loss = false, formationExists = false, formationPossible = false, timeMessageUp = false, clicked = false, altarReached = false, won = false, isLiquidActive = false, init = true, swap1 = false, officialLevel = false;
        int timeLimit, elementType,shiftedDown=0,shiftedRight=0,startTime=0,lastX,lastY,xSwap1 = -1,ySwap1 = -1;
        float time = 0, timeLimitF, timeConstant;
        int[,] playingField;
        int[,] origPlayingField = new int[1000, 1000];
        int[,] elements = new int[1000, 1000];
        int[,] liquidMatrix = new int[1000, 1000];
        int[,] origElements = new int[1000, 1000];
        int[] refMaxY = new int[1000];
        int[] refMinY = new int[1000];
        int[] upArrowY = new int[1000];
        int[] downArrowY = new int[1000];
        List<int> base2 = new List<int>();
        string imagePath,soundName;
        List<int> formationX = new List<int>();
        List<int> formationY = new List<int>();
        List<int> arrowX = new List<int>();
        List<int> arrowY = new List<int>();
        List<int> arrowDirection = new List<int>();
        List<int> arrowStep = new List<int>();
        List<int> arrowStepReverse = new List<int>();
        List<int> refColumns = new List<int>();
        List<int> verticalArrowX = new List<int>();
        List<int> origArrowY = new List<int>();
        List<bool> lastVArrow = new List<bool>();
        int score = 0, longestChain = 0, tilesDestroyed = 0, shovelFill = 0, bombFill = 0, swapFill = 0, shuffleFill = 0, powerupSelected = 0;

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 1000; i++)
            {
                for (int j = 0; j < 1000; j++)
                {
                    if (((playingField[j, i] >= 1 && playingField[j, i] <= 6) || playingField[j, i] == 13 || playingField[j, i] == 18) && elements[j, i] != -1)
                    {
                        origElements[j, i] = -2;
                    }
                }
            }
            timer2.Stop();
            panel1.Refresh();
            countdown = true;
            time = 0;
            startTime = 0;
            tilesDestroyed = 0;
            longestChain = 0;
            score = 0;
            resetField();
            refreshField();
            timer1.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            player.controls.stop();
            this.Close();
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

        private void panel3_MouseClick(object sender, MouseEventArgs e)
        {
            if(e.X > 25 && e.X < 125 && e.Y > 25 && e.Y < 125 && powerupSelected != 1 && shovelFill == 25)
            {
                powerupSelected = 1;
            }
            else if(e.X > 275 && e.X < 375 && e.Y > 25 && e.Y < 125 && powerupSelected != 2 && bombFill == 25) 
            {
                powerupSelected = 2;
            }
            else if (e.X > 525 && e.X < 625 && e.Y > 25 && e.Y < 125 && powerupSelected != 3 && swapFill == 25)
            {
                powerupSelected = 3;
            }
            else if (e.X > 775 && e.X < 875 && e.Y > 25 && e.Y < 125 && powerupSelected != 4 && shuffleFill == 25)
            {
                powerupSelected = 4;
            }
            else
            {
                powerupSelected = 0;
            }
            panel3.Refresh();
        }

        void eliminateLayerNormal(int j, int i)
        {
            if (playingField[j, i] % 100 == 15)
            {
                playingField[j, i] = playingField[j, i] / 100 % 10;
            }
            if (playingField[j, i] == 1)
            {
                playingField[j, i] = 18;
            }
            else if (playingField[j, i] == 2 || playingField[j, i] == 3)
            {
                playingField[j, i]--;
            }
            else if (playingField[j,i] >= 4 && playingField[j,i] <= 6)
            {
                playingField[j, i] = playingField[j, i] - 3;
            }
        }
        
        void eliminateLayerBlast(int j, int i)
        {
            if (playingField[j,i] % 100 == 15)
            {
                playingField[j,i] = playingField[j,i] / 100 % 10;
            }
            if (playingField[j, i] >= 4 && playingField[j, i] <= 6)
            {
                playingField[j, i] = playingField[j, i] - 3;
            }
            if (playingField[j, i] == 1)
            {
                playingField[j, i] = 18;
            }
            else if (playingField[j, i] == 2 || playingField[j, i] == 3)
            {
                playingField[j, i]--;
            }
        }
        void eliminateLayerArrow(int j, int i)
        {
            if (playingField[j, i] % 100 == 17)
            {
                playingField[j, i] = 18;
            }
            if (playingField[j, i] % 100 == 15)
            {
                playingField[j, i] = playingField[j, i] / 100 % 10;
            }
            if (playingField[j, i] >= 4 && playingField[j, i] <= 6)
            {
                playingField[j, i] = playingField[j, i] - 3;
            }
            if (playingField[j, i] == 1)
            {
                playingField[j, i] = 18;
            }
            else if (playingField[j, i] == 2 || playingField[j, i] == 3)
            {
                playingField[j, i]--;
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(gameGreen, 25, 125 - shovelFill * 4, 100, shovelFill * 4);
            if (powerupSelected != 1)
            {
                e.Graphics.DrawRectangle(blackPen, 25, 25, 100, 100);
            }
            else
            {
                e.Graphics.DrawRectangle(thickdarkgreen, 25, 25, 100, 100);
            }
            e.Graphics.DrawImage(Image.FromFile(Environment.CurrentDirectory + "\\PowerupImages\\shovel.png"), 25, 25, 100, 100);

            e.Graphics.FillRectangle(gameRed, 275, 125 - bombFill * 4, 100, bombFill * 4);
            if (powerupSelected != 2)
            {
                e.Graphics.DrawRectangle(blackPen, 275, 25, 100, 100);
            }
            else
            {
                e.Graphics.DrawRectangle(thickdarkgreen, 275, 25, 100, 100);
            }
            e.Graphics.DrawImage(Image.FromFile(Environment.CurrentDirectory + "\\PowerupImages\\bomb.png"), 275, 25, 100, 100);

            e.Graphics.FillRectangle(gameYellow, 525, 125 - swapFill * 4, 100, swapFill * 4);
            if (powerupSelected != 3)
            {
                e.Graphics.DrawRectangle(blackPen, 525, 25, 100, 100);
            }
            else
            {
                e.Graphics.DrawRectangle(thickdarkgreen, 525, 25, 100, 100);
            }
            e.Graphics.DrawImage(Image.FromFile(Environment.CurrentDirectory + "\\PowerupImages\\swap.png"), 525, 25, 100, 100);

            e.Graphics.FillRectangle(gameBlue, 775, 125 - shuffleFill * 4, 100, shuffleFill * 4);
            if (powerupSelected != 4)
            {
                e.Graphics.DrawRectangle(blackPen, 775, 25, 100, 100);
            }
            else
            {
                e.Graphics.DrawRectangle(thickdarkgreen, 775, 25, 100, 100);
            }
            e.Graphics.DrawImage(Image.FromFile(Environment.CurrentDirectory + "\\PowerupImages\\shuffle.png"), 775, 25, 100, 100);
        }

        public void nextArrowStep()
        {
            lastVArrow.Clear();
            verticalArrowX.Clear();
            refColumns.Clear();
            origArrowY.Clear();
            bool adaugat = false;
            for(int i = 0; i < arrowX.Count; i++)
            {
                adaugat = false;
                if (arrowDirection[i] != 1 && arrowDirection[i] != 5)
                {
                    
                    if (!refColumns.Contains(arrowX[i]))
                    {
                        refColumns.Add(arrowX[i]);
                        refMaxY[arrowX[i]] = arrowY[i];
                        refMinY[arrowX[i]] = arrowY[i];
                    }
                    else
                    {
                        refMaxY[arrowX[i]] = Math.Max(refMaxY[arrowX[i]], arrowY[i]);
                        refMinY[arrowX[i]] = Math.Min(refMinY[arrowX[i]], arrowY[i]);
                    }
                }
                if (arrowDirection[i] == 1)
                {
                    adaugat = true;
                    verticalArrowX.Add(arrowX[i]);
                    origArrowY.Add(arrowY[i] + arrowStepReverse[i] + 1);
                    upArrowY[verticalArrowX.Count - 1] = arrowY[i];
                    downArrowY[verticalArrowX.Count - 1] = -7;
                    if (arrowStep[i] == 0)
                    {
                        lastVArrow.Add(true);
                    }
                    else
                    {
                        lastVArrow.Add(false);
                    }
                }
                if(arrowDirection[i] == 5)
                {
                    if (!adaugat)
                    {
                        verticalArrowX.Add(arrowX[i]);
                        origArrowY.Add(arrowY[i] - arrowStepReverse[i] - 1);
                        if (arrowStep[i] == 0)
                        {
                            lastVArrow.Add(true);
                        }
                        else
                        {
                            lastVArrow.Add(false);
                        }
                    }
                    else
                    {
                        upArrowY[verticalArrowX.Count - 1] = -7;
                    }
                    downArrowY[verticalArrowX.Count - 1] = arrowY[i];
                }
                if (arrowDirection[i] == 1)
                {
                    arrowY[i]--;
                }
                else if(arrowDirection[i] == 2)
                {
                    arrowX[i]--;
                    arrowY[i]--;
                }
                else if(arrowDirection[i] == 3){
                    arrowX[i]--;
                }
                else if(arrowDirection[i] == 4)
                {
                    arrowX[i]--;
                    arrowY[i]++;
                }
                else if(arrowDirection[i] == 5){
                    arrowY[i]++;
                }
                else if (arrowDirection[i] == 6)
                {
                    arrowX[i]++;
                    arrowY[i]++;
                }
                else if (arrowDirection[i] == 7)
                {
                    arrowX[i]++;
                }
                else if (arrowDirection[i] == 8)
                {
                    arrowX[i]++;
                    arrowY[i]--;
                }
                if (arrowY[i] < 0 || arrowX[i] < 0 || arrowX[i] >= 960 || arrowY[i] >= 960 || arrowStep[i] <= 0)
                {
                    //MessageBox.Show(arrowDirection[i].ToString());
                    arrowX.RemoveAt(i);
                    arrowY.RemoveAt(i);
                    arrowStep.RemoveAt(i);
                    arrowStepReverse.RemoveAt(i);
                    arrowDirection.RemoveAt(i);
                }
                else
                {
                    elements[arrowX[i], arrowY[i]] = 0;
                    arrowStep[i]--;
                    arrowStepReverse[i]++;
                    eliminateLayerArrow(arrowX[i], arrowY[i]);
                }
            }
            for(int j = 0; j < refColumns.Count; j++)
            {
                int j2 = refColumns[j];
                int i = refMaxY[j2], mini = refMinY[j2], meroare = 1, ok = 0;
                while (ok == 0)
                {
                    meroare = 1;
                    ok = 1;
                    for (int k = i - 1; k >= Math.Max(mini - meroare, 0); k--)
                    {
                        if (elements[j2, k + 1] == 0 && elements[j2, k] != 0 && !((playingField[j2, k] >= 4 && playingField[j2, k] <= 6) || playingField[j2, k] == 14 || playingField[j2, k] % 100 == 16 || playingField[j2, k] == 17 || playingField[j2, k] == 0 || playingField[j2, k] == -1 || playingField[j2, k + 1] == 0 || playingField[j2, k + 1] == -1))
                        {
                            ok = 0;
                            meroare++;
                            elements[j2, k + 1] = elements[j2, k];
                            elements[j2, k] = 0;
                        }
                    }
                }
                for (int k = refMaxY[j2]; k >= 0; k--)
                {
                    if (elements[j2, k] == 0 && !((playingField[j2, k] >= 4 && playingField[j2, k] <= 6) || playingField[j2, k] == 14 || playingField[j2, k] % 100 == 16 || playingField[j2, k] == 17 || playingField[j2, k] == 0 || playingField[j2, k] == -1))
                    {
                        origElements[j2, k] = -2;
                    }
                }
                refreshField();
            }
            for(int j2 = 0; j2 < verticalArrowX.Count; j2++)
            {
                int j = verticalArrowX[j2];
                int imin = upArrowY[j2], imax = downArrowY[j2], i = origArrowY[j2], ok = 0;
                if (imin >= 0 && (playingField[j, imin] == 0 || playingField[j, imin] == -1 || lastVArrow[j2]))
                {
                    ok = 0;
                    while (ok == 0)
                    {
                        ok = 1;
                        for (int k = i; k >= Math.Max(imin, 0); k--)
                        {
                            if (elements[j, k + 1] == 0 && elements[j, k] != 0 && !((playingField[j, k] >= 4 && playingField[j, k] <= 6) || playingField[j, k] == 14 || playingField[j, k] % 100 == 16 || playingField[j, k] == 17 || playingField[j, k] == 0 || playingField[j, k] == -1 || playingField[j, k + 1] == 0 || playingField[j, k + 1] == -1))
                            {
                                ok = 0;
                                elements[j, k + 1] = elements[j, k];
                                elements[j, k] = 0;
                            }
                        }
                    }
                    for (int k = i; k >= Math.Max(imin, 0); k--)
                    {
                        if (elements[j, k] == 0 && !((playingField[j, k] >= 4 && playingField[j, k] <= 6) || playingField[j, k] == 14 || playingField[j, k] % 100 == 16 || playingField[j, k] == 17 || playingField[j, k] == 0 || playingField[j, k] == -1))
                        {
                            origElements[j, k] = -2;
                        }
                    }
                    refreshField();
                }
                if(imax >= 0 && (playingField[j, imax] == 0 || playingField[j, imax] == -1 || lastVArrow[j2]))
                {
                    ok = 0;
                    while (ok == 0)
                    {
                        ok = 1;
                        for (int k = imax; k >= Math.Max(i, 0); k--)
                        {
                            if (elements[j, k + 1] == 0 && elements[j, k] != 0 && !((playingField[j, k] >= 4 && playingField[j, k] <= 6) || playingField[j, k] == 14 || playingField[j, k] % 100 == 16 || playingField[j, k] == 17 || playingField[j, k] == 0 || playingField[j, k] == -1 || playingField[j, k + 1] == 0 || playingField[j, k + 1] == -1))
                            {
                                ok = 0;
                                elements[j, k + 1] = elements[j, k];
                                elements[j, k] = 0;
                            }
                        }
                    }
                    for (int k = imax; k >= Math.Max(i, 0); k--)
                    {
                        if (elements[j, k] == 0 && !((playingField[j, k] >= 4 && playingField[j, k] <= 6) || playingField[j, k] == 14 || playingField[j, k] % 100 == 16 || playingField[j, k] == 17 || playingField[j, k] == 0 || playingField[j, k] == -1))
                        {
                            origElements[j, k] = -2;
                        }
                    }
                    refreshField();
                }
                
            }
            for(int i = 0; i < arrowX.Count; i++)
            {
                if (playingField[arrowX[i], arrowY[i]] % 100 == 16)
                {
                    List<int> arrowD = convertToBase2(playingField[arrowX[i], arrowY[i]] / 100 % 1000);
                    for (int k = 0; k < arrowD.Count; k++)
                    {
                        //MessageBox.Show(arrowD[k])
                        if (arrowD[k] == 1)
                        {
                            arrowX.Add(arrowX[i]);
                            arrowY.Add(arrowY[i]);
                            arrowDirection.Add(k + 1);
                            arrowStep.Add(playingField[arrowX[i], arrowY[i]] / 100000);
                            arrowStepReverse.Add(0);
                        }
                    }
                    playingField[arrowX[i], arrowY[i]] = 18;
                }
            }
        }
        private void refreshLiquid()
        {
            isLiquidActive = false;
            for (int i = 0; i < 1000; i++)
            {
                for (int j = 0; j < 1000; j++)
                {
                    if (playingField[j, i] == 18 && liquidMatrix[j,i] == -1)
                    {
                        liquidMatrix[j, i] = 0;
                    }
                    if (liquidMatrix[j,i] == 0)
                    {
                        if(i > 0 && liquidMatrix[j,i-1] == 1)
                        {
                            liquidMatrix[j, i] = -2;
                            isLiquidActive = true;
                        }
                        else if(j > 0 && liquidMatrix[j-1,i] == 1)
                        {
                            liquidMatrix[j, i] = -2;
                            isLiquidActive = true;
                        }
                        else if(i < 999 && liquidMatrix[j, i + 1] == 1)
                        {
                            liquidMatrix[j,i] = -2;
                            isLiquidActive = true;
                        }
                        else if(j < 999 && liquidMatrix[j + 1,i] == 1)
                        {
                            liquidMatrix[j, i] = -2;
                            isLiquidActive = true;
                        }
                    }
                }
            }
            for (int i = 0; i < 1000; i++)
            {
                for (int j = 0; j < 1000; j++)
                {
                    if (liquidMatrix[j,i] == -2)
                    {
                        liquidMatrix[j, i] = 1;
                    }
                    if (liquidMatrix[j, i] == 1 && playingField[j, i] == 14)
                    {
                        altarReached = true;
                        timer2.Stop();
                    }
                    if (liquidMatrix[j,i] == 1 && playingField[j,i] % 100 == 16)
                    {
                        List<int> arrowD = convertToBase2(playingField[j, i] / 100 % 1000);
                        for(int k = 0; k < arrowD.Count; k++)
                        {
                            //MessageBox.Show(arrowD[k])
                            if (arrowD[k] == 1)
                            {
                                arrowX.Add(j);
                                arrowY.Add(i);
                                arrowDirection.Add(k + 1);
                                arrowStep.Add(playingField[j,i] / 100000);
                                arrowStepReverse.Add(0);
                            }
                        }
                        playingField[j, i] = 18;
                    }
                }
            }
        }
        private void finishFormation()
        {
            int[] maxY = new int[1001];
            int maxX = -1, minX = 10001;
            int blastRadius = Math.Min((formationX.Count - 3) / 2,5);
            if(blastRadius == 0)
            {
                blastRadius = -1;
            }
            if (elements[formationX[0], formationY[0]] == 1)
            {
                shovelFill = Math.Min(shovelFill + formationY.Count, 25); 
            }
            if (elements[formationX[0], formationY[0]] == 3)
            {
                bombFill = Math.Min(bombFill + formationY.Count, 25);
            }
            if (elements[formationX[0], formationY[0]] == 2)
            {
                swapFill = Math.Min(swapFill + formationY.Count, 25);
            }
            if (elements[formationX[0], formationY[0]] == 4)
            {
                shuffleFill = Math.Min(shuffleFill + formationY.Count, 25);
            }
            score = score + formationX.Count * formationX.Count / 2;
            longestChain = Math.Max(longestChain, formationX.Count);
            for(int i = 0; i < formationX.Count; i++)
            {
                maxX = Math.Max(maxX, formationX[i]);
                minX = Math.Min(minX, formationX[i]);
                if (!(playingField[formationX[i], formationY[i]] >= 4 && playingField[formationX[i], formationY[i]] <= 6) && !(playingField[formationX[i], formationY[i]] % 100 == 15 && playingField[formationX[i], formationY[i]] / 100 % 10 >= 4 && playingField[formationX[i], formationY[i]] / 100 % 10 <= 6))
                {
                    maxY[formationX[i]] = Math.Max(maxY[formationX[i]], formationY[i]);
                    elements[formationX[i], formationY[i]] = 0;
                }
                int lastf = playingField[formationX[i], formationY[i]];
                eliminateLayerNormal(formationX[i], formationY[i]);
                if (playingField[formationX[i], formationY[i]] == 18 && lastf != 18)
                {
                    tilesDestroyed++;
                }
            }
            
            for(int i = Math.Max(lastY - blastRadius,0); i <= Math.Min(lastY + blastRadius,959); i++)
            {
                for (int j = Math.Max(lastX - (blastRadius - Math.Abs(lastY - i)),0); j <= Math.Min(lastX + (blastRadius - Math.Abs(lastY - i)),959); j++)
                {
                    maxX = Math.Max(maxX, j);
                    minX = Math.Min(minX, j);
                    if (playingField[j, i] != 0)
                    {
                        maxY[j] = Math.Max(maxY[j], i);
                    }
                    int lastf = playingField[j, i];
                    eliminateLayerBlast(j, i);
                    elements[j, i] = 0;
                    if (playingField[j, i] == 18 && lastf != 18)
                    {
                        tilesDestroyed++;
                    }
                } 
            }
            Random randomizer = new Random();
            for(int j = minX; j <= maxX; j++)
            {
                int i = maxY[j], ok = 0, mini = maxY[j];
                while (ok >= 0 && i >= 0)
                {
                    if (elements[j,i] == 0 && ok == 0)
                    {
                        ok = 1;
                    }
                    if ((playingField[j,i] >= 4 && playingField[j,i] <= 6) || playingField[j,i] == 14 || playingField[j,i] % 100 == 16 || playingField[j,i] == 17 || playingField[j,i]==0)
                    {
                        if (playingField[j, i] == 14)
                        {
                            mini = i + 2;
                        }
                        else
                        {
                            mini = i + 1;
                        }
                        ok--;
                    }
                    i--;
                }
                if(i < 0)
                {
                    mini = 0;
                }
                ok = 0;
                while (ok == 0) { 
                    ok = 1;
                    for(int k = maxY[j] - 1; k >= mini; k--)
                    {
                        if (elements[j, k + 1] == 0 && elements[j, k] != 0 && !((playingField[j, k] >= 4 && playingField[j, k] <= 6) || playingField[j, k] == 14 || playingField[j, k] % 100 == 16 || playingField[j, k] == 17 || playingField[j, k] == 0 || playingField[j, k] == -1 || playingField[j, k + 1] == -1 || playingField[j, k + 1] == 0 || playingField[j,k+1] == 17 || playingField[j,k+1] % 100 == 16))
                        {
                            elements[j, k + 1] = elements[j, k];
                            elements[j, k] = 0;
                            ok = 0;
                        }
                    }
                }
                for (int k = maxY[j]; k >= mini; k--)
                {
                    if (elements[j, k] == 0 && !((playingField[j, k] >= 4 && playingField[j, k] <= 6) || playingField[j, k] == 14 || playingField[j, k] % 100 == 16 || playingField[j, k] == 17 || playingField[j, k] == 0 || playingField[j, k] == -1))
                    {
                        origElements[j, k] = -2;
                    }
                }
            }
            refreshField();
            timer3.Start();
            refreshLiquid();
            panel3.Refresh();
        }
        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !countdown && !altarReached)
            {
                formationX.Clear();
                formationY.Clear();
                clicked = true;
                formationX.Add(e.X / 50 + shiftedRight * 24);
                formationY.Add(e.Y / 50 + shiftedDown * 16);
                lastX = e.X / 50 + shiftedRight * 24;
                lastY = e.Y / 50 + shiftedDown * 16;
            }
            
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            if (altarReached)
            {
                won = true;
            }
            refreshLiquid();
            if(isLiquidActive == false && arrowX.Count == 0)
            {
                timer3.Stop();
            }
            if (arrowX.Count > 0)
            {
                nextArrowStep();
            }
            panel1.Refresh();
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
       
            if (clicked)
            {
                clicked = false;
                if (formationX.Count >= 3)
                {
                    finishFormation();
                }
                formationX.Clear();
                formationY.Clear();
                panel1.Refresh();
            }
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (clicked)
            {
                if ((e.X / 50 + shiftedRight * 24 != lastX || e.Y / 50 + shiftedDown * 16 != lastY) && Math.Abs(e.X / 50 + shiftedRight * 24 - lastX) + Math.Abs(e.Y / 50 + shiftedDown * 16 - lastY) == 1)
                {
                    bool ok = true;
                    for(int i = 0; i < formationX.Count; i++)
                    {
                        if (formationX[i] == e.X / 50 + shiftedRight * 24 && formationY[i] == e.Y / 50 + shiftedDown * 16)
                        {
                            ok = false;   
                        }
                    }
                    if (!ok || elements[e.X / 50 + shiftedRight * 24,e.Y / 50 + shiftedDown * 16] != elements[lastX, lastY] || elements[e.X / 50 + shiftedRight * 24, e.Y / 50 + shiftedDown * 16] <= 0)
                    {
                        clicked = false;
                        if(formationX.Count >= 3)
                        {
                            finishFormation();
                        }
                        formationX.Clear();
                        formationY.Clear();
                        panel1.Refresh();
                    }
                    else
                    {
                        lastX = e.X / 50 + shiftedRight * 24;
                        lastY = e.Y / 50 + shiftedDown * 16;
                        formationX.Add(lastX);
                        formationY.Add(lastY);
                        panel1.Refresh();
                    }
                }
            }
        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.X >= 500 && e.X <= 710 && e.Y >= 420 && e.Y <= 470 && won)
            {
                if (officialLevel)
                {
                    last2.nextLevel();
                }
                else
                {
                    uploadLevel.Enabled = true;
                }
                player.controls.stop();
                this.Close();
            }
            int xp = 0, yp = 0;
            if(powerupSelected == 1)
            {
                xp = e.X / 50 + shiftedRight * 24;
                yp = e.Y / 50 + shiftedDown * 16;
                if (playingField[xp,yp] >= 1 && playingField[xp,yp] <= 3)
                {
                    tilesDestroyed++;
                    playingField[xp, yp] = 18;
                    shovelFill = 0;
                    panel1.Refresh();
                    timer3.Start();
                }
                powerupSelected = 0;
                panel3.Refresh();
            }
            if(powerupSelected == 2)
            {
                xp = e.X / 50 + shiftedRight * 24;
                yp = e.Y / 50 + shiftedDown * 16;
                int ok2 = 0;
                List<int> mxY = new List<int>();
                for(int i = Math.Max(yp - 2, 0); i <= Math.Min(yp + 2, 959); i++)
                {
                    for(int j = Math.Max(0, xp - (2 - Math.Abs(yp - i))); j <= Math.Min(959, xp + (2 - Math.Abs(yp - i))); j++)
                    {
                        if(i == yp)
                        {
                            mxY.Add(Math.Min((yp + 2 - Math.Abs(xp-j)), 959));
                        }
                        elements[j, i] = 0;
                        if (playingField[j,i] >= 4 && playingField[j,i] <= 6)
                        {
                            playingField[j, i] -= 3;
                        }
                        if ((playingField[j, i] >= 1 && playingField[j, i] <= 6) || playingField[j,i] == 13 || playingField[j,i] == 18)
                        {
                            ok2 = 1;
                        }
                    }
                }
                if (ok2 == 1)
                {
                    int minX = Math.Max(xp - 2, 0), maxX = Math.Min(xp + 2, 959);
                    for (int j = minX; j <= maxX; j++)
                    {
                        int maxY = mxY[j - minX];
                        int i = maxY, ok = 0, mini = maxY;
                        while (ok >= 0 && i >= 0)
                        {
                            if (elements[j, i] == 0 && ok == 0)
                            {
                                ok = 1;
                            }
                            if ((playingField[j, i] >= 4 && playingField[j, i] <= 6) || playingField[j, i] == 14 || playingField[j, i] % 100 == 16 || playingField[j, i] == 17 || playingField[j, i] == 0)
                            {
                                if (playingField[j, i] == 14)
                                {
                                    mini = i + 2;
                                }
                                else
                                {
                                    mini = i + 1;
                                }
                                ok--;
                            }
                            i--;
                        }
                        if (i < 0)
                        {
                            mini = 0;
                        }
                        ok = 0;
                        while (ok == 0)
                        {
                            ok = 1;
                            for (int k = maxY - 1; k >= mini; k--)
                            {
                                if (elements[j, k + 1] == 0 && elements[j, k] != 0 && !((playingField[j, k] >= 4 && playingField[j, k] <= 6) || playingField[j, k] == 14 || playingField[j, k] % 100 == 16 || playingField[j, k] == 17 || playingField[j, k] == 0 || playingField[j, k] == -1 || playingField[j, k + 1] == -1 || playingField[j, k + 1] == 0 || playingField[j,k+1] == 17 || playingField[j,k+1]%100 == 16))
                                {
                                    elements[j, k + 1] = elements[j, k];
                                    elements[j, k] = 0;
                                    ok = 0;
                                }
                            }
                        }
                        for (int k = maxY; k >= mini; k--)
                        {
                            if (elements[j, k] == 0 && !((playingField[j, k] >= 4 && playingField[j, k] <= 6) || playingField[j, k] == 14 || playingField[j, k] % 100 == 16 || playingField[j, k] == 17 || playingField[j, k] == 0 || playingField[j, k] == -1))
                            {
                                origElements[j, k] = -2;
                            }
                        }
                    }
                    refreshField();
                    powerupSelected = 0;
                    bombFill = 0;
                }
                else
                {
                    powerupSelected = 0;
                }
                panel3.Refresh();
            }
            if(powerupSelected == 3)
            {
                xp = e.X / 50 + shiftedRight * 24;
                yp = e.Y / 50 + shiftedDown * 16;
                if (((playingField[xp,yp] >= 1 && playingField[xp,yp] <= 3) || playingField[xp,yp] == 13 || playingField[xp,yp] == 18) && elements[xp,yp] != -1)
                {
                    if (!swap1)
                    {
                        swap1 = true;
                        xSwap1 = xp;
                        ySwap1 = yp;
                    }
                    else if (elements[xSwap1,ySwap1] != elements[xp,yp]) 
                    {
                        int aux = elements[xp, yp];
                        elements[xp, yp] = elements[xSwap1, ySwap1];
                        elements[xSwap1, ySwap1] = aux;
                        swap1 = false;
                        xSwap1 = -1;
                        ySwap1 = -1;
                        swapFill = 0;
                        powerupSelected = 0;
                        panel3.Refresh();
                        panel1.Refresh();
                    }
                    else
                    {
                        xSwap1 = -1;
                        ySwap1 = -1;
                        swap1 = false;
                        powerupSelected = 0;
                        panel3.Refresh();
                    }
                }
                else
                {
                    xSwap1 = -1;
                    ySwap1 = -1;
                    swap1 = false;
                    powerupSelected = 0;
                    panel3.Refresh();
                }
            }
            if(powerupSelected == 4)
            {
                for (int i = 0; i < 1000; i++)
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        if (((playingField[j, i] >= 1 && playingField[j, i] <= 6) || playingField[j, i] == 13 || playingField[j, i] == 18) && elements[j, i] != -1)
                        {
                            origElements[j, i] = -2;
                        }
                    }
                }
                refreshField();
                shuffleFill = 0;
                powerupSelected = 0;
                panel3.Refresh();
            }
        }

        private void refreshField()
        {
            formationPossible = false;
            formationExists = false;
            int iteration = 0;
            Random randomizer = new Random();
            do
            {
                iteration++;
                if (iteration > 100)
                {
                    for (int i = 0; i < 1000; i++)
                    {
                        for (int j = 0; j < 1000; j++)
                        {
                            if (((playingField[j, i] >= 1 && playingField[j, i] <= 6) || playingField[j, i] == 13 || playingField[j, i] == 18) && elements[j, i] != -1)
                            {
                                origElements[j, i] = -2;
                            }
                        }
                    }
                }
                for (int i = 0; i < 1000; i++)
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        if (((playingField[j, i] >= 1 && playingField[j, i] <= 6) || playingField[j, i] == 13 || playingField[j, i] == 18) && (origElements[j,i] == -2 || init) && elements[j,i] != -1)
                        {
                            elements[j, i] = randomizer.Next(4) + 1;
                        }
                        else if (playingField[j, i] >= 7 && playingField[j,i] <= 12)
                        {
                            playingField[j, i] = playingField[j, i] - 6;
                            elements[j, i] = -1;
                        }
                        else if (playingField[j, i] % 100 == 15)
                        {
                            elements[j, i] = playingField[j, i] / 1000 % 10;
                        }
                    }
                }
                for (int i = 0; i < 1000; i++)
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        if (elements[j, i] > 0)
                        {
                            int[] ap = new int[10];

                            int cn = 0, apModified = 0;
                            if (!formationPossible)
                            {
                                if (i > 0 && elements[j, i - 1] > 0)
                                {
                                    cn++;
                                    if (playingField[j, i - 1] % 100 == 15)
                                    {
                                        ap[elements[j, i - 1]]++;
                                        apModified++;
                                    }
                                }
                                if (i < 999 && elements[j, i + 1] > 0)
                                {
                                    cn++;
                                    if (playingField[j, i + 1] % 100 == 15)
                                    {
                                        ap[elements[j, i + 1]]++;
                                        apModified++;
                                        if (ap[elements[j, i + 1]] >= 2)
                                        {
                                            apModified = 0;
                                        }
                                    }
                                }
                                if (j > 0 && elements[j - 1, i] > 0)
                                {
                                    cn++;
                                    if (playingField[j - 1, i] % 100 == 15)
                                    {
                                        ap[elements[j - 1, i]]++;
                                        apModified++;
                                        if (ap[elements[j - 1, i]] >= 2)
                                        {
                                            apModified = 0;
                                        }
                                    }
                                }
                                if (j < 999 && elements[j + 1, i] > 0)
                                {
                                    cn++;
                                    if (playingField[j + 1, i] % 100 == 15)
                                    {
                                        ap[elements[j + 1, i]]++;
                                        apModified++;
                                        if (ap[elements[j + 1, i]] >= 2)
                                        {
                                            apModified = 0;
                                        }
                                    }
                                }
                                if (cn >= 2 && apModified < cn)
                                {
                                    formationPossible = true;
                                }
                            }
                            cn = 0;
                            if (formationPossible)
                            {
                                if (i > 0 && elements[j, i - 1] == elements[j, i])
                                {
                                    cn++;
                                }
                                if (i < 999 && elements[j, i + 1] == elements[j, i])
                                {
                                    cn++;
                                }
                                if (j > 0 && elements[j - 1, i] == elements[j, i])
                                {
                                    cn++;
                                }
                                if (j < 999 && elements[j + 1, i] == elements[j, i])
                                {
                                    cn++;
                                }
                                if (cn >= 2)
                                {
                                    formationExists = true;
                                }
                            }
                        }
                    }
                }
            }
            while (!formationExists && formationPossible && arrowX.Count <= 1);
            for (int i = 0; i < 1000; i++)
            {
                for (int j = 0; j < 1000; j++)
                {
                    origElements[j, i] = 0;
                }
            }
        }
        private void resetField()
        {
            for (int i = 0; i < 1000; i++)
            {
                for (int j = 0; j < 1000; j++)
                {
                    playingField[j, i] = origPlayingField[j, i];
                    if (playingField[j, i] == 13)
                    {
                        liquidMatrix[j, i] = 1;
                    }
                    else if (playingField[j, i] == 14 || playingField[j, i] == -1 || playingField[j, i] == 18 || playingField[j, i] % 100 == 16)
                    {
                        liquidMatrix[j, i] = 0;
                    }
                    else
                    {
                        liquidMatrix[j, i] = -1;
                    }
                }
            }
        }
        private void drawLiquid(PaintEventArgs e, int pozX, int pozY)
        {
            if (elementType == 1)
            {
                e.Graphics.FillRectangle(fillEarthGreen, pozX * 50, pozY * 50, 50, 50);
            }
            else if (elementType == 2)
            {
                e.Graphics.FillRectangle(fillFireRed, pozX * 50, pozY * 50, 50, 50);
            }
            else if (elementType == 3)
            {
                e.Graphics.FillRectangle(fillAirBlue, pozX * 50, pozY * 50, 50, 50);
            }
            else if (elementType == 4)
            {
                e.Graphics.FillRectangle(fillWaterBlue, pozX * 50, pozY * 50 ,50, 50);
            }
        }
        private void drawElement(PaintEventArgs e, int element, int pozX, int pozY)
        {
            if (element == 1)
            {
                e.Graphics.FillEllipse(gameGreen, pozX * 50 + 10, pozY * 50 + 10, 30, 30);
            }
            else if (element == 2)
            {
                Point[] upTriangle = new Point[] { new Point(pozX * 50 + 10, pozY * 50 + 40), new Point(pozX * 50 + 40, pozY * 50 + 40), new Point(pozX * 50 + 25, pozY * 50 + 10) };
                e.Graphics.FillPolygon(gameYellow, upTriangle);
            }
            else if (element == 3)
            {
                Point[] upTriangle = new Point[] { new Point(pozX * 50 + 10, pozY * 50 + 10), new Point(pozX * 50 + 40, pozY * 50 + 10), new Point(pozX * 50 + 25, pozY * 50 + 40) };
                e.Graphics.FillPolygon(gameRed, upTriangle);
            }
            else if(element == 4)
            {
                e.Graphics.FillRectangle(gameBlue, pozX * 50 + 10, pozY * 50 + 10, 30, 30);
            }
            else if(element == -1)
            {
                e.Graphics.FillEllipse(grayStone, pozX * 50 + 10, pozY * 50 + 10, 30, 30);
            }
        }
        public PlayLevel(CreateLevels cl, int[,] field, int time, int elem, string imp, string snd, Button upload)
        {
            soundName = snd;
            imagePath = imp;
            last = cl;
            playingField = field;
            timeLimit = time;
            timeLimitF = timeLimit;
            elementType = elem;
            uploadLevel = upload;
            InitializeComponent();
            EnableDoubleBuffering();
        }
        public PlayLevel(PlayMenu cl, int[,] field, int time, int elem, string imp, string snd, bool cool)
        {
            officialLevel = cool;
            soundName = snd;
            imagePath = imp;
            last2 = cl;
            playingField = field;
            timeLimit = time;
            timeLimitF = timeLimit;
            elementType = elem;
            InitializeComponent();
            EnableDoubleBuffering();
        }

        /// <summary>
        /// Enables double buffering for all panels to prevent flashing/flickering
        /// </summary>
        private void EnableDoubleBuffering()
        {
            // Enable double buffering for the form itself
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint, true);
            this.UpdateStyles();

            // Enable double buffering for all panels to reduce flicker
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, panel1, new object[] { true });

            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, panel2, new object[] { true });

            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, panel3, new object[] { true });

            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, panel4, new object[] { true });
        }
        
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            if (shiftedRight < 39)
            {
                e.Graphics.FillRectangle(lightblue, 100, 50, 50, 50);
                Point[] arrowRight = new Point[] { new Point(110, 60), new Point(140, 75), new Point(110, 90) };
                e.Graphics.FillPolygon(filldarkgreen, arrowRight);
            }
            if (shiftedDown < 59)
            {
                e.Graphics.FillRectangle(lightblue, 50, 100, 50, 50);
                Point[] arrowRight = new Point[] { new Point(60, 110), new Point(75, 140), new Point(90, 110) };
                e.Graphics.FillPolygon(filldarkgreen, arrowRight);
            }
            if (shiftedDown > 0)
            {
                e.Graphics.FillRectangle(lightblue, 50, 0, 50, 50);
                Point[] arrowRight = new Point[] { new Point(60, 40), new Point(75, 10), new Point(90, 40) };
                e.Graphics.FillPolygon(filldarkgreen, arrowRight);
            }
            if (shiftedRight > 0)
            {
                e.Graphics.FillRectangle(lightblue, 0, 50, 50, 50);
                Point[] arrowRight = new Point[] { new Point(40, 60), new Point(10, 75), new Point(40, 90) };
                e.Graphics.FillPolygon(filldarkgreen, arrowRight);
            }
        }

      
        private void panel2_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Location.X <= 50 && e.Location.Y >= 50 && e.Location.Y <= 100 && shiftedRight > 0)
            {
                shiftedRight--;
                panel1.Refresh();
                panel2.Refresh();
            }
            if (e.Location.Y <= 50 && e.Location.X >= 50 && e.Location.X <= 100 && shiftedDown > 0)
            {
                shiftedDown--;
                panel1.Refresh();
                panel2.Refresh();
            }
            if (e.Location.X >= 100 && e.Location.Y >= 50 && e.Location.Y <= 100 && shiftedRight < 39)
            {
                shiftedRight++;
                panel1.Refresh();
                panel2.Refresh();
            }
            if (e.Location.Y >= 100 && e.Location.X >= 50 && e.Location.X <= 100 && shiftedDown < 59)
            {
                shiftedDown++;
                panel1.Refresh();
                panel2.Refresh();
            }
            label2.Text = "x=" + (shiftedRight + 1).ToString();
            label3.Text = "y=" + (shiftedDown + 1).ToString();
        }
        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(black, 0, 0, panel4.Width, panel4.Height);
            if(timeLimitF - time <= 30 && timeLimitF - time > 29 && !timeMessageUp)
            {
                timeMessageUp = true;
                panel1.Refresh();
            }
            else if(timeLimitF - time <= 27 && timeMessageUp)
            {
                timeMessageUp = false;
                panel1.Refresh();
            }
            if(timeLimitF - time <= 15 && !last15)
            {
                last15 = true;
            }
            if(timeLimitF - time < 0)
            {
                last15 = false;
                loss = true;
                timer2.Stop();
                panel1.Refresh();
                DialogResult res = MessageBox.Show("You lost the game, do you want to retry?", "Loss", MessageBoxButtons.YesNo);
                if (res == DialogResult.Yes)
                {
                    for (int i = 0; i < 1000; i++)
                    {
                        for (int j = 0; j < 1000; j++)
                        {
                            if (((playingField[j, i] >= 1 && playingField[j, i] <= 6) || playingField[j, i] == 13 || playingField[j, i] == 18) && elements[j, i] != -1)
                            {
                                origElements[j, i] = -2;
                            }
                        }
                    }
                    countdown = true;
                    time = 0;
                    startTime = 0;
                    tilesDestroyed = 0;
                    longestChain = 0;
                    score = 0;
                    resetField();
                    refreshField();
                    timer1.Start();
                }
                else
                {
                    this.Close();
                }
            }
            if (timeLimitF >= time)
            {
                if (!last15)
                {
                    e.Graphics.FillRectangle(timerGreen, 0, (time / timeLimitF) * panel4.Height, panel4.Width, (1 - time / timeLimitF) * panel4.Height);
                }
                else
                {
                    e.Graphics.FillRectangle(fillFireRed, 0, (time / timeLimitF) * panel4.Height, panel4.Width, (1 - time / timeLimitF) * panel4.Height);
                }
            }
        }


        private void timer2_Tick(object sender, EventArgs e)
        {
            time = time + timeConstant;
            panel4.Refresh();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            startTime++;
            if(startTime == 4)
            {
                timer1.Stop();
                countdown = false;
                panel1.Refresh();
                timer2.Start();
                timer3.Start();
            }
            else
            {
                panel1.Refresh();
            }
        }

        private void PlayLevel_FormClosed(object sender, FormClosedEventArgs e)
        {
            for (int i = 0; i < 1000; i++)
            {
                for (int j = 0; j < 1000; j++)
                {
                    playingField[j, i] = origPlayingField[j, i];
                }
            }
            if (officialLevel)
            {
                last2.Show();
            }
            else
            {
                last.Show();
            }
            player.controls.stop();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if (!won)
            {
                for (int i = shiftedDown * 16; i < shiftedDown * 16 + 16; i++)
                {
                    for (int j = shiftedRight * 24; j < shiftedRight * 24 + 24; j++)
                    {
                        if (playingField[j, i] == -1)
                        {
                            if (liquidMatrix[j, i] == 0)
                            {
                                e.Graphics.FillRectangle(black, (j % 24) * 50, (i % 16) * 50, 50, 50);
                            }
                            else
                            {
                                drawLiquid(e, j % 24, i % 16);
                            }
                            if (j != 0 && i != 0 && playingField[j, i - 1] == -1 && playingField[j - 1, i] == -1)
                            {
                                e.Graphics.FillEllipse(tile2Brown, (j % 24 - 2) * 50 + 15, (i % 16 - 2) * 50 + 15, 120, 120);

                                if (elementType == 1)
                                {
                                    if (liquidMatrix[j, i] == 0)
                                    {
                                        e.Graphics.FillEllipse(black, (j % 24 - 2) * 50 + 60, (i % 16 - 2) * 50 + 60, 30, 30);
                                    }
                                    else
                                    {
                                        e.Graphics.FillEllipse(fillEarthGreen, (j % 24 - 2) * 50 + 60, (i % 16 - 2) * 50 + 60, 30, 30);
                                    }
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
                                else if (elementType == 2)
                                {
                                    if (liquidMatrix[j, i] == 0)
                                    {
                                        e.Graphics.FillEllipse(black, (j % 24 - 2) * 50 + 60, (i % 16 - 2) * 50 + 60, 30, 30);
                                    }
                                    else
                                    {
                                        e.Graphics.FillEllipse(fillFireRed, (j % 24 - 2) * 50 + 60, (i % 16 - 2) * 50 + 60, 30, 30);
                                    }
                                    e.Graphics.DrawEllipse(thickFireRed, (j % 24 - 2) * 50 + 33, (i % 16 - 2) * 50 + 33, 84, 84);
                                    e.Graphics.FillEllipse(fillFireRed, (j % 24 - 2) * 50 + 21, (i % 16 - 2) * 50 + 60, 30, 30);
                                    e.Graphics.FillEllipse(fillFireRed, (j % 24 - 2) * 50 + 99, (i % 16 - 2) * 50 + 60, 30, 30);
                                }
                                else if (elementType == 3)
                                {
                                    if (liquidMatrix[j, i] == 0)
                                    {
                                        e.Graphics.FillEllipse(black, (j % 24 - 2) * 50 + 60, (i % 16 - 2) * 50 + 60, 30, 30);
                                    }
                                    else
                                    {
                                        e.Graphics.FillEllipse(fillAirBlue, (j % 24 - 2) * 50 + 60, (i % 16 - 2) * 50 + 60, 30, 30);
                                    }
                                    e.Graphics.DrawEllipse(thickAirBlue, (j % 24 - 2) * 50 + 33, (i % 16 - 2) * 50 + 33, 84, 84);
                                    e.Graphics.DrawRectangle(thickAirBlue, (j % 24 - 2) * 50 + 24, (i % 16 - 2) * 50 + 63, 24, 24);
                                    e.Graphics.DrawRectangle(thickAirBlue, (j % 24 - 2) * 50 + 105, (i % 16 - 2) * 50 + 63, 24, 24);
                                }
                                else
                                {
                                    if (liquidMatrix[j, i] == 0)
                                    {
                                        e.Graphics.FillEllipse(black, (j % 24 - 2) * 50 + 60, (i % 16 - 2) * 50 + 60, 30, 30);
                                    }
                                    else
                                    {
                                        e.Graphics.FillEllipse(fillWaterBlue, (j % 24 - 2) * 50 + 60, (i % 16 - 2) * 50 + 60, 30, 30);
                                    }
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
                        if (playingField[j, i] == 13)
                        {
                            drawLiquid(e, j % 24, i % 16);
                        }
                        if (playingField[j, i] == 14)
                        {
                            if (liquidMatrix[j, i] == 0)
                            {
                                e.Graphics.FillRectangle(black, (j % 24) * 50, (i % 16) * 50, 50, 50);
                            }
                            else
                            {
                                drawLiquid(e, j % 24, i % 16);
                            }
                        }
                        if (playingField[j, i] % 100 == 15)
                        {
                            if (playingField[j, i] / 100 % 10 == 1)
                            {
                                e.Graphics.FillRectangle(tile1Brown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                            }
                            else if (playingField[j, i] / 100 % 10 == 2)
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
                            if (playingField[j, i] / 1000 % 10 == 1)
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
                        if (playingField[j, i] % 100 == 16)
                        {
                            if (liquidMatrix[j, i] == 0)
                            {
                                e.Graphics.FillRectangle(black, (j % 24) * 50, (i % 16) * 50, 50, 50);
                            }
                            else
                            {
                                drawLiquid(e, j % 24, i % 16);
                            }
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
                            Point[] arrowUp = new Point[] { new Point((j % 24) * 50 + 23, (i % 16) * 50 + 18), new Point((j % 24) * 50 + 27, (i % 16) * 50 + 18), new Point((j % 24) * 50 + 27, (i % 16) * 50 + 11), new Point((j % 24) * 50 + 31, (i % 16) * 50 + 11), new Point((j % 24) * 50 + 25, (i % 16) * 50 + 5), new Point((j % 24) * 50 + 19, (i % 16) * 50 + 11), new Point((j % 24) * 50 + 23, (i % 16) * 50 + 11) };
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
                            else if (playingField[j, i] / 100000 < 100)
                            {
                                e.Graphics.DrawString((playingField[j, i] / 100000).ToString(), normal, black, (j % 24) * 50 + 17, (i % 16) * 50 + 19);
                            }
                            else
                            {
                                e.Graphics.DrawString((playingField[j, i] / 100000).ToString(), normal, black, (j % 24) * 50 + 14, (i % 16) * 50 + 19);
                            }
                        }
                        if (playingField[j, i] == 17)
                        {
                            e.Graphics.FillRectangle(rustBrown, (j % 24) * 50, (i % 16) * 50, 50, 50);
                            e.Graphics.DrawRectangle(thinRust, (j % 24) * 50 + 10, (i % 16) * 50 + 10, 30, 30);

                            /*e.Graphics.DrawLine(thinRust, (j % 24) * 50, (i % 16) * 50, (j % 24) * 50 + 10, (i % 16) * 50 + 10);
                            e.Graphics.DrawLine(thinRust, (j % 24) * 50 + 50, (i % 16) * 50, (j % 24) * 50 + 40, (i % 16) * 50 + 10);
                            e.Graphics.DrawLine(thinRust, (j % 24) * 50 + 50, (i % 16) * 50 + 50, (j % 24) * 50 + 40, (i % 16) * 50 + 40);
                            e.Graphics.DrawLine(thinRust, (j % 24) * 50, (i % 16) * 50 + 50, (j % 24) * 50 + 10, (i % 16) * 50 + 40);*/
                        }
                        if (playingField[j, i] == 18)
                        {
                            if (liquidMatrix[j, i] <= 0)
                            {
                                e.Graphics.FillRectangle(black, (j % 24) * 50, (i % 16) * 50, 50, 50);
                            }
                            else
                            {
                                drawLiquid(e, j % 24, i % 16);
                            }
                        }
                        if (elements[j, i] != 0 && elements[j, i] != -2)
                        {
                            drawElement(e, elements[j, i], j % 24, i % 16);
                        }
                    }
                }
                if (countdown == true)
                {
                    e.Graphics.DrawString((4 - startTime).ToString(), big, gameYellow, 580, 380);
                }
                if (timeMessageUp == true)
                {
                    e.Graphics.DrawString("There is not much time left, hurry up!", medium, gameRed, 500, 750);
                }
                for (int i = 1; i < formationX.Count; i++)
                {
                    e.Graphics.DrawLine(thickgreen, (formationX[i - 1] % 24) * 50 + 25, (formationY[i - 1] % 16) * 50 + 25, (formationX[i] % 24) * 50 + 25, (formationY[i] % 16) * 50 + 25);
                }
                //MessageBox.Show(arrowX.Count.ToString());
                for(int i = 0; i < arrowX.Count; i++)
                {

                    int x = arrowX[i], y = arrowY[i];
                    if (x >= shiftedRight * 24 && x < shiftedRight * 24 + 24 && y >= shiftedDown * 16 && y <= shiftedDown * 16 + 16)
                    {
                        if (arrowDirection[i] == 1)
                        {
                            Point[] arrowUp = new Point[] { new Point((x % 24) * 50 + 23, (y % 16) * 50 + 18), new Point((x % 24) * 50 + 27, (y % 16) * 50 + 18), new Point((x % 24) * 50 + 27, (y % 16) * 50 + 11), new Point((x % 24) * 50 + 31, (y % 16) * 50 + 11), new Point((x % 24) * 50 + 25, (y % 16) * 50 + 5), new Point((x % 24) * 50 + 19, (y % 16) * 50 + 11), new Point((x % 24) * 50 + 23, (y % 16) * 50 + 11) };
                            e.Graphics.FillPolygon(grayArrow, arrowUp);
                        }
                        else if (arrowDirection[i] == 2)
                        {
                            Point[] arrowUpLeft = new Point[] { new Point((x % 24) * 50 + 20, (y % 16) * 50 + 17), new Point((x % 24) * 50 + 18, (y % 16) * 50 + 19), new Point((x % 24) * 50 + 14, (y % 16) * 50 + 15), new Point((x % 24) * 50 + 11, (y % 16) * 50 + 18), new Point((x % 24) * 50 + 11, (y % 16) * 50 + 11), new Point((x % 24) * 50 + 18, (y % 16) * 50 + 11), new Point((x % 24) * 50 + 15, (y % 16) * 50 + 14) };
                            e.Graphics.FillPolygon(grayArrow, arrowUpLeft);
                        }
                        else if (arrowDirection[i] == 3)
                        {
                            Point[] arrowLeft = new Point[] { new Point((x % 24) * 50 + 18, (y % 16) * 50 + 27), new Point((x % 24) * 50 + 18, (y % 16) * 50 + 23), new Point((x % 24) * 50 + 11, (y % 16) * 50 + 23), new Point((x % 24) * 50 + 11, (y % 16) * 50 + 19), new Point((x % 24) * 50 + 5, (y % 16) * 50 + 25), new Point((x % 24) * 50 + 11, (y % 16) * 50 + 31), new Point((x % 24) * 50 + 11, (y % 16) * 50 + 27) };
                            e.Graphics.FillPolygon(grayArrow, arrowLeft);
                        }
                        else if (arrowDirection[i] == 4)
                        {
                            Point[] arrowDownLeft = new Point[] { new Point((x % 24) * 50 + 20, (y % 16) * 50 + 33), new Point((x % 24) * 50 + 18, (y % 16) * 50 + 31), new Point((x % 24) * 50 + 14, (y % 16) * 50 + 35), new Point((x % 24) * 50 + 11, (y % 16) * 50 + 32), new Point((x % 24) * 50 + 11, (y % 16) * 50 + 39), new Point((x % 24) * 50 + 18, (y % 16) * 50 + 39), new Point((x % 24) * 50 + 15, (y % 16) * 50 + 36) };
                            e.Graphics.FillPolygon(grayArrow, arrowDownLeft);
                        }
                        else if (arrowDirection[i] == 5)
                        {
                            Point[] arrowDown = new Point[] { new Point((x % 24) * 50 + 23, (y % 16) * 50 + 32), new Point((x % 24) * 50 + 27, (y % 16) * 50 + 32), new Point((x % 24) * 50 + 27, (y % 16) * 50 + 39), new Point((x % 24) * 50 + 31, (y % 16) * 50 + 39), new Point((x % 24) * 50 + 25, (y % 16) * 50 + 45), new Point((x % 24) * 50 + 19, (y % 16) * 50 + 39), new Point((x % 24) * 50 + 23, (y % 16) * 50 + 39) };
                            e.Graphics.FillPolygon(grayArrow, arrowDown);
                        }
                        else if (arrowDirection[i] == 6)
                        {
                            Point[] arrowDownRight = new Point[] { new Point((x % 24) * 50 + 30, (y % 16) * 50 + 33), new Point((x % 24) * 50 + 32, (y % 16) * 50 + 31), new Point((x % 24) * 50 + 36, (y % 16) * 50 + 35), new Point((x % 24) * 50 + 39, (y % 16) * 50 + 32), new Point((x % 24) * 50 + 39, (y % 16) * 50 + 39), new Point((x % 24) * 50 + 32, (y % 16) * 50 + 39), new Point((x % 24) * 50 + 35, (y % 16) * 50 + 36) };
                            e.Graphics.FillPolygon(grayArrow, arrowDownRight);
                        }
                        else if (arrowDirection[i] == 7)
                        {
                            Point[] arrowRight = new Point[] { new Point((x % 24) * 50 + 32, (y % 16) * 50 + 27), new Point((x % 24) * 50 + 32, (y % 16) * 50 + 23), new Point((x % 24) * 50 + 39, (y % 16) * 50 + 23), new Point((x % 24) * 50 + 39, (y % 16) * 50 + 19), new Point((x % 24) * 50 + 45, (y % 16) * 50 + 25), new Point((x % 24) * 50 + 39, (y % 16) * 50 + 31), new Point((x % 24) * 50 + 39, (y % 16) * 50 + 27) };
                            e.Graphics.FillPolygon(grayArrow, arrowRight);
                        }
                        else if (arrowDirection[i] == 8)
                        {
                            Point[] arrowUpRight = new Point[] { new Point((x % 24) * 50 + 30, (y % 16) * 50 + 17), new Point((x % 24) * 50 + 32, (y % 16) * 50 + 19), new Point((x % 24) * 50 + 36, (y % 16) * 50 + 15), new Point((x % 24) * 50 + 39, (y % 16) * 50 + 18), new Point((x % 24) * 50 + 39, (y % 16) * 50 + 11), new Point((x % 24) * 50 + 32, (y % 16) * 50 + 11), new Point((x % 24) * 50 + 35, (y % 16) * 50 + 14) };
                            e.Graphics.FillPolygon(grayArrow, arrowUpRight);
                        }
                    }
                }
            }
            else
            {
                int timeScore = int.Parse((Math.Floor((timeLimit - time) * 2) * 5).ToString());
                if (officialLevel)
                {
                    e.Graphics.DrawString("Level completed!", big, black, 100, 100);
                }
                else
                {
                    e.Graphics.DrawString("Level verified!", big, black, 100, 100);
                }
                e.Graphics.DrawString("Time score: " + timeScore.ToString(), medium, black, 100, 300);
                e.Graphics.DrawString("Longest formation: " + longestChain.ToString(), medium, black, 100, 330);
                e.Graphics.DrawString("Tiles destroyed: " + tilesDestroyed.ToString(), medium, black, 100, 360);
                e.Graphics.DrawString("Total score: " + (timeScore+score).ToString(), medium, black, 100, 390);
                e.Graphics.FillRectangle(gameGreen, 500, 420, 210, 50);
                if (officialLevel)
                {
                    e.Graphics.DrawString("Continue", medium, black, 560, 430);
                }
                else
                {
                    e.Graphics.DrawString("Return to the creator", medium, black, 500, 430);
                }
            }
        }

        private void PlayLevel_Load(object sender, EventArgs e)
        {
            if (officialLevel)
            {
                button2.Text = "Back to the menu";
            }
            timeConstant = float.Parse((timer2.Interval / 1000.0 * 1.76).ToString());
            if (imagePath != null)
            {
                panel1.BackgroundImage = Image.FromFile(imagePath);
            }
            if(soundName != null)
            {
                player.settings.setMode("loop", true);
                player.settings.volume = 20;
                if (officialLevel)
                {
                    player.URL = Path.Combine(Environment.CurrentDirectory, "OfficialLevelSongs\\" + soundName);
                }
                else
                {
                    player.URL = Path.Combine(Environment.CurrentDirectory, "LevelSoundFiles\\" + soundName);
                }
                player.controls.play();
            }
            for (int i = 0; i < 1000; i++)
            {
                for (int j = 0; j < 1000; j++)
                {
                    origPlayingField[j, i] = playingField[j, i];
                    if (playingField[j, i] == 13)
                    {
                        liquidMatrix[j, i] = 1;
                    }
                    else if (playingField[j, i] == 14 || playingField[j, i] == -1 || playingField[j, i] == 18 || playingField[j, i] % 100 == 16)
                    {
                        liquidMatrix[j, i] = 0;
                    }
                    else
                    {
                        liquidMatrix[j, i] = -1;
                    }
                }
            }
            refreshField();
            init = false;
            timer1.Start();
        }
    }
}
