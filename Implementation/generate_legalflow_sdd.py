#!/usr/bin/env python3
"""LegalFlow Software Design Document Generator"""

from docx import Document
from docx.shared import Pt, Cm, RGBColor, Inches
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml.ns import nsdecls
from docx.oxml import parse_xml

OUTPUT = "LegalFlow_Software_Design_Document.docx"

DARK_BLUE = RGBColor(0x2E, 0x40, 0x57)
MID_BLUE = RGBColor(0x55, 0x6B, 0x82)
WHITE = RGBColor(0xFF, 0xFF, 0xFF)
LIGHT_BG = RGBColor(0xF1, 0xF5, 0xF9)
DARK_TEXT = RGBColor(0x1E, 0x29, 0x3B)
GRAY_TEXT = RGBColor(0x64, 0x74, 0x8B)
CODE_BG = RGBColor(0xF8, 0xFA, 0xFC)

def setup_styles(doc):
    style = doc.styles["Normal"]
    style.font.name = "Calibri"
    style.font.size = Pt(10.5)
    style.paragraph_format.space_after = Pt(4)
    style.paragraph_format.line_spacing = 1.15
    for level in range(1, 4):
        hs = doc.styles[f"Heading {level}"]
        hs.font.color.rgb = DARK_BLUE
        hs.font.name = "Calibri"
    if "Code" not in [s.name for s in doc.styles]:
        code_style = doc.styles.add_style("Code", 1)
        code_style.font.name = "Consolas"
        code_style.font.size = Pt(9)
        code_style.paragraph_format.space_after = Pt(2)
        code_style.paragraph_format.line_spacing = 1.0

def set_cell_shading(cell, color_hex):
    shading = parse_xml(f'<w:shd {nsdecls("w")} w:fill="{color_hex}"/>')
    cell._tc.get_or_add_tcPr().append(shading)

def add_table(doc, headers, rows, col_widths=None):
    table = doc.add_table(rows=1 + len(rows), cols=len(headers))
    table.style = "Table Grid"
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    hdr = table.rows[0]
    for i, h in enumerate(headers):
        cell = hdr.cells[i]
        cell.text = ""
        p = cell.paragraphs[0]
        run = p.add_run(h)
        run.bold = True
        run.font.size = Pt(9)
        run.font.color.rgb = WHITE
        run.font.name = "Calibri"
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        set_cell_shading(cell, "2E4057")
    for r_idx, row_data in enumerate(rows):
        row = table.rows[1 + r_idx]
        for c_idx, val in enumerate(row_data):
            cell = row.cells[c_idx]
            cell.text = ""
            p = cell.paragraphs[0]
            run = p.add_run(str(val))
            run.font.size = Pt(8.5)
            run.font.name = "Calibri"
            if r_idx % 2 == 1:
                set_cell_shading(cell, "E8EDF2")
    if col_widths:
        for i, w in enumerate(col_widths):
            for row in table.rows:
                row.cells[i].width = Cm(w)
    doc.add_paragraph("")
    return table

def add_bullets(doc, items, size=Pt(10)):
    for item in items:
        p = doc.add_paragraph(item, style="List Bullet")
        for run in p.runs:
            run.font.size = size

def add_code_block(doc, code_text):
    for line in code_text.strip().split("\n"):
        p = doc.add_paragraph()
        p.paragraph_format.space_after = Pt(0)
        p.paragraph_format.space_before = Pt(0)
        p.paragraph_format.line_spacing = 1.0
        run = p.add_run(line)
        run.font.name = "Consolas"
        run.font.size = Pt(8.5)
        run.font.color.rgb = DARK_TEXT
    doc.add_paragraph("")
def write_title_page(doc):
    for _ in range(6):
        doc.add_paragraph("")
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run("LegalFlow")
    run.bold = True
    run.font.size = Pt(36)
    run.font.color.rgb = DARK_BLUE
    p2 = doc.add_paragraph()
    p2.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run2 = p2.add_run("Software Design Document")
    run2.font.size = Pt(24)
    run2.font.color.rgb = MID_BLUE
    doc.add_paragraph("")
    doc.add_paragraph("")
    for line in [
        "Version: 1.0",
        "Date: August 2026",
        "Team: JusticeTech",
        "Classification: ITI Graduation Project",
    ]:
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        run = p.add_run(line)
        run.font.size = Pt(12)
        run.font.color.rgb = GRAY_TEXT
    doc.add_page_break()

def write_toc(doc):
    doc.add_heading("Table of Contents", level=1)
    items = [
        "1. Introduction",
        "2. System Architecture",
        "3. Technology Stack",
        "4. Domain Model",
        "5. Enumerations",
        "6. API Reference",
        "7. AI/RAG Pipeline",
        "8. Real-time Communication",
        "9. Frontend Architecture",
        "10. Database Design",
        "11. CQRS Pattern with MediatR",
        "12. Deployment and Security",
    ]
    for item in items:
        p = doc.add_paragraph(item)
        p.paragraph_format.space_after = Pt(2)
    doc.add_page_break()

def write_section1(doc):
    doc.add_heading("1. Introduction", level=1)
    doc.add_heading("1.1 Purpose", level=2)
    doc.add_paragraph(
        "This Software Design Document (SDD) describes the technical architecture, "
        "domain model, API design, AI pipeline, and implementation details of the "
        "LegalFlow platform. It serves as the primary technical reference for the "
        "development team, supervisors, and future maintainers."
    )
    doc.add_heading("1.2 Scope", level=2)
    doc.add_paragraph(
        "LegalFlow is an AI-powered legal technology platform for the Egyptian legal "
        "ecosystem. It covers case management, document management with OCR, AI-powered "
        "contract risk assessment, RAG-based legal research, real-time lawyer-client "
        "communication, consultation management, subscription billing, and cloud deployment."
    )
    doc.add_heading("1.3 Definitions", level=2)
    add_table(doc, ["Term", "Definition"], [
        ["RAG", "Retrieval-Augmented Generation - grounding AI responses in retrieved documents."],
        ["CQRS", "Command Query Responsibility Segregation - separating read/write operations."],
        ["MediatR", "Mediator pattern library for .NET, used for CQRS implementation."],
        ["Qdrant", "Open-source vector database for similarity search."],
        ["SignalR", "Microsoft library for real-time WebSocket communication."],
        ["OCR", "Optical Character Recognition - extracting text from images/PDFs."],
        ["TPT", "Table-Per-Type inheritance strategy in Entity Framework Core."],
        ["EF Core", "Entity Framework Core - .NET ORM for database access."],
        ["JWT", "JSON Web Token - stateless authentication token."],
        ["Clean Architecture", "Architecture pattern separating Domain, Application, Infrastructure, and Presentation."],
    ], [3, 14])
    doc.add_heading("1.4 References", level=2)
    add_bullets(doc, [
        "ASP.NET Core Documentation: https://docs.microsoft.com/aspnet/core",
        "Angular Documentation: https://angular.dev",
        "Entity Framework Core: https://docs.microsoft.com/ef/core",
        "MediatR Library: https://github.com/jbogard/MediatR",
        "Qdrant Documentation: https://qdrant.tech/documentation",
        "SignalR Documentation: https://docs.microsoft.com/aspnet/core/signalr",
        "OpenAI API Reference: https://platform.openai.com/docs",
    ])
    doc.add_page_break()
