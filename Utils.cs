using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Data;
using System.Data.OleDb;
// using MySql.Data.MySqlClient;
using System.Data.SqlClient;
using System.Linq;

namespace Utils
{
    
    /// <summary>
    /// Class to read from INI files. Based loosely on the Delphi class of the same name.
    /// </summary>
 
    public class IniFile
    {
        private string fileName;

        /// <summary>
        /// Creates a new <see cref="IniFile"/> instance.
        /// </summary>
        /// <param name="fileName">Name of the INI file.</param>
        public IniFile(string fileName)
        {
            if (!File.Exists(fileName))
            {
                throw new FileNotFoundException(fileName + " noexiste", fileName);
            }
            this.fileName = fileName;
        }

        // native methods
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section,
          string key, string def, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32")]
        private static extern int GetPrivateProfileSection(string section, IntPtr lpReturnedString,
          int nSize, string lpFileName);

        /// <summary>
        /// Reads a string value from the INI file.
        /// </summary>
        /// <param name="section">Section to read.</param>
        /// <param name="key">Key to read.</param>
        public string ReadString(string section, string key)
        {
            const int bufferSize = 255;
            StringBuilder temp = new StringBuilder(bufferSize);
            GetPrivateProfileString(section, key, "", temp, bufferSize, fileName);
            return temp.ToString();
        }

        /// <summary>
        /// Reads a whole section of the INI file.
        /// </summary>
        /// <param name="section">Section to read.</param>
        public string[] ReadSection(string section)
        {
            const int bufferSize = 2048;

            StringBuilder returnedString = new StringBuilder();

            IntPtr pReturnedString = Marshal.AllocCoTaskMem(bufferSize);
            try
            {
                int bytesReturned = GetPrivateProfileSection(section, pReturnedString, bufferSize, fileName);

                //bytesReturned -1 to remove trailing \0
                for (int i = 0; i < bytesReturned - 1; i++)
                    returnedString.Append((char)Marshal.ReadByte(new IntPtr((uint)pReturnedString + (uint)i)));
            }
            finally
            {
                Marshal.FreeCoTaskMem(pReturnedString);
            }

            string sectionData = returnedString.ToString();
            return sectionData.Split('\0');
        }
    }

    // Class to create connections, save and read data from/to MySQL
    public class dataAccess
    {
        private string dbTable;

        public dataAccess(string dbTable)
        {
            this.dbTable = dbTable;
        }

        // Abrir Database y regresar MySqlConnector (original con detalles de conexion)
        //public DataSet QryMySqlDatabase(string dsn, string server, string port, string dbName, string dbQuery)
        //{
        //    String connString0 = "server=" + server + ";port=" + port + ";database=" + dbName + ";uid=sysadm;pwd=sysadm";
        //    MySqlConnection conn0 = new MySqlConnection(connString0);
        //    connString0 = dbQuery;
        //    int idxOne = connString0.IndexOf('#');
        //    int idxTwo = connString0.LastIndexOf('#');
        //    // Para invertir la fecha formato access (mm/dd/YYYY) a MySQL (YYYY/mm/dd)
        //    if (idxOne != -1 || idxTwo != -1)
        //    {
        //        String tmpFecha = connString0.Substring(idxOne + 1, idxTwo - idxOne - 1);
        //        tmpFecha = tmpFecha.Substring(6, 4) + "/" + tmpFecha.Substring(0, 2) + "/" + tmpFecha.Substring(3, 2);
        //        connString0 = connString0.Substring(0, idxOne) + "'" + tmpFecha + "'" + connString0.Substring(idxTwo + 1);
        //        //connString0 = connString0.Replace("#", "'");
        //    }
        //    MySqlCommand cmd0 = new MySqlCommand(connString0, conn0);
        //    cmd0.CommandTimeout = 240;
        //    MySqlDataAdapter oleDa0 = new MySqlDataAdapter(cmd0);
        //    DataSet RGNDataSet = new DataSet(dbTable);
        //    RGNDataSet.EnforceConstraints = false;
        //    oleDa0.FillSchema(RGNDataSet, SchemaType.Source, dbTable);
        //    oleDa0.Fill(RGNDataSet, dbTable);
        //    conn0.Close();
        //    return RGNDataSet;
        //}

