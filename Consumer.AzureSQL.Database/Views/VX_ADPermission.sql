CREATE VIEW [dbo].[VX_ADPermission]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Returns the rights of the synchronized security descriptors
--						with the trustee resolved to its security principal;
--						a trustee that is no synchronized principal, such as a
--						well-known SID, keeps its SID only
-- ========================================================
	SELECT
		PRM.*,
		TRU.[PrincipalId] As [trusteeId],
		TRU.[ObjectGUID] As [trusteeObjectGUID],
		TRU.[distinguishedName] As [trusteeDistinguishedName],
		TRU.[msDS-PrincipalName] As [trusteeNTLogonName],
		TRU.[displayName] As [trusteeDisplayName],
		TRU.[objectClass] As [trusteeObjectClass]
	FROM
		[dbo].[VA_ADPermission] PRM
	LEFT JOIN
		[dbo].[VX_ADSecurityPrincipal] TRU
	ON
		TRU.[ObjectSID] = PRM.[trusteeSid]
