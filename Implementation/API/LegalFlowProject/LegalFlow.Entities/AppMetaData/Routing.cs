namespace LegalFlow.Entities.AppMetaData;

public static class Routing
{
    public const string root = "api";
    public const string version1 = "V1";
    public const string Rule = $"{root}/{version1}";

    public const string add = "add";

    public const string getById = "get-by-id/{id}";
    public const string getAll = "get-all";
    public const string paginated = "paginated";

    public const string edit = "edit";

    public const string delete = "delete/{id}";

    #region Clients 

    #region Chat AI
    public static class ClientAIChatRouting
    {
        public const string Prefix = $"{Rule}/ClientAIChat";

        public const string CreateConversation = $"{Prefix}/create-conversation";
        public const string SendMessage = $"{Prefix}/send-message";
        public const string AnalyzeDocument = $"{Prefix}/analyze-document";
        public const string GetClientConversations = $"{Prefix}/client";
        public const string GetConversationMessages = $"{Prefix}/{{conversationId:guid}}/messages";
        public const string GetClientDocuments = $"{Prefix}/client/documents";
        public const string Delete = $"{Prefix}/{delete}";
    }
    #endregion

    #endregion
    #region Lawyers 
    public static class LawyerChatAIDocumentRouting
    {
        public const string Prefix = $"{Rule}/LawyerChatAI";

        public const string Chat = $"{Prefix}/chat";
        public const string NewChat = $"{Prefix}/start-new-chat";
        public const string GetAll = $"{Prefix}/{getAll}";
        public const string GetById = $"{Prefix}/{getById}/messages";
        public const string Delete = $"{Prefix}/{delete}";
    }
    #endregion

    #region Documents
    public static class DocumentRouting
    {
        public const string Prefix = $"{Rule}/Document";

        public const string Add = $"{Prefix}/{add}";
        public const string AddDocumentByLawyer = $"{Prefix}/add-documents-by-lawyer";

        public const string Upload = $"{Prefix}/upload";
        public const string Export = $"{Prefix}/export";
        public const string GetByCaseId = $"{Prefix}/case/" + "{caseId}";
        public const string GetByLawyerId = Prefix + "/get-by-lawyer/{categoryId}";
        public const string GetDocumentsByLawyerId = Prefix + "/lawyer/{lawyerId}";
        public const string GetLawyerCaseDocumentList = Prefix + "/get-lawyer-case-document-list";
        public const string GetDocumentJsonById = $"{Prefix}/get-document-json-by-id";

        public const string GetById = $"{Prefix}/{getById}";
        public const string GetFile = Prefix + "/{id}/file";
        public const string Paginated = $"{Prefix}/{paginated}";

        public const string Edit = $"{Prefix}/{edit}";
        public const string ImproveSections = $"{Prefix}/improve-sections";
        public const string GenerateDocument = $"{Prefix}/generate-document";

        public const string Delete = $"{Prefix}/{delete}";
        public const string UploadByAzure = $"{Prefix}/upload-azure";
        public const string DeleteFromQdrant = $"{Prefix}/{delete}/qdrant";
        public const string DeleteCaseDocument = Prefix + "/{id}/case-doc";
    }
    public static class DocumentCategoryRouting
    {
        public const string Prefix = $"{Rule}/DocumentCategory";

        public const string Add = $"{Prefix}/{add}";


        public const string GetAll = $"{Prefix}/{getAll}";
        public const string GetById = $"{Prefix}/{getById}";
        public const string Paginated = $"{Prefix}/{paginated}";

        public const string Edit = $"{Prefix}/{edit}";

        public const string Delete = $"{Prefix}/{delete}";
    }
    public static class DocumentAnalysisyRouting
    {
        public const string Prefix = $"{Rule}/DocumentAnalysis";

        public const string Add = $"{Prefix}/{add}";
        public const string Analyze = $"{Prefix}/analyze";

        public const string GetAll = $"{Prefix}/{getAll}";
        public const string GetById = $"{Prefix}/{getById}";
        public const string Paginated = $"{Prefix}/{paginated}";

        public const string Edit = $"{Prefix}/{edit}";

