namespace LegalFlow.Infrastructure.AI.Helpers;

public static class PromptFieldNames
{
    public static string ToArabic(string key)
    {
        return key switch
        {
            "companyName" => "اسم الشركة",
            "companyAddress" => "عنوان الشركة",
            "employeeName" => "اسم الموظف",
            "employeeAddress" => "عنوان الموظف",
            "nationalId" => "الرقم القومي",
            "salary" => "الراتب الأساسي",
            "jobTitle" => "المسمى الوظيفي",
            "department" => "القسم",
            "workLocation" => "مكان العمل",
            "benefits" => "المزايا",
            "allowances" => "البدلات",
            "workingHours" => "ساعات العمل",
            "workingDays" => "أيام العمل",
            "probationPeriod" => "مدة التجربة",
            _ => key
        };
    }
}