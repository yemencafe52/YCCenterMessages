using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace YCCenterMessages
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            PrintInfo();
            this.toolStripComboBox1.SelectedIndex = 0;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void PrintInfo()
        {
            this.listView1.Items.Clear();

            List<ListViewItem> listViewItem = new List<ListViewItem>();
            /*********************************************************/
            List<CMessagesCount> v2 = new List<CMessagesCount>();
            if (new CMessageService().GetMessageCount(out v2))
            {
                foreach (var item in v2)
                {
                    ListViewItem v = new ListViewItem(item.UserNumber.ToString());
                    v.SubItems.Add(item.Count.ToString());
                    listViewItem.Add(v);
                }

                this.listView1.Items.AddRange(listViewItem.ToArray());
                this.toolStripStatusLabel2.Text = listViewItem.Count.ToString();
            }
        }
        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (this.listView1.SelectedItems.Count > 0)
            {
                int number = int.Parse(this.listView1.SelectedItems[0].Text);
                //FrmChat frmChat = new FrmChat(number);
                //frmChat.Show();
                FrmMessages frmMessages = new FrmMessages(number);
                frmMessages.Show();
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

        private void PrintUnReadInfo()
        {
            this.listView1.Items.Clear();

            List<ListViewItem> listViewItem = new List<ListViewItem>();
            /*********************************************************/
            List<CMessagesCount> v2 = new List<CMessagesCount>();
            if (new CMessageService().GetUnReadMessageCount(out v2))
            {
                foreach (var item in v2)
                {
                    ListViewItem v = new ListViewItem(item.UserNumber.ToString());
                    v.SubItems.Add(item.Count.ToString());
                    listViewItem.Add(v);
                }

                this.listView1.Items.AddRange(listViewItem.ToArray());
                this.toolStripStatusLabel2.Text = listViewItem.Count.ToString();
            }
        }
        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            PrintUnReadInfo();
        }

      

        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (toolStripComboBox1.SelectedIndex)
            {
                case 0:
                    {
                        PrintUnReadInfo();
                    }
                    break;


                case 1:
                    {
                        PrintInfo();
                    }
                    break;


            }
        }
    }
}
