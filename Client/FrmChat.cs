using System;
using System.Collections.Generic;
using System.Drawing;

using System.Windows.Forms;

namespace YCClientMessages
{
    public partial class FrmChat : Form
    {
		private readonly int userNumnber;
        public FrmChat(int userNumbert)
        {
            InitializeComponent();
			this.userNumnber = userNumbert;
			this.Text = "رسائل المستخدم@" + userNumbert;
			PrintMessages();
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if(keyData == Keys.Escape)
			{
				this.Close();
			}

			return base.ProcessCmdKey(ref msg, keyData);
		}
		private void button1_Click(object sender, EventArgs e)
        {
			if (string.IsNullOrEmpty(textBox2.Text)){
				textBox2.Focus();
				return;
			}

			int msgID = 0;
			new CMessageService().New(new CMessageInfo(msgID, this.userNumnber,0, textBox2.Text, DateTime.Now, false),out msgID);
			DisplayMSG(this.userNumnber.ToString(), textBox2.Text, DateTime.Now);
			textBox2.Clear();

		}

		private void PrintMessages()
		{
			List<CMessageInfo> msg = new List<CMessageInfo>();
			new CMessageService().ReadALL(this.userNumnber, 0,out msg);
			/*************************************************************/
			foreach (var item in msg)
			{
				DisplayMSG(item.FromUserNumber.ToString(), item.Msg, item.MsgDate,this.userNumnber);
			}
		}

		private void DisplayMSG(string name, string txt, DateTime dt, int id = 0)
		{
			this.richTextBox1.AppendText(CHelper.GetUserName(name) + " ");
			int length = this.richTextBox1.Text.Length;
			this.richTextBox1.AppendText(" : \r\n\r\n" + txt + "\r\n\r\n");
			this.richTextBox1.SelectionStart = length;
			this.richTextBox1.SelectionLength = this.richTextBox1.Text.Length;
			
			if (name == "0")
			{
				this.richTextBox1.SelectionColor = Color.DarkGreen;
			}
			else
			{
				this.richTextBox1.SelectionColor = Color.DarkBlue;
			}

			this.richTextBox1.SelectionLength = this.richTextBox1.Text.Length;
			this.richTextBox1.ScrollToCaret();
			this.richTextBox1.Select(0, length);
			this.richTextBox1.SelectionStart = this.richTextBox1.Text.Length;
			this.richTextBox1.ScrollToCaret();
		}


		private void textBox2_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				button1.PerformClick();
			}
		}
		
	}
}
