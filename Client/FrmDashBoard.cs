using System;
using System.Windows.Forms;

namespace YCClientMessages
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
                    case "1":
                        {
                            FrmChat frmChat = new FrmChat(152);
                            frmChat.ShowDialog();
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
