

using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Text;
using System.Windows.Markup;

namespace MauiCalc
{

    public class Calculatrice
    {
        OpCode op;
        double[] register;
        int _ptr;

        public Calculatrice()
        {
            op = OpCode.Empty;
            register = [0, 0];
            _ptr = 0;
        }

        public void Execute() {
            switch (op)
            {
                case OpCode.Add:
                    register[0] = register[0] + register[1];
                    DecPtr();
                    break;

                case OpCode.Minus:
                    register[0] = register[0] - register[1];
                    DecPtr();
                    break;

                case OpCode.Division:
                    if (register[1] == 0)
                    {
                        throw new Exception("[FATAL] Can't divid by zero.");
                    }
                    register[0] = register[0] / register[1];
                    DecPtr();
                    break;

                case OpCode.Multiply:
                    register[0] = register[0] * register[1];
                    DecPtr();
                    break;

                case OpCode.Empty:
                    break;

                default: throw new Exception("unimplemented Opcode");
            }

        }


        public void Restart()
        {
            op = OpCode.Empty;
            register = [0,0];
            _ptr = 0;
        }
        
        //------------- internal ptr manipulation -------------//
        void IncPtr()
        {
            if (_ptr < (register.Length - 1))
            {
                _ptr++;
            }
        }
        void DecPtr()
        {
            if(_ptr > 0)
            {
                _ptr--;
            }
        }
        //------------- getter setter -------------//
        public void UpdateRegister(Func<double,double> f)
        {
                register[_ptr] = f(register[_ptr]);
        }
        public double GetRegister()
        {
                return register[_ptr];
        }
        public void SetOpCode(OpCode opcode)
        {
            op = opcode;
            IncPtr();
            register[_ptr] = 0;
        }


        public override string ToString()
        {
            return $"{op} {register[0]},{register[1]}";
        }
    }


}
