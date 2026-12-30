using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mini_OS_Project
{
    public partial class frmCalculator : Form
    {
        enum enPositions
        {
            l = 0,
            o,
            g,
            i,
            n
        }
        private List<string> Expressions = new List<string>();
        private const double PI = 3.1415926535897932384626433832795d;
        private const double Euler = 2.7182818284590452353602874713527d;
        private int Carret = 0;
        private Dictionary<string, int> CharToPosition = new Dictionary<string, int> {
                {"l", 0},
                {"o", 1},
                {"g",2},
                {"i", 0},
                {"n", 1}
            };
           

        public frmCalculator()
        {
            InitializeComponent();
            btnOne.Tag = 1;
            btnTwo.Tag = 2;
            btnThree.Tag = 3;
            btnFour.Tag = 4;
            btnFive.Tag = 5;
            btnSix.Tag = 6;
            btnSeven.Tag = 7;
            btnEight.Tag = 8;
            btnNine.Tag = 9;
            btnZero.Tag = 0;

            btnAdd.Tag = "+";
            btnSubtract.Tag = "-";
            btnMultiply.Tag = '*';
            btnDevise.Tag = '/';
            btnPoint.Tag = '.';

            
        }
        private void InsertAtCaret(string text, int cursorOffset = -1)
        {
            txtCalculator.Text = txtCalculator.Text.Insert(Carret, text);

            int moveBy = (cursorOffset == -1) ? text.Length : cursorOffset;

            txtCalculator.SelectionStart = Carret + moveBy;
            Carret = txtCalculator.SelectionStart;
            txtCalculator.Focus();
            txtCalculator.DeselectAll();
        }

        private void Number_Click(object sender, EventArgs e)
        {
            InsertAtCaret(((Button)sender).Tag.ToString());
        }

        private void btnPoint_Click(object sender, EventArgs e)
        {
            InsertAtCaret(((Button)sender).Tag.ToString());

        }

        private void Operator_Click(object sender, EventArgs e)
        {
            InsertAtCaret(((Button)sender).Tag.ToString());

        }

        private void BracketClick(object sender, EventArgs e)
        {
            InsertAtCaret(((Button)sender).Tag.ToString());

        }

        private void Log_Clicked(object sender, EventArgs e)
        {
            InsertAtCaret(((Button)sender).Tag.ToString());

        }

        private void btnEuler_Click(object sender, EventArgs e)
        {
            InsertAtCaret(((Button)sender).Tag.ToString());
        }

        private void btnPI_Click(object sender, EventArgs e)
        {
            InsertAtCaret(((Button)sender).Tag.ToString());
        }

        private void btnFactorial_Click(object sender, EventArgs e)
        {
            InsertAtCaret(((Button)sender).Tag.ToString());
        }

        private void btnAbsolute_Click(object sender, EventArgs e)
        {
            InsertAtCaret(((Button)sender).Tag.ToString(), 1);

        }

        private void txtCalculator_KeyUp(object sender, KeyEventArgs e)
        {
            Carret = txtCalculator.SelectionStart;
        }

        private void txtCalculator_MouseUp(object sender, MouseEventArgs e)
        {
            Carret = txtCalculator.SelectionStart;
        }

        //bool IsAtFunc()
        //{
        //    int intAt = 0;
        //    string At = (txtCalculator.Text.ElementAt(Carret)).ToString().ToLower();
        //    if (CharToPosition.TryGetValue(At, out intAt))
        //    {
        //        if(intAt == 0)
        //            if(At == "l")
        //            {
        //                if()
        //            }
        //    }
        //}

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (Carret > 0)
            {
                txtCalculator.Text.Remove(Carret, 1);
            }
        }
        private int HasMinus(string Expression)
        {
            int BitMinus = 0;
            for (int i = 0; i < Expression.Length; i++)
            {
                if (Expression[i] == '-')
                {
                    if (i == 0)
                    {
                        if (Expression.LastIndexOf('-') != 0)
                            BitMinus += 3;
                        else
                        {
                            txtCalculator.Text = "Error No First Number";
                            return -1;
                        }
                    }
                }
            }
            return BitMinus;
        }
        //private double GetFirstNumber(string Expression, string Operator)
        //{

        //    num1 = Convert.ToDouble(expression.Substring(0, pos));
        //}
        //private double GetSecondNumber(string SecondNubmer)
        //{

        //}
        private bool IsNumber(string Number)
        {
            if (Double.TryParse(Number, out double db))
                return true;
            else
                return false;
        }
        private void btnEqual_Click(object sender, EventArgs e)
        {
            double num1, num2;
            int pos = 0;
            string expression = txtCalculator.Text.Replace(" ","");
            pos = GetOperatorIndex(expression);
            if (!(pos == -1))
            {
                if (expression.Contains("+"))
                {
                    num1 = Convert.ToDouble(expression.Substring(0, pos));
                    num2 = Convert.ToDouble(expression.Substring(pos));

                    txtCalculator.Text = (num1 + num2).ToString();
                }
                else if (expression.Contains("*"))
                {
                    num1 = Convert.ToDouble(expression.Substring(0, pos));
                    num2 = Convert.ToDouble(expression.Substring(pos + 1));
                    txtCalculator.Text = (num1 * num2).ToString();
                }

                else if (expression.Contains("/"))
                {
                    num1 = Convert.ToDouble(expression.Substring(0, pos));
                    num2 = Convert.ToDouble(expression.Substring(pos + 1));
                    if (!(num2 == 0))
                        txtCalculator.Text = (num1 / num2).ToString();
                    else
                        txtCalculator.Text = "Error Can't Devide By Zero";
                }
                else
                {
                    num1 = Convert.ToDouble(expression.Substring(0, pos));
                    num2 = Convert.ToDouble(expression.Substring(pos + 1));
                    txtCalculator.Text = (num1 - num2).ToString();
                }
                txtCalculator.Focus();
                txtCalculator.DeselectAll();
                txtCalculator.SelectionStart = txtCalculator.Text.Length;
                Carret = txtCalculator.SelectionStart;
            }
            
        }
        private int GetOperatorIndex(string expression)
        {
            if (expression.Contains("+"))
                return expression.IndexOf("+");

            else if (expression.Contains("*"))
                return expression.IndexOf("*");

            else if (expression.Contains("%"))
                return expression.IndexOf("%");

            else if (expression.Contains("/"))
                return expression.IndexOf("/");

            else if (expression.Contains("-"))
            {
                int LastIndex = expression.LastIndexOf("-");
                if (expression.IndexOf("-") == LastIndex && LastIndex+1 != expression.Count() && LastIndex!=0)
                {
                    return expression.LastIndexOf("-");
                }


                else if (LastIndex != 0)
                    if (expression.ElementAt(LastIndex - 1) == '-')
                    {
                        return LastIndex - 1;
                    }

                    else
                    {
                        if (expression.Count() == LastIndex + 1)
                            txtCalculator.Text = "Error No Number Two";

                        else
                            return LastIndex;
                        return -1;
                    }
                else if (LastIndex == 0)
                {
                    txtCalculator.Text = "Error No Number One";
                    return -1;
                }
            }
            else
                txtCalculator.Text = "Error No Operator";
            return -1;
        }
        private void frmCalculator_Load(object sender, EventArgs e)
        {

        }
    }
}