def write_section2(doc):
    doc.add_heading("2. System Architecture", level=1)
    doc.add_heading("2.1 Architecture Overview", level=2)
    doc.add_paragraph(
        "LegalFlow follows Clean Architecture with four distinct layers. Each layer has "
        "a single responsibility and depends only on inner layers. The outermost layer "
        "(Infrastructure) implements interfaces defined in the inner layers (Core/Entities)."
    )
    add_table(doc, ["Layer", "Assembly", "Responsibility", "Key Components"], [
        ["Presentation", "LegalFlow.API", "HTTP/WebSocket endpoints, middleware, Swagger", "Controllers, SignalR Hubs, JWT middleware, Swagger"],
        ["Business Logic", "LegalFlow.Core", "Domain logic, validation, orchestration", "CQRS Commands/Queries, Validators, AutoMapper, Behaviors"],
        ["Domain", "LegalFlow.Entities", "Core models, enums, contracts", "35+ Entity models, 26+ Enums, DTOs, Requests"],
        ["Infrastructure", "LegalFlow.Infrastructure", "Data access, AI, external services", "EF Core, Repositories, AI Pipeline, Qdrant, OpenAI, Tesseract"],
    ], [2.5, 3, 4, 7.5])

    doc.add_heading("2.2 Dependency Flow", level=2)
    add_code_block(doc, """
LegalFlow.API (Presentation)
    |
    v
LegalFlow.Core (Business Logic)
    |
    v
LegalFlow.Entities (Domain)

LegalFlow.Infrastructure (Data & AI)
    |
    implements interfaces from --> LegalFlow.Core
    """)
    doc.add_paragraph(
        "All dependencies point inward toward the Domain layer. Infrastructure implements "
        "interfaces defined in Core (e.g., IRepositoryManager, IAIManager). This allows "
        "swapping implementations (e.g., changing AI provider) without affecting business logic."
    )

    doc.add_heading("2.3 Solution Structure", level=2)
    add_code_block(doc, """
Implementation/
    API/LegalFlowProject/
        LegalFlow.API/            -- ASP.NET Core Web API
        LegalFlow.Core/           -- Business logic (CQRS/MediatR)
        LegalFlow.Entities/       -- Domain models, enums, DTOs
        LegalFlow.Infrastructure/ -- Data access, AI pipeline, repos
        postman/                  -- API collection (50+ requests)
    AI/
        ChatApp_RAG_Qdrant.Web/   -- Standalone Aspire RAG microservice
    Angular/Frontend/             -- Angular 21 SPA
    Db/
        SQLQuery1.sql             -- Seed scripts
    """)

    doc.add_heading("2.4 Cross-Cutting Concerns", level=2)
    add_table(doc, ["Concern", "Implementation"], [
        ["Authentication", "ASP.NET Identity + JWT Bearer + Refresh Tokens + OAuth"],
        ["Authorization", "Role-based (Admin, Lawyer, Sub-Lawyer, Client) via Claims"],
        ["Validation", "FluentValidation validators in MediatR pipeline (ValidationBehavior)"],
        ["Logging", "Serilog structured logging"],
        ["Error Handling", "Global exception middleware + standardized Response<T> wrapper"],
        ["Mapping", "AutoMapper profiles for entity-to-DTO conversions"],
        ["Caching", "AI response caching for repeated queries"],
        ["Background Jobs", "Hangfire for session reminders and scheduled tasks"],
    ])
    doc.add_page_break()
def write_section3(doc):
    doc.add_heading("3. Technology Stack", level=1)
    add_table(doc, ["Category", "Technology", "Version", "Purpose"], [
        ["Backend Framework", "ASP.NET Core", "10.x", "Web API, controllers, middleware"],
        ["Architecture", "CQRS / MediatR", "Latest", "Command/query separation, mediator pattern"],
        ["ORM", "Entity Framework Core", "Latest", "Database access, migrations, Identity"],
        ["Database", "SQL Server", "-", "Transactional data storage"],
        ["Vector Database", "Qdrant", "Docker", "RAG vector storage and semantic search"],
        ["Authentication", "ASP.NET Identity + JWT", "-", "User management, JWT + refresh tokens, OAuth"],
        ["AI / LLM", "OpenAI API", "-", "Embeddings (text-embedding-3-small), Chat (GPT)"],
        ["OCR", "Tesseract", "Latest", "Arabic + English text extraction from images/PDFs"],
        ["Real-time", "SignalR", "Latest", "WebSocket chat and notifications"],
        ["Background Jobs", "Hangfire", "Latest", "Session reminders, scheduled tasks"],
        ["Frontend Framework", "Angular", "21.2.x", "SPA with standalone components"],
        ["Language", "TypeScript", "5.9.x", "Type-safe frontend development"],
        ["UI Library", "Bootstrap", "5.3.x", "Responsive UI styling"],
        ["Charts", "ECharts + ngx-echarts", "6.x", "Analytics data visualization"],
        ["Markdown", "ngx-markdown + marked", "Latest", "Rendering AI chat responses"],
        ["PDF Export", "html2pdf.js", "Latest", "Client-side PDF generation"],
        ["API Hosting", "Azure Web App", "-", ".NET API cloud hosting"],
        ["Frontend Hosting", "Vercel", "-", "Angular SPA hosting with rewrites"],
        ["CI/CD", "GitHub Actions", "-", "Automated build and deployment"],
        ["Testing", "Vitest", "4.x", "Frontend unit testing"],
    ])
    doc.add_page_break()

