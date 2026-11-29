-- Optional: the API creates these tables automatically (EnsureCreated).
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
