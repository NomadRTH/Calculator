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
    public partial class Температура : Form
    {
        private const int bw = 110, bh = 70;
        private const int dx = 5, dy = 5;
        private Button[] btn = new Button[13];


        char[] btnText = {'7','8','9',

                          '4','5','6',

                          '1','2','3',

                          '0',',',

                          'c','-'
        };


        int[] btnTag = {7,8,9,

                        4,5,6,

                        1,2,3,

                        0, -1,

                       -5, -6
                        
        };


        private Boolean fd;
        public Температура()
        {
            InitializeComponent();
            fd = true;
            int x, y;

            this.ClientSize = new Size(3 * bw + 4 * dx, 7 * bh + 21 * dy);


            label1.SetBounds(dx, dy, 3 * bw + 2 * dx, bh);
            label1.Text = "0";


            label2.SetBounds(dx, 23 * dy, 3 * bw + 2 * dx, bh);
            label2.Text = "0";

            comboBox1.SetBounds(dx, 16 * dy, 162, 21);
            comboBox2.SetBounds(dx, 38 * dy, 162, 21);

            comboBox1.Items.Add("Шкала Цельсия");
            comboBox1.Items.Add("Шкала Фаренгейта");
            comboBox1.Items.Add("Шкала Кельвина");
            comboBox1.SelectedIndex = 0;

            comboBox2.Items.Add("Шкала Цельсия");
            comboBox2.Items.Add("Шкала Фаренгейта");
            comboBox2.Items.Add("Шкала Кельвина");
            comboBox2.SelectedIndex = 0;


            y = comboBox2.Bottom + dy;


            int k = 0;

            for (int i = 0; i < 5; i++)
            {
                x = dx;
                for (int j = 0; j < 3; j++)
                {
                    if (!((i == 3 || i == 4) && (j == 0)))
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
                    else
                    {

                        btn[k] = new Button();

                        btn[k].SetBounds(x, y, bw * 2 + dx, bh);

                        btn[k].Tag = btnTag[k];

                        btn[k].Text = btnText[k].ToString();


                        btn[k].Click += new EventHandler(Button_Click);


                        this.Controls.Add(this.btn[k]);



                        x = x + 2 * bw + 2 * dx;

                        k++;

                        j++;

                    }

                } 
                y = y + bh + dy;

            }
            btn[12].Text = "-/+";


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
            if (Convert.ToInt32(btn.Tag) == -6)  
            {
                if (label1.Text.StartsWith("-"))
                    label1.Text = label1.Text.Substring(1);
                else
                    label1.Text = "-" + label1.Text;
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


            if (fromUnit == "Шкала Цельсия")
            {
                if (toUnit == "Шкала Цельсия")
                    result = val;
                else if (toUnit == "Шкала Фаренгейта")
                    result = 32 + (val * 1.8);
                else if (toUnit == "Шкала Кельвина")
                    result = 273.15+(val);
            }

            else if (fromUnit == "Шкала Фаренгейта")
            {
                if (toUnit == "Шкала Цельсия")
                    result = (val - 32) * 0.5555555555555556;
                else if (toUnit == "Шкала Фаренгейта")
                    result = val;
                else if (toUnit == "Шкала Кельвина")
                    result = 255.3722 + (val * 0.5556) ;
            }

            else if (fromUnit == "Шкала Кельвина")
            {
                if (toUnit == "Шкала Цельсия")
                    result = val - 273.15;
                else if (toUnit == "Шкала Фаренгейта")
                    result = (val * 1.8) - 459.57;
                else if (toUnit == "Шкала Кельвина")
                    result = val;
            }

            label2.Text = result.ToString();

        }

    }

}
        