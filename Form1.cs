using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CarRacingMiniGame
{
    public class CActorCar
    {
        public int x, y, dx, dy;
        public int flag = 0;
        public int flagcrash = 0;
        public int swervectr = 0;
        public int swervectl = 0;
        public Bitmap img;
    }
    public class CAdvActor
    {
        public Rectangle rcDst, rcSrc;
        public Bitmap img;
    }
    public partial class Form1 : Form
    {
        List<CActorCar> LCar = new List<CActorCar>();
        List<CActorCar> LCar2 = new List<CActorCar>();
        List<CAdvActor> LActs = new List<CAdvActor>();
        Timer tt = new Timer();
        int cttick = 0;
        Bitmap off;
        public int yyy = 250;
        public int flagspawn = 0;
        public int flagcrash2 = 0;
        public int score = 0;
        public Form1()
        {
            this.WindowState = FormWindowState.Maximized;
            this.Load += new EventHandler(Form1_Load);
            //this.Size = new Size(800, 500);
            this.Paint += new PaintEventHandler(Form1_Paint);
            this.KeyDown += new KeyEventHandler(Form1_KeyDown);

            tt.Tick += new EventHandler(tt_Tick);
            tt.Interval = 100;
            tt.Start();
        }

        void tt_Tick(object sender, EventArgs e)
        {

            if (cttick % 3 == 0)
            {
                KeepScore();
            }
            LActs[0].rcSrc.X += 1;
            if (cttick % 2 == 0)
            {
                LActs[0].rcSrc.X += 40;
                if (LActs[0].rcSrc.X >= LActs[0].img.Width)
                {
                    LActs[0].rcSrc.X = 0;
                }
            }

            if (cttick % 50 == 0)
            {
                //SpawnLocation();
                if (flagspawn == 0)
                {

                    CreateActorCar2();
                    flagspawn = 1;
                }
                else
                {

                    CreateActorCar3();
                    flagspawn = 0;
                }
            }

            if (cttick % 1 == 0)
            {
                CrashCar2();
                MoveCar2();
            }
            cttick++;
            DrawDubb(this.CreateGraphics());
        }
        void KeepScore()
        {
            score++;
            string scoreString = score.ToString();
            this.Text = scoreString;

        }


        void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            //switch (e.KeyCode)
            //{
            //    case Keys.Right:
            //        LActs[0].rcSrc.X += 40;
            //        if (LActs[0].rcSrc.X >= LActs[0].img.Width)
            //        {
            //            LActs[0].rcSrc.X = 0;
            //        }
            //        break;
            //    case Keys.Left:
            //        break;
            //}
            switch (e.KeyCode)
            {
                case Keys.Up:
                    LCar[0].swervectl++;
                    LCar[0].y -= 150;
                    CrashCar();
                    LCar[0].swervectr = 0;

                    break;
                case Keys.Down:
                    LCar[0].swervectr++;
                    LCar[0].y += 150;
                    CrashCar();
                    LCar[0].swervectl = 0;
                    break;

            }
            DrawDubb(this.CreateGraphics());
        }

        void Form1_Paint(object sender, PaintEventArgs e)
        {
            DrawDubb(e.Graphics);
        }

        void DrawScene(Graphics g)
        {
            g.Clear(Color.Black);

            for (int i = 0; i < LActs.Count; i++)
            {
                if (LActs[i].rcSrc.X + ClientSize.Width > LActs[i].img.Width)
                {
                    //1
                    int cxRem = LActs[i].img.Width - LActs[i].rcSrc.X;
                    Rectangle Dst1 = new Rectangle(0, 0, cxRem, ClientSize.Height);
                    Rectangle Src1 = new Rectangle(LActs[i].rcSrc.X, 0, cxRem, ClientSize.Height);
                    g.DrawImage(LActs[i].img, Dst1, Src1, GraphicsUnit.Pixel);
                    //2
                    int cxRem2 = ClientSize.Width - cxRem;
                    Rectangle src2 = new Rectangle(0, 0, cxRem2, ClientSize.Height);
                    Rectangle Dst2 = new Rectangle(cxRem, 0, cxRem2, ClientSize.Height);
                    g.DrawImage(LActs[i].img, Dst2, src2, GraphicsUnit.Pixel);
                }
                else
                {
                    g.DrawImage(LActs[i].img, LActs[i].rcDst, LActs[i].rcSrc, GraphicsUnit.Pixel);
                }
                for (int k = 0; k < LCar.Count; k++)
                {
                    g.DrawImage(LCar[k].img, LCar[k].x, LCar[k].y);
                }
                for (int v = 0; v < LCar2.Count; v++)
                {
                    g.DrawImage(LCar2[v].img, LCar2[v].x, LCar2[v].y);
                }
            }
        }
        //void SpawnLocation()
        //{
        //    Random RR = new Random();
        //    flagspawn = RR.Next(0, 1);
        //}
        void DrawDubb(Graphics g)
        {
            Graphics g2 = Graphics.FromImage(off);
            DrawScene(g2);
            g.DrawImage(off, 0, 0);
        }
        void Form1_Load(object sender, EventArgs e)
        {
            off = new Bitmap(ClientSize.Width, ClientSize.Height);
            CreateActor();
            CreateActorCar();
        }
        void MoveCar()
        {
            for (int i = 0; i < LCar.Count; i++)
            {
                LCar[i].y += 50;//* LCar[i].dy;
            }
        }
        void MoveCar2()
        {
            //for (int k = 0; k < LCar2.Count; k++)
            //{

            //}
            // CrashCar2();
            for (int i = 0; i < LCar2.Count; i++)
            {

                CrashCar2();
                if (LCar2[i].x + LCar2[i].img.Width >= this.ClientSize.Width - ClientSize.Width)
                {
                    LCar2[i].x -= 20;//* LCar[i].dy;
                }

            }


        }
        void CrashCar2()
        {
            for (int i = 0; i < LCar2.Count; i++)
            {
                if (LCar[0].x <= LCar2[i].x + LCar2[i].img.Width &&
                            LCar[0].x + LCar[0].img.Width >= LCar2[i].x &&
                            LCar[0].y < +LCar2[i].y + LCar2[i].img.Height &&
                            LCar[0].y + LCar[0].img.Height >= LCar2[i].y)
                {
                    MessageBox.Show("Crash!" + "    Your Score is: " + score);
                }
            }
        }
        void CrashCar()
        {
            for (int i = 0; i < LCar.Count; i++)
            {
                if (LCar[0].swervectl > 1)
                {
                    MessageBox.Show("Crash!" + "    Your Score is: " + score);
                }
                if (LCar[0].swervectr > 1)
                {
                    MessageBox.Show("Crash!" + "    Your Score is: " + score);
                }

            }
        }
        public int roadupx, roadupy, roaddownx, roaddowny;
        void CreateActorCar()
        {
            CActorCar pnn = new CActorCar();
            pnn.img = new Bitmap("2.bmp");
            pnn.x = 50;
            pnn.y = 250;
            pnn.img.MakeTransparent(pnn.img.GetPixel(0, 0));
            LCar.Add(pnn);
        }

        void CreateActorCar2()
        {
            Random RR = new Random();
            CActorCar pnn2 = new CActorCar();
            pnn2.img = new Bitmap("2.bmp");
            pnn2.x = this.ClientSize.Width - 100;
            pnn2.y = 250;
            pnn2.img.MakeTransparent(pnn2.img.GetPixel(0, 0));
            LCar2.Add(pnn2);
        }
        void CreateActorCar3()
        {
            Random RR = new Random();
            CActorCar pnn3 = new CActorCar();
            pnn3.img = new Bitmap("2.bmp");
            pnn3.x = this.ClientSize.Width - 100;
            pnn3.y = 100;
            pnn3.img.MakeTransparent(pnn3.img.GetPixel(0, 0));
            LCar2.Add(pnn3);
        }
        void CreateActor()
        {
            CAdvActor pnn = new CAdvActor();
            pnn.img = new Bitmap("1.bmp");
            pnn.rcSrc = new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height);
            pnn.rcDst = new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height);

            LActs.Add(pnn);
        }
    }
}

