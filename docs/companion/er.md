# Sefer kayıtları

```mermaid
erDiagram
    AspNetUsers ||--o{ Runs : oynar
    AspNetUsers ||--o{ AspNetUserRoles : alir
    AspNetRoles ||--o{ AspNetUserRoles : tanimlar
    AspNetUsers {
        string Id PK
        string UserName
    }
    AspNetRoles {
        string Id PK
        string Name
    }
    AspNetUserRoles {
        string UserId FK
        string RoleId FK
    }
    Runs {
        guid Id PK
        string PlayerId FK
        string Hero
        int Floor
        int Kills
        int Seconds
        bool Won
        bool Practice
        datetime PlayedAt
    }
```

Bir oyuncunun birçok seferi olabilir. Tur kimliğini oyun üretir. API kullanıcı kimliğini oturumdan, kayıt zamanını UTC sunucu saatinden alır. Şema Identity yardımcı tablolarını sadeleştirir.
