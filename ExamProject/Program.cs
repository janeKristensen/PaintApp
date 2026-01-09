using SFML.Window;
using SFML.Graphics;
using System.Net.Http.Headers;
using SFML.System;
using static SFML.Window.Mouse;


namespace ExamProject
{
    internal static class GlobalConstants
    {
        public static SFML.Graphics.Color CANVAS_COLOR = SFML.Graphics.Color.White;
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            # region System setup
       
            var window = new RenderWindow(VideoMode.DesktopMode, "PaintGame");
            Vector2i screenSize = new((int)VideoMode.DesktopMode.Width, (int)VideoMode.DesktopMode.Height);
            Clock clock = new Clock();
            float dt = 0f;

            RectangleShape menu = new ((Vector2f)(500, screenSize.Y));
            RectangleShape canvas = new((Vector2f)(screenSize.X - menu.Size.X, screenSize.Y));
            IScene scene = new CanvasScene(canvas);
            scene.Initialize();

            #endregion System setup


            #region Input handling

            window.Closed += (_, __) => window.Close();

            window.KeyPressed += (sender, e) =>
            {
                if (e.Code == Keyboard.Key.Escape)
                {
                    window.Close();
                }
                else 
                {
                    scene.HandleKeyPressed(e.Code);
                } 
            };

            window.MouseMoved += (sender, e) =>
            {
                scene.HandleMouseMove(Mouse.GetPosition(window));
            };

            window.MouseButtonPressed += (sender, e) =>
            {
                scene.HandleClick(e.Button);
            };

            window.MouseButtonReleased += (sender, e) =>
            {
                scene.HandleClickRelease(e.Button, window);
            };

            window.MouseWheelScrolled += (sender, e) =>
            {
                scene.HandleScroll(e.Delta);
            };

            #endregion Input handling


            #region Application loop

            while (window.IsOpen)
            {
                // Update
                dt = clock.Restart().AsSeconds(); 
                window.DispatchEvents();
                scene.Update(dt, window);

                // Draw
                window.Clear(GlobalConstants.CANVAS_COLOR);
                scene.Draw(window);
                window.Display();
            }

            #endregion Application loop
        }
    }
}
