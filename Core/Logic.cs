using System.Collections.Generic;
using System.Linq;
using Shared;
using System;

namespace Core
{
    /// <summary>
    /// Фасад для CRUD-операций над симами
    /// Сам ничего не знает про EF/Dapper - работает только через IRepository
    /// </summary>
    public class Logic : ILogic
    {
        private readonly IRepository<Sim> _repository;
        private readonly IBLogic bLogic;
        /// <summary>
        /// Событие об изменении данных.
        /// </summary>
        public event Action<IEnumerable<SimDto>> DataChanged;

        public Logic(IRepository<Sim> repository, IBLogic bLogic)
        {
            _repository = repository;
            this.bLogic = bLogic;
        }

        /// <summary>
        /// превращает List<Sim> в IEnumerable<SimDto>
        /// </summary>
        /// <returns> Лист из SimDto</returns>
        private IEnumerable<SimDto> GetDtoList()
        {
            var result = new List<SimDto>();
            foreach (var sim in _repository.ReadAll())
                result.Add(new SimDto(sim));
            return result;
        }


        /// <summary>
        /// Добавляет нового сима.
        /// </summary>
        public void AddSims(string name, int age, string sex)
        {
            Sim sim = new Sim(0, name, age, sex);
            _repository.Create(sim);
            DataChanged?.Invoke(GetDtoList());
        }

        /// <summary>
        /// Возвращает всех симов из хранилища.
        /// </summary>
        public List<Sim> GetSims()
        {
            return _repository.ReadAll().ToList();
        }

        /// <summary>
        /// Удаляет сима по ID. Если не найден — просто выходим.
        /// </summary>
        public void RemoveSims(int id)
        {
            var sim = _repository.ReadById(id);
            if (sim == null) return;
            _repository.Delete(sim);
            DataChanged?.Invoke(GetDtoList());
        }

        /// <summary>
        /// Обновляет поля сима по ID. Если не найден — ничего не делаем.
        /// </summary>
        public void UpdateSim(int id, string Nname, int Nage, string Nsex)
        {
            var sim = _repository.ReadById(id);
            if (sim == null) return;

            sim.Name = Nname;
            sim.Age = Nage;
            sim.Sex = Nsex;
            _repository.Update(sim);
            DataChanged?.Invoke(GetDtoList());
        }

        public List<Sim> GetSex(string sex) => bLogic.GetSex(sex);
        public List<Sim> GetAdult() => bLogic.GetAdult();
    }
}