using System;
using System.Collections.Generic;
using System.Linq;
using Avtoservis.Core;

namespace DataAccessLayer
{
    /// <summary>
    /// реализация репозитория на базе entity framework
    /// </summary>
    /// <typeparam name="T">тип сущности с идентификатором</typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly DBContext _db;

        /// <summary>
        /// создать репозиторий и подключить контекст данных
        /// </summary>
        public EntityRepository()
        {
            _db = new DBContext();
        }

        /// <summary>
        /// добавить сущность в хранилище
        /// </summary>
        public void Add(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            _db.Set<T>().Add(item);
            _db.SaveChanges();
        }

        /// <summary>
        /// удалить сущность из хранилища по идентификатору
        /// </summary>
        public void Delete(int id)
        {
            var item = ReadById(id);
            if (item != null)
            {
                _db.Set<T>().Remove(item);
                _db.SaveChanges();
            }
        }

        /// <summary>
        /// получить список всех сущностей из хранилища
        /// </summary>
        public List<T> ReadAll()
        {
            return _db.Set<T>().ToList();
        }

        /// <summary>
        /// найти сущность в хранилище по идентификатору
        /// </summary>
        public T? ReadById(int id)
        {
            return _db.Set<T>().FirstOrDefault(x => x.Id == id);
        }

        /// <summary>
        /// обновить существующую сущность в хранилище
        /// </summary>
        public void Update(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            var existing = _db.Set<T>().Find(item.Id);
            if (existing != null)
            {
                _db.Entry(existing).CurrentValues.SetValues(item);
                _db.SaveChanges();
            }
        }
    }
}
