CREATE VIEW [dbo].[VX_S1Edge]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Returns the active edges of the security graph with both nodes named and
--						scored, the likelihood the edge is taken with (its own Factor, else that of
--						its type) and the impact of its type
-- ========================================================
	SELECT
		EDG.[S1EdgeId],
		EDG.[S1EdgeIdentity],
		EDG.[Type],
		EDG.[TableName],
		ISNULL(EDG.[Factor], TYP.[Factor]) As [Factor],
		TYP.[Impact],
		EDG.[Reason],
		EDG.[FromIdentity],
		FRM.[Identifier] As [FromIdentifier],
		FRM.[Label] As [FromLabel],
		FRM.[DisplayName] As [FromDisplayName],
		FRM.[Type] As [FromType],
		FRM.[CFactor] As [FromCFactor],
		FRM.[CFactorInherited] As [FromCFactorInherited],
		FRM.[AFactor] As [FromAFactor],
		FRM.[AFactorInherited] As [FromAFactorInherited],
		EDG.[ToIdentity],
		TOO.[Identifier] As [ToIdentifier],
		TOO.[Label] As [ToLabel],
		TOO.[DisplayName] As [ToDisplayName],
		TOO.[Type] As [ToType],
		TOO.[CFactor] As [ToCFactor],
		TOO.[CFactorInherited] As [ToCFactorInherited],
		TOO.[AFactor] As [ToAFactor],
		TOO.[AFactorInherited] As [ToAFactorInherited],
		TOO.[Impact] As [ToImpact]
	FROM
		[dbo].[VA_S1Edge] EDG
	JOIN
		[dbo].[VA_S1EdgeType] TYP
	ON
		TYP.[Name] = EDG.[Type]
	JOIN
		[dbo].[VA_S1Node] FRM
	ON
		FRM.[S1NodeIdentity] = EDG.[FromIdentity]
	JOIN
		[dbo].[VA_S1Node] TOO
	ON
		TOO.[S1NodeIdentity] = EDG.[ToIdentity]
