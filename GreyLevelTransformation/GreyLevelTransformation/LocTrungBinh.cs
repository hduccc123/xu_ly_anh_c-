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
    public partial class LocTrungBinh : Form
    {
        Bitmap bmp;
        public LocTrungBinh()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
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
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "All Image Files(*.bmg;*.png;*.tif;*.jpg)|*.bmg|PNG(*.png)|*.tif|JPEG(*.jpg)|*.jpg";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string fileName;
                fileName = dlg.FileName;
                bmp.Save(fileName);
                pictureBox1.Image = Image.FromFile(fileName);
            }
        }
        private static Color CaculateAverageColor(Bitmap image, int x, int y,int filterSize)
        {
            int totalRed = 0,totalGreen=0,totalBlue=0, count = 0;
            int halfFilterSize = filterSize / 2;
            for (int i = -halfFilterSize; i<=halfFilterSize; i++)
            {
                for (int j = -halfFilterSize; j<=halfFilterSize; j++) {
                    int newX = x + i , newY = y + j ;   
                    if (newX >= 0 && newX < image.Width && newY >= 0 && newY < image.Height)
                    {
                        Color pixelColor = image.GetPixel(newX,newY);
                        totalRed += pixelColor.R;
                        totalGreen += pixelColor.G;
                        totalBlue += pixelColor.B;
                        count++;
                    }
                }
            }
            int averageRed = totalRed / count;
            int averageGreen = totalGreen / count;
                int averageBlue = totalBlue / count;
            return Color.FromArgb(averageRed,averageGreen,averageBlue);
        }
        public static Bitmap ApplyAveragingFilter (Bitmap image, int filterSize)
        {
            Bitmap filteredImage = new Bitmap(image.Width, image.Height);
            for(int i = 0; i < image.Width; i++)
            {
                for(int j = 0; j < image.Height; j++) {
                    Color averageColor = CaculateAverageColor(image, i, j, filterSize);
                    filteredImage.SetPixel(i, j, averageColor);
                }
            }
            return filteredImage;
        }
        private void button2_Click(object sender, EventArgs e)
        {
           
            bmp = ApplyAveragingFilter(bmp, Convert.ToInt32(textBox1.Text));

            pictureBox2.Image = bmp;
        }
    }
}
