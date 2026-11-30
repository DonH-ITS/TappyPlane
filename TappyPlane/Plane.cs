namespace TappyPlane
{
    public class Plane
    {
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Width { get; private set; } = 60;
        public double Height { get; private set; } = 50;
        public double Velocity { get; private set; } = 0;
        public Image Visual { get; private set; }

        private double startY;
        private double gravity = 0.6;
        private double flapStrength = -9;
        private double maxFallSpeed = 10;
        private double maxHeight; // The plane can't go below the ground.

        public Plane(double x, double y) {
            X = x;
            Y = y;
            startY = y;

            Visual = new Image
            {
                Source = "plane.png",
                WidthRequest = Width,
                HeightRequest = Height,
                ZIndex = 3,
                InputTransparent = true
            };
            maxHeight = 529 - Height;
        }

        // The area the plane covers on the board.
        public Rect Bounds
        {
            get { return new Rect(X, Y, Width, Height); }
        }

        // Makes the plane jump upwards.
        public void Flap() {
            Velocity = flapStrength;
        }

        // Applies gravity and moves the plane. Should be called every frame.
        public void Update() {
            Velocity += gravity;
            if(Velocity > maxFallSpeed)
            {
                Velocity = maxFallSpeed;
            }
            Y += Velocity;
            if(Y < 0)
            {
                Y = 0;
                Velocity = 0;
            }
            else if(Y > maxHeight)
            {
                Y = maxHeight;
                Velocity = 0;
            };
        }

        // Puts the plane back at its starting position.
        public void Reset() {
            Y = startY;
            Velocity = 0;
            Visual.Rotation = 0;
        }
    }
}
