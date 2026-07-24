

namespace LegalFlow.Entities.Enums
{
    public enum AssignmentStatus
    {
        Pending,     // مستني موافقة (عميل) أو مستني قبول (محامي صغير لو حبينا نفس المنطق)
        Approved,    // (للعميل) وافق
        Rejected,    // (للعميل) رفض
        Active,      // شغالة فعليًا (تعيين محامي مباشر بدون حاجة لموافقة)
        Unassigned   // اتشالت لاحقًا
    }
}
