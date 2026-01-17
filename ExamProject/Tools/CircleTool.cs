using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamProject.Tools
{
    // Create a circle by dragging
    internal class CircleTool : Tool
    {
        private CircleTool() { }

        private CircleShape? circle_;
        private Vector2f origin_ = new Vector2f(0, 0);
        private static CircleTool instance_;

        public static Tool GetInstance()
        {
            if (instance_ == null)
            {
                instance_ = new CircleTool();
            }
            return instance_;
        }

        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            circle_ = new CircleShape();
            circle_.FillColor = color;

        }

        public override void SetSize(float size){}

        public override void Draw(RenderWindow window)
        {
            Vector2f position = (Vector2f)Mouse.GetPosition(window);
            if (origin_ == (0, 0))
            {
                origin_ = position;
            }

            circle_.Radius = position.X - origin_.X;
            circle_.Position = origin_;
            drawings_.AddLast(circle_);
        }
    }
}
