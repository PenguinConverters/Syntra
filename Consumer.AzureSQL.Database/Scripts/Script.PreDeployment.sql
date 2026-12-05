-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.04
-- Project:				Syntra
-- Description:			Prepares a database for the schema being deployed, before it changes.
--						S1Node anchored by NodeKey (1.0.9.0 to 1.0.10.0) becomes anchored by namespace
--						and NativeId: the nodes and edges of the security graph are derived from the
--						synchronized tables, so they are emptied here and rebuilt by
--						SP_S1Graph_From_AD_MERGE after the deployment. Edges added with SP_S1Edge_CREATE
--						are emptied with them and must be added again. A node rule naming NodeKey names
--						NativeId instead, which holds the same objectGUID for a directory object.
-- ========================================================
IF COL_LENGTH('dbo.S1Node', 'NodeKey') Is NOT NULL
BEGIN
	DELETE FROM [dbo].[S1Edge]
	DELETE FROM [dbo].[S1Node]
END
GO

IF OBJECT_ID('dbo.S1NodeRule') Is NOT NULL AND EXISTS (SELECT 1 FROM [dbo].[S1NodeRule] WHERE [ColumnName] = 'NodeKey')
BEGIN
	ALTER TABLE [dbo].[S1NodeRule] NOCHECK CONSTRAINT [CK_S1NodeRule_ColumnName]
	UPDATE [dbo].[S1NodeRule] SET [ColumnName] = 'NativeId' WHERE [ColumnName] = 'NodeKey'
END
GO
