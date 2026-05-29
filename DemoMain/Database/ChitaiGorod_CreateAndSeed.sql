/*
  База ChitaiGorodDemo для проекта DemoMain.
  Таблицы разнесены на справочники, товары, заказы и строки заказа, чтобы схема соответствовала 3НФ.
  Запуск в SSMS: открыть файл и выполнить весь скрипт.
  Запуск из терминала: sqlcmd -S . -E -C -f 65001 -i Database\ChitaiGorod_CreateAndSeed.sql
*/
IF DB_ID(N'ChitaiGorodDemo') IS NULL CREATE DATABASE ChitaiGorodDemo;
GO
USE ChitaiGorodDemo;
GO
DROP TABLE IF EXISTS dbo.OrderItems;
DROP TABLE IF EXISTS dbo.Orders;
DROP TABLE IF EXISTS dbo.Products;
DROP TABLE IF EXISTS dbo.Users;
DROP TABLE IF EXISTS dbo.PickupPoints;
DROP TABLE IF EXISTS dbo.OrderStatuses;
DROP TABLE IF EXISTS dbo.Roles;
DROP TABLE IF EXISTS dbo.Categories;
DROP TABLE IF EXISTS dbo.Units;
DROP TABLE IF EXISTS dbo.Suppliers;
DROP TABLE IF EXISTS dbo.Manufacturers;
GO
CREATE TABLE dbo.Roles (
    RoleId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    Name nvarchar(50) NOT NULL CONSTRAINT UQ_Roles_Name UNIQUE
);
CREATE TABLE dbo.Users (
    UserId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    RoleId int NOT NULL,
    FullName nvarchar(150) NOT NULL,
    Login nvarchar(100) NOT NULL CONSTRAINT UQ_Users_Login UNIQUE,
    Password nvarchar(100) NOT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId)
);
CREATE TABLE dbo.Categories (
    CategoryId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
    Name nvarchar(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
);
CREATE TABLE dbo.Units (
    UnitId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Units PRIMARY KEY,
    Name nvarchar(30) NOT NULL CONSTRAINT UQ_Units_Name UNIQUE
);
CREATE TABLE dbo.Suppliers (
    SupplierId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Suppliers PRIMARY KEY,
    Name nvarchar(150) NOT NULL CONSTRAINT UQ_Suppliers_Name UNIQUE
);
CREATE TABLE dbo.Manufacturers (
    ManufacturerId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Manufacturers PRIMARY KEY,
    Name nvarchar(150) NOT NULL CONSTRAINT UQ_Manufacturers_Name UNIQUE
);
CREATE TABLE dbo.Products (
    ProductId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Article nvarchar(30) NOT NULL CONSTRAINT UQ_Products_Article UNIQUE,
    Name nvarchar(250) NOT NULL,
    UnitId int NOT NULL,
    Price decimal(10,2) NOT NULL,
    SupplierId int NOT NULL,
    ManufacturerId int NOT NULL,
    CategoryId int NOT NULL,
    DiscountPercent int NOT NULL CONSTRAINT CK_Products_Discount CHECK (DiscountPercent BETWEEN 0 AND 99),
    StockQuantity int NOT NULL CONSTRAINT CK_Products_Stock CHECK (StockQuantity >= 0),
    Description nvarchar(1000) NOT NULL CONSTRAINT DF_Products_Description DEFAULT N'',
    Photo nvarchar(260) NOT NULL CONSTRAINT DF_Products_Photo DEFAULT N'Res/picture.png',
    CONSTRAINT FK_Products_Units FOREIGN KEY (UnitId) REFERENCES dbo.Units(UnitId),
    CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierId) REFERENCES dbo.Suppliers(SupplierId),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerId) REFERENCES dbo.Manufacturers(ManufacturerId),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId)
);
CREATE TABLE dbo.PickupPoints (
    PickupPointId int NOT NULL CONSTRAINT PK_PickupPoints PRIMARY KEY,
    Address nvarchar(250) NOT NULL CONSTRAINT UQ_PickupPoints_Address UNIQUE
);
CREATE TABLE dbo.OrderStatuses (
    OrderStatusId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderStatuses PRIMARY KEY,
    Name nvarchar(50) NOT NULL CONSTRAINT UQ_OrderStatuses_Name UNIQUE
);
CREATE TABLE dbo.Orders (
    OrderId int NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    OrderDate date NULL,
    DeliveryDate date NULL,
    PickupPointId int NOT NULL,
    UserId int NULL,
    OrderStatusId int NOT NULL,
    ReceiveCode nvarchar(20) NOT NULL,
    CustomerNameSnapshot nvarchar(150) NOT NULL CONSTRAINT DF_Orders_Customer DEFAULT N'',
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY (PickupPointId) REFERENCES dbo.PickupPoints(PickupPointId),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId) ON DELETE SET NULL,
    CONSTRAINT FK_Orders_OrderStatuses FOREIGN KEY (OrderStatusId) REFERENCES dbo.OrderStatuses(OrderStatusId)
);
CREATE TABLE dbo.OrderItems (
    OrderItemId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
    OrderId int NOT NULL,
    ProductId int NOT NULL,
    Quantity int NOT NULL CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId)
);
GO
INSERT INTO dbo.Roles (Name) VALUES (N'Администратор');
INSERT INTO dbo.Roles (Name) VALUES (N'Менеджер');
INSERT INTO dbo.Roles (Name) VALUES (N'Авторизированный клиент');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT RoleId FROM dbo.Roles WHERE Name=N'Администратор'), N'Никифорова Анна Семеновна', N'94d5ous@gmail.com', N'uzWC67');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT RoleId FROM dbo.Roles WHERE Name=N'Администратор'), N'Стелина Евгения Петровна', N'uth4iz@mail.com', N'2L6KZG');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT RoleId FROM dbo.Roles WHERE Name=N'Администратор'), N'Михайлюк Анна Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT RoleId FROM dbo.Roles WHERE Name=N'Менеджер'), N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT RoleId FROM dbo.Roles WHERE Name=N'Менеджер'), N'Ворсин Петр Евгеньевич', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT RoleId FROM dbo.Roles WHERE Name=N'Менеджер'), N'Старикова Елена Павловна', N'4np6se@mail.com', N'AtnDjr');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT RoleId FROM dbo.Roles WHERE Name=N'Авторизированный клиент'), N'Никифорова Весения Николаевна', N'yzls62@outlook.com', N'JlFRCZ');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT RoleId FROM dbo.Roles WHERE Name=N'Авторизированный клиент'), N'Сазонов Руслан Германович', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT RoleId FROM dbo.Roles WHERE Name=N'Авторизированный клиент'), N'Одинцов Серафим Артёмович', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO dbo.Users (RoleId, FullName, Login, Password) VALUES ((SELECT RoleId FROM dbo.Roles WHERE Name=N'Авторизированный клиент'), N'Степанов Михаил Артёмович', N'wpmrc3do@tutanota.com', N'RSbvHv');
GO
INSERT INTO dbo.Units (Name) VALUES (N'шт.');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Виктор Астафьев');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Гилберт Кит Честертон');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Кирилл Каланджи');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Людмила Улицкая');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Аркадий Гайдар');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Юрий Родичев');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Дэниел Джей Барретт');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Шон Кэрролл');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Яков Гордин');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Иосиф Бродский');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Янь Чуннянь Янь Чуннянь');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Дмитрий Мережковский');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Дмитрий Щербаков');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Роджер Осборн, Дэн Стерджис');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Любовь Беликова, Инна Ерофеева, Татьяна Шутова');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Сергей Моргачев');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Екатерина Габарта, Ирина Игнатьева');
INSERT INTO dbo.Suppliers (Name) VALUES (N'Татьяна Лопаткина, Софья Маннапова');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Яуза');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Т8 Издательские технологии');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Прогресс книга');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Время');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Лениздат');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Неолит');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Амрита-Русь');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Златоуст');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'Аспект Пресс');
INSERT INTO dbo.Manufacturers (Name) VALUES (N'ВКН');
INSERT INTO dbo.Categories (Name) VALUES (N'Художественная литература');
INSERT INTO dbo.Categories (Name) VALUES (N'Учебник для вузов');
INSERT INTO dbo.Categories (Name) VALUES (N'Хрестоматия');
INSERT INTO dbo.Categories (Name) VALUES (N'Учебное пособие');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'А112Т4', N'Прокляты и убиты', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 585.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Виктор Астафьев'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Яуза'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Художественная литература'), 25, 6, N'Роман-эпопею "Прокляты и убиты" Виктора Астафьева по праву считают одним из самых сильных и пронзительных произведений отечественной военной прозы.', N'Res/1.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'G843H5', N'Тайны и загадки отца БраунаТайны и загадки отца Брауна', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 193.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Гилберт Кит Честертон'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Яуза'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Художественная литература'), 30, 9, N'Гилберт Кит Честертон — признанный классик английской литературы, один из самых ярких писателей первой половины XX века. Классикой стали его романы и многочисленные эссе, однако любовь массового читателя принесли ему рассказы об отце Брауне, тихом, застенчивом священнике, мастерски раскрывающем наиболее запутанные загадки и преступления.', N'Res/2.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'D325D4', N'Девайс', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 1599.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Кирилл Каланджи'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Т8 Издательские технологии'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Художественная литература'), 5, 12, N'Молодой фрилансер Захар Скаро устраивается на очередную подработку. Задача, казалось бы, тривиальная: тестирование нового устройства. Вот только вопрос в том, тестированием какой реальности занимается этот новый Девайс?', N'Res/3.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'S432T5', N'Необыкновенное обыкновенное чудо. Школьные истории', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 549.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Людмила Улицкая'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Т8 Издательские технологии'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Художественная литература'), 15, 15, N'', N'Res/4.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'F325D4', N'Чук и Гек', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 209.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Аркадий Гайдар'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Т8 Издательские технологии'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Художественная литература'), 18, 3, N'В книгу вошли повести и рассказы Аркадия Петровича Гайдара: "Чук и Гек", "Горячий камень" и "Сказка о военной тайне, о Мальчише-Кибальчише и его твердом слове"', N'Res/5.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'G432G6', N'Информационная безопасность. Национальные стандарты Российской Федерации. 3-е издание. Учебное пособие', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 3899.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Юрий Родичев'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Прогресс книга'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Учебник для вузов'), 22, 3, N'В учебном пособии рассмотрено более 300 действующих открытых документов национальной системы стандартизации Российской Федерации, включая международные и межгосударственные стандарты в области информационной безопасности по состоянию на начало 2023 года.', N'Res/6.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'H542F5', N'Linux. Командная строка. Лучшие практики', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 1799.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Дэниел Джей Барретт'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Прогресс книга'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Учебник для вузов'), 4, 5, N'Перейдите на новый уровень работы в Linux! Если вы системный администратор, разработчик программного обеспечения, SRE-инженер или пользователь Linux, книга поможет вам работать быстрее, элегантнее и эффективнее.', N'Res/7.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'C346F5', N'Квантовые миры и возникновение пространства-времени', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 1349.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Шон Кэрролл'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Прогресс книга'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Учебник для вузов'), 5, 4, N'Шон Кэрролл — физик-теоретик и один из самых известных в мире популяризаторов науки — заставляет нас по-новому взглянуть на физику. Столкновение с главной загадкой квантовой механики полностью поменяет наши представления о пространстве и времени.', N'Res/8.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'F256G6', N'Вселенная. Происхождение жизни, смысл нашего существования и огромный космос', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 1799.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Шон Кэрролл'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Прогресс книга'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Учебник для вузов'), 6, 2, N'Знаменитый физик Шон Кэрролл в свойственной ему увлекательной манере объясняет принципы, которые лежат в основах научных революций от Дарвина до Эйнштейна, и показывает как невероятные научные открытия последнего столетия изменили наш мир.', N'Res/picture.png');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'J532V5', N'Пушкин. Бродский. Империя и судьба. В 2-х томах (комплект из 2-х книг)', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 529.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Яков Гордин'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Время'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Хрестоматия'), 8, 6, N'Первая книга двухтомника «Пушкин. Бродский. Империя и судьба» пронизана пушкинской темой. Пушкин — «певец империи и свободы» — присутствует даже там, где он впрямую не упоминается, ибо его судьба, как и судьба других героев книги, органично связана с трагедией великой империи.', N'Res/10.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'G643F4', N'Иосиф Бродский. Избранные эссе (комплект из 6-ти книг)', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 4925.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Иосиф Бродский'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Лениздат'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Хрестоматия'), 2, 24, N'Шесть сборников избранных эссе Иосифа Бродского (1940-1996), великого поэта, драматурга, мыслителя, лауреата Нобелевской премии по литературе (1987): «Будущее или далекое прошлое», «Верь своей боли», «Как читать книгу», «О русской литературе», «О тирании», «Путеводитель по переименованному городу». Все тексты представлены на английском языке и в переводе на русский и открывают автора не только как поэта, но как историка, критика, и глубокого и ироничного мыслителя.', N'Res/11.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'J326V5', N'Тысячелетие императорской керамикиv', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 2599.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Янь Чуннянь Янь Чуннянь'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Лениздат'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Хрестоматия'), 5, 4, N'Фарфор стал величайшим символом китайской культуры. Это одно из выдающихся изобретений, внесших неоценимый вклад в мировую цивилизацию.', N'Res/12.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'J632F6', N'Вечные спутники: Портреты из всемирной литературы', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 1599.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Дмитрий Мережковский'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Лениздат'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Хрестоматия'), 0, 6, N'Книга "Вечные спутники" - это цикл критических очерков о культуре и великих литераторах, сопровождавших жизнь и творчество русского писателя, поэта, литературного критика и общественного деятеля Дмитрия Мережковского (1865–1941).', N'Res/13.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'G632H6', N'Формирование литературной репутации Н.Г.Чернышевского в ХIX-XXI веках', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 1349.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Дмитрий Щербаков'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Неолит'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Хрестоматия'), 2, 8, N'Монография Д. А. Щербакова - новаторская. Поэтапно рассмотрены не только многочисленные суждения известных отечественных и зарубежных критиков, литературоведов, философов и политиков, различным образом характеризовавших Н. Г. Чернышевского в связи и вне связи со знаменитым романом "Что делать?', N'Res/14.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'M642E5', N'Теория искусства. Краткий путеводитель', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 879.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Роджер Осборн, Дэн Стерджис'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Неолит'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Хрестоматия'), 3, 2, N'', N'Res/15.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'G543F5', N'Религиозные верования с древнейших времен до наших дней', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 879.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Дмитрий Щербаков'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Амрита-Русь'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Хрестоматия'), 4, 6, N'Настоящее издание представляет собой сборник переводов лекций по истории дохристианских и нехристианских религий, прочитанных в Лондоне в период с 1888 по 1891 гг. авторитетными исследователями данного раздела религиоведения.', N'Res/16.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'B653G6', N'Русский язык: Первые шаги. Часть 3. Учебное пособие', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 2699.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Любовь Беликова, Инна Ерофеева, Татьяна Шутова'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Златоуст'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Учебное пособие'), 8, 9, N'Пособие является завершающей частью учебного комплекса. Третья часть содержит 10 уроков (21-30, последний-повторительный). Усвоение лексико-грамматического материала рассчитано примерно на 200-240 часов аудиторных занятий.', N'Res/17.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'J735J7', N'Синтетический образ индивидуального психического мира', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 1099.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Сергей Моргачев'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Златоуст'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Хрестоматия'), 9, 4, N'Психика подобна определенным объектам, это фиксируют сами люди в языке и искусстве. В данном исследовании рассматриваются в этом плане образы сосуда, воронки, дерева и крепости.', N'Res/18.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'H436H7', N'Английский язык в спорте: Учебное пособие', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 1999.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Екатерина Габарта, Ирина Игнатьева'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Аспект Пресс'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Учебное пособие'), 2, 0, N'Учебное пособие подготовлено для слушателей, изу чающих английский язык как язык специальности', N'Res/19.jpg');
INSERT INTO dbo.Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, Photo) VALUES (N'H475R5', N'Лексика и грамматика современного китайского языка (к тому II учебника «Новый практический курс китайского языка» под редакцией Лю Сюня): учебное пособие', (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 608.0, (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Татьяна Лопаткина, Софья Маннапова'), (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'ВКН'), (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Учебное пособие'), 25, 12, N'Пособие выступает дополнением ко второму тому учебника «Новый практический курс китайского языка» (под редакцией Лю Сюня).', N'Res/20.jpg');
GO
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (1, N'420151, г. Лесной, ул. Вишневая, 32');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (2, N'125061, г. Лесной, ул. Подгорная, 8');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (3, N'630370, г. Лесной, ул. Шоссейная, 24');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (4, N'400562, г. Лесной, ул. Зеленая, 32');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (5, N'614510, г. Лесной, ул. Маяковского, 47');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (6, N'410542, г. Лесной, ул. Светлая, 46');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (7, N'620839, г. Лесной, ул. Цветочная, 8');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (8, N'443890, г. Лесной, ул. Коммунистическая, 1');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (9, N'603379, г. Лесной, ул. Спортивная, 46');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (10, N'603721, г. Лесной, ул. Гоголя, 41');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (11, N'410172, г. Лесной, ул. Северная, 13');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (12, N'614611, г. Лесной, ул. Молодежная, 50');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (13, N'454311, г.Лесной, ул. Новая, 19');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (14, N'660007, г.Лесной, ул. Октябрьская, 19');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (15, N'603036, г. Лесной, ул. Садовая, 4');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (16, N'394060, г.Лесной, ул. Фрунзе, 43');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (17, N'410661, г. Лесной, ул. Школьная, 50');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (18, N'625590, г. Лесной, ул. Коммунистическая, 20');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (19, N'625683, г. Лесной, ул. 8 Марта');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (20, N'450983, г.Лесной, ул. Комсомольская, 26');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (21, N'394782, г. Лесной, ул. Чехова, 3');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (22, N'603002, г. Лесной, ул. Дзержинского, 28');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (23, N'450558, г. Лесной, ул. Набережная, 30');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (24, N'344288, г. Лесной, ул. Чехова, 1');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (25, N'614164, г.Лесной,  ул. Степная, 30');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (26, N'394242, г. Лесной, ул. Коммунистическая, 43');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (27, N'660540, г. Лесной, ул. Солнечная, 25');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (28, N'125837, г. Лесной, ул. Шоссейная, 40');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (29, N'125703, г. Лесной, ул. Партизанская, 49');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (30, N'625283, г. Лесной, ул. Победы, 46');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (31, N'614753, г. Лесной, ул. Полевая, 35');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (32, N'426030, г. Лесной, ул. Маяковского, 44');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (33, N'450375, г. Лесной ул. Клубная, 44');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (34, N'625560, г. Лесной, ул. Некрасова, 12');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (35, N'630201, г. Лесной, ул. Комсомольская, 17');
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES (36, N'190949, г. Лесной, ул. Мичурина, 26');
GO
INSERT INTO dbo.OrderStatuses (Name) VALUES (N'Завершен');
INSERT INTO dbo.OrderStatuses (Name) VALUES (N'Новый');
INSERT INTO dbo.Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, OrderStatusId, ReceiveCode, CustomerNameSnapshot) VALUES (1, '2024-02-27', '2024-04-20', 1, (SELECT UserId FROM dbo.Users WHERE FullName=N'Степанов Михаил Артёмович'), (SELECT OrderStatusId FROM dbo.OrderStatuses WHERE Name=N'Завершен'), N'901', N'Степанов Михаил Артёмович');
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (1, (SELECT ProductId FROM dbo.Products WHERE Article=N'А112Т4'), 2);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (1, (SELECT ProductId FROM dbo.Products WHERE Article=N'G843H5'), 2);
INSERT INTO dbo.Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, OrderStatusId, ReceiveCode, CustomerNameSnapshot) VALUES (2, '2023-09-28', '2024-04-21', 11, (SELECT UserId FROM dbo.Users WHERE FullName=N'Никифорова Весения Николаевна'), (SELECT OrderStatusId FROM dbo.OrderStatuses WHERE Name=N'Завершен'), N'902', N'Никифорова Весения Николаевна');
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (2, (SELECT ProductId FROM dbo.Products WHERE Article=N'G843H5'), 1);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (2, (SELECT ProductId FROM dbo.Products WHERE Article=N'А112Т4'), 1);
INSERT INTO dbo.Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, OrderStatusId, ReceiveCode, CustomerNameSnapshot) VALUES (3, '2024-03-21', '2024-04-22', 2, (SELECT UserId FROM dbo.Users WHERE FullName=N'Сазонов Руслан Германович'), (SELECT OrderStatusId FROM dbo.OrderStatuses WHERE Name=N'Завершен'), N'903', N'Сазонов Руслан Германович');
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (3, (SELECT ProductId FROM dbo.Products WHERE Article=N'D325D4'), 10);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (3, (SELECT ProductId FROM dbo.Products WHERE Article=N'S432T5'), 10);
INSERT INTO dbo.Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, OrderStatusId, ReceiveCode, CustomerNameSnapshot) VALUES (4, '2024-02-20', '2024-04-23', 11, (SELECT UserId FROM dbo.Users WHERE FullName=N'Одинцов Серафим Артёмович'), (SELECT OrderStatusId FROM dbo.OrderStatuses WHERE Name=N'Завершен'), N'904', N'Одинцов Серафим Артёмович');
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (4, (SELECT ProductId FROM dbo.Products WHERE Article=N'F325D4'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (4, (SELECT ProductId FROM dbo.Products WHERE Article=N'D325D4'), 4);
INSERT INTO dbo.Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, OrderStatusId, ReceiveCode, CustomerNameSnapshot) VALUES (5, '2024-03-17', '2024-04-24', 2, (SELECT UserId FROM dbo.Users WHERE FullName=N'Степанов Михаил Артёмович'), (SELECT OrderStatusId FROM dbo.OrderStatuses WHERE Name=N'Завершен'), N'905', N'Степанов Михаил Артёмович');
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (5, (SELECT ProductId FROM dbo.Products WHERE Article=N'G432G6'), 20);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (5, (SELECT ProductId FROM dbo.Products WHERE Article=N'H542F5'), 20);
INSERT INTO dbo.Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, OrderStatusId, ReceiveCode, CustomerNameSnapshot) VALUES (6, '2024-03-01', '2024-04-25', 15, (SELECT UserId FROM dbo.Users WHERE FullName=N'Никифорова Весения Николаевна'), (SELECT OrderStatusId FROM dbo.OrderStatuses WHERE Name=N'Завершен'), N'906', N'Никифорова Весения Николаевна');
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (6, (SELECT ProductId FROM dbo.Products WHERE Article=N'А112Т4'), 2);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (6, (SELECT ProductId FROM dbo.Products WHERE Article=N'G843H5'), 2);
INSERT INTO dbo.Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, OrderStatusId, ReceiveCode, CustomerNameSnapshot) VALUES (7, NULL, '2024-04-26', 3, (SELECT UserId FROM dbo.Users WHERE FullName=N'Сазонов Руслан Германович'), (SELECT OrderStatusId FROM dbo.OrderStatuses WHERE Name=N'Завершен'), N'907', N'Сазонов Руслан Германович');
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (7, (SELECT ProductId FROM dbo.Products WHERE Article=N'C346F5'), 3);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (7, (SELECT ProductId FROM dbo.Products WHERE Article=N'F256G6'), 3);
INSERT INTO dbo.Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, OrderStatusId, ReceiveCode, CustomerNameSnapshot) VALUES (8, '2024-03-31', '2024-04-27', 19, (SELECT UserId FROM dbo.Users WHERE FullName=N'Одинцов Серафим Артёмович'), (SELECT OrderStatusId FROM dbo.OrderStatuses WHERE Name=N'Новый'), N'908', N'Одинцов Серафим Артёмович');
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (8, (SELECT ProductId FROM dbo.Products WHERE Article=N'F325D4'), 1);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (8, (SELECT ProductId FROM dbo.Products WHERE Article=N'G432G6'), 1);
INSERT INTO dbo.Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, OrderStatusId, ReceiveCode, CustomerNameSnapshot) VALUES (9, '2024-04-02', '2024-04-28', 5, (SELECT UserId FROM dbo.Users WHERE FullName=N'Степанов Михаил Артёмович'), (SELECT OrderStatusId FROM dbo.OrderStatuses WHERE Name=N'Новый'), N'909', N'Степанов Михаил Артёмович');
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (9, (SELECT ProductId FROM dbo.Products WHERE Article=N'J532V5'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (9, (SELECT ProductId FROM dbo.Products WHERE Article=N'F256G6'), 1);
INSERT INTO dbo.Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, OrderStatusId, ReceiveCode, CustomerNameSnapshot) VALUES (10, '2024-04-03', '2024-04-29', 19, (SELECT UserId FROM dbo.Users WHERE FullName=N'Степанов Михаил Артёмович'), (SELECT OrderStatusId FROM dbo.OrderStatuses WHERE Name=N'Новый'), N'910', N'Степанов Михаил Артёмович');
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (10, (SELECT ProductId FROM dbo.Products WHERE Article=N'F256G6'), 5);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES (10, (SELECT ProductId FROM dbo.Products WHERE Article=N'J532V5'), 5);
GO
/* Import warnings:
   Order 7: invalid OrderDate: 30.02.2024; saved as NULL
*/
