using Core;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Presenter
{
    public class SimPresenter
    {
        private readonly IView view;
        private readonly ILogic logic;
        /// <summary>
        /// Внедряем View и Logic через конструктор.
        /// </summary>

        public SimPresenter(IView viewParam, ILogic logicParam)
        {
            view = viewParam;
            logic = logicParam;

            view.AddClicked += OnAdd;
            view.DeleteClicked += OnDelete;
            view.ShowClicked += OnShow;
            view.UpdateClicked += OnUpdate;
            view.GetSexClicked += OnGetSex;
            view.GetAdultClicked += OnGetAdult;

            logic.DataChanged += OnDataChanged;
        }


        /// <summary>
        /// Обработка "Добавить"
        /// </summary>
        private void OnAdd(object sender, EventArgs e)
        {
            if (!int.TryParse(view.AgeText, out int age))
            {
                view.ShowMessage("ВВЕДИ ЧИСЛО");
                return;
            }

            logic.AddSims(view.SimName, age, view.Sex);
        }

        /// <summary>
        /// Обработка "Удалить"
        /// </summary>
        private void OnDelete(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(view.IdText, out id))
            {
                view.ShowMessage("ВВЕДИ ID");
                return;
            }
            logic.RemoveSims(id);   
        }


        /// <summary>
        /// Обработка нажатия "Показать всех"
        /// </summary>
        private void OnShow(object sender, EventArgs e)
        {
            var result = new List<SimDto>();
            foreach (var sim in logic.GetSims())
            {
                result.Add(new SimDto(sim));
            }

            view.SetSims(result);
        }


        /// <summary>
        /// Обработка "Изменить"
        /// </summary>
        private void OnUpdate(object sender, EventArgs e)
        {
            if (!int.TryParse(view.IdText, out int id))
            {
                view.ShowMessage("ВВЕДИ ID");
                return;
            }

            if (!int.TryParse(view.AgeText, out int age))
            {
                view.ShowMessage("ВВЕДИ ЧИСЛО");
                return;
            }

            logic.UpdateSim(id, view.SimName, age, view.Sex);
        }


        /// <summary>
        /// Обработка "Найти по полу"
        /// </summary>
        private void OnGetSex(object sender, EventArgs e)
        {
            var result = new List<SimDto>();
            foreach (var sim in logic.GetSex(view.Sex))
            {
                result.Add(new SimDto(sim));
            }

            view.SetSims(result);
        }

        /// <summary>
        /// Обработка  "Совершеннолетние"
        /// </summary>
        private void OnGetAdult(object sender, EventArgs e)
        {
            var result = new List<SimDto>();
            foreach (var sim in logic.GetAdult())
            {
                result.Add(new SimDto(sim));
            }

            view.SetSims(result);
        }
        /// <summary>
        /// Обновление view при изменении данных в !модели!
        /// </summary>
        private void OnDataChanged(IEnumerable<SimDto> sims)
        {
            view.SetSims(sims);
        }
    }
}
