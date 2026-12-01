using System.Windows;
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
        DispatcherTimer clouds;
        Random rnd = new Random();
        int difficulty = -1;//befolyasolja az ugras merteket, a jatek sebesseget
        double speed = 1;
        int passedColumns = 0;
        bool rain=false;
        int raintime=0;
        int fogTime = 0;
        public MainWindow()
        {
            InitializeComponent();
            clouds=new DispatcherTimer();
            clouds.Interval = TimeSpan.FromMilliseconds(20);
            clouds.Tick += clouds_tick;
            clouds.Start();
        }

        private void clouds_tick(object? sender, EventArgs e)
        {
            foreach (Image img in game.Children.OfType<Image>())
            {

                double objPos = Canvas.GetLeft(img);
                Canvas.GetTop(img);
                if (objPos < 0)
                {
                    //MessageBox.Show("a");
                    Canvas.SetLeft(img, 800);
                    Canvas.SetTop(img, rnd.Next(0, 200));
                }
                else
                {
                    //MessageBox.Show(objPos.ToString());
                    Canvas.SetLeft(img, objPos - rnd.Next(1, 5));
                }
            }
        }

        private void Init()
        {
            MainMenu.Visibility = Visibility.Hidden;
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(20);
            timer.Tick += timer_Tick;
            timer.Start();
            GenerateRainParticles();
            raintime = 2; //demo jelleggel ennyi, amugy rnd.Next(10, 20);
            fogTime = 4;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(this);
        }

        private void timer_Tick(object? sender, EventArgs e)
        {
            if (passedColumns >= raintime&&!rain)
            {
                rain = true;
                game.Background = new SolidColorBrush(Colors.DarkGray);
                ShowRain();
            }
            else if(passedColumns >= raintime + 10&&rain)
            {
                rain = false;
                raintime = passedColumns +rnd.Next(10, 20);
                removeRain();
            }
            MoveObstackles();
            MovePlayer();
            CheckCollisions();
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
            game.Background = new SolidColorBrush(Colors.Cyan);
        }

        private void GenerateRainParticles()
        {
            for (int i = 0; i < 100; i++)
            {
                Rectangle rainDrop = new Rectangle
                {
                    Width = 2,
                    Height = 10,
                    Opacity = 0.5,
                    Fill = new SolidColorBrush(Colors.Blue),
                    Tag = "raindrop",
                    Visibility = Visibility.Hidden

                };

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
            else if (currentPos >= 440 && speed != difficulty * 10)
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
                    Rect playerCollision = new Rect(Canvas.GetLeft(player), Canvas.GetTop(player), player.Width, player.Height);
                
                    if (pipeCollision.IntersectsWith(playerCollision))
                    {
                        timer.Stop();
                        MessageBox.Show("Game Over! Your score: " + passedColumns.ToString());
                    }
                }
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
                    Canvas.SetLeft(obj, objPos +difficulty*5 );
                    if ( objPos < -200)
                    {
                        Canvas.SetLeft(obj,800);
                        if (objCounter % 2 == 0)
                        {
                            lastPos= rnd.Next(-100, 100)-200;
                            Canvas.SetTop(obj,lastPos);
                        }
                        else
                        {
                            Canvas.SetTop(obj,lastPos+500);
                        }
                    }
                    if (objPos == 50&&objCounter%2==0)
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
                System.Environment.Exit(0);
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            Init();
        }
    }
}