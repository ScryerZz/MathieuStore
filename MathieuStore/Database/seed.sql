-- Роли
INSERT INTO roles (name) VALUES ('User'), ('Moderator'), ('Administrator'), ('Master');

-- Коллекции
INSERT INTO collections (name) VALUES
  ('Аниме'), ('Новый год'), ('Хэллоуин'), ('Киберпанк'), ('Нуар');

-- Пользователи
INSERT INTO users (full_name, username, password, contact_info, balance, role_id) VALUES
  ('Администратор Системы', 'admin',    'admin123',  '+7-900-000-0001', 0,      3),
  ('Модератор Каталога',    'moder',    'moder123',  '+7-900-000-0002', 0,      2),
  ('Иван Иванов',           'ivan',     'ivan123',   '+7-900-111-1111', 500.00, 1),
  ('Мария Петрова',         'maria',    'maria123',  '+7-900-222-2222', 300.00, 1),
  ('Алексей Сидоров',       'alexey',   'alexey123', '+7-900-333-3333', 150.00, 1),
  ('Ольга Кузнецова',       'olga',     'olga123',   '+7-900-444-4444', 200.00, 1),
  ('Дмитрий Новиков',       'dmitry',   'dmitry123', '+7-900-555-5555', 0,      1),
  ('Мастер Анна',           'master1',  'master123', '+7-900-666-6666', 0,      4),
  ('Мастер Борис',          'master2',  'master456', '+7-900-777-7777', 0,      4),
  ('Мастер Виктория',       'master3',  'master789', '+7-900-888-8888', 0,      4),
  ('Мастер Геннадий',       'master4',  'masterabc', '+7-900-999-9999', 0,      4),
  ('Клиент Тест',           'testuser', 'test123',   '+7-900-000-0099', 1000.00,1);

-- Мастера
INSERT INTO masters (user_id, qualification_level) VALUES
  ((SELECT id FROM users WHERE username='master1'), 3),
  ((SELECT id FROM users WHERE username='master2'), 2),
  ((SELECT id FROM users WHERE username='master3'), 4),
  ((SELECT id FROM users WHERE username='master4'), 1);

-- Услуги
-- collection_id: 1=Аниме, 2=Новый год, 3=Хэллоуин, 4=Киберпанк, 5=Нуар
INSERT INTO services (name, description, price, category, image_file, collection_id, master_id) VALUES
  ('Кастом Аниме Pr1',      'Кастомизация в стиле аниме',        1500, 'Кастом',  'Pr1.jpg',  1, 1),
  ('Кастом Аниме Pr2',      'Кастомизация персонажа аниме',      1800, 'Кастом',  'Pr2.jpg',  1, 1),
  ('Кастом Новый год Pr3',  'Новогодняя кастомизация',           2000, 'Кастом',  'Pr3.jpg',  2, 2),
  ('Кастом Хэллоуин Pr4',   'Хэллоуинская кастомизация',        1700, 'Кастом',  'Pr4.jpg',  3, 2),
  ('Кастом Киберпанк Pr5',  'Киберпанк стиль',                   2500, 'Кастом',  'Pr5.jpg',  4, 3),
  ('Кастом Нуар Pr6',       'Нуар кастомизация',                 2200, 'Кастом',  'Pr6.jpg',  5, 3),
  ('Кастом Хэллоуин Pr7',   'Хэллоуинская кастомизация 2',      1900, 'Кастом',  'Pr7.jpg',  3, 4),
  ('Кастом Киберпанк Pr8',  'Киберпанк кастомизация 2',         2100, 'Кастом',  'Pr8.jpg',  4, 4),
  ('Кастом Нуар Pr9',       'Нуар стиль 2',                      1600, 'Кастом',  'Pr9.jpg',  5, 1),
  ('Кастом Новый год Pr10', 'Новогодняя кастомизация 2',         3000, 'Кастом',  'Pr10.jpg', 2, 2),
  ('Кастом Аниме Pr11',     'Аниме кастомизация 3',              2800, 'Кастом',  'Pr11.jpg', 1, 3),
  ('Кастом Аниме Pr12',     'Сложная аниме кастомизация',       3500, 'Кастом',  'Pr12.jpg', 1, 4),
  ('Косплей Аниме KL1',     'Косплей аниме персонажа',          4000, 'Косплей', 'KL1.jpg',  1, 1),
  ('Косплей Новый год KL2', 'Новогодний косплей',               3800, 'Косплей', 'KL2.jpg',  2, 2),
  ('Косплей Хэллоуин KL3',  'Хэллоуинский косплей',            3500, 'Косплей', 'KL3.jpg',  3, 3),
  ('Косплей Киберпанк KL4', 'Киберпанк косплей',               4500, 'Косплей', 'KL4.jpg',  4, 4),
  ('Косплей Нуар KL5',      'Нуар косплей',                     4200, 'Косплей', 'KL5.jpg',  5, 1),
  ('Косплей Аниме KL6',     'Аниме косплей 2',                  5000, 'Косплей', 'KL6.jpg',  1, 2),
  ('Косплей Киберпанк KL7', 'Киберпанк косплей 2',              4800, 'Косплей', 'KL7.jpg',  4, 3);

