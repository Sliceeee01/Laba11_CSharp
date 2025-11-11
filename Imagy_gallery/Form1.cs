using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Imagy_gallery
{
    public partial class Form1 : Form
    {
        int currentIndex = 1;
        public Form1()
        {
            InitializeComponent();
            ShowImage();
        }

        private void buttonBack(object sender, EventArgs e)
        {
            currentIndex--;
            if (currentIndex < 0)
            {
                currentIndex = imgaes.Length - 1;
            }
            ShowImage();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonNext(object sender, EventArgs e)
        {
            currentIndex++;
            if (currentIndex > +imgaes.Length)
            {
                currentIndex = 0;
            }
            ShowImage();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void ShowImage()
        {
            pictureBox1.Image = (System.Drawing.Image)imgaes[currentIndex];
        }
        private readonly object[] imgaes =
        {
            Properties.Resources._1736092215_new_preview_mountain_reflections_3840x2400,
            Properties.Resources._1753043254_new_preview_be7d3d890dba06f2004336cbf6668f0d,
            Properties.Resources.d438c31d0caf10b0dc17a5fcb503a38e,
            Properties.Resources.ec08c7b9594fce1f606bcfa5512cf328
        };
    }
}
