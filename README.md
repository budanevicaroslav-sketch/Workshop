# Workshop — Облік проєктів майстерні

**Тема проєкту:** Облік проєктів майстерні: вироби, матеріали, етапи; собівартість і строки виготовлення.

Вебзастосунок призначений для автоматизації обліку виробничих процесів у ремісничій чи столярній майстерні. Система дозволяє вести перелік замовлених виробів, контролювати витрати матеріалів, відстежувати етапи виконання робіт, а також розраховувати собівартість продукції та дотримання строків виготовлення.

## Особливість проєкту

Застосунок підтримуватиме автоматичне нагадування та візуальне позначення записів, що потребують уваги майстра. Система аналізуватиме планову дату завершення (`DeadlineOn`), фактичний статус виконання (`Stage`) та співвідношення собівартості матеріалів до ціни продажу (`MaterialCost` і `SalePrice`), щоб виділяти замовлення, строк здачі яких наближається або вже прострочений, а також нерентабельні проєкти. Це дозволить вчасно реагувати на затримки виробництва та уникати збитків або зриву дедлайнів.

## Діаграма класів моделі даних

```mermaid
classDiagram
    class WorkshopProject {
        +int Id
        +string ProductName
        +string MaterialsSummary
        +string? Notes
        +decimal MaterialCost
        +decimal SalePrice
        +DateOnly StartedOn
        +DateOnly DeadlineOn
        +DateOnly? CompletedOn
        +ProjectStage Stage
        +int ProductCategoryId
        +ProductCategory? ProductCategory
        +int MasterId
        +Master? Master
    }
    class ProductCategory {
        +int Id
        +string Name
    }
    class Master {
        +int Id
        +string Name
    }
    class ProjectStage {
        <<enumeration>>
        Planning
        MaterialPrep
        InProduction
        Finishing
        Completed
    }
    ProductCategory "1" --> "*" WorkshopProject : категорія виробу
    Master "1" --> "*" WorkshopProject : відповідальний майстер
    WorkshopProject --> ProjectStage : етап

## Знімки екрана

![Перелік проєктів майстерні](docs/projects-list.png)
![Створення проєкту майстерні](docs/project-create.png)
![Сторінка зведень](docs/summary.png)

## Вебсервіс (Web API)

Інтерактивна документація OpenAPI (Scalar) доступна в режимі розробки за адресою `/scalar` (специфікація JSON — `/openapi/v1.json`).

* `GET /api/projects` — повертає перелік усіх проєктів майстерні у форматі JSON.
* `GET /api/projects/{id}` — повертає дані одного проєкту за його ідентифікатором або статус `404 Not Found`, якщо запис не знайдено.
* `GET /api/summary` — повертає зведені підсумки проєктів за категоріями виробів (кількість і сума продажів).