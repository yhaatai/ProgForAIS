using System.Collections.Generic;
using System.Linq;
using Core;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace DataAccessLayer
{
    /// <summary>
    /// Реализация репозитория через Entity Framework.
    /// </summary>
    /// <typeparam name="T">Тип сущности (например, Sim).</typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        private readonly DataContext _context;

        /// <summary>
        /// Конструктор, принимающий контекст базы данных (как в лекции).
        /// </summary>
        /// <param name="context">Контекст базы данных</param>
        public EntityRepository(DataContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Добавляет новый объект в базу данных.
        /// </summary>
        /// <param name="obj">Объект для добавления.</param>
        public void Create(T obj)
        {
            _context.Set<T>().Add(obj);
            _context.SaveChanges();
        }

        /// <summary>
        /// Возвращает список всех объектов из базы данных.
        /// </summary>
        /// <returns>Коллекция объектов типа T</returns>
        public IEnumerable<T> ReadAll()
        {
            return _context.Set<T>().ToList();
        }

        /// <summary>
        /// Находит объект по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Уникальный ID объекта.</param>
        /// <returns>Найденный объект иначе null</returns>
        public T ReadById(int id)
        {
            return _context.Set<T>().FirstOrDefault(x => x.Id == id);
        }
        /// <summary>
        /// Обновляет данные существующего объекта в базе.
        /// </summary>
        /// <param name="obj">Объект с обновленными данными</param>
        public void Update(T obj)
        {
            _context.Set<T>().Update(obj);
            _context.SaveChanges();
        }

        /// <summary>
        /// Удаляет объект из базы данных.
        /// </summary>
        /// <param name="obj">Объект для удаления.</param>
        public void Delete(T obj)
        {
            _context.Set<T>().Remove(obj);
            _context.SaveChanges();
        }
    }
}