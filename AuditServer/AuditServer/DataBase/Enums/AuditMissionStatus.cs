namespace AuditServer.DataBase.Enums
{
    // حالة مهمة المراجعة الميدانية
    public enum AuditMissionStatus
    {
        DraftByAuditor = 1,          // مسودة مع المراجع (يقدر يعدل براحته)
        SubmittedToTeamLeader = 2,   // معلقة عند رئيس الفريق
        ReturnedForRevision = 3,     // مرفوضة/مرجعة للمراجع للتعديل
        ApprovedByTeamLeader = 4,    // معتمدة من رئيس الفريق (تقفل على المراجع)
        ApprovedByRegionalManager = 5, // معتمدة من الإقليمي (تقفل على رئيس الفريق)
        FullyApproved = 6            // معتمدة نهائياً من مدير الإدارة (تقفل على الجميع)
    }
}
