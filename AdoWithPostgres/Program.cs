// See https://aka.ms/new-console-template for more information
using Dapper;
using Npgsql;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Security.Cryptography;

string postgresConnectionString = "Host=localhost;Username=postgres;Password=Test1234=;Database=dockerdb";

using (DbConnection connection = new NpgsqlConnection(postgresConnectionString))
//using (DbConnection connection = new SqlConnection(sqlServerConnectionString))
{
    connection.Open();

    //pour une valeur scalaire

    long? count = connection.ExecuteScalar<long?>("SELECT COUNT(*) FROM contact;");
    if (count.HasValue)
    {
        Console.WriteLine(count);
    }


    ////////// à l'ancienne
    //////////using (DbCommand command = connection.CreateCommand())
    //////////{
    //////////    command.CommandText = "SELECT COUNT(*) FROM contact;";

    //////////    long? count = (long?)command.ExecuteScalar();

    //////////    if (count.HasValue)
    //////////    {
    //////////        Console.WriteLine(count);
    //////////    }
    //////////}

    //pour une valeur tabulaire

    using (IDataReader reader = connection.ExecuteReader("SELECT id, lastname, firstname, birthdate FROM contact;"))
    {
        while (reader.Read())
        {
            Console.WriteLine($"{reader["id"]} : {reader["lastname"]} {reader["firstname"]} ({reader["birthdate"]})");
        }
    }

    IEnumerable<Contact> contacts = connection.Query<Contact>("SELECT id, lastname, firstname, birthdate FROM contact;");

    foreach (Contact contact in contacts)
        Console.WriteLine(contact.LastName);

    ////////// à l'ancienne
    //////////using (DbCommand command = connection.CreateCommand())
    //////////{
    //////////    command.CommandText = "SELECT id, lastname, firstname, birthdate FROM contact;";

    //////////    using (DbDataReader reader = command.ExecuteReader())
    //////////    {
    //////////        while (reader.Read())
    //////////        {
    //////////            Console.WriteLine($"{reader["id"]} : {reader["lastname"]} {reader["firstname"]} ({reader["birthdate"]})");
    //////////        }
    //////////    }
    //////////}

    //pour un ordre dml   
    string lastname = "Person";
    string firstname = "Michael";
    DateTime birthdate = new DateTime(1980, 1, 1);

    int rows = connection.Execute("insert into contact (lastname, firstname, birthdate) values (@lastname, @firstname, @birthdate);", param: new { lastname, firstname, birthdate });
    Console.WriteLine(rows);

    ////////// à l'ancienne
    //////////using (DbCommand command = connection.CreateCommand())
    //////////{
    //////////    command.CommandText = "insert into contact (lastname, firstname, birthdate) values (@lastname, @firstname, @birthdate);";

    //////////    //postgres
    //////////    //command.Parameters.Add(new NpgsqlParameter("lastname", lastname));
    //////////    //command.Parameters.Add(new NpgsqlParameter("firstname", firstname));
    //////////    //command.Parameters.Add(new NpgsqlParameter("birthdate", birthdate));

    //////////    //Sql Serveur
    //////////    command.Parameters.Add(new SqlParameter("lastname", lastname));
    //////////    command.Parameters.Add(new SqlParameter("firstname", firstname));
    //////////    command.Parameters.Add(new SqlParameter("birthdate", birthdate));

    //////////    int rows = command.ExecuteNonQuery();
    //////////    Console.WriteLine(rows);
    //////////}

    // Scalaire ex : SELECT COUNT(*) FROM contact -> object
    // Tabulaire ex : SELECT * FROM contact -> DataReader
    // DML : insert, update, delete -> int (nombre de ligne affecté)
}

//ouvrir un fichier word
//Task task = Task.Run(() =>
//{
//    byte[] preHash = SHA256.HashData(File.ReadAllBytes("C:\\Users\\Briar\\Desktop\\test.docx"));

//    Console.WriteLine($"PreHash : {Convert.ToBase64String(preHash)}");

//    Process word = Process.Start("C:\\Program Files\\Microsoft Office\\root\\Office16\\WINWORD.EXE", "C:\\Users\\Briar\\Desktop\\test.docx");

//    word.WaitForExit();
//    word.Dispose();

//    byte[] postHash = SHA256.HashData(File.ReadAllBytes("C:\\Users\\Briar\\Desktop\\test.docx"));

//    Console.WriteLine($"PreHash : {Convert.ToBase64String(postHash)}");
//    Console.WriteLine("word disposed");
//});
//Console.WriteLine("En attente de fermeture");
//Console.ReadLine();

class Contact
{
    public Contact(int id, string lastName, string firstName, DateTime birthDate)
    {
        Id = id;
        LastName = lastName;
        FirstName = firstName;
        BirthDate = birthDate;
    }

    public int Id { get; }
    public string LastName { get; }
    public string FirstName { get; }
    public DateTime BirthDate { get; }
}
