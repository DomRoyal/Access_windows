using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Reflection;
using System.Data.Common;
using System.Transactions;

namespace SX.Data
{
    public static class TransactionConnectionManager<T> where T : DbConnection, new()
    {
        [ThreadStatic]
        private static Dictionary<Transaction, Dictionary<string, TransactionConnection>> dicConnection = null;

        public static TransactionConnection CreateDbConnection(string connectionString)
        {
            dicConnection = dicConnection ?? new Dictionary<Transaction, Dictionary<string, TransactionConnection>>();
            TransactionConnection connection = null;
            if (Transaction.Current != null)
            {
                Dictionary<string, TransactionConnection> allConnection = null;
                if (dicConnection.ContainsKey(Transaction.Current))
                {
                    allConnection = dicConnection[Transaction.Current];
                }
                else
                {
                    allConnection = new Dictionary<string, TransactionConnection>();
                    dicConnection.Add(Transaction.Current, allConnection);
                }
                if (allConnection.ContainsKey(connectionString))
                {
                    connection = allConnection[connectionString];
                }
                else
                {
                    connection = new TransactionConnection(new T());
                    connection.Connection.ConnectionString = connectionString;
                    allConnection.Add(connectionString, connection);
                    connection.Connection.Open();
                    Transaction.Current.TransactionCompleted += new TransactionCompletedEventHandler(Current_TransactionCompleted);
                }
            }
            else
            {
                connection = new TransactionConnection(new T());
                connection.Connection.ConnectionString = connectionString;
                connection.Connection.Open();
            }
            return connection;
        }

        static void Current_TransactionCompleted(object sender, TransactionEventArgs e)
        {
            if (Transaction.Current == null)
            {
                Dictionary<string, TransactionConnection> allConnection = dicConnection[e.Transaction];
                foreach (var c in allConnection)
                {
                    c.Value.Dispose();
                }
            }
        }
    }
    public class TransactionConnection : IDisposable
    {
        private DbConnection _connection;
        public DbConnection Connection
        {
            get
            {
                return _connection;
            }
        }
        public TransactionConnection(DbConnection connection)
        {
            _connection = connection;
        }
        public void Dispose()
        {
            if (Transaction.Current == null)
            {
                Connection.Dispose();
            }
        }
    }

}
