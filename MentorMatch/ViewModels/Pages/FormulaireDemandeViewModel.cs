using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MentorMatch.ViewModels.Pages
{
    public class FormulaireDemandeViewModel : BaseViewModel
    {
        private readonly IDemandeDataProvider _demandeDataProvider;

        // Valeurs de l'enum pour le ComboBox
        public List<DomaineCompetence> DomaineOptions { get; } =
            Enum.GetValues(typeof(DomaineCompetence)).Cast<DomaineCompetence>().ToList();

        private DemandeViewModel _demandeEdit;

        /// <summary>
        /// La demande affichée dans le formulaire.
        /// En modification, c'est une copie : si l'utilisateur annule, la demande affichée dans la liste n'est pas modifiée.
        /// </summary>
        public DemandeViewModel DemandeEdit
        {
            get { return _demandeEdit; }
            set
            {
                if (_demandeEdit != value)
                {
                    _demandeEdit = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(TitrePage));
                }
            }
        }

        // Un Id à 0 signifie une nouvelle demande, sinon c'est une modification
        public string TitrePage
        {
            get
            {
                if (DemandeEdit.Id == 0)
                {
                    return "Ajouter une demande";
                }
                else
                {
                    return "Modifier une demande";
                }
            }
        }

        // Ajout : formulaire vide
        public FormulaireDemandeViewModel(IDemandeDataProvider demandeDataProvider)
        {
            _demandeDataProvider = demandeDataProvider;
            _demandeEdit = new DemandeViewModel(new DemandeMentorat());
        }

        /// <summary>
        /// Enregistre la demande du formulaire : ajout si c'est une nouvelle demande (Id = 0), modification sinon.
        /// Rien n'est enregistré si un champ est invalide.
        /// </summary>
        /// <returns>Vrai si la demande a été enregistrée, faux si le formulaire contient des erreurs</returns>
        public bool Enregistrer()
        {
            // On valide tous les champs : si un seul est invalide, on n'enregistre pas
            if (!DemandeEdit.ValiderTout())
            {
                return false;
            }

            if (DemandeEdit.Id == 0)
            {
                _demandeDataProvider.AjouterDemande(DemandeEdit.Modele);
            }
            else
            {
                _demandeDataProvider.ModifierDemande(DemandeEdit.Modele);
            }

            return true;
        }
    }
}
