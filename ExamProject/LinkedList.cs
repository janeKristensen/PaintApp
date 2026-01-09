using SFML.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamProject
{
    // implementer egen linked list, hvis der er tid
    internal class Node
    {
        public Node(Node previous, Shape shape) { shape_ = shape; }
        Shape shape_;
    }

    internal class LinkedList
    {
        public LinkedList() { }
    }
}
