using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERPTrust.UserControls
{
    public partial class PopUp : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public string Heading
        {
            set
            {
                lblHeading.Text = value;
            }
        }

        public string Message
        {
            set
            {
                lblMessage.Text = value;
            }
        }

        public string HeadingCssClass
        {
            set
            {
                lblHeading.CssClass = value;
            }
        }

        public string lblMessageCssClass
        {
            set
            {
                lblMessage.CssClass = value;
            }
        }

        public string ButtonOKCssClass
        {
            set
            {
                btnOk.CssClass = value;
            }
        }

        public void Show()
        {
            PopUpScreen.Show();
        }

        public void Hide()
        {
            PopUpScreen.Hide();
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            PopUpScreen.Hide();
        }
    }
}