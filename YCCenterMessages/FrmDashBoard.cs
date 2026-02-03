using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YCCenterMessages
{
    public partial class FrmDashBoard : Form
    {
        public FrmDashBoard()
        {
            InitializeComponent();
        }

        private void treeView1_DoubleClick(object sender, EventArgs e)
        {
            TreeNode treeNode = this.treeView1.SelectedNode;
            if (!(treeNode is null))
            {
                switch (treeNode.Tag)
                {
                    case "0":
                        {
                            FrmUserList frmUserList = new FrmUserList();
                            frmUserList.Show();
                        }
                        break;

                    case "1":
                        {
                            FrmMain frmMain = new FrmMain();
                            frmMain.ShowDialog();
                        }
                        break;
                }
            }

        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAboutBox frmAboutBox = new FrmAboutBox();
            frmAboutBox.ShowDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
