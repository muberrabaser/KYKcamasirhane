using MySql.Data.MySqlClient;
namespace KYKcamasirhane.Properties
{
    public class DbBaglanti
    {
        private static string connectionString = "Server=localhost;Port=3308;Database=kyk_camasirhane_db;Uid=root;Pwd=;";
        public static MySqlConnection BaglantiGetir()
        {
            return new MySqlConnection(connectionString);
        }

    }
}