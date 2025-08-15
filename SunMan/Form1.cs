using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Media;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Imaging;
using IrrKlang;


namespace SunMan
{
    public partial class Form1 : Form
    {
        int[] dim = { 0, 0 };
        static string[] soubory_load = { @"level01.csv",
            @"level02.csv",
            @"level03.csv",
            @"irrKlang.NET4.dll",
            @"ikpMP3.dll"
        };

        public static int posunX = 20; public static int posunY = 20;
        bool playground = true;
        Image img;
        public static double random_help_seed = 0;
        public static double[] SunManPosition = { 0,0 };
        public static int lives = 3;
        public static int invincibility = 30;
        public static bool special_food_eaten = false;
        public static Keys NEXTDirection = Keys.Right; //předurčuje zatočení
        public static Keys SunManDirection = Keys.Right;
        public static PictureBox pictureBox0 = new PictureBox();
        public static PictureBox pictureBox1 = new PictureBox();
        public static List<List<int>> cur_lvl = new List<List<int>>();
        public static List<List<int>> food = new List<List<int>>();
        public static List<List<double>> ghost_loc = new List<List<double>>();
        public static int[] ghost_spawn = new int[2];
        public static int ghosts_max = 3; 
        public static List<double> sunman_spawn = new List<double>();
        public static List<List<int>> special_food = new List<List<int>>();
        public static Keys DrawnLookSunMan = Keys.Right;
        public static Image SMImage = SunMan.Properties.Resources.SunManRight;
        public static double score = 0;
        static Stream loopBG = Properties.Resources.background_loop;
        ISoundEngine music = new ISoundEngine();
        public static int this_lvl = 1;
        public static int max_lvl = 3; 
        public static int time_to_eat = 0;
        bool blik = true;
        public static bool dead = false;
        bool seelogo = true;


