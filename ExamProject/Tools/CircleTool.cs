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
        DrawState state_ = DrawState.SELECTING;
        private LinkedList<Shape?> selectShapes_ = new LinkedList<Shape?>();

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
            state_ = DrawState.SELECTING;
            drawings_.Clear();
            selectShapes_.Clear();
            origin_ = (0, 0);
            circle_ = new CircleShape();
            circle_.FillColor = color;
        }

        public override void LeftClickRelease()
        {
            state_ = DrawState.SELECTED;
            drawings_.AddLast(circle_);

            // Stop drawing selection box
            foreach (var item in selectShapes_)
            {
                item.Dispose();
            }
        }

        public override void Draw(RenderWindow window)
        {
            Vector2f position = (Vector2f)Mouse.GetPosition(window);
            if (origin_ == (0, 0))
            {
                origin_ = position;
            }

            foreach (var item in selectShapes_)
            {
                item.Dispose();
            }
            circle_.Radius = position.X - origin_.X;
            circle_.Position = origin_;
            selectShapes_.AddLast(new CircleShape(circle_));
        }

        public override LinkedList<Shape> Render()
        {
            if (state_ == DrawState.SELECTED)
            {
                return base.Render();
            }
            else
            {
                return selectShapes_;
            }
        }
    }
}