def write_section4(doc):
    doc.add_heading("4. Domain Model", level=1)
    doc.add_paragraph(
        "The domain model consists of 35+ entities using TPT (Table-Per-Type) inheritance "
        "with ASP.NET Identity. All domain entities extend BaseEntity for audit tracking."
    )

    doc.add_heading("4.1 BaseEntity", level=2)
    doc.add_paragraph("All domain entities inherit from BaseEntity which provides audit fields:")
    add_code_block(doc, """
public abstract class BaseEntity {
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CreatedByUserId { get; set; }
    public Guid? UpdatedByUserId { get; set; }
    public Guid? DeletedByUserId { get; set; }
}
    """)

    doc.add_heading("4.2 User Hierarchy (TPT Inheritance)", level=2)
    add_code_block(doc, """
IdentityUser<Guid>
    |
    +-- User (ImageUrl, Name, Status, LastLogin, ResetPasswordCode)
        |
        +-- Lawyer (OfficeName, BarNumber, Rate, ExperienceYears, Bio)
        +-- Client (NationalId, Address, City, Gender, Occupation)
        +-- Admin (empty - role marker)
    """)
    doc.add_paragraph(
        "User extends IdentityUser<Guid> from ASP.NET Identity. Lawyer, Client, and Admin "
        "extend User using TPT inheritance, resulting in separate database tables linked by "
        "the shared primary key."
    )

    doc.add_heading("4.3 Case Management Entities", level=2)
    add_table(doc, ["Entity", "Key Properties", "Relationships"], [
        ["Case", "Number, Title, Type, RiskLevel, Status, StartDate, EndDate, Notes", "Court (FK), CaseAssignments, Sessions, Claims, CaseParties, Documents, Activities"],
        ["CaseAssignment", "Approved, Status (Pending/Approved/Rejected/Active), AssignedAt", "Case (FK), Lawyer (FK?), Client (FK?), RecipientType"],
        ["CaseParty", "Name, Role", "Case (FK)"],
        ["Claim", "Subject, Facts, Requests, Amount", "Case (FK)"],
        ["Court", "Name, Location", "Cases (navigation)"],
        ["Session", "Number, Title, Date, StartAt, EndAt, Type, Status, ReminderSent", "Case (FK), Documents"],
        ["CaseActivity", "ActivityType, Title, Description, ReferenceType, ReferenceId", "Case (FK), TriggeredByUserId"],
    ])

    doc.add_heading("4.4 Document Management Entities", level=2)
    add_table(doc, ["Entity", "Key Properties", "Notes"], [
        ["Document", "FileName, FilePath, ContentType, FileSize, Status, Source, DocumentJson", "Rich domain model with MarkProcessing/Completed/Failed methods"],
        ["DocumentCategory", "Name, StorageFolder, IsAdmin", "Categories for document organization"],
        ["DocumentSection", "Title, Order", "Sections within a structured document"],
        ["DocumentField", "Label, Order", "Fields within a section"],
        ["DocumentFieldValue", "Value, Order", "Values within a field (multi-value support)"],
    ])
    doc.add_paragraph(
        "Document uses encapsulation with private setters and helper methods: "
        "MarkProcessing(), MarkCompleted(), MarkFailed(error), UpdateDocument(), "
        "AddSection(section). This enforces valid state transitions."
    )

    doc.add_heading("4.5 AI/Chat Entities", level=2)
    add_table(doc, ["Entity", "Key Properties", "Notes"], [
        ["ConversationLawyerAI", "LawyerId, Title, ConversationMode, CurrentDocumentId", "Lawyer AI chat conversations"],
        ["ConversationLawyerAIMessage", "Role (User/Assistant), Type (Text/Image/File), Content", "Messages within lawyer AI chat"],
        ["ConversationClientAI", "ClientId, Title, ConversationMode, CaseId", "Client AI chat with document analysis"],
        ["ConversationClientAIMessage", "Role, Type, Content, Findings", "Messages with ClientAnalysisFinding collection"],
        ["ClientAnalysisFinding", "ClauseTitle, IssueDescription, Recommendation, RiskLevel", "AI-extracted risk findings per document"],
        ["ClientDocument", "ClientId, FileName, FilePath, VectorCollectionId", "Client-uploaded documents for AI analysis"],
    ])

    doc.add_heading("4.6 Communication Entities", level=2)
    add_table(doc, ["Entity", "Key Properties", "Notes"], [
        ["Message", "Content, IsRead, Date, Title, FilePath, MessageStatus", "Lawyer-client messaging"],
        ["ClientMessage", "ClientId, LawyerId, SenderId, Text, IsRead", "Conversation messages"],
        ["MessageAttachment", "FileName, StoredFileName, FilePath, ContentType, FileSize", "File attachments on messages"],
        ["Notification", "EventType, Title, Body, IsRead, RecipientId, TriggeredByUserId", "Push notifications via SignalR"],
    ])

    doc.add_heading("4.7 Consultation & Subscription Entities", level=2)
    add_table(doc, ["Entity", "Key Properties", "Notes"], [
        ["Consultation", "Price, Type, Status, DurationMinutes, ContactMethod", "Client-lawyer consultation requests"],
        ["ConsultationFee", "Type, Price, DurationMinutes", "Lawyer-defined fee schedule"],
        ["ContactInfo", "FullName, Phone, Email, Address", "Consultation contact details"],
        ["SubscriptionPlan", "Name, Price, DailyAiQuota, MaxFileSizeInBytes, StorageLimitInBytes", "Platform subscription tiers"],
        ["UserSubscription", "UserId, PlanId, StartDate, EndDate, IsActive, AutoRenew", "Active user subscriptions"],
        ["UserDailyUsage", "UserId, Date, RequestCount, DocumentAnalysisCount, BlockedUntil", "Daily usage tracking"],
        ["InvoicePlan", "Amount, TaxAmount, TotalAmount, Status, StripePaymentIntentId", "Stripe integration for payments"],
    ])

    doc.add_heading("4.8 Other Entities", level=2)
    add_table(doc, ["Entity", "Key Properties", "Notes"], [
        ["LawyerSpecialization", "LawyerId, SpecializationId", "Many-to-many join table"],
        ["LawyerWorkingHours", "LawyerId, DayOfWeek, StartTime, EndTime, IsWorking", "Lawyer availability schedule"],
        ["Qualification", "Name, Location", "Lawyer qualifications"],
        ["Review", "Body, Rate, ClientId, LawyerId", "Client reviews of lawyers"],
        ["Specialization", "Name", "Legal specializations (Civil, Criminal, etc.)"],
        ["UserRefreshToken", "Token, JwtId, ExpiresAt, IsRevoked, IsUsed", "JWT refresh token management"],
        ["Invoice", "Amount, Currency, Status, PdfPath, CaseId", "Case-related invoices"],
    ])
    doc.add_page_break()
def write_section5(doc):
    doc.add_heading("5. Enumerations", level=1)
    doc.add_paragraph("The system defines 26+ enumerations for type-safe state management.")
    add_table(doc, ["Enum", "Namespace", "Values"], [
        ["UserStatus", "Enums.Users", "Active, Pending, Deactivated, Suspended"],
        ["UserRole", "Enums.Users", "Client, Lawyer, Admin"],
        ["CaseStatus", "Enums", "Draft, Active, Open, InProgress, Closed, Archived, Postponed, Won, Lost"],
        ["CaseActivityType", "Enums", "CaseCreated, CaseUpdated, CaseAssigned, CaseStatusChanged, CourtAssigned, SessionCreated, SessionUpdated, SessionCancelled, SessionCompleted, DocumentUploaded, DocumentUpdated, DocumentDeleted, ClaimCreated, ClaimUpdated, PartyAdded, PartyRemoved, NoteAdded, JudgmentIssued"],
        ["SessionType", "Enums", "CourtSession=1, ClientMeeting=2, Consultation=3, FollowUp=4, Other=5"],
        ["SessionStatus", "Enums", "Scheduled=1, Completed=2, Cancelled=3, Postponed=4"],
        ["AssignmentStatus", "Enums", "Pending, Approved, Rejected, Active, Unassigned"],
        ["RecipientType", "Enums", "Lawyer, Client"],
        ["ReferenceType", "Enums", "Document, Session, CaseAssignment, Case"],
        ["EventType", "Enums", "UploadDocument, SessionCreated, SessionReminder, CaseAssignmentRequest, Create"],
        ["AttendanceStatus", "Enums", "Invited, Accepted, Declined, Tentative"],
        ["AttendanceRole", "Enums", "Client, Lawyer, Observer, Host"],
        ["MessageStatus", "Enums", "Delivered"],
        ["ConsultationStatus", "Enums", "Pending, Approved, Rejected, Completed, Cancelled, NoShow"],
        ["ConsultationType", "Enums.Chats", "Chat, PhoneCall, OfficeMeeting, VideoCall"],
        ["ConversationMode", "Enums.Chats", "Global=1, CurrentDocument=2, Case=3"],
        ["MessageRole", "Enums.Chats", "User=1, Assistant=2"],
        ["MessageType", "Enums.Conversations", "Text=1, Image=2, File=3, Voice=4, System=5"],
        ["DocumentStatus", "Enums.Docs", "Uploaded=1, Processing=2, Completed=3, Failed=4"],
        ["DocumentSource", "Enums.Docs", "Uploaded=1, Generated=2"],
        ["InvoiceStatus", "Enums.Invoices", "Pending=1, Paid=2, Overdue=3, Cancelled=4"],
        ["UsageType", "SubscriptionPlans", "AiChat=1, DocumentAnalysis=2"],
        ["CollectionType", "Enums.AI", "Admin, Lawyer, LawyerAndClient"],
        ["LegalIntentType", "Enums.AI", "Bypass, ContractualClause, LitigationAndDefenses, LegalArticlesAndLaw, GeneralImprovement"],
        ["RiskLevel", "Chats.ClientChatAI", "Low=1, Medium=2, High=3"],
    ], [3.5, 3, 10.5])
    doc.add_page_break()
