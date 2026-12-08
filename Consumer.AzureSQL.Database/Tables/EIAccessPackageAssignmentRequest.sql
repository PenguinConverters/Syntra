-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores Entra ID entitlement management access package assignment requests: a
--						request to create, change or remove the assignment of an access package to a
--						subject.
-- ========================================================
CREATE TABLE [dbo].[EIAccessPackageAssignmentRequest]
(
	[EIAccessPackageAssignmentRequestId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIAccessPackageAssignmentRequest_EIAccessPackageAssignmentRequestId] DEFAULT NEWSEQUENTIALID(),
	[EIAccessPackageAssignmentRequestIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIAccessPackageAssignmentRequestUpdated] DATETIME2 NULL CONSTRAINT [DF_EIAccessPackageAssignmentRequest_EIAccessPackageAssignmentRequestUpdated] DEFAULT SYSUTCDATETIME(),
	[EIAccessPackageAssignmentRequestUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAccessPackageAssignmentRequest_EIAccessPackageAssignmentRequestUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIAccessPackageAssignmentRequestInserted] DATETIME2 NULL CONSTRAINT [DF_EIAccessPackageAssignmentRequest_EIAccessPackageAssignmentRequestInserted] DEFAULT SYSUTCDATETIME(),
	[EIAccessPackageAssignmentRequestInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAccessPackageAssignmentRequest_EIAccessPackageAssignmentRequestInsertedBy] DEFAULT SUSER_SNAME(),
	[EIAccessPackageAssignmentRequestDeleted] DATETIME2 NULL,
	[EIAccessPackageAssignmentRequestRowVersion] ROWVERSION NOT NULL,
	[EIAccessPackageAssignmentRequestTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(36) NOT NULL,
	[requestType] VARCHAR(50) NULL,
	[state] VARCHAR(50) NULL,
	[status] VARCHAR(100) NULL,
	[isValidationOnly] BIT NULL,
	[justification] NVARCHAR(1024) NULL,
	[answers] NVARCHAR(MAX) NULL,
	CONSTRAINT [PK_EIAccessPackageAssignmentRequest] PRIMARY KEY CLUSTERED ([EIAccessPackageAssignmentRequestId] ASC),
	CONSTRAINT [UQ_EIAccessPackageAssignmentRequest_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIAccessPackageAssignmentRequest_EIAccessPackageAssignmentRequestUpdated-UPDATE]	ON [dbo].[EIAccessPackageAssignmentRequest]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIAccessPackageAssignmentRequestUpdated] = SYSUTCDATETIME(),
			DST.[EIAccessPackageAssignmentRequestUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIAccessPackageAssignmentRequest] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIAccessPackageAssignmentRequestId] = DST.[EIAccessPackageAssignmentRequestId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIAccessPackageAssignmentRequest_state] ON [dbo].[EIAccessPackageAssignmentRequest]
(
	[state] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIAccessPackageAssignmentRequest_EIAccessPackageAssignmentRequestDeleted] ON [dbo].[EIAccessPackageAssignmentRequest]
(
	[EIAccessPackageAssignmentRequestDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Entra ID entitlement management access package assignment requests: a request to create, change or remove the assignment of an access package to a subject.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackageAssignmentRequest'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackageAssignmentRequest', @level2type = N'COLUMN', @level2name = N'EIAccessPackageAssignmentRequestTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the access package assignment request. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackageAssignmentRequest', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The type of the request: notSpecified, userAdd, userExtend, userUpdate, userRemove, adminAdd, adminUpdate, adminRemove, systemAdd, systemUpdate, systemRemove or onBehalfAdd.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackageAssignmentRequest', @level2type = N'COLUMN', @level2name = N'requestType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The state of the request: submitted, pendingApproval, delivering, delivered, deliveryFailed, denied, scheduled, canceled or partiallyDelivered. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackageAssignmentRequest', @level2type = N'COLUMN', @level2name = N'state'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'More information on the processing status of the request. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackageAssignmentRequest', @level2type = N'COLUMN', @level2name = N'status'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the request is only validated, without being carried out (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackageAssignmentRequest', @level2type = N'COLUMN', @level2name = N'isValidationOnly'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The reason the requestor gave for the request.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackageAssignmentRequest', @level2type = N'COLUMN', @level2name = N'justification'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The answers the requestor gave to the questions of the assignment policy, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackageAssignmentRequest', @level2type = N'COLUMN', @level2name = N'answers'
GO
