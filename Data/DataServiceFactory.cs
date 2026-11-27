namespace CodeArena.Data
{

    public static class DataServiceFactory
    {
        public static IDataService GetService()
        {
            return OracleDataService.Instance;
        }
    }
}