def write_section6(doc):
    doc.add_heading("6. API Reference", level=1)
    doc.add_paragraph(
        "All controllers extend AppControllerBase which provides [ApiController], "
        "[Authorize(JwtBearer)], and lazy MediatR resolution. Base route: api/V1."
    )

    doc.add_heading("6.1 Authentication", level=2)
    add_table(doc, ["Method", "Route", "Command/Action", "Auth"], [
        ["POST", "api/V1/User/Create", "AddUserCommand", "Anonymous"],
        ["POST", "api/V1/Authentication/SignIn", "SignInCommand", "Anonymous"],
        ["POST", "api/V1/Authentication/refresh-token", "RefreshTokenCommand", "Anonymous"],
        ["POST", "api/V1/Authentication/Logout", "LogoutCommand", "JWT"],
        ["GET", "api/V1/Authentication/ConfirmEmail", "EmailConfirm", "Anonymous"],
        ["POST", "api/V1/Authentication/SendResetPasswordCode", "SendResetCode", "Anonymous"],
        ["POST", "api/V1/Authentication/ResetPassword", "ResetPassword", "Anonymous"],
        ["GET", "api/V1/ExternalLogin/external-login", "ExternalLogin", "Anonymous"],
        ["GET", "api/V1/ExternalLogin/external-response", "ExternalCallback", "Anonymous"],
    ])

    doc.add_heading("6.2 Authorization (Admin Only)", level=2)
    add_table(doc, ["Method", "Route", "Action"], [
        ["POST", "api/V1/AuthorizationRouting/Roles/Create", "Create Role"],
        ["POST", "api/V1/AuthorizationRouting/Roles/Edit", "Edit Role"],
        ["DELETE", "api/V1/AuthorizationRouting/Roles/Delete/{id}", "Delete Role"],
        ["GET", "api/V1/AuthorizationRouting/Roles/Role-List", "List Roles"],
        ["GET", "api/V1/AuthorizationRouting/Roles/Role-By-Id/{id}", "Get Role"],
        ["GET", "api/V1/AuthorizationRouting/Roles/Manage-User-Roles/{userId}", "Get User Roles"],
        ["PUT", "api/V1/AuthorizationRouting/Roles/Update-User-Roles", "Update User Roles"],
        ["GET", "api/V1/AuthorizationRouting/Claims/Manage-User-Claims/{userId}", "Get User Claims"],
        ["PUT", "api/V1/AuthorizationRouting/Claims/Update-User-Claims", "Update User Claims"],
    ])

    doc.add_heading("6.3 User Management", level=2)
    add_table(doc, ["Method", "Route", "Action"], [
        ["GET", "api/V1/User/Paginated", "Get paginated users"],
        ["GET", "api/V1/User/get-by-id", "Get user by ID"],
        ["PUT", "api/V1/User/Edit", "Update user profile"],
        ["DELETE", "api/V1/User/{id}", "Delete user"],
        ["PUT", "api/V1/User/Change-Password", "Change password"],
        ["POST", "api/V1/User/profile/upload-image", "Upload profile image"],
        ["POST", "api/V1/User/profile/update-image", "Update profile image"],
    ])

    doc.add_heading("6.4 Case Management", level=2)
    add_table(doc, ["Method", "Route", "Action"], [
        ["POST", "api/V1/Case/add", "Create new case"],
        ["GET", "api/V1/Case/paginated", "Get paginated cases"],
        ["GET", "api/V1/Case/get-by-id/{id}", "Get case by ID"],
        ["GET", "api/V1/Case/get-all-cases-for-lawyer", "Get all cases for lawyer"],
        ["GET", "api/V1/Case/client/my-cases", "Get client cases"],
        ["GET", "api/V1/Case/lawyer/statistics", "Get lawyer statistics"],
        ["PUT", "api/V1/Case/edit", "Update case"],
        ["DELETE", "api/V1/Case/delete/{id}", "Delete case"],
        ["POST", "api/V1/Case/unassign", "Unassign from case"],
        ["GET", "api/V1/Case/my-active-cases/{lawyerId}", "Get active cases"],
    ])

    doc.add_heading("6.5 Sessions, Courts, Claims, Parties", level=2)
    add_table(doc, ["Method", "Route", "Action"], [
        ["POST", "api/V1/Session/add", "Create session"],
        ["PUT", "api/V1/Session/edit", "Update session"],
        ["DELETE", "api/V1/Session/delete/{id}", "Delete session"],
        ["GET", "api/V1/Session/case/{caseId}", "Get case sessions"],
        ["GET", "api/V1/Session/calendar", "Get session calendar"],
        ["POST", "api/V1/Session/send-reminders", "Send session reminders"],
        ["POST", "api/V1/Court/add", "Add court"],
        ["PUT", "api/V1/Court/assign-to-case", "Assign court to case"],
        ["POST", "api/V1/Claim/add", "Add claim"],
        ["PUT", "api/V1/Claim/edit", "Update claim"],
        ["POST", "api/V1/CaseParty/add", "Add case party"],
        ["DELETE", "api/V1/CaseParty/delete/{id}", "Delete case party"],
    ])

    doc.add_heading("6.6 Case Assignments", level=2)
    add_table(doc, ["Method", "Route", "Action"], [
        ["POST", "api/V1/CaseAssignment/assign-lawyer", "Assign lawyer to case"],
        ["POST", "api/V1/CaseAssignment/assign-client", "Assign client to case"],
        ["POST", "api/V1/CaseAssignment/respond", "Accept/reject assignment"],
        ["DELETE", "api/V1/CaseAssignment/delete/{id}", "Delete assignment"],
        ["GET", "api/V1/CaseAssignment/clients/{caseId}", "Get case clients"],
        ["GET", "api/V1/CaseAssignment/lawyers/{caseId}", "Get case lawyers"],
    ])

    doc.add_heading("6.7 Documents", level=2)
    add_table(doc, ["Method", "Route", "Action"], [
        ["POST", "api/V1/Document/add", "Add document metadata"],
        ["POST", "api/V1/Document/upload", "Upload document file"],
        ["POST", "api/V1/Document/improve-sections", "AI section improvement"],
        ["POST", "api/V1/Document/generate-document", "AI document generation"],
        ["POST", "api/V1/Document/export", "Export document (PDF/Word)"],
        ["GET", "api/V1/Document/get-by-id/{id}", "Get document by ID"],
        ["GET", "api/V1/Document/case/{caseId}", "Get case documents"],
        ["GET", "api/V1/Document/{id}/file", "Download document file"],
        ["PUT", "api/V1/Document/edit", "Update document"],
        ["DELETE", "api/V1/Document/delete/{id}", "Delete document"],
        ["DELETE", "api/V1/Document/delete/qdrant/{id}", "Remove from Qdrant"],
    ])
    doc.add_heading("6.8 AI Chat", level=2)
    add_table(doc, ["Method", "Route", "Action"], [
        ["POST", "api/V1/LawyerChatAI/chat", "Send message to lawyer AI"],
        ["POST", "api/V1/LawyerChatAI/start-new-chat", "Start new AI conversation"],
        ["GET", "api/V1/LawyerChatAI/get-all", "List lawyer AI conversations"],
        ["DELETE", "api/V1/LawyerChatAI/delete/{id}", "Delete AI conversation"],
        ["GET", "api/V1/LawyerChatAI/get-by-id/{id}/messages", "Get conversation messages"],
        ["POST", "api/V1/ClientAIChat/create-conversation", "Create client AI conversation"],
        ["POST", "api/V1/ClientAIChat/send-message", "Send message to client AI"],
        ["POST", "api/V1/ClientAIChat/analyze-document", "Analyze document for client"],
        ["GET", "api/V1/ClientAIChat/client", "List client AI conversations"],
        ["GET", "api/V1/ClientAIChat/{id}/messages", "Get client conversation messages"],
    ])

    doc.add_heading("6.9 AI Agent RAG", level=2)
    add_table(doc, ["Method", "Route", "Action"], [
        ["POST", "api/V1/AIAgentRAG/index-case/{caseId}", "Index case documents in Qdrant"],
        ["GET", "api/V1/AIAgentRAG/search", "Semantic search across cases"],
        ["GET", "api/V1/AIAgentRAG/search-documents", "Search documents semantically"],
        ["POST", "api/V1/DocumentAnalysis/analyze", "Analyze document for flaws"],
        ["POST", "api/TextExtraction/ocr", "OCR text extraction"],
        ["POST", "api/DocumentExtraction/ocr-to-document", "OCR to structured document"],
    ])

    doc.add_heading("6.10 Other Controllers", level=2)
    add_table(doc, ["Controller", "Key Routes", "Purpose"], [
        ["LawyerController", "GET GetAll, POST LawyerDetails, PUT Update", "Lawyer profiles and search"],
        ["SubLawyerController", "POST add, GET get-all, PUT edit", "Sub-lawyer management"],
        ["ClientsController", "POST add, GET search, PUT edit", "Client management"],
        ["ConsultationsController", "POST add, POST respond, GET mine", "Consultation workflow"],
        ["NotificationsController", "GET mine, PUT mark-read", "Notification management"],
        ["ConversationController", "POST Messages, GET chat-list", "Lawyer-client messaging"],
        ["SubscriptionController", "GET plans, POST checkout, POST stripe/webhook", "Subscription & billing"],
        ["AdminController", "GET users, DELETE users, POST upload-law-file", "Admin panel operations"],
        ["LawyerDashboardController", "GET statistics, GET cases, GET upcoming-sessions", "Dashboard analytics"],
        ["ReportController", "GET embed-config", "Power BI embed config"],
        ["ReviewController", "POST create, PUT update, DELETE delete", "Lawyer reviews"],
        ["SpecializationController", "GET GetAll", "Legal specializations"],
    ])
    doc.add_page_break()