-- Бронирования (минимум 10 записей)
INSERT INTO bookings (user_id, service_id, master_id, booking_date, queue_number, status) VALUES
  ((SELECT id FROM users WHERE username='ivan'),     1,  1, CURRENT_DATE + 1, 1, 'Pending'),
  ((SELECT id FROM users WHERE username='maria'),    2,  1, CURRENT_DATE + 1, 2, 'Pending'),
  ((SELECT id FROM users WHERE username='alexey'),   3,  2, CURRENT_DATE + 2, 1, 'Pending'),
  ((SELECT id FROM users WHERE username='olga'),     4,  2, CURRENT_DATE + 2, 2, 'Pending'),
  ((SELECT id FROM users WHERE username='dmitry'),   5,  3, CURRENT_DATE + 3, 1, 'Pending'),
  ((SELECT id FROM users WHERE username='testuser'), 6,  3, CURRENT_DATE + 3, 2, 'Pending'),
  ((SELECT id FROM users WHERE username='ivan'),     7,  4, CURRENT_DATE + 4, 1, 'Cancelled'),
  ((SELECT id FROM users WHERE username='maria'),    8,  4, CURRENT_DATE + 4, 2, 'Completed'),
  ((SELECT id FROM users WHERE username='alexey'),   9,  1, CURRENT_DATE + 5, 1, 'Pending'),
  ((SELECT id FROM users WHERE username='olga'),     10, 2, CURRENT_DATE + 5, 2, 'Pending');

-- Отзывы (минимум 10 записей)
INSERT INTO reviews (user_id, target_type, service_id, master_id, rating, comment) VALUES
  ((SELECT id FROM users WHERE username='ivan'),     'Service', 1,  NULL, 5, 'Отличная работа!'),
  ((SELECT id FROM users WHERE username='maria'),    'Service', 2,  NULL, 4, 'Очень понравилось'),
  ((SELECT id FROM users WHERE username='alexey'),   'Master',  NULL, 1,  5, 'Профессионал своего дела'),
  ((SELECT id FROM users WHERE username='olga'),     'Master',  NULL, 2,  4, 'Хороший мастер'),
  ((SELECT id FROM users WHERE username='dmitry'),   'Service', 5,  NULL, 5, 'Киберпанк на высоте!'),
  ((SELECT id FROM users WHERE username='testuser'), 'Service', 6,  NULL, 3, 'Неплохо, но можно лучше'),
  ((SELECT id FROM users WHERE username='ivan'),     'Master',  NULL, 3,  5, 'Виктория — лучший мастер!'),
  ((SELECT id FROM users WHERE username='maria'),    'Service', 13, NULL, 5, 'Косплей получился шикарным'),
  ((SELECT id FROM users WHERE username='alexey'),   'Master',  NULL, 4,  4, 'Геннадий старается'),
  ((SELECT id FROM users WHERE username='olga'),     'Service', 16, NULL, 5, 'Киберпанк косплей — огонь!');

-- Заявки на повышение квалификации (минимум 10 записей)
INSERT INTO qualification_requests (master_id, status) VALUES
  (1, 'Approved'),
  (2, 'Approved'),
  (3, 'Approved'),
  (4, 'Approved'),
  (1, 'Approved'),
  (2, 'Rejected'),
  (3, 'Approved'),
  (1, 'Rejected'),
  (4, 'Pending'),
  (2, 'Pending');
