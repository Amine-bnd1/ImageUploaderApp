using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace MyFirstWinForm
{
    public partial class frmPictureBox : Form
    {
        public frmPictureBox()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        void EditPictureAndTitle()
        {
            if(radioButton1.Checked)
            {
                label1.Text = "Boy";
                pictureBox1.Image = Image.FromFile(@"C:\Users\Amine\OneDrive\PictureBox\Boy.png");
            }

            else if(radioButton2.Checked)
            {
                label1.Text = "Girl";
                pictureBox1.Image = Image.FromFile(@"C:\Users\Amine\OneDrive\PictureBox\Girl.png");
            }

            else if(radioButton3.Checked)
            {
                label1.Text = "Book";
                pictureBox1.Image = Image.FromFile(@"C:\Users\Amine\OneDrive\PictureBox\Book.png");
            }

            else
            {
                label1.Text = "Pen";
                pictureBox1.Image = Image.FromFile(@"C:\Users\Amine\OneDrive\PictureBox\Pen.png");
            }
          

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            EditPictureAndTitle();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            EditPictureAndTitle();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            EditPictureAndTitle();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            EditPictureAndTitle();
        }
    }
}
