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
        private Shape? selection_ = null; 
        private float elapsedTime_ = 0f;
        private bool isDrawing_ = false;
        private bool selectionActive_ = false;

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
            if (Mouse.IsButtonPressed(Mouse.Button.Left))
            {
                // Cap the number of objects drawn
                elapsedTime_ += dt;
                if (elapsedTime_ > 0.005f)
                {
                    elapsedTime_ = 0f;

                    if (!isDrawing_)
                    {
                        if (selection_ != null)
                        {
                            selection_.Position = (Vector2f)Mouse.GetPosition(window);
                            selectionActive_ = true;
                        }
                        else
                        {
                            isDrawing_ = true;
                            DrawToBuffer(window);
                        }
                    }
                    else
                    {
                        DrawToBuffer(window);
                    }
                }
            }
            else
            {
                if (isDrawing_)
                {
                    isDrawing_ = false;
                }
                else if (selectionActive_)
                {
                    if (selection_ != null)
                    {
                        shapes_.AddLast(selection_);
                        selection_ = null; 
                    }
                    selectionActive_ = false;
                }
            }
        }

        public void DrawToBuffer(RenderWindow window) 
        { 
            if(tool_ is SelectTool)
            {
                selection_ = tool_.Draw(window);
            }
            else
            {
                shapes_.AddLast(tool_.Draw(window));
            } 
        }

        public void DrawToCanvas(RenderWindow window)
        {
            if (shapes_.Count > 0)
            {
                for (LinkedListNode<Shape> node = shapes_.First; node != null; node = node.Next)
                {
                    window.Draw(node.Value);
                }
            }
            if (selection_ != null)
            {
                window.Draw(selection_);
            }
        }

        public Shape GetSelection()
        {
            return selection_;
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
