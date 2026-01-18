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
        private RectangleTool() { }

        private RectangleShape? rectangle_;
        private Vector2f origin_ = new Vector2f(0, 0);
        private static RectangleTool instance_;
        DrawState state_ = DrawState.SELECTING;
        private LinkedList<Shape?> selectShapes_ = new LinkedList<Shape?>();

        public static Tool GetInstance()
        {
            if (instance_ == null)
            {
                instance_ = new RectangleTool();
            }
            return instance_;
        }


        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            state_ = DrawState.SELECTING;
            drawings_.Clear();
            selectShapes_.Clear();
            origin_ = (0, 0);
            rectangle_ = new RectangleShape();
            rectangle_.FillColor = color;      
            
        }

        public override void LeftClickRelease()
        {
            state_ = DrawState.SELECTED;
            drawings_.AddLast(rectangle_);

            // Stop drawing selection box
            foreach (var item in selectShapes_)
            {
                item.Dispose();
            }
        }

        public override void Draw(RenderWindow window)
        {
            Vector2f position = (Vector2f)Mouse.GetPosition(window);

            if (origin_ == (0,0))
            {
                origin_ = position;
            }

            var size = position - origin_;
            rectangle_.Size = size;
            rectangle_.Position = origin_;
            foreach (var item in selectShapes_)
            {
                item.Dispose();
            }
            selectShapes_.AddLast(new RectangleShape(rectangle_));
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
