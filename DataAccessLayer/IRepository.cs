using System.Collections.Generic;
using Avtoservis.Core;

namespace DataAccessLayer
{
    /// <summary>
    /// общий интерфейс репозитория с базовыми операциями создания, чтения, обновления и удаления
    /// </summary>
    /// <typeparam name="T">тип сущности с идентификатором</typeparam>
    public interface IRepository<T> where T : class, IDomainObject
    {
        /// <summary>
        /// добавить сущность в хранилище
        /// </summary>
        void Add(T item);

        /// <summary>
        /// удалить сущность из хранилища по идентификатору
        /// </summary>
        void Delete(int id);

        /// <summary>
        /// получить список всех сущностей из хранилища
        /// </summary>
        List<T> ReadAll();

        /// <summary>
        /// найти сущность в хранилище по идентификатору
        /// </summary>
        T? ReadById(int id);

        /// <summary>
        /// обновить существующую сущность в хранилище
        /// </summary>
        void Update(T item);
    }
}
