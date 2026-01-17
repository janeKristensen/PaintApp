using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamProject.Tools
{
    // Paint brush tool draws in a circular shape
    internal class Brush : Tool
    {
        public Brush() { }

        private float radius_ = 10f;
        private SFML.Graphics.Color color_ = SFML.Graphics.Color.Black;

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
