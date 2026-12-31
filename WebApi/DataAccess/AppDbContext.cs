using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace TrainerApp.DataAccess;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Identidad
    public DbSet<User> Users => Set<User>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<StaffMember> StaffMembers => Set<StaffMember>();
    public DbSet<Alumn> Alumns => Set<Alumn>();
    public DbSet<AlumnOrgLink> AlumnOrgLinks => Set<AlumnOrgLink>();
    public DbSet<LinkInvitation> LinkInvitations => Set<LinkInvitation>();
    public DbSet<ConsentRecord> ConsentRecords => Set<ConsentRecord>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Morbidity> Morbidities => Set<Morbidity>();
    public DbSet<AlumnMorbidity> AlumnMorbidities => Set<AlumnMorbidity>();

    // Ejercicios
    public DbSet<ProgressionFamily> ProgressionFamilies => Set<ProgressionFamily>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<ExerciseContraindication> ExerciseContraindications => Set<ExerciseContraindication>();
    public DbSet<OrgFavoriteExercise> OrgFavoriteExercises => Set<OrgFavoriteExercise>();

    // Rutinas
    public DbSet<Routine> Routines => Set<Routine>();
    public DbSet<RoutineDay> RoutineDays => Set<RoutineDay>();
    public DbSet<RoutineExercise> RoutineExercises => Set<RoutineExercise>();

    // Sesiones
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<SessionExercise> SessionExercises => Set<SessionExercise>();
    public DbSet<SessionSet> SessionSets => Set<SessionSet>();

    // Agenda
    public DbSet<SchedulePattern> SchedulePatterns => Set<SchedulePattern>();
    public DbSet<ScheduledEvent> ScheduledEvents => Set<ScheduledEvent>();
    public DbSet<AgendaNote> AgendaNotes => Set<AgendaNote>();

    // Pagos
    public DbSet<FeePlan> FeePlans => Set<FeePlan>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
    public DbSet<OrgPaymentAccount> OrgPaymentAccounts => Set<OrgPaymentAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1) Por defecto, ninguna FK borra en cascada (evita "multiple cascade paths").
        //    Las configuraciones de abajo activan Cascade solo en las composiciones.
        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;

        // 2) Todas las configuraciones de la carpeta Configurations/
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // 3) RowVersion en todo lo que hereda de BaseEntity
        foreach (var type in modelBuilder.Model.GetEntityTypes()
                     .Where(t => typeof(BaseEntity).IsAssignableFrom(t.ClrType)))
        {
            modelBuilder.Entity(type.ClrType)
                .Property(nameof(BaseEntity.RowVersion)).IsRowVersion();
        }

        foreach (var fk in modelBuilder.Model.GetEntityTypes()
             .Where(t => !t.HasSharedClrType)          // excluye las tablas intermedias implícitas
             .SelectMany(t => t.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }
}


