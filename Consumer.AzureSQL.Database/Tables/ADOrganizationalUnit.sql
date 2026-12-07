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

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Active Directory organizational units (class organizationalUnit, Organizational-Unit): the containers that structure the directory and to which administration is delegated and group policy linked.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADOrganizationalUnit'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Fully qualified name of the domain the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADOrganizationalUnit', @level2type = N'COLUMN', @level2name = N'ADOrganizationalUnitDomainFQDN'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectGUID (Object-Guid): the unique identifier the directory assigns to the object at creation, as GUID text. Never changes, also not on a rename or move; the anchor of the row.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADOrganizationalUnit', @level2type = N'COLUMN', @level2name = N'objectGUID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'cn (Common-Name): empty for an organizational unit, whose name is in ou (Organizational-Unit-Name).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADOrganizationalUnit', @level2type = N'COLUMN', @level2name = N'cn'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'distinguishedName (Obj-Dist-Name): the full path of the object in the directory, such as CN=Doe\, John,OU=Staff,DC=contoso,DC=com. Changes when the object is renamed or moved.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADOrganizationalUnit', @level2type = N'COLUMN', @level2name = N'distinguishedName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'canonicalName (Canonical-Name): the path of the object in canonical form, such as contoso.com/Staff/Sales. Constructed by the directory.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADOrganizationalUnit', @level2type = N'COLUMN', @level2name = N'canonicalName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'msDS-parentdistname (ms-DS-Parent-Dist-Name): the distinguished name of the container that holds the object. Constructed by the directory.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADOrganizationalUnit', @level2type = N'COLUMN', @level2name = N'msDS-parentdistname'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'displayName (Display-Name): the name shown for the object in address books and administrative tools.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADOrganizationalUnit', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'description (Description): free text describing the object. Multi-valued in the schema; the first value is stored.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADOrganizationalUnit', @level2type = N'COLUMN', @level2name = N'description'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectClass (Object-Class): the classes of the object, from top to the most specific, as a JSON array.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADOrganizationalUnit', @level2type = N'COLUMN', @level2name = N'objectClass'
GO
