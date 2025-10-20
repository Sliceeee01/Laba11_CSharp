using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TraffickLightEasy
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void SetLight(Color color, string message)
        {
            panel1.BackColor = color;
            panel1.Text = message;
        }

        private void buttonRed_Click(object sender, EventArgs e)
        {
            SetLight( Color.Red,"СТОП");
        }

        private void buttonYellow_Click(object sender, EventArgs e)
        {
            SetLight(Color.Yellow, "ЖДИ");
        }

        private void buttonGreen_Click(object sender, EventArgs e)
        {
            SetLight(Color.Green, "ИДИ");
        }
    }
}