        //public DataSet QryMySqlDatabase(string dsn, string dbQuery)
        //{
        //    String connString0 = "database=" + dsn + ";uid=sysadm;pwd=sysadm";
        //    MySqlConnection conn0;
        //    DataSet RGNDataSet;
        //    MySqlCommand cmd0;           
        //    try
        //    {
        //        conn0 = new MySqlConnection(connString0);
        //        connString0 = dbQuery;
        //        int idxOne = connString0.IndexOf('#');
        //        int idxTwo = connString0.LastIndexOf('#');
        //        // Para invertir la fecha formato access (mm/dd/YYYY) a MySQL (YYYY/mm/dd)
        //        if (idxOne != -1 || idxTwo != -1)
        //        {
        //            String tmpFecha = connString0.Substring(idxOne + 1, idxTwo - idxOne - 1);
        //            tmpFecha = tmpFecha.Substring(6, 4) + "/" + tmpFecha.Substring(0, 2) + "/" + tmpFecha.Substring(3, 2);
        //            connString0 = connString0.Substring(0, idxOne) + "'" + tmpFecha + "'" + connString0.Substring(idxTwo + 1);
        //            //connString0 = connString0.Replace("#", "'");
        //        }
        //        cmd0 = new MySqlCommand(connString0, conn0);
        //        MySqlDataAdapter oleDa0 = new MySqlDataAdapter(cmd0);
        //        RGNDataSet = new DataSet(dbTable);
        //        try
        //        {
        //            oleDa0.FillSchema(RGNDataSet, SchemaType.Source, dbTable);
        //        }
        //        catch (NullReferenceException e)
        //        {
        //            Console.WriteLine("{0} Caught exception #1.", e);
        //            conn0.Close();
        //            return null;
        //        }
        //        finally
        //        {
        //            oleDa0.Fill(RGNDataSet, dbTable);
        //        }
        //        conn0.Close();
        //    }
        //    catch (NullReferenceException e)
        //    {
        //        Console.WriteLine("{0} Caught exception #1.", e);
        //        return null;
        //    }
        //  return RGNDataSet;
        //}

        ///*
        // * Se le envia un Query igual al que se uso para llenar su DataSet, la class MySqlCommandBuilder crea las
        // * funciones para UPDATE e INSERT en SQL y cuando se usa oleDa0.Update, si el articulo existe usa UPDATE, sino INSERT
        // * se le debe pasar como primer parametro el DataSet creado con QryMySqlDatabase previamente
        // * Tambien se puede hacer directo con RGNDataSet.AcceptChanges con funciones de VS, pero quise hacerlo de forma manual
        // */
        //public Int16 SaveMySqlDatabase(string dsn, DataSet RGNDataSet, string dbQuery)
        //{
        //    String connString0 = "database=" + dsn + ";uid=sysadm;password=sysadm";
        //    MySqlConnection conn0 = new MySqlConnection(connString0);
        //    MySqlCommand cmd0 = new MySqlCommand(dbQuery, conn0);
        //    MySqlDataAdapter oleDa0 = new MySqlDataAdapter(cmd0);
        //    MySqlCommandBuilder cmdBldr = new MySqlCommandBuilder(oleDa0);
        //    //DataSet RGNDataSet = new DataSet(dbTable);
        //    try
        //    {
        //        oleDa0.InsertCommand = cmdBldr.GetInsertCommand();
        //        oleDa0.Update(RGNDataSet, dbTable);
        //    }
        //    catch (NullReferenceException e)
        //    {
        //            Console.WriteLine("{0} Caught exception #1.", e);
        //            conn0.Close();
        //            return 0;
        //    }
        //    conn0.Close();
        //    return 1;
        //}

        //public Int16 SaveMySqlDatabase(string server, string port, string dbName, DataSet RGNDataSet, string dbQuery)
        //{
        //    String connString0 = "server=" + server + ";port=" + port + ";database=" + dbName + ";uid=sysadm;pwd=sysadm";
        //    MySqlConnection conn0 = new MySqlConnection(connString0);
        //    MySqlCommand cmd0 = new MySqlCommand(dbQuery, conn0);
        //    MySqlDataAdapter oleDa0 = new MySqlDataAdapter(cmd0);
        //    MySqlCommandBuilder cmdBldr = new MySqlCommandBuilder(oleDa0);
        //    //DataSet RGNDataSet = new DataSet(dbTable);
        //    try
        //    {
        //        oleDa0.InsertCommand = cmdBldr.GetInsertCommand();
        //        oleDa0.Update(RGNDataSet, dbTable);
        //    }
        //    catch (NullReferenceException e)
        //    {
        //        Console.WriteLine("{0} Caught exception #1.", e);
        //        conn0.Close();
        //        return 0;
        //    }
        //    conn0.Close();
        //    return 1;
        //} 

