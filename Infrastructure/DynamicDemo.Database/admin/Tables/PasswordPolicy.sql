CREATE TABLE [admin].[PasswordPolicy] (
    [id]           INT      IDENTITY (1, 1) NOT NULL,
    [Duration]     INT      NULL,
    [MinLength]    INT      NULL,
    [MaxLength]    INT      NULL,
    [Number]       BIT      NULL,
    [UpperCase]    BIT      NULL,
    [LowerCase]    BIT      NULL,
    [SpecialChar]  BIT      NULL,
    [LastPassword] INT      NULL,
    [CreatedDate]  DATETIME CONSTRAINT [DF_PasswordPolicy_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedDate] DATETIME NULL,
    [CreatedBy]    INT      NULL,
    [ModifiedBy]   INT      NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [FK_PasswordPolicy_AppUser] FOREIGN KEY ([CreatedBy]) REFERENCES [admin].[AppUser] ([Id]),
    CONSTRAINT [FK_PasswordPolicy_AppUser1] FOREIGN KEY ([ModifiedBy]) REFERENCES [admin].[AppUser] ([Id])
);

