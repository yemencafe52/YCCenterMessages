namespace YCCenterMessages
{
    using System;
    using System.Collections.Generic;
    using System.Windows.Forms;
    public partial class FrmUserList : Form
    {
        public FrmUserList()
        {
            InitializeComponent();
            Print();

            this.toolStripButton2.Enabled = false;
            this.toolStripTextBox1.Enabled = false;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Print()
        {
            this.listView1.Items.Clear();

            List<ListViewItem> listViewItem = new List<ListViewItem>();
            /*********************************************************/
            List<CUserInfo> v2 = new List<CUserInfo>();
            if (new CUserService().ReadALL(out v2))
            {
                foreach (var item in v2)
                {
                    ListViewItem v = new ListViewItem(item.UserNumber.ToString());
                    v.SubItems.Add(item.UserName);
                    listViewItem.Add(v);
                }

                this.listView1.Items.AddRange(listViewItem.ToArray());
                this.toolStripStatusLabel2.Text = listViewItem.Count.ToString();
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (this.listView1.SelectedItems.Count > 0)
            {
                int number = int.Parse(this.listView1.SelectedItems[0].Text);
                FrmMessages frmMessages = new FrmMessages(number);
                frmMessages.Show();
            }
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            toolStripButton1.PerformClick();
        }
    }
}
