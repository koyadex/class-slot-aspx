using System;
using System.Web.UI;

namespace ClassSlot
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MaND"] != null && Session["VaiTro"] != null)
            {
                Response.Redirect("~/Dashboard.aspx", true);
            }
            else
            {
                Response.Redirect("~/Login.aspx", true);
            }
        }
    }
}