def write_section7(doc):
    doc.add_heading("7. AI/RAG Pipeline", level=1)
    doc.add_paragraph(
        "The AI pipeline is implemented in LegalFlow.Infrastructure/AI/ using a Facade pattern. "
        "IAIManager aggregates all AI services into a single entry point."
    )

    doc.add_heading("7.1 IAIManager Facade", level=2)
    add_code_block(doc, """
public interface IAIManager {
    IEmbedding Embedding { get; }
    IQdrantIndexer QdrantIndexer { get; }
    IPromptBuilder PromptBuilder { get; }
    IChatService ChatService { get; }
    ITextCleaner TextCleaner { get; }
    IFileStorage FileStorage { get; }
    IExportDocumentService ExportDocumentService { get; }
    ILLModel LLModel { get; }
    IQdrantSearchService QdrantSearchService { get; }
}
    """)

    doc.add_heading("7.2 Embedding Service", level=2)
    add_code_block(doc, """
public interface IEmbedding {
    Task<float[]> GetEmbeddingsAsync(string text);
    Task<List<float[]>> GetEmbeddingsAsync(IEnumerable<string> texts);
}
    """)
    doc.add_paragraph(
        "Uses OpenAI text-embedding-3-small model. Converts legal text chunks into "
        "1536-dimensional vectors for semantic search."
    )

    doc.add_heading("7.3 Qdrant Indexer", level=2)
    add_code_block(doc, """
public interface IQdrantIndexer {
    Task CreateCollectionAsync(string collectionName);
    Task CreateCollectionAsync(string collectionName, CollectionType type);
    Task CreateCollectionIfNotExistsAsync(string collectionName);
    Task DeleteCollectionAsync(string collectionName);
    Task IndexChunksAsync(IndexChunksDTO indexChunksDTO);
    Task<List<SearchResult>> SearchAsync(SearchRequestDTO searchRequestDTO);
    Task<List<SearchResult>> SearchAsync(float[] vector, int limit);
    Task EnsurePayloadIndexesAsync();
    Task<bool> CollectionExistsAsync(string collectionName);
    Task DeleteDocumentAsync(Guid documentId);
    Task DeleteAsync(string collectionName, Filter filter);
}
    """)
    doc.add_paragraph(
        "Manages vector collections in Qdrant. Supports three collection types: Admin (shared "
        "knowledge base), Lawyer (lawyer-specific documents), LawyerAndClient (shared between "
        "lawyer and client)."
    )

    doc.add_heading("7.4 Search Service", level=2)
    add_code_block(doc, """
public interface IQdrantSearchService {
    Task<List<SearchResult>> SearchAsync(
        SearchRequestDTO searchRequestDTO,
        string question);
}
    """)
    doc.add_paragraph(
        "Performs semantic search with score thresholds. Returns ranked results with "
        "source metadata for citation in AI responses."
    )

    doc.add_heading("7.5 Prompt Builder", level=2)
    add_code_block(doc, """
public interface IPromptBuilder {
    Task<string> BuildPrompt(
        string question,
        IEnumerable<SearchResult> context);
    Task<string> BuildPrompt(
        IEnumerable<ConversationLawyerAIMessage> history,
        string question,
        IEnumerable<SearchResult> context);
    Task<string> BuildPrompt(
        IEnumerable<ConversationClientAIMessage> history,
        string userQuestion,
        IEnumerable<SearchResult> searchResults);
}
    """)
    doc.add_paragraph(
        "Constructs RAG prompts combining retrieved document chunks with user questions. "
        "Supports conversation history for multi-turn interactions."
    )

    doc.add_heading("7.6 Chat Service", level=2)
    add_code_block(doc, """
public interface IChatService {
    Task<string> AskAsync(string prompt);
}
    """)
    doc.add_paragraph(
        "Wraps OpenAI Chat API. Receives the RAG-constructed prompt and returns the "
        "AI-generated response."
    )

    doc.add_heading("7.7 LLM Model (Document Analysis)", level=2)
    add_code_block(doc, """
public interface ILLModel {
    Task<string> SuggestSectionImprovementAsync(
        string sectionTitle, string originalText,
        List<string> context);
    Task<string> SuggestSectionImprovementAsync(
        string sectionTitle, string originalText,
        List<string> context, string customDirective);
    Task<ClassificationResponseDTO> GetStructuredClassificationAsync(
        string prompt);
    Task<DocumentAnalysisResultDTO> AnalyzeDocumentFlawsAsync(
        string documentText, string lawyerPrompt,
        List<string> context);
}
    """)
    doc.add_paragraph(
        "Handles document-level AI operations: section improvement suggestions, "
        "structured legal intent classification, and comprehensive document flaw analysis."
    )

    doc.add_heading("7.8 Supporting Services", level=2)
    add_table(doc, ["Interface", "Method Signature", "Purpose"], [
        ["ITextCleaner", "string Clean(string rawText)", "Cleans Arabic legal text for better embedding quality"],
        ["IFileStorage", "Task<StoredFileResult> SaveAsync(Stream, string, string, string, string, string)", "Manages document file storage on disk"],
        ["IExportDocumentService", "Task<byte[]> ExportPdfAsync(string, List<ExportSection>)", "Exports documents to PDF format"],
        ["ITextExtractor", "Task<ExtractedDocumentResult> ExtractAsync(Stream, string)", "Extracts text from files (DOCX, PDF, TXT)"],
        ["IOcrEngine", "Task<OcrResult> RecognizeAsync(byte[])", "Tesseract OCR for Arabic/English image text"],
        ["ITextExtractorFactory", "ITextExtractor Resolve(string extension)", "Resolves correct extractor by file type"],
        ["IDocumentStructuringService", "Task<DocumentJsonResult> StructureAsync(string rawText)", "Structures raw OCR text into JSON"],
    ])

    doc.add_heading("7.9 RAG Pipeline Flow", level=2)
    add_code_block(doc, """
1. Document Ingestion:
   Document -> TextExtractor -> TextCleaner -> Chunker -> Embedding -> QdrantIndexer

2. Query Processing:
   User Question -> Embedding -> QdrantSearch (score threshold) -> PromptBuilder -> ChatService

3. Document Analysis:
   Document -> OCR -> StructuringService -> LLM.AnalyzeDocumentFlawsAsync -> Findings

4. Section Improvement:
   Section -> PromptBuilder (with RAG context) -> LLM.SuggestSectionImprovementAsync -> Suggestions
    """)
    doc.add_page_break()
