namespace Flappybird
{
    public partial class Form1 : Form
    {
        int boruHýzý = 8;
        int gravity = 15;
        int score = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            FlappyBýrd.Top += gravity;
            BoruAlt.Left-= boruHýzý;
            BoruUst.Left -= boruHýzý;
            scoreText.Text = "Score: " + score;
            if(BoruAlt.Left<-150)
            {
                BoruAlt.Left = 800;
                score++;
            }
            if(BoruUst.Left<-180)
            {
                BoruUst.Left = 950;
                score++;
            }
            if(FlappyBýrd.Bounds.IntersectsWith(BoruAlt.Bounds)||FlappyBýrd.Bounds.IntersectsWith(BoruUst.Bounds)||FlappyBýrd.Bounds.IntersectsWith(Zemin.Bounds))
            {
                endGame();
            }
            if(score>5)
            {
                boruHýzý = 15;
            }
            if(FlappyBýrd.Top<-25)
            {
                endGame();
            }
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
           if (e.KeyCode==Keys.Space)
            {
                gravity = -10;
            }
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 10;
            }
        }
        private void endGame()
        {
            gameTimer.Stop();
            scoreText.Text = "GAME OVER";
        }  
    }
}
