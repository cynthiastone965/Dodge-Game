using System.Diagnostics;
using System.Timers;

namespace Dodge_Game
{
    public partial class Form1 : Form
    {
        // hero Data
        Rectangle hero = new Rectangle(10, 700, 50, 50);
        SolidBrush blueBrush = new SolidBrush(Color.Blue);

        bool upArrow = false;
        bool downArrow = false;
        bool leftArrow = false;
        bool rightArrow = false;

        int heroSpeed = 10;

        // obstacle data
        List<Rectangle> leftCol = new List<Rectangle>();
        int colWidth = 30;
        int colHeight = 50;
        int leftX = 600;
        int colSpeed = 10;
        SolidBrush greenBrush = new SolidBrush(Color.Green);
        // Right Obstacle
        List<Rectangle> rightCol = new List<Rectangle>();
        int rightX = 1200;
        SolidBrush redBrush = new SolidBrush(Color.Red);
        int rightSpeed = 12;








        //setting up stopwatch
        Stopwatch stopWatch = new Stopwatch();
        double lastEventTime = 0;
        double lastEventTimeR = 0;
        double eventInterval = 1000;
        double rightInterval = 1000;

        bool timeToGo = false;
        bool timeToGoRight = false;

        public Form1()
        {
            InitializeComponent();
            Rectangle newCol = new Rectangle(leftX, 0, 30, 50);
            leftCol.Add(newCol);
            Rectangle newColR = new Rectangle(rightX, 0, 30, 50);
            rightCol.Add(newColR);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            stopWatch.Start();
        }
        private void heroMove()
        {
            if (upArrow)
             hero.Y -= heroSpeed;
            if (downArrow)
                hero.Y += heroSpeed;
            if (leftArrow)
                hero.X -= heroSpeed;
            if (rightArrow)
                hero.X += heroSpeed;

        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(blueBrush, hero);
            for (int i = 0; i< leftCol.Count; i++)
            {
                e.Graphics.FillRectangle(greenBrush, leftCol[i]);
                
            }
            for (int i = 0; i<rightCol.Count; i++)
            {
                e.Graphics.FillRectangle(redBrush, rightCol[i]);

            }
           
        }

        private void sWatch()
        {
            double elapsed = stopWatch.ElapsedMilliseconds;
            
            if (elapsed - lastEventTime > eventInterval)
            {
                timeToGo = true;
                lastEventTime = elapsed;
                
            }
            if (elapsed - lastEventTimeR> rightInterval)
            {
                timeToGoRight = true;
                lastEventTimeR = elapsed;

            }


        }

        private void colDrop()
        {
            for (int i = 0; i < leftCol.Count; i++)
            {
                int y = leftCol[i].Y + colSpeed;
                
                leftCol[i] = new Rectangle(leftX, y, 30, 50);
                
            }
            for (int i = 0; i<rightCol.Count; i++)
            {
                int yR = rightCol[i].Y + rightSpeed;
                rightCol[i] = new Rectangle(rightX, yR, 30, 50);
            }
        }

        private void colGenerate()
        {
            if (timeToGo)
            {
                Rectangle nextCol = new Rectangle(leftX,0,30,50);
                leftCol.Add(nextCol);
               
                timeToGo = false;
            }
            if (timeToGoRight)
            {
                Rectangle nextCol = new Rectangle(rightX, 0, 30, 50);
                rightCol.Add(nextCol);

                timeToGoRight = false;

            }


        }

        private void checkCollision()
        {
            for (int i = 0; i < leftCol.Count; i++)
            {
                if (hero.IntersectsWith(leftCol[i]))
                    hero.X = 0;
            }
            for (int i = 0; i < rightCol.Count; i++)
                if (hero.IntersectsWith(rightCol[i]))
                    hero.X = 0;
        }
            
           private void checkWin()
        {
            Rectangle winRect = new Rectangle(winLabel.Left, winLabel.Top, winLabel.Width,winLabel.Height);
            if (hero.IntersectsWith(winRect))
                winLabel.Text = "YOU DID IT!";


        }

        


        private void gameTimer_Tick(object sender, EventArgs e)
        {
            sWatch();
            colDrop();
            colGenerate();
            heroMove();
            checkCollision();
            checkWin();
            Refresh();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case (Keys.Up):
                    upArrow = true;
                    break;
                case (Keys.Down):
                    downArrow = true;
                    break;
                case (Keys.Left):
                    leftArrow = true;
                    break;
                case (Keys.Right):
                    rightArrow = true;
                    break;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case (Keys.Up):
                    upArrow = false;
                    break;
                case (Keys.Down):
                    downArrow = false;
                    break;
                case (Keys.Left):
                    leftArrow = false;
                    break;
                case (Keys.Right):
                    rightArrow = false;
                    break;
            }
        }
    }
}
