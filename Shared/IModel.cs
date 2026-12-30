using System;
using System.Collections.Generic;

namespace Shared
{
    // интерфейс фасада бизнес-логики
    public interface IModel
    {
        // события модели об изменении данных
        event Action<List<PartDto>>? PartsUpdated;
        event Action<Dictionary<string, List<PartDto>>>? GroupedDataCalculated;
        event Action<int>? TotalPriceCalculated;
        event Action<string>? MessageOccurred;
        event Action<string>? ErrorOccurred;

        // основные операции модели
        List<PartDto> GetAll();
        PartDto? GetById(int id);
        void AddPart(PartDto dto);
        void EditPart(PartDto dto);
        void DeletePart(int id);
        void GroupByCategory();
        void CalculateTotalStockPrice();
    }
}
