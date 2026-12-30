using System;
using System.Collections.Generic;

namespace Shared
{
    // интерфейс пассивного вида для связи с презентером
    public interface IMainView
    {
        // события от пользователя
        event EventHandler? ViewLoaded;
        event Action<PartDto>? AddPartClicked;
        event Action<PartDto>? EditPartClicked;
        event Action<int>? DeletePartClicked;
        event EventHandler? GroupClicked;
        event EventHandler? TotalClicked;

        // методы обновления экрана
        void DisplayParts(List<PartDto> parts);
        void ShowMessage(string message, string title = "Информация");
        void ShowError(string error);
        void ShowGroupedData(Dictionary<string, List<PartDto>> grouped);
        void ShowTotalStock(int total);
    }
}
