IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [user_id] int NOT NULL IDENTITY,
        [createdate] datetime NULL,
        [first_name] varchar(50) NULL,
        [last_name] varchar(50) NULL,
        [email] varchar(100) NULL,
        [users_password] varchar(25) NULL,
        [users_address] varchar(250) NULL,
        [phonenumber] varchar(25) NULL,
        [is_super_admin] bit NULL,
        [is_deleted] bit NULL,
        [deleted_date] datetime NULL,
        CONSTRAINT [PK__Users__B9BE370FD8CD7E01] PRIMARY KEY ([user_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE TABLE [Industry] (
        [industry_id] int NOT NULL IDENTITY,
        [createdate] datetime NULL,
        [user_id] int NOT NULL,
        [industry_name] varchar(50) NULL,
        [discription] varchar(250) NULL,
        [is_active] bit NULL,
        [is_deleted] bit NULL,
        CONSTRAINT [PK__Industry__A9676AC83D806BDC] PRIMARY KEY ([industry_id]),
        CONSTRAINT [FK__Industry__user_i__787EE5A0] FOREIGN KEY ([user_id]) REFERENCES [Users] ([user_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE TABLE [investor] (
        [investor_id] int NOT NULL IDENTITY,
        [user_id] int NOT NULL,
        [createdate] datetime NULL,
        [first_name] varchar(50) NULL,
        [last_name] varchar(50) NULL,
        [email] varchar(100) NULL,
        [investor_password] varchar(25) NULL,
        [investor_address] varchar(250) NULL,
        [phonenumber] varchar(25) NULL,
        [is_deleted] bit NULL,
        [deleted_date] datetime NULL,
        [Amount] decimal(18,0) NULL,
        [topic] varchar(50) NULL,
        CONSTRAINT [PK__investor__00ACE13FE6B223E5] PRIMARY KEY ([investor_id]),
        CONSTRAINT [FK__investor__user_i__75A278F5] FOREIGN KEY ([user_id]) REFERENCES [Users] ([user_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE TABLE [expense] (
        [expense_id] int NOT NULL IDENTITY,
        [industry_id] int NOT NULL,
        [user_id] int NOT NULL,
        [discription] varchar(250) NULL,
        [Expense_date] datetime NOT NULL,
        [category] varchar(50) NULL,
        [payment_method] varchar(25) NULL,
        [investor_id] int NOT NULL,
        [amount] int NULL,
        [Topic] varchar(50) NULL,
        [Id_deleted] bit NULL,
        CONSTRAINT [PK__expense__404B6A6B15E98738] PRIMARY KEY ([expense_id]),
        CONSTRAINT [FK__expense__industr__00200768] FOREIGN KEY ([industry_id]) REFERENCES [Industry] ([industry_id]),
        CONSTRAINT [FK__expense__investo__02084FDA] FOREIGN KEY ([investor_id]) REFERENCES [investor] ([investor_id]),
        CONSTRAINT [FK__expense__user_id__01142BA1] FOREIGN KEY ([user_id]) REFERENCES [Users] ([user_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE TABLE [Investment] (
        [investment_id] int NOT NULL IDENTITY,
        [investment_date] datetime NULL,
        [amount] decimal(18,2) NULL,
        [industry_id] int NOT NULL,
        [user_id] int NOT NULL,
        [investor_id] int NOT NULL,
        [is_deleted] int NULL,
        [IsDeleted] bit NOT NULL,
        [topic] varchar(50) NULL,
        CONSTRAINT [PK__Investme__2093C283368F6670] PRIMARY KEY ([investment_id]),
        CONSTRAINT [FK__Investmen__indus__7B5B524B] FOREIGN KEY ([industry_id]) REFERENCES [Industry] ([industry_id]),
        CONSTRAINT [FK__Investmen__inves__7D439ABD] FOREIGN KEY ([investor_id]) REFERENCES [investor] ([investor_id]),
        CONSTRAINT [FK__Investmen__user___7C4F7684] FOREIGN KEY ([user_id]) REFERENCES [Users] ([user_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_expense_industry_id] ON [expense] ([industry_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_expense_investor_id] ON [expense] ([investor_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_expense_user_id] ON [expense] ([user_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Industry_user_id] ON [Industry] ([user_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Investment_industry_id] ON [Investment] ([industry_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Investment_investor_id] ON [Investment] ([investor_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Investment_user_id] ON [Investment] ([user_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_investor_user_id] ON [investor] ([user_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417160942_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260417160942_InitialCreate', N'10.0.2');
END;

COMMIT;
GO

