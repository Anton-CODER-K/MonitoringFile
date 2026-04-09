# File Monitoring API

Simple Web API service for monitoring and processing a CSV file.

---

## Features

- Counts the number of records in a CSV file
- Returns 0 if the file does not exist
- Exports the tracked file
- Renames the file using a timestamp format
- Moves the file to the `out/` directory
- Docker support

---

## Technologies

- ASP.NET Core
- File System (System.IO)
- Docker & Docker Compose

---

## Run with Docker

### 1. Clone repository

```bash
git clone https://github.com/your-username/MonitoringFile.git
cd MonitoringFile
```

---

### 2. Run project

```bash
docker-compose up --build
```

---

## API Access

- API: http://localhost:5000

---

## Configuration

The file path is configured via settings:

```json
"FileSettings": {
  "FilePath": "data/input.csv"
}
```

In Docker this value is overridden:

```yaml
FileSettings__FilePath=/app/data/input.csv
```

---

## Endpoints

### GET /files/count

Returns the number of rows in the CSV file.

If the file does not exist, returns 0.

---

### GET /files/export

Exports the tracked CSV file.

Actions performed:

- Renames the file using format: `yyyy.MM.dd_HH.mm_oldfilename.csv`
- Moves the file to `out/` directory
- Returns the file to the user

---

## File Structure

```
data/
 ├── input.csv
 └── out/
```

---

## Docker Behavior

- Local folder is mounted into the container using volume
- Container works with `/app/data`
- Files persist between restarts

To reset data:

```bash
docker-compose down -v
```

---

## Architecture

```
Controller → Service → File System
```

---

## Author

Anton (Backend Developer)

# File Monitoring API

Простий Web API сервіс для моніторингу та обробки CSV файлу.

---

## Функціонал

- Підрахунок кількості рядків у CSV файлі
- Повертає 0, якщо файл відсутній
- Експорт відстежуваного файлу
- Перейменування файлу за шаблоном з датою
- Переміщення файлу в папку `out/`
- Підтримка Docker

---

## Технології

- ASP.NET Core
- Файлова система (System.IO)
- Docker & Docker Compose

---

## Запуск через Docker

### 1. Клонувати репозиторій

```bash
git clone https://github.com/your-username/MonitoringFile.git
cd MonitoringFile
```

---

### 2. Запустити проєкт

```bash
docker-compose up --build
```

---

## Доступ до API

- API: http://localhost:5000

---

## Конфігурація

Шлях до файлу задається в налаштуваннях:

```json
"FileSettings": {
  "FilePath": "data/input.csv"
}
```

У Docker це значення перевизначається:

```yaml
FileSettings__FilePath=/app/data/input.csv
```

---

## Ендпоїнти

### GET /files/count

Повертає кількість рядків у CSV файлі.

Якщо файл відсутній, повертає 0.

---

### GET /files/export

Експортує відстежуваний CSV файл.

Виконує такі дії:

- Перейменовує файл у форматі: `yyyy.MM.dd_HH.mm_oldfilename.csv`
- Переміщує файл у папку `out/`
- Повертає файл користувачу

---

## Структура файлів

```
data/
 ├── input.csv
 └── out/
```

---

## Поведінка Docker

- Локальна папка монтується в контейнер через volume
- Контейнер працює з `/app/data`
- Дані зберігаються між перезапусками

Для повного скидання:

```bash
docker-compose down -v
```

---

## Архітектура

```
Controller → Service → File System
```

---

## Автор

Anton (Backend Developer)
