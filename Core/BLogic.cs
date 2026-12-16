using System.Collections.Generic;
using Shared;

namespace Core
{
    /// <summary>
    /// реализуем бизнес-функции для симов
    /// </summary>
    public class BLogic : IBLogic
    {
        private readonly IRepository<Sim> _repository;

        public BLogic(IRepository<Sim> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Возвращает всех симов указанного пола.
        /// </summary>
        public List<Sim> GetSex(string sex)
        {
            var all = _repository.ReadAll();
            var result = new List<Sim>();
            foreach (var sim in all)
            {
                if (sim.Sex == sex) result.Add(sim);
            }
            return result;
        }

        /// <summary>
        /// Возвращает совершеннолетних симов
        /// </summary>
        public List<Sim> GetAdult()
        {
            var all = _repository.ReadAll();
            var result = new List<Sim>();
            foreach (var sim in all)
            {
                if (sim.Age > 17) result.Add(sim);
            }
            return result;
        }
    }
}