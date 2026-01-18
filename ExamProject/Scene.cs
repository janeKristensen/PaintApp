using ExamProject.Tools;
using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SFML.Graphics.BlendMode;

namespace ExamProject
{
    internal interface IScene
    {
        public void Initialize();
        public void Update(float dt, RenderWindow window);
        public void Draw(RenderWindow window);
        public void HandleClick(Mouse.Button button);
        public void HandleClickRelease(Mouse.Button button, RenderWindow window);
        public void HandleScroll(float delta);
        public void HandleKeyPressed(Keyboard.Key key);
        public void HandleMouseMove(Vector2i mousePosition);
    }


    internal class Scene : IScene
    {
        public Scene() { }

        protected List<IElement> uiElements_ = new();

        public virtual void Initialize() { }
        public virtual void Update(float dt, RenderWindow window) { }

        public virtual void Draw(RenderWindow window) 
        {
            foreach (IElement element in uiElements_)
            {
                window.Draw(element.GetShape());
            }
        }

        public virtual void HandleMouseMove(Vector2i mousePosition) { }
        public virtual void HandleClick(Mouse.Button button) { }
        public virtual void HandleClickRelease(Mouse.Button button, RenderWindow window) { }
        public virtual void HandleScroll(float delta) { }
        public virtual void HandleKeyPressed(Keyboard.Key key) { }
        
    }

    internal class CanvasScene : Scene
    {
        public CanvasScene(RectangleShape canvas) 
        { 
            control_ = new Controller(factory_.CreateTool());
            canvasShape_ = canvas;
        }

        protected IToolFactory factory_ = new BrushFactory();
        protected Controller control_;
        private RectangleShape canvasShape_;
        private bool drawActive_ = false;

        public override void Initialize()
        {
            uiElements_.Add(new Button(new SelectPencil(this), (50,50), (1775,200), SFML.Graphics.Color.Cyan));
            uiElements_.Add(new Button(new SelectBrush(this), (50, 50), (1775, 300), SFML.Graphics.Color.Cyan));
            uiElements_.Add(new Button(new SelectRectTool(this), (50, 50), (1775, 400), SFML.Graphics.Color.Cyan));
            uiElements_.Add(new Button(new SelectCircleTool(this), (50, 50), (1850, 400), SFML.Graphics.Color.Cyan));
            uiElements_.Add(new Button(new SelectEraserCircle(this), (50, 50), (1775, 500), SFML.Graphics.Color.Cyan));
            uiElements_.Add(new Button(new SelectEraserRect(this), (50, 50), (1850, 500), SFML.Graphics.Color.Cyan));
            uiElements_.Add(new Button(new SelectSelectTool(this), (50, 50), (1775, 600), SFML.Graphics.Color.Cyan));
        }

        public override void Update(float dt, RenderWindow window) 
        {
           if(drawActive_)
           {
                control_.Update(dt, window);
           }  
        }

        public override void Draw(RenderWindow window) 
        { 
            base.Draw(window);
            control_.DrawToCanvas(window);    
        }

        public override void HandleMouseMove(Vector2i mousePosition)
        {
            drawActive_ = canvasShape_.GetGlobalBounds().Contains(mousePosition) ? true : false;
        }

        public override void HandleClick(Mouse.Button button)
        {
            if(button == Mouse.Button.Left)
            {
                // Factory pattern to create tools
                control_.SetTool(factory_.CreateTool());
            } 
        }

        public override void HandleClickRelease(Mouse.Button button, RenderWindow window) 
        {
            if (button == Mouse.Button.Left)
            {
                var mousePos = Mouse.GetPosition(window);
 
                foreach (IElement element in uiElements_)
                {
                    if(element is Button btn)
                    {
                        if (btn.GetShape().GetGlobalBounds().Contains(mousePos))
                        {
                            // Command pattern to handle clicks
                            btn.OnClick();
                            return;
                        }
                    }
                }

                control_.GetTool().LeftClickRelease();
            }
        }

        public override void HandleScroll(float delta)
        {
            control_.SetToolSize(control_.ToolSize + delta);
        }

        public override void HandleKeyPressed(Keyboard.Key key) 
        {
            switch(key){
                case Keyboard.Key.A:
                    new SelectEraserCircle(this).Execute();
                    break;

                case Keyboard.Key.B:
                    new SelectBrush(this).Execute();
                    break;

                case Keyboard.Key.E:
                    new SelectEraserRect(this).Execute();
                    break;

                case Keyboard.Key.P:
                    new SelectPencil(this).Execute();
                    break;

                case Keyboard.Key.Q:
                    new SelectRectTool(this).Execute();
                    break;

                case Keyboard.Key.S:
                    new SelectSelectTool(this).Execute();
                    break;

                case Keyboard.Key.W:
                    new SelectCircleTool(this).Execute();
                    break;

                case Keyboard.Key.Z:
                    control_.Undo();
                    break;

                case Keyboard.Key.Y:
                    control_.Redo();
                    break;
            }
        }

        public void SetFactory(IToolFactory factory)
        {
            factory_ = factory;
        }
    }
}
