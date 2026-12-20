using AuditServer.DataBase.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace AuditServer.DataBase.DBContext
{
    public class AppDbContext(DbContextOptions<AppDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        #region DbSets
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Region> Regions => Set<Region>();
        public DbSet<Governorate> Governorates => Set<Governorate>();
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<BranchOperationsOfficer> BranchOperationsOfficers => Set<BranchOperationsOfficer>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<RegionalDirective> RegionalDirectives => Set<RegionalDirective>();
        public DbSet<AuditMission> AuditMissions => Set<AuditMission>();
        public DbSet<MissionAuditor> MissionAuditors => Set<MissionAuditor>();
        public DbSet<MissionOfficerAssignment> MissionOfficerAssignments => Set<MissionOfficerAssignment>();
        public DbSet<MissionClientSample> MissionClientSamples => Set<MissionClientSample>();
        public DbSet<AuditFinding> AuditFindings => Set<AuditFinding>();
        public DbSet<AuditAttachment> AuditAttachments => Set<AuditAttachment>();
        public DbSet<AuditorDelegation> AuditorDelegations => Set<AuditorDelegation>();
        public DbSet<DailyAttendance> DailyAttendances => Set<DailyAttendance>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<TreasuryAudit> TreasuryAudits => Set<TreasuryAudit>();
        public DbSet<DocumentaryAudit> DocumentaryAudits => Set<DocumentaryAudit>();
        public DbSet<AdministrativeChecklistItem> AdministrativeChecklistItems => Set<AdministrativeChecklistItem>();
        public DbSet<MissionAdministrativeAudit> MissionAdministrativeAudits => Set<MissionAdministrativeAudit>();
        #endregion

        #region OnModelCreating
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // =========================================================================
            // 1. Department (Self-Referencing & Hierarchy)
            // =========================================================================
            builder.Entity<Department>(entity =>
            {
                entity.HasOne(d => d.ParentDepartment)
                      .WithMany(d => d.SubDepartments)
                      .HasForeignKey(d => d.ParentDepartmentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 2. ApplicationUser Relationships
            // =========================================================================
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.HasOne(u => u.Department)
                      .WithMany(d => d.Users)
                      .HasForeignKey(u => u.DepartmentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable("Auditors");
            });

            // =========================================================================
            // 3. Region, Governorate & Branch Geofencing
            // =========================================================================
            builder.Entity<Governorate>(entity =>
            {
                entity.HasOne(g => g.Region)
                      .WithMany(r => r.Governorates)
                      .HasForeignKey(g => g.RegionId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Branch>(entity =>
            {
                entity.HasIndex(b => b.BranchCode).IsUnique();

                entity.HasOne(b => b.Governorate)
                      .WithMany(g => g.Branches)
                      .HasForeignKey(b => b.GovernorateId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(b => b.Latitude).HasPrecision(18, 8);
                entity.Property(b => b.Longitude).HasPrecision(18, 8);
            });

            // =========================================================================
            // 4. Operations Officer & Customer
            // =========================================================================
            builder.Entity<BranchOperationsOfficer>(entity =>
            {
                entity.HasOne(boo => boo.Branch)
                      .WithMany(b => b.OperationsOfficers)
                      .HasForeignKey(boo => boo.BranchId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Customer>(entity =>
            {
                entity.HasIndex(c => c.AccountNumber).IsUnique();

                entity.HasOne(c => c.OperationsOfficer)
                      .WithMany(oo => oo.Customers)
                      .HasForeignKey(c => c.OperationsOfficerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 5. Regional Directive
            // =========================================================================
            builder.Entity<RegionalDirective>(entity =>
            {
                entity.HasKey(rd => rd.Id);

                entity.Property(rd => rd.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(rd => rd.Description)
                      .IsRequired();

                entity.Property(rd => rd.Status)
                      .HasConversion<int>();

                entity.HasOne(rd => rd.Region)
                      .WithMany(r => r.RegionalDirectives)
                      .HasForeignKey(rd => rd.RegionId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(rd => rd.RegionalManager)
                      .WithMany()
                      .HasForeignKey(rd => rd.RegionalManagerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(rd => new { rd.RegionId, rd.Status });
                entity.HasIndex(rd => rd.RegionalManagerId);

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_RegionalDirective_DateRange",
                    "[EndDate] >= [StartDate]"));
            });

            // =========================================================================
            // 6. إعدادات جدول AuditMission
            // =========================================================================
            builder.Entity<AuditMission>(entity =>
            {
                entity.HasKey(m => m.Id);

                entity.HasOne(m => m.Branch)
                      .WithMany(b => b.AuditMissions)
                      .HasForeignKey(m => m.BranchId)
                      .OnDelete(DeleteBehavior.Restrict);

                // ربط صريح ومباشر مع RegionalDirective
                entity.HasOne(m => m.RegionalDirective)
                      .WithMany(rd => rd.Missions)
                      .HasForeignKey(m => m.RegionalDirectiveId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(m => m.Findings)
                      .WithOne(f => f.Mission)
                      .HasForeignKey(f => f.MissionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany<AuditAttachment>()
                      .WithOne(a => a.Mission)
                      .HasForeignKey(a => a.MissionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(m => m.Type).HasConversion<int>();
                entity.Property(m => m.Status).HasConversion<int>();
                entity.HasIndex(m => new { m.RegionalDirectiveId, m.Status });
            });
            // =========================================================================
            // 7. Join Tables (MissionAuditor & MissionOfficerAssignment)
            // =========================================================================
            builder.Entity<MissionAuditor>(entity =>
            {
                entity.HasKey(ma => new { ma.MissionId, ma.AuditorId });

                entity.HasOne(ma => ma.Mission)
                      .WithMany(m => m.MissionAuditors)
                      .HasForeignKey(ma => ma.MissionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ma => ma.Auditor)
                      .WithMany(u => u.MissionAuditors)
                      .HasForeignKey(ma => ma.AuditorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<MissionOfficerAssignment>(entity =>
            {
                entity.HasOne(moa => moa.Mission)
                      .WithMany(m => m.OfficerAssignments)
                      .HasForeignKey(moa => moa.MissionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(moa => moa.OperationsOfficer)
                      .WithMany(oo => oo.MissionAssignments)
                      .HasForeignKey(moa => moa.OperationsOfficerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(moa => moa.AssignedAuditor)
                      .WithMany(u => u.MissionOfficerAssignments)
                      .HasForeignKey(moa => moa.AssignedAuditorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 8. MissionClientSample
            // =========================================================================
            builder.Entity<MissionClientSample>(entity =>
            {
                entity.HasOne(mcs => mcs.Mission)
                      .WithMany(m => m.ClientSamples)
                      .HasForeignKey(mcs => mcs.MissionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(mcs => mcs.Customer)
                      .WithMany(c => c.MissionSamples)
                      .HasForeignKey(mcs => mcs.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(mcs => mcs.AssignedAuditor)
                      .WithMany(u => u.AssignedClientSamples)
                      .HasForeignKey(mcs => mcs.AssignedAuditorId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.Property(mcs => mcs.Status).HasConversion<int>();
                entity.Property(mcs => mcs.VisitLatitude).HasPrecision(18, 8);
                entity.Property(mcs => mcs.VisitLongitude).HasPrecision(18, 8);
            });

            // =========================================================================
            // 9. إعدادات جدول AuditFinding
            // =========================================================================
            builder.Entity<AuditFinding>(entity =>
            {
                entity.HasKey(f => f.Id);

                // ربط المخالفة بالعميل في العينة
                entity.HasOne(f => f.MissionClientSample)
                      .WithMany(mcs => mcs.Findings)
                      .HasForeignKey(f => f.MissionClientSampleId)
                      .OnDelete(DeleteBehavior.Restrict);

                // السمسار (اختياري)
                entity.HasOne(f => f.Broker)
                      .WithMany(b => b.Findings)
                      .HasForeignKey(f => f.BrokerId)
                      .OnDelete(DeleteBehavior.SetNull);

                // أخصائي الحالة الأساسي (اختياري)
                entity.HasOne(f => f.OperationsOfficer)
                      .WithMany()
                      .HasForeignKey(f => f.OperationsOfficerId)
                      .OnDelete(DeleteBehavior.Restrict);

                // موظف العمليات البديل (اختياري)
                entity.HasOne(f => f.AlternativeOperationsOfficer)
                      .WithMany()
                      .HasForeignKey(f => f.AlternativeOperationsOfficerId)
                      .OnDelete(DeleteBehavior.Restrict);

                // المراجع الذي قام بالإنشاء
                entity.HasOne(f => f.CreatedByAuditor)
                      .WithMany()
                      .HasForeignKey(f => f.CreatedByAuditorId)
                      .OnDelete(DeleteBehavior.Restrict);

                // العلاقة مع المرفقات الخاصة بالمخالفة (Restrict لتفادي مسارات الحذف المزدوجة)
                entity.HasMany(f => f.Attachments)
                      .WithOne(a => a.AuditFinding)
                      .HasForeignKey(a => a.AuditFindingId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(f => f.Severity).HasConversion<int>();
                entity.Property(f => f.Status).HasConversion<int>();
            });

            // =========================================================================
            // 10. إعدادات جدول AuditFindingViolation (جدول الوسيط بين المخالفة وأنواعها)
            // =========================================================================
            builder.Entity<AuditFindingViolation>(entity =>
            {
                // 👈 تعريف المفتاح المركب (Composite Primary Key) للجدول الوسيط
                entity.HasKey(fav => new { fav.AuditFindingId, fav.ViolationId });

                // العلاقة مع جدول AuditFinding
                entity.HasOne(fav => fav.AuditFinding)
                      .WithMany(f => f.FindingViolations)
                      .HasForeignKey(fav => fav.AuditFindingId)
                      .OnDelete(DeleteBehavior.Cascade);

                // العلاقة مع جدول Violation
                entity.HasOne(fav => fav.Violation)
                      .WithMany(v => v.FindingViolations)
                      .HasForeignKey(fav => fav.ViolationId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 11. إعدادات جدول AuditAttachment
            // =========================================================================
            builder.Entity<AuditAttachment>(entity =>
            {
                entity.HasKey(a => a.Id);

                // العلاقة الإجبارية مع المهمة
                entity.HasOne(a => a.Mission)
                      .WithMany()
                      .HasForeignKey(a => a.MissionId)
                      .OnDelete(DeleteBehavior.Cascade);

                // العلاقة الاختيارية مع المخالفة الميدانية
                entity.HasOne(a => a.AuditFinding)
                      .WithMany(f => f.Attachments)
                      .HasForeignKey(a => a.AuditFindingId)
                      .OnDelete(DeleteBehavior.Restrict);

                // المستخدم الذي قام بالرفع
                entity.HasOne(a => a.UploadedByUser)
                      .WithMany()
                      .HasForeignKey(a => a.UploadedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 12. إعدادات جدول DocumentaryAudit (الفحص المستندي)
            // =========================================================================
            builder.Entity<DocumentaryAudit>(entity =>
            {
                entity.HasKey(d => d.Id);

                // 👈 إنشاء Unique Index مركب (ممنوع تكرار نفس العميل في نفس المهمة)
                entity.HasIndex(d => new { d.MissionId, d.MissionClientSampleId })
                      .IsUnique();

                // العلاقات
                entity.HasOne(d => d.Mission)
                      .WithMany() // أو WithMany(m => m.DocumentaryAudits) لو ضفتها في AuditMission
                      .HasForeignKey(d => d.MissionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.MissionClientSample)
                      .WithMany()
                      .HasForeignKey(d => d.MissionClientSampleId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.CreatedByAuditor)
                      .WithMany()
                      .HasForeignKey(d => d.CreatedByAuditorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 13. AuditorDelegation
            // =========================================================================
            builder.Entity<AuditorDelegation>(entity =>
            {
                entity.HasKey(d => d.Id);

                entity.Property(d => d.Reason)
                      .IsRequired()
                      .HasMaxLength(500);

                entity.HasOne(d => d.Delegator)
                      .WithMany(u => u.DelegationsGiven)
                      .HasForeignKey(d => d.DelegatorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Delegatee)
                      .WithMany(u => u.DelegationsReceived)
                      .HasForeignKey(d => d.DelegateeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.TargetRegion)
                      .WithMany()
                      .HasForeignKey(d => d.TargetRegionId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(d => d.Status).HasConversion<int>();

                entity.HasIndex(d => new { d.DelegateeId, d.TargetRegionId, d.StartDate, d.EndDate });
                entity.HasIndex(d => new { d.Status, d.StartDate, d.EndDate });

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_AuditorDelegation_DateRange",
                    "[EndDate] >= [StartDate]"));
            });

            // =========================================================================
            // 14. Daily Attendance (Branch-based Check-in / Permission only)
            // =========================================================================
            builder.Entity<DailyAttendance>(entity =>
            {
                entity.HasKey(da => da.Id);

                // منع تكرار نفس النوع (حضور أو إذن) لنفس المراجع في نفس اليوم
                entity.HasIndex(da => new { da.AuditorId, da.AttendanceDate, da.Type })
                      .IsUnique();

                entity.HasIndex(da => new { da.BranchId, da.AttendanceDate });

                entity.Property(da => da.Type).HasConversion<int>();

                entity.HasOne(da => da.Auditor)
                      .WithMany(u => u.Attendances)
                      .HasForeignKey(da => da.AuditorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(da => da.Branch)
                      .WithMany()
                      .HasForeignKey(da => da.BranchId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(da => da.Latitude).HasPrecision(18, 8);
                entity.Property(da => da.Longitude).HasPrecision(18, 8);
            });

            // =========================================================================
            // 15.UserRegion (Many-to-Many Relationship)
            // =========================================================================
            builder.Entity<UserRegion>()
                .HasKey(ur => new { ur.UserId, ur.RegionId });
            // =========================================================================
            // 16. إعدادات جدول TreasuryAudit (جرد الخزينة)
            // =========================================================================
            builder.Entity<TreasuryAudit>(entity =>
            {
                entity.HasKey(t => t.Id);

                // العلاقة مع المهمة (لو المهمة اتمسحت، الجرد يتحذف معاها)
                entity.HasOne(t => t.Mission)
                      .WithMany() // أو WithMany(m => m.TreasuryAudits) لو ضفتها في AuditMission
                      .HasForeignKey(t => t.MissionId)
                      .OnDelete(DeleteBehavior.Cascade);

                // المراجع المسؤول عن الجرد
                entity.HasOne(t => t.CreatedByAuditor)
                      .WithMany()
                      .HasForeignKey(t => t.CreatedByAuditorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 17. إعدادات جدول MissionAdministrativeAudit (الفحص الإداري للفرع)
            // =========================================================================
            builder.Entity<MissionAdministrativeAudit>(entity =>
            {
                entity.HasKey(ma => ma.Id);

                // 👈 منع تكرار نفس بند الـ Checklist لنفس المهمة مرتين (Unique Index مركب)
                entity.HasIndex(ma => new { ma.MissionId, ma.ChecklistItemId }).IsUnique();

                // العلاقة مع المهمة
                entity.HasOne(ma => ma.Mission)
                      .WithMany() // أو WithMany(m => m.AdministrativeAudits)
                      .HasForeignKey(ma => ma.MissionId)
                      .OnDelete(DeleteBehavior.Cascade);

                // العلاقة مع بند الـ Checklist الثابت
                entity.HasOne(ma => ma.ChecklistItem)
                      .WithMany()
                      .HasForeignKey(ma => ma.ChecklistItemId)
                      .OnDelete(DeleteBehavior.Restrict);

                // المراجع الإداري المسؤول
                entity.HasOne(ma => ma.CreatedByAuditor)
                      .WithMany()
                      .HasForeignKey(ma => ma.CreatedByAuditorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 18. إعدادات جدول AdministrativeChecklistItem (البنود الثابتة للإداري)
            // =========================================================================
            builder.Entity<AdministrativeChecklistItem>(entity =>
            {
                entity.HasKey(aci => aci.Id);

                // تأكيد أن اسم البند والإدارة إجباريين ومحدودين بطول معين
                entity.Property(aci => aci.Department).IsRequired().HasMaxLength(100);
                entity.Property(aci => aci.ItemName).IsRequired().HasMaxLength(250);
            });
        }
        #endregion
    }
}