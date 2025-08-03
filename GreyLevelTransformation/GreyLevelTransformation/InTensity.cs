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
    public partial class InTensity : Form
    {
        Bitmap bmp;
        
        public InTensity()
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

        private void button2_Click(object sender, EventArgs e)
        {
            if (bmp != null)
            {
                // Kiểm tra xem người dùng đã nhập giá trị C và gamma chưa
                if (int.TryParse(textBox1.Text, out int a) && int.TryParse(textBox2.Text, out int b))
                {
                    // Chuyển đổi ảnh sang ảnh hàm mũ


                    // Hiển thị ảnh chuyển đổi trên pictureBox2
                    pictureBox2.Image = IntensityLevelSlicing(bmp, a, b, Color.White);
                }
                else
                {
                    MessageBox.Show("Please enter valid values for C and gamma.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select an image first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static Bitmap IntensityLevelSlicing(Bitmap image, int lowerThreshold, int upperThreshold, Color sliceColor)
        {
            Bitmap result = new Bitmap(image.Width, image.Height); 
            for (int x = 0; x < image.Width;x++)
            {
                for (int y = 0; y < image.Height; y++)
                {
                    Color p = image.GetPixel(x, y);
                    int intensity = (int)(p.R + p.G + p.B)/3;
                    if (intensity >= lowerThreshold && intensity <= upperThreshold)
                    {
                        result.SetPixel(x, y, sliceColor);
                    }
                    else { result.SetPixel(x,y,p); }
                }
            }
            return result;
        }
    }
}