        public const string Delete = $"{Prefix}/{delete}";
    }

    #endregion

    #region AIAgentRAGC
    public static class AIAgentRAGRouting
    {
        private const string Prefix = Rule + "/AIAgentRAG";
        public const string IndexCase = Prefix + "/index-case/{caseId}";
        public const string Search = Prefix + "/search";
        public const string SearchDocuments = Prefix + "/search-documents";
        public const string Reindex = Prefix + "/reindex";
    }
    public static class AIUsageRouting
    {
        private const string Prefix = Rule + "/AIUsage";
        public const string Status = Prefix + "/status";
    }

    #endregion

    #region Auth
    public static class ExternalLoginRouting
    {
        //api/V1/ExternalLogin/external-login?provider=Google
        public const string Prefix = Rule + "/ExternalLogin";
        public const string ExternalLogin = Prefix + "/external-login";
        public const string ExternalResponse = Prefix + "/external-response";
    }
    public static class ApplicationUserRouting
    {
        public const string Prefix = Rule + "/User";
        public const string Create = Prefix + "/Create";
        public const string Paginated = Prefix + "/Paginated";
        public const string GetByID = Prefix + "get-by-id";
        public const string Edit = Prefix + "/Edit";
        public const string Delete = Prefix + "/{id}";
        public const string ChangePassword = Prefix + "/Change-Password";
        public const string ResetPassword = Prefix + "/Reset-Password";

        public const string UploadProfileImage = Prefix + "/profile/upload-image";

        public const string UpdateProfileImage = Prefix + "/profile/update-image";

    }
    public static class Authentication
    {
        public const string Prefix = Rule + "/Authentication";
        public const string SignIn = Prefix + "/SignIn";
        public const string Logout = Prefix + "/Logout";
        public const string Login = Prefix + "/Login";
        public const string RefreshToken = Prefix + "/refresh-token";
        public const string ValidateToken = Prefix + "/validate-token";
        //public const string ConfirmEmail = "/Api/Authentication/ConfirmEmail";
        public const string ConfirmEmail = Prefix + "/ConfirmEmail";
        public const string SendResetPasswordCode = Prefix + "/SendResetPasswordCode";
        public const string ConfirmResetPasswordCode = Prefix + "/ConfirmResetPasswordCode";
        public const string ResetPassword = Prefix + "/ResetPassword";
        public const string UpgradeToClient = Prefix + "/upgrade-to-client";

    }
    public static class AuthorizationRouting
    {
        public const string Prefix = Rule + "AuthorizationRouting";
        public const string Roles = Prefix + "/Roles";
        public const string Claims = Prefix + "/Claims";
        public const string Create = Roles + "/Create";
        public const string Edit = Roles + "/Edit";
        public const string Delete = Roles + "/Delete/{id}";
        public const string RoleList = Roles + "/Role-List";
        public const string GetRoleById = Roles + "/Role-By-Id/{id}";
        public const string ManageUserRoles = Roles + "/Manage-User-Roles/{userId}";
        public const string ManageUserClaims = Claims + "/Manage-User-Claims/{userId}";
        public const string UpdateUserRoles = Roles + "/Update-User-Roles";
        public const string UpdateUserClaims = Claims + "/Update-User-Claims";
    }

    #endregion

    public static class EmailsRoute
    {
        public const string Prefix = Rule + "EmailsRoute";
        public const string SendEmail = Prefix + "/SendEmail";
    }

    public static class CaseRouting
    {
        public const string Prefix = $"{Rule}/Case";
        public const string Add = $"{Prefix}/{add}";
        public const string GetById = $"{Prefix}/{getById}";
        public const string GetAllCasesForLawyer = $"{Prefix}/get-all-cases-for-lawyer";
        public const string Paginated = $"{Prefix}/{paginated}";
        public const string Edit = $"{Prefix}/{edit}";
        public const string Delete = $"{Prefix}/{delete}";
        public const string Details = $"{Prefix}/{getById}/details";
        public const string Statistic = $"{Prefix}/Statistic";

        public const string Unassign = $"{Prefix}/unassign";
        public const string MyActiveCases = $"{Prefix}/my-active-cases/{{lawyerId}}";

