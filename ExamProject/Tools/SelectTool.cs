using Microsoft.VisualBasic;
using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System.Drawing;
using System.Drawing.Imaging;
using System.Numerics;
using System.Xml.Linq;


namespace ExamProject.Tools
{
    // State machine to handle different drawing states and outputs
    internal enum DrawState
    {
        MOVING,
        SELECTING,
        SELECTED,
        DROPPED
    }

    internal class SelectTool : Tool
    {
        private SelectTool() { }

        private Vector2f origin_;
        private RectangleShape rectangle_;

        Texture snap;
        DrawState state_ = DrawState.SELECTING;
        private LinkedList<Shape?> selectShapes_ = new LinkedList<Shape?>();
        private static SelectTool instance_;

        public static Tool GetInstance()
        {
            if (instance_ == null)
            {
                instance_ = new SelectTool();
            }
            return instance_;
        }


        public override void InitializeTool(float size, SFML.Graphics.Color color)
        {
            // Reset tool if new selection else do nothing
            if(state_ == DrawState.DROPPED)
            {
                state_ = DrawState.SELECTING;
            }

            if(state_ == DrawState.SELECTING)
            {
                drawings_.Clear();
                selectShapes_.Clear();
                origin_ = (0, 0);
                rectangle_ = new RectangleShape(new Vector2f(0, 0));
                rectangle_.OutlineColor = color;
                rectangle_.OutlineThickness = 5;
                rectangle_.FillColor = SFML.Graphics.Color.Transparent; 
            }
        }

        public override void LeftClickRelease()
        {
            if(state_ == DrawState.SELECTING)
            {
                // Add blank cutout of selection
                var selection = new RectangleShape(rectangle_);
                selection.FillColor = SFML.Graphics.Color.White;
                selection.OutlineThickness = 0;
                drawings_.AddLast(selection);

                // Create texture from selection
                rectangle_.Texture = snap;
                rectangle_.TextureRect = new IntRect((Vector2i)origin_, (Vector2i)rectangle_.Size);
                rectangle_.FillColor = SFML.Graphics.Color.White;
                drawings_.AddLast(rectangle_);

                // Stop drawing selection box
                foreach (var item in selectShapes_)
                {
                    item.Dispose();
                }

                state_ = DrawState.MOVING;
            }
            else 
            {   
                // Place a copy of the selection on the canvas
                var copy = new RectangleShape(rectangle_);
                copy.OutlineThickness = 0;
                drawings_.AddLast(copy);
                rectangle_.Size = (0, 0);
                state_ = DrawState.DROPPED;
            }
        }

        public override void Draw(RenderWindow window)
        {
            Vector2f position = (Vector2f)Mouse.GetPosition(window);

            // If a new selection has begun; set origin to mouse pointer and save a sceenshot
            if(origin_ == (0, 0))
            {
                origin_ = position;
                snap = new Texture(window.Size.X, window.Size.Y);
                snap.Update(window);
            }
            
            if (state_ == DrawState.SELECTING)
            {
                var size = position - origin_;
                rectangle_.Size = size;
                rectangle_.Position = origin_;
                foreach (var item in selectShapes_)
                {
                    item.Dispose();
                }
                selectShapes_.AddLast(new RectangleShape(rectangle_));
            }
           
            else if (state_ == DrawState.MOVING)
            {
                rectangle_.Position = position;
            }   
        }


        public override LinkedList<Shape> Render() 
        {
            if (state_ == DrawState.SELECTING)
            {
                return selectShapes_;
            }
            else
            {
                return base.Render();
            }  
        }
    }
}
