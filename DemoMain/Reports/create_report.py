from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Pt


ROOT = Path(__file__).resolve().parents[1]
REPORT_PATH = ROOT / "Reports" / "Отчет_ЧитайГород_DemoMain.docx"


def add_heading(document: Document, text: str, level: int = 1) -> None:
    heading = document.add_heading(text, level=level)
    for run in heading.runs:
        run.font.name = "Comic Sans MS"


def add_paragraph(document: Document, text: str) -> None:
    paragraph = document.add_paragraph(text)
    for run in paragraph.runs:
        run.font.name = "Comic Sans MS"
        run.font.size = Pt(11)


def add_table(document: Document, headers: list[str], rows: list[list[str]]) -> None:
    table = document.add_table(rows=1, cols=len(headers))
    table.style = "Table Grid"
    for index, header in enumerate(headers):
        table.rows[0].cells[index].text = header

    for row in rows:
        cells = table.add_row().cells
        for index, value in enumerate(row):
            cells[index].text = value


document = Document()
styles = document.styles
styles["Normal"].font.name = "Comic Sans MS"
styles["Normal"].font.size = Pt(11)

title = document.add_paragraph()
title.alignment = WD_ALIGN_PARAGRAPH.CENTER
run = title.add_run("Отчет по выполнению задания\nООО «ЧитайГород»")
run.bold = True
run.font.name = "Comic Sans MS"
run.font.size = Pt(18)

add_paragraph(
    document,
    "Проект выполнен на основе WpfApp2, но адаптирован под предметную область книжного магазина "
    "ООО «ЧитайГород». Реализованы авторизация, каталог товаров, роли пользователей, импорт Excel, "
    "работа с изображениями и заказы.",
)

add_heading(document, "1. Предметная область")
add_paragraph(
    document,
    "Система предназначена для магазина книг. При запуске открывается окно входа: пользователь вводит "
    "логин и пароль из базы данных либо открывает каталог в гостевом режиме. Доступ к функциям зависит "
    "от роли пользователя.",
)
add_table(
    document,
    ["Роль", "Реализованные возможности"],
    [
        ["Гость", "Просмотр товаров без поиска, фильтрации и сортировки."],
        ["Авторизированный клиент", "Просмотр товаров без поиска, фильтрации и сортировки."],
        ["Менеджер", "Просмотр товаров с поиском, фильтрацией и сортировкой; просмотр заказов."],
        ["Администратор", "CRUD товаров, импорт Excel, просмотр и CRUD заказов."],
    ],
)

add_heading(document, "2. База данных и 3НФ")
add_paragraph(
    document,
    "База данных создана в SQL Server под именем ChitaiGorodDemo. Схема вынесена в файл "
    "Database/ChitaiGorod_CreateAndSeed.sql и выполнена через sqlcmd для локального сервера. "
    "Исходная строка состава заказа из Excel разложена на таблицы Orders и OrderItems, поэтому в заказе "
    "нет повторяющихся групп и список товаров не хранится одной строкой.",
)
add_table(
    document,
    ["Таблица", "Назначение", "Ключевые связи"],
    [
        ["Roles", "Справочник ролей.", "1 ко многим с Users."],
        ["Users", "Пользователи системы.", "FK RoleId -> Roles."],
        ["Categories", "Категории товаров.", "1 ко многим с Products."],
        ["Units", "Единицы измерения.", "1 ко многим с Products."],
        ["Suppliers", "Поставщики/авторы.", "1 ко многим с Products."],
        ["Manufacturers", "Производители/издательства.", "1 ко многим с Products."],
        ["Products", "Книги магазина.", "FK на Categories, Units, Suppliers, Manufacturers."],
        ["PickupPoints", "Пункты выдачи.", "1 ко многим с Orders."],
        ["OrderStatuses", "Статусы заказов.", "1 ко многим с Orders."],
        ["Orders", "Шапка заказа.", "FK на Users, PickupPoints, OrderStatuses."],
        ["OrderItems", "Состав заказа.", "FK на Orders и Products."],
    ],
)
add_paragraph(
    document,
    "Схема соответствует третьей нормальной форме: каждая таблица описывает одну сущность, неключевые "
    "атрибуты зависят только от ключа своей таблицы, справочные значения не дублируются в товарах и заказах.",
)

add_heading(document, "3. Импорт данных")
add_paragraph(
    document,
    "В приложение добавлена служба ImportDataService. Она загружает данные из папки "
    "C:\\Users\\hfctj\\OneDrive\\Desktop\\Новая папка (4)\\import: Tovar.xlsx, user_import.xlsx, "
    "Заказ_import.xlsx и Пункты выдачи_import.xlsx. Изображения копируются в папку Res проекта и рядом "
    "с exe, чтобы карточки товаров открывались сразу после импорта.",
)
add_table(
    document,
    ["Импортировано в БД", "Количество"],
    [
        ["Роли", "3"],
        ["Пользователи", "10"],
        ["Товары", "20"],
        ["Пункты выдачи", "36"],
        ["Заказы", "10"],
        ["Строки заказов", "20"],
    ],
)
add_paragraph(
    document,
    "При анализе данных найдена некорректная дата 30.02.2024 в заказе №7. В SQL-скрипте она сохранена "
    "как NULL, а импорт из приложения выводит предупреждение пользователю.",
)

add_heading(document, "4. Реализованный интерфейс")
add_paragraph(
    document,
    "Все окна имеют заголовок, логотип и иконку. Использован шрифт Comic Sans MS. Основной фон белый, "
    "дополнительный фон #ABCFCE, акцентный цвет #546F94. Если скидка товара больше 25%, карточка "
    "выделяется цветом #23E1EF. Если товара нет на складе, карточка становится серой.",
)
add_table(
    document,
    ["Окно", "Функции"],
    [
        ["MainWindow", "Авторизация и вход гостем."],
        ["CatalogWindow", "Карточки товаров, поиск, фильтрация, сортировка, импорт, CRUD товаров."],
        ["ProductEditWindow", "Добавление и редактирование товара, выбор фотографии, валидация полей."],
        ["OrdersWindow", "Просмотр заказов, поиск, фильтрация, сортировка, CRUD для администратора."],
        ["OrderEditWindow", "Редактирование шапки заказа и состава заказа по строкам."],
    ],
)

add_heading(document, "5. Проверочные данные")
add_table(
    document,
    ["Роль", "Логин", "Пароль"],
    [
        ["Администратор", "94d5ous@gmail.com", "uzWC67"],
        ["Менеджер", "ptec8ym@yahoo.com", "LdNyos"],
        ["Авторизированный клиент", "yzls62@outlook.com", "JlFRCZ"],
    ],
)

add_heading(document, "6. Проверка")
add_paragraph(
    document,
    "Проект успешно собирается командой dotnet build --no-restore без предупреждений и ошибок. "
    "SQL-скрипт выполнен на локальном сервере DESKTOP-7UHALMQ, база ChitaiGorodDemo доступна в SSMS.",
)

document.save(REPORT_PATH)
print(REPORT_PATH)
