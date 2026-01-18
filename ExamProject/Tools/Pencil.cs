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
    // Pencil tool draws in a square shape
    internal class Pencil : Tool
    {
        private Pencil() { }

        private Vector2f size_ = new Vector2f(10, 10);
        private SFML.Graphics.Color color_ = SFML.Graphics.Color.Black;
        private static Pencil instance_;

        public static Tool GetInstance()
        {
            if (instance_ == null)
            {
                instance_ = new Pencil();
            }
            return instance_;
        }

        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            SetSize(size);
            color_ = color;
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
}
