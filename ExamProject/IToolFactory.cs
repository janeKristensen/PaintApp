using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamProject
{
    // Factory pattern to create selected tool
    // All factories implement the IToolFactory interface

    internal interface IToolFactory
    {
        public Tool CreateTool();
    }

    internal class BrushFactory : IToolFactory
    {
        public Tool CreateTool() { return new Brush(); }
    }

    internal class PencilFactory : IToolFactory
    {
        public Tool CreateTool() { return new Pencil(); }
    }

    internal class EraserRectFactory : IToolFactory
    {
        public Tool CreateTool() { return new EraserRect(); }
    }

    internal class EraserCircleFactory : IToolFactory
    {
        public Tool CreateTool() { return new EraserCircle(); }
    }
}
