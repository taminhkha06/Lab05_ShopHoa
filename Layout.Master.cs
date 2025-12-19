using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Lab05
{
    public partial class Layout : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HighlightActiveLink();
            }
        }

        private void HighlightActiveLink()
        {
            var path = Page.AppRelativeVirtualPath.ToLowerInvariant();

            if (path.Contains("xemhoa.aspx"))
            {
                SetActive(lnkXemHoa);
            }
            else if (path.Contains("tracuu.aspx"))
            {
                SetActive(lnkTraCuu);
            }
            else if (path.Contains("themhoa.aspx"))
            {
                SetActive(lnkThemHoa);
            }
        }

        private static void SetActive(HyperLink link)
        {
            if (link == null)
            {
                return;
            }

            link.CssClass = $"{link.CssClass} active".Trim();
        }
    }
}