def write_section8(doc):
    doc.add_heading("8. Real-time Communication", level=1)
    doc.add_heading("8.1 ChatHub", level=2)
    doc.add_paragraph(
        "SignalR hub at /chatHub providing real-time presence, typing indicators, "
        "and message delivery between lawyers and clients."
    )
    add_table(doc, ["Direction", "Method", "Parameters", "Description"], [
        ["Client->Server", "CheckUserOnline", "Guid userId", "Check if a user is currently connected"],
        ["Client->Server", "WatchUser", "Guid targetUserId", "Subscribe to target user's presence changes"],
        ["Client->Server", "UnwatchUser", "Guid targetUserId", "Unsubscribe from presence changes"],
        ["Client->Server", "Typing", "Guid receiverId", "Notify receiver that user is typing"],
        ["Client->Server", "StopTyping", "Guid receiverId", "Notify receiver that user stopped typing"],
        ["Server->Client", "UserOnline", "Guid userId", "Broadcast user came online"],
        ["Server->Client", "UserOffline", "Guid userId", "Broadcast user went offline"],
        ["Server->Client", "UserOnlineStatus", "bool isOnline", "Response to CheckUserOnline/WatchUser"],
        ["Server->Client", "UserTyping", "Guid senderId", "Forward typing indicator to receiver"],
        ["Server->Client", "UserStoppedTyping", "Guid senderId", "Forward stop-typing to receiver"],
    ])

    doc.add_heading("8.2 ChatNotifier Service", level=2)
    doc.add_paragraph(
        "Service class that sends messages through IHubContext<ChatHub>. Used by "
        "controllers and background services to push real-time updates."
    )
    add_table(doc, ["Method", "Hub Event", "Purpose"], [
        ["SendChatListUpdatedAsync(Guid)", "ChatListUpdated", "Notify user that their chat list has new messages"],
        ["SendMessageAsync(Guid, object)", "ReceiveMessage", "Deliver a message to a connected user"],
        ["SendMessagesReadAsync(Guid, Guid)", "MessagesRead", "Notify that messages in a conversation were read"],
        ["SendUserOfflineAsync(Guid, Guid)", "UserOffline", "Notify watcher that target user went offline"],
        ["SendUserOnlineAsync(Guid, Guid)", "UserOnline", "Notify watcher that target user came online"],
    ])

    doc.add_heading("8.3 Connection Management", level=2)
    doc.add_paragraph(
        "UserConnectionManager uses a ConcurrentDictionary to track userId-to-connectionId "
        "mappings. Supports multiple connections per user and a watcher system for presence tracking."
    )
    add_code_block(doc, """
// Connection tracking
ConcurrentDictionary<string, HashSet<string>> _userConnections;
ConcurrentDictionary<string, HashSet<string>> _userWatchers;

// Key: userId -> Value: set of SignalR connectionIds
// A user can have multiple connections (multiple tabs/devices)
    """)
    doc.add_page_break()

def write_section9(doc):
    doc.add_heading("9. Frontend Architecture", level=1)
    doc.add_paragraph(
        "The Angular 21 frontend uses standalone components with lazy-loaded routes. "
        "No NgModules - all components are standalone with direct imports."
    )

    doc.add_heading("9.1 Directory Structure", level=2)
    add_code_block(doc, """
src/app/
    features/          -- 17 feature modules (standalone components)
        auth/          -- Login, register, password reset, OAuth
        admin/         -- Admin dashboard, user/lawyer management
        LawyerFeatures/ -- Lawyer dashboard, documents, AI chat, cases
        LawyerChatClient/ -- Real-time lawyer-client messaging
        cases/         -- Case management routes
        sessions/      -- Session management
        consultations/ -- Consultation workflows
        client/        -- Client portal
        legal-copilot/ -- AI memo writer, document generation
        notifications/ -- Notification display
        settings/      -- User settings
        ...
    core/              -- Services, guards, interceptors, validators
        api/           -- HTTP API service
        auth/          -- JWT interceptor, auth guard
        models/        -- TypeScript interfaces
    shared/            -- Reusable components, pipes, directives
        components/    -- Loading spinner, shared UI elements
        pipes/         -- Date formatting, text truncation
    store/             -- Redux-style state management
    pages/             -- Landing page
    """)

    doc.add_heading("9.2 Routing Architecture", level=2)
    add_table(doc, ["Route", "Guard", "Children"], [
        ["/", "None (public)", "Landing page"],
        ["/login", "None", "Login component"],
        ["/auth/**", "None", "Register, forgot-password, reset-password, verify-code, email-confirmed"],
        ["/lawyer/**", "AuthGuard + RoleGuard", "dashboard, documents, legal-copilot, cases, sessions, lawyerChatAI, notifications, ocr, settings, lawyer-chat, sub-lawyers, consultations, subscription, reports, analytics"],
        ["/admin/**", "AuthGuard + RoleGuard", "dashboard, users, users/:id, upload-law-file, law-files, lawyers-management"],
        ["/client/**", "AuthGuard + RoleGuard (lazy)", "Client portal features"],
    ])

    doc.add_heading("9.3 Key Frontend Services", level=2)
    add_table(doc, ["Service", "Module", "Purpose"], [
        ["AuthService", "core/auth", "JWT token management, login/logout, role checking"],
        ["ApiService", "core/api", "HTTP client with interceptors, base URL configuration"],
        ["SignalRService", "core", "WebSocket connection management for ChatHub"],
        ["NotificationService", "features/notifications", "Real-time notification display and management"],
        ["MemoService", "features/legal-copilot", "AI memo generation and document export"],
        ["DocumentService", "features/documents", "File upload, OCR, AI analysis"],
        ["CaseService", "features/cases", "Case CRUD and management"],
        ["ChatAIService", "features/LawyerChatClient", "AI chat conversations"],
    ])

    doc.add_heading("9.4 State Management", level=2)
    doc.add_paragraph(
        "Redux-style state management in src/app/store/ with actions, reducers, "
        "and selectors for global application state (auth, notifications, UI state)."
    )
    doc.add_page_break()
