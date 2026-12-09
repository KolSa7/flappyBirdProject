using System.Reflection.Metadata.Ecma335;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace flappyBirdProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        //alapból folyamatosan lefele megy az objektum, ha space, akkor felfele megy 0,5 mpig x mpig
        //oszlopok konstans mozognak balra
        //oszlop osztaly

        DispatcherTimer timer;
        Random rnd = new Random();
        int difficulty = -1;//ha implementelem, a jatek sebesseget fogja impactelni
        double speed;
        int passedColumns;
        int raintime;
        int fogTime;
        bool isFog = false;
        bool noClip = false;
        bool rain=false;
        public MainWindow()
        {
            InitializeComponent();
            GenerateRainParticles();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(20);
            timer.Tick += timer_Tick;
        }

        private void MoveClouds()
        {
            foreach (Image img in game.Children.OfType<Image>())
            {
                if (img.Name != "player") 
                { 
                    double objPos = Canvas.GetLeft(img);
                    Canvas.GetTop(img);
                    if (objPos < -300)
                    {
                        Canvas.SetLeft(img, 800);
                        Canvas.SetTop(img, rnd.Next(0, 200));
                    }
                    else
                    {
                        Canvas.SetLeft(img, objPos - 3);
                    }
                }
            }
        }

        private void Init(bool isRestart=false)
        {
            int objCounter = 0;
            double lastPos = 0;
            foreach (Rectangle obj in game.Children.OfType<Rectangle>())
            {
                if (obj.Tag.ToString() == "pipe")
                {
                    double objlocation = Canvas.GetLeft(obj);
                    if (isRestart) 
                    { 
                        Canvas.SetLeft(obj, objlocation + 450); 
                    }
                    if (objCounter % 2 == 0)
                    {
                        lastPos = rnd.Next(-100, 100) - 200;
                        Canvas.SetTop(obj, lastPos);
                    }
                    else
                    {
                        Canvas.SetTop(obj, lastPos + 500);
                    }
                    objCounter++;
                }
            }
            if (isRestart)
            {
                Canvas.SetTop(player, 250);
                removeRain();
                Fog.Visibility = Visibility.Hidden;
            }
            else
            {
            MainMenu.Visibility = Visibility.Hidden;
            }
            timer.Start();
            raintime = 2; //demo jelleggel ennyi, amugy rnd.Next(10, 20);
            fogTime = 4;
            speed = 1;
            passedColumns = 0;
            ScoreText.Visibility = Visibility.Visible;
            ScoreText.Text = "Score: 0";
            isFog = false;
            noClip = false;
            rain = false;
        }

        

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(this);
        }

        private void timer_Tick(object? sender, EventArgs e)
        {
            if (passedColumns >= raintime && !rain)
            {
                rain = true;
                game.Background = new SolidColorBrush(Colors.DarkGray);
                ShowRain();
            }
            else if (passedColumns >= raintime + 10 && rain)
            {
                rain = false;
                raintime = passedColumns + rnd.Next(10, 20);
                removeRain();
            }
            else if (passedColumns >= fogTime && !isFog)
            {
                Fog.Visibility = Visibility.Visible;
                isFog = true;
            }
            else if (passedColumns >= fogTime + 10 && isFog)
            {
                Fog.Visibility = Visibility.Hidden;
                fogTime = passedColumns + rnd.Next(10, 20);
                isFog = false;
            }
            else if(!rain && !isFog) 
            {
                game.Background = new SolidColorBrush(Colors.Cyan);
            }

            MoveClouds();
            MoveObstackles();
            MovePlayer();
            if (!noClip)
            {
                CheckCollisions();
            }
            ScoreText.Text = "Score: " + passedColumns;
        }

        private void ShowRain()
        {
            foreach (var obj in game.Children.OfType<Rectangle>().Where(r => r.Tag?.ToString() == "raindrop"))
            {
                obj.Visibility = Visibility.Visible;
            }
        }

        private void removeRain()
        {
            foreach(var obj in game.Children.OfType<Rectangle>().Where(r => r.Tag?.ToString() == "raindrop"))
            {
                obj.Visibility=Visibility.Hidden;
            }
            
        }

        private void GenerateRainParticles()
        {
            for (int i = 0; i < 100; i++)
            {
                Rectangle rainDrop = new Rectangle
                {
                    Width = 2,
                    Height = 10,
                    Fill = new SolidColorBrush(Colors.Blue),
                    Tag = "raindrop",
                    Visibility = Visibility.Hidden
                    
                };
                Canvas.SetZIndex(rainDrop, rnd.Next(0,2));
                Canvas.SetLeft(rainDrop, rnd.Next(0, 800));
                Canvas.SetTop(rainDrop, rnd.Next(-500, 0));
                game.Children.Add(rainDrop);
            }
        }

        private void MovePlayer()
        {
            double currentPos = Canvas.GetTop(player);

            if (currentPos < 0)
            {
                speed = 0;
                Canvas.SetTop(player, 0);

            }
            else if ((currentPos > 440 && speed != 10) || (rain && speed != 5 && currentPos > 440))
            {
                speed = 0;
                Canvas.SetTop(player, 440);
            }
            else
            {
                if (speed <= 6)
                {
                    speed += 1;
                }
                Canvas.SetTop(player, currentPos + speed);
            }
        }
        private void CheckCollisions() 
        { 
            foreach (var obstacle in game.Children.OfType<Rectangle>())
            {
                if (obstacle.Tag.ToString() == "pipe")
                {
                    Rect pipeCollision = new Rect(Canvas.GetLeft(obstacle), Canvas.GetTop(obstacle), obstacle.Width, obstacle.Height);
                    Rect playerCollision = new Rect(Canvas.GetLeft(player)+5, Canvas.GetTop(player)+5, player.Width-10, player.Height-10);
                
                    if (pipeCollision.IntersectsWith(playerCollision))
                    {
                        gameOver();
                    }
                }
            }
        }
        private void gameOver()
        {
            timer.Stop();
            var result = MessageBox.Show("Game Over! Your score: " + passedColumns.ToString(), "Game over", MessageBoxButton.RetryCancel);
            switch (result)
            {
                case MessageBoxResult.Retry:
                    Init(true);
                    break;
                case MessageBoxResult.Cancel:
                    System.Environment.Exit(0);
                    break;
            }
        }
        private void MoveObstackles() 
        {
            int objCounter = 0;
            double lastPos = 0;
            foreach (Rectangle obj in game.Children.OfType<Rectangle>())
            {
                if (obj.Tag.ToString() == "pipe")
                {
                    double objPos = Canvas.GetLeft(obj);
                    Canvas.SetLeft(obj, objPos + difficulty * 5);
                    if (objPos < -200)
                    {
                        Canvas.SetLeft(obj, 800);
                        if (objCounter % 2 == 0)
                        {
                            lastPos = rnd.Next(-100, 100) - 200;
                            Canvas.SetTop(obj, lastPos);
                        }
                        else
                        {
                            Canvas.SetTop(obj, lastPos + 500);
                        }
                    }
                    if (objPos == 50 && objCounter % 2 == 0)
                    {
                        passedColumns++;
                    }
                    objCounter++;
                }
                else if(obj.Tag.ToString() == "raindrop"&&rain)
                {
                    double objPos = Canvas.GetTop(obj);
                    Canvas.GetLeft(obj);
                    if (objPos > 500)
                    {
                        Canvas.SetTop(obj, 0);
                        Canvas.SetLeft(obj, rnd.Next(0, 800));
                    }
                    else
                    {
                        Canvas.SetTop(obj, objPos + 5);
                    }
                }

            }
            
        }
        private void OnKeyDownHandler(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space || e.Key == Key.Up)
            {
                speed =rain? 6/difficulty: 10/difficulty;
            }
            if (e.Key == Key.Enter)
            {
                gameOver();
            }
            if (e.Key == Key.Escape)
            {
                noClip=true;
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            Init();
        }
    }
}