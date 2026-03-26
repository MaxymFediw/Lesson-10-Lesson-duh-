using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lesson_10_Lesson__duh_
{
    public partial class FormAddResources : Form
    {
        public FormAddResources()
        {
            InitializeComponent();
        }

        private void imgMario_Click(object sender, EventArgs e)
        {
            imgMario.Image = Properties.Resources.unnamed__1_;
        }
    }
}
