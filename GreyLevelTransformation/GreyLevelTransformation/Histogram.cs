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

    public partial class Histogram : Form
    {
        private Bitmap srcBmp;

        public Histogram()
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
                srcBmp = new Bitmap(fileName);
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
                srcBmp.Save(fileName);
                pictureBox1.Image = Image.FromFile(fileName);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Bitmap image = new Bitmap(pictureBox1.Image);
            pictureBox2.Image = histogramequalization(image);

        }
        private static int[] CalculateCDF(int[] histogram)
        {
            int[] cdf = new int[256];
            cdf[0] = histogram[0];
            for (int i = 1; i < 256; i++)
            {
                cdf[i] = cdf[i - 1] + histogram[i];
            }
            return cdf;
        }
        private static int[] NormalizeCDF(int[] cdf, int totalPixels)
        {
            int[] Normalizecdf = new int[256];
            for (int i = 0; i < 256; i++)
            {
                Normalizecdf[i] = (int)Math.Round((double)cdf[i] / totalPixels * 255);
            }
            return Normalizecdf;
        }
        private static int[] caculatinghistogram(Bitmap image)
        {
            int[] histogram = new int[256];
            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color pixel = image.GetPixel(x, y);
                    int grayvalue = pixel.R;

                    histogram[grayvalue]++;
                }

            }
            return histogram;
        }
        public static Bitmap histogramequalization(Bitmap image)
        {
            int[] histogram = caculatinghistogram(image);
            int[] cdf = CalculateCDF(histogram);

            int[] nomalizecdf = NormalizeCDF(cdf, image.Width * image.Height);

            Bitmap result = new Bitmap(image.Width, image.Height);

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color pixel = image.GetPixel(x, y);
                    int grayvalue = pixel.R;
                    int newvalue = nomalizecdf[grayvalue];
                    Color newpixel = Color.FromArgb(newvalue, newvalue, newvalue);

                    result.SetPixel(x, y, newpixel);

                }
            }
            return result;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Bitmap srcBmp = new Bitmap(pictureBox1.Image);
            originhistogram(srcBmp);

        }

        private void button4_Click(object sender, EventArgs e)
        {

            Bitmap srcBmp = new Bitmap(pictureBox2.Image);
            originhistogram(srcBmp);


        }
        public void originhistogram(Bitmap srcBmp) {
            int[] histogram = new int[256];
            for (int y = 0; y < srcBmp.Height; y++)
            {
                for (int x = 0; x < srcBmp.Width; x++)
                {
                    Color pixelColor = srcBmp.GetPixel(x, y);
                    byte grayLevel = (byte)((pixelColor.R + pixelColor.G + pixelColor.B) / 3);
                    histogram[grayLevel]++;
                }
            }
            int maxValue = 0;
            for (int i = 0; i < 256; i++)
            {
                if (histogram[i] > maxValue)
                    maxValue = histogram[i];
            }
            Bitmap histogramImage = new Bitmap(256, 100);
            using (Graphics graphics = Graphics.FromImage(histogramImage))
            {
                graphics.Clear(Color.White);
                for (int i = 0; i < 256; i++)
                {
                    int barHeight = (int)(histogram[i] / (float)maxValue * 100);
                    graphics.DrawLine(Pens.Black, i, 100, i, 100 - barHeight);
                }
                Histogramform histogramForm = new Histogramform(histogramImage);
                histogramForm.Show();
            }
        }
    }
}
    

    

