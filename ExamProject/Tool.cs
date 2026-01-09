using SFML.Graphics;
using SFML.System;
using System.Drawing;
using System.Net.Http.Headers;

namespace ExamProject
{
    // Strategy pattern to change between tools
    // Every tool implements the same interface ITool
    internal interface ITool
    {
        public void InitializeTool(float size, SFML.Graphics.Color color);
        public void SetSize(float size);
        public Shape Draw(Vector2f position);

    }


    internal abstract class Tool : ITool
    {
        public Tool() { }

        public abstract void InitializeTool(float size, SFML.Graphics.Color color);
        public abstract void SetSize(float size);
        public abstract Shape Draw(Vector2f position);
    }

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

        public override Shape Draw(Vector2f position) 
        {
            CircleShape circle = new CircleShape(radius_);
            circle.FillColor = color_;
            circle.Position = position;
            return circle;
        }
    }


    // Pencil tool draws in a square shape
    internal class Pencil : Tool
    {
        public Pencil() { }

        private Vector2f size_ = new Vector2f(10, 10);
        private SFML.Graphics.Color color_ = SFML.Graphics.Color.Black;

        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            SetSize(size);
            color_ = color;
        }

        public override void SetSize(float size)
        {
            if (size > 100) size = 100;
            else if (size <= 0) size = 1;
            size_.X = size;
            size_.Y = size;
        }

        public override Shape Draw(Vector2f position) 
        {
            RectangleShape rectangle = new RectangleShape(size_);
            rectangle.FillColor = color_;
            rectangle.Position = position;
            return rectangle; 
        }
    }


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

        public override Shape Draw(Vector2f position) 
        {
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

        public override Shape Draw(Vector2f position) 
        {
            CircleShape circle = new CircleShape(radius_);
            circle.FillColor = color_;
            circle.Position = position;
            return circle; 
        }
    }
}
