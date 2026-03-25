using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ERPTrust
{
    public class Server:IDisposable
    {
        SqlConnection connection;
        SqlCommand command;
        SqlDataReader _dataReader;
        SqlDataAdapter dataAdapter;

        public Server(string connectionString)
        {
            this.connection = new SqlConnection(connectionString);
            this.command = new SqlCommand();
            this.command.Connection = this.connection;
            this.dataAdapter = new SqlDataAdapter(this.command);
        }

        public Server()
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
            this.connection = new SqlConnection(connectionString);
            this.command = new SqlCommand();
            this.command.Connection = this.connection;
            this.dataAdapter = new SqlDataAdapter(this.command);
        }

        public void Dispose()
        {
            this.closeConnection(); this.dataAdapter.Dispose(); this.command.Dispose(); this.connection.Dispose();
        }

        public void ChangeDatabase(string dbName)
        {
            this.openConnection();
            this.connection.ChangeDatabase(dbName);
        }

        public SqlParameterCollection Parameters
        {
            get { return this.command.Parameters; }
        }

        public SqlDataReader DataReader
        {
            get { return this._dataReader; }
        }

        public object ExecuteScalar(string query,CommandType commandType,Dictionary<string,object> inParameters=null)
        {
            object result = null;
            try
            {
                this.setCommand(query, commandType, inParameters);
                this.openConnection();
                result = this.command.ExecuteScalar();
            }
            catch (Exception er)
            { throw er; }
            finally
            { this.closeConnection(); }

            return result;
        }

        public int ExecuteNonQuery(string query, CommandType commandType, Dictionary<string, object> inParameters = null)
        {
            int result = 0;
            try
            {
                this.setCommand(query, commandType, inParameters);
                this.openConnection();
                result = this.command.ExecuteNonQuery();
            }
            catch (Exception er)
            { throw er; }
            finally
            { this.closeConnection(); }

            return result;
        }

        public void ExecuteReader(string query, CommandType commandType, Dictionary<string, object> inParameters = null)
        {
            try
            {
                this.setCommand(query, commandType, inParameters);
                this.openConnection();
                this._dataReader = this.command.ExecuteReader();
            }
            catch (Exception er)
            {
                this.closeConnection();
                throw er;
            }
            finally
            {  }
        }

        public void closeDataReader()
        {
            try
            { this._dataReader.Close(); }
            catch(Exception er)
            { }
            this.closeConnection();
        }

        public void Fill(DataTable dataTables,string query, CommandType commandType, Dictionary<string, object> inParameters = null)
        {
            try
            {
                this.setCommand(query, commandType, inParameters);
                this.openConnection();
                this.dataAdapter.Fill(dataTables);
            }
            catch(Exception er)
            { throw er; }
            finally
            { this.closeConnection(); }
        }

        public void Fill(DataSet dataSet, string query, CommandType commandType, Dictionary<string, object> inParameters = null)
        {
            try
            {
                this.setCommand(query, commandType, inParameters);
                this.openConnection();
                this.dataAdapter.Fill(dataSet);
            }
            catch (Exception er)
            { throw er; }
            finally
            { this.closeConnection(); }
        }

        public void Fill(DataSet dataSet,string srcTable, string query, CommandType commandType, Dictionary<string, object> inParameters = null)
        {
            try
            {
                this.setCommand(query, commandType, inParameters);
                this.openConnection();
                this.dataAdapter.Fill(dataSet, srcTable);
            }
            catch (Exception er)
            { throw er; }
            finally
            { this.closeConnection(); }
        }

        public DataRow DataRow(string query, CommandType commandType, Dictionary<string, object> inParameters = null)
        {
            DataRow row = null;
            DataSet ds = new DataSet();
            this.Fill(ds, query, commandType, inParameters);
            if (ds.Tables.Count > 0 ? ds.Tables[0].Rows.Count > 0 : false)
                row = ds.Tables[0].Rows[0];
            else
                row = null;
            return row;
        }

        private void setCommand(string query, CommandType commandType, Dictionary<string, object> inParameters)
        {
            this.command.CommandText = query;
            this.command.CommandType = commandType;

            if(inParameters!=null)
            {
                foreach(string key in inParameters.Keys)
                {
                    if (!this.command.Parameters.Contains(key))
                        this.command.Parameters.AddWithValue(key,inParameters[key]);
                }
            }
        }

        private void openConnection()
        {
            if (this.connection.State == ConnectionState.Closed)
                this.connection.Open();
        }

        private void closeConnection()
        {
            if (this.connection.State == ConnectionState.Open)
                this.connection.Close();
        }
    }
}