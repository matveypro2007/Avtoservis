namespace Avtoservis.Core
{
    /// <summary>
    /// базовый интерфейс для сущностей предметной области с идентификатором
    /// </summary>
    public interface IDomainObject
    {
        /// <summary>
        /// уникальный идентификатор объекта
        /// </summary>
        int Id { get; set; }
    }
}
