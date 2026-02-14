using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HarcaPlanla
{
    public partial class Form1 : Form
    {
        Timer LogoBuyutmeTimer = new Timer();
        bool LogoBuyume = false;
        int targetSize = 114;
        int originalSize = 100;
        int animationStep = 2;

        public Form1()
        {
            InitializeComponent();
        }

        private void MakePictureBoxRound(PictureBox picBox)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, picBox.Width, picBox.Height);
            picBox.Region = new Region(path);
        }

       

        private void Form1_Load(object sender, EventArgs e)
        {
            MakePictureBoxRound(pictureBox1);
            LogoBuyutmeTimer.Interval = 10;
            LogoBuyutmeTimer.Tick += LogoBuyutmeTimer_Tick;
        }

        private void LogoBuyutmeTimer_Tick(object sender, EventArgs e)
        {
            int centerX = pictureBox1.Left + pictureBox1.Width / 2;
            int centerY = pictureBox1.Top + pictureBox1.Height / 2;

            if (LogoBuyume && pictureBox1.Width < targetSize)
            {
                pictureBox1.Width = pictureBox1.Width + animationStep;
                pictureBox1.Height = pictureBox1.Height + animationStep;
            }
            else if (!LogoBuyume && pictureBox1.Width > originalSize)
            {
                pictureBox1.Width = pictureBox1.Width - animationStep;
                pictureBox1.Height = pictureBox1.Height - animationStep;
            }
            else
            {
                LogoBuyutmeTimer.Stop();
            }
            
            pictureBox1.Left = centerX - pictureBox1.Width / 2;
            pictureBox1.Top = centerY - pictureBox1.Height / 2;

            MakePictureBoxRound(pictureBox1);
        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            LogoBuyume = true;
            LogoBuyutmeTimer.Start();
        
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            LogoBuyume = false;
            LogoBuyutmeTimer.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormKayit formKayit = new FormKayit();
            formKayit.ShowDialog();
        }

        private void buttonGiris_Click(object sender, EventArgs e)
        {
            FormGirisYap formGirisYap = new FormGirisYap();
            formGirisYap.Owner = this;
            formGirisYap.ShowDialog();
        }

        private void buttonKayit_Click(object sender, EventArgs e)
        {
            FormKayit formKayit = new FormKayit();
            formKayit.ShowDialog();
        }
    }
}
