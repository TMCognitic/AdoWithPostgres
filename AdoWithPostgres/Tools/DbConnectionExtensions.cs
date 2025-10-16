//using System.Data;
//using System.Data.Common;
//using System.Reflection;

//namespace AdoWithPostgres.Tools
//{
//    public static class DbConnectionExtensions
//    {
//        public static int ExecuteNonQuery(this DbConnection connection, string query, bool isStoredProcedure = false, object? parameters = null)
//        {
//            ArgumentNullException.ThrowIfNull(connection);

//            using (DbCommand command = CreateCommand(connection, query, isStoredProcedure, parameters))
//            {
//                return command.ExecuteNonQuery();
//            }
//        }

//        private static DbCommand CreateCommand(DbConnection connection, string query, bool isStoredProcedure, object? parameters)
//        {
//            EnsureValidConnection(connection);

//            DbCommand command = connection.CreateCommand();
//            command.CommandText = query;

//            if(isStoredProcedure)
//                command.CommandType = CommandType.StoredProcedure;

//            if(parameters is not null)
//            {
//                Type type = parameters.GetType();

//                foreach(PropertyInfo property in type.GetProperties().Where(p => p.CanRead))
//                {
//                    DbParameter dbParameter = command.CreateParameter();
//                    dbParameter.ParameterName = property.Name;
//                    dbParameter.Value = property.GetValue(parameters, null) ?? DBNull.Value;
//                    command.Parameters.Add(dbParameter);
//                }
//            }

//            return command;
//        }

//        private static void EnsureValidConnection(DbConnection connection)
//        {
//            if (connection.State is ConnectionState.Closed)
//                connection.Open();

//            if(connection.State is not ConnectionState.Open)
//            {
//                throw new InvalidOperationException("La connexion doit être ouverte");
//            }
//        }
//    }
//}
