using Admin.Core.models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Task = Admin.Core.models.Task;


namespace Admin.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        public DbSet<RoleLogs> RoleLogs { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Position> Positions { get; set; }  
        public DbSet<AuditLogs> AuditLogs { get; set; }

        public DbSet<Core.models.Task> Task { get; set; }  
        public DbSet<EmployeeDepartment> employeeDepartments { get; set; }
        public DbSet<TaskAssignment> TaskAssignment { get; set; } 
        public DbSet<EmployeePerformance> EmployeePerformances { get; set; }
       
        public DbSet<EmployeeScoreTransaction> EmployeeScoreTransaction { get; set; }   
        public DbSet<Meeting> mettings { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }  
        public DbSet<UserMeetings> UserMeetings { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }    

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity => { 
            
              
                entity.HasIndex(u => u.Email);

                entity.HasIndex(u => u.UserName);

                entity.HasMany(u => u.RefreshToken)
                .WithOne(rt => rt.User).HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            

                entity.HasOne(u => u.Position).WithMany(p=>p.Users)
                .HasForeignKey(p => p.PositionId).OnDelete(DeleteBehavior.Restrict);
               
                entity.Property(u => u.IsActive).HasDefaultValue(true);
                entity.Property(u => u.HireDate).HasDefaultValueSql("GETUTCDATE()");
            
            });


            modelBuilder.Entity<PasswordResetToken>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.TokenHash)
                    .HasMaxLength(64)
                    .IsRequired();

                entity.HasIndex(x => x.TokenHash)
                    .IsUnique();

                entity.HasIndex(x => x.UserId);

                entity.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<EmployeeDepartment>(entity =>
            {
            
                entity.HasOne(ed => ed.Department)
                    .WithMany(d => d.EmployeeAssignments)
                    .HasForeignKey(ed => ed.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(ed => new { ed.UserId, ed.DepartmentId })
                    .IsUnique();
            });

            modelBuilder.Entity<ProjectMember>(entity =>
            {
                entity.HasOne(pm => pm.User)
                    .WithMany(u => u.ProjectMemberships)
                    .HasForeignKey(pm => pm.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(pm => pm.Project)
                    .WithMany(p => p.Members)
                    .HasForeignKey(pm => pm.ProjectId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(pm => new { pm.ProjectId, pm.UserId })
                    .IsUnique();
            });

            modelBuilder.Entity<RefreshToken>(entity => {

               
                entity.Property(rt => rt.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(rt => rt.RefreshTok).IsRequired().HasMaxLength(450);
                entity.Property(rt => rt.RefreshTok).HasColumnName("RefreshToken");
                entity.HasIndex(u => u.RefreshTok);


            });
            modelBuilder.Entity<Meeting>(entity => {
                entity.Property(p => p.IsCompeleted).HasDefaultValue(true);
            });

            modelBuilder.Entity<Task>()
            .HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Core.models.Task>(entity => {

                entity.Property(d => d.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
                entity.HasMany(t => t.Assignments).WithOne(ta => ta.Task)
                .HasForeignKey(t => t.TaskId).OnDelete(DeleteBehavior.Restrict);
                
            });

            modelBuilder.Entity<TaskAssignment>(entity => {
            
                entity.HasOne(u=> u.User)
                .WithMany(ta=>ta.UserTaskAssignments)
                .HasForeignKey(u=> u.UserId).OnDelete(DeleteBehavior.Restrict);


                // check this code ; which should be kept this one or inside Task 
                entity.HasOne(u => u.Task)
               .WithMany(ta => ta.Assignments)
               .HasForeignKey(u => u.TaskId).
               OnDelete(DeleteBehavior.Restrict);

            });

        
            modelBuilder.Entity<EmployeeScoreTransaction>(entity => {

                entity.HasIndex(emp => emp.TaskAssignmentId).IsUnique();
                entity.HasOne(ta => ta.TaskAssignment)
                .WithMany(ets => ets.EmployeeScoreTransaction)
                .HasForeignKey(t=>t.TaskAssignmentId).OnDelete(DeleteBehavior.Restrict);

            });


            modelBuilder.Entity<UserMeetings>(entity => {

                entity.HasOne(u => u.Metting).WithMany(m => m.UserMeetings)
                .HasForeignKey(m=>m.MettingId).OnDelete(DeleteBehavior.Restrict);


                entity.HasOne(u => u.User).WithMany(m => m.UserMeetings)
               .HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);

            });
            modelBuilder.Entity<UserRole>(entity => {

                entity.HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles).
                HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Restrict);
               
            });

            modelBuilder.Entity<UserRole>(entity => {

                entity.HasOne(r => r.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(r => r.RoleId)
                .OnDelete(DeleteBehavior.Restrict);


            });

            modelBuilder.Entity<UserRole>(entity => {

                entity.HasIndex(ur =>new { ur.UserId , ur.RoleId}).IsUnique();


            });


            modelBuilder.Entity<Role>(entity => {

             
                entity.HasIndex(r => r.Name);



            });

            modelBuilder.Entity<RoleLogs>(entity => {


                entity.Property(rl => rl.RoleAssignedAt).HasDefaultValueSql("GETUTCDATE()");



            });

            modelBuilder.Entity<AuditLogs>(entity =>
            {
                entity.Property(al => al.LoggedDate).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Position>(entity =>
            {
                entity.HasOne(p => p.Department).WithMany(p => p.Positions)
                .HasForeignKey(p => p.DepartmentId).OnDelete(DeleteBehavior.Restrict);

                entity.Property(pos => pos.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<Department>(entity =>
            {

                entity.HasOne(d => d.Manager).WithMany(u => u.DepartmentsManaged)
                .HasForeignKey(d => d.ManagerId).OnDelete(DeleteBehavior.Restrict);

                entity.Property(dep => dep.IsActive).HasDefaultValue(true);

            });





        }


    }
}