        // Abrir Database y regresar MySqlConnector (original con detalles de conexion) parametros con listas
        public DataSet QrySqlDatabase(string server, string dbName, string Security, string dbQuery, string[,] Parametros)
        {
            String connString0 = "server=" + server + ";database=" + dbName + ";" + Security;//";Trusted_Connection=Yes o esto uid=sa;pwd=wmw2011db";
            SqlConnection conn0 = new SqlConnection(connString0);
            connString0 = dbQuery;
            int idxOne = connString0.IndexOf('#');
            int idxTwo = connString0.LastIndexOf('#');
            // Para invertir la fecha formato access (mm/dd/YYYY) a MySQL (YYYY/mm/dd)
            if (idxOne != -1 || idxTwo != -1)
            {
                String tmpFecha = connString0.Substring(idxOne + 1, idxTwo - idxOne - 1);
                tmpFecha = tmpFecha.Substring(6, 4) + "/" + tmpFecha.Substring(0, 2) + "/" + tmpFecha.Substring(3, 2);
                connString0 = connString0.Substring(0, idxOne) + "'" + tmpFecha + "'" + connString0.Substring(idxTwo + 1);
                //connString0 = connString0.Replace("#", "'");
            }
            SqlCommand cmd0 = new SqlCommand(connString0, conn0);
            if (Parametros!=null)
                for (int i = 0; i < Parametros.GetLength(0); i++)
                {
                    cmd0.Parameters.AddWithValue(Parametros[i, 0], Parametros[i, 1]);
                }
            cmd0.CommandTimeout = 240;
            SqlDataAdapter oleDa0 = new SqlDataAdapter(cmd0);
            DataSet RGNDataSet = new DataSet(dbTable);
            RGNDataSet.EnforceConstraints = false;
            oleDa0.FillSchema(RGNDataSet, SchemaType.Source, dbTable);
            oleDa0.Fill(RGNDataSet, dbTable);
            conn0.Close();
            return RGNDataSet;
        }

        public DataSet QrySqlDatabase(string dbCred, string dbQuery, string[,] Parametros)
        {
            String connString0 = dbCred;//";Trusted_Connection=Yes o esto uid=sa;pwd=wmw2011db";
            SqlConnection conn0 = new SqlConnection(connString0);
            connString0 = dbQuery;
            int idxOne = connString0.IndexOf('#');
            int idxTwo = connString0.LastIndexOf('#');
            // Para invertir la fecha formato access (mm/dd/YYYY) a MySQL (YYYY/mm/dd)
            if (idxOne != -1 || idxTwo != -1)
            {
                String tmpFecha = connString0.Substring(idxOne + 1, idxTwo - idxOne - 1);
                tmpFecha = tmpFecha.Substring(6, 4) + "/" + tmpFecha.Substring(0, 2) + "/" + tmpFecha.Substring(3, 2);
                connString0 = connString0.Substring(0, idxOne) + "'" + tmpFecha + "'" + connString0.Substring(idxTwo + 1);
                //connString0 = connString0.Replace("#", "'");
            }
            SqlCommand cmd0 = new SqlCommand(connString0, conn0);
            if (Parametros != null)
                for (int i = 0; i < Parametros.GetLength(0); i++)
                {
                    cmd0.Parameters.AddWithValue(Parametros[i, 0], Parametros[i, 1]);
                }
            cmd0.CommandTimeout = 240;
            SqlDataAdapter oleDa0 = new SqlDataAdapter(cmd0);
            DataSet RGNDataSet = new DataSet(dbTable);
            RGNDataSet.EnforceConstraints = false;
            oleDa0.FillSchema(RGNDataSet, SchemaType.Source, dbTable);
            oleDa0.Fill(RGNDataSet, dbTable);
            conn0.Close();
            return RGNDataSet;
        }

        public DataSet QrySqlDatabase(string dsn, string dbQuery)
        {
            String connString0 = "database=" + dsn + ";uid=rrodriguez;pwd=aymaramf";
            SqlConnection conn0;
            DataSet RGNDataSet;
            SqlCommand cmd0;
            try
            {
                conn0 = new SqlConnection(connString0);
                connString0 = dbQuery;
                int idxOne = connString0.IndexOf('#');
                int idxTwo = connString0.LastIndexOf('#');
                // Para invertir la fecha formato access (mm/dd/YYYY) a MySQL (YYYY/mm/dd)
                if (idxOne != -1 || idxTwo != -1)
                {
                    String tmpFecha = connString0.Substring(idxOne + 1, idxTwo - idxOne - 1);
                    tmpFecha = tmpFecha.Substring(6, 4) + "/" + tmpFecha.Substring(0, 2) + "/" + tmpFecha.Substring(3, 2);
                    connString0 = connString0.Substring(0, idxOne) + "'" + tmpFecha + "'" + connString0.Substring(idxTwo + 1);
                    //connString0 = connString0.Replace("#", "'");
                }
                cmd0 = new SqlCommand(connString0, conn0);
                SqlDataAdapter oleDa0 = new SqlDataAdapter(cmd0);
                RGNDataSet = new DataSet(dbTable);
                try
                {
                    oleDa0.FillSchema(RGNDataSet, SchemaType.Source, dbTable);
                }
                catch (SqlException e)
                {
                    Console.WriteLine("{0} Caught exception #1.", e);
                    conn0.Close();
                    return null;
                }
                finally
                {
                    oleDa0.Fill(RGNDataSet, dbTable);
                }
                conn0.Close();
            }
            catch (SqlException e)
            {
                Console.WriteLine("{0} Caught exception #1.", e);
                return null;
            }
            return RGNDataSet;
        }

