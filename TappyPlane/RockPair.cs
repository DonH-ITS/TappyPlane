namespace TappyPlane
{
    public class RockPair
    {
        public double X { get; private set; }
        public double GapTop { get; private set; } = 160;   // Y where the gap between the rocks starts
        public double GapSize { get; private set; } = 210;
        public double Width { get; private set; } = 90;
        public double RockHeight { get; private set; } = 280;
        public bool Scored { get; set; } = false;
        
        public Image TopVisual { get; private set; }
        public Image BottomVisual { get; private set; }
       /*public BoxView TopVisual { get; private set; }
        public BoxView BottomVisual { get; private set; }*/

        private double speed = 3;
        public double Speed
        {
            get { return speed; }
        }
        private Random random = new Random();

        public RockPair(double x) {
            X = x;
            
            TopVisual = new Image
            {
                Source = "rock_down.png",
                Aspect = Aspect.Fill,
                WidthRequest = Width,
                HeightRequest = RockHeight,
                InputTransparent = true
            };
            BottomVisual = new Image
            {
                Source = "rock.png",
                Aspect = Aspect.Fill,
                WidthRequest = Width,
                HeightRequest = RockHeight,
                InputTransparent = true
            };
            /*
            TopVisual = new BoxView
            {
                Color = Colors.Green,
                WidthRequest = Width,
                HeightRequest = RockHeight,
                InputTransparent = true
            };
            BottomVisual = new BoxView
            {
                Color = Colors.Red,
                WidthRequest = Width,
                HeightRequest = RockHeight,
                InputTransparent = true
            };*/
        }

        // The top rock hangs down from above the gap (it may start above the board).
        public Rect TopBounds
        {
            get { return new Rect(X, GapTop - RockHeight, Width, RockHeight); }
        }

        // The bottom rock starts where the gap ends.
        public Rect BottomBounds
        {
            get { return new Rect(X, GapTop + GapSize, Width, RockHeight); }
        }

        public Rect TopHitBox
        {
            get { return new Rect(X + 15, GapTop - RockHeight, Width - 30, RockHeight - 20); }
        }

        public Rect BottomHitBox
        {
            get { return new Rect(X + 15, GapTop + GapSize + 20, Width - 30, RockHeight - 20); }
        }


        // Moves the rocks to the left. Should be called every frame.
        public void Update() {
            X -= speed;
        }

        // Moves the rocks back to the right hand side at position x, picks a new
        // random height for the gap, and marks them as not yet scored.
        // (A GapTop between 90 and 280 keeps the rocks reaching the ceiling and the ground.)
        public void Reset(double x) {
            X = x;
            GapTop = random.Next(90, 280);
            Scored = false;
        }

        // Checks if the rocks have completely left the board on the left.
        public bool IsOffScreen() {
            return X + Width < 0;
        }
    }
}
