using SFML.Graphics;
using SFML.System;
using SFML.Window;


namespace ExamProject.Tools
{
    // Rectangular eraser tool draws rectangular shape always in canvas color
    internal class EraserRect : Tool
    {
        private EraserRect() { }

        private Vector2f size_ = new Vector2f(10, 10);
        private SFML.Graphics.Color color_ = GlobalConstants.CANVAS_COLOR;
        private static EraserRect instance_;

        public static Tool GetInstance()
        {
            if (instance_ == null)
            {
                instance_ = new EraserRect();
            }
            return instance_;
        }

        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            SetSize(size);
            drawings_.Clear();
        }

        public override void SetSize(float size)
        {
            if (size > 100) size = 100;
            else if (size <= 0) size = 1;

            size_.X = size;
            size_.Y = size;
        }

        public override void Draw(RenderWindow window)
        {
            Vector2f position = (Vector2f)Mouse.GetPosition(window);
            RectangleShape rectangle = new RectangleShape(size_);
            rectangle.FillColor = color_;
            rectangle.Position = position;
            drawings_.AddLast(rectangle);
        }
    }


    // Circular eraser tool draws circular shape always in canvas color
    internal class EraserCircle : Tool
    {
        private EraserCircle() { }

        private float radius_ = 10f;
        private SFML.Graphics.Color color_ = GlobalConstants.CANVAS_COLOR;
        private static EraserCircle instance_;

        public static Tool GetInstance()
        {
            if (instance_ == null)
            {
                instance_ = new EraserCircle();
            }
            return instance_;
        }

        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            SetSize(size);
            drawings_.Clear();
        }

        public override void SetSize(float size)
        {
            if (size > 100) size = 100;
            else if (size <= 0) size = 1;
            radius_ = size;
        }

        public override void Draw(RenderWindow window)
        {
            Vector2f position = (Vector2f)Mouse.GetPosition(window);
            CircleShape circle = new CircleShape(radius_);
            circle.FillColor = color_;
            circle.Position = position;
            drawings_.AddLast(circle);  
        }
    }
}
