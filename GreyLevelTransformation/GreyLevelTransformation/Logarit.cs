using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Grey_Level_Transformation
{
    public partial class Logarit : Form
    {
        Bitmap bmp;
        public Logarit()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (bmp != null)
            {
                // Tìm giá trị pixel lớn nhất trong ảnh
                int maxValue = FindMaxPixelValue(bmp);

                // Chuyển đổi ảnh sang ảnh logarit
                Bitmap logImage = ApplyLogarithmicTransformation(bmp, maxValue);

                // Hiển thị ảnh chuyển đổi trên pictureBox2
                pictureBox2.Image = logImage;
            }
        }
        private int FindMaxPixelValue(Bitmap image)
        {
            int maxValue = 0;

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    int pixelValue = image.GetPixel(x, y).R;
                    if (pixelValue > maxValue)
                    {
                        maxValue = pixelValue;
                    }
                }
            }

            return maxValue;
        }

        private Bitmap ApplyLogarithmicTransformation(Bitmap inputImage, int maxValue)
        {
            Bitmap logImage = new Bitmap(inputImage.Width, inputImage.Height);

            for (int y = 0; y < inputImage.Height; y++)
            {
                for (int x = 0; x < inputImage.Width; x++)
                {
                    Color pixelColor = inputImage.GetPixel(x, y);
                    int originalValue = pixelColor.R;

                    double transformedValue = 255 * Math.Log(1.0 + originalValue) / Math.Log(1.0 + maxValue);

                    int newValue = (int)Math.Max(0, Math.Min(255, transformedValue));

                    logImage.SetPixel(x, y, Color.FromArgb(newValue, newValue, newValue));
                }
            }

            return logImage;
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

        private void Logarit_Load(object sender, EventArgs e)
        {

        }
    }
}
