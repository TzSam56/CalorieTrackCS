using MySql.Data.MySqlClient;
namespace CalorieTrackCS.DAL
{
    public static class Conexion
    {
        private const string CS =
        "server=localhost;port=3306;" +
        "database=calorietrack;" +
        "uid=root;pwd=zeusonario;charset=utf8mb4;";
        public static MySqlConnection Get() => new MySqlConnection(CS);
    }
}

