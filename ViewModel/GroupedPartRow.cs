namespace Avtoservis.ViewModel
{
    // строка для вкладки группировки по категориям
    public class GroupedPartRow
    {
        public string Category { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public int Count { get; set; }
        public int TotalPrice { get; set; }
    }
}
