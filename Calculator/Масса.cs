using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Calculator
{
    public partial class Масса : Form
    {
        private const int bw = 110, bh = 70;
        private const int dx = 5, dy = 5;
        private Button[] btn = new Button[13];


        char[] btnText = {'7','8','9',

                          '4','5','6',

                          '1','2','3',

                          '0',',','c'
        };


        int[] btnTag = {7,8,9,

                        4,5,6,

                        1,2,3,

                        0,-1,-5
        };


        private Boolean fd;
        public Масса()
        {
            InitializeComponent();
            fd = true;
            int x, y;

            this.ClientSize = new Size(3 * bw + 4 * dx, 6 * bh + 19 * dy);


            label1.SetBounds(dx, dy, 3 * bw + 2 * dx, bh);
            label1.Text = "0";


            label2.SetBounds(dx, 23 * dy, 3 * bw + 2 * dx, bh);
            label2.Text = "0";

            comboBox1.SetBounds(dx, 16 * dy, 162, 21);
            comboBox2.SetBounds(dx, 38 * dy, 162, 21);

            comboBox1.Items.Add("Килограммы");
            comboBox1.Items.Add("Граммы");
            comboBox1.Items.Add("Тонны");
            comboBox1.Items.Add("Центнеры");
            comboBox1.Items.Add("Фунты");
            comboBox1.Items.Add("Унции");
            comboBox1.SelectedIndex = 0;

            comboBox2.Items.Add("Килограммы");
            comboBox2.Items.Add("Граммы");
            comboBox2.Items.Add("Тонны");
            comboBox2.Items.Add("Центнеры");
            comboBox2.Items.Add("Фунты");
            comboBox2.Items.Add("Унции");
            comboBox2.SelectedIndex = 0;


            y = comboBox2.Bottom + dy;


            int k = 0;

            for (int i = 0; i < 4; i++)
            {
                x = dx;
                for (int j = 0; j < 3; j++)
                {

                    btn[k] = new Button();

                    btn[k].SetBounds(x, y, bw, bh);

                    btn[k].Tag = btnTag[k];

                    btn[k].Text = btnText[k].ToString();

                    btn[k].Click += new EventHandler(Button_Click);

                    if (btnTag[k] < 0)
                    {
                        btn[k].BackColor = SystemColors.ControlLight;
                    }

                    this.Controls.Add(this.btn[k]);

                    x = x + bw + dx;

                    k++;
                }
                y = y + bh + dy;

            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            convert();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            convert();
        }

        private void Button_Click(object sender, System.EventArgs e)
        {
            Button btn = (Button)sender;


            if (Convert.ToInt32(btn.Tag) > 0)
            {
                if (fd)
                {


                    label1.Text = btn.Text;

                    fd = false;

                }
                else
                    label1.Text += btn.Text;
                convert();
                return;

            }


            if (Convert.ToInt32(btn.Tag) == 0)
            {

                if (fd) label1.Text = btn.Text;

                if (label1.Text != "0")
                    label1.Text += btn.Text;
                convert();

                return;

            }



            if (Convert.ToInt32(btn.Tag) == -1)
            {
                if (fd)
                {
                    label1.Text = "0,";
                    fd = false;
                }
                else
                    if (label1.Text.IndexOf(",") == -1)
                        label1.Text += btn.Text;
                convert();
                return;
            }



            if (Convert.ToInt32(btn.Tag) == -5)
            {

                label1.Text = "0";
                label2.Text = "0";


                fd = true;
                convert();
                return;

            }
        }


        private void convert()
        {
            string fromUnit = comboBox1.SelectedItem?.ToString();
            string toUnit = comboBox2.SelectedItem?.ToString();

            double val = double.Parse(label1.Text);
            double result = 0;


            if (fromUnit == "Килограммы")
            {
                if (toUnit == "Килограммы")
                    result = val;
                else if (toUnit == "Граммы")
                    result = val * 1000;
                else if (toUnit == "Тонны")
                    result = val * 0.001;
                else if (toUnit == "Центнеры")
                    result = val * 0.01;
                else if (toUnit == "Фунты")
                    result = val * 2.20462;
                else if (toUnit == "Унции")
                    result = val * 35.274;
            }

            else if (fromUnit == "Граммы")
            {
                if (toUnit == "Килограммы")
                    result = val * 0.001;
                else if (toUnit == "Граммы")
                    result = val;
                else if (toUnit == "Тонны")
                    result = val * 0.000001;
                else if (toUnit == "Центнеры")
                    result = val * 0.00001;
                else if (toUnit == "Фунты")
                    result = val * 0.00220462;
                else if (toUnit == "Унции")
                    result = val * 0.035274;
            }

            else if (fromUnit == "Тонны")
            {
                if (toUnit == "Килограммы")
                    result = val * 1000;
                else if (toUnit == "Граммы")
                    result = val * 1000000;
                else if (toUnit == "Тонны")
                    result = val;
                else if (toUnit == "Центнеры")
                    result = val * 10;
                else if (toUnit == "Фунты")
                    result = val * 2204.62;
                else if (toUnit == "Унции")
                    result = val * 35274;
            }

            else if (fromUnit == "Центнеры")
            {
                if (toUnit == "Килограммы")
                    result = val * 100;
                else if (toUnit == "Граммы")
                    result = val * 100000;
                else if (toUnit == "Тонны")
                    result = val * 0.1;
                else if (toUnit == "Центнеры")
                    result = val;
                else if (toUnit == "Фунты")
                    result = val * 220.462;
                else if (toUnit == "Унции")
                    result = val * 3527.4;
            }

            else if (fromUnit == "Фунты")
            {
                if (toUnit == "Килограммы")
                    result = val * 0.453592;
                else if (toUnit == "Граммы")
                    result = val * 453.592;
                else if (toUnit == "Тонны")
                    result = val * 0.000453592;
                else if (toUnit == "Центнеры")
                    result = val * 0.00453592;
                else if (toUnit == "Фунты")
                    result = val;
                else if (toUnit == "Унции")
                    result = val * 16;
            }

            else if (fromUnit == "Унции")
            {
                if (toUnit == "Килограммы")
                    result = val * 0.0283495;
                else if (toUnit == "Граммы")
                    result = val * 28.3495;
                else if (toUnit == "Тонны")
                    result = val * 0.0000283495;
                else if (toUnit == "Центнеры")
                    result = val * 0.000283495;
                else if (toUnit == "Фунты")
                    result = val * 0.0625;
                else if (toUnit == "Унции")
                    result = val;
            }
            label2.Text = result.ToString();
        }

    }

}

        