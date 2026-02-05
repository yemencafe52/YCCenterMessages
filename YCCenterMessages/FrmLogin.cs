namespace YCCenterMessages
{
    using System;
    using System.Windows.Forms;
    public partial class FrmLogin : Form
    {
        private bool success;
       
        public bool Success => success;

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }


        public FrmLogin()
        {
            InitializeComponent();
            this.Text = Config.GetDNS();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(new CUserService().Login(textBox1.Text, textBox2.Text))
            {
                this.success = true;
            }
            this.Close();
        }
    }
}
