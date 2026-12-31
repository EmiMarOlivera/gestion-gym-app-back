using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Exercise : BaseEntity
    {
        public Guid? OrganizationId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageBlobPath { get; set; }                  // ruta en Azure Blob Storage
        public string? VideoBlobPath { get; set; }
        public Guid? ProgressionFamilyId { get; set; }
        public bool IsDeleted { get; set; }                         // soft delete (RF-13.04)

        public Organization? Organization { get; set; }
        public ProgressionFamily? ProgressionFamily { get; set; }

        // Muchos a muchos: EF Core crea las tablas intermedias solo
        public ICollection<Category> Categories { get; set; } = new List<Category>();
        public ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

        public ICollection<ExerciseContraindication> Contraindications { get; set; } = new List<ExerciseContraindication>();
        public ICollection<OrgFavoriteExercise> Favorites { get; set; } = new List<OrgFavoriteExercise>();

        public bool IsGlobal => OrganizationId == null;
        public ICollection<RoutineExercise> RoutineExercises { get; set; } = new List<RoutineExercise>();
        public ICollection<SessionExercise> SessionExercises { get; set; } = new List<SessionExercise>();
    }
}
