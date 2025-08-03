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
    public partial class MinMax : Form
    {
        Bitmap bmp;
        public MinMax()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                Bitmap originalImage = new Bitmap(pictureBox1.Image);
                Bitmap resultImage = ApplyMaxFilter(originalImage);
                pictureBox2.Image = resultImage;
            }
            else
            {
                MessageBox.Show("Please open an image first.");
            }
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
        private Bitmap ApplyMaxFilter(Bitmap image)
        {
            Bitmap result = new Bitmap(image.Width, image.Height);

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color maxColor = Color.Black;

                    for (int j = -1; j <= 1; j++)
                    {
                        for (int i = -1; i <= 1; i++)
                        {
                            int newX = Math.Max(0, Math.Min(image.Width - 1, x + i));
                            int newY = Math.Max(0, Math.Min(image.Height - 1, y + j));
                            Color pixelColor = image.GetPixel(newX, newY);
                            if (pixelColor.R > maxColor.R)
                                maxColor = pixelColor;
                        }
                    }

                    result.SetPixel(x, y, maxColor);
                }
            }

            return result;
        }
        private void button2_Click(object sender, EventArgs e)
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

        private void button4_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                Bitmap originalImage = new Bitmap(pictureBox1.Image);
                Bitmap resultImage = ApplyMinFilter(originalImage);
                pictureBox2.Image = resultImage;
            }
            else
            {
                MessageBox.Show("Please open an image first.");
            }

        }
         private Bitmap ApplyMinFilter(Bitmap image)
        {
            Bitmap result = new Bitmap(image.Width, image.Height);

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color minColor = Color.White;

                    for (int j = -1; j <= 1; j++)
                    {
                        for (int i = -1; i <= 1; i++)
                        {
                            int newX = Math.Max(0, Math.Min(image.Width - 1, x + i));
                            int newY = Math.Max(0, Math.Min(image.Height - 1, y + j));
                            Color pixelColor = image.GetPixel(newX, newY);
                            if (pixelColor.R < minColor.R)
                                minColor = pixelColor;
                        }
                    }

                    result.SetPixel(x, y, minColor);
                }
            }

            return result;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                Bitmap originalImage = new Bitmap(pictureBox1.Image);
                Bitmap resultImage = ApplyMi(originalImage);
                pictureBox2.Image = resultImage;
            }
            else
            {
                MessageBox.Show("Please open an image first.");
            }
        }
         private Bitmap ApplyMi(Bitmap image)
        {
            Bitmap result = new Bitmap(image.Width, image.Height);

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color midColor = Color.White;

                    for (int j = -1; j <= 1; j++)
                    {
                        for (int i = -1; i <= 1; i++)
                        {
                            int newX = Math.Max(0,( Math.Min(image.Width - 1, x + i)+ Math.Max(image.Width - 1, x + i))/2);
                            int newY = Math.Max(0,( Math.Min(image.Height - 1, y + j)+ Math.Max(image.Height - 1, y + j))/2);
                            Color pixelColor = image.GetPixel(newX, newY);
                            if (pixelColor.R < midColor.R)
                                midColor = pixelColor;
                        }
                    }

                    result.SetPixel(x, y, midColor);
                }
            }

            return result;
        }
    }
}
