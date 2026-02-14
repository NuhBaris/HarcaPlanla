using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace HarcaPlanla
{
    public partial class FormAnaMenü : Form
    {
        private Form aktifForm = null;
        
        bool isopenHarcamalar = true;
        
        bool isopenGelirler = true;
        bool isopenRaporlar = true;
        
        bool isopenButceler = true;

        private void PaneleFormAc(Form childForm)
        {
            if (aktifForm != null)
            {
                aktifForm.Close();
            }
            aktifForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panel3.Controls.Clear();
            panel3.Controls.Add(childForm);
            childForm.Show();
        }
        public FormAnaMenü()
        {
            InitializeComponent();
        }
        private void LogoYuvarlakYap(PictureBox picBox)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, picBox.Width, picBox.Height);
            picBox.Region = new Region(path);
        }
        private void FormAnaMenü_Load(object sender, EventArgs e)
        {

            label2.Text = DateTime.Now.Day.ToString() + "." + DateTime.Now.Month.ToString() + "."  + DateTime.Now.Year.ToString();

            LogoYuvarlakYap(pictureBox1);

            label1.Text= ClassKullanici.KullaniciAdi;
            //buttonHarcamalar 
            buttonHarcamalar.FlatStyle = FlatStyle.Flat;
            buttonHarcamalar.FlatAppearance.BorderSize = 0;
            buttonHarcamalar.Region = new Region(new RectangleF(0, 0, buttonHarcamalar.Width, buttonHarcamalar.Height));
            GraphicsPath path = new GraphicsPath();
            int radius = buttonHarcamalar.Height / 2; 
            path.AddArc(0, 0, radius * 2, radius * 2, 180, 90);
            path.AddArc(buttonHarcamalar.Width - radius * 2, 0, radius * 2, radius * 2, 270, 90);
            path.AddArc(buttonHarcamalar.Width - radius * 2, buttonHarcamalar.Height - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(0, buttonHarcamalar.Height - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            buttonHarcamalar.Region = new Region(path);
            //buttonHarcamalar 

            //buttongelirler 
            buttonGelirler.FlatStyle = FlatStyle.Flat;
            buttonGelirler.FlatAppearance.BorderSize = 0;
            buttonGelirler.Region = new Region(new RectangleF(0, 0, buttonGelirler.Width, buttonGelirler.Height));
            GraphicsPath path2 = new GraphicsPath();
            int radius2 = buttonGelirler.Height / 2;
            path2.AddArc(0, 0, radius2 * 2, radius2 * 2, 180, 90);
            path2.AddArc(buttonGelirler.Width - radius2 * 2, 0, radius2 * 2, radius2 * 2, 270, 90);
            path2.AddArc(buttonGelirler.Width - radius2 * 2, buttonGelirler.Height - radius2 * 2, radius2 * 2, radius2 * 2, 0, 90);
            path2.AddArc(0,  buttonGelirler.Height - radius2 * 2, radius2 * 2, radius2 * 2, 90, 90);
            path2.CloseFigure();
            buttonGelirler.Region = new Region(path2);
            //buttongelirler 

            //buttonButceler 
            buttonButceler.FlatStyle = FlatStyle.Flat;
            buttonButceler.FlatAppearance.BorderSize = 0;
            buttonButceler.Region = new Region(new RectangleF(0, 0, buttonButceler.Width, buttonButceler.Height));
            GraphicsPath path3 = new GraphicsPath();
            int radius3 = buttonButceler.Height / 2;
            path3.AddArc(0, 0, radius3 * 2, radius3 * 2, 180, 90);
            path3.AddArc(buttonButceler.Width - radius3 * 2, 0, radius3 * 2, radius3 * 2, 270, 90);
            path3.AddArc(buttonButceler.Width - radius3 * 2, buttonButceler.Height - radius3 * 2, radius3 * 2, radius3 * 2, 0, 90);
            path3.AddArc(0, buttonButceler.Height - radius3 * 2, radius3 * 2, radius3 * 2, 90, 90);
            path3.CloseFigure();
            buttonButceler.Region = new Region(path3);
            //buttonButceler 

            //buttonRaporlar
            buttonRaporlar.FlatStyle = FlatStyle.Flat;
            buttonRaporlar.FlatAppearance.BorderSize = 0;
            buttonRaporlar.Region = new Region(new RectangleF(0, 0, buttonRaporlar.Width, buttonRaporlar.Height));
            GraphicsPath path4 = new GraphicsPath();
            int radius4 = buttonRaporlar.Height / 2;
            path4.AddArc(0, 0, radius4 * 2, radius4 * 2, 180, 90);
            path4.AddArc(buttonRaporlar.Width - radius4 * 2, 0, radius4 * 2, radius4 * 2, 270, 90);
            path4.AddArc(buttonRaporlar.Width - radius4 * 2, buttonRaporlar.Height - radius4 * 2, radius4 * 2, radius4 * 2, 0, 90);
            path4.AddArc(0, buttonRaporlar.Height - radius4 * 2, radius4 * 2, radius4 * 2, 90, 90);
            path4.CloseFigure();
            buttonRaporlar.Region = new Region(path4);
            //buttonRaporlar
        }

        private void buttonHarcamalar_Paint(object sender, PaintEventArgs e)
        {
            
        }

       
        

        

        private void buttonHarcamalar_Click(object sender, EventArgs e)
        {
                  
            if (isopenHarcamalar == true)
            {
                buttonHarcamaEkle.Visible = true;
                buttonHarcamaListele.Visible = true;
                buttonGelirListelee.Visible = false;
                buttonGelirEkle.Visible = false;
                buttonButceEkle.Visible = false;
                buttonButceListele.Visible = false;
                isopenHarcamalar = false;
                isopenButceler = true;
                isopenRaporlar = true;
                isopenGelirler = true;
            }
            else
            {
                buttonHarcamaEkle.Visible = false;
                buttonHarcamaListele.Visible = false;
                isopenHarcamalar = true;
            }

        }
        
       

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        

        private void buttonButceler_Click(object sender, EventArgs e)
        {
            if (isopenButceler == true)
            {
                buttonButceEkle.Visible = true;
                buttonButceListele.Visible = true;
                buttonGelirEkle.Visible = false;
                buttonGelirListelee.Visible = false;
                buttonHarcamaEkle.Visible = false;
                buttonHarcamaListele.Visible = false;
                isopenGelirler = true;
                isopenButceler = false;
                isopenRaporlar = true;
                isopenHarcamalar = true;
            }
            else
            {
                buttonButceListele.Visible = false;
                buttonButceEkle.Visible = false;
                isopenButceler = true;
            }

        }

       

        private void buttonGelirler_Click(object sender, EventArgs e)
        {
            if(isopenGelirler == true)
            {
                buttonGelirEkle.Visible = true;
                buttonGelirListelee.Visible = true;
                buttonHarcamaEkle.Visible = false ;
                buttonHarcamaListele.Visible = false ;
                buttonButceEkle.Visible = false;
                buttonButceListele.Visible = false;
                isopenGelirler = false;
                isopenButceler = true;
                isopenHarcamalar = true ;
                isopenRaporlar = true ;
            }
            else
            {
                buttonGelirEkle.Visible = false;
                buttonGelirListelee.Visible = false;
                isopenGelirler = true;
            }
          

            

        }

        private void FormAnaMenü_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

       

        private void buttonHarcamaEkle_Click(object sender, EventArgs e)
        {
            PaneleFormAc(new FormHarcamalar());
            label1.Text = ClassKullanici.KullaniciAdi + ", " +  "Harcamalar";
        }


        private void buttonGelirEkle_Click(object sender, EventArgs e)
        {
            label1.Text = ClassKullanici.KullaniciAdi + ", " + "Gelirler";
            PaneleFormAc(new FormGelirler());
        }

       

        private void buttonHarcamaListele_Click(object sender, EventArgs e)
        {
            PaneleFormAc(new FormHarcamaListele());
            label1.Text = ClassKullanici.KullaniciAdi + ", " + "Harcamalar"; 
        }

       

        private void buttonGelirListelee_Click(object sender, EventArgs e)
        {
            label1.Text = ClassKullanici.KullaniciAdi + ", " + "Gelirler";
            PaneleFormAc(new FormGelirListele());
        }

        private void buttonButceListele_Click(object sender, EventArgs e)
        {
            label1.Text = ClassKullanici.KullaniciAdi + ", " + "Bütçeler";
            PaneleFormAc(new FormButceListele());
        }

        
        private void buttonButceEkle_Click(object sender, EventArgs e)
        {
            label1.Text = ClassKullanici.KullaniciAdi + ", " + "Bütçeler";
            PaneleFormAc(new FormButceEkle());
        }

        

        private void buttonRaporlar_Click(object sender, EventArgs e)
        {
            if (isopenRaporlar == true)
            {
                buttonGelirEkle.Visible = false;
                buttonGelirListelee.Visible = false;
                buttonHarcamaEkle.Visible = false;
                buttonHarcamaListele.Visible = false;
                buttonButceEkle.Visible = false;
                buttonButceListele.Visible = false;
                
                isopenGelirler = true;
                isopenRaporlar = false;
                isopenButceler = true;
                isopenHarcamalar = true;
            }
            else
            {
                isopenRaporlar = true;
            }
            label1.Text = ClassKullanici.KullaniciAdi + ", " + "Raporlar";
            PaneleFormAc(new FormRaporlar());
        }

        private void pictureBoxRaporlar_Click(object sender, EventArgs e)
        {
            label1.Text = ClassKullanici.KullaniciAdi + ", " + "Raporlar";
            PaneleFormAc(new FormRaporlar());
        }
    }
}
