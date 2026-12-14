CREATE DATABASE shinycars
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_hungarian_ci;
USE shinycars;

CREATE TABLE users (
    id          INT PRIMARY KEY AUTO_INCREMENT,
    username    VARCHAR(50)  NOT NULL UNIQUE,
    email       VARCHAR(100) NOT NULL UNIQUE,
    password    VARCHAR(64)  NOT NULL,
    salt        VARCHAR(64)  NOT NULL,
    role        VARCHAR(10)  NOT NULL DEFAULT 'user',
    is_active   TINYINT(1)   NOT NULL DEFAULT 1,
    created_at  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at  DATETIME     NULL,
    last_login  DATETIME     NULL,
    CONSTRAINT chk_users_role CHECK (role IN ('user', 'admin'))
);

INSERT INTO users (username, password, salt, email, role) VALUES
('admin', '4UyGeJtXl5BwXLd47sYwpgtzIW3x/Tf4+L9PMQQWJ+c=', 'v+AN3tgrnnfF/r/TI9FM3g==', 'admin@shinycars.hu', 'admin'),
('user',  '4bB/TIolnlN7gt2mV1GcGRV91X3S1pmgTuun7pwWAeA=', 'vMbW/iCstbDmkcc3xk4uGg==', 'user@shinycars.hu',  'user');
