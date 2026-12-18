using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Интерфейс представления (View)
    /// Нужен для передачи всего в Presenter
    /// </summary>
    public interface IView
    {
        event EventHandler AddClicked;
        event EventHandler DeleteClicked;
        event EventHandler ShowClicked;
        event EventHandler UpdateClicked;
        event EventHandler GetSexClicked;
        event EventHandler GetAdultClicked;

        string SimName { get; }
        string AgeText { get; }
        string Sex { get; }
        string IdText { get; }
        /// <summary>
        /// Обновление таблицы
        /// </summary>
        /// <param name="sims"></param>
        void SetSims(IEnumerable<SimDto> sims);
        /// <summary>
        /// Нужен, чтобы Presenter мог показать сообщение пользователю
        /// </summary>
        /// <param name="message"></param>
        void ShowMessage(string message);
    }
}