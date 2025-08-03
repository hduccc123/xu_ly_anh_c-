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
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void getGreyColorImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmGreyImage frm = new FrmGreyImage();
            frm.ShowDialog();
            frm = null;
            this.Show();
        }

        private void logaritImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Logarit frm = new Logarit();
            frm.ShowDialog();
            frm = null;
            this.Show();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {

        }

        private void hamMuImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            HamMu frm = new HamMu();
            frm.ShowDialog();
            frm = null;
            this.Show();
        }

        private void intensityLevelSlicingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            InTensity frm = new InTensity();
            frm.ShowDialog();
            frm = null;
            this.Show();


        }

        private void imageAveragingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            ImageAveraging frm = new ImageAveraging();
            frm.ShowDialog();
            frm = null;
            this.Show();
        }

        private void histogramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Histogram frm = new Histogram();
            frm.ShowDialog();
            frm = null;
            this.Show();
        }

        private void lọcTrungBìnhMàuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            LocTrungBinh frm = new LocTrungBinh();
            frm.ShowDialog();
            frm = null;
            this.Show();
        }

        private void minMaxFilterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            MinMax frm = new MinMax();
            frm.ShowDialog();
            frm = null;
            this.Show();
        }
    }
}
