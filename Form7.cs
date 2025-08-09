using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GithubDEvelopedCode
{
    public partial class Form7 : Form
    {
        private bool drawLine = false;

        public Form7()
        {
            InitializeComponent();
            this.Paint += Form7_Paint;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            drawLine = true;
            this.Invalidate(); // Triggers the Paint event
        }

        private void Form7_Paint(object sender, PaintEventArgs e)
        {
            if (drawLine)
            {
                e.Graphics.DrawLine(Pens.Black, 0, 300, 300, 0);
                e.Graphics.DrawCurve(Pens.Black, new Point[]
                {
                    new Point(0, 300),
                    new Point(100, 200),
                    new Point(200, 100),
                    new Point(300, 0)
                });
            }
        }
    }
}
