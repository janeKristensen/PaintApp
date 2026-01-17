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
        public Shape Draw(RenderWindow window);

    }


    internal abstract class Tool : ITool
    {
        public Tool() { }

        public abstract void InitializeTool(float size, SFML.Graphics.Color color);
        public abstract void SetSize(float size);
        public abstract Shape Draw(RenderWindow window);
    }
}
