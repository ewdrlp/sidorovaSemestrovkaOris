-- 1. Таблица Карт (для страницы "Карточки")
CREATE TABLE Cards (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    card_type VARCHAR(50) NOT NULL,     -- 'Игровая', 'Сюжетная', 'Рубашка'
    description TEXT,                   -- Описание для модального окна
    image_url VARCHAR(255),
    points INTEGER DEFAULT 0            -- Победные очки
);

-- 2. Таблица Пользователей (для Входа/Регистрации)
CREATE TABLE Users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(20) DEFAULT 'User',    -- 'Admin' или 'User'
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 3. Таблица Дополнений (для страницы "Об игре")
CREATE TABLE Expansions (
    id SERIAL PRIMARY KEY,
    title VARCHAR(100) NOT NULL,
    release_year INTEGER NOT NULL,
    description TEXT
);

-- 4. Таблица Статей (для Админки)
CREATE TABLE Articles (
    id SERIAL PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    content TEXT NOT NULL,
    author_id INTEGER REFERENCES Users(id), -- Внешний ключ (Foreign Key)
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- --- ЗАПОЛНЕНИЕ НАЧАЛЬНЫМИ ДАННЫМИ ---

INSERT INTO Expansions (title, release_year, description) VALUES 
('Белоснежка', 2014, 'Первое дополнение к базовой игре.'),
('Красная Шапочка', 2015, 'Второе дополнение.'),
('Золушка', 2016, 'Третье дополнение.'),
('Русалочка', 2017, 'Четвертое дополнение.');

-- Вставляем карты (теперь с описанием и очками!)
INSERT INTO Cards (name, card_type, description, image_url, points) VALUES 
('Ведьма', 'Игровая', '<p>Вы не можете брать карты из колоды. Вы можете играть 1 дополнительную карту с руки. Если у вас не осталось карт на руке или если карты закончились в колоде, вы проигрываете.</p>', 'images/cards/ведьма.jpg', 0),
('Дракон', 'Игровая', '<p>Сбросьте 1 разыгранное место и 1 разыгранного мужчину. Получите 2 ПО за каждую сброшенную карту.</p>', 'images/cards/дракон.jpg', 2),
('Проклятый замок', 'Игровая', '<p>Постоянный эффект: если у вас есть разыгранный злодей, получите 1 дополнительное ПО.</p>', 'images/cards/замок.jpg', 2),
('Сюжет А1', 'Сюжетная', '<p>Битва на Позабытых болотах. В конце игры вы получаете дополнительные очки за предметы.</p>', 'images/cards/сюжетА1.jpg', 0);

INSERT INTO Users (username, email, password_hash, role) VALUES 
('admin', 'admin@darktales.ru', '123456', 'Admin');