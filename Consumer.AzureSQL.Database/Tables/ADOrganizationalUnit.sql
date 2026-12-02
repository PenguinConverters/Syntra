-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory organizational units
-- ========================================================
CREATE TABLE [dbo].[ADOrganizationalUnit]
(
	[ADOrganizationalUnitId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADOrganizationalUnit_ADOrganizationalUnitId] DEFAULT NEWSEQUENTIALID(),
	[ADOrganizationalUnitIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADOrganizationalUnitUpdated] DATETIME2 NULL CONSTRAINT [DF_ADOrganizationalUnit_ADOrganizationalUnitUpdated] DEFAULT SYSUTCDATETIME(),
	[ADOrganizationalUnitUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADOrganizationalUnit_ADOrganizationalUnitUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADOrganizationalUnitInserted] DATETIME2 NULL CONSTRAINT [DF_ADOrganizationalUnit_ADOrganizationalUnitInserted] DEFAULT SYSUTCDATETIME(),
	[ADOrganizationalUnitInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADOrganizationalUnit_ADOrganizationalUnitInsertedBy] DEFAULT SUSER_SNAME(),
	[ADOrganizationalUnitDeleted] DATETIME2 NULL,
	[ADOrganizationalUnitRowVersion] ROWVERSION NOT NULL,
	[ADOrganizationalUnitDomainFQDN] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[cn] VARCHAR(128) NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[canonicalName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[msDS-parentdistname] VARCHAR(2048) NOT NULL,
	[displayName] VARCHAR(256) NULL,
	[description] VARCHAR(1024) NULL,
	[objectClass] VARCHAR(500),
	CONSTRAINT [PK_ADOrganizationalUnit] PRIMARY KEY CLUSTERED ([ADOrganizationalUnitId] ASC),
	CONSTRAINT [UQ_ADOrganizationalUnit_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADOrganizationalUnit_ADOrganizationalUnitUpdated-UPDATE]	ON [dbo].[ADOrganizationalUnit]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADOrganizationalUnitUpdated] = SYSUTCDATETIME(),
			DST.[ADOrganizationalUnitUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADOrganizationalUnit] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADOrganizationalUnitId] = DST.[ADOrganizationalUnitId]
	END
GO

CREATE NONCLUSTERED INDEX IX_ADOrganizationalUnit_distinguishedName ON [dbo].[ADOrganizationalUnit]
(
	[distinguishedName] ASC
)
GO
