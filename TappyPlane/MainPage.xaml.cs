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

        private int score = 0;
        private bool isGameRunning = false;
        private bool isGameOver = false;
        private DateTime gameOverTime;
        private int highScore = 0;

        private double groundOffset = 0;
        private IAudioPlayer? flapSound, hitSound, scoreSound;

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
            highScore = Preferences.Get("HighScore", 0);
            HighLabel.Text = $"High Score: {highScore}";
        }

        private void GameTimer_Tick(object sender, EventArgs e) {
            // Game logic will be added here.
            rocks.Update();
            UpdateRockVisuals();
            if (rocks.IsOffScreen())
            {
                rocks.Reset(BoardWidth); 
            }
            if(!rocks.Scored && plane.X > rocks.X + rocks.Width-4)
            {
                scoreSound?.Play();
                score++;
                ScoreLabel.Text = $"Score: {score}";
                rocks.Scored = true;
            }
            groundOffset -= rocks.Speed;
            if(groundOffset <= -BoardWidth)
            {
                groundOffset += BoardWidth;
            }
            GroundImage1.TranslationX = groundOffset;
            GroundImage2.TranslationX = groundOffset;
            plane.Update();
            UpdatePlaneVisual();
            if(plane.Y + plane.Height - 8 >= GroundTop)
            {
                GameOver();
            }
            else if(plane.HitBox.IntersectsWith(rocks.TopHitBox) || plane.HitBox.IntersectsWith(rocks.BottomHitBox))
            {
                GameOver();
            }
            

        }

        private void GameArea_Tapped(object sender, TappedEventArgs e) {
            // Start the game, flap, or restart after a game over.
            if (!isGameRunning) {
                StartGame();
            } 
            else if (!isGameOver) {
                plane.Flap();
                flapSound?.Play();
            }
        }

        private void StartGame() {
            // Start the timer so the game begins.
            RestartGame();
            gameTimer?.Start();
            MessageLabel.IsVisible = false;
            isGameRunning = true;
            isGameOver = false;
        }

        private async Task GameOver() {
            // Stop the game and show the game over message.
            hitSound?.Play();
            gameTimer?.Stop();
            isGameOver = true;
            MessageLabel.Text = $"Game Over! Score: {score}\nTap to restart";
            MessageLabel.IsVisible = true;
            if(score > highScore)
            {
                highScore = score;
                Preferences.Set("HighScore", highScore);
                HighLabel.Text = $"High Score: {highScore}";
            }
            await Task.Delay(1000); // Wait a second before allowing restart
            isGameRunning = false;
        }

        private void RestartGame() {
            // Reset everything ready for another game.
            score = 0;
            ScoreLabel.Text = $"Score: {score}";
            plane.Reset();
            rocks.Reset(BoardWidth);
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

        protected override void OnDisappearing() {
            base.OnDisappearing();
            gameTimer?.Stop();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (flapSound == null)
            {
                await Task.Delay(100);
                flapSound = AudioManager.Current.CreatePlayer(await FileSystem.OpenAppPackageFileAsync("flap.mp3"));
                hitSound = AudioManager.Current.CreatePlayer(await FileSystem.OpenAppPackageFileAsync("hit.mp3"));
                scoreSound = AudioManager.Current.CreatePlayer(await FileSystem.OpenAppPackageFileAsync("score.mp3"));
            }
        }
    }
}
