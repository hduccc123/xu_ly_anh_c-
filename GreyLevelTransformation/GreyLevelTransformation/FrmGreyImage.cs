using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grey_Level_Transformation
{

    public partial class FrmGreyImage : Form
    {
        Bitmap bmp;
        public FrmGreyImage()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = label1.Text;
            dlg.Filter = "All Image Files(*.bmg;*.png;*.tif;*.jpg)|*.bmg|PNG(*.png)|*.tif|JPEG(*.jpg)|*.jpg";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string fileName;
                fileName = dlg.FileName;
                bmp = new Bitmap(fileName);
                pictureBox1.Image = Image.FromFile(fileName);
            }
            
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int x,y;
            for (x = 0; x < bmp.Width; x++) 
            {
                for(y = 0; y < bmp.Height; y++)
                {
                    Color cl = bmp.GetPixel(x, y);
                    int r   = 255 - cl.R;
                    int g = 255 - cl.G;
                        int b = 255 - cl.B;
                    bmp.SetPixel(x,y ,Color.FromArgb(r,g,b));
                }
                pictureBox2.Image= bmp;
            }
        }

        private void FrmGreyImage_Load(object sender, EventArgs e)
        {

        }
    }
}
        

