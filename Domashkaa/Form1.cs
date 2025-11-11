using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Domashkaa
{
    public partial class Form1 : Form
    {
        private Random random = new Random();
        private List<string> slovi = new List<string>
        {
            "Трансцендентный" , "Автостеклоподъемники" , "Длинношеее" , "Урегулирование" ,
            "Воспользовавшийся" , "Сиреневенький" , "Переосвидетельствовать" ,
            "Человеконенавистничество" , "Высокопревосходительство" , "Защищающихся"
        };
        private int pravilnieslova = 0;
        private int nepravilnieslova = 0;

        public Form1()
        {
            InitializeComponent();
            labelSlova.Text = slovi[random.Next(slovi.Count)];
        }

        private void labelSlova_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (textBox.Text.ToLower() == labelSlova.Text.ToLower())
                    pravilnieslova++;
                else
                    nepravilnieslova++;

                labelStata.Text = $"Правильных: {pravilnieslova}  Неправильных: {nepravilnieslova}";

                labelSlova.Text = slovi[random.Next(slovi.Count)];
                textBox.Clear();
            }
        }
    }
}
