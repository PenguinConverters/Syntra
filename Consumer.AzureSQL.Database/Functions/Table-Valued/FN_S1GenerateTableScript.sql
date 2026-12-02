CREATE FUNCTION [dbo].[FN_S1GenerateTableScript]
(
	@TableName VARCHAR(128),
	@Anchor VARCHAR(1000)
)
RETURNS @returntable TABLE
(
	[TableScript] VARCHAR(MAX),
	[TriggerScript] VARCHAR(MAX),
	[ViewScript] VARCHAR(MAX),
	[ActiveViewScript] VARCHAR(MAX),
	[AnchorScript] VARCHAR(MAX)
)
AS
-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Generates the default structure of a
--						synchronised entity table: the table with
--						its standard columns, the trigger that keeps
--						the update stamp of the rows an update
--						touched, the base view [VW_] and
--						the view of active rows [VA_].
--						[TableName]Id is the internal primary key.
--						@Anchor names the column or columns, comma
--						separated, that hold the immutable key of
--						the source; [AnchorScript] puts the unique
--						constraint on them and is run once those
--						columns exist. NULL for no anchor script.
-- ========================================================
BEGIN
	DECLARE @Columns VARCHAR(1000) = REPLACE(REPLACE(REPLACE(REPLACE(ISNULL(@Anchor, ''), ' ', ''), '[', ''), ']', ''), CHAR(9), '')

	INSERT @returntable
	SELECT
CONCAT(
'CREATE TABLE [dbo].', QUOTENAME(@TableName), '
(
	', QUOTENAME(@TableName + 'Id'), ' UNIQUEIDENTIFIER NOT NULL CONSTRAINT ', QUOTENAME('DF_' + @TableName + '_' + @TableName + 'Id'), ' DEFAULT NEWSEQUENTIALID(),
	', QUOTENAME(@TableName + 'Identity'), ' INT IDENTITY(0, 1) NOT NULL,
	', QUOTENAME(@TableName + 'Updated'), ' DATETIME2 NULL CONSTRAINT ', QUOTENAME('DF_' + @TableName + '_' + @TableName + 'Updated'), ' DEFAULT SYSUTCDATETIME(),
	', QUOTENAME(@TableName + 'UpdatedBy'), ' VARCHAR(200) NULL CONSTRAINT ', QUOTENAME('DF_' + @TableName + '_' + @TableName + 'UpdatedBy'), ' DEFAULT SUSER_SNAME(),
	', QUOTENAME(@TableName + 'Inserted'), ' DATETIME2 NULL CONSTRAINT ', QUOTENAME('DF_' + @TableName + '_' + @TableName + 'Inserted'), ' DEFAULT SYSUTCDATETIME(),
	', QUOTENAME(@TableName + 'InsertedBy'), ' VARCHAR(200) NULL CONSTRAINT ', QUOTENAME('DF_' + @TableName + '_' + @TableName + 'InsertedBy'), ' DEFAULT SUSER_SNAME(),
	', QUOTENAME(@TableName + 'Deleted'), ' DATETIME2 NULL,
	', QUOTENAME(@TableName + 'RowVersion'), ' ROWVERSION NOT NULL,
	CONSTRAINT ', QUOTENAME('PK_' + @TableName), ' PRIMARY KEY CLUSTERED (', QUOTENAME(@TableName + 'Id'), ' ASC)
)
GO') As [TableScript],

CONCAT(
'CREATE TRIGGER [dbo].', QUOTENAME('Trigger_' + @TableName + '_' + @TableName + 'Updated-UPDATE'),
'	ON [dbo].', QUOTENAME(@TableName),'	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.', QUOTENAME(@TableName + 'Updated'), ' = SYSUTCDATETIME(),
			DST.', QUOTENAME(@TableName + 'UpdatedBy'), ' = SUSER_SNAME()
		FROM
			[dbo].', QUOTENAME(@TableName), ' DST
		JOIN
			Inserted SRC
		ON
			SRC.', QUOTENAME(@TableName + 'Id'), ' = DST.', QUOTENAME(@TableName + 'Id'), '
	END
GO') As [TriggerScript],

CONCAT(
'CREATE VIEW [dbo].', QUOTENAME('VW_' + @TableName), '
As
	SELECT
		*,
		', QUOTENAME(@TableName + 'RowVersion'), ' As [RowVersion]
	FROM
		[dbo].', QUOTENAME(@TableName), '
GO') As [ViewScript],

CONCAT(
'CREATE VIEW [dbo].', QUOTENAME('VA_' + @TableName), '
As
	SELECT
		*
	FROM
		[dbo].', QUOTENAME('VW_' + @TableName), '
	WHERE
		', QUOTENAME(@TableName + 'Deleted'), ' Is NULL
GO') As [ActiveViewScript],

CASE WHEN @Columns = '' THEN NULL ELSE CONCAT(
'ALTER TABLE [dbo].', QUOTENAME(@TableName), '
	ADD CONSTRAINT ', QUOTENAME('UQ_' + @TableName + '_' + REPLACE(@Columns, ',', '_')), ' UNIQUE NONCLUSTERED ([', REPLACE(@Columns, ',', '] ASC, ['), '] ASC)
GO') END As [AnchorScript]
	RETURN
END
