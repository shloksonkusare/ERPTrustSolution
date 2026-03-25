using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace ERPTrust
{
    /// <summary>
    /// Summary description for WebService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    [System.Web.Script.Services.ScriptService]
    public class WebService : System.Web.Services.WebService
    {

        [WebMethod]
        public List<string> SearchName(string prefixText, int count, string contextKey)
        {
            List<string> name = new List<string>();
            if (!string.IsNullOrEmpty(contextKey))
            {
                using (Server server = new Server())
                {
                    server.Parameters.Clear();
                    server.Parameters.AddWithValue("@CollegeId", contextKey.Split(',')[0]);
                    server.Parameters.AddWithValue("@StudAcadYear", contextKey.Split(',')[1]);
                    server.Parameters.AddWithValue("@prefixText", prefixText);
                    server.ExecuteReader("Sp_StudName", CommandType.StoredProcedure);
                    if (server.DataReader.HasRows)
                    {
                        while (server.DataReader.Read())
                        {
                            name.Add(server.DataReader["StudName"].ToString());
                        }
                    }
                    server.closeDataReader();
                }
            }            
            return name;
        }
    }
}
