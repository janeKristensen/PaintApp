using SFML.Graphics;
using SFML.System;
using SFML.Window;


namespace ExamProject.Tools
{
    // Rectangular eraser tool draws rectangular shape always in canvas color
    internal class EraserRect : Tool
    {
        public EraserRect() { }


        private Vector2f size_ = new Vector2f(10, 10);
        private SFML.Graphics.Color color_ = GlobalConstants.CANVAS_COLOR;


        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            SetSize(size);
        }


        public override void SetSize(float size)
        {
            if (size > 100) size = 100;
            else if (size <= 0) size = 1;

            size_.X = size;
            size_.Y = size;
        }


        public override Shape Draw(RenderWindow window)
        {
            Vector2f position = (Vector2f)Mouse.GetPosition(window);
            RectangleShape rectangle = new RectangleShape(size_);
            rectangle.FillColor = color_;
            rectangle.Position = position;
            return rectangle;
        }
    }


    // Circular eraser tool draws circular shape always in canvas color
    internal class EraserCircle : Tool
    {
        public EraserCircle() { }

        private float radius_ = 10f;
        private SFML.Graphics.Color color_ = GlobalConstants.CANVAS_COLOR;

        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            SetSize(size);
        }

        public override void SetSize(float size)
        {
            if (size > 100) size = 100;
            else if (size <= 0) size = 1;
            radius_ = size;
        }

        public override Shape Draw(RenderWindow window)
        {
            Vector2f position = (Vector2f)Mouse.GetPosition(window);
            CircleShape circle = new CircleShape(radius_);
            circle.FillColor = color_;
            circle.Position = position;
            return circle;
        }
    }
}
