using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System.Drawing;
using System.Drawing.Imaging;


namespace ExamProject.Tools
{
    internal enum DrawState
    {
        DRAWING,
        SELECTING,
        SELECTED
    }

    internal class SelectTool : Tool
    {
        private SelectTool() { }

        private Vector2f origin_;
        private RectangleShape rectangle_ = new RectangleShape(new Vector2f(0, 0));
        Texture snap;
        private bool isActive_ = false;
        private bool isSelected_ = false;
        private static SelectTool instance_;

        public static Tool GetInstance()
        {
            if (instance_ == null)
            {
                instance_ = new SelectTool();
            }
            return instance_;
        }


        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            if(!isActive_)
            {
                origin_ = (0, 0);
                rectangle_.OutlineColor = color;
                rectangle_.OutlineThickness = 5;
            }
        }

        public override void LeftClickRelease()
        {
            if(!isActive_)
            { 
                isActive_ = true;
                isSelected_ = true;
                var blank = new RectangleShape(rectangle_);
                blank.OutlineThickness = 0;
                drawings_.AddFirst(blank);
            }
            else
            {
                var copy = new RectangleShape(rectangle_);
                copy.OutlineThickness = 0;
                drawings_.AddLast(copy);
                rectangle_.Texture = null;
                rectangle_.Size = (0,0);
            }
        }

        public override void Draw(RenderWindow window)
        {
            Vector2f position = (Vector2f)Mouse.GetPosition(window);
            if(origin_ == (0, 0))
            {
                origin_ = position;
                snap = new Texture(window.Size.X, window.Size.Y);
                snap.Update(window);
            }
            var size = position - origin_;


            if (!isActive_)
            {
                rectangle_.Size = size;
                rectangle_.Position = origin_;
                if (drawings_.Count() > 0)
                {
                    drawings_.RemoveLast();
                }
                drawings_.AddLast(rectangle_);
            }
            else
            {
                if(isSelected_)
                {
                    rectangle_.Texture = snap;
                    rectangle_.TextureRect = new IntRect((Vector2i)origin_, (Vector2i)rectangle_.Size);
                    //drawings_.AddLast(rectangle_);
                    isSelected_ = false;
                }
               
                rectangle_.Position = position;   
            }
        }

        public override LinkedList<Shape> Render() 
        { 
            if(isActive_)
            {
                return drawings_; 
            }
            return null;
        }
    }
}
