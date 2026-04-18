-- Роли
CREATE TABLE roles (
    id   SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);

-- Коллекции
CREATE TABLE collections (
    id   SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

-- Пользователи
CREATE TABLE users (
    id           SERIAL PRIMARY KEY,
    full_name    VARCHAR(200) NOT NULL,
    username     VARCHAR(100) NOT NULL UNIQUE,
    password     VARCHAR(255) NOT NULL,
    contact_info VARCHAR(200),
    balance      NUMERIC(12,2) NOT NULL DEFAULT 0,
    role_id      INT NOT NULL REFERENCES roles(id)
);

-- Мастера
CREATE TABLE masters (
    id                  SERIAL PRIMARY KEY,
    user_id             INT NOT NULL UNIQUE REFERENCES users(id) ON DELETE CASCADE,
    qualification_level INT NOT NULL DEFAULT 1
);

-- Услуги
CREATE TABLE services (
    id            SERIAL PRIMARY KEY,
    name          VARCHAR(200) NOT NULL,
    description   TEXT,
    price         NUMERIC(10,2) NOT NULL,
    category      VARCHAR(50) NOT NULL,
    image_file    VARCHAR(100),
    collection_id INT NOT NULL REFERENCES collections(id),
    master_id     INT REFERENCES masters(id),
    created_at    TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMP NOT NULL DEFAULT NOW()
);

-- Записи (бронирования)
CREATE TABLE bookings (
    id           SERIAL PRIMARY KEY,
    user_id      INT NOT NULL REFERENCES users(id),
    service_id   INT NOT NULL REFERENCES services(id),
    master_id    INT NOT NULL REFERENCES masters(id),
    booking_date DATE NOT NULL,
    queue_number INT NOT NULL,
    status       VARCHAR(50) NOT NULL DEFAULT 'Pending'
);

-- Отзывы
CREATE TABLE reviews (
    id          SERIAL PRIMARY KEY,
    user_id     INT NOT NULL REFERENCES users(id),
    target_type VARCHAR(20) NOT NULL,
    service_id  INT REFERENCES services(id),
    master_id   INT REFERENCES masters(id),
    rating      SMALLINT NOT NULL CHECK (rating BETWEEN 1 AND 5),
    comment     TEXT,
    created_at  TIMESTAMP NOT NULL DEFAULT NOW()
);

-- Заявки на повышение квалификации
CREATE TABLE qualification_requests (
    id         SERIAL PRIMARY KEY,
    master_id  INT NOT NULL REFERENCES masters(id),
    status     VARCHAR(50) NOT NULL DEFAULT 'Pending',
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);
