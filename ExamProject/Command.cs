using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamProject
{
    internal abstract class Command
    {
        public Command(IScene scene) { scene_ = scene; }
        protected IScene scene_;
        public abstract void Execute();
    }

    internal class SelectBrush : Command
    {
        public SelectBrush(CanvasScene scene) : base(scene) { }
        public override void Execute()
        {
            var scene = (CanvasScene)scene_;
            scene.SetFactory(new Tools.BrushFactory());
        }
    }

    internal class SelectPencil : Command
    {
        public SelectPencil(CanvasScene scene) : base(scene) { }
        public override void Execute()
        {
            var scene = (CanvasScene)scene_;
            scene.SetFactory(new Tools.PencilFactory());
        }
    }

    internal class SelectEraserRect : Command
    {
        public SelectEraserRect(CanvasScene scene) : base(scene) { }
        public override void Execute()
        {
            var scene = (CanvasScene)scene_;
            scene.SetFactory(new Tools.EraserRectFactory());
        }
    }

    internal class SelectEraserCircle : Command
    {
        public SelectEraserCircle(CanvasScene scene) : base(scene) { }
        public override void Execute()
        {
            var scene = (CanvasScene)scene_;
            scene.SetFactory(new Tools. EraserCircleFactory());
        }
    }

    internal class SelectRectTool : Command
    {
        public SelectRectTool(CanvasScene scene) : base(scene) { }
        public override void Execute()
        {
            var scene = (CanvasScene)scene_;
            scene.SetFactory(new Tools.RectangleToolFactory());
        }
    }

    internal class SelectCircleTool : Command
    {
        public SelectCircleTool(CanvasScene scene) : base(scene) { }
        public override void Execute()
        {
            var scene = (CanvasScene)scene_;
            scene.SetFactory(new Tools.CircleToolFactory());
        }
    }

    internal class SelectSelectTool : Command
    {
        public SelectSelectTool(CanvasScene scene) : base(scene) { }
        public override void Execute()
        {
            var scene = (CanvasScene)scene_;
            scene.SetFactory(new Tools.SelectToolFactory());
        }
    }
}
