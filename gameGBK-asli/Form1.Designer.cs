namespace gameGBK_asli
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pcbKomputer = new PictureBox();
            pcbPlayer = new PictureBox();
            btnGunting = new Button();
            btnKertas = new Button();
            btnBatu = new Button();
            axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            pcbResult = new PictureBox();
            lblSkor = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)pcbKomputer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbPlayer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbResult).BeginInit();
            SuspendLayout();
            // 
            // pcbKomputer
            // 
            pcbKomputer.BackColor = Color.Transparent;
            pcbKomputer.Image = Properties.Resources.GBK;
            pcbKomputer.Location = new Point(623, 132);
            pcbKomputer.Name = "pcbKomputer";
            pcbKomputer.Size = new Size(200, 260);
            pcbKomputer.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbKomputer.TabIndex = 0;
            pcbKomputer.TabStop = false;
            // 
            // pcbPlayer
            // 
            pcbPlayer.BackColor = Color.Transparent;
            pcbPlayer.Image = Properties.Resources.GBK;
            pcbPlayer.Location = new Point(109, 132);
            pcbPlayer.Name = "pcbPlayer";
            pcbPlayer.Size = new Size(200, 260);
            pcbPlayer.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbPlayer.TabIndex = 1;
            pcbPlayer.TabStop = false;
            pcbPlayer.Click += pcbPlayer_Click;
            // 
            // btnGunting
            // 
            btnGunting.BackColor = SystemColors.ActiveCaption;
            btnGunting.BackgroundImage = Properties.Resources.gunting;
            btnGunting.BackgroundImageLayout = ImageLayout.Stretch;
            btnGunting.Location = new Point(241, 449);
            btnGunting.Name = "btnGunting";
            btnGunting.Size = new Size(135, 125);
            btnGunting.TabIndex = 2;
            btnGunting.UseVisualStyleBackColor = false;
            btnGunting.Click += btnGunting_Click;
            // 
            // btnKertas
            // 
            btnKertas.BackgroundImage = Properties.Resources.kertas;
            btnKertas.BackgroundImageLayout = ImageLayout.Stretch;
            btnKertas.Location = new Point(402, 449);
            btnKertas.Name = "btnKertas";
            btnKertas.Size = new Size(135, 125);
            btnKertas.TabIndex = 3;
            btnKertas.UseVisualStyleBackColor = true;
            btnKertas.Click += btnKertas_Click;
            // 
            // btnBatu
            // 
            btnBatu.BackgroundImage = Properties.Resources.batu;
            btnBatu.BackgroundImageLayout = ImageLayout.Stretch;
            btnBatu.Location = new Point(561, 449);
            btnBatu.Name = "btnBatu";
            btnBatu.Size = new Size(135, 125);
            btnBatu.TabIndex = 4;
            btnBatu.UseVisualStyleBackColor = true;
            btnBatu.Click += btnBatu_Click;
            // 
            // axWindowsMediaPlayer1
            // 
            axWindowsMediaPlayer1.Enabled = true;
            axWindowsMediaPlayer1.Location = new Point(88, 158);
            axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            axWindowsMediaPlayer1.OcxState = (AxHost.State)resources.GetObject("axWindowsMediaPlayer1.OcxState");
            axWindowsMediaPlayer1.Size = new Size(782, 416);
            axWindowsMediaPlayer1.TabIndex = 5;
            axWindowsMediaPlayer1.Visible = false;
            // 
            // pcbResult
            // 
            pcbResult.BackColor = Color.Transparent;
            pcbResult.Location = new Point(402, 238);
            pcbResult.Name = "pcbResult";
            pcbResult.Size = new Size(125, 62);
            pcbResult.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbResult.TabIndex = 6;
            pcbResult.TabStop = false;
            // 
            // lblSkor
            // 
            lblSkor.AutoSize = true;
            lblSkor.BackColor = Color.Transparent;
            lblSkor.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSkor.ForeColor = Color.White;
            lblSkor.Location = new Point(178, 9);
            lblSkor.Name = "lblSkor";
            lblSkor.Size = new Size(29, 33);
            lblSkor.TabIndex = 8;
            lblSkor.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(160, 33);
            label1.TabIndex = 9;
            label1.Text = "Skor Player :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Times New Roman", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(273, 24);
            label2.Name = "label2";
            label2.Size = new Size(397, 90);
            label2.TabIndex = 10;
            label2.Text = "Hell GBK ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(178, 103);
            label3.Name = "label3";
            label3.Size = new Size(70, 26);
            label3.TabIndex = 11;
            label3.Text = "Player";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Times New Roman", 13.8F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(666, 103);
            label4.Name = "label4";
            label4.Size = new Size(106, 26);
            label4.TabIndex = 12;
            label4.Text = "Komputer";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(958, 597);
            Controls.Add(axWindowsMediaPlayer1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblSkor);
            Controls.Add(pcbResult);
            Controls.Add(btnBatu);
            Controls.Add(btnKertas);
            Controls.Add(btnGunting);
            Controls.Add(pcbPlayer);
            Controls.Add(pcbKomputer);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pcbKomputer).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbPlayer).EndInit();
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pcbKomputer;
        private PictureBox pcbPlayer;
        private Button btnGunting;
        private Button btnKertas;
        private Button btnBatu;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private PictureBox pcbResult;
        private Label lblSkor;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
