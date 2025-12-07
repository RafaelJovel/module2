CREATE TABLE configurations (
    id CHAR(26) PRIMARY KEY,
    application_id CHAR(26) NOT NULL,
    config NVARCHAR(MAX) NOT NULL,
    created_at DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    updated_at DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    CONSTRAINT FK_Configuration_Application FOREIGN KEY (application_id) REFERENCES applications(id) ON DELETE CASCADE
);

CREATE INDEX IX_Configuration_ApplicationId ON configurations(application_id);
