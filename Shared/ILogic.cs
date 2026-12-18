using System.Collections.Generic;
using System;

namespace Shared
{
    /// <summary>
    /// Интерфейс для CRUD + событие об изменении данных (Action)
    /// </summary>
    public interface ILogic : IBLogic
    {
        event Action<IEnumerable<SimDto>> DataChanged;

        void AddSims(string name, int age, string sex);
        List<Sim> GetSims();
        void RemoveSims(int id);
        void UpdateSim(int id, string Nname, int Nage, string Nsex);
    }
}