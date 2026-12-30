using System;
using System.Collections.Generic;
using DataAccessLayer;

namespace Avtoservis.Core
{
    /// <summary>
    /// сервис бизнес-функций и отчётов по складу запчастей
    /// </summary>
    public class ReportService
    {
        private readonly IRepository<Part> _repository;

        /// <summary>
        /// создать сервис отчётов с внедрённым репозиторием
        /// </summary>
        public ReportService(IRepository<Part> repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        /// <summary>
        /// сгруппировать все запчасти по категориям
        /// </summary>
        public Dictionary<string, List<Part>> GroupByCategory()
        {
            Dictionary<string, List<Part>> result = new Dictionary<string, List<Part>>();
            var parts = _repository.ReadAll();

            foreach (Part p in parts)
            {
                if (!result.ContainsKey(p.Category))
                {
                    result[p.Category] = new List<Part>();
                }
                result[p.Category].Add(p);
            }

            return result;
        }

        /// <summary>
        /// посчитать общую стоимость всех запчастей на складе
        /// </summary>
        public int CalculateTotalStockPrice()
        {
            int sum = 0;
            var parts = _repository.ReadAll();

            foreach (Part p in parts)
            {
                sum += p.Price * p.Count;
            }

            return sum;
        }
    }
}
