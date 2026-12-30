using System;
using System.Collections.Generic;
using Shared;

namespace Presenter
{
    // презентер связывает пассивный вид и модель через интерфейсы
    public class MainPresenter
    {
        private readonly IMainView _view;
        private readonly IModel _model;

        public MainPresenter(IMainView view, IModel model)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _model = model ?? throw new ArgumentNullException(nameof(model));

            // подписываемся на события от вида
            _view.ViewLoaded += OnViewLoaded;
            _view.AddPartClicked += OnAddPartClicked;
            _view.EditPartClicked += OnEditPartClicked;
            _view.DeletePartClicked += OnDeletePartClicked;
            _view.GroupClicked += OnGroupClicked;
            _view.TotalClicked += OnTotalClicked;

            // подписываемся на ответные события модели
            _model.PartsUpdated += OnModelPartsUpdated;
            _model.GroupedDataCalculated += OnModelGroupedDataCalculated;
            _model.TotalPriceCalculated += OnModelTotalPriceCalculated;
            _model.MessageOccurred += OnModelMessageOccurred;
            _model.ErrorOccurred += OnModelErrorOccurred;
        }

        // реакции на действия пользователя
        private void OnViewLoaded(object? sender, EventArgs e)
        {
            _model.GetAll();
        }

        private void OnAddPartClicked(PartDto dto)
        {
            _model.AddPart(dto);
        }

        private void OnEditPartClicked(PartDto dto)
        {
            _model.EditPart(dto);
        }

        private void OnDeletePartClicked(int id)
        {
            _model.DeletePart(id);
        }

        private void OnGroupClicked(object? sender, EventArgs e)
        {
            _model.GroupByCategory();
        }

        private void OnTotalClicked(object? sender, EventArgs e)
        {
            _model.CalculateTotalStockPrice();
        }

        // реакции на события модели
        private void OnModelPartsUpdated(List<PartDto> parts)
        {
            _view.DisplayParts(parts);
        }

        private void OnModelGroupedDataCalculated(Dictionary<string, List<PartDto>> grouped)
        {
            _view.ShowGroupedData(grouped);
        }

        private void OnModelTotalPriceCalculated(int total)
        {
            _view.ShowTotalStock(total);
        }

        private void OnModelMessageOccurred(string message)
        {
            _view.ShowMessage(message, "Успех");
        }

        private void OnModelErrorOccurred(string error)
        {
            _view.ShowError(error);
        }
    }
}
