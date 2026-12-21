using MentorMatch.Data;
using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;
using Microsoft.EntityFrameworkCore;

namespace MentorMatch.Tests.DataProvidersTests
{
    public class DemandeDataProviderTests
    {
        /// <summary>
        /// Permet de créer un DemandeDataProvider avec un contexte de
        /// base de données en mémoire pour les tests.
        /// </summary>
        /// <param name="context">Le contexte de base de données en mémoire.</param>
        /// <returns>Le fournisseur de données des demandes.</returns>
        private DemandeDataProvider CreerDataProvider(out MentorMatchDbContext context)
        {
            var options = new DbContextOptionsBuilder<MentorMatchDbContext>()
                .UseSqlite("DataSource=:memory:")
                .Options;

            context = new MentorMatchDbContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();

            DemandeDataProvider demandeDataProvider = new DemandeDataProvider(context);

            return demandeDataProvider;
        }

        /// <summary>
        /// Crée un mentor valide pour les tests.
        /// </summary>
        private EtudiantMentor CreerMentor()
        {
            return new EtudiantMentor
            {
                Nom = "Tremblay",
                Prenom = "Sophie",
                Session = 5,
                Specialite = TypeSpecialite.Programmation,
                CompetencePrincipale = DomaineCompetence.AppWindows
            };
        }

        [Fact]
        public void AssignerMentor_DemandeEtMentorExistants_MentorAssigne()
        {
            // Préparer
            DemandeDataProvider demandeDataProvider = CreerDataProvider(out MentorMatchDbContext context);
            EtudiantMentor mentor = CreerMentor();
            DemandeMentorat demande = new DemandeMentorat("Aide WinUI", "Je bloque sur le binding", "1234567",
                DomaineCompetence.AppWindows, DateOnly.FromDateTime(DateTime.Now.AddDays(7)));
            context.EtudiantsMentors.Add(mentor);
            context.DemandesMentorat.Add(demande);
            context.SaveChanges();

            // Agir
            demandeDataProvider.AssignerMentor(demande.Id, mentor.Id);

            // Vérifier
            DemandeMentorat? demandeLue = context.DemandesMentorat.Find(demande.Id);
            Assert.NotNull(demandeLue);
            Assert.Equal(mentor.Id, demandeLue.EtudiantMentorId);
        }

        [Fact]
        public void GetDemandeParId_DemandeExistante_RetourneDemande()
        {
            // Préparer
            DemandeDataProvider demandeDataProvider = CreerDataProvider(out MentorMatchDbContext context);
            DemandeMentorat demande = new DemandeMentorat("Aide WinUI", "Je bloque sur le binding", "1234567",
                DomaineCompetence.AppWindows, DateOnly.FromDateTime(DateTime.Now.AddDays(7)));
            context.DemandesMentorat.Add(demande);
            context.SaveChanges();

            // Agir
            DemandeMentorat? demandeLue = demandeDataProvider.GetDemandeParId(demande.Id);

            // Vérifier
            Assert.NotNull(demandeLue);
            Assert.Equal(demande.Id, demandeLue.Id);
            Assert.Equal(demande.Titre, demandeLue.Titre);
        }

        [Fact]
        public void SupprimerDemande_AvecMentor_DemandeSupprimeeEtMentorConserve()
        {
            // Préparer
            DemandeDataProvider demandeDataProvider = CreerDataProvider(out MentorMatchDbContext context);
            EtudiantMentor mentor = CreerMentor();
            DemandeMentorat demande = new DemandeMentorat("Aide WinUI", "Je bloque sur le binding", "1234567",
                DomaineCompetence.AppWindows, DateOnly.FromDateTime(DateTime.Now.AddDays(7)));
            demande.EtudiantMentor = mentor;
            context.DemandesMentorat.Add(demande);
            context.SaveChanges();

            // Agir
            demandeDataProvider.SupprimerDemande(demande.Id);

            // Vérifier
            Assert.Null(context.DemandesMentorat.Find(demande.Id));
            Assert.NotNull(context.EtudiantsMentors.Find(mentor.Id));
        }
    }
}
