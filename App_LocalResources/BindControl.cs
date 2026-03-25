using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace ERPTrust
{
    public class BindControl
    {
        public static void DropDownList(DataTable dt, DropDownList dropDownList, string DataTextField, string DataValueField, bool SelectOption)
        {
            dropDownList.DataSource = dt; DropDownList(dropDownList, DataTextField, DataValueField, SelectOption);
        }

        public static void DropDownList(string query, DropDownList dropDownList, string DataTextField, string DataValueField, bool SelectOption, string connectionString = null)
        {
            Server server;
            if (string.IsNullOrEmpty(connectionString))
                server = new Server();
            else
                server = new Server(connectionString);

            DataTable data = new DataTable();
            server.Fill(data, query, CommandType.Text);
            dropDownList.DataSource = data; DropDownList(dropDownList, DataTextField, DataValueField, SelectOption);
        }

        public static void DropDownList(DropDownList dropDownList, string Sp_Name, string DataTextField, string DataValueField, bool SelectOption, Dictionary<string, object> param)
        {
            Server server = new Server();
            DataTable data = new DataTable();
            server.Fill(data, Sp_Name, CommandType.StoredProcedure, param);
            dropDownList.DataSource = data; DropDownList(dropDownList, DataTextField, DataValueField, SelectOption);
        }

        public static void DropDownList(DataSet ds, DropDownList dropDownList, string DataTextField, string DataValueField, bool SelectOption)
        {
            dropDownList.DataSource = ds; DropDownList(dropDownList, DataTextField, DataValueField, SelectOption);
        }

        private static void DropDownList(DropDownList dropDownList, string DataTextField, string DataValueField, bool SelectOption)
        {
            dropDownList.DataTextField = DataTextField;
            dropDownList.DataValueField = DataValueField;
            dropDownList.DataBind();
            if (SelectOption)
                dropDownList.Items.Insert(0, new ListItem() { Text = "--Select--", Value = "-1" });
        }

        public static void CheckBoxList(string query, CheckBoxList checkBoxList, string DataTextField, string DataValueField, string connectionString = null)
        {
            Server server;
            if (string.IsNullOrEmpty(connectionString))
                server = new Server();
            else
                server = new Server(connectionString);
            DataTable data = new DataTable();
            server.Fill(data, query, CommandType.Text);
            checkBoxList.DataSource = data; CheckBoxList(checkBoxList, DataTextField, DataValueField);
        }

        public static void CheckBoxList(CheckBoxList checkBoxList, string Sp_Name, string DataTextField, string DataValueField, Dictionary<string, object> param)
        {
            Server server = new Server();
            DataTable data = new DataTable();
            server.Fill(data, Sp_Name, CommandType.StoredProcedure, param);
            checkBoxList.DataSource = data; CheckBoxList(checkBoxList, DataTextField, DataValueField);
        }

        public static void CheckBoxList(DataTable dt, CheckBoxList checkBoxList, string DataTextField, string DataValueField)
        {
            checkBoxList.DataSource = dt; CheckBoxList(checkBoxList, DataTextField, DataValueField);
        }

        public static void CheckBoxList(DataSet ds, CheckBoxList checkBoxList, string DataTextField, string DataValueField)
        {
            checkBoxList.DataSource = ds; CheckBoxList(checkBoxList, DataTextField, DataValueField);
        }

        private static void CheckBoxList(CheckBoxList checkBoxList, string DataTextField, string DataValueField)
        {
            checkBoxList.DataTextField = DataTextField;
            checkBoxList.DataValueField = DataValueField;
            checkBoxList.DataBind();
        }

        public static void RadioButtonList(string query, RadioButtonList radioButtonList, string DataTextField, string DataValueField)
        {
            Server server = new Server();
            DataTable data = new DataTable();
            server.Fill(data, query, CommandType.Text);
            radioButtonList.DataSource = data; RadioButtonList(radioButtonList, DataTextField, DataValueField);
        }

        public static void RadioButtonList(DataTable dt, RadioButtonList radioButtonList, string DataTextField, string DataValueField)
        {
            radioButtonList.DataSource = dt; RadioButtonList(radioButtonList, DataTextField, DataValueField);
        }

        public static void RadioButtonList(DataSet ds, RadioButtonList radioButtonList, string DataTextField, string DataValueField)
        {
            radioButtonList.DataSource = ds; RadioButtonList(radioButtonList, DataTextField, DataValueField);
        }

        private static void RadioButtonList(RadioButtonList radioButtonList, string DataTextField, string DataValueField)
        {
            radioButtonList.DataTextField = DataTextField;
            radioButtonList.DataValueField = DataValueField;
            radioButtonList.DataBind();
        }

        public static void GridView(GridView gridView, String SP_Name, Dictionary<string, object> param)
        {
            Server server = new Server();
            DataSet ds = new DataSet();
            server.Fill(ds, SP_Name, CommandType.StoredProcedure, param);
            gridView.DataSource = ds; gridView.DataBind();
        }
        public static void GridView(GridView gv, string query, Dictionary<string, object> param, string conn)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    foreach (var p in param)
                    {
                        cmd.Parameters.AddWithValue(p.Key, p.Value);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gv.DataSource = dt;
                    gv.DataBind();
                }
            }
        }
        public static void GridView(GridView gridView, String query, string connectionString = null)
        {
            Server server;
            if (string.IsNullOrEmpty(connectionString))
                server = new Server();
            else
                server = new Server(connectionString);
            DataSet ds = new DataSet();
            server.Fill(ds, query, CommandType.Text);
            gridView.DataSource = ds; gridView.DataBind();
        }

        public static void GridView(DataTable dt, GridView gridView)
        {
            gridView.DataSource = dt; gridView.DataBind();
        }

        public static void GridView(DataSet ds, GridView gridView)
        {
            gridView.DataSource = ds; gridView.DataBind();
        }
    }
}
