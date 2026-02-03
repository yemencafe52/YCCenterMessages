using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace YCCenterMessages
{
    public partial class FrmMessages : Form
    {
        private readonly int userNumber;
        public FrmMessages(int userNumber)
        {
            InitializeComponent();
            this.userNumber = userNumber;
            this.Text = "رسائل المستخدم@" + userNumber;
            PrintMessage();
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void PrintUnReadInfo()
        {
            this.listView1.Items.Clear();
            /****************************/
            List<CMessageInfo> v2 = new List<CMessageInfo>();
            if (new CMessageService().ReadUnRead(this.userNumber,0,out v2))
            {
                foreach (var item in v2)
                {
                    DisplayMSG(item.FromUserNumber,item.Msg, item.MsgDate,item.MsgId,item.IsRead);
                    //if (!(item.IsRead))
                    //{
                    //    new CMessageService().MarkAsRead(item.MsgId);
                    //}
                }
            }
        }

        private void PrintMessage()
        {
            this.listView1.Items.Clear();
            /****************************/
            List<CMessageInfo> v2 = new List<CMessageInfo>();
            if (new CMessageService().ReadALL(this.userNumber, 0, out v2))
            {
                foreach (var item in v2)
                {
                    DisplayMSG(item.FromUserNumber, item.Msg, item.MsgDate, item.MsgId,item.IsRead);
                    //if (!(item.IsRead))
                    //{
                    //    new CMessageService().MarkAsRead(item.MsgId);
                    //}
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox2.Text))
            {
                textBox2.Focus();
                return;
            }

            int msgID = 0;
            if (new CMessageService().New(new CMessageInfo(msgID, 0, this.userNumber, textBox2.Text, DateTime.Now, true), out msgID))
            {
                DisplayMSG(0,textBox2.Text, DateTime.Now,msgID,true);
                textBox2.Clear();
            }
        }

        private void DisplayMSG(int userNumber,string txt, DateTime dt, int id,bool isRead = false)
        {
            ListViewItem v = new ListViewItem($"{CHelper.GetUserName(userNumber)}@" + dt.ToString("yyyy-MM-dd hh:mm:ss") .ToString());
            v.SubItems.Add(txt);
            /**********************************/
            v.Tag = id;

            if (isRead)
            {
                v.SubItems.Add("نعم");
            }
            else
            {
                v.SubItems.Add("لا");
            }

            /*********/
            this.listView1.Items.Add(v);
            this.listView1.EnsureVisible(this.listView1.Items.Count - 1);

            this.toolStripStatusLabel2.Text = this.listView1.Items.Count.ToString();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            for (int i = this.listView1.Items.Count-1; i >= 0 ; i--)
            {
                if (listView1.Items[i].Checked)
                {
                    int msgID = int.Parse(listView1.Items[i].Tag.ToString());
                    if (new CMessageService().Delete(msgID))
                    {
                        this.listView1.Items.RemoveAt(i);
                        this.toolStripStatusLabel2.Text = this.listView1.Items.Count.ToString();
                    }
                }
            }
        }

     

        private void selectALLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for(int i = 0; i < this.listView1.Items.Count; i++)
            {
                this.listView1.Items[i].Checked = true;
            }
        }

        private void listView1_MouseClick(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right)
            {
                contextMenuStrip1.Show();
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                button1.PerformClick();
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < this.listView1.Items.Count; i++)
            {
                if ((this.listView1.Items[i].Checked))
                {
                    if(new CMessageService().MarkAsRead(Convert.ToInt32(listView1.Items[i].Tag)))
                    {
                        listView1.Items[i].SubItems[2].Text = "نعم";
                    }
                }
            }
        }
    }
}
