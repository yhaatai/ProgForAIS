using Core;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Presenter
{
    internal class SimPresenter
    {
        private readonly IView view;
        private readonly ILogic logic;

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



        private void OnAdd(object sender, EventArgs e)
        {
            if (!int.TryParse(view.AgeText, out int age))
            {
                view.ShowMessage("ВВЕДИ ЧИСЛО");
                return;
            }

            logic.AddSims(view.SimName, age, view.Sex);
        }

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

        private void OnShow(object sender, EventArgs e)
        {
            var result = new List<SimDto>();
            foreach (var sim in logic.GetSims())
            {
                result.Add(new SimDto(sim));
            }

            view.SetSims(result);
        }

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

        private void OnGetSex(object sender, EventArgs e)
        {
            var result = new List<SimDto>();
            foreach (var sim in logic.GetSex(view.Sex))
            {
                result.Add(new SimDto(sim));
            }

            view.SetSims(result);
        }

        private void OnGetAdult(object sender, EventArgs e)
        {
            var result = new List<SimDto>();
            foreach (var sim in logic.GetAdult())
            {
                result.Add(new SimDto(sim));
            }

            view.SetSims(result);
        }

        private void OnDataChanged(IEnumerable<SimDto> sims)
        {
            view.SetSims(sims);
        }
    }
}