        /*
         * Se le envia un Query igual al que se uso para llenar su DataSet, la class MySqlCommandBuilder crea las
         * funciones para UPDATE e INSERT en SQL y cuando se usa oleDa0.Update, si el articulo existe usa UPDATE, sino INSERT
         * se le debe pasar como primer parametro el DataSet creado con QryMySqlDatabase previamente
         * Tambien se puede hacer directo con RGNDataSet.AcceptChanges con funciones de VS, pero quise hacerlo de forma manual
         */
        //public Int16 SaveSqlDatabase(string dsn, DataSet RGNDataSet, string dbQuery)
        //{
        //    String connString0 = "database=" + dsn + ";uid=sysadm;pwd=sysadm";
        //    SqlConnection conn0 = new SqlConnection(connString0);
        //    SqlCommand cmd0 = new SqlCommand(dbQuery, conn0);
        //    SqlDataAdapter oleDa0 = new SqlDataAdapter(cmd0);
        //    SqlCommandBuilder cmdBldr = new SqlCommandBuilder(oleDa0);
        //    //DataSet RGNDataSet = new DataSet(dbTable);
        //    try
        //    {
        //        oleDa0.InsertCommand = cmdBldr.GetInsertCommand();
        //        oleDa0.Update(RGNDataSet, dbTable);
        //    }
        //    catch (SqlException e)
        //    {
        //        Console.WriteLine("{0} Caught exception #1.", e);
        //        conn0.Close();
        //        return 0;
        //    }
        //    conn0.Close();
        //    return 1;
        //}

        public Int16 SaveSqlDatabase(string server, string dbName, string Security, DataSet RGNDataSet, string dbQuery)
        {
            String connString0 = "server=" + server + ";database=" + dbName + ";" + Security; // ";uid=rrodriguez;pwd=aymaramf";
            SqlConnection conn0 = new SqlConnection(connString0);
            SqlCommand cmd0 = new SqlCommand(dbQuery, conn0);
            SqlDataAdapter oleDa0 = new SqlDataAdapter(cmd0);
            SqlCommandBuilder cmdBldr = new SqlCommandBuilder(oleDa0);
            //DataSet RGNDataSet = new DataSet(dbTable);
            try
            {
                //oleDa0.FillSchema(RGNDataSet, SchemaType.Source, Table);
                oleDa0.InsertCommand = cmdBldr.GetInsertCommand();
                oleDa0.Update(RGNDataSet,dbTable);
            }
            catch (SqlException e)
            {
                Console.WriteLine("{0} Caught exception #1.", e);
                conn0.Close();
                return 0;
            }
            conn0.Close();
            return 1;
        }

        // Realizar nonQuery (INSERT, UPDATE, DELETE) en DB (hay que realizar Open antes), devuelve null si ok, cadena error si mal
        public string nonQrySqlDatabase(SqlConnection conn0, string dbQuery, string nameParam1, string dataParam1)
        {
            SqlCommand cmd0 = new SqlCommand(dbQuery, conn0);
            if (nameParam1 != null)
                cmd0.Parameters.AddWithValue(nameParam1, dataParam1);
            cmd0.CommandTimeout = 960;
            try
            {
                cmd0.ExecuteNonQuery();
            }
            catch (SqlException e)
            {
                Console.WriteLine("{0} Caught exception #1.", e);
                return e.ToString();
            }
            return null;
        }

        // Realizar nonQuery (INSERT, UPDATE, DELETE) en DB
        public SqlConnection OpenSqlDatabase(string server, string dbName, string Security)
        {
            String connString0 = "server=" + server + ";database=" + dbName + ";" + Security;//";Trusted_Connection=Yes o esto uid=sa;pwd=wmw2011db";
            SqlConnection conn0 = new SqlConnection(connString0);
            conn0.Open();
            return conn0;
        }

        public SqlConnection OpenSqlDatabase(string dbCred)
        {
            String connString0 = dbCred;
            SqlConnection conn0 = new SqlConnection(connString0);
            conn0.Open();
            return conn0;
        }
    }



}
