using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp_Praktika_2_V3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Начальные значения (контрольный пример)
            textBox1.Text = "0,0374";
            textBox2.Text = "-0,825";
            textBox3.Text = "16";
            textBox4.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Считываем значения
                double x = double.Parse(textBox1.Text);
                double y = double.Parse(textBox2.Text);
                double z = double.Parse(textBox3.Text);

                // Вычисление первой части: (1 + sin²(x) + |x|²) / (x - 2y/(1 + x²y²))
                double numerator = 1 + Math.Pow(Math.Sin(x), 2) + Math.Pow(Math.Abs(x), 2);
                double denominator = x - (2 * y) / (1 + Math.Pow(x, 2) * Math.Pow(y, 2));
                double firstPart = numerator / denominator;

                // Вычисление второй части: cos²(arctg(1/z))
                double secondPart = Math.Pow(Math.Cos(Math.Atan(1 / z)), 2);

                // Общий результат
                double v = firstPart + secondPart;

                // Вывод результата
                textBox4.Text = v.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка! Проверьте правильность ввода данных.",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
