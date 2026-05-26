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
    public partial class Длина : Form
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
        

        public Длина()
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

            comboBox1.Items.Add("Метры");
            comboBox1.Items.Add("Сантиметры");
            comboBox1.Items.Add("Миллиметры");
            comboBox1.Items.Add("Километры");
            comboBox1.Items.Add("Футы");
            comboBox1.Items.Add("Мили");
            comboBox1.SelectedIndex = 0;

            comboBox2.Items.Add("Метры");
            comboBox2.Items.Add("Сантиметры");
            comboBox2.Items.Add("Миллиметры");
            comboBox2.Items.Add("Километры");
            comboBox2.Items.Add("Футы");
            comboBox2.Items.Add("Мили");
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


            if (fromUnit == "Метры")
            {
                if (toUnit == "Метры")
                    result = val;
                else if (toUnit == "Сантиметры")
                    result = val * 100;
                else if (toUnit == "Миллиметры")
                    result = val * 1000;
                else if (toUnit == "Километры")
                    result = val * 0.001;
                else if (toUnit == "Футы")
                    result = val * 3.28084;
                else if (toUnit == "Мили")
                    result = val * 0.000621;
            }

            else if (fromUnit == "Сантиметры")
            {
                if (toUnit == "Метры")
                    result = val * 0.01;
                else if (toUnit == "Сантиметры")
                    result = val;
                else if (toUnit == "Миллиметры")
                    result = val * 10;
                else if (toUnit == "Километры")
                    result = val * 0.00001;
                else if (toUnit == "Футы")
                    result = val * 0.0328084;
                else if (toUnit == "Мили")
                    result = val * 0.00000621371;
            }

            else if (fromUnit == "Миллиметры")
            {
                if (toUnit == "Метры")
                    result = val * 0.001;
                else if (toUnit == "Сантиметры")
                    result = val * 0.1;
                else if (toUnit == "Миллиметры")
                    result = val;
                else if (toUnit == "Километры")
                    result = val * 0.000001;
                else if (toUnit == "Футы")
                    result = val * 0.00328084;
                else if (toUnit == "Мили")
                    result = val * 0.000000621371;
            }

            else if (fromUnit == "Километры")
            {
                if (toUnit == "Метры")
                    result = val * 1000;
                else if (toUnit == "Сантиметры")
                    result = val * 100000;
                else if (toUnit == "Миллиметры")
                    result = val * 1000000;
                else if (toUnit == "Километры")
                    result = val;
                else if (toUnit == "Футы")
                    result = val * 3280.84;
                else if(toUnit == "Мили")
                    result = val * 0.621371;
            }

            else if (fromUnit == "Футы")
            {
                if (toUnit == "Метры")
                    result = val * 0.3048;
                else if (toUnit == "Сантиметры")
                    result = val * 30.48;
                else if (toUnit == "Миллиметры")
                    result = val * 304.8;
                else if (toUnit == "Километры")
                    result = val * 0.0003048;
                else if (toUnit == "Футы")
                    result = val;
                else if (toUnit == "Мили")
                    result = val * 0.000189394;
            }

            else if (fromUnit == "Мили")
            {
                if (toUnit == "Метры")
                    result = val * 1609.34;
                else if (toUnit == "Сантиметры")
                    result = val * 160934;
                else if (toUnit == "Миллиметры")
                    result = val * 1609340;
                else if (toUnit == "Километры")
                    result = val * 1.60934;
                else if (toUnit == "Футы")
                    result = val * 5280;
                else if (toUnit == "Мили")
                    result = val;
            }
            label2.Text = result.ToString();
        }

    }

}

        