CREATE DATABASE IF NOT EXISTS azimuth_db
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE azimuth_db;

CREATE TABLE IF NOT EXISTS employees (
    id INT AUTO_INCREMENT PRIMARY KEY,
    full_name VARCHAR(150) NOT NULL,
    phone VARCHAR(40),
    role VARCHAR(80) NOT NULL,
    exp INT NOT NULL DEFAULT 0,
    service_type VARCHAR(100),
    CHECK (exp >= 0)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS clients (
    id INT AUTO_INCREMENT PRIMARY KEY,
    full_name VARCHAR(150) NOT NULL,
    phone VARCHAR(40),
    email VARCHAR(150),
    status VARCHAR(80) NOT NULL DEFAULT 'Новый'
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS apartments (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    price DECIMAL(15,2) NOT NULL,
    `type` VARCHAR(40) NOT NULL,
    rooms INT NOT NULL,
    area DOUBLE NOT NULL,
    CHECK (price >= 0),
    CHECK (rooms >= 0),
    CHECK (area >= 0)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS requests (
    id INT AUTO_INCREMENT PRIMARY KEY,
    description TEXT NOT NULL,
    client_name VARCHAR(150) NOT NULL,
    status VARCHAR(80) NOT NULL DEFAULT 'Новая',
    employee_name VARCHAR(150) NOT NULL DEFAULT 'Не назначен',
    service_type VARCHAR(100),
    city VARCHAR(100),
    budget_from DECIMAL(15,2),
    budget_to DECIMAL(15,2),
    rooms INT NULL,
    wishes TEXT,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CHECK (budget_from IS NULL OR budget_from >= 0),
    CHECK (budget_to IS NULL OR budget_to >= 0),
    CHECK (budget_from IS NULL OR budget_to IS NULL OR budget_from <= budget_to)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    login VARCHAR(80) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(40) NOT NULL,
    full_name VARCHAR(150) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS event_log (
    id INT AUTO_INCREMENT PRIMARY KEY,
    event_text VARCHAR(1000) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

INSERT IGNORE INTO employees (id, full_name, phone, role, exp, service_type) VALUES
(1,'Иванов Иван','+7-999-111-22-33','Риелтор',5,'Работа'),
(2,'Петрова Анна','+7-999-444-55-66','Юрист',10,'Консультация'),
(3,'Сидоров Олег','+7-999-777-88-99','Брокер',3,'Работа'),
(4,'Смирнова Елена','+7-999-111-22-44','Риелтор',4,'Продажа'),
(5,'Кузнецов Павел','+7-999-111-22-55','Риелтор',6,'Аренда'),
(6,'Попова Мария','+7-999-111-22-66','Юрист',8,'Консультация'),
(7,'Васильев Дмитрий','+7-999-111-22-77','Риелтор',2,'Продажа'),
(8,'Соколова Ольга','+7-999-111-22-88','Брокер',9,'Аренда'),
(9,'Михайлов Артем','+7-999-111-22-99','Риелтор',7,'Продажа'),
(10,'Новикова Ирина','+7-999-222-11-10','Риелтор',3,'Аренда'),
(11,'Федоров Максим','+7-999-222-11-11','Юрист',12,'Консультация'),
(12,'Морозова Дарья','+7-999-222-11-12','Риелтор',5,'Продажа'),
(13,'Волков Андрей','+7-999-222-11-13','Брокер',6,'Аренда'),
(14,'Алексеева Татьяна','+7-999-222-11-14','Риелтор',4,'Продажа'),
(15,'Лебедев Роман','+7-999-222-11-15','Риелтор',8,'Аренда'),
(16,'Семенова Екатерина','+7-999-222-11-16','Юрист',7,'Консультация'),
(17,'Егоров Николай','+7-999-222-11-17','Риелтор',3,'Продажа'),
(18,'Павлова Светлана','+7-999-222-11-18','Брокер',11,'Аренда'),
(19,'Козлов Михаил','+7-999-222-11-19','Риелтор',5,'Продажа'),
(20,'Степанова Наталья','+7-999-222-11-20','Администратор',6,'Работа');

INSERT IGNORE INTO clients (id, full_name, phone, email, status) VALUES
(1,'Смирнов Алексей','+7-912-345-67-89','alex@mail.ru','Новый'),
(2,'Андреева Мария','+7-912-345-67-90','maria@mail.ru','Активный'),
(3,'Петров Сергей','+7-912-345-67-91','sergey@mail.ru','Активный'),
(4,'Иванова Анна','+7-912-345-67-92','anna@mail.ru','Новый'),
(5,'Сидоров Дмитрий','+7-912-345-67-93','dmitry@mail.ru','Активный'),
(6,'Кузнецова Елена','+7-912-345-67-94','elena@mail.ru','Новый'),
(7,'Попов Артем','+7-912-345-67-95','artem@mail.ru','Активный'),
(8,'Васильева Ольга','+7-912-345-67-96','olga@mail.ru','Новый'),
(9,'Михайлов Павел','+7-912-345-67-97','pavel@mail.ru','Активный'),
(10,'Соколова Ирина','+7-912-345-67-98','irina@mail.ru','Новый'),
(11,'Новиков Максим','+7-912-345-67-99','max@mail.ru','Активный'),
(12,'Федорова Дарья','+7-912-345-68-00','daria@mail.ru','Новый'),
(13,'Морозов Андрей','+7-912-345-68-01','andrey@mail.ru','Активный'),
(14,'Волкова Татьяна','+7-912-345-68-02','tatiana@mail.ru','Новый'),
(15,'Алексеев Роман','+7-912-345-68-03','roman@mail.ru','Активный'),
(16,'Лебедева Екатерина','+7-912-345-68-04','kate@mail.ru','Новый'),
(17,'Егоров Николай','+7-912-345-68-05','nikolay@mail.ru','Активный'),
(18,'Павлова Светлана','+7-912-345-68-06','sveta@mail.ru','Новый'),
(19,'Козлов Михаил','+7-912-345-68-07','mikhail@mail.ru','Активный'),
(20,'Степанова Наталья','+7-912-345-68-08','natalia@mail.ru','Новый');

INSERT IGNORE INTO apartments (id, title, price, `type`, rooms, area) VALUES
(1,'ул. Ленина, 5',3500000,'Продажа',1,35.0),
(2,'ул. Гагарина, 12',5000000,'Продажа',2,54.5),
(3,'ул. Пушкина, 10',8500000,'Продажа',3,78.2),
(4,'ул. Мира, 8',25000,'Аренда',1,32.0),
(5,'ул. Строителей, 15',40000,'Аренда',2,50.0),
(6,'ул. Центральная, 3',2000000,'Продажа',1,25.0),
(7,'ул. Заречная, 22',12000000,'Продажа',4,110.0),
(8,'ул. Садовая, 7',45000,'Аренда',2,52.0),
(9,'ул. Лесная, 14',35000,'Аренда',3,65.0),
(10,'ул. Северная, 1',3800000,'Продажа',1,38.0),
(11,'ул. Молодежная, 4',4200000,'Продажа',2,48.0),
(12,'ул. Школьная, 9',30000,'Аренда',1,29.0),
(13,'ул. Парковая, 16',7200000,'Продажа',3,72.0),
(14,'ул. Южная, 20',55000,'Аренда',2,60.0),
(15,'ул. Новая, 11',9500000,'Продажа',4,95.0),
(16,'ул. Речная, 6',27000,'Аренда',1,31.0),
(17,'ул. Победы, 18',6100000,'Продажа',2,58.0),
(18,'ул. Цветочная, 2',38000,'Аренда',2,45.0),
(19,'ул. Спортивная, 25',10500000,'Продажа',3,85.0),
(20,'ул. Березовая, 13',33000,'Аренда',1,34.0),
(21,'ул. Озерная, 17',7800000,'Продажа',3,76.0),
(22,'ул. Комсомольская, 19',48000,'Аренда',2,53.0),
(23,'ул. Гагарина, 30',11500000,'Продажа',4,102.0),
(24,'ул. Тихая, 7',26000,'Аренда',1,27.0),
(25,'ул. Набережная, 21',6900000,'Продажа',2,62.0);

INSERT IGNORE INTO requests
(id, description, client_name, status, employee_name, service_type, city, budget_from, budget_to, rooms, wishes)
VALUES
(1,'Хочу квартиру с балконом','Смирнов Алексей','Новая','Иванов Иван','Покупка','Москва',4000000,6000000,2,'Балкон, рядом метро'),
(2,'Нужна квартира для аренды','Андреева Мария','В работе','Петрова Анна','Аренда','Москва',20000,40000,1,'Мебель'),
(3,'Покупка квартиры для семьи','Петров Сергей','Новая','Не назначен','Покупка','Казань',6000000,9000000,3,'Рядом школа'),
(4,'Поиск небольшой квартиры','Иванова Анна','Новая','Сидоров Олег','Аренда','Самара',20000,35000,1,'Рядом транспорт'),
(5,'Покупка двухкомнатной квартиры','Сидоров Дмитрий','В работе','Кузнецов Павел','Покупка','Москва',4500000,6500000,2,'С ремонтом'),
(6,'Аренда квартиры на год','Кузнецова Елена','Новая','Не назначен','Аренда','Казань',30000,50000,2,'С мебелью'),
(7,'Покупка квартиры в новостройке','Попов Артем','Новая','Попова Мария','Покупка','Екатеринбург',5000000,8000000,2,'Новостройка'),
(8,'Нужна квартира рядом с парком','Васильева Ольга','В работе','Васильев Дмитрий','Аренда','Москва',25000,45000,1,'Рядом парк'),
(9,'Покупка трехкомнатной квартиры','Михайлов Павел','Новая','Не назначен','Покупка','Санкт-Петербург',7000000,10000000,3,'Большая кухня'),
(10,'Аренда квартиры для семьи','Соколова Ирина','Новая','Соколова Ольга','Аренда','Самара',35000,55000,2,'Можно с детьми'),
(11,'Покупка квартиры','Новиков Максим','В работе','Михайлов Артем','Покупка','Москва',3000000,5000000,1,'Балкон'),
(12,'Аренда студии','Федорова Дарья','Новая','Не назначен','Аренда','Казань',20000,30000,0,'Студия'),
(13,'Покупка квартиры с ремонтом','Морозов Андрей','Новая','Новикова Ирина','Покупка','Воронеж',5000000,7500000,2,'Ремонт'),
(14,'Аренда трехкомнатной квартиры','Волкова Татьяна','В работе','Федоров Максим','Аренда','Москва',50000,80000,3,'Парковка'),
(15,'Покупка просторной квартиры','Алексеев Роман','Новая','Не назначен','Покупка','Екатеринбург',8000000,12000000,4,'Лифт'),
(16,'Аренда квартиры на несколько месяцев','Лебедева Екатерина','Новая','Морозова Дарья','Аренда','Новосибирск',25000,40000,1,'Мебель'),
(17,'Покупка квартиры для родителей','Егоров Николай','В работе','Волков Андрей','Покупка','Самара',4000000,6000000,2,'Первый или второй этаж'),
(18,'Поиск квартиры рядом с работой','Павлова Светлана','Новая','Не назначен','Аренда','Москва',30000,50000,1,'Метро рядом'),
(19,'Покупка четырехкомнатной квартиры','Козлов Михаил','Новая','Алексеева Татьяна','Покупка','Санкт-Петербург',9000000,13000000,4,'Две ванные'),
(20,'Аренда квартиры с балконом','Степанова Наталья','В работе','Лебедев Роман','Аренда','Казань',30000,45000,2,'Балкон');

INSERT IGNORE INTO users (id, login, password_hash, role, full_name) VALUES
(1,'admin',TO_BASE64(UNHEX(SHA2('123',256))),'Администратор','Смирнова Ольга'),
(2,'staff',TO_BASE64(UNHEX(SHA2('123',256))),'Сотрудник','Иванов Иван'),
(3,'client',TO_BASE64(UNHEX(SHA2('123',256))),'Клиент','Савенков Илья');

INSERT INTO event_log (event_text) VALUES
('Создана база данных Azimuth'),
('Добавлены тестовые сотрудники, клиенты и объекты недвижимости'),
('Добавлены тестовые заявки');

CREATE OR REPLACE VIEW view_apartments AS
SELECT
    id,
    title,
    price,
    `type`,
    rooms,
    area
FROM apartments;

CREATE OR REPLACE VIEW view_requests AS
SELECT
    id,
    client_name,
    employee_name,
    service_type,
    city,
    budget_from,
    budget_to,
    rooms,
    description,
    wishes,
    status,
    created_at
FROM requests;

CREATE OR REPLACE VIEW view_employees AS
SELECT
    id,
    full_name,
    phone,
    role,
    exp,
    service_type
FROM employees;

CREATE OR REPLACE VIEW view_clients AS
SELECT
    id,
    full_name,
    phone,
    email,
    status
FROM clients;

DELIMITER //

CREATE PROCEDURE AddApartment(
    IN p_title VARCHAR(200),
    IN p_price DECIMAL(15,2),
    IN p_type VARCHAR(40),
    IN p_rooms INT,
    IN p_area DOUBLE
)
BEGIN
    INSERT INTO apartments(title, price, `type`, rooms, area)
    VALUES(p_title, p_price, p_type, p_rooms, p_area);
END //

CREATE PROCEDURE ChangeRequestStatus(
    IN p_id INT,
    IN p_status VARCHAR(80)
)
BEGIN
    UPDATE requests
    SET status = p_status
    WHERE id = p_id;
END //

CREATE PROCEDURE DeleteApartment(
    IN p_id INT
)
BEGIN
    DELETE FROM apartments
    WHERE id = p_id;
END //

CREATE TRIGGER after_request_insert
AFTER INSERT ON requests
FOR EACH ROW
BEGIN
    INSERT INTO event_log(event_text)
    VALUES(CONCAT('Создана заявка №', NEW.id, ' для клиента ', NEW.client_name));
END //

CREATE TRIGGER after_request_update
AFTER UPDATE ON requests
FOR EACH ROW
BEGIN
    IF OLD.status <> NEW.status THEN
        INSERT INTO event_log(event_text)
        VALUES(CONCAT('Изменён статус заявки №', NEW.id, ': ', OLD.status, ' -> ', NEW.status));
    END IF;
END //

CREATE TRIGGER after_apartment_insert
AFTER INSERT ON apartments
FOR EACH ROW
BEGIN
    INSERT INTO event_log(event_text)
    VALUES(CONCAT('Добавлен объект недвижимости: ', NEW.title));
END //

DELIMITER ;

SELECT * FROM employees;
SELECT * FROM clients;
SELECT * FROM apartments;
SELECT * FROM requests;
SELECT * FROM users;
SELECT * FROM event_log;