def write_section10(doc):
    doc.add_heading("10. Database Design", level=1)
    doc.add_heading("10.1 AppDbContext", level=2)
    doc.add_paragraph(
        "The database context extends IdentityDbContext<User, Role, Guid> and manages "
        "35+ DbSets. Entity configurations use Fluent API via IEntityTypeConfiguration<T>."
    )
    add_code_block(doc, """
public class AppDbContext : IdentityDbContext<User, Role, Guid> {
    // Identity tables (Users, Roles, UserClaims, RoleClaims, UserLogins, UserRoles, UserTokens)

    // Domain DbSets
    public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Lawyer> Lawyers { get; set; }
    public DbSet<Case> Cases { get; set; }
    public DbSet<CaseAssignment> CaseAssignments { get; set; }
    public DbSet<CaseParty> CaseParties { get; set; }
    public DbSet<CaseActivity> CaseActivities { get; set; }
    public DbSet<Court> Courts { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Claim> Claims { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<DocumentCategory> DocumentCategories { get; set; }
    public DbSet<DocumentSection> DocumentSections { get; set; }
    public DbSet<DocumentField> DocumentFields { get; set; }
    public DbSet<DocumentFieldValue> DocumentFieldValues { get; set; }
    public DbSet<ClientMessage> ClientMessages { get; set; }
    public DbSet<MessageAttachment> MessageAttachments { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<ConversationLawyerAI> ConversationLawyerAIs { get; set; }
    public DbSet<ConversationLawyerAIMessage> ConversationLawyerAIMessages { get; set; }
    public DbSet<ConversationClientAI> ConversationClientAIs { get; set; }
    public DbSet<ConversationClientAIMessage> ConversationClientAIMessages { get; set; }
    public DbSet<ClientAnalysisFinding> ClientAnalysisFindings { get; set; }
    public DbSet<ClientDocument> ClientDocuments { get; set; }
    public DbSet<Consultation> Consultations { get; set; }
    public DbSet<ConsultationFee> ConsultationFees { get; set; }
    public DbSet<Qualification> Qualifications { get; set; }
    public DbSet<LawyerSpecialization> LawyerSpecializations { get; set; }
    public DbSet<Specialization> Specializations { get; set; }
    public DbSet<LawyerWorkingHours> LawyerWorkingHours { get; set; }
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
    public DbSet<UserSubscription> UserSubscriptions { get; set; }
    public DbSet<UserDailyUsage> UserDailyUsages { get; set; }
    public DbSet<UserFile> UserFiles { get; set; }
    public DbSet<InvoicePlan> InvoicePlans { get; set; }
}
    """)

    doc.add_heading("10.2 Entity Configuration", level=2)
    doc.add_paragraph(
        "Configurations are loaded from the Infrastructure assembly using:"
    )
    add_code_block(doc, """
// In AppDbContext.OnModelCreating:
modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

// Example configuration class:
public class CaseConfiguration : IEntityTypeConfiguration<Case> {
    public void Configure(EntityTypeBuilder<Case> builder) {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Title).IsRequired().HasMaxLength(200);
        builder.HasOne(c => c.Court).WithMany(co => co.Cases).HasForeignKey(c => c.CourtId);
        builder.HasMany(c => c.CaseAssignments).WithOne(a => a.Case).HasForeignKey(a => a.CaseId);
        builder.HasQueryFilter(c => !c.IsDeleted);  // Soft delete
    }
}
    """)

    doc.add_heading("10.3 Key Relationships", level=2)
    add_code_block(doc, """
Case (1) <-- (*) CaseAssignment --> (*) Lawyer
Case (1) <-- (*) CaseAssignment --> (*) Client
Case (1) <-- (*) Session
Case (1) <-- (*) Claim
Case (1) <-- (*) CaseParty
Case (1) <-- (*) Document
Case (1) <-- (*) CaseActivity
Case (*) --> (1) Court

Lawyer (1) <-- (*) LawyerSpecialization --> (*) Specialization
Lawyer (1) <-- (*) LawyerWorkingHours
Lawyer (1) <-- (*) ConsultationFee
Lawyer (1) <-- (*) Qualification

Consultation (*) --> (1) Lawyer
Consultation (*) --> (1) Client
Consultation (1) <-- (1) ContactInfo

UserSubscription (*) --> (1) User
UserSubscription (*) --> (1) SubscriptionPlan
UserDailyUsage (*) --> (1) User (composite key: UserId + Date)
    """)
    doc.add_page_break()
