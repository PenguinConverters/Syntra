-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory group membership edges
-- ========================================================
CREATE TABLE [dbo].[ADMember]
(
	[ADMemberId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADMember_ADMemberId] DEFAULT NEWSEQUENTIALID(),
	[ADMemberIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADMemberUpdated] DATETIME2 NULL CONSTRAINT [DF_ADMember_ADMemberUpdated] DEFAULT SYSUTCDATETIME(),
	[ADMemberUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADMember_ADMemberUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADMemberInserted] DATETIME2 NULL CONSTRAINT [DF_ADMember_ADMemberInserted] DEFAULT SYSUTCDATETIME(),
	[ADMemberInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADMember_ADMemberInsertedBy] DEFAULT SUSER_SNAME(),
	[ADMemberDeleted] DATETIME2 NULL,
	[ADMemberRowVersion] ROWVERSION NOT NULL,
	[ADMemberDomainFQDN] VARCHAR(256) NULL,
	[groupDistinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[memberDistinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	CONSTRAINT [PK_ADMember] PRIMARY KEY CLUSTERED ([ADMemberId] ASC),
	--The anchor of a membership is the group, the member and the domain. Its index holds at most 1700 bytes,
	--so a row whose two distinguished names and domain together exceed that is refused.
	CONSTRAINT [UQ_ADMember_groupDistinguishedName_memberDistinguishedName_ADMemberDomainFQDN] UNIQUE NONCLUSTERED ([groupDistinguishedName] ASC, [memberDistinguishedName] ASC, [ADMemberDomainFQDN] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADMember_ADMemberUpdated-UPDATE]	ON [dbo].[ADMember]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADMemberUpdated] = SYSUTCDATETIME(),
			DST.[ADMemberUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADMember] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADMemberId] = DST.[ADMemberId]
	END
GO

CREATE NONCLUSTERED INDEX IX_ADMember_memberDistinguishedName ON [dbo].[ADMember]
(
	[memberDistinguishedName] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_ADMember_Multiple] ON [dbo].[ADMember]
(
	[ADMemberDomainFQDN] ASC
)
INCLUDE([ADMemberId],[ADMemberIdentity],[ADMemberUpdated],[ADMemberUpdatedBy],[ADMemberInserted],[ADMemberInsertedBy],[ADMemberDeleted],[groupDistinguishedName],[memberDistinguishedName]) WITH (SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF) ON [PRIMARY]
GO

CREATE STATISTICS [ST_stat_18099105_1_7] ON [dbo].[ADMember]([ADMemberId], [ADMemberDeleted])
GO

CREATE NONCLUSTERED INDEX [IX_ADMember_groupDistinguishedName] ON [dbo].[ADMember]
(
	[groupDistinguishedName] ASC
)
INCLUDE([ADMemberId],[ADMemberDeleted],[memberDistinguishedName]) WITH (SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF) ON [PRIMARY]
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Active Directory group memberships: one row per group and value of its member attribute (Member).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADMember'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Fully qualified name of the domain the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADMember', @level2type = N'COLUMN', @level2name = N'ADMemberDomainFQDN'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'distinguishedName (Obj-Dist-Name) of the group whose member attribute holds the membership.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADMember', @level2type = N'COLUMN', @level2name = N'groupDistinguishedName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'One value of the member attribute (Member) of the group: the distinguished name of a user, group, computer, contact or foreign security principal.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADMember', @level2type = N'COLUMN', @level2name = N'memberDistinguishedName'
GO
