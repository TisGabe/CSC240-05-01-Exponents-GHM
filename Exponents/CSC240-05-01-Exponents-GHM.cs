using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

/**************************************
 * Name: Gabe
 * Date: February 7, 2026
 * Description: A program using user-created method
 *              for the math function Square and Cube
 * Assistance:
 *************************************/

namespace Exponents
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void xGoButton_Click(object sender, EventArgs e)
        {
// STORAGE
int number;
int squared;
int cubed;

// INPUT
// (The template typically includes an input TextBox and an output Label/TextBox.)
// Try to find common control names; adjust these strings if your designer uses different names.
TextBox inputTextBox = Controls.Find("xInputTextBox", true).FirstOrDefault() as TextBox
                    ?? Controls.Find("inputTextBox", true).FirstOrDefault() as TextBox
                    ?? Controls.Find("numberTextBox", true).FirstOrDefault() as TextBox;

Control outputControl = Controls.Find("xOutputLabel", true).FirstOrDefault()
                    ?? Controls.Find("outputLabel", true).FirstOrDefault()
                    ?? Controls.Find("xOutputTextBox", true).FirstOrDefault()
                    ?? Controls.Find("outputTextBox", true).FirstOrDefault();

if (inputTextBox == null || outputControl == null)
{
    MessageBox.Show("I couldn't find the input/output controls. Check the control names in the Designer and update the strings in xGoButton_Click().");
    return;
}

if (!int.TryParse(inputTextBox.Text, out number))
{
    MessageBox.Show("Please enter a whole number.");
    inputTextBox.SelectAll();
    inputTextBox.Focus();
    return;
}

// PROCESS
// calculate the square of the number and add it to the output
squared = Square(number);

// calculate the cube of the number and add it to the output
cubed = Cube(number);

// OUTPUT
string message = $"Number: {number}\r\nSquare: {squared}\r\nCube: {cubed}";
if (outputControl is Label lbl)
{
    lbl.Text = message.Replace("\r\n", "\n");
    lbl.Visible = true;
}
else if (outputControl is TextBox tb)
{
    tb.Text = message;
    tb.Visible = true;
}
else
{
    outputControl.Text = message;
    outputControl.Visible = true;
}

// turn the Go button off
Button goButton = sender as Button;
if (goButton != null) goButton.Enabled = false;
                }

        public int Square(int num)
        {
// Return the square of the number.
// checked() will throw an exception if the result overflows the int range.
checked
{
    return num * num;
}
                }

        public int Cube(int num)
        {
// Return the cube of the number.
checked
{
    return num * num * num;
}
                }

        private void xResetButton_Click(object sender, EventArgs e)
        {
// the input and output text should be emptied
TextBox inputTextBox = Controls.Find("xInputTextBox", true).FirstOrDefault() as TextBox
                    ?? Controls.Find("inputTextBox", true).FirstOrDefault() as TextBox
                    ?? Controls.Find("numberTextBox", true).FirstOrDefault() as TextBox;

Control outputControl = Controls.Find("xOutputLabel", true).FirstOrDefault()
                    ?? Controls.Find("outputLabel", true).FirstOrDefault()
                    ?? Controls.Find("xOutputTextBox", true).FirstOrDefault()
                    ?? Controls.Find("outputTextBox", true).FirstOrDefault();

if (inputTextBox != null) inputTextBox.Clear();

if (outputControl is Label lbl)
{
    lbl.Text = "";
    lbl.Visible = false;
}
else if (outputControl is TextBox tb)
{
    tb.Clear();
    tb.Visible = false;
}
else if (outputControl != null)
{
    outputControl.Text = "";
    outputControl.Visible = false;
}

// turn the Go button back on
Button goButton = Controls.Find("xGoButton", true).FirstOrDefault() as Button
               ?? Controls.Find("goButton", true).FirstOrDefault() as Button;

if (goButton != null) goButton.Enabled = true;

// put the cursor back in the input box
if (inputTextBox != null) inputTextBox.Focus();
                }

    }
}
