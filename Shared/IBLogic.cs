using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Интерфейс для бизнес функций.
    /// </summary>
    public interface IBLogic
    {
        List<Sim> GetSex(string sex);
        List<Sim> GetAdult();
    }
}