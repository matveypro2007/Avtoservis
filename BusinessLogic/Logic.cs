using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer;
using Shared;

namespace Avtoservis.Core
{
    /// <summary>
    /// фасад бизнес-логики приложения, отвечает за операции с запчастями и делегирует отчёты сервису отчётов
    /// </summary>
    public class Logic : IModel
    {
        private readonly ReportService _reportService;

        /// <summary>
        /// репозиторий запчастей, внедряемый через контейнер зависимостей
        /// </summary>
        public IRepository<Part> Repository { get; set; }

        // события для уведомления подписчиков об изменениях
        public event Action<List<PartDto>>? PartsUpdated;
        public event Action<Dictionary<string, List<PartDto>>>? GroupedDataCalculated;
        public event Action<int>? TotalPriceCalculated;
        public event Action<string>? MessageOccurred;
        public event Action<string>? ErrorOccurred;

        /// <summary>
        /// создать экземпляр бизнес-логики с внедрёнными зависимостями
        /// </summary>
        public Logic(IRepository<Part> repository, ReportService reportService)
        {
            Repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));

            if (Repository.ReadAll().Count == 0)
            {
                AddPart(new PartDto { Name = "Колодки тормозные", Category = "Тормоза", Brand = "Brembo", Price = 2500, Count = 10 });
                AddPart(new PartDto { Name = "Масляный фильтр", Category = "Двигатель", Brand = "Mann", Price = 600, Count = 20 });
                AddPart(new PartDto { Name = "Свечи зажигания", Category = "Двигатель", Brand = "NGK", Price = 400, Count = 30 });
                AddPart(new PartDto { Name = "Стойка амортизатора", Category = "Подвеска", Brand = "KYB", Price = 4200, Count = 4 });
            }
        }

        /// <summary>
        /// получить список всех запчастей в виде dto
        /// </summary>
        public List<PartDto> GetAll()
        {
            try
            {
                var dtos = Repository.ReadAll().Select(ToDto).ToList();
                PartsUpdated?.Invoke(dtos);
                return dtos;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke("Ошибка получения данных: " + ex.Message);
                return new List<PartDto>();
            }
        }

        /// <summary>
        /// получить запчасть по идентификатору
        /// </summary>
        public PartDto? GetById(int id)
        {
            Part? p = Repository.ReadById(id);
            return p != null ? ToDto(p) : null;
        }

        /// <summary>
        /// добавить новую запчасть
        /// </summary>
        public void AddPart(PartDto dto)
        {
            try
            {
                Part p = new Part
                {
                    Name = dto.Name,
                    Category = dto.Category,
                    Brand = dto.Brand,
                    Price = dto.Price,
                    Count = dto.Count
                };
                Repository.Add(p);
                MessageOccurred?.Invoke("Деталь успешно добавлена!");
                GetAll();
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke("Ошибка добавления детали: " + ex.Message);
            }
        }

        /// <summary>
        /// обновить данные существующей запчасти
        /// </summary>
        public void EditPart(PartDto dto)
        {
            try
            {
                Part? p = Repository.ReadById(dto.Id);
                if (p != null)
                {
                    p.Name = dto.Name;
                    p.Category = dto.Category;
                    p.Brand = dto.Brand;
                    p.Price = dto.Price;
                    p.Count = dto.Count;

                    Repository.Update(p);
                    MessageOccurred?.Invoke("Деталь успешно обновлена!");
                    GetAll();
                }
                else
                {
                    ErrorOccurred?.Invoke("Деталь с указанным ID не найдена!");
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke("Ошибка редактирования: " + ex.Message);
            }
        }

        /// <summary>
        /// удалить запчасть по идентификатору
        /// </summary>
        public void DeletePart(int id)
        {
            try
            {
                Part? p = Repository.ReadById(id);
                if (p != null)
                {
                    Repository.Delete(id);
                    MessageOccurred?.Invoke("Деталь успешно удалена!");
                    GetAll();
                }
                else
                {
                    ErrorOccurred?.Invoke("Деталь с ID " + id + " не найдена!");
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke("Ошибка удаления: " + ex.Message);
            }
        }

        /// <summary>
        /// выполнить группировку запчастей по категориям через сервис отчётов
        /// </summary>
        public void GroupByCategory()
        {
            try
            {
                var groupedParts = _reportService.GroupByCategory();
                var result = new Dictionary<string, List<PartDto>>();

                foreach (var pair in groupedParts)
                {
                    result[pair.Key] = pair.Value.Select(ToDto).ToList();
                }

                GroupedDataCalculated?.Invoke(result);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke("Ошибка группировки: " + ex.Message);
            }
        }

        /// <summary>
        /// посчитать общую стоимость склада через сервис отчётов
        /// </summary>
        public void CalculateTotalStockPrice()
        {
            try
            {
                int sum = _reportService.CalculateTotalStockPrice();
                TotalPriceCalculated?.Invoke(sum);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke("Ошибка подсчета суммы: " + ex.Message);
            }
        }

        // переводим сущность базы в dto
        private static PartDto ToDto(Part p)
        {
            return new PartDto
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Brand = p.Brand,
                Price = p.Price,
                Count = p.Count
            };
        }
    }
}
