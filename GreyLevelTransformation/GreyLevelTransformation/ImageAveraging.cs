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
    public partial class ImageAveraging : Form
    {

        public ImageAveraging()
        {
            InitializeComponent();
        }
        string[] imagePaths;
        private void btnchoose_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDiaLog = new OpenFileDialog())
            {
                openFileDiaLog.Title = "Select Images";
                openFileDiaLog.Filter = "Image Files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png";
                openFileDiaLog.Multiselect = true;

                if (openFileDiaLog.ShowDialog() == DialogResult.OK)
                {
                    imagePaths = openFileDiaLog.FileNames;
                }

            }
        }
        public static Bitmap AverageImages(Bitmap[] images)
        {
            if (images.Length == 0)
            {
                throw new ArgumentException("No images to average");
            }
            int width = images[0].Width;
            int height = images[0].Height;

            Bitmap averageImage = new Bitmap(width, height);
            int numImages = images.Length;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int sumR = 0, sumG = 0, sumB = 0;
                    foreach (Bitmap image in images)
                    {
                        Color pixel = image.GetPixel(x, y);
                        sumR += pixel.R;
                        sumG += pixel.G;
                        sumB += pixel.B;
                    }
                    int avgR = sumR / numImages;
                    int avgG = sumG / numImages;
                    int avgB = sumB / numImages;

                    averageImage.SetPixel(x, y, Color.FromArgb(avgR, avgG, avgB));
                }
            }
            return averageImage;
        }

        private void btnAI_Click(object sender, EventArgs e)
        {
            Bitmap[] images = new Bitmap[imagePaths.Length];
            for (int i = 0; i < imagePaths.Length; i++)
            {
                images[i] = new Bitmap(imagePaths[i]);
            }
            Bitmap averagedImage = AverageImages(images);
            pictureBox1.Image = AverageImages(images);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }
    }
}
