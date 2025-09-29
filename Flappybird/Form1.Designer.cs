namespace Flappybird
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            FlappyBırd = new PictureBox();
            BoruUst = new PictureBox();
            BoruAlt = new PictureBox();
            Zemin = new PictureBox();
            scoreText = new Label();
            gameTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)FlappyBırd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BoruUst).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BoruAlt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Zemin).BeginInit();
            SuspendLayout();
            // 
            // FlappyBırd
            // 
            FlappyBırd.Image = (Image)resources.GetObject("FlappyBırd.Image");
            FlappyBırd.Location = new Point(34, 219);
            FlappyBırd.Name = "FlappyBırd";
            FlappyBırd.Size = new Size(100, 65);
            FlappyBırd.SizeMode = PictureBoxSizeMode.StretchImage;
            FlappyBırd.TabIndex = 0;
            FlappyBırd.TabStop = false;
            // 
            // BoruUst
            // 
            BoruUst.Image = (Image)resources.GetObject("BoruUst.Image");
            BoruUst.Location = new Point(478, 1);
            BoruUst.Name = "BoruUst";
            BoruUst.Size = new Size(100, 156);
            BoruUst.SizeMode = PictureBoxSizeMode.StretchImage;
            BoruUst.TabIndex = 1;
            BoruUst.TabStop = false;
            // 
            // BoruAlt
            // 
            BoruAlt.Image = (Image)resources.GetObject("BoruAlt.Image");
            BoruAlt.Location = new Point(478, 364);
            BoruAlt.Name = "BoruAlt";
            BoruAlt.Size = new Size(100, 146);
            BoruAlt.SizeMode = PictureBoxSizeMode.StretchImage;
            BoruAlt.TabIndex = 2;
            BoruAlt.TabStop = false;
            // 
            // Zemin
            // 
            Zemin.BackColor = Color.Green;
            Zemin.Location = new Point(0, 503);
            Zemin.Name = "Zemin";
            Zemin.Size = new Size(678, 50);
            Zemin.TabIndex = 3;
            Zemin.TabStop = false;
            // 
            // scoreText
            // 
            scoreText.AutoSize = true;
            scoreText.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            scoreText.Location = new Point(20, 22);
            scoreText.Name = "scoreText";
            scoreText.Size = new Size(87, 25);
            scoreText.TabIndex = 4;
            scoreText.Text = "SCORE:0";
            // 
            // gameTimer
            // 
            gameTimer.Enabled = true;
            gameTimer.Interval = 20;
            gameTimer.Tick += gameTimerEvent;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 255, 255);
            ClientSize = new Size(673, 659);
            Controls.Add(FlappyBırd);
            Controls.Add(scoreText);
            Controls.Add(Zemin);
            Controls.Add(BoruAlt);
            Controls.Add(BoruUst);
            Name = "Form1";
            Text = "Flappy Bird Game";
            KeyDown += gamekeyisdown;
            KeyUp += gamekeyisup;
            ((System.ComponentModel.ISupportInitialize)FlappyBırd).EndInit();
            ((System.ComponentModel.ISupportInitialize)BoruUst).EndInit();
            ((System.ComponentModel.ISupportInitialize)BoruAlt).EndInit();
            ((System.ComponentModel.ISupportInitialize)Zemin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox FlappyBırd;
        private PictureBox BoruUst;
        private PictureBox BoruAlt;
        private PictureBox Zemin;
        private Label scoreText;
        private System.Windows.Forms.Timer gameTimer;
    }
}
