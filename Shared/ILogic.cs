using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Интерфейс для CRUD
    /// </summary>
    public interface ILogic : IBLogic
    {
        void AddSims(string name, int age, string sex);
        List<Sim> GetSims();
        void RemoveSims(int id);
        void UpdateSim(int id, string Nname, int Nage, string Nsex);
    }
}