using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MentorMatch.ViewModels.Pages
{
    /// <summary>
    /// ViewModel pour la page qui affiche les étudiants mentors
    /// </summary>
    public class AffichageMentorsViewModel : BaseViewModel
    {
        private readonly IMentorDataProvider _mentorDataProvider;

        public ObservableCollection<MentorViewModel> Mentors { get; } = new ObservableCollection<MentorViewModel>();

        public AffichageMentorsViewModel(IMentorDataProvider mentorDataProvider)
        {
            _mentorDataProvider = mentorDataProvider;
        }

        /// <summary>
        /// Charge tous les mentors avec leurs demandes (nécessaires pour le statut de disponibilité)
        /// </summary>
        public void ChargerDonnees()
        {
            Mentors.Clear();
            List<EtudiantMentor> mentors = _mentorDataProvider.GetTousMentorsAvecDemandes();

            foreach (EtudiantMentor mentor in mentors)
            {
                Mentors.Add(new MentorViewModel(mentor));
            }
        }
    }
}
