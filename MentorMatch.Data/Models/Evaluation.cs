namespace MentorMatch.Data.Models
{
    /// <summary>
    /// Évaluation d'une demande de mentorat (relation 1:1 avec DemandeMentorat)
    /// </summary>
    public class Evaluation
    {
        public int Id { get; set; }

        public int NoteGlobale { get; set; }

        public string CommentaireMentor { get; set; } = "";

        public string CommentaireEtudiant { get; set; } = "";

        public DemandeMentorat demande{ get; set; }
    }
}
