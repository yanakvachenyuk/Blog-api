# Personal Blog API

 ASP.NET Core 8 REST API для персонального блога с аутентификацией, постами, комментариями и тегами.

## Функционал

- **Аутентификация и авторизация** - регистрация и вход пользователей, JWT токены с Refresh Token, ролевая модель (Admin/User)
- **Управление контентом** - создание, редактирование, удаление постов, публичные и приватные посты, система комментариев, теги 


## Технологии

- **Backend** - ASP.NET Core 8, Entity Framework Core 8, PostgreSQL, JWT аутентификация
- **Архитектура** - Clean Architecture, Repository Pattern, Dependency Injection
- **Инструменты** - Docker, Docker Compose, Swagger, FluentValidation

## Запуск проекта через Docker

```bash
# Клонирование репозитория
git clone https://github.com/yanakvachenyuk/Blog-api.git
cd blog-api

# Сборка и запуск контейнеров
docker-compose up --build -d
