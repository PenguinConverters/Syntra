CREATE PROCEDURE [dbo].[SP_S1Edge_From_ADDelegation_MERGE]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Updates the S1Edge rows of source ADDelegation from VX_ADDelegation:
--						Constrained						canDelegateTo from the account to the computer
--														of each service it may delegate to
--						ConstrainedProtocolTransition	canDelegateAnyUserTo, the same with any user
--						Unconstrained					canCaptureTicketOf from the account to every
--														domain controller of its domain: a coerced
--														domain controller leaves its ticket there
--						The computer of a service is found by the first label of its host name, through
--						the HostName alias of the computer (S1NodeAlias). Resource-based delegation comes from ADPermission
--						(msDS-AllowedToActOnBehalfOfOtherIdentity) through S1EdgeRule.
-- ========================================================
	SET NOCOUNT ON

	;WITH Delegation As
	(
		SELECT
			[delegationType],
			LOWER([accountObjectGUID]) As [accountObjectGUID],
			[targetService],
			[DomainFQDN],
			[isDomainController]
		FROM
			[dbo].[VX_ADDelegation]
		WHERE
			[delegationType] In ('Constrained', 'ConstrainedProtocolTransition', 'Unconstrained')
	),
	Service As
	(
		SELECT
			DLG.[accountObjectGUID],
			DLG.[delegationType],
			DLG.[targetService],
			HST.[Host]
		FROM
			Delegation DLG
		CROSS APPLY
			(SELECT SUBSTRING(DLG.[targetService], CHARINDEX('/', DLG.[targetService]) + 1, 512) As [Rest]) RST
		CROSS APPLY
			(SELECT LEFT(RST.[Rest], PATINDEX('%[./:]%', CONCAT(RST.[Rest], '.')) - 1) As [Host]) HST
		WHERE
			DLG.[delegationType] <> 'Unconstrained'
		AND
			CHARINDEX('/', DLG.[targetService]) > 0
	),
	Target As
	(
		SELECT
			ACC.[S1NodeIdentity] As [FromIdentity],
			CMP.[S1NodeIdentity] As [ToIdentity],
			IIF(SRV.[delegationType] = 'ConstrainedProtocolTransition', 'canDelegateAnyUserTo', 'canDelegateTo') As [Type],
			LEFT(CONCAT(SRV.[delegationType], ' delegation to ', SRV.[targetService]), 400) As [Reason]
		FROM
			Service SRV
		JOIN
			[dbo].[S1Node] ACC
		ON
			ACC.[objectGUID] = SRV.[accountObjectGUID]
		JOIN
			[dbo].[S1NodeAlias] ALS
		ON
			ALS.[Kind] = 'HostName'
		AND
			ALS.[Value] = SRV.[Host]
		AND
			ALS.[S1NodeAliasDeleted] Is NULL
		JOIN
			[dbo].[S1Node] CMP
		ON
			CMP.[S1NodeIdentity] = ALS.[NodeIdentity]
		AND
			CMP.[TableName] = 'ADComputer'
		UNION ALL
		SELECT
			ACC.[S1NodeIdentity],
			DC.[S1NodeIdentity],
			'canCaptureTicketOf',
			LEFT(CONCAT('Unconstrained delegation of ', ACC.[Identifier]), 400)
		FROM
			Delegation DLG
		JOIN
			[dbo].[S1Node] ACC
		ON
			ACC.[objectGUID] = DLG.[accountObjectGUID]
		JOIN
			Delegation DCS
		ON
			DCS.[delegationType] = 'Unconstrained'
		AND
			DCS.[isDomainController] = 1
		AND
			DCS.[DomainFQDN] = DLG.[DomainFQDN]
		JOIN
			[dbo].[S1Node] DC
		ON
			DC.[objectGUID] = DCS.[accountObjectGUID]
		WHERE
			DLG.[delegationType] = 'Unconstrained'
		AND
			DLG.[isDomainController] = 0
	),
	Source As
	(
		SELECT
			[FromIdentity],
			[ToIdentity],
			[Type],
			MIN([Reason]) As [Reason]
		FROM
			Target
		WHERE
			[FromIdentity] <> [ToIdentity]
		GROUP BY
			[FromIdentity],
			[ToIdentity],
			[Type]
	),
	Destination As
	(
		SELECT
			*
		FROM
			[dbo].[S1Edge]
		WHERE
			[TableName] = 'ADDelegation'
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
		DST.[Type] = SRC.[Type]
	WHEN MATCHED AND ISNULL(DST.[Reason], '') <> SRC.[Reason] THEN
		UPDATE
		SET
			DST.[Reason] = SRC.[Reason]
	WHEN NOT MATCHED BY TARGET THEN
		INSERT
		(
			[FromIdentity],
			[ToIdentity],
			[Type],
			[TableName],
			[Reason]
		)
		VALUES
		(
			SRC.[FromIdentity],
			SRC.[ToIdentity],
			SRC.[Type],
			'ADDelegation',
			SRC.[Reason]
		)
	WHEN NOT MATCHED BY SOURCE THEN
		DELETE;

RETURN 0
