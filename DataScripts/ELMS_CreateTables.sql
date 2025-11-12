-- Create Users table
create table [dbo].[Users] (
    [Id] [int] not null identity,
    [Name] [nvarchar](max) not null,
    [Email] [nvarchar](max) not null,
    [Password] [nvarchar](max) not null,
    [Role] [nvarchar](max) not null,
    [IsActive] [bit] not null,
    primary key ([Id])
);

-- Create LeaveRequests table
create table [dbo].[LeaveRequests] (
    [Id] [int] not null identity,
    [UserId] [int] not null,
    [FromDate] [datetime] not null,
    [ToDate] [datetime] not null,
    [Reason] [nvarchar](max) not null,
    [Status] [nvarchar](max) null,
    [RequestDate] [datetime] not null,
    primary key ([Id])
);

-- Add foreign key
alter table [dbo].[LeaveRequests] 
add constraint [LeaveRequest_User] 
foreign key ([UserId]) references [dbo].[Users]([Id]) on delete cascade;

-- Default users
INSERT INTO dbo.Users (Name, Email, Password, Role, IsActive)
VALUES ('Admin', 'admin@example.com', 'admin123', 'Admin', 1),
       ('Employee', 'employee@example.com', 'emp123', 'Employee', 1);
