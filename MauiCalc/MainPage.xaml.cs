
namespace MauiCalc
{
    
    public partial class MainPage : ContentPage
    {
        Calculatrice calculatrice;  
        InputSanitizer sanitizer;
        string input;

        public MainPage()
        {
            InitializeComponent();
            calculatrice = new Calculatrice();       
            sanitizer    = new InputSanitizer();
            input = "";
        }
 
        public void ClickNumber(object? sender, EventArgs args)
        {
            Button btn = (Button)sender;                                    // get button
            sanitizer.map(input + btn.Text, input =>                        // check if input is valid
            {
                this.input = input;                                         // update input
                calculatrice.UpdateRegister(r => Convert.ToDouble(input));  // override register with input
            });

            LblResult.Text = this.input;                                    // update ui
            LblResult.Text = calculatrice.ToString();                       // for debug
        }




        //------------------ basic op ------------------//
        public void ClickResult(object? sender, EventArgs args)
        {
            sanitizer.map(this.input, input =>                              // check if input is valid
            {
                calculatrice.UpdateRegister(r => Convert.ToDouble(input));  // update register
                calculatrice.Execute();                                     // do operation that has been set
            });

            this.input = calculatrice.GetRegister().ToString();             // update input
            LblResult.Text = this.input;                                    // update ui


            LblResult.Text = calculatrice.ToString();                        // for debug
        }
         



        public void ClickAdd(object? sender, EventArgs args)
        {
            calculatrice.SetOpCode(OpCode.Add);                 // set new operation + clear register 2

            this.input = calculatrice.GetRegister().ToString(); // update input (should always be zero in this function)
            LblResult.Text = this.input;                        // update ui 


            LblResult.Text = calculatrice.ToString();           // for debug
        }

        public void ClickMultiply(object? sender, EventArgs args)
        {
            calculatrice.SetOpCode(OpCode.Multiply);            // set new operation + clear register 2

            this.input = calculatrice.GetRegister().ToString(); // update input (should always be zero in this function)
            LblResult.Text = this.input;                        // update ui 


            LblResult.Text = calculatrice.ToString();           // for debug
        }

        public void ClickMinus(object? sender, EventArgs args)
        {
            calculatrice.SetOpCode(OpCode.Minus);               // set new operation + clear register 2

            this.input = calculatrice.GetRegister().ToString(); // update input (should always be zero in this function)
            LblResult.Text = this.input;                        // update ui 


            LblResult.Text = calculatrice.ToString();           // for debug          
        }



        public void ClickDivision(object? sender, EventArgs args)
        {
            calculatrice.SetOpCode(OpCode.Division);            // set new operation + clear register 2

            this.input = calculatrice.GetRegister().ToString(); // update input (should always be zero in this function)
            LblResult.Text = this.input;                        // update ui 


            LblResult.Text = calculatrice.ToString();           // for debug
        }




        private void ClickAC(object? sender, EventArgs args)
        {
            calculatrice.Restart();
            this.input = calculatrice.GetRegister().ToString();
            LblResult.Text = calculatrice.ToString();           // for debug
        }

        //------------------ modifying input ------------------//
        public void ClickAsFraction(object? sender, EventArgs args)
        {
            calculatrice.UpdateRegister(r =>  1/r);
            this.input = calculatrice.GetRegister().ToString(); // update input (should return current register)
            LblResult.Text = this.input;                        // update ui

            LblResult.Text = calculatrice.ToString();           // for debug
        }

        // mutate register 
        public void ClickInverse(object? sender, EventArgs args)
        {
            calculatrice.UpdateRegister(r => r * -1);            // inverse value

            this.input = calculatrice.GetRegister().ToString(); // update input (should return current register)
            LblResult.Text = this.input;                        // update ui

            LblResult.Text = calculatrice.ToString();           // for debug
        }

        public void ClickPercent(object? sender, EventArgs args)
        {

            calculatrice.UpdateRegister(r => r /100);
            this.input = calculatrice.GetRegister().ToString(); // update input (should return current register)
            LblResult.Text = this.input;                        // update ui

            LblResult.Text = calculatrice.ToString();           // for debug
        }



    }

}