def write_section11(doc):
    doc.add_heading("11. CQRS Pattern with MediatR", level=1)
    doc.add_paragraph(
        "LegalFlow uses CQRS via MediatR. Every user action is either a Command (write) "
        "or a Query (read). Commands and Queries are routed through MediatR to Handlers."
    )

    doc.add_heading("11.1 Feature Organization", level=2)
    add_code_block(doc, """
LegalFlow.Core/Features/
    Admin/              -- Admin-specific operations
    AI/                 -- Qdrant indexing, structuring, chat handlers
    Auth/               -- External login handlers
    CaseFeatures/       -- Cases, Sessions, Claims, Courts, Assignments
    ClientFeatures/     -- ClientChat, ClientChatAI (RAG chat)
    Consultation/       -- Consultation CRUD
    DocumentsManage/    -- Document CRUD, Improvement, Analysis
    LawyerFeatures/     -- SubLawyers, Dashboard, Reports
    Notifications/      -- Notification queries
    SubscriptionPlans/  -- Subscription CRUD, Usage, Invoices
    Users/              -- Client/Lawyer management

Each feature follows:
    FeatureName/
        Commands/
            Models/     -- IRequest<T> definitions
            Handlers/   -- IRequestHandler implementations
            Validators/ -- FluentValidation validators
        Queries/
            Models/     -- Query definitions
            Handlers/   -- Handler implementations
            Results/    -- Response DTOs
            Validators/ -- Query validators
    """)

    doc.add_heading("11.2 Command Example: AddCaseCommand", level=2)
    add_code_block(doc, """
// Command Definition
public class AddCaseCommand : IRequest<Response<CaseResponse>> {
    public string Title { get; set; }
    public string Type { get; set; }
    public string? RiskLevel { get; set; }
    public CaseStatus? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Notes { get; set; }
    public string? Description { get; set; }
}

// Command Handler
public class CaseCommandHandler : ResponseHandler,
    IRequestHandler<AddCaseCommand, Response<CaseResponse>>,
    IRequestHandler<EditCaseCommand, Response<string>>,
    IRequestHandler<DeleteCaseCommand, Response<string>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;

    public async Task<Response<CaseResponse>> Handle(
        AddCaseCommand request, CancellationToken ct) {
        var case = _mapper.Map<Case>(request);
        case.CreatedByUserId = GetCurrentUserId();
        await _repositoryManager.Cases.AddAsync(case);

        // Log activity
        await _repositoryManager.CaseActivities.AddAsync(new CaseActivity {
            CaseId = case.Id,
            ActivityType = CaseActivityType.CaseCreated,
            Title = "Case Created",
            TriggeredByUserId = GetCurrentUserId()
        });

        await _repositoryManager.SaveChangesAsync();
        return Created(_mapper.Map<CaseResponse>(case));
    }
}

// Validator
public class AddCaseValidator : AbstractValidator<AddCaseCommand> {
    public AddCaseValidator() {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Type).NotEmpty();
    }
}
    """)

    doc.add_heading("11.3 Query Example: GetCaseByIdQuery", level=2)
    add_code_block(doc, """
// Query Definition
public class GetCaseByIdQuery : IRequest<Response<CaseResponse>> {
    public Guid Id { get; set; }
    public GetCaseByIdQuery(Guid id) { Id = id; }
}

// Query Handler
public class CaseQueryHandler : ResponseHandler,
    IRequestHandler<GetCaseByIdQuery, Response<CaseResponse>>,
    IRequestHandler<GetCasePaginationQuery, PaginatedResult<CaseResponse>>,
    IRequestHandler<GetCaseDetailsQuery, Response<CaseDetailsResponse>>
{
    public async Task<Response<CaseResponse>> Handle(
        GetCaseByIdQuery request, CancellationToken ct) {
        var case = await _repositoryManager.Cases
            .GetByIdWithIncludesAsync(request.Id,
                c => c.CaseAssignments,
                c => c.Sessions,
                c => c.Claims);
        if (case == null) return NotFound<CaseResponse>();
        return Ok(_mapper.Map<CaseResponse>(case));
    }
}
    """)

    doc.add_heading("11.4 MediatR Pipeline", level=2)
    add_code_block(doc, """
Request -> ValidationBehavior -> LoggingBehavior -> Handler -> Response

ValidationBehavior:
    1. Resolves all IValidator<T> for the request
    2. Validates the request against all validators
    3. If validation fails, returns failure response without calling handler
    4. If validation passes, calls next() to proceed to handler

BaseController:
    [ApiController]
    [Authorize(JwtBearer)]
    public class AppControllerBase : ControllerBase {
        protected IMediator _mediator => ... // lazy-resolved
    }
    """)
    doc.add_page_break()

def write_section12(doc):
    doc.add_heading("12. Deployment and Security", level=1)

    doc.add_heading("12.1 Deployment Architecture", level=2)
    add_table(doc, ["Component", "Platform", "Configuration"], [
        ["API (.NET)", "Azure Web App", "Linux hosting, Gunicorn-style Kestrel, environment variables"],
        ["Frontend (Angular)", "Vercel", "SPA rewrites configured in vercel.json"],
        ["Database", "SQL Server", "Azure SQL or local, EF Core migrations"],
        ["Vector DB", "Qdrant", "Docker container, gRPC on port 6333"],
        ["CI/CD", "GitHub Actions", "Auto-deploy on push to main branch"],
        ["AI Services", "OpenAI API", "API key from environment variables"],
    ])

    doc.add_heading("12.2 CI/CD Pipeline", level=2)
    add_code_block(doc, """
GitHub Actions Workflow: main_legalflowitigaductuionproject.yml

Trigger: Push to main branch
Steps:
    1. Checkout code
    2. Setup .NET SDK
    3. Restore NuGet packages
    4. Build solution
    5. Deploy to Azure Web App
    """)

    doc.add_heading("12.3 Security Implementation", level=2)
    add_table(doc, ["Area", "Implementation", "Details"], [
        ["Authentication", "JWT + Refresh Tokens", "Access token (short-lived) + refresh token rotation"],
        ["Password Hashing", "ASP.NET Identity", "PBKDF2 with random salt (default Identity)"],
        ["OAuth", "External Login", "Google/social login via OAuth 2.0 flow"],
        ["Authorization", "Role-Based + Claims", "Admin, Lawyer, Sub-Lawyer, Client roles with custom claims"],
        ["API Security", "HTTPS + CORS", "HTTPS enforced, CORS for frontend-origin only"],
        ["Secrets", "Environment Variables", "All keys/connection strings from env vars, never hardcoded"],
        ["Input Validation", "FluentValidation", "All commands validated in MediatR pipeline"],
        ["SQL Injection", "EF Core Parameterized", "EF Core uses parameterized queries by default"],
        ["AI Safety", "Read-Only Design", "AI cannot modify/delete data, only SELECT queries allowed"],
        ["Token Expiry", "Refresh Rotation", "Access tokens expire, refresh tokens rotated on use"],
    ])

    doc.add_heading("12.4 Environment Variables", level=2)
    add_code_block(doc, """
# Database
ConnectionStrings__DefaultConnection = "Server=...;Database=LegalFlow;..."

# JWT
Jwt__Key = "secret-key"
Jwt__Issuer = "LegalFlow"
Jwt__Audience = "LegalFlow"

# OpenAI
OpenAI__ApiKey = "sk-..."
OpenAI__Model = "gpt-4"
OpenAI__EmbeddingModel = "text-embedding-3-small"

# Qdrant
Qdrant__Url = "http://localhost:6333"

# Email
Email__SmtpServer = "smtp.gmail.com"
Email__Port = "587"
Email__Username = "..."
Email__Password = "..."

# Azure Storage
Azure__ConnectionString = "..."
Azure__ContainerName = "..."
    """)

    doc.add_heading("12.5 Swagger/OpenAPI", level=2)
    doc.add_paragraph(
        "Swagger UI is available at /swagger in development mode. The API is documented "
        "with XML comments and OpenAPI annotations for all controllers and endpoints."
    )
    doc.add_paragraph("")
    p = doc.add_paragraph()
    run = p.add_run("--- End of Software Design Document ---")
    run.font.size = Pt(10)
    run.font.color.rgb = GRAY_TEXT
    run.italic = True
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
def main():
    doc = Document()
    setup_styles(doc)
    write_title_page(doc)
    write_toc(doc)
    write_section1(doc)
    write_section2(doc)
    write_section3(doc)
    write_section4(doc)
    write_section5(doc)
    write_section6(doc)
    write_section7(doc)
    write_section8(doc)
    write_section9(doc)
    write_section10(doc)
    write_section11(doc)
    write_section12(doc)
    doc.save(OUTPUT)
    print(f"SDD generated: {OUTPUT}")

if __name__ == "__main__":
    main()
