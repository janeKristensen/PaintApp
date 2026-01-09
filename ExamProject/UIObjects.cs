using SFML.Graphics;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamProject
{
    internal interface IElement
    {
        public Shape GetShape();
    }


    internal class Button : IElement
    {
        public Button(Command command, Vector2f size, Vector2f position, SFML.Graphics.Color color) 
        { 
            command_ = command;
            shape_ = new RectangleShape(size);
            shape_.Position = position;
            shape_.FillColor = color;
        }

        public Vector2f Position 
        {
            get => shape_.Position;
            set {  shape_.Position = value; }
        }
        public Vector2f Size 
        { 
            get => shape_.Size;
            set { shape_.Size = value; } 
        }

        private Command command_;
        private RectangleShape shape_;

        public void OnClick() { command_.Execute(); }
        public Shape GetShape() { return shape_; }
    }
}
