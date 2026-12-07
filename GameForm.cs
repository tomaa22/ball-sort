using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameBalls
{
    public partial class GameForm : Form
    {
        private TableLayoutPanel[] tables;
        
        private int firstClick = -1;
        public GameForm()
        {
            InitializeComponent();
            tables = new TableLayoutPanel[] { table1, table2, table3, table4 };

        }

        private void GameForm_Load(object sender, EventArgs e)
        {

        }

        private void table1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
