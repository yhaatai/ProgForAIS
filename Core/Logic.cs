using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace Core

{
    public class Logic
    {
        private IRepository<Sim> _repository;

        // Теперь Logic принимает репозиторий снаружи
        public Logic(IRepository<Sim> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Добавляет нового сима в динамический массив _sims
        /// </summary>
        /// <param name="name">Имя сима</param>
        /// <param name="age">Возраст сима</param>
        /// <param name="sex">Пол сима</param>
        public void AddSims(string name, int age, string sex)
        {
            Sim sim = new Sim(0, name, age, sex);
            _repository.Create(sim);
        }
        /// <summary>
        /// Возвращает список всех симов из _sims
        /// </summary>
        /// <returns>Возвращает список симов</returns>

        public List<Sim> GetSims()
        {
            return _repository.ReadAll().ToList();
        }
        /// <summary>
        /// Удаляет сима по его ID
        /// </summary>
        /// <param name="id">Если пуст выходим</param>
        public void RemoveSims(int id)
        {
            var sim = _repository.ReadById(id);
            if (sim == null)
            {
                return;
            }
            _repository.Delete(sim);
        }
        /// <summary>
        /// Изменяет данные существующего сима.
        /// </summary>
        /// <param name="id">ID сима для изменения</param>
        /// <param name="Nname">Новое имя</param>
        /// <param name="Nage">Новый возраст</param>
        /// <param name="Nsex">Новый пол</param>
        /// <returns>выход если сим пуст null</returns>
        public void UpdateSim(int id, string Nname, int Nage, string Nsex)
        {
            var sim = _repository.ReadById(id);
            if (sim == null)
            {
                return;
            }

            sim.Name = Nname;
            sim.Age = Nage;
            sim.Sex = Nsex;
            _repository.Update(sim);
        }


        /// <summary>
        /// Бизнес-функция: поиск всех симов по полу.
        /// </summary>
        /// <param name="sex">Пол для поиска.</param>
        /// <returns>Список симов с указанным полом</returns>
        public List<Sim> GetSex(string sex)
        {
            IEnumerable<Sim> allSims = _repository.ReadAll();
            List<Sim> result = new List<Sim>();
            foreach (var sim in allSims)
            {
                if (sim.Sex == sex)
                {
                    result.Add(sim);
                }
            }
            return result;
        }

        /// <summary>
        /// Бизнес-функция: поиск всех совершеннолетних симов (от 18 лет)
        /// </summary>
        /// <returns>Список совершеннолетних симо</returns>
        public List<Sim> GetAdult()
        {
            IEnumerable<Sim> allSims = _repository.ReadAll();
            List<Sim> result = new List<Sim>();
            foreach (var sim in allSims)
            {
                if (sim.Age > 17)
                {
                    result.Add(sim);
                }
            }
            return result;
        }
    }
}