        public static int maxlineInFile(int level)
        {
            int maxline = 0;
            using (StreamReader reader = new StreamReader(File.OpenRead(soubory_load[level - 1])))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    maxline++;
                }
            }
            return maxline;
        }
        //načtení levelu
        public static int[] LoadLevel(int level) //level € <1;x>
        {
            cur_lvl.Clear();
            sunman_spawn = new List<double>();

            int maxX = 0;
            int maxY = 0;
            var reader = new StreamReader(File.OpenRead(soubory_load[level - 1]));
            int maxline = maxlineInFile(level);

            for (int i = 0; i < maxline; i++)
            {
                if (i == 0) //SunMan spawn
                {
                    double[] tempval = new double[2];
                    string line = reader.ReadLine();
                    string[] values = line.Split(',');

                    for (int j = 0; j <= 1; j++)
                        tempval[j] = Double.Parse(values[j]);

                    sunman_spawn = tempval.ToList();
                    SunManPosition = sunman_spawn.ToArray();
                }
                else
                if (i >0 && i < 5) //Special food locations
                {
                    int[] tempval = new int[4]; //X,Y,image,heart
                    string line = reader.ReadLine();
                    string[] values = line.Split(',');
                    for (int j = 0; j <= 1; j++)
                        tempval[j] = Int32.Parse(values[j]);
                    special_food.Add(tempval.ToList<int>());
                }
                else
                if (i == 5) //Ghost spawn
                {
                    int[] tempval = new int[2];
                    string line = reader.ReadLine();
                    string[] values = line.Split(',');
                    for (int j = 0; j <= 1; j++)
                        tempval[j] = Int32.Parse(values[j]);
                    ghost_spawn[0] = tempval[0];
                    ghost_spawn[1] = tempval[1];
                }
                else //cesty
                {
                    int[] tempval = new int[4];
                    string line = reader.ReadLine();
                    string[] values = line.Split(',');
                    for (int j = 0; j <= 3; j++)
                        tempval[j] = Int32.Parse(values[j]);
                    cur_lvl.Add(tempval.ToList<int>());
                }
            }
            // maxX,maxY
            for (int i = 0; i < cur_lvl.Count; i++)
            {
                if (maxX < cur_lvl[i][0])
                    maxX = cur_lvl[i][0];
                if (maxX < cur_lvl[i][2])
                    maxX = cur_lvl[i][2];

                if (maxY < cur_lvl[i][1])
                    maxY = cur_lvl[i][1];
                if (maxY < cur_lvl[i][3])
                    maxY = cur_lvl[i][3];
            }
            foodGen(maxX,maxY);


            //Odstranění duplicit speciálních jídel
            for (int i = 0; i < special_food.Count; i++)
            {
                int[] this_tmp = special_food[i].ToArray();
                for (int f = 0; f < special_food.Count; f++)
                {
                    if (i != f)
                    {
                        int[] ftmp = special_food[f].ToArray();
                        if (this_tmp[0] == ftmp[0] && this_tmp[1] == ftmp[1])
                            special_food.RemoveAt(i);
                    }
                }
            }

            for (int i = 0; i < special_food.Count(); i++)
                special_food[i][2] = rand(0, 3);

            int rndss = rand(0,special_food.Count()-1);
            special_food[rndss][3] = 1;
            special_food[rndss][2] = 4;


            int[] retv = { maxX, maxY };
            return retv;

        }
        public static int collisionNum(double Xin, double Yin) //kolize v bodě (vrací počet)
        {
            Xin = Math.Round(Xin, 1);
            Yin = Math.Round(Yin, 1);
            int ppvb = 0; //pocet primek v bodu
            for (int i = 0; i < cur_lvl.Count(); i++)
            {
                if (((Xin == cur_lvl[i][0]) && (Xin == cur_lvl[i][2]) && ((Yin >= cur_lvl[i][1] && Yin <= cur_lvl[i][3]) || (Yin <= cur_lvl[i][1] && Yin >= cur_lvl[i][3])))
                    || 
                   ((Yin == cur_lvl[i][1]) && (Yin == cur_lvl[i][3]) && ((Xin >= cur_lvl[i][0] && Xin <= cur_lvl[i][2]) || (Xin <= cur_lvl[i][0] && Xin >= cur_lvl[i][2]))))
                   ppvb++;
            }

            return ppvb;
        }
        public Form1()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            //ošetření
            for (int i = 0; i < soubory_load.Length; i++)
                if (!File.Exists(soubory_load[i]))
                {
                    MessageBox.Show("Error #01: You are missing a file ("+soubory_load[i]+")", "ERROR #01", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //this.Dispose();
                    
                    this.Close();
                }
            dim = LoadLevel(this_lvl);

            music.AddSoundSourceFromIOStream(loopBG,"BGloop");
            music.SoundVolume = (float)0.4;
            music.Play2D("BGloop",true);

            this.Size = new System.Drawing.Size((dim[0] + 1) * 32 + 64, (dim[1] + 1) * 32 + 64);

            this.Controls.Add(pictureBox1);
            pictureBox1.Location = new System.Drawing.Point((int)SunManPosition[0] * 32 + posunX - 14, (int)SunManPosition[1] * 32 + posunY - 14);
            pictureBox1.Image = SMImage;
            pictureBox1.Height = 28;
            pictureBox1.Width = 28;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            
            timer1.Interval = 50;
            timer1.Start();
            
        }
        public static Bitmap TakeDialogScreenshot(Form window)
        {
            var b = new Bitmap(window.Width, window.Height);
            window.DrawToBitmap(b, new Rectangle(0, 0, window.Width, window.Height));

            Point p = window.PointToScreen(Point.Empty);

            Bitmap target = new Bitmap(window.ClientSize.Width, window.ClientSize.Height);
            using (Graphics g = Graphics.FromImage(target))
            {
                g.DrawImage(b, 0, 0,
                            new Rectangle(p.X - window.Location.X, p.Y - window.Location.Y,
                                          target.Width, target.Height),
                           GraphicsUnit.Pixel);
            }
            b.Dispose();
            return target;
        }
        public void DrawString(string strg, Font font, float x, float y, PaintEventArgs e)
        {
            string drawString = strg;
            Font drawFont = font;
            SolidBrush drawBrush = new SolidBrush(Color.White);
            //float x = 150.0F;
            //float y = 50.0F;
            StringFormat drawFormat = new StringFormat();
            e.Graphics.DrawString(drawString, drawFont, drawBrush, x, y, drawFormat);
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {

            Pen pero = new Pen(Color.GhostWhite);
            Pen pero2 = new Pen(Color.DarkGreen);
            pero2.Width = 6;
            pero.Width = 31;

            if (playground)
            {
                pictureBox1.Visible = false;
            }
            /*else
            {
                pictureBox1.Visible = true;
            }*/
            
            
            //hrací plocha
            if (playground && cur_lvl.Count() > 0)
            {
                for (int i = 0; i < cur_lvl.Count(); i++)
                {
                    if (cur_lvl[i][0] == cur_lvl[i][2])
                        e.Graphics.DrawLine(pero, (cur_lvl[i][0]) * 32 + posunX, (cur_lvl[i][1] - (float)0.45) * 32 + posunY, (cur_lvl[i][2]) * 32 + posunX, (cur_lvl[i][3] + (float)0.45) * 32 + posunY);
                    else
                    if (cur_lvl[i][1] == cur_lvl[i][3])
                        e.Graphics.DrawLine(pero, (cur_lvl[i][0] - (float)0.45) * 32 + posunX, (cur_lvl[i][1]) * 32 + posunY, (cur_lvl[i][2] + (float)0.45) * 32 + posunX, (cur_lvl[i][3]) * 32 + posunY);
                }
                
                img = TakeDialogScreenshot(this);
                System.Threading.Thread.Sleep(10);
                playground = false;
                return;
            }
            e.Graphics.DrawImageUnscaled(img,0,0);



            //test
            /*
            e.Graphics.DrawEllipse(pero2, sunman_spawn[0] * 32 + posunX, sunman_spawn[1] * 32 + posunY, 5, 5);
            e.Graphics.DrawEllipse(pero2, ghost_spawn[0] * 32 + posunX, ghost_spawn[1] * 32 + posunY, 5, 5);
            for (int i = 0; i < special_food.Count(); i++)
            {
                e.Graphics.DrawEllipse(pero2, special_food[i][0] * 32 + posunX, special_food[i][1] * 32 + posunY, 5, 5);
            }
            for (int i = 0; i < ghost_loc.Count(); i++)
            {
                e.Graphics.DrawEllipse(pero2, (float)ghost_loc[i][0] * 32 -5 + posunX, (float)ghost_loc[i][1] * 32 + posunY-5, 10, 10);
            }
            */


            //všechno jídlo
            if (!playground)
                for (int i = 0; i < food.Count(); i++)
                {
                    bool draw = true;
                    for (int r = 0; r < special_food.Count(); r++)
                        if (food[i][0] == special_food[r][0] && food[i][1] == special_food[r][1])
                            draw = false;
                    if (draw)
                        e.Graphics.DrawEllipse(pero2, food[i][0] * 32 + posunX - (float)1.5, food[i][1] * 32 + posunY - (float)1.5, 3, 3);
                }
            //speciální jídlo
            if (!playground)
                for (int i = 0; i < special_food.Count(); i++)
                {
                    Image spfd = SunMan.Properties.Resources.Apple;
                    if (special_food[i][2] == 0)
                        spfd = SunMan.Properties.Resources.Cherry;
                    if (special_food[i][2] == 2)
                        spfd = SunMan.Properties.Resources.Banana;
                    if (special_food[i][2] == 1)
                        spfd = SunMan.Properties.Resources.Orange;

                    if (special_food[i][3] == 1 && special_food[i][2] == 4)
                        spfd = SunMan.Properties.Resources.Heart;

                    e.Graphics.DrawImage(spfd, (float)special_food[i][0] * 32 + posunX - 8, (float)special_food[i][1] * 32 + posunY - 8);

                }
            //všichni duchové
            for (int i = 0; i < ghost_loc.Count(); i++)
            {
                Image ghstfd = SunMan.Properties.Resources.cload_sleep;
                Image ghst = SunMan.Properties.Resources.cload_green;
                if (ghost_loc[i][3] == 0)
                    ghst = SunMan.Properties.Resources.cload_green;
                if (ghost_loc[i][3] == 1)
                    ghst = SunMan.Properties.Resources.cload_blue;
                if (ghost_loc[i][3] == 2)
                    ghst = SunMan.Properties.Resources.cload_purple;


                if (special_food_eaten && ghost_loc[i][4] == 1)
                {
                    if (time_to_eat % 2 == 0)
                        if (blik)
                            blik = false;
                        else
                        if (!blik)
                            blik = true;
                    if(blik)
                    e.Graphics.DrawImage(ghstfd, (float)ghost_loc[i][0] * 32 + posunX - 16, (float)ghost_loc[i][1] * 32 + posunY - 16);
                }
                else
                if (ghost_loc[i][4] == 0)
                    e.Graphics.DrawImage(ghst, (float)ghost_loc[i][0] * 32 + posunX - 16, (float)ghost_loc[i][1] * 32 + posunY - 16);

            }
            //score
            FontStyle fntstl = FontStyle.Bold;
            Font fnt = new System.Drawing.Font("Arial", 10,fntstl);
            Point pnt = new Point(20, (dim[1] + 1) * 32 + 5);

            string tmp = score.ToString("00000");

            DrawString("SCORE: " + tmp, fnt, (float)pnt.X, (float)pnt.Y, e);
            
            Point pnt2 = new Point((dim[0]+1)*32+3, 5);
            for (int i = 0; i < lives; i++)
            {
                e.Graphics.DrawImage(Properties.Resources.SunManFrontImage, pnt2.X+10,pnt2.Y+10+i*32);
            }



            if (lives <= 0 && !dead)
            {
                Controls.Remove(pictureBox1);

                music.StopAllSounds();
                Stream wastedbgsnd = Properties.Resources.wastedsnd;
                music.AddSoundSourceFromIOStream(wastedbgsnd, "sndwstd");
                music.SoundVolume = (float)1;
                music.Play2D("sndwstd");
                timer1.Enabled = false;
                timer2.Enabled = false;
                

                SolidBrush PENnsylvania = new SolidBrush(Color.DimGray);
                e.Graphics.FillRectangle(PENnsylvania, 0, this.Size.Height / 2 - 50, this.Size.Width, 100);
                e.Graphics.DrawImage(Properties.Resources.wasted, this.Size.Width / 2 - 150, this.Size.Height / 2 - 150, 300, 300);
                e.Graphics.DrawImage(Properties.Resources.SunManFrontImage, this.Size.Width / 2 - 14-28, this.Size.Height / 2 + 70,3*28,3*28);
                timer3.Enabled = true;
                dead = true;
            }

        }
        public static void playsnd(Stream snd) 
        {
            if (lives <= 0)
                return;

            SoundPlayer plr = new SoundPlayer(snd);
            plr.Play();
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Right || e.KeyCode == Keys.Left)
                NEXTDirection = e.KeyCode;
            
            if(e.KeyCode == Keys.S)
                food.Clear();
        }

        public static void foodGen(int xmax,int ymax)
        {
            for (int ix = 0; ix <= xmax; ix++)
                for (int iy = 0; iy <= ymax; iy++)
                {
                    //for (int i = 0; i < special_food.Count; i++)
                    //{
                       // if(ix != special_food[i][0] && iy != special_food[i][1])
                        if (collisionNum(ix, iy) > 0 && !(ix == ghost_spawn[0] && iy == ghost_spawn[1]) && !(ix == sunman_spawn[0] && iy == sunman_spawn[1]))
                        {
                            int[] temp = { ix, iy };
                            food.Add(temp.ToList());
                            //break;
                        }
                    //}
                }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (seelogo && !playground)
            {
                this.Controls.Add(pictureBox0);
                pictureBox0.Location = new System.Drawing.Point(this.Size.Width / 2 - 130, this.Size.Height / 2 - 80);
                pictureBox0.Image = Properties.Resources.Taiyo_no_otoko_SunManLogo; //260x65
                pictureBox0.Height = 65;
                pictureBox0.Width = 260;
                pictureBox0.BackColor = Color.Transparent;
                pictureBox0.SizeMode = PictureBoxSizeMode.StretchImage;
                seelogo = false;
            }

            if (food.Count <= 0)
            {
                this_lvl++;
                if (this_lvl > 3)
                {
                    this_lvl = 1;
                    ghosts_max++;
                }

                special_food.Clear();
                dim = LoadLevel(this_lvl);
                generate_ghosts();
                invincibility = 30;
                this.Size = new System.Drawing.Size((dim[0] + 1) * 32 + 64, (dim[1] + 1) * 32 + 64);
                playground = true;
            }

            if (invincibility > 0)
            {
                invincibility--;
                if (invincibility % 2 == 0)
                {
                    if (pictureBox1.Visible)
                        pictureBox1.Visible = false;
                    else
                        pictureBox1.Visible = true;
                }
            }
            else
            if(!pictureBox1.Visible)
            {
                pictureBox1.Visible = true;
            }


            //double[] tempspd = SunManPosition;

            SunManPosition[0] = Math.Round(SunManPosition[0], 1);
            SunManPosition[1] = Math.Round(SunManPosition[1], 1);

            for (int i = 0; i < food.Count; i++)
                if (SunManPosition[0] == food[i][0] && SunManPosition[1] == food[i][1])
                {
                    food.RemoveAt(i);
                    score++;
                    playsnd(Properties.Resources.eaten);
                }

            for (int i = 0; i < special_food.Count; i++)
                if (SunManPosition[0] == special_food[i][0] && SunManPosition[1] == special_food[i][1])
                {
                    if (special_food[i][3] == 1 && special_food[i][2] == 4)
                        lives++;
                    else
                        special_food_eaten = true;

                    special_food.RemoveAt(i);
                    score += 9;
                    playsnd(Properties.Resources.NOM);
                }

            if ((collisionNum(SunManPosition[0], SunManPosition[1]) == 2
                || SunManDirection == Keys.Left && NEXTDirection == Keys.Right || SunManDirection == Keys.Right && NEXTDirection == Keys.Left
                || SunManDirection == Keys.Up && NEXTDirection == Keys.Down || SunManDirection == Keys.Down && NEXTDirection == Keys.Up)
                && ( NEXTDirection == Keys.Down && collisionNum(SunManPosition[0], SunManPosition[1] + 0.1) > 0
                || NEXTDirection == Keys.Up   && collisionNum(SunManPosition[0], SunManPosition[1] - 0.1) > 0
                || NEXTDirection == Keys.Right && collisionNum(SunManPosition[0] + 0.1, SunManPosition[1]) > 0
                || NEXTDirection == Keys.Left  && collisionNum(SunManPosition[0] - 0.1, SunManPosition[1]) > 0))
                SunManDirection = NEXTDirection;

            //int kol = collisionNum(SunManPosition[0], SunManPosition[1]); //pomocná proměnná // Watch breakpointu


            if (SunManDirection == Keys.Left && collisionNum(SunManPosition[0] - 0.1, SunManPosition[1]) > 0)
            {
                SunManPosition[0] -= (double)0.1;
                if (DrawnLookSunMan != Keys.Left)
                {
                    SMImage = SunMan.Properties.Resources.SunManLeft;
                    DrawnLookSunMan = Keys.Left;
                    pictureBox1.Image = SMImage;
                }
            }
            else
            if (SunManDirection == Keys.Right && collisionNum(SunManPosition[0] + 0.1, SunManPosition[1]) > 0)
            {
                SunManPosition[0] += (double)0.1;
                if (DrawnLookSunMan != Keys.Right)
                {
                    SMImage = SunMan.Properties.Resources.SunManRight;
                    DrawnLookSunMan = Keys.Right;
                    pictureBox1.Image = SMImage;
                }

            }
            else
            if (SunManDirection == Keys.Up && collisionNum(SunManPosition[0], SunManPosition[1] - 0.1) > 0)
            {
                SunManPosition[1] -= (double)0.1;
                if (DrawnLookSunMan != Keys.Up)
                {
                    SMImage = SunMan.Properties.Resources.SunManUp;
                    DrawnLookSunMan = Keys.Up;
                    pictureBox1.Image = SMImage;

                }
            }
            else
            if (SunManDirection == Keys.Down && collisionNum(SunManPosition[0], SunManPosition[1] + 0.1) > 0)
            {
                SunManPosition[1] += (double)0.1;
                if (DrawnLookSunMan != Keys.Down)
                {
                    SMImage = SunMan.Properties.Resources.SunManDown;
                    DrawnLookSunMan = Keys.Down;
                    pictureBox1.Image = SMImage;

                }

            }
            /*
            if (tempspd != SunManPosition && !pictureBox1.Enabled)
            pictureBox1.Enabled = true;

            if(tempspd == SunManPosition && pictureBox1.Enabled)
            pictureBox1.Enabled = false;*/

            if(invincibility == 0)
            for(int i = 0;i < ghost_loc.Count; i++)
            if ( ghost_loc[i][4] == 0 && ((Math.Abs(SunManPosition[0]*32 - ghost_loc[i][0]*32) <= 12) && (Math.Abs(SunManPosition[1]*32 - ghost_loc[i][1]*32) <= 12)))
                    {
                        lives--;
                        playsnd(Properties.Resources.SunManDead);
                        double[] tmpp = { sunman_spawn[0], sunman_spawn[1] };
                        SunManPosition = tmpp;
                        invincibility = 50;
                        SunManDirection = Keys.Right;
                        if (lives <= 0)
                        {
                            invincibility = 0;
                            double[] tmppp = { -30, -30 };
                            SunManPosition = tmppp;
                        }
                    }
            else
                        if(((Math.Abs(SunManPosition[0] * 32 - ghost_loc[i][0] * 32) <= 12) && (Math.Abs(SunManPosition[1] * 32 - ghost_loc[i][1] * 32) <= 12)) && ghost_loc[i][4] == 1)
                    {
                        playsnd(Properties.Resources.NOM);
                        score += 20;
                        ghost_loc.RemoveAt(i);
                        double[] tmp = { ghost_spawn[0], ghost_spawn[1], Math.Round((double)rand(0, 3), 0), Math.Round((double)rand(0, 2), 0), 0 };
                        ghost_loc.Add(tmp.ToList());
                    }

            pictureBox1.Location = new System.Drawing.Point((int)(SunManPosition[0] * 32 + posunX - 14), (int)(SunManPosition[1] * 32 + posunY - 14));
            
            this.Refresh();
            //this.Invalidate();

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (special_food_eaten && time_to_eat == 0)
            {
                time_to_eat = 600;
                for (int i = 0; i < ghost_loc.Count; i++)
                {
                    ghost_loc[i][4] = 1;
                }
            }

            if (!playground && ghost_loc.Count() == 0)
            {
                generate_ghosts();
                for (int i = 0; i < ghost_loc.Count(); i++)
                {
                    ghost_loc[i][2] = (double)rand(0, 3);
                    ghost_loc[i][3] = (double)rand(0, 2);
                }
            }
            
            for (int i = 0; i < ghost_loc.Count(); i++)
            { //X,Y,0-3 direction,0-2 image,0-1 consumable // direction 0-down;1-right;2-up;3-left; 
                if (ghost_loc[i][2] == 0) // down
                {
                    if (collisionNum(ghost_loc[i][0], ghost_loc[i][1] + 0.1) == 2)
                    {
                        ghost_loc[i][1] += 0.1;
                        ghost_loc[i][2] = (double)rand(0, 3);
                    }
                    else
                    if (collisionNum(ghost_loc[i][0], ghost_loc[i][1] + 0.1) != 0)
                    {
                        ghost_loc[i][1] += 0.1;
                    }
                    else
                        ghost_loc[i][2] = (double)rand(0, 3);
                }
                else
                if (ghost_loc[i][2] == 2) // up
                {
                    if (collisionNum(ghost_loc[i][0], ghost_loc[i][1] - 0.1) == 2)
                    {
                        ghost_loc[i][1] -= 0.1;
                        ghost_loc[i][2] = (double)rand(0, 3);
                    }else
                    if (collisionNum(ghost_loc[i][0], ghost_loc[i][1] - 0.1) == 1)
                    {
                        ghost_loc[i][1] -= 0.1;
                    }
                    else
                        ghost_loc[i][2] = (double)rand(0, 3);
                }
                else
                if (ghost_loc[i][2] == 1) // right
                {
                    if (collisionNum(ghost_loc[i][0] + 0.1, ghost_loc[i][1]) == 2)
                    {
                        ghost_loc[i][0] += 0.1;
                        ghost_loc[i][2] = (double)rand(0, 3);
                    }else
                    if (collisionNum(ghost_loc[i][0] + 0.1, ghost_loc[i][1]) != 0)
                    {
                        ghost_loc[i][0] += 0.1;
                    }
                    else
                        ghost_loc[i][2] = (double)rand(0, 3);
                }
                else
                if (ghost_loc[i][2] == 3) // left
                {
                    if (collisionNum(ghost_loc[i][0] - 0.1, ghost_loc[i][1]) == 2)
                    {
                        ghost_loc[i][0] -= 0.1;
                        ghost_loc[i][2] = (double)rand(0, 3);
                    }
                    else
                    if (collisionNum(ghost_loc[i][0] - 0.1, ghost_loc[i][1]) != 0)
                    {
                        ghost_loc[i][0] -= 0.1;
                    }
                    else
                        ghost_loc[i][2] = (double)rand(0, 3);
                }

                ghost_loc[i][0] = Math.Round(ghost_loc[i][0], 1);
                ghost_loc[i][1] = Math.Round(ghost_loc[i][1], 1);
            }

            time_to_eat--;

            if (time_to_eat <= 0)
            {
                special_food_eaten = false;
                time_to_eat = 0;
                for (int i = 0; i < ghost_loc.Count; i++)
                    ghost_loc[i][4] = 0;
            }

        }
        public static void generate_ghosts()
        {
            int num = ghosts_max;
            ghost_loc.Clear();

            for (int i = 0; i < num; i++)
            {
                double[] ghost = { ghost_spawn[0], ghost_spawn[1], Math.Round((double)rand(0, 3), 0), Math.Round((double)rand(0, 2), 0), 0 };

                ghost_loc.Add(ghost.ToList());
            }
        }
        public static int rand(int min, int max)
        {
            random_help_seed += 1;
            Random seed = new Random((int)(random_help_seed*17));
            Random rnd = new Random((int)DateTime.Now.Ticks+seed.Next(0,128)-(int)random_help_seed);
            int output = rnd.Next(min,max+1);
            if(random_help_seed > 255)
                random_help_seed = 0;

            return output;
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer4_Tick(object sender, EventArgs e)
        {
            Controls.Remove(pictureBox0);
            timer4.Enabled = false;
        }
    }
}
