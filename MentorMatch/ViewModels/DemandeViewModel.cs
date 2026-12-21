using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace MentorMatch.ViewModels
{
    public class DemandeViewModel : ValidableViewModel
    {
        private readonly DemandeMentorat _demande;

        public DemandeViewModel(DemandeMentorat demande)
        {
            _demande = demande;

            // On crée les listes d'erreurs dès le départ pour que l'affichage (GetErrors) garde toujours la même liste
            _errors.Add(nameof(NumeroEtudiant), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(Titre), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(Description), new ObservableCollection<ValidationResult>());
        }

        /// <summary>
        /// Valide tous les champs du formulaire (utile si l'utilisateur n'a jamais touché à un champ)
        /// </summary>
        /// <returns>Vrai si tous les champs sont valides</returns>
        public bool ValiderTout()
        {
            Validate(NumeroEtudiant, nameof(NumeroEtudiant));
            Validate(Titre, nameof(Titre));
            Validate(Description, nameof(Description));
            return EstValide;
        }

        public int Id => _demande.Id;

        public DemandeMentorat Modele => _demande;

        [Required(ErrorMessage = "Le titre est obligatoire.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Le titre doit contenir entre 5 et 100 caractères.")]
        public string Titre
        {
            get => _demande.Titre;
            set
            {
                if (_demande.Titre != value)
                {
                    _demande.Titre = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        [Required(ErrorMessage = "La description est obligatoire.")]
        [MinLength(10, ErrorMessage = "La description doit contenir au moins 10 caractères.")]
        public string Description
        {
            get => _demande.Description;
            set
            {
                if (_demande.Description != value)
                {
                    _demande.Description = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        [Required(ErrorMessage = "Le numéro d'étudiant est obligatoire.")]
        [RegularExpression(@"^\d{7}$", ErrorMessage = "Le numéro d'étudiant doit contenir exactement 7 chiffres.")]
        public string NumeroEtudiant
        {
            get => _demande.NumeroEtudiant;
            set
            {
                if (_demande.NumeroEtudiant != value)
                {
                    _demande.NumeroEtudiant = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        public DomaineCompetence Domaine
        {
            get => _demande.Domaine;
            set
            {
                if (_demande.Domaine != value)
                {
                    _demande.Domaine = value;
                    RaisePropertyChanged();
                }
            }
        }

        public DateOnly DateFin
        {
            get => _demande.DateFin;
            set
            {
                if (_demande.DateFin != value)
                {
                    _demande.DateFin = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(DateFinFormatee));
                    RaisePropertyChanged(nameof(EstActive));
                    RaisePropertyChanged(nameof(Statut));
                    RaisePropertyChanged(nameof(CouleurStatut));
                }
            }
        }

        public int? EtudiantMentorId => _demande.EtudiantMentorId;

        // Propriétés calculées

        public string DateFinFormatee => _demande.DateFin.ToString("dd-MM-yyyy");

        /// <summary>
        /// Retourne vrai si la demande est active (la date de fin n'est pas dépassée)
        /// </summary>
        public bool EstActive
        {
            get
            {
                DateOnly aujourdhui = DateOnly.FromDateTime(DateTime.Now);
                return aujourdhui <= _demande.DateFin;
            }
        }

        /// <summary>
        /// Retourne vrai si un mentor est assigné à la demande
        /// </summary>
        public bool EstAssignee => _demande.EtudiantMentorId != null;

        // Sans Include : on n'a que la clé étrangère, mais pas l'objet
        /// <summary>
        /// Retourne le nom complet du mentor assigné ou "Aucun"
        /// </summary>
        public string NomCompletMentor
        {
            get
            {
                if (_demande.EtudiantMentor == null)
                {
                    return "Aucun";
                }

                return $"{_demande.EtudiantMentor.Prenom} {_demande.EtudiantMentor.Nom}";
            }
        }

        /// <summary>
        /// Retourne le statut de la demande
        /// </summary>
        public string Statut
        {
            get
            {
                if (EstActive && EstAssignee)
                {
                    return "En cours";
                }
                else if (EstActive)
                {
                    return "En attente";
                }
                else
                {
                    return "Terminée";
                }
            }
        }

        /// <summary>
        /// Retourne la couleur associée au statut.
        /// Couleurs foncées : contraste d'au moins 4,5:1 sur un fond clair.
        /// </summary>
        public string CouleurStatut
        {
            get
            {
                if (EstActive && EstAssignee)
                {
                    return "#0F7B0F"; // Vert
                }
                else if (EstActive)
                {
                    return "#8A4B00"; // Orange foncé
                }
                else
                {
                    return "#5C5C5C"; // Gris foncé
                }
            }
        }
    }
}
