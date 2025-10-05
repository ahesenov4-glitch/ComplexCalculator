namespace ComplexCalc
{
    public partial class Form1 : Form
    {
        char[] symbols = { '+', '-', '*', '/', '%', '√' };
        public Form1()
        {
            InitializeComponent();

        }

        private void b9_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b9.Text;
        }

        private void b1_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b1.Text;
        }

        private void b2_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b2.Text;
        }

        private void b3_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b3.Text;
        }

        private void b4_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b4.Text;
        }

        private void b5_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b5.Text;
        }

        private void b6_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b6.Text;
        }

        private void b7_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b7.Text;
        }

        private void b8_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b8.Text;
        }

        private void b0_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b0.Text;
        }

        private void bDot_Click(object sender, EventArgs e)
        {
            if (symbols.Contains(richTextBox1.Text[^1]) || richTextBox1.Text[^1] == '.')
            {
                MessageBox.Show("You already entered an operator", "Error");
            }
            else if (richTextBox1.Text == "")
            {
                MessageBox.Show("Enter a number", "Error");
            }
            else
            {
                richTextBox1.Text += bDot.Text;
            }

        }

        private void bC_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = richTextBox1.Text.Remove(richTextBox1.Text.Length - 1);
        }

        private void bCe_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void bSqrt_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text[^1] == '√' || richTextBox1.Text[^1] == '.')
            {
                MessageBox.Show("You already entered an operator", "Error");
            }

            else
            {
                richTextBox1.Text += bSqrt.Text;
            }
        }

        private void bPercent_Click(object sender, EventArgs e)
        {
            if (symbols.Contains(richTextBox1.Text[^1]) || richTextBox1.Text[^1] == '.')
            {
                MessageBox.Show("You already entered an operator", "Error");
            }
            else if (richTextBox1.Text == "")
            {
                MessageBox.Show("Enter a number", "Error");
            }
            else
            {
                richTextBox1.Text += bPercent.Text;
            }
        }

        private void bMult_Click(object sender, EventArgs e)
        {
            if (symbols.Contains(richTextBox1.Text[^1]) || richTextBox1.Text[^1] == '.')
            {
                MessageBox.Show("You already entered an operator", "Error");
            }
            else if (richTextBox1.Text == "")
            {
                MessageBox.Show("Enter a number", "Error");
            }
            else
            {
                richTextBox1.Text += bMult.Text;
            }
        }

        private void bDiv_Click(object sender, EventArgs e)
        {
            if (symbols.Contains(richTextBox1.Text[^1]) || richTextBox1.Text[^1] == '.')
            {
                MessageBox.Show("You already entered an operator", "Error");
            }
            else if (richTextBox1.Text == "")
            {
                MessageBox.Show("Enter a number", "Error");
            }
            else
            {
                richTextBox1.Text += bDiv.Text;
            }
        }

        private void bMinus_Click(object sender, EventArgs e)
        {
            if (symbols.Contains(richTextBox1.Text[^1]) || richTextBox1.Text[^1] == '.')
            {
                MessageBox.Show("You already entered an operator", "Error");
            }
            else if (richTextBox1.Text == "")
            {
                MessageBox.Show("Enter a number", "Error");
            }
            else
            {
                richTextBox1.Text += bMinus.Text;
            }
        }

        private void bPlus_Click(object sender, EventArgs e)
        {
            if (symbols.Contains(richTextBox1.Text[^1]) || richTextBox1.Text[^1] == '.')
            {
                MessageBox.Show("You already entered an operator", "Error");
            }
            else if (richTextBox1.Text == "")
            {
                MessageBox.Show("Enter a number", "Error");
            }
            else
            {
                richTextBox1.Text += bPlus.Text;
            }
        }

        private void bEquals_Click(object sender, EventArgs e)
        {
            double result = 0;
            int zeroIndex = richTextBox1.Text.IndexOf('0');
            string[] strNums = richTextBox1.Text.Split(symbols);
            double[] numbers = Array.ConvertAll(strNums, double.Parse);

            if (richTextBox1.Text[^1] == '.')
            {
                richTextBox1.Text = richTextBox1.Text.Remove(richTextBox1.Text.Length - 1);
            }


            if (richTextBox1.Text.Contains('0'))
            {


                if ((richTextBox1.Text[zeroIndex - 1] == '/' || (richTextBox1.Text[zeroIndex - 1] == '√' && richTextBox1.Text[zeroIndex - 2] == '/')) && richTextBox1.Text[zeroIndex + 1] != '.')
                {
                    MessageBox.Show("Division by zero is impossible", "Error");
                }
                else
                {

                    if (richTextBox1.Text[0] == '√')
                    {
                        result += Math.Sqrt(numbers[0]);
                    }
                    else
                    {
                        result += numbers[0];
                    }


                    for (int i = 1; i < richTextBox1.Text.Length; i++)
                    {
                        for (int j = 2; j < numbers.Length; j += 2)
                        {
                            if (symbols.Contains(richTextBox1.Text[i]))
                            {
                                if (richTextBox1.Text[i] == '+')
                                {
                                    if (richTextBox1.Text[i + 1] == '√')
                                    {
                                        result = result + Math.Sqrt(numbers[j]);
                                    }
                                    else
                                    {
                                        result += numbers[j];
                                    }
                                }

                                if (richTextBox1.Text[i] == '-')
                                {
                                    if (richTextBox1.Text[i + 1] == '√')
                                    {
                                        result = result - Math.Sqrt(numbers[j]);
                                    }
                                    else
                                    {
                                        result -= numbers[j];
                                    }
                                }

                                if (richTextBox1.Text[i] == '+')
                                {
                                    if (richTextBox1.Text[i + 1] == '√')
                                    {
                                        result = result + Math.Sqrt(numbers[j]);
                                    }
                                    else
                                    {
                                        result += numbers[j];
                                    }
                                }

                                if (richTextBox1.Text[i] == '*')
                                {
                                    if (richTextBox1.Text[i + 1] == '√')
                                    {
                                        result = result * Math.Sqrt(numbers[j]);
                                    }
                                    else
                                    {
                                        result *= numbers[j];
                                    }
                                }

                                if (richTextBox1.Text[i] == '/')
                                {
                                    if (richTextBox1.Text[i + 1] == '√')
                                    {
                                        result = result / Math.Sqrt(numbers[j]);
                                    }
                                    else
                                    {
                                        result /= numbers[j];
                                    }
                                }

                                if (richTextBox1.Text[i] == '%')
                                {
                                    if (richTextBox1.Text[i + 1] == '√')
                                    {
                                        result = result * 0.1 * Math.Sqrt(numbers[j]);
                                    }
                                    else
                                    {
                                        result = result * 0.1 * numbers[j];
                                    }
                                }
                            }
                        }
                    }

                    string strRes = result.ToString();
                    richTextBox1.Clear();
                    richTextBox1.Text = strRes;

                }

            }
        }
    }
}
