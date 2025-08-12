using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6._2._1
{
    internal class StackArray<T>
    {
        private T[] data;
        private int top;

        public StackArray(int size)
        {
            data = new T[size];
            top = -1;
        }

        public bool IsEmpty()
        {
            return top == -1;
        }
        public bool IsFull()
        {
            return top == data.Length - 1;
        }
        public void Push(T value)
        {
            if (IsFull())
            {
                throw new InvalidOperationException("Stack is full");
            }
            data[++top] = value;
        }
        public T Pop()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Stack is empty");
            }
            return data[top--];
        }

        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Stack is empty");
            }
            return data[top];
        }
        public void Display()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Stack is empty");
            }
            for (int i = top; i >= 0; i--)
            {
                Console.WriteLine(data[i]);
            }
        }
    }
}
