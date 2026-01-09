using SFML.Graphics;
using SFML.System;
using SFML.Window;


namespace ExamProject
{
    internal class Control
    {
        public Control(ITool tool) 
        {
            ToolSize = 10f;
            ToolColor = SFML.Graphics.Color.Black;
            tool_ = tool;
            tool_.InitializeTool(ToolSize, ToolColor);
        }

        private ITool tool_;
        private LinkedList<Shape> shapes = new LinkedList<Shape>();
        private LinkedList<Shape> undos = new LinkedList<Shape>();
        private float elapsedTime_ = 0;

        public float ToolSize{ get; private set; }
        public SFML.Graphics.Color ToolColor{ get; set; }

  
        public void SetTool(ITool tool) 
        {
            // Strategy pattern to change tools
            tool_ = tool;
            tool_.InitializeTool(ToolSize, ToolColor);
        }

        public ITool GetTool()
        {
            return tool_;
        }

        public void SetToolSize(float size)
        {
            ToolSize = size;
            tool_.SetSize(ToolSize);
        }

        public void Update(float dt, RenderWindow window)
        {
            elapsedTime_ += dt;
            if (elapsedTime_ > 0.001f)
            {
                elapsedTime_ = 0f;
                if (Mouse.IsButtonPressed(Mouse.Button.Left))
                {
                    DrawToBuffer(Mouse.GetPosition(window));
                }
            }
        }

        public void DrawToBuffer(Vector2i mousePosition) 
        { 
            shapes.AddLast(tool_.Draw((Vector2f)mousePosition));
        }

        public void DrawToCanvas(RenderTarget window)
        {
            if (shapes.Count > 0)
            {
                for (LinkedListNode<Shape> node = shapes.First; node != null; node = node.Next)
                {
                    window.Draw(node.Value);
                }
            }   
        }

        public void Undo()
        {
            if(shapes.Count > 0)
            {
                LinkedListNode<Shape> node = shapes.Last;
                shapes.RemoveLast();
                undos.AddLast(node);
            }
        }

        public void Redo() 
        {
            if (undos.Count > 0)
            {
                LinkedListNode<Shape> node = undos.Last;
                undos.RemoveLast();
                shapes.AddLast(node);
            }   
        }
    }
}
