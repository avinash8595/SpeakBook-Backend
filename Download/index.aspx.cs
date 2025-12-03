using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace SpeakBook.Download
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Server path of the APK file
            string filePath = Server.MapPath("app-debug.apk"); // Actual file name on server

            if (File.Exists(filePath))
            {
                Response.Clear();
                Response.ContentType = "application/vnd.android.package-archive";
                Response.AppendHeader("Content-Disposition", "attachment; filename=Speakbook.apk"); // 👈 Custom name
                Response.TransmitFile(filePath);
                Response.End();
            }
            else
            {
                Response.Write("APK file not found.");
            }
        }

    }
}