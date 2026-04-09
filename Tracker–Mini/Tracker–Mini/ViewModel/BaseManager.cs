using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    /// <summary>
    /// Base class for all database manager classes.
    /// Provides shared logic for database access, connection handling,
    /// and CRUD operation structure.
    /// </summary>
    public abstract class BaseManager
    {
        /// <summary>
        /// Shared connection string used across all manager instances.
        /// Initialized once for the entire application.
        /// </summary>
        protected static string connectionString;

        /// <summary>
        /// SQL connection object used to communicate with the database.
        /// </summary>
        protected SqlConnection connection;

        /// <summary>
        /// SQL command used to execute queries and stored procedures.
        /// </summary>
        protected SqlCommand command;

        /// <summary>
        /// SQL data reader used for reading query results.
        /// </summary>
        protected SqlDataReader reader;

        /// <summary>
        /// Creates a new empty entity of the given model type.
        /// Must be implemented by derived classes.
        /// </summary>
        /// <returns>A new BaseEntity instance.</returns>
        protected abstract BaseEntity NewEntity();

        /// <summary>
        /// Maps reader values from the database row into a model entity.
        /// Must be implemented by derived classes.
        /// </summary>
        /// <param name="baseEntity">An empty entity to populate.</param>
        /// <returns>A populated BaseEntity instance.</returns>
        protected abstract BaseEntity CreateModel(BaseEntity baseEntity);

        /// <summary>
        /// Updates an existing entity in the database.
        /// Must be implemented by derived classes.
        /// </summary>
        public abstract int Update(BaseEntity baseEntity);

        /// <summary>
        /// Deletes an existing entity from the database.
        /// Must be implemented by derived classes.
        /// </summary>
        public abstract int Delete(BaseEntity baseEntity);

        /// <summary>
        /// Inserts a new entity into the database.
        /// Must be implemented by derived classes.
        /// </summary>
        public abstract int Insert(BaseEntity baseEntity);

        /// <summary>
        /// Initializes the database connection, command,
        /// and ensures the connection string is created only once.
        /// </summary>
        public BaseManager()
        {
            if (connectionString == null)
            {
                connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + Path() +
                                   @"\DB_M.mdf;Integrated Security=True";
            }

            connection = new SqlConnection(connectionString);
            command = new SqlCommand();
            command.Connection = connection;
        }

        /// <summary>
        /// Executes a SELECT query and returns a list of BaseEntity objects.
        /// This method handles opening/closing the connection,
        /// reading all rows, mapping them via CreateModel, and returning the result.
        /// </summary>
        /// <returns>A list of populated BaseEntity objects.</returns>
        public List<BaseEntity> ExecuteCommand()
        {
            List<BaseEntity> list = new List<BaseEntity>();

            try
            {
                connection.Open();
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    BaseEntity entity = NewEntity();
                    list.Add(CreateModel(entity));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
            finally
            {
                if (reader != null)
                    reader.Close();

                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            return list;
        }

        /// <summary>
        /// Builds the correct file path to the database file (DB_M.mdf)
        /// by navigating up 3 directory levels and switching to ViewModel folder.
        /// </summary>
        /// <returns>A valid path to the ViewModel folder containing the database file.</returns>
        private static string Path()
        {
            string s = Environment.CurrentDirectory;
            string[] sub = s.Split('\\');

            int index = sub.Length - 3;
            sub[index] = "ViewModel";

            Array.Resize(ref sub, index + 1);

            s = String.Join("\\", sub);
            return s;
        }

        /// <summary>
        /// Executes INSERT, UPDATE, or DELETE SQL commands (non-query).
        /// Returns the number of affected rows.
        /// Handles opening/closing of the connection automatically.
        /// </summary>
        /// <returns>Number of affected rows.</returns>
        public int ExecuteNonQuery()
        {
            int records = 0;

            try
            {
                connection.Open();
                records = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    ex.Message + "\n" + command.CommandText);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            return records;
        }
    }

}
