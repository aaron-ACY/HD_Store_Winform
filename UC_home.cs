using System;
using System.Collections;
using System.Windows.Forms;
using System.Drawing;


namespace shoplo
{
    public partial class UC_home : UserControl
    {
        public UC_home()
        {
            InitializeComponent();
        }

        public void SetGreeting(string role)
        {
            lblGreeting.Text = $"Wellcome, {role}";
            lblGreeting.Left = (this.Width - lblGreeting.Width) / 2;
            lblGreeting.Top = (this.Height - lblGreeting.Height) / 2;
        }

        private void UC_home_Resize(object sender, EventArgs e)
        {
            lblGreeting.Left = (this.Width - lblGreeting.Width) / 2;
            lblGreeting.Top = (this.Height - lblGreeting.Height) / 2;
        }
    }
}
