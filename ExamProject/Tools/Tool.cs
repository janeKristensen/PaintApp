using SFML.Graphics;
using SFML.System;
using System.Drawing;
using System.Net.Http.Headers;

namespace ExamProject.Tools
{
    // Strategy pattern to change between tools
    // Every tool implements the same interface ITool
    internal interface ITool
    {
        public void InitializeTool(float size, SFML.Graphics.Color color);
        public void SetSize(float size);
        public void LeftClickRelease();
        public void Draw(RenderWindow window);
        public LinkedList<Shape> Render();
    }


    // Polymorphism
    // All tools inherit from Tool 
    internal abstract class Tool : ITool
    {
        public Tool() { }

        protected LinkedList<Shape> drawings_ = new LinkedList<Shape>();
        protected LinkedList<Shape> drawBuffer_ = new LinkedList<Shape>();
     
        public abstract void InitializeTool(float size, SFML.Graphics.Color color);
        public virtual void SetSize(float size) { }
        public virtual void LeftClickRelease() { }
        public virtual void Draw(RenderWindow window) { }
        public virtual LinkedList<Shape> Render()
        {
            drawBuffer_.Clear();
            foreach (var item in drawings_)
            {
                drawBuffer_.AddLast(item);
            }
            drawings_.Clear();
            return drawBuffer_;
        }
    }
}
