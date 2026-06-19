using System.Windows.Forms.PropertyGridInternal;

namespace gameGBK_asli
{
    public partial class Form1 : Form
    {
        int skor = 0;
        public string tangkap { get; set; }
        
        public Form1()
        {
            InitializeComponent();
        }
        private void btnGunting_Click(object sender, EventArgs e)
        {
            pcbPlayer.Image = Properties.Resources.gunting;
            int komputer = new Random().Next(0, 3);
            cekCPU(komputer);
            cek(0, komputer);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            resetPic();
            axWindowsMediaPlayer1.Location = new System.Drawing.Point(11, 12);
            //if (pcbKomputer.Image != null)
            //{
            //    Image img = pcbKomputer.Image;
            //    img.RotateFlip(RotateFlipType.RotateNoneFlipX);
            //    pcbKomputer.Image = img;
            //}
        }

        void cek(int player, int komputer)
        {
            if (player == komputer)
            {
                pcbResult.Image = Properties.Resources.draw;
                axWindowsMediaPlayer1.URL = Application.StartupPath + "\\sound\\draw.mp3";
                axWindowsMediaPlayer1.settings.volume = 100;
                DialogResult msg = MessageBox.Show("Lanjut ga bos?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (msg == DialogResult.Yes)
                {

                }
                else
                {
                    skor = 0;
                    MessageBox.Show("Hartur nuhun atos main");
                    this.Close();
                }

            }
            else if ((player == 0 && komputer == 1) || // gunting vs kertas
                    (player == 1 && komputer == 2) || // kertas vs batu
                    (player == 2 && komputer == 0)) // batu vs gunting
            {
                pcbResult.Image = Properties.Resources.win;
                axWindowsMediaPlayer1.URL = Application.StartupPath + "\\sound\\win.mp3";
                axWindowsMediaPlayer1.settings.volume = 100;
                skor++;
                lblSkor.Text = skor.ToString();

                DialogResult msg = MessageBox.Show("Lanjut ga nich?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (msg == DialogResult.Yes)
                {
                    cekWin();
                    resetPic();
                }
                else
                {
                    MessageBox.Show("Hartur nuhun pisan");
                    skor = 0;
                    this.Close();
                }
            }
            else
            {
                pcbResult.Image = Properties.Resources.lose;
                axWindowsMediaPlayer1.URL = Application.StartupPath + "\\sound\\loser.mp3";
                axWindowsMediaPlayer1.settings.volume = 100;
                DialogResult msg = MessageBox.Show("Lanjut Main ? ", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (msg == DialogResult.Yes)
                {
                    resetPic();
                }
                else
                {
                    skor = 0;
                    MessageBox.Show("hanupis nuhun pisan");
                    this.Close();
                }

            }
        }
        void cekCPU(int komputer)
        {
            if (komputer == 0)
            {
                pcbKomputer.Image = Properties.Resources.gunting;
            }
            else if (komputer == 1)
            {
                pcbKomputer.Image = Properties.Resources.kertas;
            }
            else if (komputer == 2)
            {
                pcbKomputer.Image = Properties.Resources.batu;
            }
        }
        void cekWin()
        {
            if (lblSkor.Text == "3")
            {
                axWindowsMediaPlayer1.Visible = true;
                axWindowsMediaPlayer1.uiMode = "none";
                axWindowsMediaPlayer1.settings.volume = 100;
                axWindowsMediaPlayer1.URL = Application.StartupPath + "\\sound\\selebrasi.mp4";
                MessageBox.Show("masih lanjut?", "konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                axWindowsMediaPlayer1.close();
                axWindowsMediaPlayer1.Visible = false;
            }
            else if (lblSkor.Text == "6")
            {
                axWindowsMediaPlayer1.Visible = true;
                axWindowsMediaPlayer1.uiMode = "none";
                axWindowsMediaPlayer1.settings.volume = 100;
                axWindowsMediaPlayer1.URL = Application.StartupPath + "\\sound\\selebrasi2.mp4";
                MessageBox.Show("masih lanjut?", "konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                axWindowsMediaPlayer1.close();
                axWindowsMediaPlayer1.Visible = false;
            }
            else if (lblSkor.Text == "10")
            {
                axWindowsMediaPlayer1.Visible = true;
                axWindowsMediaPlayer1.uiMode = "none";
                axWindowsMediaPlayer1.settings.volume = 100;
                axWindowsMediaPlayer1.URL = Application.StartupPath + "\\sound\\selebb3.mp4";
                MessageBox.Show("masih lanjut?", "konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                axWindowsMediaPlayer1.close();
                axWindowsMediaPlayer1.Visible = false;
            }
        }
        void resetPic()
        {
            pcbKomputer.Image = Properties.Resources.GBK;
            pcbPlayer.Image = Properties.Resources.GBK;
            pcbResult.Image = null;
        }

        private void btnKertas_Click(object sender, EventArgs e)
        {
            pcbPlayer.Image = Properties.Resources.kertas;
            int komputer = new Random().Next(0, 3);
            cekCPU(komputer);
            cek(1, komputer);
        }

        private void btnBatu_Click(object sender, EventArgs e)
        {
            pcbPlayer.Image = Properties.Resources.batu;
            int komputer = new Random().Next(0, 3);
            cekCPU(komputer);
            cek(2, komputer);
        }

        private void pcbPlayer_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
