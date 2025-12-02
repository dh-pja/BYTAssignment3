namespace DesignPattern.Factory
{
    public class DataAnalyticsEngine(IDatabase database)
    {
        public void ProcessData(string query)
        {
            database.Connect();
            database.ExecuteQuery(query);
        }
    }
}
