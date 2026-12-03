CREATE PROCEDURE [dbo].[SP_S1Edge_contains_From_AD_MERGE]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Updates the S1Edge rows of source ADContainer: a contains edge from every
--						container to each node directly below it (S1Node.ParentIdentity).
--						Whoever gains full control of a container can give itself an inheritable
--						right on everything below it; every edge type S1EdgeRule points at a
--						container is a full-control type, so the path goes on through contains.
-- ========================================================
	SET NOCOUNT ON

	;WITH Source As
	(
		SELECT
			PAR.[S1NodeIdentity] As [FromIdentity],
			CHL.[S1NodeIdentity] As [ToIdentity]
		FROM
			[dbo].[S1Node] CHL
		JOIN
			[dbo].[S1Node] PAR
		ON
			PAR.[S1NodeIdentity] = CHL.[ParentIdentity]
		WHERE
			CHL.[S1NodeDeleted] Is NULL
		AND
			PAR.[S1NodeDeleted] Is NULL
	),
	Destination As
	(
		SELECT
			*
		FROM
			[dbo].[S1Edge]
		WHERE
			[TableName] = 'ADContainer'
	)
	MERGE INTO
		Destination DST
	USING
		Source SRC
	ON
		DST.[FromIdentity] = SRC.[FromIdentity]
	AND
		DST.[ToIdentity] = SRC.[ToIdentity]
	AND
		DST.[Type] = 'contains'
	WHEN NOT MATCHED BY TARGET THEN
		INSERT
		(
			[FromIdentity],
			[ToIdentity],
			[Type],
			[TableName]
		)
		VALUES
		(
			SRC.[FromIdentity],
			SRC.[ToIdentity],
			'contains',
			'ADContainer'
		)
	WHEN NOT MATCHED BY SOURCE THEN
		DELETE;

RETURN 0
