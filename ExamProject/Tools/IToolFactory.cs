using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamProject.Tools
{
    // Factory pattern to create selected tool
    // All factories implement the IToolFactory interface

    internal interface IToolFactory
    {
        public Tool CreateTool();
    }

    internal class BrushFactory : IToolFactory
    {
        public Tool CreateTool() { return Brush.GetInstance(); }
    }

    internal class PencilFactory : IToolFactory
    {
        public Tool CreateTool() { return Pencil.GetInstance(); }
    }

    internal class EraserRectFactory : IToolFactory
    {
        public Tool CreateTool() { return EraserRect.GetInstance(); }
    }

    internal class EraserCircleFactory : IToolFactory
    {
        public Tool CreateTool() { return EraserCircle.GetInstance(); }
    }

    internal class RectangleToolFactory : IToolFactory
    {
        public Tool CreateTool() { return RectangleTool.GetInstance(); }
    }

    internal class CircleToolFactory : IToolFactory
    {
        public Tool CreateTool() { return CircleTool.GetInstance(); }
    }

    internal class SelectToolFactory : IToolFactory
    {
        public Tool CreateTool() { return SelectTool.GetInstance(); }
    }
}