        public const string MyCases = $"{Prefix}/client/my-cases";
        public const string LawyerMyCases = $"{Prefix}/lawyer/my-cases";
        public const string LawyerStatistic = $"{Prefix}/lawyer/statistics";


        public const string ClientDetails = Prefix + "/client/details/{caseId}";
    }
    public static class AdminRouting
    {
        public const string Prefix = $"{Rule}/Admin";
        public const string Add = $"{Prefix}/{add}";
        public const string GetById = $"{Prefix}/{getById}";
        public const string Search = $"{Prefix}/search";
        public const string Paginated = $"{Prefix}/{paginated}";
        public const string Edit = $"{Prefix}/{edit}";
        public const string UploadLawFile = $"{Prefix}/upload-law-file";
        public const string ChangeLawyerStatus = Prefix + "/users/{userId}/change-status";
    }
    public static class ClientRouting
    {
        public const string Prefix = $"{Rule}/Client";
        public const string Add = $"{Prefix}/{add}";
        public const string GetById = $"{Prefix}/{getById}";
        public const string Search = $"{Prefix}/search";
        public const string Paginated = $"{Prefix}/{paginated}";
        public const string Edit = $"{Prefix}/{edit}";
        public const string ConfirmInvite = $"{Prefix}/confirm-invite";
        public const string ChangePassword = $"{Prefix}/change-password";
    }


    public static class SubLawyerRouting
    {
        public const string Prefix = $"{Rule}/SubLawyer";
        public const string Add = $"{Prefix}/{add}";
        public const string changeStatus = $"{Prefix}/change-status";
        public const string GetAll = $"{Prefix}/{getAll}";
        public const string Edit = $"{Prefix}/{edit}/{{id}}";
        public const string Delete = $"{Prefix}/{delete}";
    }

    public static class CaseAssignmentRouting
    {
        public const string Prefix = $"{Rule}/CaseAssignment";
        public const string AssignLawyer = $"{Prefix}/assign-lawyer";
        public const string AssignClient = $"{Prefix}/assign-client";
        public const string Respond = $"{Prefix}/respond";           // العميل يوافق/يرفض
        public const string Unassign = $"{Prefix}/{delete}";
        public const string GetClientsByCaseId = $"{Prefix}/clients/" + "{caseId}";
        public const string GetLawyersByCaseId = $"{Prefix}/lawyers/" + "{caseId}";
    }
    public static class CasePartyRouting
    {
        public const string Prefix = $"{Rule}/CaseParty";
        public const string Add = $"{Prefix}/{add}";
        public const string Edit = $"{Prefix}/{edit}";
        public const string Delete = $"{Prefix}/{delete}";
        public const string GetByCaseId = $"{Prefix}/case/" + "{caseId}";
        public const string Details = $"{Prefix}/{getById}/details";
    }

    public static class ClaimRouting
    {
        public const string Prefix = $"{Rule}/Claim";
        public const string Add = $"{Prefix}/{add}";
        public const string Edit = $"{Prefix}/{edit}";
        public const string GetByCaseId = $"{Prefix}/case/" + "{caseId}";
    }

    public static class CourtSessionRouting
    {
        public const string Prefix = $"{Rule}/CourtSession";
        public const string Add = $"{Prefix}/{add}";
    }


    public static class CourtRouting
    {
        public const string Prefix = $"{Rule}/Court";
        public const string Add = $"{Prefix}/{add}";
        public const string Edit = $"{Prefix}/{edit}";
        public const string GetByCaseId = $"{Prefix}/case/" + "{caseId}";
        public const string AssignToCase = Prefix + "/assign-to-case";
    }

    public static class SessionRouting
    {
        public const string Prefix = $"{Rule}/Session";

        public const string Add = $"{Prefix}/{add}";
        public const string sendDeminders = $"{Prefix}/send-reminders";

        public const string GetByCaseId = $"{Prefix}/case/" + "{caseId}";

