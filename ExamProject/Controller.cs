using ExamProject.Tools;
using SFML.Graphics;
using SFML.System;
using SFML.Window;


namespace ExamProject
{
    internal class Controller
    {
        public Controller(ITool tool) 
        {
            ToolSize = 10f;
            ToolColor = SFML.Graphics.Color.Black;
            tool_ = tool;
            tool_.InitializeTool(ToolSize, ToolColor);
        }

        private ITool tool_;
        private LinkedList<Shape> shapes_ = new LinkedList<Shape>();
        private LinkedList<Shape> undos_ = new LinkedList<Shape>();
        private float elapsedTime_ = 0f;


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

            if (Mouse.IsButtonPressed(Mouse.Button.Left))
            {
                if(elapsedTime_ > 0.05f)
                {
                    tool_.Draw(window);
                }      
            }
        }

        public void DrawToCanvas(RenderWindow window)
        {
            var newShapes = tool_.Render();
            if (newShapes != null && newShapes.Count() > 0)
            {
                for (LinkedListNode<Shape> node = newShapes.First; node != null; node = node.Next)
                {
                    newShapes.Remove(node);
                    shapes_.AddLast(node);
                }
            }
            if (shapes_.Count > 0)
            {
                for (LinkedListNode<Shape> node = shapes_.First; node != null; node = node.Next)
                {
                    window.Draw(node.Value);
                }
            }
        }


        public void Undo()
        {
            if(shapes_.Count > 0)
            {
                LinkedListNode<Shape> node = shapes_.Last;
                shapes_.RemoveLast();
                undos_.AddLast(node);
            }
        }

        public void Redo() 
        {
            if (undos_.Count > 0)
            {
                LinkedListNode<Shape> node = undos_.Last;
                undos_.RemoveLast();
                shapes_.AddLast(node);
            }   
        }
    }
}
