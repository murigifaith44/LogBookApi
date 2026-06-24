using LogBookApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace LogBookApi.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options)
        { 
         }
        public DbSet<Assessor> Assessor { get; set; }
        public DbSet<DailyLog> DailyLog { get; set; }
        public DbSet<DailyPlan> DailyPlan { get; set; }
        public DbSet<Institution> Institutions { get; set; }
        public DbSet<InstitutionBranches> InstitutionBranches { get; set; }
        public DbSet<MainAreasOfAssessment> MainAreasOfAssessments { get; set; }
        
        public DbSet<ProgramType> ProgramTypes { get; set; }
        public DbSet<SpecificAreasOfAttachment> SpecificAreasOfAttachments{ get; set; }
        public DbSet<Station> Station { get; set; }
        public DbSet<Student> Student { get; set; }
        public DbSet<StudentAttachments> StudentAttachments { get; set; }
        public DbSet<StudentFinalAssessmentResults> StudentFinalAssessmentResults { get; set; }
        public DbSet<SupervisedStudents> SupervisedStudents { get; set; }
        public DbSet<Supervisor> Supervisor { get; set; }
        public DbSet<University> University { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
           
        }
    }
}