        public const string Calendar = $"{Prefix}/calendar";
        public const string GetById = $"{Prefix}/get-by-id/{{id}}";
        public const string Edit = $"{Prefix}/edit";
        public const string Delete = $"{Prefix}/{delete}";
    }
    public static class NotificationRouting
    {
        public const string Prefix = $"{Rule}/Notification";
        public const string GetMine = $"{Prefix}/mine";
        public const string MarkAsRead = $"{Prefix}/mark-read/{{id}}";
    }


    public static class LawyerRoute
    {
        public const string Prefix = Rule + "/Lawyer";
        public const string LawyerSummery = Prefix + "/LawyerSummery";
        public const string LawyerDetails = Prefix + "/LawyerDetails";
        public const string LawyersList = Prefix + "/LawyersList";
        public const string GetById = Prefix + $"/GetById/{{id}}";
        public const string Update = Prefix + $"/Update/{{id}}";
        public const string ChangeStatus = Prefix + $"/ChangeStatus";
        public const string GetAll = Prefix + $"/GetAll";
        public const string GetAllWithSearch = Prefix + $"/GetAllWithSearch";
        public const string GetAllWithFilters = Prefix + $"/GetAllWithFilters";
        public const string Delete = Prefix + "/{id}";



    }
    public static class SpecializationRoute
    {
        public const string Prefix = Rule + "/Specialization";
        public const string GetAll = Prefix + "/GetAll";
    }
    public static class ClientChatRoute
    {
        private const string Root = Rule + "/ClientChat";

        public const string SendMessage = Root + "/Messages";

        public const string GetMessages = Root + "messages/{receiverId:guid}";

        public const string MarkMessagesAsRead = Root + "/read/{receiverId:guid}";


        public const string GetChatList = Root + "/chat-list";

        public const string GetConversationMessages = Root + "/Conversations/{conversationId:guid}/Messages";

        public const string GetChatUser = Root + "/chat-user/{userId:guid}";

        public const string StartConversation = Root + "/start-conversation";

        public const string UnreadCount = Root + "/unread-count";
    }
    public static class ConsultationRouting
    {
        public const string Prefix = $"{Rule}/Consultation";
        public const string Add = $"{Prefix}/add";
        public const string Respond = $"{Prefix}/respond";
        public const string GetMine = $"{Prefix}/mine";
        public const string GetById = $"{Prefix}/{{id}}";
        public const string AddFee = $"{Prefix}/add-fee";
        public const string MyFee = $"{Prefix}/my-fees";
        public const string GetLawyerFees = $"{Prefix}/fees/{{lawyerId}}";
        public const string UpdateStatus = $"{Prefix}/update-status";
    }
    public static class ReviewRouting
    {
        public const string Prefix = $"{Rule}/Review";
        public const string Create = $"{Prefix}/create";
        public const string Update = $"{Prefix}/update/{{id}}";
        public const string Delete = $"{Prefix}/delete/{{id}}";


    }
    public static class ReportRouting
    {
        public const string Prefix = $"{Rule}/Report";
        public const string GetEmbedConfig = $"{Prefix}/embed-config";
    }
    public static class SubscriptionRouting
    {
        public const string Prefix = $"{Rule}/Subscription";

        // User
        public const string GetPlans =
            $"{Prefix}/plans";

        public const string GetUserSubscription =
            $"{Prefix}/me";

        public const string GetMySubscriptionDetails =
            $"{Prefix}/me/details";

        public const string AssignFreePlan =
            $"{Prefix}/assign-free";


        // Admin
        public const string CreatePlan =
            $"{Prefix}/admin/plans";

        public const string UpdatePlan =
            $"{Prefix}/admin/plans/{{planId}}";

        public const string ActivatePlan =
            $"{Prefix}/admin/plans/{{planId}}/activate";

        public const string DeactivatePlan =
            $"{Prefix}/admin/plans/{{planId}}/deactivate";

        public const string CreateCheckout =
            $"{Prefix}/checkout";

        public const string StripeWebhook =
            $"{Prefix}/stripe/webhook";

        public const string ConfirmCheckout =
            $"{Prefix}/checkout/confirm";

        public const string GetMyInvoices =
            $"{Prefix}/invoices";
    }
    public static class AiRouting
    {
        public const string Prefix = $"{Rule}/AI";

        public const string Test =
            $"{Prefix}/test";
    }
}
