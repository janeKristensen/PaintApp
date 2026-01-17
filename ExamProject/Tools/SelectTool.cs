using SFML.Graphics;
using SFML.System;
using SFML.Window;


namespace ExamProject.Tools
{
    internal class SelectTool : Tool
    {
        static SelectTool() { }

        private static Vector2f size_ = new Vector2f(0, 0);
        private static Vector2f origin_;
        private static RectangleShape rectangle_ = new RectangleShape(size_);


        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            origin_ = (0, 0);
            rectangle_.OutlineColor = color;
            rectangle_.OutlineThickness = 5;
            rectangle_.FillColor = Color.White;
        }

        public override void SetSize(float size){}

        public override Shape Draw(RenderWindow window)
        {
            Vector2i position = Mouse.GetPosition(window);

            Texture snap = new Texture(window.Size.X, window.Size.Y);
            snap.Update(window);

            if (origin_ == (0, 0))
            {
                origin_ = (Vector2f)position;
            }

            Vector2f size = (Vector2f)position - origin_;
            rectangle_.Size = size;
            rectangle_.Position = origin_;
            rectangle_.Texture = snap;
            rectangle_.TextureRect = new IntRect((Vector2i)origin_, (Vector2i)size);
            return rectangle_;
        }
    }
}
