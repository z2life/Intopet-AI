-- Optional bootstrap schema; the API also creates missing account and practice tables.
CREATE DATABASE IF NOT EXISTS intopet_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE intopet_db;

CREATE TABLE IF NOT EXISTS chat_sessions (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  Title VARCHAR(200) NOT NULL,
  Mode VARCHAR(50) NOT NULL,
  CreatedAt DATETIME(6) NOT NULL,
  UpdatedAt DATETIME(6) NOT NULL,
  INDEX IX_chat_sessions_UpdatedAt (UpdatedAt)
);

CREATE TABLE IF NOT EXISTS chat_messages (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  SessionId INT NOT NULL,
  Role VARCHAR(20) NOT NULL,
  Content LONGTEXT NOT NULL,
  CreatedAt DATETIME(6) NOT NULL,
  INDEX IX_chat_messages_SessionId (SessionId),
  CONSTRAINT FK_chat_messages_sessions FOREIGN KEY (SessionId) REFERENCES chat_sessions(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS app_users (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  Email VARCHAR(254) NOT NULL,
  NormalizedEmail VARCHAR(254) NOT NULL,
  PasswordHash VARCHAR(512) NOT NULL,
  CreatedAt DATETIME(6) NOT NULL,
  UNIQUE INDEX IX_app_users_NormalizedEmail (NormalizedEmail)
);

CREATE TABLE IF NOT EXISTS mock_test_attempts (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  OwnerUserId INT NOT NULL,
  TestId VARCHAR(80) NOT NULL,
  QuestionIds VARCHAR(255) NOT NULL DEFAULT '',
  StartedAtUtc DATETIME(6) NOT NULL,
  SubmittedAtUtc DATETIME(6) NULL,
  Score INT NULL,
  TimedOut BOOLEAN NOT NULL,
  AnswersJson LONGTEXT NOT NULL,
  INDEX IX_mock_test_attempts_OwnerUserId_StartedAtUtc (OwnerUserId, StartedAtUtc),
  CONSTRAINT FK_mock_test_attempts_app_users_OwnerUserId
    FOREIGN KEY (OwnerUserId) REFERENCES app_users(Id) ON DELETE CASCADE
);
