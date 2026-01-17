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
    // Create a regtangle by dragging
    internal class RectangleTool : Tool
    {
        public RectangleTool() { }

        private RectangleShape? rectangle_;
        private Vector2f size_ = new Vector2f(0, 0);
        private Vector2f origin_ = new Vector2f(0, 0);

       
        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            rectangle_ = new RectangleShape();
            rectangle_.FillColor = color;
        }

        public override void SetSize(float size){}

        public override Shape Draw(RenderWindow window)
        {
            Vector2f position = (Vector2f)Mouse.GetPosition(window);

            if (origin_ == (0,0))
            {
                origin_ = position;
            }

            Vector2f size = position - origin_;
            rectangle_.Size = size;
            rectangle_.Position = origin_;
            return rectangle_;   
        }
    }
}
