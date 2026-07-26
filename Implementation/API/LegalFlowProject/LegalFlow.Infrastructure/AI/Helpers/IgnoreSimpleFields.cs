namespace LegalFlow.Infrastructure.AI.Helpers;


public static class RagBypassFields
{
    public static readonly HashSet<string> SimpleFields =
    [
        "companyName",
        "companyAddress",
        "employeeName",
        "employeeAddress",
        "nationalId",
        "passportNumber",
        "phone",
        "email",

        "salary",
        "currency",

        "jobTitle",
        "department",
        "workLocation",
        "managerName",

        "startDate",
        "endDate",
        "birthDate",

        "companyRegistrationNumber",
        "taxNumber",
        "commercialRegister",

        "bankName",
        "bankAccount",
        "iban",
        "swiftCode",

        "website",
        "fax",
        "postalCode",
        "country",
        "city"
    ];
}