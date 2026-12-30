using System.Collections.Generic;
using System.ComponentModel;

namespace Avtoservis.ViewModel
{
    // viewmodel отдельного окна отчёта по категориям
    public class GroupedPartsViewModel : ViewModelBase
    {
        public GroupedPartsViewModel(List<GroupedPartRow> rows, int categoryCount)
        {
            Items = new BindingList<GroupedPartRow>(rows);
            Summary = $"Всего категорий: {categoryCount}, позиций: {rows.Count}";
        }

        public BindingList<GroupedPartRow> Items { get; }
        public string Summary { get; }
    }
}
