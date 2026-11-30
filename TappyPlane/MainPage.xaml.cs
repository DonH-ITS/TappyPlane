using Plugin.Maui.Audio;

namespace TappyPlane
{
    public partial class MainPage : ContentPage
    {
        private const double BoardWidth = 350;
        private const double GroundTop = 529;

        private Plane plane;
        private RockPair rocks;
        private IDispatcherTimer gameTimer;
        private IAudioPlayer? flap, scored, hit;

        private int score = 0;
        private bool isGameRunning = false;
        private bool isGameOver = false;
        private DateTime gameOverTime;
        private double groundOffset = 0;
        private double backOffset = 0;

        public MainPage() {
            InitializeComponent();

            // Create the plane and rocks and put them on the board
            plane = new Plane(65, 250);
            rocks = new RockPair(BoardWidth - 110);
            GameArea.Children.Add(rocks.TopVisual);
            GameArea.Children.Add(rocks.BottomVisual);
            GameArea.Children.Add(plane.Visual);
            UpdatePlaneVisual();
            UpdateRockVisuals();
            

            // Game loop timer (50 frames per second)
            gameTimer = Dispatcher.CreateTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(20);
            gameTimer.Tick += GameTimer_Tick;
        }

        private void GameTimer_Tick(object sender, EventArgs e) {
            // Game logic will be added here.
            plane.Update();
            UpdatePlaneVisual();
            rocks.Update();
            if (rocks.IsOffScreen())
            {
                rocks.Reset(BoardWidth);
            }
            UpdateRockVisuals();
            UpdateGroundVisuals();
            UpdateBackGroundVisuals();
            if (plane.Y + plane.Height >= GroundTop)
            {
                GameOver();
            }
            else if(plane.HitBox.IntersectsWith(rocks.TopHitBox)
                   || plane.HitBox.IntersectsWith(rocks.BottomHitBox))
            {
                GameOver();
            }
            else if (!rocks.Scored && plane.X > rocks.X + rocks.Width)
            {
                scored?.Play();
                rocks.Scored = true;
                ++score;
                ScoreLabel.Text = $"Score: {score}";
            }

        }

        private void GameArea_Tapped(object sender, TappedEventArgs e)
        {
            // Start the game, flap, or restart after a game over.
            if (!isGameRunning)
            {
                StartGame();
            }
            else if (!isGameOver)
            {
                flap?.Play();
                plane.Flap();
            }
        }
           

        private void StartGame() {
            // Start the timer so the game begins.
            RestartGame();
            gameTimer?.Start();
            isGameRunning = true;
            MessageLabel.IsVisible = false;
        }

        private async void GameOver() {
            // Stop the game and show the game over message.
            hit?.Play();
            gameTimer?.Stop();
            isGameOver = true;
            MessageLabel.Text = "Game Over! Tap to restart.";
            MessageLabel.IsVisible = true;
            await Task.Delay(1000);
            isGameRunning = false;
        }

        private void RestartGame() {
            // Reset everything ready for another game.
            plane.Reset();
            rocks.Reset(BoardWidth);
            score = 0;
            ScoreLabel.Text = $"Score: {score}";
            backOffset = 0;
            groundOffset = 0;
            UpdateRockVisuals();
            UpdateBackGroundVisuals();
            UpdatePlaneVisual();
            UpdateRockVisuals();
            isGameOver = false;
        }

        // Moves the plane's image to where the plane is.
        private void UpdatePlaneVisual() {
            AbsoluteLayout.SetLayoutBounds(plane.Visual, plane.Bounds);
        }

        // Moves the rock images to where the rocks are.
        private void UpdateRockVisuals() {
            AbsoluteLayout.SetLayoutBounds(rocks.TopVisual, rocks.TopBounds);
            AbsoluteLayout.SetLayoutBounds(rocks.BottomVisual, rocks.BottomBounds);
        }

        private void UpdateGroundVisuals()
        {
            groundOffset -= rocks.Speed;
            if (groundOffset <= -BoardWidth)
            {
                groundOffset += BoardWidth;
            }
            Ground1.TranslationX = groundOffset;
            Ground2.TranslationX = groundOffset;


        }

        private void UpdateBackGroundVisuals()
        {
            backOffset -= rocks.Speed/2;
            if (backOffset <= -BoardWidth)
            {
                backOffset += BoardWidth;
            }
            BackG1.TranslationX = backOffset;
            BackG2.TranslationX = backOffset+BoardWidth;


        }


        protected override void OnDisappearing() {
            base.OnDisappearing();
            gameTimer?.Stop();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await Task.Delay(50);
            flap = AudioManager.Current.CreatePlayer(await FileSystem.OpenAppPackageFileAsync("flap.mp3"));
            scored = AudioManager.Current.CreatePlayer(await FileSystem.OpenAppPackageFileAsync("score.mp3"));
            hit = AudioManager.Current.CreatePlayer(await FileSystem.OpenAppPackageFileAsync("hit.mp3"));
        }
    }
}
