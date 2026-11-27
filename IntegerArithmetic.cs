using System;

namespace Lab34_Variant7
{
    public class ArithmeticOverflowEventArgs : EventArgs
    {
        public string Operation { get; }
        public int FirstOperand { get; }
        public int SecondOperand { get; }

        public ArithmeticOverflowEventArgs(string operation, int a, int b)
        {
            Operation = operation;
            FirstOperand = a;
            SecondOperand = b;
        }
    }

    public class IntegerArithmetic
    {
        public event EventHandler<ArithmeticOverflowEventArgs>? OverflowOccurred;

        protected virtual void OnOverflowOccurred(ArithmeticOverflowEventArgs e)
        {
            OverflowOccurred?.Invoke(this, e);
        }

        public int Add(int a, int b)
        {
            try
            {
                return checked(a + b);
            }
            catch (OverflowException)
            {
                OnOverflowOccurred(new ArithmeticOverflowEventArgs("Додавання", a, b));
                return 0;
            }
        }

        public int Subtract(int a, int b)
        {
            try
            {
                return checked(a - b);
            }
            catch (OverflowException)
            {
                OnOverflowOccurred(new ArithmeticOverflowEventArgs("Віднімання", a, b));
                return 0;
            }
        }

        public int Multiply(int a, int b)
        {
            try
            {
                return checked(a * b);
            }
            catch (OverflowException)
            {
                OnOverflowOccurred(new ArithmeticOverflowEventArgs("Множення", a, b));
                return 0;
            }
        }
    }
}