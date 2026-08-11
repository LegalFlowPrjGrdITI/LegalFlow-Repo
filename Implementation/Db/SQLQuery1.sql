DECLARE @AdminId UNIQUEIDENTIFIER = NEWID();

INSERT INTO dbo.AspNetUsers
(
    Id,
    Name,
    Status,
    CreatedAt,
    UserName,
    NormalizedUserName,
    Email,
    NormalizedEmail,
    EmailConfirmed,
    PasswordHash,
    SecurityStamp,
    ConcurrencyStamp,
    PhoneNumberConfirmed,
    TwoFactorEnabled,
    LockoutEnabled,
    AccessFailedCount
)
VALUES
(
    @AdminId,
    'System Admin',
    1,
    GETUTCDATE(),
    'admin',
    'ADMIN',
    'admin@legalflow.com',
    'ADMIN@LEGALFLOW.COM',
    1,
    '$2y$10$QfVHnreAcjm0MOZA4jA6xepQ3n6cxK338yP1gseWWl4N7ARLQy/DG',
    NEWID(),
    NEWID(),
    0,
    0,
    1,
    0
);

INSERT INTO dbo.Admins (Id)
VALUES (@AdminId);


update AspNetUsers
set PasswordHash = 'AQAAAAIAAYagAAAAEAEVWthOi55MjRGi+l/Me+7AXAYl5mZvrr+csSFMlqjhvo4Zi4PPo8DdjklLfhPfrA=='
, Status = 0
where Email = 'admin@legalflow.com'


select id,status from AspNetUsers
where Email = 'admin@legalflow.com'

select * from AspNetUsers
where id = 'C6B1484A-6060-449C-9807-08DEEA467799'


select * from Documents
where CreatedByUserId = '924CC2C0-D104-4C75-83EB-6529C7713E7B'


delete from Documents
where CreatedByUserId = '924CC2C0-D104-4C75-83EB-6529C7713E7B'


--id = C6B1484A-6060-449C-9807-08DEEA467799

--admin : 924CC2C0-D104-4C75-83EB-6529C7713E7B