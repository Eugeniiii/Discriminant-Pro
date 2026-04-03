using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Discriminant_Pro
{
    public partial class Form1 : Form
    {
        double a;
        double b;
        double c;

        double d;
        double x1;
        double x2;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            a = float.Parse(textBox1.Text);
            b = float.Parse(textBox2.Text);
            c = float.Parse(textBox3.Text);

            d = (b * b) - ((4 * a) * c);
            label4.Text = "D = " + d.ToString();

            x1 = (-b - Math.Sqrt(d)) / (2 * a);
            x2 = (-b + Math.Sqrt(d)) / (2 * a);

            label5.Text = "X¹ = " + x1.ToString();
            label6.Text = "X² = " + x2.ToString();
        }
    }
}
