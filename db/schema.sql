CREATE DATABASE IF NOT EXISTS bpsdb;
USE bpsdb;

CREATE TABLE IF NOT EXISTS tasks (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(200) CHARACTER SET utf8mb4 NOT NULL,
    description TEXT NULL,
    is_complete TINYINT(1) NOT NULL DEFAULT 0,
    created_at DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)
);

INSERT INTO tasks (title, description, is_complete)
SELECT 'Review intake queue', 'Validate new requests.', 0
WHERE NOT EXISTS (SELECT 1 FROM tasks);

INSERT INTO tasks (title, description, is_complete)
SELECT 'Prepare weekly report', 'Summarize completed work.', 1
WHERE (SELECT COUNT(*) FROM tasks) = 1;
