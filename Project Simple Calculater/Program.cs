using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Simple_Calculater
{
    class clsCalculator
    {
        private double _LastNumber;
        private double _Result;
        private double _PreviousResult;
        private string _LastOperation;

        private bool _IsZero(double number)
        {
            return number == 0;
        }
        
        public void Clear()
        {
            _LastNumber = 0;
            _LastOperation = "Clear";
            _PreviousResult = 0;
            _Result = 0;
        }

        public void Add(double number)
        {
            _LastNumber = number;
            _LastOperation = "Adding";
            _PreviousResult = _Result;
            _Result += number;
        }

        public void Subtract(double number)
        {
            _LastNumber = number;
            _LastOperation = "Subtracting";
            _PreviousResult = _Result;
            _Result -= number;
        }

        public void Divide(double number)
        {
            _LastNumber = number;

            if(_IsZero(number))
            {
                number = 1;
            }

            _LastOperation = "Dividing";
            _PreviousResult = _Result;
            _Result /= number;
        }

        public void Multiply(double number)
        {
            _LastNumber = number;
            _LastOperation = "Multiplying";
            _PreviousResult = _Result;
            _Result *= number;
        }

        public void CancelLastOperation()
        {
            _LastNumber = 0;
            _LastOperation = "Canceling last operation";
            _Result = _PreviousResult;
        }

        public void PrintResult()
        {
            Console.WriteLine($"Result after {_LastOperation} {_LastNumber} is : {_Result}");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            clsCalculator calculator1 = new clsCalculator();

            calculator1.Add(100);
            calculator1.PrintResult();

            calculator1.Add(2);
            calculator1.PrintResult();

            calculator1.Subtract(50);
            calculator1.PrintResult();

            calculator1.Divide(0);
            calculator1.PrintResult();

            calculator1.Divide(5);
            calculator1.PrintResult();
                
            calculator1.CancelLastOperation();
            calculator1.PrintResult();

            calculator1.Multiply(10);
            calculator1.PrintResult();

            calculator1.Clear();
            calculator1.PrintResult();

            Console.ReadKey();
        }
    }
}
